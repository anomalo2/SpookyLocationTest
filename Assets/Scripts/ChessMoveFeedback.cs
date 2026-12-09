
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(CastlingPuzzle))]
[RequireComponent(typeof(PuzzleFeedback))]
public class ChessMoveFeedback : MonoBehaviour
{
    [Header("Other Grabbable Chess Pieces")]
    public XRGrabInteractable[] chessPieces;

    [Header("Original Board Sockets")]
    public XRSocketInteractor e1Socket;
    public XRSocketInteractor[] originalSockets;

    [Header("Movement Settings")]
    public float movementThreshold = 0.01f;
    public float settleDelay = 0.2f;

    private CastlingPuzzle castlingPuzzle;
    private PuzzleFeedback puzzleFeedback;

    private HashSet<XRGrabInteractable> registeredPieces =
        new HashSet<XRGrabInteractable>();

    private Dictionary<XRGrabInteractable, Vector3>
        startingPositions = new();

    private Dictionary<XRGrabInteractable, Pose>
        originalPoses = new();

    private Dictionary<XRGrabInteractable, XRSocketInteractor>
        homeSockets = new();

    private void OnEnable()
    {
        castlingPuzzle = GetComponent<CastlingPuzzle>();
        puzzleFeedback = GetComponent<PuzzleFeedback>();

        // Register the king and rook.
        RegisterPiece(
            castlingPuzzle.whiteKing,
            e1Socket
        );

        RegisterPiece(
            castlingPuzzle.whiteRook,
            castlingPuzzle.h1Socket
        );

        // Register all other chess pieces.
        if (chessPieces != null)
        {
            for (int i = 0; i < chessPieces.Length; i++)
            {
                XRSocketInteractor homeSocket = null;

                if (originalSockets != null &&
                    i < originalSockets.Length)
                {
                    homeSocket = originalSockets[i];
                }

                RegisterPiece(
                    chessPieces[i],
                    homeSocket
                );
            }
        }
    }

    private void OnDisable()
    {
        StopAllCoroutines();

        foreach (XRGrabInteractable piece in registeredPieces)
        {
            if (piece == null)
                continue;

            piece.selectEntered.RemoveListener(OnPieceGrabbed);
            piece.selectExited.RemoveListener(OnPieceReleased);
        }

        registeredPieces.Clear();
        startingPositions.Clear();
        originalPoses.Clear();
        homeSockets.Clear();
    }

    private void RegisterPiece(
        XRGrabInteractable piece,
        XRSocketInteractor homeSocket)
    {
        if (piece == null)
            return;

        if (!registeredPieces.Add(piece))
            return;

        // Save the original position and rotation.
        originalPoses[piece] = new Pose(
            piece.transform.position,
            piece.transform.rotation
        );

        homeSockets[piece] = homeSocket;

        piece.selectEntered.AddListener(OnPieceGrabbed);
        piece.selectExited.AddListener(OnPieceReleased);
    }

    private void OnPieceGrabbed(SelectEnterEventArgs args)
    {
        if (puzzleFeedback.IsCompleted)
            return;

        // Ignore automatic socket interactions.
        if (args.interactorObject is XRSocketInteractor)
            return;

        XRGrabInteractable piece =
            args.interactableObject as XRGrabInteractable;

        if (piece == null)
            return;

        if (!startingPositions.ContainsKey(piece))
        {
            startingPositions[piece] =
                piece.transform.position;
        }
    }

    private void OnPieceReleased(SelectExitEventArgs args)
    {
        if (puzzleFeedback.IsCompleted)
            return;

        // Ignore automatic socket releases.
        if (args.interactorObject is XRSocketInteractor)
            return;

        XRGrabInteractable piece =
            args.interactableObject as XRGrabInteractable;

        if (piece == null || IsHeldByPlayer(piece))
            return;

        if (!startingPositions.TryGetValue(
                piece, out Vector3 originalPosition))
        {
            return;
        }

        startingPositions.Remove(piece);

        if (args.isCanceled)
            return;

        StartCoroutine(
            CheckMove(piece, originalPosition)
        );
    }

    private bool IsHeldByPlayer(XRGrabInteractable piece)
    {
        foreach (var interactor in piece.interactorsSelecting)
        {
            if (!(interactor is XRSocketInteractor))
                return true;
        }

        return false;
    }

    private IEnumerator CheckMove(
        XRGrabInteractable piece,
        Vector3 originalPosition)
    {
        // Give the piece time to settle into a socket.
        yield return new WaitForSeconds(settleDelay);

        if (piece == null || puzzleFeedback.IsCompleted)
            yield break;

        // Allow castling to finish before judging the king.
        if (piece == castlingPuzzle.whiteKing)
        {
            while (castlingPuzzle.IsProcessing)
            {
                yield return null;
            }
        }

        // Do not reset pieces after successful castling.
        if (piece == null ||
            puzzleFeedback.IsCompleted ||
            castlingPuzzle.IsSolved)
        {
            yield break;
        }

        // Do not reset a piece the player is still holding.
        if (IsHeldByPlayer(piece))
            yield break;

        XRSocketInteractor home = homeSockets[piece];

        // Ignore pieces returned to their original socket.
        if (home != null &&
            home.hasSelection &&
            home.firstInteractableSelected ==
                (IXRSelectInteractable)piece)
        {
            yield break;
        }

        float distance = Vector3.Distance(
            originalPosition,
            piece.transform.position
        );

        if (distance < movementThreshold)
            yield break;

        Debug.Log("Incorrect chess move: " + piece.name);

        // Display incorrect move dialogue.
        puzzleFeedback.ShowIncorrectMove();

        // Return the piece to its original position.
        yield return ReturnPieceToOriginalPosition(piece);
    }

    private IEnumerator ReturnPieceToOriginalPosition(
        XRGrabInteractable piece)
    {
        if (piece == null)
            yield break;

        // NEW: Automatically retrieve the Interaction Manager
        // if it was not assigned in the Inspector.
        if (castlingPuzzle.interactionManager == null)
        {
            castlingPuzzle.interactionManager =
                piece.interactionManager;

            if (castlingPuzzle.interactionManager != null)
            {
                Debug.Log(
                    "ChessMoveFeedback: Interaction Manager automatically assigned."
                );
            }
        }

        XRInteractionManager manager =
            castlingPuzzle.interactionManager;

        if (manager == null)
        {
            Debug.LogError(
                "ChessMoveFeedback: No XR Interaction Manager found!"
            );

            yield break;
        }

        XRSocketInteractor home = homeSockets[piece];

        IXRSelectInteractable interactable =
            (IXRSelectInteractable)piece;

        // Prevent resetting into an occupied socket.
        if (home != null &&
            home.hasSelection &&
            home.firstInteractableSelected != interactable)
        {
            Debug.LogWarning(
                "Original socket is occupied: " + home.name
            );

            yield break;
        }

        // Find any incorrect sockets holding this piece.
        List<XRSocketInteractor> wrongSockets = new();

        foreach (var interactor in piece.interactorsSelecting)
        {
            if (interactor is XRSocketInteractor socket &&
                socket != home)
            {
                wrongSockets.Add(socket);
            }
        }

        Dictionary<XRSocketInteractor, bool>
            previousSocketStates = new();

        try
        {
            // Release the piece from incorrect sockets.
            foreach (XRSocketInteractor socket in wrongSockets)
            {
                previousSocketStates[socket] =
                    socket.socketActive;

                socket.socketActive = false;

                if (socket.hasSelection &&
                    socket.firstInteractableSelected == interactable)
                {
                    manager.SelectExit(socket, interactable);
                }
            }

            yield return new WaitForEndOfFrame();

            if (piece == null ||
                IsHeldByPlayer(piece) ||
                puzzleFeedback.IsCompleted)
            {
                yield break;
            }

            Pose originalPose = originalPoses[piece];

            Vector3 targetPosition = originalPose.position;
            Quaternion targetRotation = originalPose.rotation;

            // Use the original socket's attachment position.
            if (home != null)
            {
                Transform target = home.attachTransform;

                if (target == null)
                    target = home.transform;

                targetPosition = target.position;
                targetRotation = target.rotation;
            }

            Rigidbody body = piece.GetComponent<Rigidbody>();

            // Stop any remaining movement.
            if (body != null && !body.isKinematic)
            {
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }

            // Return the piece to its original location.
            piece.transform.SetPositionAndRotation(
                targetPosition,
                targetRotation
            );

            Physics.SyncTransforms();

            yield return new WaitForFixedUpdate();

            if (piece == null || IsHeldByPlayer(piece))
                yield break;

            // Reattach the piece to its original socket.
            if (home != null)
            {
                if (!home.hasSelection && !piece.isSelected)
                {
                    manager.SelectEnter(home, interactable);
                }

                if (home.firstInteractableSelected != interactable)
                {
                    Debug.LogWarning(
                        "Could not reattach piece to " + home.name
                    );

                    yield break;
                }
            }

            Debug.Log(
                piece.name + " returned to original position."
            );
        }
        finally
        {
            // Restore the incorrect sockets for future use.
            foreach (var entry in previousSocketStates)
            {
                if (entry.Key != null)
                {
                    entry.Key.socketActive = entry.Value;
                }
            }
        }
    }
}

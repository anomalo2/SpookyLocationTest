
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class CastlingPuzzle : MonoBehaviour
{
    [Header("Chess Pieces")]
    public XRGrabInteractable whiteKing;
    public XRGrabInteractable whiteRook;

    public XRGrabInteractable otherPieces;

    [Header("Board Sockets")]
    public XRSocketInteractor h1Socket;
    public XRSocketInteractor g1Socket;
    public XRSocketInteractor f1Socket;

    [Header("Interaction Manager")]
    public XRInteractionManager interactionManager;

    [Header("Puzzle Events")]
    public UnityEvent onPuzzleSolved;

    private bool puzzleSolved = false;
    private bool processing = false;

    public bool IsProcessing => processing;
    public bool IsSolved => puzzleSolved;

    [SerializeField] BackgroundMusic musicPlayer;

    void OnEnable()
    {
        if (g1Socket != null)
        {
            g1Socket.selectEntered.AddListener(OnKingSnapped);
        }
    }

    void OnDisable()
    {
        if (g1Socket != null)
        {
            g1Socket.selectEntered.RemoveListener(OnKingSnapped);
        }
    }

    void OnKingSnapped(SelectEnterEventArgs args)
    {
        if (puzzleSolved || processing)
            return;

        if (whiteKing == null)
            return;

        // Only respond when the White King enters g1.
        if (args.interactableObject !=
            (IXRSelectInteractable)whiteKing)
            return;

        Debug.Log("White King snapped to g1!");

        processing = true;
        StartCoroutine(CompleteCastling());
    }

    IEnumerator CompleteCastling()
    {
        // Allow the king's socket interaction to finish.
        yield return new WaitForEndOfFrame();

        // Automatically retrieve the Interaction Manager.
        if (interactionManager == null && g1Socket != null)
        {
            interactionManager = g1Socket.interactionManager;

            if (interactionManager != null)
            {
                Debug.Log(
                    "CastlingPuzzle: Interaction Manager automatically assigned."
                );
            }
        }

        if (whiteRook == null ||
            h1Socket == null ||
            f1Socket == null ||
            interactionManager == null)
        {
            Debug.LogError(
                "CastlingPuzzle: Missing references!"
            );

            processing = false;
            yield break;
        }

        IXRSelectInteractable rook =
            (IXRSelectInteractable)whiteRook;

        // Check whether f1 already holds something.
        if (f1Socket.hasSelection)
        {
            Debug.LogWarning(
                "F1 is occupied by: " +
                f1Socket.firstInteractableSelected
                    .transform.name
            );

            processing = false;
            yield break;
        }

        // Castling requires the rook to be on H1.
        if (!h1Socket.hasSelection ||
            h1Socket.firstInteractableSelected != rook)
        {
            Debug.LogWarning(
                "Cannot castle: the rook is not on H1."
            );

            processing = false;
            yield break;
        }

        Debug.Log("Starting automatic castling.");

        // Prevent h1 from automatically selecting
        // the rook again during the transfer.
        bool h1WasActive = h1Socket.socketActive;
        h1Socket.socketActive = false;

        // Release the rook if h1 currently holds it.
        if (h1Socket.hasSelection &&
            h1Socket.firstInteractableSelected == rook)
        {
            Debug.Log("Releasing RookLight from h1.");

            interactionManager.SelectExit(
                h1Socket,
                rook
            );
        }
        else
        {
            Debug.LogWarning(
                "H1 is not currently selecting RookLight."
            );
        }

        // Let Unity process the selection change.
        yield return new WaitForEndOfFrame();

        // Confirm no other interactor holds the rook.
        if (whiteRook.isSelected)
        {
            Debug.LogWarning(
                "RookLight is still selected by an interactor."
            );

            h1Socket.socketActive = h1WasActive;
            processing = false;
            yield break;
        }

        // Get f1 socket's existing attach position.
        Transform target = f1Socket.attachTransform;

        if (target == null)
        {
            target = f1Socket.transform;
        }

        // Freeze the rook while transferring it.
        Rigidbody rookBody =
            whiteRook.GetComponent<Rigidbody>();

        if (rookBody != null)
        {
            rookBody.useGravity = false;
            rookBody.isKinematic = true;
        }

        // Move the rook from h1 to f1.
        whiteRook.transform.SetPositionAndRotation(
            target.position,
            target.rotation
        );

        Physics.SyncTransforms();

        Debug.Log("Rook repositioned to f1.");

        // Give physics a chance to update overlap.
        yield return new WaitForFixedUpdate();

        // Ask the Interaction Manager to attach
        // the rook to the f1 socket.
        interactionManager.SelectEnter(
            f1Socket,
            rook
        );

        // Verify that f1 now owns the rook.
        if (f1Socket.hasSelection &&
            f1Socket.firstInteractableSelected == rook &&
            g1Socket.hasSelection &&
            g1Socket.firstInteractableSelected ==
                (IXRSelectInteractable)whiteKing)
        {
            // Preserve background music functionality.
            if (musicPlayer != null)
            {
                musicPlayer.SwitchTrack();
            }
            else
            {
                Debug.LogWarning(
                    "CastlingPuzzle: Music Player is not assigned."
                );
            }

            puzzleSolved = true;

            Debug.Log("Rook successfully attached to f1!");
            Debug.Log("CASTLING SUCCESSFUL!");

            // Keep h1 inactive after successful castling.
            onPuzzleSolved?.Invoke();
        }
        else
        {
            Debug.LogWarning(
                "Rook moved to f1, but socket selection failed."
            );

            // Restore h1 if the transfer failed.
            h1Socket.socketActive = h1WasActive;
        }

        processing = false;
    }
}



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

    [Header("Board Sockets")]
    public XRSocketInteractor g1Socket;
    public XRSocketInteractor f1Socket;

    [Header("Puzzle Events")]
    public UnityEvent onPuzzleSolved;

    private bool puzzleSolved = false;

    void OnEnable()
    {
        if (g1Socket != null)
            g1Socket.selectEntered.AddListener(OnPieceSnappedToG1);
    }

    void OnDisable()
    {
        if (g1Socket != null)
            g1Socket.selectEntered.RemoveListener(OnPieceSnappedToG1);
    }

    void OnPieceSnappedToG1(SelectEnterEventArgs args)
    {
        if (puzzleSolved)
            return;

        // Only react when the White King enters g1.
        if (args.interactableObject != (IXRSelectInteractable)whiteKing)
            return;

        Debug.Log("White King snapped to g1!");

        StartCoroutine(CompleteCastling());
    }

    IEnumerator CompleteCastling()
    {
        // Let the king's socket interaction finish.
        yield return new WaitForEndOfFrame();

        if (whiteRook == null || f1Socket == null)
        {
            Debug.LogError("Castling: Missing rook or f1 socket!");
            yield break;
        }

        if (f1Socket.hasSelection)
        {
            Debug.LogWarning("Castling: f1 is already occupied.");
            yield break;
        }

        // Move the rook to the f1 socket's attach point.
        Transform target = f1Socket.attachTransform;

        if (target == null)
        {
            Debug.LogError("Castling: f1 has no attach point!");
            yield break;
        }

        Rigidbody rookBody = whiteRook.GetComponent<Rigidbody>();

        if (rookBody != null)
        {
            rookBody.linearVelocity = Vector3.zero;
            rookBody.angularVelocity = Vector3.zero;
            rookBody.isKinematic = true;
        }

        whiteRook.transform.SetPositionAndRotation(
            target.position,
            target.rotation
        );

        // Ask the socket to hold the rook.
       f1Socket.StartManualInteraction(
            (IXRSelectInteractable)whiteRook
        );

        if (!f1Socket.hasSelection)
        {
            Debug.LogWarning(
                "Rook moved to f1, but the socket did not select it. " +
                "Check interaction layers and XR Grab Interactable."
            );
        }

        puzzleSolved = true;

        Debug.Log("CASTLING SUCCESSFUL!");

        onPuzzleSolved?.Invoke();
    }
}

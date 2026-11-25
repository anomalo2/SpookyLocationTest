
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;

public class CastlingPuzzle : MonoBehaviour
{
    [Header("Chess Pieces")]
    public Transform whiteKing;
    public Transform whiteRook;

    [Header("Destination Squares")]
    public Transform kingDestination; // g1
    public Transform rookDestination; // f1

    [Header("Puzzle Settings")]
    public float snapDistance = 0.05f;

    [Header("Puzzle Events")]
    public UnityEvent onPuzzleSolved;

    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable kingGrab;
    private Rigidbody kingBody;

    private Vector3 kingStartPosition;
    private Quaternion kingStartRotation;
    private Quaternion rookStartRotation;

    private bool puzzleSolved = false;

    void Start()
    {
        if (whiteKing == null || whiteRook == null ||
            kingDestination == null || rookDestination == null)
        {
            Debug.LogError("CastlingPuzzle: Missing references!");
            enabled = false;
            return;
        }

        kingGrab = whiteKing.GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        kingBody = whiteKing.GetComponent<Rigidbody>();

        if (kingGrab == null || kingBody == null)
        {
            Debug.LogError("White King needs XR Grab Interactable and Rigidbody!");
            enabled = false;
            return;
        }

        kingStartPosition = whiteKing.position;
        kingStartRotation = whiteKing.rotation;
        rookStartRotation = whiteRook.rotation;

        kingGrab.selectExited.AddListener(OnKingReleased);
    }

    void OnKingReleased(SelectExitEventArgs args)
    {
        if (puzzleSolved)
            return;

        // Check horizontal distance to g1.
        // Ignore height so the player can release
        // the king slightly above the board.
        Vector3 kingPosition = whiteKing.position;
        Vector3 targetPosition = kingDestination.position;

        kingPosition.y = 0;
        targetPosition.y = 0;

        float distance = Vector3.Distance(
            kingPosition,
            targetPosition
        );

        if (distance <= snapDistance)
        {
            CompleteCastling();
        }
        else
        {
            ResetKing();
        }
    }

    void CompleteCastling()
    {
        puzzleSolved = true;

        kingBody.linearVelocity = Vector3.zero;
        kingBody.angularVelocity = Vector3.zero;
        kingBody.isKinematic = true;

        // King moves from e1 to g1.
        whiteKing.SetPositionAndRotation(
            kingDestination.position,
            kingStartRotation
        );

        // Rook moves from h1 to f1.
        Rigidbody rookBody = whiteRook.GetComponent<Rigidbody>();

        if (rookBody != null)
        {
            rookBody.linearVelocity = Vector3.zero;
            rookBody.angularVelocity = Vector3.zero;
            rookBody.isKinematic = true;
        }

        whiteRook.SetPositionAndRotation(
            rookDestination.position,
            rookStartRotation
        );

        // Stop further interactions after the release.
        kingGrab.enabled = false;

        Debug.Log("Castling successful! Chess puzzle solved!");

        onPuzzleSolved?.Invoke();
    }

    void ResetKing()
    {
        kingBody.linearVelocity = Vector3.zero;
        kingBody.angularVelocity = Vector3.zero;
        kingBody.isKinematic = true;

        whiteKing.SetPositionAndRotation(
            kingStartPosition,
            kingStartRotation
        );

        Debug.Log("Incorrect move. Try castling again!");
    }

    void OnDestroy()
    {
        if (kingGrab != null)
        {
            kingGrab.selectExited.RemoveListener(OnKingReleased);
        }
    }
}

using UnityEngine;

public class PuzzleFeedback : MonoBehaviour
{
    [Header("Objective Settings")]
    [Range(1, 5)]
    public int objectiveNumber = 1;

    [Header("Puzzle Dialogue")]
    [TextArea(2, 4)]
    public string incorrectDialogue =
        "That doesn't seem right...";

    [TextArea(2, 4)]
    public string successDialogue =
        "I did it!";

    public bool IsCompleted =>
        ObjectivesTracker.IsObjectiveCompleted(
            objectiveNumber
        );

    // Call whenever the player makes an incorrect move.
    [ContextMenu("Test Incorrect Move")]
    public void ShowIncorrectMove()
    {
        if (!Application.isPlaying || IsCompleted)
            return;

        DialogueManager.PlayPriorityDialogue(
            incorrectDialogue
        );
    }

    // Call whenever the player completes the puzzle.
    [ContextMenu("Test Puzzle Completion")]
    public void CompletePuzzle()
    {
        if (!Application.isPlaying)
            return;

        // Complete the objective only once.
        bool newlyCompleted =
            ObjectivesTracker.CompleteObjective(
                objectiveNumber
            );

        if (!newlyCompleted)
            return;

        // Display success dialogue.
        DialogueManager.PlayPriorityDialogue(
            successDialogue
        );

        Debug.Log(
            "Puzzle completed: " + gameObject.name
        );
    }
}
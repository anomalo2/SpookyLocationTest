using UnityEngine;
using TMPro;
using System.Text;
using System.Collections.Generic;

public class ObjectivesTracker : MonoBehaviour
{
    public const int ObjectiveCount = 5;

    [Header("UI References")]
    public TMP_Text objectivesText;

    [Header("Game Objectives")]
    public string[] objectives =
    {
        "Objective 1",
        "Objective 2",
        "Objective 3",
        "Objective 4",
        "Solve the Chess Puzzle"
    };

    // Completed objectives persist across scenes.
    private static HashSet<int> completedObjectives =
        new HashSet<int>();

    public static bool AllCompleted =>
        completedObjectives.Count == ObjectiveCount;

    public static double CompletionTime
    {
        get;
        private set;
    } = -1;

    private int lastCompletedCount = -1;

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetObjectives()
    {
        completedObjectives.Clear();
        CompletionTime = -1;
    }

    private void OnEnable()
    {
        RefreshObjectives();
    }

    private void Update()
    {
        // Only update when an objective changes.
        if (lastCompletedCount != completedObjectives.Count)
        {
            RefreshObjectives();
        }
    }

    public static bool CompleteObjective(int objectiveNumber)
    {
        if (objectiveNumber < 1 ||
            objectiveNumber > ObjectiveCount)
        {
            Debug.LogError("Invalid objective number.");
            return false;
        }

        // Prevent duplicate completion.
        if (!completedObjectives.Add(objectiveNumber))
        {
            return false;
        }

        Debug.Log(
            "Objective " + objectiveNumber + " completed!"
        );

        // Record when all objectives are completed.
        if (AllCompleted)
        {
            CompletionTime =
                Time.realtimeSinceStartupAsDouble;

            Debug.Log("All objectives completed!");
        }

        return true;
    }

    public static bool IsObjectiveCompleted(int objectiveNumber)
    {
        return completedObjectives.Contains(objectiveNumber);
    }

    private void RefreshObjectives()
    {
        if (objectivesText == null)
            return;

        StringBuilder display = new StringBuilder();

        display.AppendLine(
            $"<b>OBJECTIVES " +
            $"({completedObjectives.Count}/{ObjectiveCount})</b>"
        );

        //display.AppendLine();

        //for (int i = 0; i < ObjectiveCount; i++)
        //{
        //    int objectiveNumber = i + 1;

        //    string objectiveName =
        //        $"Objective {objectiveNumber}";

        //    if (objectives != null &&
        //        i < objectives.Length &&
        //        !string.IsNullOrWhiteSpace(objectives[i]))
        //    {
        //        objectiveName = objectives[i];
        //    }

        //    if (IsObjectiveCompleted(objectiveNumber))
        //    {
        //        display.AppendLine(
        //            $"<color=#7CFF91>[X] " +
        //            $"<s>{objectiveName}</s></color>"
        //        );
        //    }
        //    else
        //    {
        //        display.AppendLine(
        //            $"[ ] {objectiveName}"
        //        );
        //    }
        //}

        objectivesText.text = display.ToString();

        lastCompletedCount = completedObjectives.Count;
    }
}
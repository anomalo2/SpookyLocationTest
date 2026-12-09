using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class DialogueManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject dialoguePanel;
    public TMP_Text dialogueText;

    [Header("Introduction Settings")]
    public float initialDelay = 3f;
    public float introDisplayDuration = 4f;
    public float introInterval = 1.5f;

    [Header("General Dialogue Settings")]
    public float displayDuration = 4f;
    public float minInterval = 10f;
    public float maxInterval = 20f;

    [Header("Priority Dialogue Settings")]
    public float priorityDisplayDuration = 3f;

    [Header("Typewriter Settings")]
    public float typingSpeed = 0.04f;

    [Header("Introduction Dialogue Bank")]
    [TextArea(2, 4)]
    public string[] introductionDialogue;

    [Header("General Dialogue Bank")]
    [TextArea(2, 4)]
    public string[] generalDialogue;

    // Persistent dialogue progress.
    private static int introductionIndex = 0;
    private static bool introductionCompleted = false;

    private static Queue<string> dialogueQueue =
        new Queue<string>();

    private static Queue<string> priorityQueue =
        new Queue<string>();

    private static string lastDialogue;

    private bool lineCompleted;

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetDialogueProgress()
    {
        introductionIndex = 0;
        introductionCompleted = false;

        dialogueQueue.Clear();
        priorityQueue.Clear();

        lastDialogue = null;
    }

    private void OnEnable()
    {
        if (dialoguePanel == null || dialogueText == null)
        {
            Debug.LogError("Dialogue UI references missing.");
            return;
        }

        dialoguePanel.SetActive(false);

        StartCoroutine(PlayDialogue());
    }

    private void OnDisable()
    {
        StopAllCoroutines();

        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }
    }

    // ANY puzzle can request priority dialogue.
    public static void PlayPriorityDialogue(string message)
    {
        if (!string.IsNullOrWhiteSpace(message))
        {
            priorityQueue.Enqueue(message);
        }
    }

    private IEnumerator PlayDialogue()
    {
        yield return WaitForDialogue(initialDelay, false);

        while (true)
        {
            // PRIORITY DIALOGUE
            if (priorityQueue.Count > 0)
            {
                yield return ShowDialogue(
                    priorityQueue.Peek(),
                    priorityDisplayDuration,
                    true
                );

                priorityQueue.Dequeue();

                yield return null;
                continue;
            }

            // INTRODUCTION DIALOGUE
            if (!introductionCompleted)
            {
                if (introductionDialogue != null &&
                    introductionIndex < introductionDialogue.Length)
                {
                    string message =
                        introductionDialogue[introductionIndex];

                    if (string.IsNullOrWhiteSpace(message))
                    {
                        introductionIndex++;
                        continue;
                    }

                    yield return ShowDialogue(
                        message,
                        introDisplayDuration,
                        false
                    );

                    if (lineCompleted)
                    {
                        introductionIndex++;

                        yield return WaitForDialogue(
                            introInterval,
                            false
                        );
                    }

                    continue;
                }

                introductionCompleted = true;
            }

            // GENERAL DIALOGUE
            if (dialogueQueue.Count == 0)
            {
                ShuffleDialogueBank();
            }

            if (dialogueQueue.Count == 0)
            {
                yield return null;
                continue;
            }

            yield return WaitForDialogue(
                Random.Range(minInterval, maxInterval),
                false
            );

            // Check for incoming puzzle dialogue.
            if (priorityQueue.Count > 0)
                continue;

            string nextDialogue = dialogueQueue.Peek();

            yield return ShowDialogue(
                nextDialogue,
                displayDuration,
                false
            );

            // Only remove successfully displayed dialogue.
            if (lineCompleted)
            {
                dialogueQueue.Dequeue();
                lastDialogue = nextDialogue;
            }

            yield return null;
        }
    }

    private IEnumerator ShowDialogue(
        string message,
        float duration,
        bool isPriority)
    {
        lineCompleted = false;

        dialogueText.text = message;
        dialogueText.maxVisibleCharacters = 0;

        dialoguePanel.SetActive(true);

        // Allow the dynamic panel to resize.
        yield return null;

        dialogueText.ForceMeshUpdate();

        int totalCharacters =
            dialogueText.textInfo.characterCount;

        // TYPEWRITER EFFECT
        for (int i = 1; i <= totalCharacters; i++)
        {
            // Interrupt normal dialogue for puzzle dialogue.
            if (!isPriority && priorityQueue.Count > 0)
                break;

            dialogueText.maxVisibleCharacters = i;

            yield return WaitForDialogue(
                typingSpeed,
                isPriority
            );
        }

        // Keep the completed sentence visible.
        if (isPriority || priorityQueue.Count == 0)
        {
            yield return WaitForDialogue(
                duration,
                isPriority
            );

            lineCompleted =
                isPriority || priorityQueue.Count == 0;
        }

        dialoguePanel.SetActive(false);
    }

    private IEnumerator WaitForDialogue(
        float duration,
        bool isPriority)
    {
        float endTime =
            Time.time + Mathf.Max(0f, duration);

        while (Time.time < endTime)
        {
            if (!isPriority && priorityQueue.Count > 0)
                yield break;

            yield return null;
        }
    }

    private void ShuffleDialogueBank()
    {
        if (generalDialogue == null)
            return;

        List<string> shuffled = new List<string>();

        // Remove empty or duplicate phrases.
        foreach (string message in generalDialogue)
        {
            if (!string.IsNullOrWhiteSpace(message) &&
                !shuffled.Contains(message))
            {
                shuffled.Add(message);
            }
        }

        // Randomize the dialogue bank.
        for (int i = shuffled.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            string temp = shuffled[i];

            shuffled[i] = shuffled[randomIndex];
            shuffled[randomIndex] = temp;
        }

        // Prevent immediate repetition between cycles.
        if (shuffled.Count > 1 &&
            shuffled[0] == lastDialogue)
        {
            int randomIndex = Random.Range(
                1, shuffled.Count
            );

            string temp = shuffled[0];

            shuffled[0] = shuffled[randomIndex];
            shuffled[randomIndex] = temp;
        }

        foreach (string message in shuffled)
        {
            dialogueQueue.Enqueue(message);
        }
    }
}
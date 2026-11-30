
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PuzzleFeedbackAudio : MonoBehaviour
{
    public AudioClip puzzleSolved;
    public AudioClip clueDiscovered;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    [ContextMenu("Test Puzzle Solved")]
    public void PlayPuzzleSolved()
    {
        if (puzzleSolved != null)
            audioSource.PlayOneShot(puzzleSolved);
    }

    [ContextMenu("Test Clue Discovered")]
    public void PlayClueDiscovered()
    {
        if (clueDiscovered != null)
            audioSource.PlayOneShot(clueDiscovered);
    }
}

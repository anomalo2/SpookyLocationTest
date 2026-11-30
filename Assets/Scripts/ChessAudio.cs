
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class ChessAudio : MonoBehaviour
{
    [Header("Chess Sound Effects")]
    public AudioClip placeSound;
    public AudioClip slideSound;

    [Header("Volume Settings")]
    [Range(0f, 1f)]
    public float placeVolume = 1f;

    [Range(0f, 2f)]
    public float slideVolume = 1.5f;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
    }

    [ContextMenu("Test Chess Placement")]
    public void PlayChessPlaced()
    {
        if (placeSound != null)
        {
            audioSource.PlayOneShot(placeSound, placeVolume);
        }
    }

    [ContextMenu("Test Chess Sliding")]
    public void PlayChessSlide()
    {
        if (slideSound != null)
        {
            audioSource.PlayOneShot(slideSound, slideVolume);
        }
    }
}

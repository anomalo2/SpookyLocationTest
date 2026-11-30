
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class ObjectInteractionAudio : MonoBehaviour
{
    [Header("General Interaction Sounds")]
    public AudioClip grabSound;
    public AudioClip releaseSound;
    public AudioClip placeSound;

    [Header("Special Object Sounds")]
    public AudioClip coinDropSound;
    public AudioClip diceRollSound;

    [Header("Volume Settings")]
    [Range(0f, 1f)]
    public float volume = 0.8f;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
    }

    public void PlayGrab()
    {
        PlaySound(grabSound);
    }

    public void PlayRelease()
    {
        PlaySound(releaseSound);
    }

    public void PlayPlace()
    {
        PlaySound(placeSound);
    }

    public void PlayCoinDrop()
    {
        PlaySound(coinDropSound);
    }

    public void PlayDiceRoll()
    {
        PlaySound(diceRollSound);
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null)
        {
            audioSource.PlayOneShot(clip, volume);
        }
    }
}

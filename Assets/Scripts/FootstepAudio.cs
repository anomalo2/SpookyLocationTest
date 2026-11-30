
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class FootstepAudio : MonoBehaviour
{
    [Header("Footstep Sounds")]
    public AudioClip leftFootstep;
    public AudioClip rightFootstep;

    [Header("Volume Settings")]
    [Range(0f, 1f)]
    public float footstepVolume = 0.8f;

    [Header("Pitch Variation")]
    [Range(0.5f, 1.5f)]
    public float minPitch = 0.95f;

    [Range(0.5f, 1.5f)]
    public float maxPitch = 1.05f;

    [Header("Step Timing")]
    [Min(0f)]
    public float minimumStepInterval = 0.25f;

    private AudioSource audioSource;
    private bool nextStepIsLeft = true;
    private float nextAllowedStepTime;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
    }

    public void PlayNextStep()
    {
        if (nextStepIsLeft)
            PlayLeftStep();
        else
            PlayRightStep();
    }

    public void PlayLeftStep()
    {
        PlayFootstep(leftFootstep, false);
    }

    public void PlayRightStep()
    {
        PlayFootstep(rightFootstep, true);
    }

    private void PlayFootstep(AudioClip clip, bool nextIsLeft)
    {
        if (clip == null || Time.time < nextAllowedStepTime)
            return;

        audioSource.pitch = Random.Range(
            Mathf.Min(minPitch, maxPitch),
            Mathf.Max(minPitch, maxPitch)
        );

        audioSource.PlayOneShot(clip, footstepVolume);

        nextStepIsLeft = nextIsLeft;
        nextAllowedStepTime =
            Time.time + minimumStepInterval;
    }
}

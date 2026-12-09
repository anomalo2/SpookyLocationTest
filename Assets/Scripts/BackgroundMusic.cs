using UnityEngine;

public class BackgroundMusic : MonoBehaviour
{
    [SerializeField] AudioClip version2;
    [SerializeField] AudioSource playable;
    [SerializeField] private float musicVolume = 1f;

    private AudioSource audioSource;
    private int fade = 1;
    private bool change = false;
    public bool turnOff = false;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.volume = 0f;
        audioSource.loop = true;
    }

    void Update()
    {
        if (playable != null)
        {
            if (playable.isPlaying == true) 
            { 
                audioSource.Stop(); 
                fade = 0; 
            }

            else 
            {
                if (turnOff == false) 
                {
                    audioSource.Play();
                    fade = 1;
                }

                else { fade = 0; }
            }
        }

        if ((fade == 0) && (audioSource.volume > 0f))
        {
            audioSource.volume -= 0.05f;

            if (audioSource.volume <= 0f) { audioSource.Stop(); }
            if (turnOff == true) { return; }
        }

        else if ((fade == 1) && (audioSource.volume < musicVolume))
        {
            audioSource.volume += 0.1f;
        }

        if (change == true)
        {
            if (audioSource.isPlaying == false)
            {
                audioSource.clip = version2;
                fade = 1;
            }
        }
    }

    public void SwitchTrack()
    {
        fade = 0;
        change = true; 
        audioSource.Play();
    }
}

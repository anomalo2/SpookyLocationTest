using UnityEngine;

public class MusicHandler : MonoBehaviour
{
    [SerializeField] private ColorPuzzle console;
    private AudioSource audioSource;
    private bool play;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if ((console.PuzzleComplete() == false) && (console.start == true) )
        {
            if (play == false)
            {
                audioSource.volume = 0f;
                audioSource.loop = true;

                audioSource.Play();
                play = true;
            }

            else { if (audioSource.volume < 0.5f) { audioSource.volume += 0.05f; } }
        }

        if (console.silence == true) 
        {  
            if (audioSource.volume <= 0f) { audioSource.Stop(); }

            else { audioSource.volume -= 0.05f; }
        }
    }
}

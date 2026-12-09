using System.Collections;
using UnityEngine;

public class KeyHandler : MonoBehaviour
{
    [SerializeField] public AudioClip sound;
    public Pitch pitch;
    
    private MusicPuzzle conductor;
    private AudioSource audioSource;
    private Animator animator;

    private bool trigger = false;

    void Awake()
    {
        conductor = transform.parent.parent.parent.GetComponent<MusicPuzzle>();
        audioSource = GetComponentInParent<AudioSource>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        
    }

    public void Pressed()
    {
        audioSource.PlayOneShot(sound);
        animator.SetTrigger("Press");

        if (conductor.start == false) { conductor.Summon(pitch); }
        else { conductor.Played(pitch); }
    }

    public void Released()
    {
        if (trigger == false) 
        {
            trigger = true;
            StartCoroutine(Reset());
        }
    }

    IEnumerator Reset()
    {
        yield return new WaitForSeconds(0.075f);
        trigger = false;
        animator.SetTrigger("Release");
    }
}

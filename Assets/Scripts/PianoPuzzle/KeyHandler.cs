using System.Collections;
using UnityEngine;

public class KeyHandler : MonoBehaviour
{
    [SerializeField] public AudioClip sound;
    public Pitch pitch;

    private bool trigger = false;
    
    private AudioSource audioSource;
    private Animator animator;

    void Awake()
    {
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

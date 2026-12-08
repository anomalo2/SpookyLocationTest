using UnityEngine;

public class ButtonHandler : MonoBehaviour
{
    [SerializeField] public AudioClip lockClick;
    [SerializeField] public AudioClip pressClick;
    [SerializeField] public AudioClip moveNoise;

    [SerializeField] private ColorPuzzle console;
    [SerializeField] private Colors color;
    [SerializeField] private bool isActive;

    private AudioSource audioSource;
    private Animator animator;
    private float playbackSpeed = 1.0f;
    public bool isPressed = false;

    void Update() { if (console.haltButtons == true) { isPressed = true; } }

    void Awake()
    {
        isPressed = true;
        audioSource = GetComponentInParent<AudioSource>();
        animator = GetComponent<Animator>();
    }

    public void Pressed()
    {
        if ((isPressed == false))
        {
            audioSource.PlayOneShot(lockClick);
            animator.speed = 1.0f; 
            animator.SetTrigger("press"); 
            isPressed = true;
        }

        else { audioSource.PlayOneShot(pressClick); }
    }

    public void Notify()
    {
       if (animator.speed == 1.0f && console.haltButtons == false) { console.ButtonListener(color); }
    }

    public void Reveal()
    {
        audioSource.PlayOneShot(moveNoise);
        animator.speed = 1.0f; 
        animator.SetTrigger("reveal");
    }


    public void Reset()
    {
        playbackSpeed = -1.0f;
        animator.speed = -1.0f; 
        animator.SetTrigger("press"); 
    }

    public void MakeActive(string exit)
    {
        if (exit == "reset")
        {
            if (playbackSpeed == -1.0f) { isPressed = false; }
        }

        else if (exit == "reveal") 
        {
            GameObject button = transform.Find("Button").gameObject;
            button.transform.position = new Vector3(0f, 0f, 0.045f);
            isPressed = false; 
        }

        else if (exit == "unlock") { isPressed = false; }
        
    }

}

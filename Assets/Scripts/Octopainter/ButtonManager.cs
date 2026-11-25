using UnityEngine;

public class ButtonManager : MonoBehaviour
{
    [SerializeField] public AudioClip lockClick;
    [SerializeField] public AudioClip pressClick;
    [SerializeField] public AudioClip moveNoise;

    [SerializeField] private OctoPuzzle console;
    [SerializeField] private Colors color;
    [SerializeField] private bool isActive;

    private AudioSource audioSource;
    private Animator animator;
    private float playbackSpeed = 1.0f;
    private bool isPressed = false;

    //void Start() {}
    void Update() { if (console.haltButtons == true) { isPressed = true; }}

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
        }

        else { audioSource.PlayOneShot(pressClick); }

        isPressed = true;
    }

    public void Notify()
    {
       if (animator.speed == 1.0f) { console.ButtonListener(color); }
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

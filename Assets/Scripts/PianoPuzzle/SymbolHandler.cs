using UnityEngine;

public class SymbolHandler : MonoBehaviour
{
    private MusicPuzzle conductor;
    private GameObject targetNote;

    private Animator animator;
    private Animator symbolAnimator;

    private float playbackSpeed = 1.0f;

    void Awake() 
    { 
        animator = GetComponent<Animator>(); 
        symbolAnimator = transform.Find("Note Names").GetComponent<Animator>(); 
    }

    void Update() 
    { 
        if (conductor.hide() == true) 
        { 
            Vector3 hidePos = new Vector3(transform.localPosition.x, transform.localPosition.y, 0.0f);
            transform.localPosition = Vector3.MoveTowards(transform.localPosition, hidePos, 0.45f * Time.deltaTime);
        }

        else 
        {  
            Vector3 showPos = new Vector3(transform.localPosition.x, transform.localPosition.y, 0.175f);
            transform.localPosition = Vector3.MoveTowards(transform.localPosition, showPos, 0.75f * Time.deltaTime);
        }
    }

    public void Initialize(int place, Note note, Accidental accidental, MusicPuzzle parent)
    {
        conductor = parent;

        targetNote = transform.Find("Note Names/" + note.ToString() + " Note").gameObject;
        targetNote.SetActive(true);

        if (accidental == Accidental.sharp) 
        {
            GameObject sharp = transform.Find("Note Names/Sharp").gameObject;
            sharp.SetActive(true);
        }
    }

    public void Check()
    {
        symbolAnimator.SetTrigger("Played");
    }

    public void Uncheck()
    {
        symbolAnimator.SetTrigger("Reset");
    }

    public void Erase()
    {
        playbackSpeed = -1.0f;
        animator.SetTrigger("Erase"); 
    }

    public void Delete() { if (playbackSpeed == -1.0f) { Destroy(gameObject); }}
}

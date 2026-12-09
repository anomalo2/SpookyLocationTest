using System.Collections;
using UnityEngine;

public class LetterHandler : MonoBehaviour
{
    [SerializeField] private MusicPuzzle conductor;
    [SerializeField] private PhantomHandler phantom;
    [SerializeField] private KeyHandler key;
    private GameObject letter;

    public float degrees = 720f;

    void Awake() { letter = transform.Find("Note Names").gameObject;}

    void Update()
    {   
        if ( phantom.monitor == true )
        {
            float speed = 30f; 
            float angle = Mathf.Sin(Time.time * speed) * 15f;
            transform.localRotation = Quaternion.Euler(0f, 0f, angle);
        }

        else
        {
            transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
        }
    }

    public void Trigger() {}
}

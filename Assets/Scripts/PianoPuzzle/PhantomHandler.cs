using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PhantomHandler : MonoBehaviour
{
    [SerializeField] 
    private List<AudioClip> phantom_vocals = new List<AudioClip>();

    [SerializeField]
    private List<AudioClip> octave_vocals = new List<AudioClip>();

    [SerializeField] 
    private List<AudioClip> phantom_whisphers = new List<AudioClip>();

    [SerializeField] 
    private List<AudioClip> reactions = new List<AudioClip>();

    [SerializeField] private MusicPuzzle conductor;
    [SerializeField] private ParticleSystem remants;
    public Animator animator;

    public AudioSource audience;
    public AudioSource audioSource;
    private AudioClip isPlaying;

    private Quaternion dorminantRotation = Quaternion.Euler(0f, 0f, 0f);
    private Quaternion monitorRotation = Quaternion.Euler(0f, -180f, 0f);

    private bool nod = false;
    private bool played = true;
    private bool isSinging = false;
    public bool monitor = false;

    private float frustration = 0f;
    public float waitTime = 2f;
    public int countdown = 10;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (conductor.start == true) { transform.localPosition = new Vector3(0.0f, 1.4f, 0.3f); }

        float angle = 0f;

        if (played == false && monitor == false)
        {
            transform.localRotation = Quaternion.RotateTowards(transform.localRotation, Quaternion.Euler(0f, 180f, angle), 270f * Time.deltaTime);
        }

        else
        {
            if (isSinging == false) { transform.localRotation = Quaternion.RotateTowards(transform.localRotation, Quaternion.Euler(0f, 0f, angle), 225f * Time.deltaTime); }

            else 
            {
                if (nod == true ) { transform.localRotation = Quaternion.RotateTowards(transform.localRotation, Quaternion.Euler(0f, 0f, -10f), UnityEngine.Random.Range(90f, 180f) * Time.deltaTime); }
                else { transform.localRotation = Quaternion.RotateTowards(transform.localRotation, Quaternion.Euler(0f, 0f, 10f), UnityEngine.Random.Range(90f, 180f) * Time.deltaTime); }
            }
        }

        if (frustration > 0f) 
        { 
            float speed = 30f; 
            angle = Mathf.Sin(Time.time * speed) * 12.5f;
            transform.localRotation = Quaternion.Euler(0f, transform.localRotation.eulerAngles.y, angle);
            if (conductor.phrase < 5) { frustration -= 0.125f; }
        }
    }

    public void NodAlong(bool finished)
    {
        if (finished == false)
        {
            isSinging = true;
            if (nod == false) { nod = true; }
            else { nod = false; }
        }

        else 
        { 
            played = false;  
            monitor = false;
            isSinging = false;
            if (conductor.phrase >= 3) { StartCoroutine(Haunt()); }
        }
    }

    public void Sing (Pitch pitch)
    {
        audioSource.Stop();
        audioSource.pitch = 1f;
        
        if (pitch.octave == 5) 
        { 
            audioSource.PlayOneShot(octave_vocals[2]);
            isPlaying = octave_vocals[2]; 
        }

        else if (pitch.octave == 3) 
        { 
            if (pitch.note == Note.B) 
            {
                audioSource.PlayOneShot(octave_vocals[0]);
                isPlaying = octave_vocals[0]; 
            }
            else if (pitch.note == Note.A) 
            {
                audioSource.PlayOneShot(octave_vocals[1]);
                isPlaying = octave_vocals[1]; 
            }
        }

        else 
        { 
            audioSource.PlayOneShot(phantom_vocals[(int)pitch.note]);
            isPlaying = phantom_vocals[(int)pitch.note]; 
        }
    }

    public void Whispher (Pitch pitch)
    {
        if (monitor == false)
        { 
            audioSource.Stop(); 
        
            if (pitch.octave == 4) { audioSource.pitch = 1f; }
            else if (pitch.octave == 3) { audioSource.pitch = 0.5f; }
            else { audioSource.pitch = 2f;}

            audioSource.PlayOneShot(phantom_whisphers[(int)pitch.note]);
            isPlaying = phantom_whisphers[(int)pitch.note];
        }
    }

    public void Notify(string status)
    {
        if (status == "finished") 
        {
            if (conductor.phrase > 1)
            {
                frustration = 12.75f; 
                audioSource.Stop();
            
                if (conductor.phrase == 5) { audioSource.pitch = 0.85f; }
                else if (conductor.phrase > 5) { audioSource.pitch = 0.8f; }
                else { audioSource.pitch = 1f; }

                audioSource.PlayOneShot(reactions[0]);
                isPlaying = reactions[0];
            }

            StopCoroutine(Haunt());
            if (conductor.phrase >= 3) { waitTime = waitTime - 0.025f; }
            played = true;
        }

        else 
        { 
            if (monitor == true && (transform.localRotation.eulerAngles.y <= 0f))
            {
                Mock();
                //conductor.StartCoroutine(conductor.ResetNotation("reset"));
                //monitor = false;
            } 
        }
    }

    public void Mock()
    {
        if (isPlaying != reactions[1]) { audioSource.Stop(); }

        audioSource.pitch = 1f;
        if (conductor.phrase == 5) { audioSource.pitch = 0.85f; }

        audioSource.PlayOneShot(reactions[1]);
        isPlaying = reactions[1];
    }

    public void Fade()
    {
        transform.Find("simple_comedy_mask").gameObject.SetActive(false);
        remants.Play();
    }

    public bool IsLaughing()
    {
        if (isPlaying == reactions[1]) { return true; }

        else { return false; }
    }

    public IEnumerator Haunt()
    {
        bool gasped = false;

        while (played == false)
        {   
            while (transform.localRotation.eulerAngles.y >= 180f) 
            {
                countdown--; 
                yield return new WaitForSeconds(waitTime);

                if (countdown <= 0) 
                { 
                    if (played == false)
                    {
                        countdown = 0; 
                        monitor = true; 

                        if (gasped == false)
                        {
                            audience.pitch = 1f;
                            audience.PlayOneShot(reactions[2]);
                            isPlaying = reactions[2];
                            gasped = true;
                        }
                    }
                }
            }

            while (monitor == true)
            {
                if (transform.rotation.eulerAngles.y >= 0f)
                {
                    yield return new WaitForSeconds(UnityEngine.Random.Range(1.5f, 2f));
                    countdown = 10;
                    monitor = false;
                    gasped = false;
                }

                yield return null;
            }

            yield return null;
        }
    }
}

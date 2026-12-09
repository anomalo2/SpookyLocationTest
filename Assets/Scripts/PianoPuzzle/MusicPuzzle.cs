using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Note { B, C, D, E, F, G, A };
public enum Accidental { natural, sharp, flat};

[Serializable]
public struct Pitch
{
    public Note note;
    public Accidental accidental;
    public int octave;
}

[Serializable]
public struct Tone
{
    public Pitch pitch;
    public float duration;
}

[Serializable]
public class Melody
{
    public List<Tone> Notes = new List<Tone>();
}


public class MusicPuzzle : MonoBehaviour
{
    [SerializeField] private BackgroundMusic musicPlayer;

    [SerializeField] public GameObject SymbolPrefab;
    [SerializeField] private GameObject staff;
    [SerializeField] private PhantomHandler phantom;
    [SerializeField] private ParticleSystem noteSinger;

    [Header("Puzzle Feedback")]
    [SerializeField] private PuzzleFeedback puzzleFeedback;


    [SerializeField] 
    private List<Pitch> motif = new List<Pitch>();

    [SerializeField] 
    private List<Melody> melodies = new List<Melody>();

    [SerializeField] 
    private List<Tone> requiem = new List<Tone>();

    [SerializeField] 
    private List<Mesh> letters = new List<Mesh>();

    private Animator animator;

    private List<Pitch> melody = new List<Pitch>();
    private List<float> rhythm = new List<float>();

    private List<SymbolHandler> symbols = new List<SymbolHandler>();

    private List<float> rhythm_positions = new List<float>();
    private float[] note_positions = { 1.30f, 1.35f, 1.40f, 1.45f, 1.50f, 1.55f, 1.60f };

    public int phrase = 1;
    private int cursor = 0;
    public bool trigger = false;
    public bool start = false;
    private bool solved = false;

    void Awake()
    {
        start = false;
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (solved == true) 
        { 
            Vector3 hidePos = new Vector3(staff.transform.localPosition.x, staff.transform.localPosition.y, 0.0f);
            staff.transform.localPosition = Vector3.MoveTowards(transform.localPosition, hidePos, 0.05f * Time.deltaTime);
        }
    }
    
    void SingNote(Pitch pitch)
    {
        ParticleSystemRenderer noteRenderer = noteSinger.GetComponent<ParticleSystemRenderer>();
        noteRenderer.renderMode = ParticleSystemRenderMode.Mesh;
        noteRenderer.mesh = letters[(int)pitch.note];
        noteSinger.Play(); 
    }

    bool checkPitch(Pitch pitch, int index)
    {
        if (start == true)
        {
            if (pitch.note != melody[index].note) { return false; }

            else if (pitch.accidental != melody[index].accidental) { return false; }

            else if (pitch.octave != melody[index].octave) { return false; }

            SingNote(pitch);
        }

        else 
        {
            if (pitch.note != motif[index].note) { return false; }

            else if (pitch.accidental != motif[index].accidental) { return false; }

            else if (pitch.octave != motif[index].octave) { return false; }
        }

        return true;
    }

    void GetMelody()
    {
        melody.Clear();
        rhythm.Clear();
        int index = phrase - 1;

        for (int i = 0; i < melodies[index].Notes.Count; i++)
        {
            melody.Add(melodies[index].Notes[i].pitch);
            rhythm.Add(melodies[index].Notes[i].duration);
        }
        
    }

    void Notate(int total, int place, Pitch pitch)
    {
        Vector3 pos = new Vector3(0f, 0f, 0.175f);

    // Determine Y
    pos.y = note_positions[(int)pitch.note];

    if ((pitch.octave == 3) && ((int)pitch.note >= 4)) { pos.y -= 0.35f; } 
    else if ((pitch.octave == 4) && (pitch.note == Note.B)) { pos.y += 0.35f; } 
    else if ((pitch.octave == 5) && (pitch.note == Note.C)) { pos.y += 0.35f; } 

    // Determine X
    if (place == 1) 
    { 
        rhythm_positions.Clear();

        if (total == 4) { rhythm_positions = new List<float> { 0.5f, 0.2f, -0.2f, -0.5f }; }
        else if (total == 6) { rhythm_positions = new List<float> { 0.65f, 0.425f, 0.2f, -0.2f, -0.425f, -0.65f }; }
        else if (total == 7) { rhythm_positions = new List<float> { 0.65f, 0.425f, 0.2f, 0f, -0.2f, -0.425f, -0.65f }; }
    }

    pos.x = rhythm_positions[place - 1];

    // 1. Instantiate as a child of this transform (pass `transform` as the parent)
    GameObject symbolNote = Instantiate(SymbolPrefab, transform);

    // 2. Apply position and rotation in LOCAL space
    symbolNote.transform.localPosition = pos;
    symbolNote.transform.localRotation = Quaternion.identity;

    symbols.Add(symbolNote.GetComponent<SymbolHandler>());
    symbols[place - 1].Initialize(place, pitch.note, pitch.accidental, this);
    }

    public IEnumerator ResetNotation(string action)
    {
        if (action == "clear")
        {
            while (cursor > -1 && (symbols.Count > 0))
            {
                symbols[cursor].Erase();
                cursor--;
            }

            cursor = 0;
            phantom.Notify("finished"); 
            yield return null;  yield return new WaitWhile(() => phantom.audioSource.isPlaying);
        }

        if (phrase == 5) { StartCoroutine(EndPhrase()); }
    }


    IEnumerator PlayPhrase()
    {
        yield return StartCoroutine(ResetNotation("clear"));

        symbols.Clear();
        GetMelody();
        
        for (int n = 0; n < melody.Count; n++)
        {
            phantom.Sing(melody[n]);
            phantom.NodAlong(false);

            Notate(melody.Count, (n + 1), melody[n]);
            yield return new WaitForSeconds(rhythm[n]);
        }

        phantom.NodAlong(true);
    }

    
   
    IEnumerator EndPhrase()
    {
        yield return null;
        yield return new WaitWhile(() => phantom.audioSource.isPlaying);
    
        for (int i = 0; i < requiem.Count; i++)
        {
            phantom.Sing(requiem[i].pitch);
            SingNote(requiem[i].pitch);
            yield return new WaitForSeconds(requiem[i].duration);
        }
    
        phantom.Mock();
        phantom.Fade();
        solved = true;
    
        // Notify the objectives and dialogue systems
        puzzleFeedback?.CompletePuzzle();
    
        // Restore background music and switch tracks
        musicPlayer.turnOff = false;
        musicPlayer.SwitchTrack();
    
        StopAllCoroutines();
    }
    
    


    public void Played(Pitch pitch)
    {
        phantom.Notify("interacted");
        
        if (checkPitch(pitch, cursor) == true && (phantom.transform.localRotation.eulerAngles.y >= 180f))
        {
            symbols[cursor].Check();

            if (cursor < (melody.Count - 1)) 
            {
                phantom.Whispher(melody[cursor]);
                cursor++;
            }
            
            else
            {
                phrase++;
                StartCoroutine(PlayPhrase());
            }
        }
    }

    public void Summon(Pitch pitch)
    {
        if (checkPitch(pitch, cursor) == true)
        {
            if (cursor < (motif.Count - 1)) 
            { 
                phantom.Whispher(motif[cursor]);
                cursor++;
            }

            else
            {
                musicPlayer.turnOff = true;
                animator.SetTrigger("Start");
            }
        }
    }

    public void Cutscene(string action)
    {
        if (action == "laugh") { phantom.Mock(); }

        else if (action == "start") 
        {
            animator.enabled = false;
            staff.transform.localPosition = new Vector3(0.0f, 1.4f, 0.005f);

            start = true;
            StartCoroutine(PlayPhrase()); 
        }
    }
    
    public bool hide() { return phantom.monitor; }

    public bool PuzzleComplete() { return solved; }
}

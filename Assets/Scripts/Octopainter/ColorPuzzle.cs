using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Colors { Red, Blue, Yellow, Black, Purple, Green, Orange };

public class ColorPuzzle : MonoBehaviour
{
    [SerializeField] BackgroundMusic musicPlayer;
    [Header("Puzzle Feedback")]
    [SerializeField] private PuzzleFeedback puzzleFeedback;

    [SerializeField] 
    private List<AudioClip> sound_effects = new List<AudioClip>();

    [SerializeField] 
    private List<ButtonHandler> buttons = new List<ButtonHandler>();

    private List<Colors> active_colors = new List<Colors>();
    private List<Colors> playable_colors = new List<Colors>();
    private bool[] mixable_colors = {false, false};
    private bool[] made_secondary = {false, false, false};

    private List<Colors> sequence_colors = new List<Colors>();
    private bool triggerSequence = false;
    private string phase = "primary";

    private bool solved = false;
    public bool haltButtons = false;
    public bool start = false;
    public bool silence = false;

    private AudioSource audioSource;
    private Animator animator;

    void Awake()
    {
        phase = "primary";
        audioSource = GetComponent<AudioSource>();
        animator = GetComponent<Animator>();
    }

    void Update()
    { 

    }

    void InitializeColors()
    {
        if (phase == "primary")
        {
            active_colors.Clear();
            active_colors.Add(Colors.Red);
            active_colors.Add(Colors.Blue);
            active_colors.Add(Colors.Yellow);
            active_colors.Add(Colors.Black);
        }

        else if (phase == "secondary")
        {
            active_colors.Clear();
            if (triggerSequence == false) 
            {
                active_colors.Add(Colors.Purple);
                active_colors.Add(Colors.Green);
                active_colors.Add(Colors.Orange);
            }

            else
            {
                active_colors.Add(Colors.Red);
                active_colors.Add(Colors.Blue);
                active_colors.Add(Colors.Yellow);
                active_colors.Add(Colors.Black);
                active_colors.Add(Colors.Purple);
                active_colors.Add(Colors.Green);
                active_colors.Add(Colors.Orange);
            }
        }
    }

    IEnumerator SelectColor()
    {
        haltButtons = true;
        yield return null;  yield return new WaitWhile(() => audioSource.isPlaying);

        animator.SetTrigger("Default");
        playable_colors.Clear();
        sequence_colors.Clear();
        mixable_colors[0] = false; mixable_colors[1] = false; 

        if (triggerSequence == false)
        {
            int colorIndex = UnityEngine.Random.Range(0, active_colors.Count);
            Colors currentColor = active_colors[colorIndex];

            audioSource.PlayOneShot(sound_effects[1]);
            active_colors.Remove(currentColor);
            playable_colors.Add(currentColor);
            animator.SetTrigger(currentColor.ToString());

            if (phase == "secondary")
            {
                if (currentColor == Colors.Purple) 
                { 
                    playable_colors.Add(Colors.Red); 
                    playable_colors.Add(Colors.Blue); 
                }

                else if (currentColor == Colors.Green) 
                { 
                    playable_colors.Add(Colors.Blue); 
                    playable_colors.Add(Colors.Yellow); 
                }

                else if (currentColor == Colors.Orange) 
                { 
                    playable_colors.Add(Colors.Red); 
                    playable_colors.Add(Colors.Yellow); 
                }
            }

            yield return null;  yield return new WaitWhile(() => audioSource.isPlaying);
        }

        else
        {
            InitializeColors();

            int colorCount = active_colors.Count;
            for (int c = 0; c < colorCount; c++)
            {
                int colorIndex = UnityEngine.Random.Range(0, active_colors.Count);
                Colors currentColor = active_colors[colorIndex];

                active_colors.Remove(currentColor);
                sequence_colors.Add(currentColor);
                audioSource.PlayOneShot(sound_effects[2]);
                animator.SetTrigger(currentColor.ToString());
                yield return new WaitForSeconds(1.25f);
            }

            animator.SetTrigger("Default");
            StartCoroutine(ResetButtons("unlock"));
        }

        StartCoroutine(ResetButtons("unlock"));
    }


    void CorrectSequence()
    { 
        haltButtons = true;

        audioSource.PlayOneShot(sound_effects[3]);
        StartCoroutine(ResetButtons("pop"));

        if (triggerSequence == false)
        {
            StopCoroutine(SelectColor());

            if (active_colors.Count > 0) 
            { 
                StartCoroutine(SelectColor()); 
            }

            else 
            {
                triggerSequence =  true; 
                StartCoroutine(SelectColor());
            }
        }

        else 
        {
            if (phase == "primary") 
            { 
                phase = "secondary";
                triggerSequence = false;

                InitializeColors();
                StopCoroutine(SelectColor());          
                StartCoroutine(SelectColor());
            }

            else if (phase == "secondary") { silence = true; StartCoroutine(EndSequence()); }
        }
    }

   
    IEnumerator IncorrectSequence(Colors color)
    {
        StopCoroutine(SelectColor());
        audioSource.PlayOneShot(sound_effects[4]);
    
        // Display incorrect answer dialogue
        puzzleFeedback?.ShowIncorrectMove();
    
        yield return null;
        yield return new WaitWhile(() => audioSource.isPlaying);
    
        if (triggerSequence == false)
        {
            if (phase == "primary")
            {
                Colors[] randColor = (Colors[])Enum.GetValues(typeof(Colors));
                active_colors.Add(randColor[UnityEngine.Random.Range(0, 4)]);
            }
            else
            {
                active_colors.Add(playable_colors[0]);
            }
        }
    
        StartCoroutine(ResetButtons("pop"));
        StartCoroutine(SelectColor());
    }
    
    

    IEnumerator ValidateColor(Colors color)
    {
        haltButtons = true;
        if ((triggerSequence == false) && (playable_colors.Count > 0))
        {
            for (int i = 0; i < playable_colors.Count; i++)
            {
                if (color == playable_colors[i])
                {
                    if (i == 0) 
                    { 
                        CorrectSequence(); 
                        yield break; 
                    }

                    else 
                    { 
                        haltButtons = false;
                        mixable_colors[i - 1] = true; 

                        if ((mixable_colors[0] == true) && (mixable_colors[1] == true)) 
                        { 
                            buttons[(int)playable_colors[0]].Reveal(); 

                            if (playable_colors[0] == Colors.Purple) { made_secondary[0] = true; }
                            else if (playable_colors[0] == Colors.Green) { made_secondary[1] = true; }
                            else if (playable_colors[0] == Colors.Orange) { made_secondary[2] = true; }
                        }

                        yield break; 
                    }
                }  
            }
        }

        else if (sequence_colors.Count > 0)
        {
            if (color == sequence_colors[0]) 
            { 
                haltButtons = false;
                sequence_colors.Remove(color); 
                if (sequence_colors.Count == 0 ) { CorrectSequence(); }
                yield break; 
            }
        }

        StopCoroutine(IncorrectSequence(color));
        StartCoroutine(IncorrectSequence(color));
    }


    public void ButtonListener(Colors color)
    {
        StartCoroutine(ValidateColor(color));
    }

    IEnumerator ResetButtons(string type)
    {
        haltButtons = false;

        for (int i = 0; i < buttons.Count; i++) 
        { 
            if ((i == (int)Colors.Purple) && (made_secondary[0] == false)) { continue; }

            else if ((i == (int)Colors.Green) && (made_secondary[1] == false)) { continue; }

            else if ((i == (int)Colors.Orange) && (made_secondary[2] == false)) { continue; }

            if (type == "unlock") { buttons[i].MakeActive("unlock"); }

            else
            { 
                buttons[i].Reset(); 
                if (triggerSequence == true) { yield return new WaitForSeconds(0.05f); }
            }
        }
    }

    public IEnumerator Begin()
    {
        musicPlayer.turnOff = true;
    
        start = true;
        audioSource.PlayOneShot(sound_effects[0]);
        animator.SetTrigger("Rotate");
    
        yield return null;
        yield return new WaitWhile(() => audioSource.isPlaying);
    
        InitializeColors();
        StartCoroutine(SelectColor());
    }


   
    public IEnumerator EndSequence()
    {
        yield return null;
        yield return new WaitWhile(() => audioSource.isPlaying);
        audioSource.PlayOneShot(sound_effects[5]);
    
        animator.SetTrigger("Break");
        animator.SetTrigger("Speak");
    
        yield return null;
        yield return new WaitWhile(() => audioSource.isPlaying);
    
        solved = true;
    
        // Complete the objective and display success dialogue
        puzzleFeedback?.CompletePuzzle();
    
        // Restore background music and switch tracks
        musicPlayer.turnOff = false;
        musicPlayer.SwitchTrack();
    
        StopAllCoroutines();
    }
    
    

    public bool PuzzleComplete() { return solved; }

}

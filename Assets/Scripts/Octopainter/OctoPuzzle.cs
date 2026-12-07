using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//public enum Colors { Red, Blue, Yellow, Black, Purple, Green, Orange };

public class OctoPuzzle : MonoBehaviour
{
    [SerializeField] 
    private List<AudioClip> color_commands = new List<AudioClip>();

    [SerializeField] 
    private List<AudioClip> responses = new List<AudioClip>();

    [SerializeField] 
    private List<AudioClip> sound_effects = new List<AudioClip>();

    [SerializeField] 
    private List<ButtonManager> buttons = new List<ButtonManager>();

    private List<Colors> active_colors = new List<Colors>();
    private List<Colors> playable_colors = new List<Colors>();
    private bool[] mixable_colors = {false, false};
    private bool[] made_secondary = {false, false, false};

    private List<Colors> sequence_colors = new List<Colors>();
    private bool triggerSequence = false;

    private int[] dialogueType = {0, 0};
    private string phase = "primary";

    private bool solved = false;
    private bool says = false;
    public bool haltButtons = false;
    public bool acted = false;
    public bool start = false;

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

            if (triggerSequence == false) {dialogueType[0] = 2; dialogueType[1] = 2;}
            else {dialogueType[0] = 1; dialogueType[1] = 0;}

        }

        else if (phase == "secondary")
        {
            active_colors.Clear();
            if (triggerSequence == false) 
            {
                active_colors.Add(Colors.Purple);
                active_colors.Add(Colors.Green);
                active_colors.Add(Colors.Orange);
                dialogueType[0] = 3; dialogueType[1] = 0; 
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
                dialogueType[0] = 1; dialogueType[1] = 0; 
            }
        }
    }


    void SelectDialogue()
    {
        if ((dialogueType[0] > 0) && (dialogueType[1] > 0))
        {
            int rand = UnityEngine.Random.Range(0, 2);

            if ((phase == "primary") && (active_colors.Count == 4)) { rand = 0; }

            if (rand == 0) 
            { 
                audioSource.PlayOneShot(responses[1]);
                says = true; 
                dialogueType[0]--;
            }

            else
            { 
                says = false; 
                dialogueType[1]--;
            }
        }

        else if (dialogueType[1] == 0)
        {
            audioSource.PlayOneShot(responses[1]);
            says = true; 
            dialogueType[0]--;
        }

        else if (dialogueType[0] == 0)
        {
            says = false;
            dialogueType[1]--;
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
        SelectDialogue();

        if (triggerSequence == false)
        {
            yield return null;  yield return new WaitWhile(() => audioSource.isPlaying);

            int colorIndex = UnityEngine.Random.Range(0, active_colors.Count);
            Colors currentColor = active_colors[colorIndex];

            audioSource.PlayOneShot(color_commands[(int)currentColor]);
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
            acted = false;
        }

        else
        {
            yield return null;  yield return new WaitWhile(() => audioSource.isPlaying);
            audioSource.PlayOneShot(color_commands[7]);
            InitializeColors();
            
            yield return null;  yield return new WaitWhile(() => audioSource.isPlaying);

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
            acted = false;
            StartCoroutine(ResetButtons("unlock"));
        }

        StartCoroutine(ResetButtons("unlock"));

        if ((start == true ) && (says == false)) 
        {
            yield return new WaitForSeconds(1.75f);
            if (acted == false) { CorrectSequence(); }
        }

        yield break; 
    }


    void CorrectSequence()
    { 
        haltButtons = true;
        if((acted == true) && (says == false)) { return; }

        audioSource.PlayOneShot(sound_effects[1]);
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

            else if (phase == "secondary") { StartCoroutine(EndSequence()); }
        }
    }

    IEnumerator IncorrectSequence(Colors color)
    { 
        StopCoroutine(SelectColor());

        if (says == false) { audioSource.PlayOneShot(responses[2]); }
        else { audioSource.PlayOneShot(responses[3]); }

        yield return null;  yield return new WaitWhile(() => audioSource.isPlaying);

        if (triggerSequence == false) 
        { 
            if (phase == "primary") 
            { 
                Colors[] randColor = (Colors[])Enum.GetValues(typeof(Colors));
                active_colors.Add(randColor[UnityEngine.Random.Range(0, 4)]);
            }
            else { active_colors.Add(playable_colors[0]); }
        }

        if (says == true ) { dialogueType[0]++; }
        else { dialogueType[1]++; }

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
                        if (phase == "secondary") { made_secondary[(int)color - 4] = true; }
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

        StartCoroutine(IncorrectSequence(color));
    }


    public void ButtonListener(Colors color)
    {
        haltButtons = true;
        acted = true;
        if (says == true) { StartCoroutine(ValidateColor(color)); }
        else { StartCoroutine(IncorrectSequence(color)); }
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
        start = true;
        audioSource.PlayOneShot(sound_effects[0]);
        yield return null;  yield return new WaitWhile(() => audioSource.isPlaying);

        animator.SetTrigger("Speak");
        audioSource.PlayOneShot(responses[0]);
        yield return null;  yield return new WaitWhile(() => audioSource.isPlaying);
        
        InitializeColors();
        StartCoroutine(SelectColor());
    }

    public IEnumerator EndSequence()
    {
        yield return null;  yield return new WaitWhile(() => audioSource.isPlaying);
        audioSource.PlayOneShot(responses[4]);
        yield return new WaitForSeconds(4.9f);

        animator.SetTrigger("Brake");
        yield return null;  yield return new WaitWhile(() => audioSource.isPlaying);

        solved = true;
        StopAllCoroutines();
    }

    public bool PuzzleComplete() { return solved; }

}

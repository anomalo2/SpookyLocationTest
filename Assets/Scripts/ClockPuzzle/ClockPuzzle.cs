
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Phases { New, WaxingCrescent, FirstQuater, WaxingGibbous, Full, WaningGibbous, LastQuater, WaningCresent };

public class ClockPuzzle : MonoBehaviour
{
    [SerializeField] BackgroundMusic musicPlayer;

    [Header("Puzzle Feedback")]
    [SerializeField] private PuzzleFeedback puzzleFeedback;

    [SerializeField] 
    private List<AudioClip> chimes = new List<AudioClip>();

    [SerializeField] private LittleHandHandler littleHand;
    [SerializeField] private BigHandHandler bigHand;
    public AudioSource audioSource;

    private List<Phases> active_phases = new List<Phases>();

    public Phases currentPhase;
    public bool haltHands = false;

    private bool solved = false;

    
    void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        haltHands = true;
        InitializePhases();
        SelectPhase();
    }

    //void Update() { }

    void InitializePhases()
    {
        active_phases.Add(Phases.New);
        active_phases.Add(Phases.WaxingCrescent);
        active_phases.Add(Phases.FirstQuater);
        active_phases.Add(Phases.WaxingGibbous);
        active_phases.Add(Phases.Full);
        active_phases.Add(Phases.WaningGibbous);
        active_phases.Add(Phases.LastQuater);
        active_phases.Add(Phases.WaxingCrescent);
    }

    void SelectPhase()
    {
        littleHand.reached = false;

        if (active_phases.Count == 8)
        {
            currentPhase = Phases.LastQuater;
            active_phases.Remove(currentPhase);
        }

        else
        {
            int phaseIndex = UnityEngine.Random.Range(0, active_phases.Count);
            currentPhase = active_phases[phaseIndex];
            active_phases.Remove(currentPhase);
            
            littleHand.Reorientate();
        }
    }

    public void ReachedAngle()
    {
        bigHand.Reset();
    }

    public void ReachedPhase()
    {
        if (active_phases.Count > 3) { StartCoroutine(NextPhase()); }

        else 
        { 
            audioSource.PlayOneShot(chimes[1]);
            StartCoroutine(Pause());
            musicPlayer.SwitchTrack();
            solved = true;

            puzzleFeedback?.CompletePuzzle();
        }
    }

    IEnumerator NextPhase()
    {
        audioSource.PlayOneShot(chimes[0]);
        yield return null;  yield return new WaitWhile(() => audioSource.isPlaying);

        SelectPhase();
    }

    IEnumerator Pause()
    {
        yield return null;  yield return new WaitWhile(() => audioSource.isPlaying);
    }

    public bool PuzzleComplete() { return solved; }
}

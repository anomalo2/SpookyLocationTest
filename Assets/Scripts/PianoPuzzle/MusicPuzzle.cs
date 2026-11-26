using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Note { B, C, D, E, F, G, A};
public enum Accidental { natural, sharp, flat};

[Serializable]
public struct Pitch
{
    public Note note;
    public Accidental accidental;
    public int octave;
}

public class MusicPuzzle : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

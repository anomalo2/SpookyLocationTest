using System.Linq;
using UnityEngine;

public class Chess : MonoBehaviour
{

    // Make arrays for each row with boolean values
    public bool[] Row1 = new bool[8];
    public bool[] Row2 = new bool[8];
    public bool[] Row3 = new bool[8];
    public bool[] Row4 = new bool[8];
    public bool[] Row5 = new bool[8];
    public bool[] Row6 = new bool[8];
    public bool[] Row7 = new bool[8];
    public bool[] Row8 = new bool[8];

    public bool[] Row1Sol = new bool[8];
    public bool[] Row2Sol = new bool[8];
    public bool[] Row3Sol = new bool[8];
    public bool[] Row4Sol = new bool[8];
    public bool[] Row5Sol = new bool[8];
    public bool[] Row6Sol = new bool[8];
    public bool[] Row7Sol = new bool[8];
    public bool[] Row8Sol = new bool[8];

    public void R1PieceAdded(int col)
    {
        Row1[col] = true;
    }

    public void R1PieceRemoved(int col)
    {
        Row1[col] = false;
    }

    public void R2PieceAdded(int col)
    {
        Row1[col] = true;
    }

    public void R2PieceRemoved(int col)
    {
        Row1[col] = false;
    }

    public void R3PieceAdded(int col)
    {
        Row1[col] = true;
    }

    public void R3PieceRemoved(int col)
    {
        Row1[col] = false;
    }

    public void R4PieceAdded(int col)
    {
        Row1[col] = true;
    }

    public void R4PieceRemoved(int col)
    {
        Row1[col] = false;
    }

    public void R5PieceAdded(int col)
    {
        Row1[col] = true;
    }

    public void R5PieceRemoved(int col)
    {
        Row1[col] = false;
    }

    public void R6PieceAdded(int col)
    {
        Row1[col] = true;
    }

    public void R6PieceRemoved(int col)
    {
        Row1[col] = false;
    }

    public void R7PieceAdded(int col)
    {
        Row1[col] = true;
    }

    public void R7PieceRemoved(int col)
    {
        Row1[col] = false;
    }

    public void R8PieceAdded(int col)
    {
        Row1[col] = true;
    }

    public void R8PieceRemoved(int col)
    {
        Row1[col] = false;
    }

    public void CheckSolution()
    {
        bool r1 = Row1.SequenceEqual(Row1Sol);
        bool r2 = Row2.SequenceEqual(Row2Sol);
        bool r3 = Row3.SequenceEqual(Row3Sol);
    }


}

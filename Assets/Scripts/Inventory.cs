using System.Collections;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public GameObject inventory;

    public float delay = 0.2f;

    private bool hasClosed;
    private bool hasOpened;

    public void OnCloseFistUp()
    {
        Debug.Log("Closed");
        hasClosed = true;
    }

    public void OnStopCloseFistUp()
    {
        Debug.Log("UnClosed");
        StartCoroutine(ExitDelay());
    }

    public void OnOpenPalmUp()
    {
        Debug.Log("Palm");

        if (hasClosed)
        {
            inventory.SetActive(true);
        }
    }

    public void OnStopOpenPalmUp()
    {
        inventory.SetActive(false);
        Debug.Log("UnPalm");

        hasClosed = false;
        hasOpened = false;
    }

    IEnumerator ExitDelay()
    {
        yield return new WaitForSeconds(delay);

        if (!hasOpened)
        {
            hasClosed = false;
        }
    }
}

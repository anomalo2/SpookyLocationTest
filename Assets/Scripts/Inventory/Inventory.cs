using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class Inventory : MonoBehaviour
{
    public GameObject inventory;
    public GameObject LeftHandGrabber;
    public XRSocketInteractor[] sockets;

    public float delay = 0.2f;

    private bool hasClosed;
    private bool hasOpened;

    public bool IsVisible { get; private set; }

    public void RefreshVisibility() => SetVisible(IsVisible);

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
            //inventory.SetActive(true);
            //LeftHandGrabber.SetActive(false);
            SetVisible(true);
        }
    }

    public void OnStopOpenPalmUp()
    {
        //inventory.SetActive(false);
        //LeftHandGrabber.SetActive(true);
        SetVisible(false);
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

    void SetVisible(bool visible)
    {
        foreach (var socket in sockets)
        {
            // Renderers on the socket itself (hover meshes, frame, etc.)
            foreach (var r in socket.GetComponentsInChildren<Renderer>(true))
                r.enabled = visible;

            // Socket trigger colliders: no new hover/select candidates while hidden
            foreach (var c in socket.GetComponents<Collider>())
                c.enabled = visible;

            // Held items: hide them and make them ungrabbable
            foreach (var held in socket.interactablesSelected)
            {
                var t = held.transform;
                foreach (var r in t.GetComponentsInChildren<Renderer>(true))
                    r.enabled = visible;
                foreach (var c in t.GetComponentsInChildren<Collider>(true))
                    c.enabled = visible;
            }
        }

        LeftHandGrabber.SetActive(!visible);
    }
}

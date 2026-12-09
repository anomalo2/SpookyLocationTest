using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

[RequireComponent(typeof(XRGrabInteractable), typeof(Rigidbody))]
public class Coin : MonoBehaviour
{
    public XRSocketInteractor homeSocket;
    public LayerMask floorLayers;       // set to your "Floor" layer
    public Inventory inventory;         // optional, see below

    XRGrabInteractable interactable;
    Rigidbody rb;
    bool resetting;

    void Awake()
    {
        interactable = GetComponent<XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (resetting) return;
        if ((floorLayers.value & (1 << collision.gameObject.layer)) == 0) return;

        StartCoroutine(ResetToSocket());
    }

    IEnumerator ResetToSocket()
    {
        resetting = true;
        yield return null; // don't change selection inside the physics callback

        var manager = homeSocket.interactionManager;

        // If a hand somehow still holds it, release first
        if (interactable.isSelected)
            manager.CancelInteractableSelection((IXRSelectInteractable)interactable);

        // Clear motion BEFORE the socket makes it kinematic
        if (!rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;   // use rb.velocity on older Unity versions
            rb.angularVelocity = Vector3.zero;
        }

        // Only snap in if the socket is free
        if (!homeSocket.hasSelection)
        {
            transform.SetPositionAndRotation(
                homeSocket.attachTransform.position,
                homeSocket.attachTransform.rotation);

            manager.SelectEnter(homeSocket, (IXRSelectInteractable)interactable);
        }

        // Re-apply hidden state if the inventory is currently closed
        if (inventory != null)
            inventory.RefreshVisibility();

        resetting = false;
    }
}
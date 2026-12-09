using UnityEngine;

public class VRCameraPointer : MonoBehaviour
{
    public static GameObject CameraReference { get; private set; }

    private void Awake()
    {
        CameraReference = gameObject;
    }
}

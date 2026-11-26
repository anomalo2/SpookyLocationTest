using UnityEngine;

public class ModelDisplacement : MonoBehaviour
{
    [SerializeField] private Transform xrOrigin;
    [SerializeField] private Transform mainCam;
    [SerializeField] private Transform headBone;

    private Vector3 initialCameraLocalPosition;
    private Vector3 initialCharacterLocalPosition;
    private Quaternion headRotationOffset;

    [Header("Position")]
    [SerializeField] private float followSpeed = 10f;

    [Header("Body Rotation")]
    [SerializeField] private float rotationThreshold = 45f;
    [SerializeField] private float rotationSpeed = 5f;
    [SerializeField] private float rotationDeadZone = 5f;

    [Header("Head Rotation")]
    [SerializeField] private bool rotateHead = true;
    [SerializeField] private float headFollowSpeed = 15f;
    [Tooltip("Max head turn left/right relative to body (yaw).")]
    [SerializeField] private float maxHeadYaw = 80f;
    [Tooltip("Max head look up/down relative to body (pitch).")]
    [SerializeField] private float maxHeadPitch = 60f;

    private void Start()
    {
        initialCameraLocalPosition =
            xrOrigin.InverseTransformPoint(mainCam.position);

        initialCharacterLocalPosition = transform.localPosition;

        if (headBone != null)
        {
            // Offset between the camera's rotation and the head bone's rest rotation,
            // so the head doesn't snap to the camera's axes (bone axes are rarely aligned).
            headRotationOffset = Quaternion.Inverse(mainCam.rotation) * headBone.rotation;
        }
    }

    private void LateUpdate()
    {
        FollowPosition();
        FollowRotation();
        FollowHead(); // after body rotation so the head is relative to the new body pose
    }

    private void FollowPosition()
    {
        Vector3 cameraLocalPosition =
            xrOrigin.InverseTransformPoint(mainCam.position);

        Vector3 displacement = cameraLocalPosition - initialCameraLocalPosition;
        displacement.y = 0f;

        transform.localPosition = Vector3.Lerp(
            transform.localPosition,
            initialCharacterLocalPosition + displacement,
            followSpeed * Time.deltaTime
        );
    }

    private void FollowRotation()
    {
        Vector3 cameraForward = mainCam.forward;
        cameraForward.y = 0f;

        if (cameraForward.sqrMagnitude < 0.001f)
            return;

        cameraForward.Normalize();

        Vector3 bodyForward = transform.forward;
        bodyForward.y = 0f;
        bodyForward.Normalize();

        float angle = Vector3.SignedAngle(bodyForward, cameraForward, Vector3.up);
        float absAngle = Mathf.Abs(angle);

        if (absAngle <= rotationThreshold + rotationDeadZone)
            return;

        float excessAngle = absAngle - rotationThreshold;

        float rotationAmount =
            Mathf.Sign(angle) *
            excessAngle *
            rotationSpeed *
            Time.deltaTime;

        transform.Rotate(0f, rotationAmount, 0f);
    }

    private void FollowHead()
    {
        if (!rotateHead || headBone == null)
            return;

        // Where the head wants to be: camera rotation plus the bone's rest offset.
        Quaternion targetWorld = mainCam.rotation * headRotationOffset;

        // Work in the body's local space so we can clamp relative to the body.
        Quaternion targetLocal = Quaternion.Inverse(transform.rotation) * targetWorld;

        // Clamp yaw/pitch relative to the body.
        Vector3 euler = targetLocal.eulerAngles;
        euler.x = Mathf.Clamp(Mathf.DeltaAngle(0f, euler.x), -maxHeadPitch, maxHeadPitch);
        euler.y = Mathf.Clamp(Mathf.DeltaAngle(0f, euler.y), -maxHeadYaw, maxHeadYaw);
        // Leave z (roll) as-is so head tilt still works.

        Quaternion clampedWorld = transform.rotation * Quaternion.Euler(euler);

        headBone.rotation = Quaternion.Slerp(
            headBone.rotation,
            clampedWorld,
            headFollowSpeed * Time.deltaTime
        );
    }
}
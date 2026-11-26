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

    [Header("Recentering")]
    [SerializeField] private bool recenter = true;
    [Tooltip("Seconds the head must be still before the body starts recentering.")]
    [SerializeField] private float recenterDelay = 1.5f;
    [Tooltip("Degrees per second the body turns back toward the head direction.")]
    [SerializeField] private float recenterSpeed = 20f;
    [Tooltip("Head turn speed (deg/sec) below which the head counts as 'still'.")]
    [SerializeField] private float stillSpeedThreshold = 10f;

    private float idleTimer;
    private float lastCameraYaw;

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

        lastCameraYaw = GetCameraYaw();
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

    private float GetCameraYaw()
    {
        Vector3 f = mainCam.forward;
        return Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg;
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

        // How fast the head is turning right now.
        float camYaw = GetCameraYaw();
        float headYawSpeed = Mathf.Abs(Mathf.DeltaAngle(lastCameraYaw, camYaw)) / Mathf.Max(Time.deltaTime, 0.0001f);
        lastCameraYaw = camYaw;

        // Past the threshold: turn the body and reset the idle timer.
        if (absAngle > rotationThreshold + rotationDeadZone)
        {
            idleTimer = 0f;

            float excessAngle = absAngle - rotationThreshold;
            float rotationAmount =
                Mathf.Sign(angle) * excessAngle * rotationSpeed * Time.deltaTime;

            transform.Rotate(0f, rotationAmount, 0f);
            return;
        }

        if (!recenter)
            return;

        // Head is moving: not idle.
        if (headYawSpeed > stillSpeedThreshold)
        {
            idleTimer = 0f;
            return;
        }

        idleTimer += Time.deltaTime;

        if (idleTimer < recenterDelay)
            return;

        // Slowly turn the body back toward the head direction.
        float step = Mathf.MoveTowardsAngle(0f, angle, recenterSpeed * Time.deltaTime);
        transform.Rotate(0f, step, 0f);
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
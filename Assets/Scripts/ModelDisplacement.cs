using System.Collections;
using UnityEngine;

[DefaultExecutionOrder(100)] // run after other scripts (e.g. the character controller) move things
public class ModelDisplacement : MonoBehaviour
{
    [SerializeField] private Transform xrOrigin;
    [SerializeField] private Transform mainCam;
    [Tooltip("The Armature object (parent of the hips). Not a bone the Animator rewrites.")]
    [SerializeField] private Transform rootBone;
    [SerializeField] private Transform headBone;

    [Header("Position")]
    [Tooltip("Meters the body sits behind the camera, along the body's facing direction.")]
    [SerializeField] private float backOffset = 0.05f;

    [Header("Body Rotation")]
    [SerializeField] private float rotationThreshold = 45f;
    [SerializeField] private float rotationSpeed = 5f;
    [SerializeField] private float rotationDeadZone = 5f;

    [Header("Recentering")]
    [SerializeField] private bool recenter = true;
    [SerializeField] private float recenterDelay = 1.5f;
    [SerializeField] private float recenterSpeed = 20f;
    [SerializeField] private float stillSpeedThreshold = 10f;

    [Header("Head Rotation")]
    [SerializeField] private bool rotateHead = true;
    [SerializeField] private float headFollowSpeed = 15f;
    [SerializeField] private float maxHeadYaw = 80f;
    [SerializeField] private float maxHeadPitch = 60f;

    private bool ready;
    private Vector3 initialForward;
    private Vector3 rootFromCam;      // flat offset from camera to root at calibration
    private float rootHeightAboveOrigin;
    private Quaternion baseWorldRotation;
    private Quaternion headRotationOffset;

    private float bodyYaw;
    private float idleTimer;
    private float lastCameraYaw;

    private Vector3 BodyForward =>
        Quaternion.AngleAxis(bodyYaw, Vector3.up) * initialForward;

    private IEnumerator Start()
    {
        // Let XR tracking deliver a real head pose before measuring anything.
        yield return new WaitForSeconds(0.5f);

        initialForward = transform.forward;
        initialForward.y = 0f;
        initialForward.Normalize();

        Vector3 camFlat = new Vector3(mainCam.position.x, 0f, mainCam.position.z);
        Vector3 rootFlat = new Vector3(rootBone.position.x, 0f, rootBone.position.z);
        rootFromCam = rootFlat - camFlat;

        rootHeightAboveOrigin = rootBone.position.y - xrOrigin.position.y;
        baseWorldRotation = rootBone.rotation;

        if (headBone != null)
            headRotationOffset = Quaternion.Inverse(mainCam.rotation) * headBone.rotation;

        lastCameraYaw = GetCameraYaw();
        ready = true;
    }

    private void Update()
    {
        if (!ready) return;
        UpdateRotation();
        ApplyToRoot();
    }

    private void LateUpdate()
    {
        if (!ready) return;
        FollowHead();
    }

    private float GetCameraYaw()
    {
        Vector3 f = mainCam.forward;
        return Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg;
    }

    private void UpdateRotation()
    {
        Vector3 cameraForward = mainCam.forward;
        cameraForward.y = 0f;
        if (cameraForward.sqrMagnitude < 0.001f) return;
        cameraForward.Normalize();

        float angle = Vector3.SignedAngle(BodyForward, cameraForward, Vector3.up);
        float absAngle = Mathf.Abs(angle);

        float camYaw = GetCameraYaw();
        float headYawSpeed = Mathf.Abs(Mathf.DeltaAngle(lastCameraYaw, camYaw)) /
                             Mathf.Max(Time.deltaTime, 0.0001f);
        lastCameraYaw = camYaw;

        if (absAngle > rotationThreshold + rotationDeadZone)
        {
            idleTimer = 0f;
            float excess = absAngle - rotationThreshold;
            bodyYaw += Mathf.Sign(angle) * excess * rotationSpeed * Time.deltaTime;
            return;
        }

        if (!recenter) return;

        if (headYawSpeed > stillSpeedThreshold)
        {
            idleTimer = 0f;
            return;
        }

        idleTimer += Time.deltaTime;
        if (idleTimer < recenterDelay) return;

        bodyYaw += Mathf.MoveTowardsAngle(0f, angle, recenterSpeed * Time.deltaTime);
    }

    private void ApplyToRoot()
    {
        Quaternion yaw = Quaternion.AngleAxis(bodyYaw, Vector3.up);

        // Absolute placement: camera position + rotated offset. Nothing accumulates.
        Vector3 local = rootFromCam - initialForward * backOffset * transform.lossyScale.y;
        Vector3 pos = new Vector3(mainCam.position.x, 0f, mainCam.position.z) + yaw * local;
        pos.y = xrOrigin.position.y + rootHeightAboveOrigin;

        rootBone.SetPositionAndRotation(pos, yaw * baseWorldRotation);
    }

    private void FollowHead()
    {
        if (!rotateHead || headBone == null) return;

        Quaternion bodyRot = Quaternion.LookRotation(BodyForward, Vector3.up);

        Quaternion targetWorld = mainCam.rotation * headRotationOffset;
        Quaternion targetLocal = Quaternion.Inverse(bodyRot) * targetWorld;

        Vector3 euler = targetLocal.eulerAngles;
        euler.x = Mathf.Clamp(Mathf.DeltaAngle(0f, euler.x), -maxHeadPitch, maxHeadPitch);
        euler.y = Mathf.Clamp(Mathf.DeltaAngle(0f, euler.y), -maxHeadYaw, maxHeadYaw);

        headBone.rotation = Quaternion.Slerp(
            headBone.rotation,
            bodyRot * Quaternion.Euler(euler),
            headFollowSpeed * Time.deltaTime
        );
    }
}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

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
    private Vector3 rootFromHeadUnit;   // flat offset root -> head, per unit of avatar scale
    private float rootHeightUnit;       // root height above the model's feet, per unit scale
    private Quaternion baseWorldRotation;
    private Quaternion headRestOffset;

    private float bodyYaw;
    private float idleTimer;
    private float lastCameraYaw;

    private readonly List<XRInputSubsystem> subsystems = new List<XRInputSubsystem>();

    private Vector3 BodyForward =>
        Quaternion.AngleAxis(bodyYaw, Vector3.up) * initialForward;

    private IEnumerator Start()
    {
        if (headBone == null || rootBone == null)
        {
            Debug.LogError("ModelDisplacement: assign rootBone and headBone.", this);
            yield break;
        }

        // Measure the model first (runs before the first animation update, so it's the rest pose).
        // This depends only on the avatar, not on tracking.
        initialForward = transform.forward;
        initialForward.y = 0f;
        initialForward.Normalize();

        float s = transform.lossyScale.y;
        Vector3 d = rootBone.position - headBone.position;
        rootHeightUnit = (rootBone.position.y - transform.position.y) / s;
        d.y = 0f;
        rootFromHeadUnit = d / s;

        baseWorldRotation = rootBone.rotation;

        // The head's rest rotation relative to the body's facing direction.
        Quaternion restBodyRot = Quaternion.LookRotation(initialForward, Vector3.up);
        headRestOffset = Quaternion.Inverse(restBodyRot) * headBone.rotation;

        // Wait for the headset to actually report tracking (can take seconds on standalone).
        float timeout = Time.time + 10f;
        while (Time.time < timeout)
        {
            var head = InputDevices.GetDeviceAtXRNode(XRNode.Head);
            if (head.isValid &&
                head.TryGetFeatureValue(CommonUsages.isTracked, out bool tracked) && tracked)
                break;
            yield return null;
        }
        yield return new WaitForSeconds(0.25f);

        ResetYaw();

        // Runtime recenters (app start, headset put on, long-press Oculus button).
        SubsystemManager.GetSubsystems(subsystems);
        foreach (var sub in subsystems)
            sub.trackingOriginUpdated += OnTrackingOriginUpdated;

        ready = true;
    }

    private void OnDestroy()
    {
        foreach (var sub in subsystems)
            if (sub != null) sub.trackingOriginUpdated -= OnTrackingOriginUpdated;
    }

    private void OnTrackingOriginUpdated(XRInputSubsystem _) => ResetYaw();

    // Face the body the way the player is currently facing.
    private void ResetYaw()
    {
        Vector3 f = mainCam.forward;
        f.y = 0f;
        if (f.sqrMagnitude < 0.001f) f = initialForward;
        bodyYaw = Vector3.SignedAngle(initialForward, f.normalized, Vector3.up);
        idleTimer = 0f;
        lastCameraYaw = GetCameraYaw();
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
        float s = transform.lossyScale.y;   // follows AvatarHeightScaler automatically
        Quaternion yaw = Quaternion.AngleAxis(bodyYaw, Vector3.up);

        // Put the avatar's head under the camera, then push the body back.
        Vector3 local = rootFromHeadUnit * s - initialForward * backOffset * s;
        Vector3 pos = new Vector3(mainCam.position.x, 0f, mainCam.position.z) + yaw * local;
        pos.y = xrOrigin.position.y + rootHeightUnit * s;

        rootBone.SetPositionAndRotation(pos, yaw * baseWorldRotation);
    }

    private void FollowHead()
    {
        if (!rotateHead || headBone == null) return;

        Quaternion bodyRot = Quaternion.LookRotation(BodyForward, Vector3.up);

        // Clamp the camera's rotation relative to the body, then apply the bone's rest offset.
        Quaternion camLocal = Quaternion.Inverse(bodyRot) * mainCam.rotation;
        Vector3 euler = camLocal.eulerAngles;
        euler.x = Mathf.Clamp(Mathf.DeltaAngle(0f, euler.x), -maxHeadPitch, maxHeadPitch);
        euler.y = Mathf.Clamp(Mathf.DeltaAngle(0f, euler.y), -maxHeadYaw, maxHeadYaw);

        Quaternion target = bodyRot * Quaternion.Euler(euler) * headRestOffset;
        headBone.rotation = Quaternion.Slerp(headBone.rotation, target, headFollowSpeed * Time.deltaTime);
    }
}
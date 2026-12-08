using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class AdjustHeight : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform xrOrigin;      // floor-level origin
    [SerializeField] private Transform mainCam;
    [SerializeField] private Transform eyeReference;  // empty child of the head bone, between the eyes

    [Header("Calibration")]
    [Tooltip("Extra settle time after the headset reports tracking.")]
    [SerializeField] private float settleDelay = 0.5f;
    [SerializeField] private float sampleTime = 1f;
    [Tooltip("Samples below this eye height (meters) are ignored, e.g. headset on a table or not yet tracked.")]
    [SerializeField] private float minValidEyeHeight = 0.8f;
    [Tooltip("Recalibrate automatically when the runtime recenters the tracking origin.")]
    [SerializeField] private bool recalibrateOnRecenter = true;

    [Header("Scale")]
    [Tooltip("0 = never scale, 1 = fully match the player's height.")]
    [Range(0f, 1f)]
    [SerializeField] private float matchStrength = 1f;
    [SerializeField] private float minScale = 0.7f;
    [SerializeField] private float maxScale = 1.4f;
    [SerializeField] private float smoothTime = 0.5f;

    private float eyeHeightAtUnitScale;
    private float baseScale;
    private float targetScale;
    private float scaleVelocity;
    private bool calibrated;
    private Coroutine calibrationRoutine;
    private bool recenterRequested;

    private readonly List<XRInputSubsystem> subsystems = new List<XRInputSubsystem>();

    private void Start()
    {
        baseScale = transform.localScale.y;

        // Eye height of the avatar at scale 1 (feet at this object's origin).
        float currentEyeHeight = eyeReference.position.y - transform.position.y;
        eyeHeightAtUnitScale = currentEyeHeight / transform.lossyScale.y;

        targetScale = baseScale;
        Calibrate();
    }

    // Also call this from a button/menu while the player stands upright.
    public void Calibrate()
    {
        if (calibrationRoutine != null) StopCoroutine(calibrationRoutine);
        calibrationRoutine = StartCoroutine(CalibrateRoutine());
    }

    private IEnumerator CalibrateRoutine()
    {
        yield return WaitForTracking();
        yield return new WaitForSeconds(settleDelay);

        // Average several frames so head bobbing doesn't skew the result.
        float sum = 0f;
        int count = 0;
        float end = Time.time + sampleTime;

        while (Time.time < end)
        {
            float eyeHeight = mainCam.position.y - xrOrigin.position.y;
            if (eyeHeight >= minValidEyeHeight)
            {
                sum += eyeHeight;
                count++;
            }
            yield return null;
        }

        // No valid samples (e.g. headset not on yet): keep waiting and try again.
        if (count == 0)
        {
            calibrationRoutine = StartCoroutine(CalibrateRoutine());
            yield break;
        }

        float playerEyeHeight = sum / count;
        float ratio = playerEyeHeight / eyeHeightAtUnitScale;

        // Blend between the default scale and a full match, then clamp.
        float scale = Mathf.Lerp(baseScale, ratio, matchStrength);
        targetScale = Mathf.Clamp(scale, minScale, maxScale);
        calibrated = true;
        calibrationRoutine = null;
    }

    private IEnumerator WaitForTracking()
    {
        // Standalone builds can take several seconds before the headset reports a pose.
        float timeout = Time.time + 10f;
        while (Time.time < timeout)
        {
            var head = InputDevices.GetDeviceAtXRNode(XRNode.Head);
            if (head.isValid &&
                head.TryGetFeatureValue(CommonUsages.isTracked, out bool tracked) && tracked)
                break;
            yield return null;
        }

        SubscribeToRecenter();
    }

    private void SubscribeToRecenter()
    {
        if (!recalibrateOnRecenter || subsystems.Count > 0) return;

        SubsystemManager.GetSubsystems(subsystems);
        foreach (var sub in subsystems)
            sub.trackingOriginUpdated += OnTrackingOriginUpdated;
    }

    private void OnTrackingOriginUpdated(XRInputSubsystem _)
    {
        // The event can fire off the main flow, so just flag it and handle it in Update.
        recenterRequested = true;
    }

    private void OnDestroy()
    {
        foreach (var sub in subsystems)
            if (sub != null) sub.trackingOriginUpdated -= OnTrackingOriginUpdated;
    }

    private void Update()
    {
        if (recenterRequested)
        {
            recenterRequested = false;
            Calibrate();
        }
    }

    private void LateUpdate()
    {
        if (!calibrated) return;

        float s = Mathf.SmoothDamp(transform.localScale.y, targetScale, ref scaleVelocity, smoothTime);
        transform.localScale = Vector3.one * s;
    }
}
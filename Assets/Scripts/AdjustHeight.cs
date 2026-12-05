using System.Collections;
using UnityEngine;

public class AdjustHeight : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform xrOrigin;      // floor-level origin
    [SerializeField] private Transform mainCam;
    [SerializeField] private Transform eyeReference;  // empty child of the head bone, between the eyes

    [Header("Calibration")]
    [SerializeField] private float calibrationDelay = 3f;
    [SerializeField] private float sampleTime = 1f;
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

    private void Start()
    {
        baseScale = transform.localScale.y;

        // Eye height of the avatar at scale 1 (feet at this object's origin).
        float currentEyeHeight = eyeReference.position.y - transform.position.y;
        eyeHeightAtUnitScale = currentEyeHeight / transform.lossyScale.y;

        targetScale = baseScale;
        Invoke(nameof(Calibrate), calibrationDelay);
    }

    // Also call this from a button/menu while the player stands upright.
    public void Calibrate()
    {
        StopAllCoroutines();
        StartCoroutine(CalibrateRoutine());
    }

    private IEnumerator CalibrateRoutine()
    {
        // Average several frames so head bobbing doesn't skew the result.
        float sum = 0f;
        int count = 0;
        float end = Time.time + sampleTime;

        while (Time.time < end)
        {
            sum += mainCam.position.y - xrOrigin.position.y;
            count++;
            yield return null;
        }

        float playerEyeHeight = sum / Mathf.Max(count, 1);
        float ratio = playerEyeHeight / eyeHeightAtUnitScale;

        // Blend between the default scale and a full match, then clamp.
        float scale = Mathf.Lerp(baseScale, ratio, matchStrength);
        targetScale = Mathf.Clamp(scale, minScale, maxScale);
        calibrated = true;
    }

    private void LateUpdate()
    {
        if (!calibrated) return;

        float s = Mathf.SmoothDamp(transform.localScale.y, targetScale, ref scaleVelocity, smoothTime);
        transform.localScale = Vector3.one * s;
    }
}
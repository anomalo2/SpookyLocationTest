using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class IKFootSolver : MonoBehaviour
{
    public bool isMovingForward;

    [SerializeField] LayerMask terrainLayer = default;
    [SerializeField] Transform body = default;
    [SerializeField] IKFootSolver otherFoot = default;
    [SerializeField] float speed = 4;
    [SerializeField] float stepDistance = .2f;
    [SerializeField] float stepLength = .2f;
    [SerializeField] float sideStepLength = .1f;

    [SerializeField] float stepHeight = .3f;
    [SerializeField] Vector3 footOffset = default;

    public Vector3 footRotOffset;
    public float footYPosOffset = 0.1f;

    public float rayStartYOffset = 0;
    public float rayLength = 1.5f;

    bool anchorInitialized;


    [Header("Step Filtering")]
    [SerializeField] float minTimeBetweenSteps = 0.15f;   // cooldown per foot
    [SerializeField] float minStepTravelForEvent = 0.05f; // ignore tiny steps for sound/events

    Vector3 stepAnchor;      // ray hit point at the time the last step began
    float lastStepTime = -10f;
    Vector3 stepStartPos;

    [Header("Footstep Events")]
    // Inspector-assignable events (e.g. hook up an AudioSource.Play or a particle effect)
    public UnityEvent onFootLift;
    public UnityEvent onFootStep;

    // Code-based subscription: passes the foot position, surface normal and the surface collider hit
    public event System.Action<IKFootSolver, Vector3, Collider> FootLifted;
    public event System.Action<IKFootSolver, Vector3, Collider> FootPlanted;

    float footSpacing;
    Vector3 oldPosition, currentPosition, newPosition;
    Vector3 oldNormal, currentNormal, newNormal;
    float lerp;
    Collider lastGroundCollider;

    private void Start()
    {
        footSpacing = transform.localPosition.x;
        currentPosition = newPosition = oldPosition = transform.position;
        currentNormal = newNormal = oldNormal = transform.up;
        lerp = 1;
        stepAnchor = transform.position;
    }

    void Update()
    {
        transform.position = currentPosition + Vector3.up * footYPosOffset;
        transform.localRotation = Quaternion.Euler(footRotOffset);

        Ray ray = new Ray(body.position + (body.right * footSpacing) + Vector3.up * rayStartYOffset, Vector3.down);

        Debug.DrawRay(body.position + (body.right * footSpacing) + Vector3.up * rayStartYOffset, Vector3.down);

        if (Physics.Raycast(ray, out RaycastHit info, rayLength, terrainLayer.value))
        {

            if (!anchorInitialized)
            {
                stepAnchor = info.point;
                anchorInitialized = true;
            }
            // Horizontal-only distance from where the body was at the last step
            Vector3 flatDelta = Vector3.ProjectOnPlane(info.point - stepAnchor, Vector3.up);

            if (Time.frameCount % 30 == 0)
            {
                Debug.Log($"{name} flat={flatDelta.magnitude:F3} need>{stepDistance} otherMoving={otherFoot.IsMoving()} lerp={lerp} cooldownOK={Time.time - lastStepTime >= minTimeBetweenSteps}", this);
            }

            if (flatDelta.magnitude > stepDistance
                && !otherFoot.IsMoving()
                && lerp >= 1
                && Time.time - lastStepTime >= minTimeBetweenSteps)
            {
                lerp = 0;
                lastStepTime = Time.time;
                stepAnchor = info.point;
                stepStartPos = oldPosition;
                lastGroundCollider = info.collider;

                Vector3 direction = flatDelta.normalized;

                float angle = Vector3.Angle(body.forward, body.InverseTransformDirection(direction));
                isMovingForward = angle < 50 || angle > 130;

                float length = isMovingForward ? stepLength : sideStepLength;
                newPosition = info.point + direction * length + footOffset;
                newNormal = info.normal;

                onFootLift?.Invoke();
                FootLifted?.Invoke(this, oldPosition, lastGroundCollider);
            }
        }
        else if (Time.frameCount % 60 == 0)
        {
            Debug.LogWarning($"{name}: ray hit nothing. Origin {ray.origin}, length {rayLength}, mask {terrainLayer.value}", this);
        }

        if (lerp < 1)
        {
            Vector3 tempPosition = Vector3.Lerp(oldPosition, newPosition, lerp);
            tempPosition.y += Mathf.Sin(lerp * Mathf.PI) * stepHeight;

            currentPosition = tempPosition;
            currentNormal = Vector3.Lerp(oldNormal, newNormal, lerp);
            lerp += Time.deltaTime * speed;

            // Step completed this frame: foot has landed
            if (lerp >= 1)
            {
                lerp = 1;
                currentPosition = newPosition;
                oldPosition = newPosition;
                oldNormal = newNormal;

                float traveled = Vector3.ProjectOnPlane(newPosition - stepStartPos, Vector3.up).magnitude;
                if (traveled >= minStepTravelForEvent)
                {
                    onFootStep?.Invoke();
                    FootPlanted?.Invoke(this, newPosition, lastGroundCollider);
                    Debug.Log("Foot Down");
                }
            }
        }
        else
        {
            oldPosition = newPosition;
            oldNormal = newNormal;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(newPosition, 0.1f);
    }

    public bool IsMoving()
    {
        return lerp < 1;
    }
}
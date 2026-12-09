using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
public class Recall : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform head;               // Main Camera. Auto-assigned if empty.

    [Header("Timing")]
    [SerializeField] private float requiredHoldTime = 3f;
    [Tooltip("After this object is enabled, ignore 'outside' readings for this long. " +
             "Covers the gap between the scene loading and the rig being moved into place.")]
    [SerializeField] private float startupGrace = 1f;

    [Header("Events")]
    public UnityEvent onHoldComplete;                      // hook your scene change here
    public UnityEvent onEnter;
    public UnityEvent onExit;
    public UnityEvent<float> onProgress;                   // 0..1, for rings, sounds, vignettes

    private Collider zone;
    private bool armed;        // true once the player has been seen outside the zone
    private bool wasInside;
    private float timer;
    private float enabledTime;

    private void Awake()
    {
        zone = GetComponent<Collider>();
        zone.isTrigger = true;
    }

    private void OnEnable()
    {
        enabledTime = Time.unscaledTime;
        armed = false;
        wasInside = false;
        timer = 0f;
    }

    private void Update()
    {
        if (head == null)
        {
            if (Camera.main != null) head = Camera.main.transform;
            else return;
        }

        bool inside = IsInside(head.position);

        // Arm only after the player has been outside, once the startup grace is over
        if (!inside && Time.unscaledTime - enabledTime >= startupGrace)
            armed = true;

        if (inside && !wasInside) onEnter.Invoke();
        if (!inside && wasInside) onExit.Invoke();
        wasInside = inside;

        if (!inside || !armed)
        {
            if (timer > 0f) { timer = 0f; onProgress.Invoke(0f); }
            return;
        }

        timer += Time.deltaTime;
        onProgress.Invoke(Mathf.Clamp01(timer / requiredHoldTime));

        if (timer >= requiredHoldTime)
        {
            armed = false;   // must leave and be seen outside again before it can fire again
            timer = 0f;
            onHoldComplete.Invoke();
        }
    }

    private bool IsInside(Vector3 point)
    {
        // ClosestPoint returns the point itself when it's inside a convex collider
        // (box, sphere, capsule, convex mesh). Works with rotated boxes too.
        return (zone.ClosestPoint(point) - point).sqrMagnitude < 0.0001f;
    }
}
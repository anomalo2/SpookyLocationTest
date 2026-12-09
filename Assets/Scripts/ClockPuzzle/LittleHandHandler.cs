using UnityEngine;

public class LittleHandHandler : MonoBehaviour
{
    [SerializeField] private AudioClip lockSFX;

    [SerializeField] private ClockPuzzle lunarClock;
    private AudioSource audioSource;

    private float[] targetDegrees = {-360f, -45.0f, -90.0f, -135.0f, 180.0f, 135.0f, 90.0f, 45.0f};
    private float currentAngle = 0f;
    public float slowDownAngle = 45f;
    public float maxSpeed = 75.5f;

    float direction = 0f;

    public bool reached = false;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (audioSource.isPlaying == false) { audioSource.Play(); }

        Quaternion targetRotation = Quaternion.Euler(0f, targetDegrees[(int)lunarClock.currentPhase], 0f);

        float targetAngle = targetDegrees[(int)lunarClock.currentPhase];

        float distance = Mathf.Abs(targetAngle - currentAngle);

        float slope = Mathf.InverseLerp(0.0f, slowDownAngle, distance);

        float step = (maxSpeed * slope) * Time.deltaTime;
        currentAngle = Mathf.MoveTowards(currentAngle, targetAngle, step);

        transform.rotation = Quaternion.Euler(0f, currentAngle, 0f);

        if (Mathf.Abs(targetAngle - currentAngle) < 0.1f)
        {
            audioSource.Stop(); 

            if (reached == false) 
            { 
                lunarClock.audioSource.PlayOneShot(lockSFX);
                lunarClock.ReachedAngle();
                reached = true;
            }

            currentAngle = targetAngle;
        }
    }

    public void Reorientate()
    {
        if ((currentAngle < 0) && (targetDegrees[(int)lunarClock.currentPhase] < 0)) { currentAngle += 360f; }

        else if ((currentAngle > 0) && (targetDegrees[(int)lunarClock.currentPhase] > 0)) { currentAngle -= 360f; }
    }
}

using UnityEngine;

public class LittleHandHandler : MonoBehaviour
{
    [SerializeField] private ClockPuzzle lunarClock;

    float[] targetDegrees = {-360f, -45.0f, -90.0f, -135.0f, 180.0f, 135.0f, 90.0f, 45.0f};

    void Awake()
    {
        
    }

    void Update()
    {
        Quaternion targetRotation = Quaternion.Euler(0f, targetDegrees[(int)lunarClock.currentPhase], 0f);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, 60f * Time.deltaTime);
    }
}

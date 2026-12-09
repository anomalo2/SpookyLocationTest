using UnityEngine;

public class BigHandHandler : MonoBehaviour
{
    [SerializeField] private ClockPuzzle lunarClock;
    [SerializeField] private GameObject plate;
    [SerializeField] private GameObject player;

    [SerializeField] private float zOffset = 3;
    public float targetDirection = 0f;

    public float currentAngle = 0f;
    public bool paused = false;
    private bool reached = false;
    private bool returned = true;

    void Awake()
    {

    }

    void Update()
    {
        if ((int)lunarClock.currentPhase < 4) { targetDirection = -1.0f; }

        else { targetDirection = 1.0f; }

        if (paused == false)
        {
            if (returned == false)
            {
                if ((player.transform.position.z <= 0.345) && (player.transform.position.z >= -0.345)) { returned = true; }

                else { return; }
            }

            float distance = Mathf.Abs(player.transform.position.z - plate.transform.position.z);
            float slope = Mathf.InverseLerp(0.0f, zOffset, distance);

            float direction = 0f;

            if (player.transform.position.z > plate.transform.position.z) { direction = -1f;}
            else { direction = 1f; }

            float step = direction * (70f * slope) * Time.deltaTime;

            currentAngle = Mathf.Clamp(currentAngle + step, -360f, 360f);
            transform.rotation = Quaternion.Euler(0f, currentAngle, 0f);


            if ((currentAngle >= 360f)) { Rotated(direction); } 

            else if ((currentAngle <= -360f)) { Rotated(direction); }


            if ((currentAngle <= 0.15f) && (currentAngle >= -0.15f))
            {
                if (reached == true)
                {
                    paused = true; 
                    returned = false;
                    lunarClock.ReachedPhase();
                }
            }
        }
    }

    void Rotated(float currentDirection)
    {
        if (currentDirection == targetDirection)
        {
            paused = true; 
            returned = false;
            lunarClock.ReachedPhase();
        }

        else { reached = true; }
    }

    public void Reset()
    {
        currentAngle = 0f;
        reached = false;
        paused = false;
    }
}

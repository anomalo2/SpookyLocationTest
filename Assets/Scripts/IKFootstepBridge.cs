
using UnityEngine;

[RequireComponent(typeof(FootstepAudio))]
public class IKFootstepBridge : MonoBehaviour
{
    [Header("Foot IK References")]
    public IKFootSolver leftFoot;
    public IKFootSolver rightFoot;

    private FootstepAudio footstepAudio;

    private bool wasLeftMoving;
    private bool wasRightMoving;
    private bool initialized;

    private void Awake()
    {
        footstepAudio = GetComponent<FootstepAudio>();
    }

    private void LateUpdate()
    {
        if (leftFoot == null || rightFoot == null)
            return;

        bool leftMoving = leftFoot.IsMoving();
        bool rightMoving = rightFoot.IsMoving();

        // Record initial states without playing sounds.
        if (!initialized)
        {
            wasLeftMoving = leftMoving;
            wasRightMoving = rightMoving;
            initialized = true;
            return;
        }

        // Left foot has finished stepping.
        if (wasLeftMoving && !leftMoving)
        {
            footstepAudio.PlayLeftStep();
        }

        // Right foot has finished stepping.
        if (wasRightMoving && !rightMoving)
        {
            footstepAudio.PlayRightStep();
        }

        wasLeftMoving = leftMoving;
        wasRightMoving = rightMoving;
    }
}

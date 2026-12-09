using UnityEngine;

public class UnlockCurator : MonoBehaviour
{
    public void Unlock()
    {
        if (ObjectivesTracker.AllCompleted)
        {
            HubManager.Instance?.UnlockCurator();
        }
        
    }
}

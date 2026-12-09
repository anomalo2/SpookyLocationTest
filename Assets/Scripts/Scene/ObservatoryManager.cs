using UnityEngine;

public class ObservatoryManager : MonoBehaviour
{
    public void LoadHubRoom()
    {
        SceneController.instance
            .NewTransition()
            .Load(SceneDatabase.Slots.Hub, SceneDatabase.Scenes.Hub, true)
            .Unload(SceneDatabase.Slots.Observatory)
            .withOverlay()
            .WithClearUnusedAssets()
            .Perform();
    }
}

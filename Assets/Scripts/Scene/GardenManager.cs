using UnityEngine;

public class GardenManager : MonoBehaviour
{
    public void LoadHubRoom()
    {
        SceneController.instance
            .NewTransition()
            .Load(SceneDatabase.Slots.Hub, SceneDatabase.Scenes.Hub, true)
            .Unload(SceneDatabase.Slots.Garden)
            .withOverlay()
            .WithClearUnusedAssets()
            .Perform();
    }
}

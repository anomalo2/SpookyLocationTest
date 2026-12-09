using UnityEngine;

public class TheatreManager : MonoBehaviour
{
    public void LoadHubRoom()
    {
        SceneController.instance
            .NewTransition()
            .Load(SceneDatabase.Slots.Hub, SceneDatabase.Scenes.Hub, true)
            .Unload(SceneDatabase.Slots.Theatre)
            .withOverlay()
            .WithClearUnusedAssets()
            .Perform();
    }
}

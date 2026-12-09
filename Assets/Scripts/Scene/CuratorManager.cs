using UnityEngine;

public class CuratorManager : MonoBehaviour
{
    public void LoadHubRoom()
    {
        SceneController.instance
            .NewTransition()
            .Load(SceneDatabase.Slots.Hub, SceneDatabase.Scenes.Hub, true)
            .Unload(SceneDatabase.Slots.Curator)
            .withOverlay()
            .WithClearUnusedAssets()
            .Perform();
    }
}

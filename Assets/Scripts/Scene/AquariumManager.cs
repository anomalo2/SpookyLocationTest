using UnityEngine;

public class AquariumManager : MonoBehaviour
{
    public void LoadHubRoom()
    {
        SceneController.instance
            .NewTransition()
            .Load(SceneDatabase.Slots.Hub, SceneDatabase.Scenes.Hub, true)
            .Unload(SceneDatabase.Slots.Aquarium)
            .withOverlay()
            .WithClearUnusedAssets()
            .Perform();
    }
}

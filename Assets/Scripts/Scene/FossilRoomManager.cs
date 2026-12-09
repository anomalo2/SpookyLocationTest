using UnityEngine;

public class FossilRoomManager : MonoBehaviour
{
    public void LoadHubRoom()
    {
        SceneController.instance
            .NewTransition()
            .Load(SceneDatabase.Slots.Hub, SceneDatabase.Scenes.Hub, true)
            .Unload(SceneDatabase.Slots.FossilRoom)
            .withOverlay()
            .WithClearUnusedAssets()
            .Perform();
    }
}

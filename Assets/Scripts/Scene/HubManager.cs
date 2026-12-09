using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class HubManager : MonoBehaviour
{
    public GameObject PlayerPiece;
    public XRSocketInteractor CuratorSocket;
    public GameObject CuratorVisual;
    public Material Unlocked;

    public static HubManager Instance { get; private set; }

    void OnEnable() => Instance = this;
    void OnDisable() { if (Instance == this) Instance = null; }
    public void LoadAquarium()
    {
        SceneController.instance
            .NewTransition()
            .Load(SceneDatabase.Slots.Aquarium, SceneDatabase.Scenes.Aquarium, true)
            .Unload(SceneDatabase.Slots.Hub)
            .withOverlay()
            .WithClearUnusedAssets()
            .Perform();

    }
    public void LoadFossilRoom()
    {
        SceneController.instance
            .NewTransition()
            .Load(SceneDatabase.Slots.FossilRoom, SceneDatabase.Scenes.FossilRoom, true)
            .Unload(SceneDatabase.Slots.Hub)
            .withOverlay()
            .WithClearUnusedAssets()
            .Perform();
    }

    public void LoadObservatory()
    {
        SceneController.instance
            .NewTransition()
            .Load(SceneDatabase.Slots.Observatory, SceneDatabase.Scenes.Observatory, true)
            .Unload(SceneDatabase.Slots.Hub)
            .withOverlay()
            .WithClearUnusedAssets()
            .Perform();
    }

    public void LoadTheatre()
    {
        SceneController.instance
            .NewTransition()
            .Load(SceneDatabase.Slots.Theatre, SceneDatabase.Scenes.Theatre, true)
            .Unload(SceneDatabase.Slots.Hub)
            .withOverlay()
            .WithClearUnusedAssets()
            .Perform();
    }
    public void LoadGarden()
    {
        SceneController.instance
            .NewTransition()
            .Load(SceneDatabase.Slots.Garden, SceneDatabase.Scenes.Garden, true)
            .Unload(SceneDatabase.Slots.Hub)
            .withOverlay()
            .WithClearUnusedAssets()
            .Perform();
    }

    public void LoadCurator()
    {
        SceneController.instance
            .NewTransition()
            .Load(SceneDatabase.Slots.Curator, SceneDatabase.Scenes.Curator, true)
            .Unload(SceneDatabase.Slots.Hub)
            .withOverlay()
            .WithClearUnusedAssets()
            .Perform();
    }

    public void UnlockCurator()
    {
        CuratorVisual.GetComponent<Renderer>().material = Unlocked;
        CuratorSocket.enabled = true;

    }
}

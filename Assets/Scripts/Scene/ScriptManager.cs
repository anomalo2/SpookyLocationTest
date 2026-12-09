using UnityEngine;

public class ScriptManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SceneController.instance
            .NewTransition()
            .Load(SceneDatabase.Slots.MainMenu, SceneDatabase.Scenes.MainMenu, true)
            //.withOverlay()
            .Perform();        
    }

}

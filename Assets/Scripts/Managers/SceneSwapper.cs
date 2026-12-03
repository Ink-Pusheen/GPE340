using UnityEngine;
using UnityEngine.SceneManagement;

[System.Serializable]
public class GameScene
{
    [Tooltip("Name of the game object scene")]
    public string name;

    [Tooltip("Reference to the scene game object")]
    public GameObject sceneObject;
}

public class SceneSwapper : MonoBehaviour
{
    public static SceneSwapper instance;

    [Tooltip("Array of Scenes that are interchangeable")]
    public GameScene[] scenes;

    [Tooltip("Toggle of Startup Menu Altering")]
    public bool bShouldSetupScene;

    public void Awake()
    {
        instance = this; //Set the instance
    }

    private void Start()
    {
        if (!bShouldSetupScene) return; //Don't conduct if this is false

        //Disable all scenes and only open the main menu to have things preloaded
        DisableAllScenes();

        EnableScene("MainMenu");
    }

    /// <summary>
    /// Enables the specified state via string
    /// </summary>
    /// <param name="sceneName"> Which scene to swap into </param>
    public void SwapScene(string sceneName)
    {
        //Disable all scenes
        DisableAllScenes();

        //Loop through all the scenes, enabling the scene name that matches
        for (int scene = 0; scene < scenes.Length; scene++)
        {
            if (sceneName == scenes[scene].name) scenes[scene].sceneObject.SetActive(true);

            else continue;
        }
    }

    /// <summary>
    /// Enables the specified state via index
    /// </summary>
    /// <param name="sceneIndex"> Index of the scene that will display </param>
    public void SwapScene(int sceneIndex)
    {
        if (sceneIndex < 0 || sceneIndex >= scenes.Length)
        {
            Debug.LogError("Scene Index is out of range; Canceling operation.");
            return;
        }

        //Disable all scenes
        DisableAllScenes();

        //Enable the specified scene
        scenes[sceneIndex].sceneObject.SetActive(true);
    }

    /// <summary>
    /// Directly enables a specified scene via string
    /// </summary>
    /// <param name="sceneName"> String name of the scene being enabled </param>
    public void EnableScene(string sceneName)
    {
        //Loop through the scenes and enable the specifed match
        for (int scene = 0; scene < scenes.Length; scene++)
        {
            if (sceneName == scenes[scene].name) scenes[scene].sceneObject.SetActive(true);

            else continue;
        }
    }

    /// <summary>
    /// Directly enables a specified scene via integer
    /// </summary>
    /// <param name="sceneIndex"> Index of the scene being enabled </param>
    public void EnableScene(int sceneIndex)
    {
        //Enable the specified index
        scenes[sceneIndex].sceneObject.SetActive(true);
    }

    /// <summary>
    /// Directly disables a specified scene via string
    /// </summary>
    /// <param name="sceneName"> String name of the scene being disables </param>
    public void DisableScene(string sceneName)
    {
        //Loop through the scenes and enable the specifed match
        for (int scene = 0; scene < scenes.Length; scene++)
        {
            if (sceneName == scenes[scene].name) scenes[scene].sceneObject.SetActive(false);

            else continue;
        }
    }

    /// <summary>
    /// Directly disables a specified scene via integer
    /// </summary>
    /// <param name="sceneIndex"> Index of the scene being disables </param>
    public void DisableScene(int sceneIndex)
    {
        //Enable the specified index
        scenes[sceneIndex].sceneObject.SetActive(false);
    }


    /// <summary>
    /// Disables all the states within the array
    /// </summary>
    private void DisableAllScenes()
    {
        //Loop through and disable all scenes
        for (int scene = 0; scene < scenes.Length; scene++)
        {
            scenes[scene].sceneObject.SetActive(false);
        }
    }


    /// <summary>
    /// Load into another scene via string
    /// </summary>
    /// <param name="sceneName"> Name of the loaded scene </param>
    public void LoadSceneByName(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    /// <summary>
    /// Load into another scene via integer
    /// </summary>
    /// <param name="sceneIndex"></param>
    public void LoadSceneByInt(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }

    /// <summary>
    /// Open a scene into the current one via string name, this conducts multiple scenes at once
    /// </summary>
    /// <param name="sceneName"> Name of the scene </param>
    public void OpenSceneByName(string sceneName)
    {
        SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
    }

    /// <summary>
    /// Unloads the specified scene by string name
    /// </summary>
    /// <param name="sceneName"> Name of the scene being unloaded</param>
    public void UnloadSceneByName(string sceneName)
    {
        SceneManager.UnloadSceneAsync(sceneName);
    }

    /// <summary>
    /// Simply, quit
    /// </summary>
    public void QuitGame()
    {
        Debug.Log("Quit game");

        Application.Quit();
    }
}

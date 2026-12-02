using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public class SettingsManager : MonoBehaviour
{

    [Header("Resolutions and Fullscreen")]

    [Tooltip("Dropdown to house the resolutions")]
    public TMP_Dropdown resolutionsDropdown;

    [Tooltip("Is the game fullscreen?")]
    public bool bFullScreen;

    [Tooltip("The last index of the updated resolution")]
    [SerializeField] private int resolutionIndex;


    [Header("Other Setting References")]

    [Tooltip("Reference to the Audio Manager")]
    public AudioManager audManager;


    [Header("File Saving")]

    [Tooltip("File path")]
    public string settingsSaveFile { get; private set; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Set the file path
        settingsSaveFile = Application.persistentDataPath + "/" + "Settings.json";


        List<string> resolutions = new();

        //Loop and add all the needed resolutions
        for (int resolution = 0; resolution < Screen.resolutions.Length; resolution++)
        {
            resolutions.Add(Screen.resolutions[resolution].width + "x" + Screen.resolutions[resolution].height + ": " + Screen.resolutions[resolution].refreshRateRatio);
        }

        //Clear the dropdown and add the list
        resolutionsDropdown.ClearOptions();

        resolutionsDropdown.AddOptions(resolutions);
    }

    /// <summary>
    /// Sets the resolution and full screen components of the gameplay window
    /// </summary>
    /// <param name="index"> Index which the resolution is being swapped to </param>
    public void SetResolution(TMP_Dropdown index)
    {
        resolutionIndex = index.value; //Set the resolution index

        Screen.SetResolution(Screen.resolutions[resolutionIndex].width, Screen.resolutions[resolutionIndex].height, bFullScreen);
    }

    /// <summary>
    /// Sets the resolution and full screen components of the gameplay window via other toggles
    /// </summary>
    public void SetResolution()
    {
        Screen.SetResolution(Screen.resolutions[resolutionIndex].width, Screen.resolutions[resolutionIndex].height, bFullScreen);
    }


    public void ToggleFullscreen()
    {
        //Flip the full screen flag
        bFullScreen = !bFullScreen;

        //Update the resolution
        SetResolution();
    }

    public void LoadSettings()
    {
        //Check if the file exists
        if (File.Exists(settingsSaveFile))
        {
            //Load file contents
        }
    }

    public void SaveSettingChanges()
    {
        //Save the current settings
    }

    public void CancelSettingChanges()
    {
        //Reset the changes back to default
    }


    public void SaveChanges()
    {
        audManager.SaveAudioSettings();

        SaveSettingChanges();

        SceneManager.UnloadSceneAsync("Settings_Screen");
    }

    public void CancelChanges()
    {
        audManager.ResetAudioSettings();

        CancelSettingChanges();

        SceneManager.UnloadSceneAsync("Settings_Screen");
    }
}

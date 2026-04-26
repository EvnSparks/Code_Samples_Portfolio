using EasyTextEffects;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class StartMenu_UI : MonoBehaviour, IPersistance
{
    public static StartMenu_UI instance;

    [Header("UI References")]
    public GameObject[] screenReference; // 0 = startScreen, 1 = saveorloadScreen, 2 = SaveLoadIndicator
    public Button[] startuiButton; // 1. Continue Button, 2. Load Button, 3. New Game Button
    public TextMeshProUGUI saveloadText;
    public TextMeshProUGUI autosaveText;
    public GameObject dataConsent_UI;
    public TextMeshProUGUI saveloadtitleUI;
    public GameObject tutorial_UI;

    [Header("StartMenuState")]
    public bool isLoadMenu;

    [Header("Steam Analytics Checker")]
    public GameObject steamHandler;


    [Header("Internal Variables")]
    public bool firstTimeOnSave = true;
    private bool firstTimeOpen = true;
    private bool saveCounted = false;
    private int saveCount = 0;
    private string directory;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Debug.Log("More than one StartMenu_UI_Manager instance in scene!");
    }

    void Start()
    {
        directory = Application.persistentDataPath;

        if (GameManager.closeUI == true)
        {
            // This method occurs when we are loading into a game or overiding to start a new save
            screenReference[0].SetActive(false);
            firstTimeOpen = false;
        }

        Invoke(nameof(SetStartMenu), 0.1f); // Ensures the data is loaded before trying to set the menu correctly
    }

    public void NewGame()
    {
        // Taking advantage that the count on first open saves and counts 0 we can do the following to ensure proper start functionality - Evan
        if (saveCount == 0 || saveCount == 1 && firstTimeOpen == true)
        {
            // Lets just enter the game yup
            screenReference[0].SetActive(false);
            firstTimeOpen = false; 
            tutorial_UI.SetActive(true);
        }
        else
        {
            isLoadMenu = false;
            saveloadtitleUI.text = "Start New Game";
            screenReference[0].SetActive(false);
            screenReference[1].SetActive(true);
        }

        SetStartMenu(); // We should always count and set the save menu when starting a new game as the count might increase
        SoundManager.instance.PlayUISound(SoundManager.instance.buttonClickOn);
    }

    public void LoadGame()
    {
        SoundManager.instance.PlayUISound(SoundManager.instance.buttonClickOn);
        isLoadMenu = true;
        saveloadtitleUI.text = "Load Game";
        screenReference[0].SetActive(false);
        screenReference[1].SetActive(true);
    }

    public void ContinueGame()
    {
        SoundManager.instance.PlayUISound(SoundManager.instance.buttonClickOn);
        screenReference[0].SetActive(false);

        if (firstTimeOnSave)
        {
            tutorial_UI.SetActive(true);
        }
    }

    public void EnableStartScreen()
    {
        SoundManager.instance.PlayUISound(SoundManager.instance.buttonClickOn);

        if (saveCounted == false)
        {
            SetStartMenu();
        }

        screenReference[1].SetActive(false);
        screenReference[0].SetActive(true);
    }

    void SetStartMenu()
    {
        if (firstTimeOpen)
        {
            dataConsent_UI.SetActive(true);
        }
        DataConsent.instance.CheckIfConsentUpdateRequired();

        if (firstTimeOnSave && !firstTimeOpen && !screenReference[0].activeSelf && !screenReference[1].activeSelf)
        {
            tutorial_UI.SetActive(true);
        }

        // If we've already counted the save to be more than once we can skip this.
        if (saveCount <= 1)
        {
            saveCount = 0;

            for (int i = 0; i < 3; i++)
            {
                string filename = "FawnTheFloristSave" + (i + 1) + ".xml";

                if (filename != null)
                {
                    string filePath = Path.Combine(directory, filename);

                    if (System.IO.File.Exists(filePath))
                    {
                        saveCount++;
                    }
                }
            }

            if ((saveCount > 1) || (saveCount == 1 && firstTimeOpen == false))
            {
                // Enable all buttons
                startuiButton[0].interactable = true;
                startuiButton[1].interactable = true;
            }

            saveCounted = true;
        }
    }

    public IEnumerator AutoSaveAnimation()
    {
        // Datalog Stats & Steam Data Saved (NOTE DATA IS NOT SENT TO STEAM UNTIL QUIT!)
        Dataloger.SaveStats();
        if (steamHandler != null)
        {
            if (steamHandler.activeSelf)
            {
                SteamIntegration.instance.GeneralDataUpdate();
            }
        }

        // If it happens that the saving is happening at the same time don't show the indicator as it is confusing
        if (!screenReference[2].activeSelf)
        {
            autosaveText.text = "Auto-Saving...";
            screenReference[3].SetActive(true);
            autosaveText.GetComponent<TextEffect>().StartManualEffects();
            yield return new WaitForSeconds(1f);
        }
       
        screenReference[3].SetActive(false);
        autosaveText.GetComponent<TextEffect>().StopManualEffects();
    }

    public IEnumerator SaveGameAnimation()
    {
        SaveAndLoad.Instance.SaveGame();

        // Datalog Stats & Steam Data Saved (NOTE DATA IS NOT SENT TO STEAM UNTIL QUIT!)
        Dataloger.SaveStats();
        if (steamHandler != null)
        {
            if (steamHandler.activeSelf)
            {
                SteamIntegration.instance.GeneralDataUpdate();
            }
        }
        saveloadText.text = "Saving...";
        screenReference[2].SetActive(true);
        saveloadText.GetComponent<TextEffect>().StartManualEffects();
        yield return new WaitForSeconds(1f);

        screenReference[2].SetActive(false);
        saveloadText.GetComponent<TextEffect>().StopManualEffects();
    }

    public IEnumerator LoadGameanimation(int saveNumber, bool saveExist)
    {
        saveloadText.text = "Saving...";
        screenReference[2].SetActive(true);
        saveloadText.GetComponent<TextEffect>().StartManualEffects();
        yield return new WaitForSeconds(1f);

        if (saveExist)
        {
            saveloadText.text = "Loading...";
            yield return new WaitForSeconds(1f);
        }

        SaveAndLoad.Instance.SwitchSave(saveNumber); //Load the game new game 
    }

    public IEnumerator SaveQuitAnimation()
    {
        SaveAndLoad.Instance.SaveGame();

        // Datalog & Steam Analytics
        Dataloger.SaveStats();
        if (steamHandler != null)
        {
            if (steamHandler.activeSelf)
            {
                SteamIntegration.instance.GeneralDataUpdate();
                Steamworks.SteamUserStats.StoreStats(); // STORE STEAM STATS
            }
        }
        
        saveloadText.text = "Saving...";
        screenReference[2].SetActive(true);
        saveloadText.GetComponent<TextEffect>().StartManualEffects();
        yield return new WaitForSeconds(1f);

        screenReference[2].SetActive(false);
        saveloadText.GetComponent<TextEffect>().StopManualEffects();

        yield return new WaitForSeconds(0.5f);
        Application.Quit();
    }


    public void LoadData(GameData data) // save and load the current firstTime status of the save file for tutorial tracking
    {
        firstTimeOnSave = data.firstTimeOnSave;
        firstTimeOpen = data.firstTimeOpen;
    }

    public void SaveData(GameData data)
    {
        data.firstTimeOnSave = firstTimeOnSave;
        data.firstTimeOpen = firstTimeOpen;
    }
}

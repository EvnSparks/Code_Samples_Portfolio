using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Settings_UI : MonoBehaviour, ISettingsPersistance
{
    public Slider fpsCount;
    public TextMeshProUGUI fpsText;
    public Toggle vsyncToggle;
    public Toggle auto_SaveToggle;

    // Internal Variables
    private int fpsSaved = 60;
    private bool vsyncOn;
    private bool auto_save;

    private void Start()
    {
        Application.targetFrameRate = 60;
    }

    public void OpenAudioSettings()
    {
        Side_UI_Manager.instance.settings.SetActive(false);
        Side_UI_Manager.instance.settings_Audio.SetActive(true);
        SoundManager.instance.PlayUISound(SoundManager.instance.enterSettings); // SFX Switch
    }

    public void CloseAudioSettings()
    {
        Side_UI_Manager.instance.settings_Audio.SetActive(false);
        Side_UI_Manager.instance.settings.SetActive(true);
        SoundManager.instance.PlayUISound(SoundManager.instance.enterSettings); // SFX Switch
    }

    public void OpenCredits()
    {
        Side_UI_Manager.instance.creditsScrollRect.verticalNormalizedPosition = 1; //Reset Scroll View
        Side_UI_Manager.instance.settings.SetActive(false);
        Side_UI_Manager.instance.credits.SetActive(true);
        SoundManager.instance.PlayUISound(SoundManager.instance.enterSettings); // SFX Switch
    }

    public void ClosedCredits()
    {
        Side_UI_Manager.instance.credits.SetActive(false);
        Side_UI_Manager.instance.settings.SetActive(true);
        SoundManager.instance.PlayUISound(SoundManager.instance.enterSettings); // SFX Switch
    }

    // Graphics Settings

    public void OpenGraphics()
    {
        Side_UI_Manager.instance.settings.SetActive(false);
        Side_UI_Manager.instance.settings_Graphics.SetActive(true);
        SoundManager.instance.PlayUISound(SoundManager.instance.enterSettings); // SFX Switch
    }

    public void ClosedGraphics()
    {
        Side_UI_Manager.instance.settings_Graphics.SetActive(false);
        Side_UI_Manager.instance.settings.SetActive(true);
        SoundManager.instance.PlayUISound(SoundManager.instance.enterSettings); // SFX Switch
    }


    public void SetMaxFPS(float fps)
    {
        if (fps == 201)
        {
            fpsText.text = "Unlimited";
            Application.targetFrameRate = -1;
            fpsSaved = ((int)fps);
        }

        else
        {
            fpsText.text = (fps).ToString() + " FPS";
            Application.targetFrameRate = ((int)fps);
            fpsSaved = ((int)fps);
        }
    }

    public void SetVsync(bool vsync)
    {
        if (vsync)
        {
            QualitySettings.vSyncCount = 1;
            fpsCount.interactable = false;
            vsyncOn = true;
            fpsText.text = "Vsync";
        }

        else
        {
            QualitySettings.vSyncCount = 0;
            fpsCount.interactable = true;
            vsyncOn = false;

            if (fpsSaved == 201)
                fpsText.text = "Unlimited";
            else
                fpsText.text = (fpsSaved).ToString() + " FPS";
        }
    }

    public void SetAutoSave(bool autoSave)
    {
        if (autoSave)
        {
            auto_save = true;
        }
        else
        {
            auto_save = false;
        }
        SaveAndLoad.Instance.canAutosave = auto_save;
    }

    public void LoadData(SettingsData data)
    {
        fpsSaved = data.fps;
        vsyncOn = data.vsync;
        auto_save = data.auto_save;

        SetMaxFPS(fpsSaved);
        SetVsync(vsyncOn);
        SetAutoSave(auto_save);

        // Set UI
        fpsCount.value = fpsSaved;
        vsyncToggle.isOn = vsyncOn;
        auto_SaveToggle.isOn = auto_save;

        if (fpsSaved == 201)
            fpsText.text = "Unlimited";
        if (vsyncOn)
            fpsText.text = "Vsync";
    }

    public void SaveData(SettingsData data)
    {
        data.fps = fpsSaved;
        data.vsync = vsyncOn;
        data.auto_save = auto_save;
    }
}

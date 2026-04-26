using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using Unity.Audio;
using UnityEngine.Audio;
using TMPro;

public class SoundManager : MonoBehaviour, ISettingsPersistance
{
    [SerializeField] private AudioMixer audioMixer;

    public static SoundManager instance;

    [Header("Generic UI Button SFX")]
    public AudioClip buttonClickOn;
    public AudioClip buttonClickOff;

    [Header("Generic Shop Button SFX")]
    public AudioClip enterFlowerShop;
    public AudioClip enterUpgradeShop;
    public AudioClip enterSettings;
    [Tooltip("Exit SFX for flowershop, upgrade shop and settings")]
    public AudioClip exitSideBar;
    public AudioClip buttonUnlock;
    public AudioClip buttonPurchase;
    public AudioClip insufficientFunds;

    [Header("Expansion/Building Sound Effects")]
    public AudioClip expansionUnlock;
    public AudioClip expansionInsufficient;
    public AudioClip binToggle;
    public AudioClip shovelToggle;
    public AudioClip shovelMove;
    public AudioClip shovelRemove;

    [Header("Automation and NPCs")]
    public AudioClip automationPlace;
    public AudioClip automationClick;
    public AudioClip beeSound;
    public AudioClip snailSound;
    public AudioClip mothSound;
    [Header("Quest UI sounds")]
    public AudioClip openQuests;
    public AudioClip selectQuest;
    public AudioClip returnQuests;
    public AudioClip closeQuests;
    public AudioClip Notification;
    

    [Header("Audio Sources")]
    public AudioSource UISoundSource;

    [Header("Internal Values")]
    private float masterVolume = 1f; // We store this so when we unmute it goes to the set value intended by the player
    private float sfxVolume = 1f;
    private float uiVolume = 1f;
    private float bgmVolume = 0.5f;
    public bool isMuted = false;

    [Header("Audio UI")]
    public TextMeshProUGUI mVolumeTxt;
    public TextMeshProUGUI sVolumeTxt;
    public TextMeshProUGUI uVolumeTxt;
    public TextMeshProUGUI bVolumeTxt;

    public Slider mVolume;
    public Slider sVolume;
    public Slider uVolume;
    public Slider bVolume;
    public Toggle muVolume;


    public void PlayUISound(AudioClip audioToPlay)
    {
        UISoundSource.PlayOneShot(audioToPlay);
    }


    // Volume Controls
    public void SetMasterVolume(float level)
    {
        masterVolume = level;
        if (isMuted)
            audioMixer.SetFloat("masterVolume", -80f);
        else 
            audioMixer.SetFloat("masterVolume", Mathf.Log10(level) * 20f);

        mVolumeTxt.text = (Mathf.Round(level * 100)).ToString();
    }

    public void SetSFXVolume(float level)
    {
        sfxVolume = level;
        audioMixer.SetFloat("sfxVolume", Mathf.Log10(level) * 20f);
        sVolumeTxt.text = (Mathf.Round(level * 100)).ToString();
    }

    public void SetUISFX(float level)
    {
        uiVolume = level;
        audioMixer.SetFloat("uisfxVolume", Mathf.Log10(level) * 20f);
        uVolumeTxt.text = (Mathf.Round(level * 100)).ToString();
    }

    public void SetMusicVolume(float level)
    {
        bgmVolume = level;
        audioMixer.SetFloat("musicVolume", Mathf.Log10(level) * 20f);
        bVolumeTxt.text = (Mathf.Round(level * 100)).ToString();
    }

    public void MuteAllSound()
    {
        if (!muVolume.isOn)
        {
            audioMixer.SetFloat("masterVolume", Mathf.Log10(masterVolume) * 20f);
            isMuted = false;
        }
        else
        {
            audioMixer.SetFloat("masterVolume", -80f);
            isMuted = true;
        }
    }

    public void SetMuted(bool mute)
    {
        if (isMuted)
        {
            audioMixer.SetFloat("masterVolume", -80f);
            isMuted = true;
        }
        else
        {
            audioMixer.SetFloat("masterVolume", Mathf.Log10(masterVolume) * 20f);
            isMuted = false;
        }
    }

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Debug.Log("More than one Upgrade_UI instance in scene!");
    }

    public void LoadData(SettingsData data)
    {
        masterVolume = data.masterVolume;
        sfxVolume = data.sfxVolume;
        uiVolume = data.uiVolume;
        bgmVolume = data.bgmVolume;
        isMuted = data.muted;

        SetMasterVolume(masterVolume);
        SetSFXVolume(sfxVolume);
        SetUISFX(uiVolume);
        SetMusicVolume(bgmVolume);
        SetMuted(isMuted);


        // update slider and checkbox positions
        mVolume.value = masterVolume;
        sVolume.value = sfxVolume;
        uVolume.value = uiVolume;
        bVolume.value = bgmVolume;
        muVolume.isOn = isMuted;
    }

    public void SaveData(SettingsData data)
    {
        data.masterVolume = masterVolume;
        data.sfxVolume = sfxVolume;
        data.uiVolume = uiVolume;
        data.bgmVolume = bgmVolume;
        data.muted = isMuted;
    }
}

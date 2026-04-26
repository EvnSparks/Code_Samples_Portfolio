using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class DataConsent : MonoBehaviour, ISettingsPersistance
{
    public static DataConsent instance;

    [Header("UI References")]
    public GameObject dataConsent_UI;
    public GameObject data_Collect_StartScreen;
    public GameObject collectedInfoScreen;
    public GameObject privacyPolicy;

    [Header("Consent Status")]
    public bool consentToDataCollection = false;
    public bool consentFormRequiresUpdate = false;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Debug.Log("More than one DataConsent instance in scene!");
    }

    public void OpenDataConsent()
    {
        SoundManager.instance.PlayUISound((SoundManager.instance.buttonClickOn));
        dataConsent_UI.SetActive(true);
    }

    public void CheckIfConsentUpdateRequired()
    {
        if (consentFormRequiresUpdate)
        {
            SoundManager.instance.PlayUISound((SoundManager.instance.buttonClickOn));
            dataConsent_UI.SetActive(true);
        }
    }

    public void MoreInfo()
    {
        SoundManager.instance.PlayUISound((SoundManager.instance.buttonClickOn));
        data_Collect_StartScreen.SetActive(false);
        privacyPolicy.SetActive(false);
        collectedInfoScreen.SetActive(true);
    }

    public void PrivacyPolicy()
    {
        SoundManager.instance.PlayUISound((SoundManager.instance.buttonClickOn));
        Side_UI_Manager.instance.privacyScrollRect.verticalNormalizedPosition = 1; //Reset Scroll View
        data_Collect_StartScreen.SetActive(false);
        collectedInfoScreen.SetActive(false);
        privacyPolicy.SetActive(true);    
    }

    public void AgreeToCollection()
    {
        SoundManager.instance.PlayUISound((SoundManager.instance.buttonClickOn));
        dataConsent_UI.SetActive(false);
        
        if (!consentToDataCollection)
        {
            consentToDataCollection = true;
            consentFormRequiresUpdate = false;
            Dataloger.instance.SetUpDataCollection();
            CurrencyLog.Instance.SetUpDataCollection();
            SaveAndLoad.Instance.SaveGame(); // save game to lock in this decision
        }
    }

    public void DisagreeToCollection()
    {
        SoundManager.instance.PlayUISound((SoundManager.instance.buttonClickOff));
        consentToDataCollection = false;
        consentFormRequiresUpdate = false;
        dataConsent_UI.SetActive(false);
        SaveAndLoad.Instance.SaveGame();
    }

    public void LoadData(SettingsData data)
    {
        consentToDataCollection = data.consentToDataCollection;
        consentFormRequiresUpdate = data.consentFormNeedsUpdate;
        Dataloger.instance.SetUpDataCollection();
    }

    public void SaveData(SettingsData data)
    {
        data.consentToDataCollection = consentToDataCollection;
        data.consentFormNeedsUpdate = consentFormRequiresUpdate;
    }

}

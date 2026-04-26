using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;
using System.IO;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using DG.Tweening;

public class Side_UI_Manager : MonoBehaviour, IOnScreenClick
{
    public static Side_UI_Manager instance;
    [Header("Automation Pop_Up UI references")]
    public GameObject[] flowerPopUpUI; //name, sprite, time, water clicks, sell price, blue bloomie gain, pink bloomie gain, flower description, pop-up gameobject
    public GameObject[] automationPopUpUI; //name, sprite, energy, speed, range, rest, description, pop-up gameobject

    [Header("Menus")]
    public GameObject flowerShop;
    public GameObject upgradeShop;
    public GameObject settings;
    public GameObject settings_Audio;
    public GameObject settings_Graphics;
    public GameObject credits;
    public GameObject helpMenu;
    public GameObject shovel_PopUp;
    public GameObject bin_PopUp;
    public GameObject arrow_Button;
    public bool isSliding = false;

    [Header("BuildMode_UI")]
    public GameObject switchBuildMode;

    [Header("ScrollRects")]
    public ScrollRect flowerShopRect;
    public ScrollRect creditsScrollRect;
    public ScrollRect privacyScrollRect;
    public ScrollRect helpMenuScrollRect;

    [Header("HighlightButtonUI")]
    public GameObject flowerSideButton;
    public GameObject upgradeSideButton;
    public GameObject settingsSideButton;
    private Color32 highlight_Button = new (255, 220, 121, 255); //TEMP
    public GameObject selected_Button;
    

    [Header("Datalogging")]
    public Datamessagesender uploader;
    private string webhookUrl = "https://discord.com/api/webhooks/1400815112809615471/uj0ltAFMQrkHc_E1zdBpDhQRGY42zD4y4FtZby7q6_Ifi1TGGrZIP93nrMNLrqUti8zH";
    private string logPath;

    private enum UIReference 
    {
        FlowerShop, UpgradeShop, SettingsMenu, HelpMenu,
    }

    [Header("PositionChecks")]
    public bool IsOut = false;
    public Vector2 originalPosition;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Debug.Log("More than one Side_UI_Manager instance in scene!");
    }

    void Start()
    {
        logPath = Path.Combine(Application.persistentDataPath, "GameLog.txt");
    }
    public void Update()
    {
        originalPosition = transform.localPosition; // Should we be assigning this every frame? - Evan
    }
    public void SlideMove()
    {
        if (isSliding)
            return; 

        isSliding = true;

        if (!IsOut)
        {
            if (switchBuildMode.activeSelf)
            {
                switchBuildMode.transform.DOLocalMove(new Vector2(81, 71.15f), 0.15f).SetEase(Ease.InBack).OnComplete(() =>
                {
                    switchBuildMode.SetActive(false);
                    this.transform.DOLocalMove(new Vector2(originalPosition.x - 360, originalPosition.y), 0.1f).SetEase(Ease.Flash).OnComplete(() =>
                    {
                        isSliding = false;
                        IsOut = true;
                        originalPosition = transform.localPosition;
                        arrow_Button.transform.localRotation = Quaternion.Euler(0, 0, 0);
                    });
                });
            }
            else
            {
                this.transform.DOLocalMove(new Vector2(originalPosition.x - 360, originalPosition.y), 0.1f).SetEase(Ease.Flash).OnComplete(() =>
                {
                    isSliding = false;
                    IsOut = true;
                    originalPosition = transform.localPosition;
                    arrow_Button.transform.localRotation = Quaternion.Euler(0, 0, 0);
                });
            }
        }
        else
        {
            this.transform.DOLocalMove(new Vector2(originalPosition.x + 360, originalPosition.y), 0.1f).SetEase(Ease.Flash).OnComplete(() =>
            {
                isSliding = false;
                IsOut = false;
                originalPosition = transform.localPosition;
                arrow_Button.transform.localRotation = Quaternion.Euler(0, 0, 180);

                if (switchBuildMode.activeSelf)
                {
                    switchBuildMode.transform.DOLocalMove(new Vector2(-74.4f, 71.15f), 0.3f).SetEase(Ease.OutBack);
                }
            });
        }
    }

    public void ArrowButton()
    {
        if (IsOut)
        {
            SlideClose();
        }
        else
        {
            if (selected_Button == null)
            {
                MoveSideUI(UIReference.FlowerShop);
            }
            else
            {
                if (selected_Button == flowerSideButton)
                {
                    MoveSideUI(UIReference.FlowerShop);
                }
                else if (selected_Button == upgradeSideButton)
                {
                    MoveSideUI(UIReference.UpgradeShop);
                }
                else if (selected_Button == settingsSideButton)
                {
                    MoveSideUI(UIReference.SettingsMenu);
                }
            }
        }
    }

    // Function that only closes the side menu
    public void SlideClose()
    {
        if (IsOut)
        {
            SlideMove();
            SoundManager.instance.PlayUISound(SoundManager.instance.exitSideBar); // SFX Close

            if (selected_Button != null)
                selected_Button.GetComponent<Image>().color = Color.white;
        }
    }

    public void OnScreenClick()
    {
        SlideClose();
    }
    
    void MoveSideUI(UIReference UIRefNum)
    {
        // Prevents the player being able to be in build mode whilst interacting with UI
        if (CursorDrag.instance.inBuildMode)
            CursorDrag.instance.SetBuildMode(false);

        if (IsOut)
        {
            switch (UIRefNum)
            {
                case UIReference.FlowerShop:
                    if (flowerShop.activeSelf)
                    {
                        SlideMove();
                        SoundManager.instance.PlayUISound(SoundManager.instance.exitSideBar); // SFX Close
                        flowerSideButton.GetComponent<Image>().color = Color.white; // Deselect Button
                    }
                    else
                    {
                        flowerShopRect.verticalNormalizedPosition = 1; // Reset scroll window
                        CloseAllMenus();
                        flowerShop.SetActive(true);
                        CheckHighlightButton(flowerSideButton); // Check and highlight button
                        SoundManager.instance.PlayUISound(SoundManager.instance.enterFlowerShop); // SFX Enter

                    }
                    break;

                case UIReference.UpgradeShop:
                    if (upgradeShop.activeSelf)
                    {
                        SlideMove();
                        upgradeSideButton.GetComponent<Image>().color = Color.white; // Deselect Button
                        SoundManager.instance.PlayUISound(SoundManager.instance.exitSideBar); // SFX Close
                    }
                    else
                    {
                        CloseAllMenus();
                        upgradeShop.SetActive(true);
                        CheckHighlightButton(upgradeSideButton); // Check and highlight button
                        SoundManager.instance.PlayUISound(SoundManager.instance.enterUpgradeShop); // SFX Enter
                    }
                    break;

                case UIReference.SettingsMenu: 
                    if (settings.activeSelf || settings_Audio.activeSelf)
                    {
                        SlideMove();
                        settingsSideButton.GetComponent<Image>().color = Color.white; // Deselect Button
                        SoundManager.instance.PlayUISound(SoundManager.instance.exitSideBar); // SFX Close
                    }
                    else
                    {
                        CloseAllMenus();
                        settings.SetActive(true);
                        CheckHighlightButton(settingsSideButton); // Check and highlight button
                        SoundManager.instance.PlayUISound(SoundManager.instance.enterSettings); // SFX Switch
                    }
                    break;

                case UIReference.HelpMenu:
                    if (helpMenu.activeSelf)
                    {
                        SlideMove();
                        SoundManager.instance.PlayUISound(SoundManager.instance.exitSideBar); // SFX Close
                    }
                    else
                    {
                        helpMenuScrollRect.verticalNormalizedPosition = 1;
                        CloseAllMenus();
                        helpMenu.SetActive(true);
                        De_HighlightButton();
                        SoundManager.instance.PlayUISound(SoundManager.instance.enterSettings); // SFX Switch
                    }
                    break;

                default:
                        Debug.Log("Something has gone wrong. This UI reference does not exist");
                    break;
            }
        }
        else
        {
            switch (UIRefNum)
            {
                case UIReference.FlowerShop:
                    // Update the shop correctly to unlock items when level is reached
                    if (flowerShop.activeSelf)
                        flowerShop.SetActive(false);

                    flowerShopRect.verticalNormalizedPosition = 1; // Reset scroll window
                    CloseAllMenus();
                    flowerShop.SetActive(true);
                    CheckHighlightButton(flowerSideButton); // Highlight Button
                    SoundManager.instance.PlayUISound(SoundManager.instance.enterFlowerShop); // SFX Open
                    SlideMove();
                    break;
                
                case UIReference.UpgradeShop:
                    // Update the shop correctly to unlock items when level is reached
                    if (upgradeShop.activeSelf)
                        upgradeShop.SetActive(false);

                    CloseAllMenus();
                    upgradeShop.SetActive(true);
                    CheckHighlightButton(upgradeSideButton);  // Highlight Button
                    SoundManager.instance.PlayUISound(SoundManager.instance.enterUpgradeShop); // SFX Open
                    SlideMove();
                    break;

                case UIReference.SettingsMenu:
                    CloseAllMenus();
                    settings.SetActive(true);
                    CheckHighlightButton(settingsSideButton);  // Highlight Button
                    SoundManager.instance.PlayUISound(SoundManager.instance.enterSettings); // SFX Open
                    SlideMove();
                    break;

                case UIReference.HelpMenu:
                    helpMenuScrollRect.verticalNormalizedPosition = 1;
                    CloseAllMenus();
                    helpMenu.SetActive(true);
                    De_HighlightButton();
                    SoundManager.instance.PlayUISound(SoundManager.instance.enterSettings); // SFX Open
                    SlideMove();
                    break;

                default:
                    Debug.Log("Something has gone wrong. This UI reference does not exist");
                    break;
            }
        }
    }
    public void OpenShop()
    {
        MoveSideUI(UIReference.FlowerShop);
    }
    public void OpenQuest()
    {
        MoveSideUI(UIReference.UpgradeShop);
    }
    public void OpenSettings()
    {
        MoveSideUI(UIReference.SettingsMenu);
    }

    public void OpenHelpMenu()
    {
        MoveSideUI(UIReference.HelpMenu);
    }

    public void SaveGameButton()
    {
        SoundManager.instance.PlayUISound(SoundManager.instance.buttonClickOn);
        StartCoroutine(StartMenu_UI.instance.SaveGameAnimation());
    }

    public void CloseAllMenus()
    {
        helpMenu.SetActive(false);
        settings.SetActive(false);
        settings_Audio.SetActive(false);
        settings_Graphics.SetActive(false);
        credits.SetActive(false);
        upgradeShop.SetActive(false);
        flowerShop.SetActive(false);
    }


    public void Exitgame()
    {
        SoundManager.instance.PlayUISound(SoundManager.instance.exitSideBar);
        

        if (DataConsent.instance.consentToDataCollection)
        {
            StartCoroutine(StartMenu_UI.instance.SaveGameAnimation());
            int coins = SimpleCurrencyManager.Instance.coins;
            int blueCoins = SimpleCurrencyManager.Instance.blueCoins;
            int pinkCoins = SimpleCurrencyManager.Instance.pinkCoins;
            Dataloger.Log($"Coins Remaining,{coins}");
            Dataloger.Log($"BlueCoins Remaining,{blueCoins}");
            Dataloger.Log($"PinkCoins Remaining,{pinkCoins}");
            Dataloger.Log($"Exit Save, SaveNum, {GameManager.saveNum}");
            Dataloger.Log("Quit Game");
            StartCoroutine(Dataloger.FlushAndQuit());
            StartCoroutine(SendLogFile());
        }
        else
        {
            StartCoroutine(StartMenu_UI.instance.SaveQuitAnimation());
        }
    }

    private void CheckHighlightButton(GameObject selectedShop)
    {
        if (selected_Button == null)
        {
            selected_Button = selectedShop;
            selectedShop.GetComponent<Image>().color = highlight_Button;
        }
        else
        {
            selected_Button.GetComponent<Image>().color = Color.white;
            selected_Button = selectedShop;
            selectedShop.GetComponent<Image>().color = highlight_Button;
        }
    }

    private void De_HighlightButton()
    {
        if (selected_Button != null)
            selected_Button.GetComponent<Image>().color = Color.white;
    }


    private IEnumerator SendLogFile()
    {
        string logPath = Dataloger.logPath;
        if (File.Exists(logPath))
        {
            yield return new WaitForSeconds(0.1f);

            byte[] fileData = File.ReadAllBytes(logPath);

            WWWForm formLog = new WWWForm();
            formLog.AddBinaryData("file", fileData, "GameLog.csv", "text/csv");

            using (UnityWebRequest www = UnityWebRequest.Post(webhookUrl, formLog))
            {
                yield return www.SendWebRequest();
                if (www.result != UnityWebRequest.Result.Success)
                    Debug.LogError("Upload GameLog.csv failed: " + www.error +
                                   "\nResponse: " + www.downloadHandler.text);
                else
                    Debug.Log("GameLog.csv upload success! Response: " + www.downloadHandler.text);
            }

            yield return new WaitForSeconds(0.1f);
        }
        else
        {
            Debug.LogError("GameLog.csv not found at path: " + logPath);
        }

        if (File.Exists(Dataloger.summaryPath))
        {
            yield return new WaitForSeconds(0.1f);

            byte[] summaryData = File.ReadAllBytes(Dataloger.summaryPath);

            WWWForm formSummary = new WWWForm();
            formSummary.AddBinaryData("file", summaryData, "Summary.csv", "text/csv");

            using (UnityWebRequest www = UnityWebRequest.Post(webhookUrl, formSummary))
            {
                yield return www.SendWebRequest();

                if (www.result != UnityWebRequest.Result.Success)
                    Debug.LogError("Upload Summary.csv failed: " + www.error +
                                   "\nResponse: " + www.downloadHandler.text);
                else
                    Debug.Log("Summary.csv upload success! Response: " + www.downloadHandler.text);
            }

            yield return new WaitForSeconds(0.1f);
        }
        else
        {
            Debug.LogWarning("Summary.csv not found: " + Dataloger.summaryPath);
        }

        string currencyPath = Path.Combine(Application.persistentDataPath, "CurrencyLog.csv");
        if (File.Exists(currencyPath))
        {
            yield return new WaitForSeconds(0.1f);

            byte[] currencyData = File.ReadAllBytes(currencyPath);

            WWWForm formCurrency = new WWWForm();
            formCurrency.AddBinaryData("file", currencyData, "CurrencyLog.csv", "text/csv");

            using (UnityWebRequest www = UnityWebRequest.Post(webhookUrl, formCurrency))
            {
                yield return www.SendWebRequest();

                if (www.result != UnityWebRequest.Result.Success)
                    Debug.LogError("Upload CurrencyLog.csv failed: " + www.error +
                                   "\nResponse: " + www.downloadHandler.text);
                else
                    Debug.Log("CurrencyLog.csv upload success! Response: " + www.downloadHandler.text);
            }
        }
        else
        {
            Debug.LogWarning("CurrencyLog.csv not found: " + currencyPath);
        }

        yield return null;
        Application.Quit();
    }
}

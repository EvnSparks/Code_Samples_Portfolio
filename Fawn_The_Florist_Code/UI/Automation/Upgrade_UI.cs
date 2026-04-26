using DG.Tweening;
using EasyTextEffects;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Upgrade_UI : MonoBehaviour, IOnScreenClick
{
    [Header("PopUp UI Reference")]
    public TextMeshProUGUI name_UI;
    public Image sprite_UI;
    public TextMeshProUGUI current_Energy;
    public TextMeshProUGUI next_Energy;
    public TextMeshProUGUI current_Speed;
    public TextMeshProUGUI next_Speed;
    public TextMeshProUGUI current_Range;
    public TextMeshProUGUI next_Range;
    public TextMeshProUGUI current_RestTime;
    public TextMeshProUGUI next_RestTime;
    public TextMeshProUGUI levelInfo;
    public GameObject upgrade_PopupUI;
    public GameObject upgrade_Button;

    [Header("Upgrade Cost Reference")]
    public TextMeshProUGUI coinCost;
    public TextMeshProUGUI blueBloomieCost;
    public TextMeshProUGUI pinkBloomieCost;
    public VerticalLayoutGroup currencyGroup;

    [Header("Layout Reference")]
    public VerticalLayoutGroup informationArea;

    [Header("General UI References")]
    public AutomationUpgrades objectToUpgrade;
    public Automation_UI objectUIReference;
    public static Upgrade_UI instance;

    [Header("Automation References")]
    public SnapPoint grid;
    public bool isFailedPurchasePlaying = false;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Debug.Log("More than one Upgrade_UI instance in scene!");
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(1) && upgrade_PopupUI.activeSelf)
        {
            Debug.Log("NOT PLAYING THIS RIGHT?");
            Close();
        }
    }
    public void OnScreenClick() // this is bad practices, the UI was being closed the first time it is clicked, this workaround prevents it from closing the first time.
    {
        if (objectUIReference != null)
            if (objectUIReference.UILocked)
            {
                objectUIReference.UILocked = false;
            }
            else
            {
                Close();
            }
    }

    public void Close()
    {
        if (upgrade_PopupUI.activeSelf)
        {
            SoundManager.instance.PlayUISound((SoundManager.instance.buttonClickOff));
            upgrade_PopupUI.SetActive(false);
            // Disable all automation radius visuals on the grid
            AutomationUpgrades[] allAutomation = grid.GetComponentsInChildren<AutomationUpgrades>();
            foreach (AutomationUpgrades automation in allAutomation)
            {
                automation.HideRadius();
            }
        }
    }

    public void Upgrade()
    {
        if (objectToUpgrade.CurrentLevel + 1 < 5)
        {
            if (SimpleCurrencyManager.Instance.TryPurchase(objectToUpgrade.NextStats().coinUpgradeCost, objectToUpgrade.NextStats().blueUpgradeCost,
                objectToUpgrade.NextStats().pinkUpgradeCost))
            {
                objectToUpgrade.CurrentLevel++;
                Debug.Log("Level is now: " + objectToUpgrade.CurrentLevel);

                if (objectToUpgrade.CurrentLevel == 1)
                    SteamAchievement.instance.UnlockAchievement("Harty_Snack_Achievement");

                switch (objectToUpgrade.stateMachine)
                {
                    case Bee:
                        QuestManager.instance.checkQuestComplete_Type_AutomationLevel(objectToUpgrade.CurrentLevel+1, QuestCreation.AutomationUpgradeType.Bee);
                        SoundManager.instance.PlayUISound(SoundManager.instance.beeSound);
                        break;
                    case Snail:
                        QuestManager.instance.checkQuestComplete_Type_AutomationLevel(objectToUpgrade.CurrentLevel+1, QuestCreation.AutomationUpgradeType.Snail);
                        SoundManager.instance.PlayUISound(SoundManager.instance.snailSound);
                        break;
                    case Moth:
                        QuestManager.instance.checkQuestComplete_Type_AutomationLevel(objectToUpgrade.CurrentLevel+1, QuestCreation.AutomationUpgradeType.Moth);
                        SoundManager.instance.PlayUISound(SoundManager.instance.mothSound);
                        break;

                }

                objectUIReference.UpdatePopupUI();
                QuestManager.instance.checkQuestComplete_Type_Upgrade();
                CheckIfMaxLevel();

                // Forces the layout to update text layout properly!
                LayoutRebuilder.ForceRebuildLayoutImmediate(informationArea.transform as RectTransform);
                LayoutRebuilder.ForceRebuildLayoutImmediate(currencyGroup.transform as RectTransform);

                // Resize the automation radius
                if (objectToUpgrade != null)
                {
                    objectToUpgrade.ShowRadius(); //rebuilds the radius circle
                }
            }
            else
            {
                SoundManager.instance.PlayUISound(SoundManager.instance.insufficientFunds); // Play SFX to deny

                if (!isFailedPurchasePlaying)
                {
                    StartCoroutine(FailedPurchaseAnimation(SimpleCurrencyManager.Instance.isEnoughCoins, SimpleCurrencyManager.Instance.isEnoughBlueBloomies, 
                        SimpleCurrencyManager.Instance.isEnoughPinkBloomies));
                }
            }
        }
    }

    public void CheckIfMaxLevel()
    {
        if (objectToUpgrade.CurrentLevel + 1 != 5)
        {
            levelInfo.text = "Level " + (objectToUpgrade.CurrentLevel + 1).ToString() + " -> " + (objectToUpgrade.CurrentLevel + 2).ToString();
        }
        else
        {
            levelInfo.text = "MAX LEVEL";
            upgrade_Button.GetComponent<Button>().interactable = false;

            // Max Level Achivement Check
            switch (objectToUpgrade.stateMachine)
            {
                case Bee:
                    SteamAchievement.instance.UnlockAchievement("Max_Bee_Ach");
                    break;
                case Snail:
                    SteamAchievement.instance.UnlockAchievement("Max_Snail_Ach");
                    break;
                case Moth:
                    SteamAchievement.instance.UnlockAchievement("Max_Moth_Ach");
                    break;

            }
        }
    }

    // Button Animations
    private IEnumerator FailedPurchaseAnimation(bool isEnoughCoins, bool isEnoughBlueBloomies, bool isEnoughPinkBloomies)
    {
        isFailedPurchasePlaying = true;
        upgrade_Button.transform.DOShakePosition(1f);
        int flashes = 2;

        if (!isEnoughCoins)
            coinCost.GetComponent<TextEffect>().StartManualEffects();
        if (!isEnoughBlueBloomies)
            blueBloomieCost.GetComponent<TextEffect>().StartManualEffects();
        if (!isEnoughPinkBloomies)
            pinkBloomieCost.GetComponent<TextEffect>().StartManualEffects();


        while (flashes != 0)
        {
            if (!isEnoughCoins)
            {
                if (flashes == 1)
                    coinCost.GetComponent<TextEffect>().StopAllEffects();

                if (blueBloomieCost.color == Color.red)
                    blueBloomieCost.color = Color.black;
                else
                    coinCost.color = Color.red;
            }

            if (!isEnoughBlueBloomies)
            {
                if (flashes == 1)
                    blueBloomieCost.GetComponent<TextEffect>().StopAllEffects();

                if (blueBloomieCost.color == Color.red)
                    blueBloomieCost.color = Color.black;
                else
                    blueBloomieCost.color = Color.red;
            }

            if (!isEnoughPinkBloomies)
            {
                if (flashes == 1)
                    pinkBloomieCost.GetComponent<TextEffect>().StopAllEffects();

                if (pinkBloomieCost.color == Color.red)
                    pinkBloomieCost.color = Color.black;
                else
                    pinkBloomieCost.color = Color.red;
            }

            flashes -= 1;

            if (flashes == 0)
            {
                coinCost.color = Color.black;
                blueBloomieCost.color = Color.black;
                pinkBloomieCost.color = Color.black;
                isFailedPurchasePlaying = false;
                yield break;
            }
            yield return new WaitForSeconds(1f);
        }
    }
}

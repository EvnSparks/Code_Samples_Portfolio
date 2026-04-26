using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Automation_UI : MonoBehaviour
{
    /// <summary>
    /// Attach to Automation Prefab, when automation home is clicked activate the upgrade pop-up UI.
    /// </summary>

    [Header("Automation References")]
    private AutomationUpgrades thisUpgradeInfo;
    private MoneySpawn thisMoneySpawn;

    [Header("Common Strings")]
    private string empty = "";
    private string connector = "-> ";

    public bool UILocked { get; set; } = false;

    private void Start()
    {
        thisUpgradeInfo = GetComponent<AutomationUpgrades>();
        thisMoneySpawn = GetComponent<MoneySpawn>();

        if (thisUpgradeInfo == null || thisMoneySpawn == null)
        {
            Debug.Log("No AutomationUpgrades or MoneySpawn Script attached/found on this automation prefab!");
        }
    }

    private void OnMouseDown()
    {
        // Play SFX
        if(!Upgrade_UI.instance.upgrade_PopupUI.activeSelf)
            SoundManager.instance.PlayUISound(SoundManager.instance.automationClick);
        if (CursorDrag.instance.draggedObject == null)
        {
            // Lets check if we have hit UI or something else to prevent activating the upgrade automation
            if (!EventSystem.current.IsPointerOverGameObject())
            {
                // Pass the prefab information to the upgrade UI
                Upgrade_UI.instance.objectToUpgrade = thisUpgradeInfo;
                Upgrade_UI.instance.objectUIReference = this;

                Upgrade_UI.instance.upgrade_Button.GetComponent<Button>().interactable = true; // Keeps code clean + not much of a performance hit. Disables in next line if needed.
                Upgrade_UI.instance.CheckIfMaxLevel();

                Upgrade_UI.instance.sprite_UI.sprite = thisMoneySpawn.sprite;

                UpdatePopupUI();

                if (!Upgrade_UI.instance.upgrade_PopupUI.activeSelf)
                {
                    Upgrade_UI.instance.upgrade_PopupUI.SetActive(true);
                }

                // Forces the layout to update text layout properly!
                LayoutRebuilder.ForceRebuildLayoutImmediate(Upgrade_UI.instance.informationArea.transform as RectTransform);
                LayoutRebuilder.ForceRebuildLayoutImmediate(Upgrade_UI.instance.currencyGroup.transform as RectTransform);

                // disable the automation radius on all plots
                AutomationUpgrades[] allAutomation = Upgrade_UI.instance.grid.GetComponentsInChildren<AutomationUpgrades>();
                foreach (AutomationUpgrades automation in allAutomation)
                {
                    automation.HideRadius();
                }

                // Enable the automation radius on this specific automation
                if (thisUpgradeInfo != null)
                {
                    thisUpgradeInfo.ShowRadius();
                }
                UILocked = true;
            }
        }
    }

    public void UpdatePopupUI()
    {
        Upgrade_UI.instance.name_UI.text = thisMoneySpawn.name + " Level " + (thisUpgradeInfo.CurrentLevel + 1).ToString();

        // Update the UI variables
        if (thisUpgradeInfo.CurrentLevel + 1 == 5)
        {
            UpdateCurrentValues();

            Upgrade_UI.instance.next_Energy.text = empty;
            Upgrade_UI.instance.next_Speed.text = empty;
            Upgrade_UI.instance.next_Range.text = empty;
            Upgrade_UI.instance.next_RestTime.text = empty;

            // Upgrade Cost Updates
            Upgrade_UI.instance.coinCost.text = "---";
            Upgrade_UI.instance.blueBloomieCost.text = "---";
            Upgrade_UI.instance.pinkBloomieCost.text = "---";
        }
        else
        {
            UpdateCurrentValues();
            UpdateNextValues();
        }
    }

    private void UpdateCurrentValues()
    {
        Upgrade_UI.instance.current_Energy.text = thisUpgradeInfo.CurrentStats().maxEnergy.ToString();
        Upgrade_UI.instance.current_Speed.text = thisUpgradeInfo.CurrentStats().moveSpeed.ToString();
        Upgrade_UI.instance.current_Range.text = thisUpgradeInfo.CurrentStats().maxRoamRange.ToString();
        Upgrade_UI.instance.current_RestTime.text = thisUpgradeInfo.CurrentStats().restTime.ToString();
    }

    private void UpdateNextValues()
    {
        Upgrade_UI.instance.next_Energy.text = connector + thisUpgradeInfo.NextStats().maxEnergy.ToString();
        Upgrade_UI.instance.next_Speed.text = connector + thisUpgradeInfo.NextStats().moveSpeed.ToString();
        Upgrade_UI.instance.next_Range.text = connector + thisUpgradeInfo.NextStats().maxRoamRange.ToString();
        Upgrade_UI.instance.next_RestTime.text = connector + thisUpgradeInfo.NextStats().restTime.ToString();

        // Upgrade Cost Updates
        Upgrade_UI.instance.coinCost.text = thisUpgradeInfo.NextStats().coinUpgradeCost.ToString();
        Upgrade_UI.instance.blueBloomieCost.text = thisUpgradeInfo.NextStats().blueUpgradeCost.ToString();
        Upgrade_UI.instance.pinkBloomieCost.text = thisUpgradeInfo.NextStats().pinkUpgradeCost.ToString();
    }

}

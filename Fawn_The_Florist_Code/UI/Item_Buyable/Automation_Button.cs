using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Automation_Button : Buyable_Item, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Layout Group References")]
    public VerticalLayoutGroup autoinfopopup;

    public override void Awake()
    {
        base.Awake();
    }

    void Start()
    {
        autoInfo = itemPrefab.GetComponent<AutomationUpgrades>();
    }


    public void OnPointerEnter(PointerEventData eventData)
    {
        if (isUnlocked)
        {
            UpdateAutomationPopup();
        }
        else
        {
            Side_UI_Manager.instance.automationPopUpUI[0].GetComponent<TextMeshProUGUI>().text = "???";
            Side_UI_Manager.instance.automationPopUpUI[6].GetComponent<TextMeshProUGUI>().text = "???";
            Side_UI_Manager.instance.automationPopUpUI[1].GetComponent<Image>().sprite = itemSprite;
            Side_UI_Manager.instance.automationPopUpUI[1].GetComponent<Image>().color = Color.black;

            Side_UI_Manager.instance.automationPopUpUI[2].GetComponent<TextMeshProUGUI>().text = ": ? ";
            Side_UI_Manager.instance.automationPopUpUI[3].GetComponent<TextMeshProUGUI>().text = ": ? ";
            Side_UI_Manager.instance.automationPopUpUI[4].GetComponent<TextMeshProUGUI>().text = ": ? ";
            Side_UI_Manager.instance.automationPopUpUI[5].GetComponent<TextMeshProUGUI>().text = ": ? ";
            Side_UI_Manager.instance.automationPopUpUI[6].GetComponent<TextMeshProUGUI>().text = ": ? ";
        }

        Side_UI_Manager.instance.automationPopUpUI[7].SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Side_UI_Manager.instance.automationPopUpUI[7].SetActive(false);
    }

    public override void UnlockButton()
    {
        base.UnlockButton();

        if (Side_UI_Manager.instance.automationPopUpUI[7].activeSelf)
        {
            UpdateAutomationPopup();
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(autoinfopopup.transform as RectTransform);
    }

    void UpdateAutomationPopup()
    {
        Side_UI_Manager.instance.automationPopUpUI[0].GetComponent<TextMeshProUGUI>().text = itemName;
        Side_UI_Manager.instance.automationPopUpUI[6].GetComponent<TextMeshProUGUI>().text = itemDescription;
        Side_UI_Manager.instance.automationPopUpUI[1].GetComponent<Image>().sprite = itemSprite;
        Side_UI_Manager.instance.automationPopUpUI[1].GetComponent<Image>().color = Color.white;

        Side_UI_Manager.instance.automationPopUpUI[2].GetComponent<TextMeshProUGUI>().text = ": " + autoInfo.CurrentStats().maxEnergy.ToString();
        Side_UI_Manager.instance.automationPopUpUI[3].GetComponent<TextMeshProUGUI>().text = ": " + autoInfo.CurrentStats().moveSpeed.ToString();
        Side_UI_Manager.instance.automationPopUpUI[4].GetComponent<TextMeshProUGUI>().text = ": " + autoInfo.CurrentStats().maxRoamRange.ToString();
        Side_UI_Manager.instance.automationPopUpUI[5].GetComponent<TextMeshProUGUI>().text = ": " + autoInfo.CurrentStats().restTime.ToString();
    }
}

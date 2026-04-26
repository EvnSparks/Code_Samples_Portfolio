using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
public class Seed_Button : Buyable_Item, IPointerEnterHandler, IPointerExitHandler
{
    // Internal Variables
    private float growthTimeSeconds;
    private float growthTimeMinutes;

    [Header("Layout Group References")]
    public VerticalLayoutGroup flowerinfopopup;

    public override void Awake()
    {
        base.Awake();
    }

    void Start()
    {
        bushInfo = itemPrefab.GetComponent<FlowerBush>();
    }

    // The following is done to allow scroll to function normally as event system can override it preventing scroll while hovering.
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (isUnlocked)
        {
            UpdateFlowerPopup();
        }

        else
        {
            Side_UI_Manager.instance.flowerPopUpUI[0].GetComponent<TextMeshProUGUI>().text = "???";
            Side_UI_Manager.instance.flowerPopUpUI[7].GetComponent<TextMeshProUGUI>().text = "???";
            Side_UI_Manager.instance.flowerPopUpUI[1].GetComponent<Image>().sprite = itemSprite;
            Side_UI_Manager.instance.flowerPopUpUI[1].GetComponent<Image>().color = Color.black;

            Side_UI_Manager.instance.flowerPopUpUI[2].GetComponent<TextMeshProUGUI>().text = ": " + "?" + "m:" + "?s";
            Side_UI_Manager.instance.flowerPopUpUI[3].GetComponent<TextMeshProUGUI>().text = ": ? ";
            Side_UI_Manager.instance.flowerPopUpUI[4].GetComponent<TextMeshProUGUI>().text = ": ? ";
            Side_UI_Manager.instance.flowerPopUpUI[5].GetComponent<TextMeshProUGUI>().text = ": ? ";
            Side_UI_Manager.instance.flowerPopUpUI[6].GetComponent<TextMeshProUGUI>().text = ": ? ";
            Side_UI_Manager.instance.flowerPopUpUI[7].GetComponent<TextMeshProUGUI>().text = ": ? ";
        }

            Side_UI_Manager.instance.flowerPopUpUI[8].SetActive(true);
    }
    public override void UnlockButton()
    {
        base.UnlockButton();

        if (Side_UI_Manager.instance.flowerPopUpUI[8].activeSelf)
        {
            UpdateFlowerPopup();
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(flowerinfopopup.transform as RectTransform);
    }

    void UpdateFlowerPopup()
    {
        Side_UI_Manager.instance.flowerPopUpUI[0].GetComponent<TextMeshProUGUI>().text = itemName;
        Side_UI_Manager.instance.flowerPopUpUI[7].GetComponent<TextMeshProUGUI>().text = itemDescription;
        Side_UI_Manager.instance.flowerPopUpUI[1].GetComponent<Image>().sprite = itemSprite;
        Side_UI_Manager.instance.flowerPopUpUI[1].GetComponent<Image>().color = Color.white;

        TimeCalculations();

        if (growthTimeSeconds == 0)
        {
            Side_UI_Manager.instance.flowerPopUpUI[2].GetComponent<TextMeshProUGUI>().text = ": " + growthTimeMinutes + "m:" + growthTimeSeconds + "0s";
        }
        else
        {
            Side_UI_Manager.instance.flowerPopUpUI[2].GetComponent<TextMeshProUGUI>().text = ": " + growthTimeMinutes + "m:" + growthTimeSeconds + "s";
        }

        Side_UI_Manager.instance.flowerPopUpUI[3].GetComponent<TextMeshProUGUI>().text = ": " + Mathf.Round((bushInfo.totalGrowthTime/ bushInfo.waterDrainTime)).ToString();
        Side_UI_Manager.instance.flowerPopUpUI[4].GetComponent<TextMeshProUGUI>().text = ": " + (moneyInfo.coin.count * moneyInfo.coin.value).ToString();
        Side_UI_Manager.instance.flowerPopUpUI[5].GetComponent<TextMeshProUGUI>().text = ": " + (moneyInfo.blueCoin.count * moneyInfo.blueCoin.value).ToString();
        Side_UI_Manager.instance.flowerPopUpUI[6].GetComponent<TextMeshProUGUI>().text = ": " + (moneyInfo.pinkCoin.count * moneyInfo.pinkCoin.value).ToString();
    }


    void TimeCalculations()
    {
        growthTimeMinutes = Mathf.Floor(bushInfo.totalGrowthTime / 60); 
        growthTimeSeconds = bushInfo.totalGrowthTime - (growthTimeMinutes * 60);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Side_UI_Manager.instance.flowerPopUpUI[8].SetActive(false);
    }
}

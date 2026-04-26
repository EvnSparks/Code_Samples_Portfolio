using DG.Tweening;
using DG.Tweening.Core.Easing;
using EasyTextEffects;
using Steamworks.Ugc;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static ButtonUIBuy;

public class Buyable_Item : MonoBehaviour, IPersistance
{
    [Header("General UI References")]
    public TextMeshProUGUI nameUI;
    public VerticalLayoutGroup currencyGroup;
    public Image buttonSprite;
    public TextMeshProUGUI moneybuttontext;
    public TextMeshProUGUI blueBloomieCostUI;
    public TextMeshProUGUI pinkBloomieCostUI;

    [Header("Common Item Variables")]
    public string itemName;
    public Sprite itemSprite;
    public string itemDescription;

    [Header("Item Unlock Variables")]
    public int uniqueUnlockPersistanceIndex;
    public bool isUnlocked;
    public int levelUnlockCost;
    public int coinUnlockCost;
    public int blueUnlockCost;
    public int pinkUnlockCost;

    [Header("Prefab References - Make sure this is assigned/correct")]
    public GameObject itemPrefab;
    public bool isFlower;

    [Header("Do Not Change These Variables")]
    public FlowerBush bushInfo;
    public AutomationUpgrades autoInfo;
    public MoneySpawn moneyInfo;

    [Header("Coroutine_Checks")]
    public bool isFailedLevelUnlockPlaying = false;
    public bool isFailedPurchasePlaying = false;

    public virtual void Awake()
    {
        if (moneyInfo == null) // prevent the button's state from being overwritten if already set by the save system
        {
            moneyInfo = itemPrefab.GetComponent<MoneySpawn>();

            itemName = moneyInfo.name;
            itemSprite = moneyInfo.sprite;
            itemDescription = moneyInfo.description;

            // Set unlock variables
            isUnlocked = moneyInfo.startsUnlocked;
            levelUnlockCost = moneyInfo.levelUnlockCost;
            coinUnlockCost = moneyInfo.coinUnlockCost;
            blueUnlockCost = moneyInfo.blueUnlockCost;
            pinkUnlockCost = moneyInfo.pinkUnlockCost;
        }

        // Set default button UI
        buttonSprite.sprite = itemSprite;

        if (isUnlocked)
        {
            nameUI.text = itemName;
            moneybuttontext.text = moneyInfo.coinCost.ToString();
            blueBloomieCostUI.text = moneyInfo.blueCoinCost.ToString();
            pinkBloomieCostUI.text = moneyInfo.pinkCoinCost.ToString();
        }
        else
        {
            nameUI.text = "Required Level: " + levelUnlockCost.ToString();
            buttonSprite.color = Color.black;
            moneybuttontext.text = "???";
            blueBloomieCostUI.text = "???";
            pinkBloomieCostUI.text = "???";
        }
    }

    public void OnEnable()
    {
        // In case the animation/ coroutine is stopped by the menu being disabled reset the button, this prevents the button from being stuck
        if (isFailedPurchasePlaying)
        {
            moneybuttontext.color = Color.black;
            blueBloomieCostUI.color = Color.black;
            pinkBloomieCostUI.color = Color.black;
            isFailedPurchasePlaying = false;
        }
        else if (isFailedLevelUnlockPlaying)
        {
            nameUI.color = Color.black;
            isFailedLevelUnlockPlaying = false;
        }

        // While we're at it lets check the level and unlock this buyable - Evan (Should change this to an animation later...)
        if (BonusBar.Instance.playerLevel >= levelUnlockCost && !isUnlocked)
        {
            UnlockButton();
        }
    }

    public virtual void UnlockButton()
    {
        isUnlocked = true;
        itemName = moneyInfo.name;
        itemSprite = moneyInfo.sprite;
        itemDescription = moneyInfo.description;
        nameUI.text = itemName;
        buttonSprite.sprite = moneyInfo.sprite;
        buttonSprite.color = Color.white;
        moneybuttontext.text = moneyInfo.coinCost.ToString();
        blueBloomieCostUI.text = moneyInfo.blueCoinCost.ToString();
        pinkBloomieCostUI.text = moneyInfo.pinkCoinCost.ToString();

        Dataloger.Log(itemName + " been unlock");
    }

    public virtual void UnlockButtonOnLoad()
    {
        // Prevents issues with load order where it does not get the money_info script
        moneyInfo = itemPrefab.GetComponent<MoneySpawn>();

        isUnlocked = true;
        itemName = moneyInfo.name;
        itemSprite = moneyInfo.sprite;
        itemDescription = moneyInfo.description;
        nameUI.text = itemName;
        buttonSprite.sprite = moneyInfo.sprite;
        buttonSprite.color = Color.white;
        moneybuttontext.text = moneyInfo.coinCost.ToString();
        blueBloomieCostUI.text = moneyInfo.blueCoinCost.ToString();
        pinkBloomieCostUI.text = moneyInfo.pinkCoinCost.ToString();
    }

    // Button Animations
    public IEnumerator FailedPurchaseAnimation( bool isEnoughCoins, bool isEnoughBlueBloomies, bool isEnoughPinkBloomies)
    {

        isFailedPurchasePlaying = true;
        this.transform.DOShakePosition(1f);
        int flashes = 2;

        if (!isEnoughCoins)
            moneybuttontext.GetComponent<TextEffect>().StartManualEffects();
        if (!isEnoughBlueBloomies)
            blueBloomieCostUI.GetComponent<TextEffect>().StartManualEffects();
        if (!isEnoughPinkBloomies)
            pinkBloomieCostUI.GetComponent<TextEffect>().StartManualEffects();


        while (flashes != 0)
        {
            if (!isEnoughCoins)
            {
                if (flashes == 1)
                    moneybuttontext.GetComponent<TextEffect>().StopAllEffects();

                if (moneybuttontext.color == Color.red)
                    moneybuttontext.color = Color.black;
                else
                    moneybuttontext.color = Color.red;
            }

            if (!isEnoughBlueBloomies)
            {
                if (flashes == 1)
                    blueBloomieCostUI.GetComponent<TextEffect>().StopAllEffects();
                
                if (blueBloomieCostUI.color == Color.red)
                    blueBloomieCostUI.color = Color.black;
                else
                    blueBloomieCostUI.color = Color.red;
            }

            if (!isEnoughPinkBloomies)
            {
                if (flashes == 1)
                    pinkBloomieCostUI.GetComponent<TextEffect>().StopAllEffects();

                if (pinkBloomieCostUI.color == Color.red)
                    pinkBloomieCostUI.color = Color.black;
                else
                    pinkBloomieCostUI.color = Color.red;
            }

            flashes -= 1;

            if (flashes == 0)
            {
                moneybuttontext.color = Color.black;
                blueBloomieCostUI.color = Color.black;
                pinkBloomieCostUI.color = Color.black;
                isFailedPurchasePlaying = false;
                yield break;
            }
            yield return new WaitForSeconds(1f);
        }
    }

    public IEnumerator FailedLevelUnlock()
    {
        isFailedLevelUnlockPlaying = true;
        this.transform.DOShakePosition(1f);
        int flashes = 2;

        while (flashes != 0) 
        {
            if (nameUI.color == Color.red)
            {
                nameUI.color = Color.black;
            }
            else
            {
                nameUI.color = Color.red;
            }

            flashes -= 1;

            if (flashes == 0)
            {
                nameUI.color = Color.black;
                isFailedLevelUnlockPlaying = false;
                yield break;
            }
            yield return new WaitForSeconds(1f);
        }
    }

    public void LoadData(GameData data)
    {
        //Debug.Log(uniqueUnlockPersistanceIndex + " - " + data.unlocked[uniqueUnlockPersistanceIndex] + " - " + this.name);
        if (data.unlocked.Length > uniqueUnlockPersistanceIndex)
            isUnlocked = data.unlocked[uniqueUnlockPersistanceIndex];
        if (isUnlocked)
            UnlockButtonOnLoad();
    }

    public void SaveData(GameData data)
    {
        //Debug.Log(uniqueUnlockPersistanceIndex + " - " + data.unlocked[uniqueUnlockPersistanceIndex] + " - " + this.name);
        data.unlocked[uniqueUnlockPersistanceIndex] = isUnlocked;
    }
}

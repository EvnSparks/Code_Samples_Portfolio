using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Fungus;
using UnityEngine.Analytics;
using UnityEngine.UI;
using Unity.VisualScripting;
using TMPro;

public class Menu_NAV_UI_Case_1 : MonoBehaviour
{
    [Header("--------- Inventory Menu ---------")]
    public GameObject inventoryUI;
    public GameObject detailedObjectViewUI;
    public GameObject detailedInventoryviewUI;

    [Header("--------- Investigation Scenes ---------")]
    private GameObject currentLocation;
    public List<GameObject> investigationList = new List<GameObject>();

    [Header("--------- Examine Menu ---------")]
    public GameObject investigationItems;
    public GameObject exitExamine;

    [Header("--------- Menu Buttons ---------")]
    public GameObject menu_nav;
    public GameObject exit_Examine;
    public GameObject presentButton;
    public GameObject inventoryButton;
    public TextMeshProUGUI realmtext;

    // Tracker variables for close current
    private GameObject currentWindow;

    [Header("--------- Fungus Tracker ---------")]
    public GameObject fungusDialoguebox; 

    // Tracker variables 
    public GameObject confirmEvidenceButton;
    public Object_Actions complete_Photo;
    public Object_Actions seb_Testimony;
    public Object_Actions den_Testimony;

    AudioManager audioManager;

    // Mini game variables
    private bool check1 = false;
    private bool check2 = false;

    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }

    private void Update()
    {
        // Realm Switch Code
        if (Input.GetKeyUp(KeyCode.R) & menu_nav.activeSelf)
        {
            GameManager currentManager = GameManager.instance;

            if (currentManager.current_flowchart.GetBooleanVariable("RealmAvail"))
            {
                if (currentManager.reality)
                {
                    GameManager.instance.locationNum = GameManager.instance.current_flowchart.GetIntegerVariable("Location");

                    if (currentManager.locationNum == 4)
                    {
                        print("NOPERS");
                        return;
                    }
                    else
                    {
                        audioManager.PlaySFX(audioManager.aletheiaSwitch);
                        currentLocation = investigationList[currentManager.locationNum];
                        currentManager.locationNum = currentManager.locationNum + 1;
                        currentManager.reality = false;
                        currentManager.current_flowchart.ExecuteBlock(currentLocation.name);
                        realmtext.text = "Press 'R' to Switch to Reality";
                    }
                }
                else
                {
                    audioManager.PlaySFX(audioManager.aletheiaSwitch);
                    currentLocation = investigationList[currentManager.locationNum];
                    currentManager.locationNum = currentManager.locationNum - 1;
                    currentManager.reality = true;
                    currentManager.current_flowchart.ExecuteBlock(currentLocation.name);
                    realmtext.text = "Press 'R' to Switch to Aletheia";
                }
            }
        }
    }

    // Super ugly solution for Examine relying on many fungus blocks. See if this can be improved upon if time permits!!!
    public void Examine()
    {
        audioManager.PlaySFX(audioManager.buttonPress);

        if (GameManager.instance.reality)
        {
            GameManager.instance.locationNum = GameManager.instance.current_flowchart.GetIntegerVariable("Location");
        }

        GameManager currentManager = GameManager.instance;

        currentLocation = investigationList[currentManager.locationNum];

        currentManager.current_flowchart.ExecuteBlock(currentLocation.name + "_E");

        exitExamine.SetActive(true);
        Cursor.SetCursor(currentManager.cursor, new Vector2(16, 16), CursorMode.Auto);
    }

    public void Close_Examine()
    {
        audioManager.PlaySFX(audioManager.buttonExit);
        GameManager currentManager = GameManager.instance;

        currentLocation = investigationList[currentManager.locationNum];

        currentManager.current_flowchart.ExecuteBlock(currentLocation.name + "_E_E");

        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        exitExamine.SetActive(false);
    }

    public void Open_Move()
    {
        GameManager.instance.locationNum = GameManager.instance.current_flowchart.GetIntegerVariable("Location");

        audioManager.PlaySFX(audioManager.buttonPress);

        switch (GameManager.instance.locationNum)
        {
            case 0:
                GameManager.instance.current_flowchart.ExecuteBlock("Nav_0");
                break;
            case 2:
                GameManager.instance.current_flowchart.ExecuteBlock("Nav_1");
                break;
            case 4:
                GameManager.instance.current_flowchart.ExecuteBlock("Nav_2");
                break;
            default:
                print("NAV ERROR");
                break;
        }
    }

    public void Close_Current()
    {

        // Book closing sound effect
        audioManager.PlaySFX(audioManager.bookClose);

        currentWindow.SetActive(false);
        confirmEvidenceButton.SetActive(false);
        menu_nav.SetActive(true);

        // Reset detailed view - Inventory
        detailedInventoryviewUI.GetComponent<DetailedObjectUI>().spriteUI.sprite = null;
        detailedInventoryviewUI.GetComponent<DetailedObjectUI>().objectNameUI.text = "Select Evidence";
        detailedInventoryviewUI.GetComponent<DetailedObjectUI>().objectDescriptionUI.text = null;

        if (fungusDialoguebox.activeSelf)
        {
            fungusDialoguebox.SetActive(false);
        } 
    }

    public void Present_Button()
    {
        // Play book opening sfx
        audioManager.PlaySFX(audioManager.bookOpen);

        if (GameManager.instance.reality)
        {
            GameManager.instance.locationNum = GameManager.instance.current_flowchart.GetIntegerVariable("Location");
        }

        inventoryUI.GetComponent<RectTransform>().anchoredPosition = new Vector3(0 , 175 , 0);

        inventoryUI.SetActive(true);
        confirmEvidenceButton.SetActive(false);
        menu_nav.SetActive(false);
        currentWindow = inventoryUI;

        switch(GameManager.instance.locationNum)
        {
            case 2:
                GameManager.instance.current_flowchart.ExecuteBlock("Present Evidence");
                break;
            case 4:
                GameManager.instance.current_flowchart.ExecuteBlock("Present Evidence");
                break;
            default:
                break;
        }
    }

    public void Present_Evidence()
    {
        audioManager.PlaySFX(audioManager.buttonPress);

        GameManager.instance.locationNum = GameManager.instance.current_flowchart.GetIntegerVariable("Location");

        switch(GameManager.instance.locationNum)
        {
            case 2:
                if (GameManager.instance.selectedObject.GetComponent<Inventory_Object>().object_Name == "Cocktail Glass")
                {
                    GameManager.instance.current_flowchart.ExecuteBlock("Evidence_Seb");

                    if (!GameManager.instance.current_flowchart.GetBooleanVariable("Seb_Confess"))
                    {
                        detailedObjectViewUI.GetComponent<DetailedObjectUI>().spriteUI.sprite = seb_Testimony.object_Image;
                        detailedObjectViewUI.GetComponent<DetailedObjectUI>().objectNameUI.text = seb_Testimony.object_Name;
                        detailedObjectViewUI.GetComponent<DetailedObjectUI>().objectDescriptionUI.text = seb_Testimony.object_Description;

                        GameManager.instance.inventory.Add(new EvidenceObject(seb_Testimony.object_Name, seb_Testimony.object_Description, seb_Testimony.object_Image));
                    } 
                }
                else
                {
                    GameManager.instance.current_flowchart.ExecuteBlock("LOLWHAT");
                }
                break;

            // Present evidence to start mini-game
            case 4:

                if (!check1)
                {
                    if (GameManager.instance.selectedObject.GetComponent<Inventory_Object>().object_Name == "Brass Knuckles")
                    {
                        GameManager.instance.current_flowchart.ExecuteBlock("DenGot");

                        check1 = true;
                    }
                    else
                    {
                        GameManager.instance.current_flowchart.ExecuteBlock("WRONG");
                    }
                }
                else if (!check2)
                {
                    if (GameManager.instance.selectedObject.GetComponent<Inventory_Object>().object_Name == "Complete Photo")
                    {
                        GameManager.instance.current_flowchart.ExecuteBlock("Evidence_Den");
                    }
                    else
                    {
                        check1 = false;
                        GameManager.instance.current_flowchart.ExecuteBlock("WRONG");
                    }
                }
                break;
            default:
                // Backup measure in case the player is able to present or combine in the inventory.
                GameManager.instance.current_flowchart.ExecuteBlock("Can't Do That");
                break;
        }
    }

    public void Combine()
    {
        audioManager.PlaySFX(audioManager.buttonPress);

        // Execute the fungus block
        GameManager.instance.current_flowchart.ExecuteBlock("Combine");

        GameManager.instance.inventory.Remove(GameManager.instance.inventory[GameManager.instance.list_location_1]);
        GameManager.instance.inventory.Remove(GameManager.instance.inventory[GameManager.instance.list_location_2 - 1]);
        GameManager.instance.inventory.Remove(GameManager.instance.inventory[GameManager.instance.list_location_3 - 2]);
        GameManager.instance.inventory.Add(new EvidenceObject(complete_Photo.object_Name, complete_Photo.object_Description, complete_Photo.object_Image));

        detailedObjectViewUI.GetComponent<DetailedObjectUI>().spriteUI.sprite = complete_Photo.object_Image;
        detailedObjectViewUI.GetComponent<DetailedObjectUI>().objectNameUI.text = complete_Photo.object_Name;
        detailedObjectViewUI.GetComponent<DetailedObjectUI>().objectDescriptionUI.text = complete_Photo.object_Description;
    }
}

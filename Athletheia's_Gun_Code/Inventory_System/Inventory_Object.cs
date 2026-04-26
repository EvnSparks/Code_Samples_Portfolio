using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Inventory_Object : MonoBehaviour
{
    [Header("--------- Object Information ---------")]
    public string object_Name;
    public string object_Description;
    public Sprite object_Image;

    [Header("--------- UI References ---------")]
    public GameObject detailedObjectUI;
    public Image inventory_Image;

    public GameObject presentButton;
    public GameObject combineButton;

    AudioManager audioManager;

    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }

    public void itemSelected()
    {
        audioManager.PlaySFX(audioManager.buttonPress);

        DetailedObjectUI objectFound = detailedObjectUI.GetComponent<DetailedObjectUI>();
        objectFound.objectNameUI.text = object_Name;
        objectFound.objectDescriptionUI.text = object_Description;
        objectFound.spriteUI.sprite = object_Image;
        
        GameManager.instance.selectedObject = this.gameObject;

        // Add in location tracking to determine if the player can combine or present evidence.

        if (objectFound.objectNameUI.text == "Torn Photo 1" || objectFound.objectNameUI.text == "Torn Photo 2" || objectFound.objectNameUI.text == "Torn Photo 3")
        {
            presentButton.SetActive(false);
            combineButton.SetActive(true);

            if (GameManager.instance.numOfPhoto != 3)
            {
                combineButton.GetComponent<Button>().interactable = false;
            }
            else
            {
                combineButton.GetComponent<Button>().interactable = true;
            }
        }
        else
        {
            // Based on location do abc etc.
            switch(GameManager.instance.locationNum)
            {
                case 2:
                    combineButton.SetActive(false);
                    presentButton.SetActive(true);
                    break;
                case 4:
                    combineButton.SetActive(false);
                    presentButton.SetActive(true);
                    break;
                default:
                    combineButton.SetActive(false);
                    presentButton.SetActive(false);
                    break;
            }
        }
    }
}

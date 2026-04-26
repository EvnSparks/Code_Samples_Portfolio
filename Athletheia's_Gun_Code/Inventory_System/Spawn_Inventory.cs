using Fungus;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Spawn_Inventory : MonoBehaviour
{
    [Header("--------- Object Variables ---------")]
    public GameObject detailedObjectUI;
    public GameObject button_1;
    public GameObject page_Left;
    public GameObject page_Right;

    [Header("--------- UI Elements ---------")]
    public TextMeshProUGUI page_num;
    private int actualPageNum;

    public Inventory_Object[] inventorySlots;

    private int pageNumber = 0;
    private int inventoryNum = 0;

    void OnEnable()
    {
        pageNumber = 0;
        page_Left.SetActive(false);

        if (GameManager.instance.inventory.Count > 6)
        {
            page_Right.SetActive(true);
        }
        else
        {
            page_Right.SetActive(false);
        }

        InventoryUpdate();
    }

    public void PageLeft()
    {
        pageNumber--;

        if (pageNumber == 0)
        {
            page_Left.SetActive(false);
        }

        if (GameManager.instance.inventory.Count >= (1 + pageNumber) * 6)
        {
            page_Right.SetActive(true);
        }

        actualPageNum = pageNumber + 1;
        page_num.text = "Page " + actualPageNum.ToString();

        InventoryUpdate();
    }

    public void PageRight()
    {
        pageNumber++;
        page_Left.SetActive(true);

        if (GameManager.instance.inventory.Count <= (1 + pageNumber) * 6)
        {
            page_Right.SetActive(false);
        }

        actualPageNum = pageNumber + 1;
        page_num.text = "Page " + actualPageNum.ToString();

        InventoryUpdate();
    }

    void InventoryUpdate()
    {
        GameManager gameManager = GameManager.instance;

        int x = 0;

        foreach (Inventory_Object item in inventorySlots) 
        {

            if (pageNumber >= 1)
            {
                inventoryNum = x + (pageNumber * 6); 
            }
            else
            {
                inventoryNum = x;
            }

            Inventory_Object updatedObject = inventorySlots[x];

            if (inventoryNum < gameManager.inventory.Count)
            {
                updatedObject.object_Name = gameManager.inventory[inventoryNum].object_Name;
                updatedObject.object_Description = gameManager.inventory[inventoryNum].object_Description;
                updatedObject.object_Image = gameManager.inventory[inventoryNum].object_Image;

                inventorySlots[x].GetComponent<Button>().interactable = true;
                inventorySlots[x].inventory_Image.sprite = updatedObject.object_Image;
            }
            else
            {
                updatedObject.object_Name = null;
                updatedObject.object_Description = null;
                updatedObject.object_Image = null;

                inventorySlots[x].GetComponent<Button>().interactable = false;
                inventorySlots[x].inventory_Image.sprite = null;
            }

            x++;
        }
    }
}

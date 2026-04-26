using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using Fungus;
using UnityEngine.EventSystems;

/// <summary>
///  Details the interactions the player may have with "Evidence Type" objects that can be collected.
/// </summary>

public class Object_Actions : MonoBehaviour
{
    [Header("--------- Object Variables ---------")]
    public string object_Name;
    [TextArea(3, 10)] public string object_Description;
    public Sprite object_Image;

    private bool investigated = false;
    private PolygonCollider2D boxCollider2D; // Get collider for cursor to function as intended

    [Header("--------- UI References ---------")]
    public GameObject detailPannelUI; 

    // Cursor Variables
    private Texture2D cursor;
    private Texture2D cursorChecked;
    private Texture2D cursorhighlight;

    [Header("--------- Fungus Variables ---------")]
    public Flowchart flowchart;
    private GameObject fungusSayUI;
    public GameObject fungusNarrativeUI;
    public string F_ObjectFound;
    public string F_ObjectNotFound;

    AudioManager audioManager;

    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }

    // Start is called before the first frame update
    void Start()
    {
        // Precall game-manager to not waste resources calling instance each time
        GameManager gameManager = GameManager.instance;
        fungusSayUI = gameManager.fungusDialoguebox;
        flowchart = gameManager.current_flowchart;

        boxCollider2D = GetComponent<PolygonCollider2D>();

        cursor = GameManager.instance.cursor;
        cursorhighlight = GameManager.instance.cursorhighlight;
        cursorChecked = GameManager.instance.cursorChecked;
    }

    private void Update()
    {
        // Prevent objects being interactable whilst dialogue is active
        if (fungusSayUI.activeSelf || fungusNarrativeUI.activeSelf)
        {
            boxCollider2D.enabled = false;
        }
        else
        {
            boxCollider2D.enabled = true;
        }
    }

    void OnMouseEnter()
    {
        if (EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }
        else
        {
            if (!investigated)
            {
                Cursor.SetCursor(cursorhighlight, new Vector2(16, 16), CursorMode.Auto);
            }
            else
            {
                Cursor.SetCursor(cursorChecked, new Vector2(16, 16), CursorMode.Auto);
            }
        }
    }

    void OnMouseDown()
    {
        if (EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }
        if (!fungusSayUI.activeSelf)
        {
            if (!investigated)
            {
                audioManager.PlaySFX(audioManager.objectFound);

                DetailedObjectUI objectFound = detailPannelUI.GetComponent<DetailedObjectUI>();

                objectFound.objectNameUI.text = object_Name;
                objectFound.objectDescriptionUI.text = object_Description;
                objectFound.spriteUI.sprite = object_Image;

                flowchart.ExecuteBlock(F_ObjectNotFound);
                Cursor.SetCursor(cursorChecked, Vector2.zero, CursorMode.Auto);
                investigated = true;

                // Adds evidence into inventory
                GameManager.instance.inventory.Add(new EvidenceObject(object_Name, object_Description, object_Image));
                print(GameManager.instance.inventory.Count.ToString());

                /* Sollution to make this scalable
                    1. Create a public list that stores objects name and inventory reference IF the object has a tracked TRUE
                    2. This list can then be accessed via the gamemanager to inventory to remove objects or check objects as needed.
                */

                // A hastily written checker that needs to be made better...
                if (this.object_Name == "Torn Photo 1" || objectFound.objectNameUI.text == "Torn Photo 2" || objectFound.objectNameUI.text == "Torn Photo 3")
                {
                    GameManager.instance.numOfPhoto++;

                    // 100 is a temp number that should be changed to be a better tracker

                    if (GameManager.instance.list_location_1 == 100)
                    {
                        GameManager.instance.list_location_1 = (GameManager.instance.inventory.Count - 1);
                    }
                    else if (GameManager.instance.list_location_2 == 100)
                    {
                        GameManager.instance.list_location_2 = (GameManager.instance.inventory.Count - 1);
                    }
                    else if (GameManager.instance.list_location_3 == 100)
                    {
                        GameManager.instance.list_location_3 = (GameManager.instance.inventory.Count - 1);
                    }
                }
            }
            else
            {
                flowchart.ExecuteBlock(F_ObjectFound);
            }
        }
    }

    void OnMouseExit()
    {
            Cursor.SetCursor(cursor, new Vector2(16, 16), CursorMode.Auto);
    }
}

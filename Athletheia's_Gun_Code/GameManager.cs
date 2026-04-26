using Fungus;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("--------- Inventory Setup ---------")]
    public List<EvidenceObject> inventory = new List<EvidenceObject>();

    [Header("--------- Mouse Cursor Variables ---------")]
    public Texture2D cursor;
    public Texture2D cursorhighlight;
    public Texture2D cursorChecked;
    public GameObject selectedObject;

    //Singleton Setup
    public static GameManager instance = null;

    [Header("--------- Fungus Variables ---------")]
    public GameObject fungusDialoguebox;
    public Flowchart current_flowchart;

    [Header("--------- Location Trackers ---------")]
    public int locationNum;
    public bool reality;

    [Header("--------- Photo Trackers ---------")]
    public int numOfPhoto;
    public int list_location_1 = 100;
    public int list_location_2 = 100;
    public int list_location_3 = 100;


    // Awake Checks - Singleton setup
    void Awake()
    {
        // Reset location if in new scene
        locationNum = 0;
        reality = true;

        //Check if instance already exists
        if (instance == null)

            //if not, set instance to this
            instance = this;

        //If instance already exists and it's not this:
        else if (instance != this)
            //Then destroy this. This enforces our singleton pattern, meaning there can only ever be one instance of a GameManager.
            Destroy(gameObject);
    }
}

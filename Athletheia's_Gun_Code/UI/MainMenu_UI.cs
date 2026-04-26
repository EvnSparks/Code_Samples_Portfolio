using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Fungus;

public class MainMenu_UI : MonoBehaviour
{
    public Flowchart flowchart;
    AudioManager audioManager;

    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }

    // Defines button objbect actions
    public void StartGame()
    {
        audioManager.PlaySFX(audioManager.buttonPress);
        flowchart.ExecuteBlock("Game_Start");
    }

    public void LoadGame()
    {
        // To be done later if a save/load game mechanic is added.
    }

    public void GameSettings()
    {
        // Opens or activates another UI element to be made later...
    }
}

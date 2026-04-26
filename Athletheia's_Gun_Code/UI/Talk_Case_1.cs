using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Talk_Case_1 : MonoBehaviour
{
    public Menu_NAV_UI_Case_1 menu_Nav;

    // NPC Variable checks
    //private bool sebEvidence = false; (Currently doing this within fungus blocks, might need to improve upon this...)

    // Location Guided
    // 0 = Alleyway, 2 = Bar, 4 = backalley


    // Talk checks for realm and location information
    // Switch checks to execute block where the block does the heavy lifting

    AudioManager audioManager;

    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }

    public void Talk()
    {
        audioManager.PlaySFX(audioManager.buttonPress);

        GameManager currentManager = GameManager.instance;

        if (GameManager.instance.reality)
        {
            GameManager.instance.locationNum = GameManager.instance.current_flowchart.GetIntegerVariable("Location");
        }

        // Get the character information first based on location
        switch (currentManager.locationNum)
        {
            case 0:
                currentManager.current_flowchart.ExecuteBlock("Talk_Colt_R");
                break;
            case 1:
                // DOES NOTHING <- talk should be disabled for colt realm.
                break;
            case 2:
                currentManager.current_flowchart.ExecuteBlock("Talk_Seb_R");
                break;
            case 3:
                currentManager.current_flowchart.ExecuteBlock("Talk_Seb_O");
                break;
            case 4:
                currentManager.current_flowchart.ExecuteBlock("Talk_Den_R");
                break;
            case 5:
                currentManager.current_flowchart.ExecuteBlock("Talk_Den_O");
                break;
            default:
                print("ERROR");
                break;
        }
    }
}

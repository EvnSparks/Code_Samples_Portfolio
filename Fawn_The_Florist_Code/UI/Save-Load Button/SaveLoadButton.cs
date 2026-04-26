using System.IO;
using TMPro;
using Unity.IO.LowLevel.Unsafe;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class SaveLoadButton : MonoBehaviour
{
    [Header("internal Checks")]
    private bool saveExist = false;

    [Header("UI References")]
    public SaveAndLoad saveloadscript;
    public StartMenu_UI startMenuUI;
    public int saveNumber;
    public TextMeshProUGUI descriptionText;
    public GameObject overwritePopUp;

    private void Awake()
    {
        string directory = Application.persistentDataPath;
        string filename = "FawnTheFloristSave" + saveNumber + ".xml";
        string filePath = Path.Combine(directory, filename);

        if (System.IO.File.Exists(filePath))
        {
            saveExist = true;
            descriptionText.text = "Save Exist";
        }
    }

    private void OnEnable()
    {
        if (startMenuUI.isLoadMenu && !saveExist)
        {
            this.GetComponent<Button>().interactable = false;
        }
        else
        {
            this.GetComponent<Button>().interactable = true;
        }
    }

    public void saveloadButtonActivated()
    {
        if (!startMenuUI.isLoadMenu && saveExist)
        {
            overwritePopUp.SetActive(true);
            OverwriteSavePopUp passalong = overwritePopUp.GetComponent<OverwriteSavePopUp>();
            passalong.saveloadscript = saveloadscript;
            passalong.saveNumber = saveNumber;
            passalong.startMenuUI = startMenuUI;
        }
        else
        {
            StartCoroutine(StartMenu_UI.instance.LoadGameanimation(saveNumber, saveExist));
        }
    }
}

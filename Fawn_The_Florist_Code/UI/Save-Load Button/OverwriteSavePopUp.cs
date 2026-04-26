using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class OverwriteSavePopUp : MonoBehaviour
{
    public SaveAndLoad saveloadscript;
    public int saveNumber;
    public StartMenu_UI startMenuUI;


    public void overwriteSave()
    {
        saveloadscript.SaveGame(); // Save the current game
        // TODO: Datalog save current game
        string directory = Application.persistentDataPath;
        string filename = "FawnTheFloristSave" + saveNumber + ".xml";
        string filePath = Path.Combine(directory, filename); // save about to be overwritten
        System.IO.File.Delete(filePath); // Delete the save being switched to
        GameManager.saveNum = saveNumber; // switch to the new save location on reload
        GameManager.closeUI = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); 
    }

    public void closePopUp()
    {
        this.gameObject.SetActive(false);
    }
}

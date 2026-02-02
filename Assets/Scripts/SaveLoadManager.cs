using System.IO;
using UnityEngine;

public class SaveLoadManager : MonoBehaviour
{
    public GameData gameData;

    private string savePath;

    void Awake()
    {
        savePath = Application.persistentDataPath + "/savefile.json";

        //Ensure the game does not auto load data
        gameData.ResetToDefaults();
        Debug.Log("Game data reset to defaults.");
    }

    public void SaveGame()
    {
        string json = JsonUtility.ToJson(gameData, true);
        File.WriteAllText(savePath, json);
        Debug.Log("Game Saved.");
    }

    public void LoadGame()
    {
        if (!File.Exists(savePath))
        {
            Debug.Log("No save file found.");
            return;
        }

        string json = File.ReadAllText(savePath);
        JsonUtility.FromJsonOverwrite(json, gameData);
        Debug.Log("Game Loaded.");
    }
}

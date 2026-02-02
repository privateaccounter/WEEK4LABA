using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public GameData gameData;
    public SaveLoadManager saveLoadManager;

    void Start()
    {
        //Please work
        transform.position = gameData.playerPosition;

        Debug.Log("Player initialized with default data.");
        Debug.Log("Health: " + gameData.playerHealth);
    }

    void Update()
    {
        //Hurt Yourself
        if (Input.GetKeyDown(KeyCode.H))
        {
            gameData.playerHealth -= 10;
            Debug.Log("Health: " + gameData.playerHealth);
        }

        //Data to take
        if (Input.GetKeyDown(KeyCode.C))
        {
            string materialName = "Material_" + Random.Range(1, 100);
            gameData.collectedMaterials.Add(materialName);
            Debug.Log("Collected: " + materialName);
        }

        // Save!
        if (Input.GetKeyDown(KeyCode.S))
        {
            UpdateDataBeforeSave();
            saveLoadManager.SaveGame();
        }

        // Load!
        if (Input.GetKeyDown(KeyCode.L))
        {
            saveLoadManager.LoadGame();
            ApplyLoadedData();
        }
    }

    void UpdateDataBeforeSave()
    {
        gameData.playerPosition = transform.position;
    }

    void ApplyLoadedData()
    {
        transform.position = gameData.playerPosition;

        Debug.Log("Loaded Health: " + gameData.playerHealth);
        Debug.Log("Loaded Materials: " + string.Join(", ", gameData.collectedMaterials));
    }
}

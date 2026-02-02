using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GameData", menuName = "Save System/Game Data")]
public class GameData : ScriptableObject
{
    [Header("Defaults")]
    public int defaultHealth = 100;
    public Vector3 defaultPosition;

    [Header("Runtime Data")]
    public int playerHealth;
    public Vector3 playerPosition;
    public List<string> collectedMaterials = new List<string>();

    public void ResetToDefaults()
    {
        playerHealth = defaultHealth;
        playerPosition = defaultPosition;
        collectedMaterials.Clear();
    }
}

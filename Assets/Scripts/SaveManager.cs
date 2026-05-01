using UnityEngine;
using UnityEngine.InputSystem;
using System.IO;

public class SaveManager : MonoBehaviour
{
    private string savePath;
    
    void Awake()
    {
        savePath = Application.persistentDataPath + "/savegame.json";
        Debug.Log("Save location: " + savePath);
    }
    
    void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.f5Key.wasPressedThisFrame)
        {
            SaveGame();
        }
        
        if (Keyboard.current.f9Key.wasPressedThisFrame)
        {
            LoadGame();
        }
    }

    public void SaveGame()
    {
        SaveData data = new SaveData();
        
        TimeManager tm = Object.FindFirstObjectByType<TimeManager>();
        if (tm != null)
        {
            data.currentDay = tm.currentDay;
            data.currentTime = tm.currentTime;
        }
        
        PlayerStatsManager stats = PlayerStatsManager.Instance;
        if (stats != null)
        {
            data.redDNA = stats.redDNA;
            data.blueDNA = stats.blueDNA;
            data.greenDNA = stats.greenDNA;
            data.gold = stats.gold;
            data.currentEnergy = stats.currentEnergy;
        }
        
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);
        
        Debug.Log("💾 Game Saved!");
    }
    
    public void LoadGame()
    {
        if (!File.Exists(savePath))
        {
            Debug.Log("No save file found!");
            return;
        }
        
        string json = File.ReadAllText(savePath);
        SaveData data = JsonUtility.FromJson<SaveData>(json);
        
        TimeManager tm = Object.FindFirstObjectByType<TimeManager>();
        if (tm != null)
        {
            tm.currentDay = data.currentDay;
            tm.currentTime = data.currentTime;
        }
        
        PlayerStatsManager stats = PlayerStatsManager.Instance;
        if (stats != null)
        {
            stats.redDNA = data.redDNA;
            stats.blueDNA = data.blueDNA;
            stats.greenDNA = data.greenDNA;
            stats.gold = data.gold;
            stats.currentEnergy = data.currentEnergy;
        }
        
        Debug.Log("📂 Game Loaded!");
    }
}

[System.Serializable]
public class SaveData
{
    public int currentDay = 1;
    public float currentTime = 360f;
    public int redDNA = 0;
    public int blueDNA = 0;
    public int greenDNA = 0;
    public int gold = 0;
    public float currentEnergy = 100f;
}

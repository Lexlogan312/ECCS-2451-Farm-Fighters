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
        
        TimeManager tm = FindObjectOfType<TimeManager>();
        if (tm != null)
        {
            data.currentDay = tm.currentDay;
            data.currentTime = tm.currentTime;
        }
        
        DNAManager dna = FindObjectOfType<DNAManager>();
        if (dna != null)
        {
            data.totalDNA = dna.totalDNA;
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
        
        TimeManager tm = FindObjectOfType<TimeManager>();
        if (tm != null)
        {
            tm.currentDay = data.currentDay;
            tm.currentTime = data.currentTime;
        }
        
        DNAManager dna = FindObjectOfType<DNAManager>();
        if (dna != null)
        {
            dna.totalDNA = data.totalDNA;
        }
        
        Debug.Log("📂 Game Loaded!");
    }
}

[System.Serializable]
public class SaveData
{
    public int currentDay = 1;
    public float currentTime = 360f;
    public int totalDNA = 0;
}
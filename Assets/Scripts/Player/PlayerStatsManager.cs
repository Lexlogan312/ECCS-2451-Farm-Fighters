using UnityEngine;

public class PlayerStatsManager : MonoBehaviour
{
    public static PlayerStatsManager Instance;

    [Header("Currency")]
    public int gold = 100;
    public int redDNA = 0;
    public int blueDNA = 0;
    public int greenDNA = 0;

    public int totalDNA { get { return redDNA + blueDNA + greenDNA; } }

    [Header("Energy")]
    public float currentEnergy = 100f;
    public float maxEnergy = 100f;
    public float energyRestoreRate = 0.75f;

    [Header("Tools")]
    public int bucketUses = 0;
    public int maxBucketUses = 10;
 
    [Header("Position Tracking")]
    public string lastSceneVisited = "";
    public string lastFarmTriggerName = "";
    public string lastFacing = "DOWN";
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        TimeManager tm = Object.FindFirstObjectByType<TimeManager>();
        if (tm != null)
        {
            tm.OnDayStart.AddListener(ResetEnergy);
        }
    }

    private void Update()
    {
        if (currentEnergy < maxEnergy)
        {
            RestoreEnergy(energyRestoreRate * Time.deltaTime);
        }
    }

    public bool UseEnergy(float amount)
    {
        if (currentEnergy >= amount)
        {
            currentEnergy -= amount;
            return true;
        }
        else
        {
            Debug.Log("Not enough energy!");
            return false;
        }
    }

    public void AddGold(int amount)
    {
        gold += amount;
        Debug.Log($"Gold added: {amount}. Total: {gold}");
    }

    public void AddDNA(string type, int amount)
    {
        switch(type.ToLower())
        {
            case "red": redDNA += amount; break;
            case "blue": blueDNA += amount; break;
            case "green": greenDNA += amount; break;
            default: redDNA += amount; break;
        }
        Debug.Log($"{type} DNA added: {amount}. R:{redDNA} B:{blueDNA} G:{greenDNA}");
    }

    public void AddDNA(int amount)
    {
        AddDNA("red", amount);
    }

    public void RestoreEnergy(float amount)
    {
        currentEnergy = Mathf.Min(currentEnergy + amount, maxEnergy);
    }

    public void ResetEnergy()
    {
        currentEnergy = maxEnergy;
        Debug.Log("☀️ Morning! Energy has been reset to full.");
    }
}

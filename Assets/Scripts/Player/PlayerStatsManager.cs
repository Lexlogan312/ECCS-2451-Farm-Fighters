using UnityEngine;

public class PlayerStatsManager : MonoBehaviour
{
    public static PlayerStatsManager Instance;

    [Header("Currency")]
    public int gold = 0;
    public int totalDNA = 0;

    [Header("Energy")]
    public float currentEnergy = 100f;
    public float maxEnergy = 100f;
    public float energyRestoreRate = 0.5f; // Energy per second
    
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        // Link to TimeManager for daily reset
        TimeManager tm = Object.FindFirstObjectByType<TimeManager>();
        if (tm != null)
        {
            tm.OnDayStart.AddListener(ResetEnergy);
        }
    }

    private void Update()
    {
        // Passive restoration over time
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
            Debug.Log($"Energy used: {amount}. Remaining: {currentEnergy}");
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

    public void AddDNA(int amount)
    {
        totalDNA += amount;
        Debug.Log($"DNA added: {amount}. Total: {totalDNA}");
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

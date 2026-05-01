using UnityEngine;
using UnityEngine.Events;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance;

    public float currentTime = 360f; // 6 AM
    public int currentDay = 1;
    public bool isNight = false;
    
    public UnityEvent OnNightStart;
    public UnityEvent OnDayStart;
    
    private EnemySpawner spawner;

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
        }
    }

    void Update()
    {
        if (spawner == null)
        {
            spawner = Object.FindFirstObjectByType<EnemySpawner>();
        }

        // Advance time
        if (isNight)
        {
            // If it's 6 AM or later, check if enemies are cleared
            if (currentTime >= 1440f)
            {
                if (AreEnemiesCleared())
                {
                    AdvanceDay();
                }
                // Else time stays at 1440 (6 AM) until enemies are dead
            }
            else
            {
                currentTime += Time.deltaTime * 8f; // Night time can pass faster
            }
        }
        else
        {
            currentTime += Time.deltaTime * 4f;
            if (currentTime >= 1140f) // 7 PM
            {
                StartNight();
            }
        }
    }

    void StartNight()
    {
        isNight = true;
        OnNightStart?.Invoke();
        Debug.Log("🌙 NIGHT BEGINS! Defend your house!");
    }

    void AdvanceDay()
    {
        currentTime = 360f; // Reset to 6 AM
        currentDay++;
        isNight = false;
        OnDayStart?.Invoke();
        
        // Night survived bonus
        if (PlayerStatsManager.Instance != null)
        {
            int goldBonus = 100 * currentDay;
            PlayerStatsManager.Instance.AddGold(goldBonus);
            Debug.Log($"☀️ DAY {currentDay} - Survived the night! Bonus Gold: {goldBonus}");
        }
    }

    bool AreEnemiesCleared()
    {
        bool wavesDone = (spawner == null) || spawner.IsSpawningComplete();
        bool noEnemies = GameObject.FindGameObjectsWithTag("Enemy").Length == 0;
        return wavesDone && noEnemies;
    }

    public string GetTimeString()
    {
        int hours = Mathf.FloorToInt(currentTime / 60f);
        if (hours >= 24) hours = 0; // Display 0:xx for early morning overlap
        int minutes = Mathf.FloorToInt(currentTime % 60f);
        string period = (hours >= 12 && hours < 24) ? "PM" : "AM";
        int displayHours = hours % 12;
        if (displayHours == 0) displayHours = 12;
        return displayHours + ":" + minutes.ToString("00") + " " + period;
    }
}

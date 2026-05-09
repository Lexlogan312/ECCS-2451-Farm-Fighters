using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawning")]
    public GameObject enemyPrefab;
    public GameObject[] enemyTypes;
    public Transform[] spawnPoints;
    public int enemiesPerWave = 5;
    public float timeBetweenWaves = 20f;
    public int totalWavesPerNight = 3;
    
    private float nextWaveTime;
    private bool spawningActive = false;
    private int waveNumber = 0;
    private int lastSpawnedCount = 0;
    
    public int CurrentWave => waveNumber;
    public int TotalWaves => totalWavesPerNight;
    public bool IsSpawningActive => spawningActive;

    public string GetWaveProgressBar()
    {
        if (!spawningActive || lastSpawnedCount == 0) return "[==========]";
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        int enemiesLeft = enemies.Length;
        float progress = 1f - ((float)enemiesLeft / lastSpawnedCount);
        progress = Mathf.Clamp01(progress);
        
        int filled = Mathf.RoundToInt(progress * 10);
        string bar = "[";
        for (int i = 0; i < 10; i++)
        {
            bar += (i < filled) ? "■" : "-";
        }
        bar += "]";
        return bar;
    }

    public void RestoreWaveState(int waveNum, bool isActive)
    {
        waveNumber = waveNum;
        spawningActive = isActive;
        if (isActive) nextWaveTime = Time.time + timeBetweenWaves;
    }


    void Start()
    {
        TimeManager tm = Object.FindFirstObjectByType<TimeManager>();
        if (tm != null)
        {
            tm.OnNightStart.AddListener(StartSpawning);
            tm.OnDayStart.AddListener(StopSpawning);
        }
    }
    
    void Update()
    {
        if (spawningActive && Time.time >= nextWaveTime)
        {
            if (waveNumber < totalWavesPerNight)
            {
                SpawnWave();
                nextWaveTime = Time.time + timeBetweenWaves;
            }
            else
            {
                spawningActive = false;
                Debug.Log("🏁 All waves spawned for tonight!");
            }
        }
    }

    public bool IsSpawningComplete()
    {
        return waveNumber >= totalWavesPerNight;
    }
    
    void StartSpawning()
    {
        spawningActive = true;
        waveNumber = 0;
        nextWaveTime = Time.time;
        Debug.Log("🌙 Enemy spawning ACTIVE!");
    }
    
    void StopSpawning()
    {
        spawningActive = false;
    }
    
    void SpawnWave()
    {
        waveNumber++;
        
        TimeManager tm = Object.FindFirstObjectByType<TimeManager>();
        int day = tm != null ? tm.currentDay : 1;
        
        // Revised Scaling: Start lower, grow based on day offset
        int scaledEnemies = enemiesPerWave + ((day - 1) * 2) + (waveNumber - 1);
        lastSpawnedCount = scaledEnemies;
        
        Debug.Log("⚔️ WAVE " + waveNumber + "/" + totalWavesPerNight + " - Spawning " + scaledEnemies + " enemies!");
        
        for (int i = 0; i < scaledEnemies; i++)
        {
            if (spawnPoints != null && spawnPoints.Length > 0 && enemyTypes != null && enemyTypes.Length > 0)
            {
                Transform spawnGroup = spawnPoints[Random.Range(0, spawnPoints.Length)];
                Transform actualSpawnPoint = spawnGroup.childCount > 0 ? spawnGroup.GetChild(Random.Range(0, spawnGroup.childCount)) : spawnGroup;
                
                // Add a small random offset so enemies don't overlap perfectly
                Vector3 spawnPos = actualSpawnPoint.position + (Vector3)Random.insideUnitCircle * 0.5f;

                GameObject enemyType = enemyTypes[Random.Range(0, enemyTypes.Length)];
                GameObject enemy = Instantiate(enemyType, spawnPos, Quaternion.identity);
                enemy.layer = 9; // Enemy Layer
                
                EnemyHealth health = enemy.GetComponent<EnemyHealth>();
                if (health != null)
                {
                    // Revised Scaling: Stat boosts start at 0% for Day 1
                    float healthMultiplier = 1f + ((day - 1) * 0.15f) + ((waveNumber - 1) * 0.05f);
                    float damageMultiplier = 1f + ((day - 1) * 0.10f) + ((waveNumber - 1) * 0.05f);
                    
                    health.maxHealth *= healthMultiplier;
                    health.currentHealth = health.maxHealth;
                    health.damage *= damageMultiplier;
                    
                    // Slightly increase speed per day
                    health.moveSpeed *= 1f + ((day - 1) * 0.05f);
                }
                
                enemy.tag = "Enemy";
            }
        }
    }
}

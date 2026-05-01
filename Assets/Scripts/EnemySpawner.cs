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
    
    public int CurrentWave => waveNumber;
    public int TotalWaves => totalWavesPerNight;
    public bool IsSpawningActive => spawningActive;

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
        int difficultyMultiplier = tm != null ? tm.currentDay : 1;
        int scaledEnemies = enemiesPerWave + (difficultyMultiplier - 1);
        
        Debug.Log("⚔️ WAVE " + waveNumber + "/" + totalWavesPerNight + " - Spawning " + scaledEnemies + " enemies!");
        
        for (int i = 0; i < scaledEnemies; i++)
        {
            if (spawnPoints != null && spawnPoints.Length > 0 && enemyTypes != null && enemyTypes.Length > 0)
            {
                Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
                GameObject enemyType = enemyTypes[Random.Range(0, enemyTypes.Length)];
                GameObject enemy = Instantiate(enemyType, spawnPoint.position, Quaternion.identity);
                
                EnemyHealth health = enemy.GetComponent<EnemyHealth>();
                if (health != null)
                {
                    health.maxHealth *= (1 + (difficultyMultiplier - 1) * 0.1f);
                    health.currentHealth = health.maxHealth;
                }
                
                enemy.tag = "Enemy";
            }
        }
    }
}

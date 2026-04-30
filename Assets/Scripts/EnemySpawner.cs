using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawning")]
    public GameObject enemyPrefab;
    public GameObject[] enemyTypes;
    public Transform[] spawnPoints;
    public int enemiesPerWave = 5;
    public float timeBetweenWaves = 30f;
    
    private float nextWaveTime;
    private bool spawningActive = false;
    private int waveNumber = 0;
    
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
            SpawnWave();
            nextWaveTime = Time.time + timeBetweenWaves;
        }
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
        
        // Clear all enemies
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemy in enemies)
        {
            Destroy(enemy);
        }
        
        Debug.Log("☀️ Enemies cleared!");
    }
    
    void SpawnWave()
    {
        waveNumber++;
        
        // Scale difficulty
        TimeManager tm = Object.FindFirstObjectByType<TimeManager>();
        int difficultyMultiplier = tm != null ? tm.currentDay : 1;
        int scaledEnemies = enemiesPerWave + (difficultyMultiplier - 1);
        
        Debug.Log("⚔️ WAVE " + waveNumber + " - Spawning " + scaledEnemies + " enemies!");
        
        for (int i = 0; i < scaledEnemies; i++)
        {
            if (spawnPoints.Length > 0 && enemyTypes.Length > 0)
            {
                Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
                GameObject enemyType = enemyTypes[Random.Range(0, enemyTypes.Length)];
                GameObject enemy = Instantiate(enemyType, spawnPoint.position, Quaternion.identity);
                
                // Scale enemy health based on day
                EnemyHealth health = enemy.GetComponent<EnemyHealth>();
                if (health != null)
                {
                    health.maxHealth *= (1 + (difficultyMultiplier - 1) * 0.1f); // +10% per day
                    health.currentHealth = health.maxHealth;
                }
                
                enemy.tag = "Enemy";
            }
        }
    }
}

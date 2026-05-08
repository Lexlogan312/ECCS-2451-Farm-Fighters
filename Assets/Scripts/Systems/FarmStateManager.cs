using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Linq;

[System.Serializable]
public class TileSaveData
{
    public Vector3Int position;
    public string tileType; // "dirt" or "soil"
}

[System.Serializable]
public class EnemySaveData
{
    public Vector3 position;
    public float currentHealth;
    public float maxHealth;
    public string enemyName;
}

[System.Serializable]
public class CropSaveData
{
    public Vector3 position;
    public string cropName;
    public int currentStage;
    public float growthTimer;
    public bool isWatered;
    public List<string> traits;
}

[System.Serializable]
public class FarmSceneData
{
    public List<TileSaveData> tiles = new List<TileSaveData>();
    public List<CropSaveData> activeCrops = new List<CropSaveData>();
    public List<EnemySaveData> activeEnemies = new List<EnemySaveData>();
    public CropSaveData heldCrop;
    public bool isHoldingCrop;
    public int waveNumber;
    public bool spawningActive;
}

public class FarmStateManager : MonoBehaviour
{
    public static FarmStateManager Instance;
    public FarmSceneData lastSavedData;
    public bool hasValidSaveData = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SaveFarmState()
    {
        if (SceneManager.GetActiveScene().name != "Farm") return;

        FarmingManager fm = Object.FindFirstObjectByType<FarmingManager>();
        if (fm == null) return;

        lastSavedData = new FarmSceneData();
        hasValidSaveData = true;

        SaveTilemap(fm.dirtMap, "dirt", lastSavedData.tiles);
        SaveTilemap(fm.soilMap, "soil", lastSavedData.tiles);

        CropInstance[] crops = Object.FindObjectsByType<CropInstance>(FindObjectsSortMode.None);
        foreach (var crop in crops)
        {
            if (crop.data == null) continue;
            string resolvedName = !string.IsNullOrEmpty(crop.data.cropName) ? crop.data.cropName : crop.data.name;
            lastSavedData.activeCrops.Add(new CropSaveData
            {
                position = crop.transform.position,
                cropName = resolvedName,
                currentStage = crop.currentStage,
                growthTimer = crop.growthTimer,
                isWatered = crop.isWatered,
                traits = new List<string>(crop.traits)
            });
        }

        EnemyHealth[] enemies = Object.FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None);
        foreach (var enemy in enemies)
        {
            lastSavedData.activeEnemies.Add(new EnemySaveData
            {
                position = enemy.transform.position,
                currentHealth = enemy.currentHealth,
                maxHealth = enemy.maxHealth,
                enemyName = enemy.gameObject.name
            });
        }

        EnemySpawner spawner = Object.FindFirstObjectByType<EnemySpawner>();
        if (spawner != null)
        {
            lastSavedData.waveNumber = spawner.CurrentWave;
            lastSavedData.spawningActive = spawner.IsSpawningActive;
        }

        lastSavedData.heldCrop = fm.heldCrop;
        lastSavedData.isHoldingCrop = fm.isHoldingCrop;
        
        Debug.Log($"Farm state saved: {lastSavedData.tiles.Count} tiles, {lastSavedData.activeCrops.Count} crops, {lastSavedData.activeEnemies.Count} enemies.");
    }

    void SaveTilemap(Tilemap map, string type, List<TileSaveData> list)
    {
        if (map == null) return;
        BoundsInt bounds = map.cellBounds;
        foreach (var pos in bounds.allPositionsWithin)
        {
            if (map.HasTile(pos))
            {
                list.Add(new TileSaveData { position = pos, tileType = type });
            }
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Farm" && hasValidSaveData)
        {
            RestorePlayerPosition();
            StartCoroutine(RestoreRoutine());
        }
    }

    void RestorePlayerPosition()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null || PlayerStatsManager.Instance == null) return;

        string triggerName = PlayerStatsManager.Instance.lastFarmTriggerName;
        if (string.IsNullOrEmpty(triggerName)) return;

        Debug.Log($"Attempting to restore player at anchor: '{triggerName}'");
        
        // Find the trigger by its specific name
        GameObject anchor = GameObject.Find(triggerName);

        if (anchor != null)
        {
            // Spawn .5 units below the trigger, facing down
            Vector3 spawnPos = anchor.transform.position + Vector3.down * 0.5f;
            Debug.Log($"Restoring player to anchor {anchor.name} at {spawnPos}");
            
            PlayerMovement pm = player.GetComponent<PlayerMovement>();
            if (pm != null)
            {
                pm.TeleportTo(spawnPos, "DOWN");
            }
            else
            {
                player.transform.position = spawnPos;
            }
        }
        else
        {
            Debug.LogWarning($"Could not find the return anchor object named '{triggerName}' in the Farm scene!");
        }
    }

    System.Collections.IEnumerator RestoreRoutine()
    {
        yield return null;
        RestoreFarmState();
    }

    public void RestoreFarmState()
    {
        FarmingManager fm = Object.FindFirstObjectByType<FarmingManager>();
        if (fm == null) 
        {
            Debug.LogError("Cannot restore farm state: FarmingManager not found!");
            return;
        }

        if (lastSavedData == null || !hasValidSaveData) return;

        CropInstance[] existingCrops = Object.FindObjectsByType<CropInstance>(FindObjectsSortMode.None);
        foreach (var e in existingCrops) Destroy(e.gameObject);
        
        if (fm.dirtMap) fm.dirtMap.ClearAllTiles();
        if (fm.soilMap) fm.soilMap.ClearAllTiles();

        foreach (var tData in lastSavedData.tiles)
        {
            if (tData.tileType == "dirt" && fm.dirtMap) 
                fm.dirtMap.SetTile(tData.position, fm.dirtTile);
            else if (tData.tileType == "soil" && fm.soilMap)
                fm.soilMap.SetTile(tData.position, fm.soilTile);
            
            if (fm.groundMap) fm.groundMap.SetTile(tData.position, null);
            if (fm.shrubsMap) fm.shrubsMap.SetTile(tData.position, null);
        }

        foreach (var cData in lastSavedData.activeCrops)
        {
            CropData asset = fm.allCropAssets.FirstOrDefault(c => 
                (!string.IsNullOrEmpty(c.cropName) && c.cropName == cData.cropName) ||
                c.name == cData.cropName);
                
            if (asset == null) continue;

            GameObject newCrop = Instantiate(asset.cropPrefab, cData.position, Quaternion.identity);
            newCrop.name = asset.cropName;
            newCrop.tag = "Plant";
            
            CropInstance ci = newCrop.AddComponent<CropInstance>();
            ci.data = asset;
            ci.currentStage = cData.currentStage;
            ci.growthTimer = cData.growthTimer;
            ci.isWatered = cData.isWatered;
            ci.traits = new List<string>(cData.traits);
            ci.isModded = ci.traits.Count > 0;
            
            if (newCrop.GetComponent<Collider2D>() == null)
            {
                CircleCollider2D col = newCrop.AddComponent<CircleCollider2D>();
                col.radius = 0.4f;
                col.isTrigger = true;
            }
            if (newCrop.GetComponent<PlantCombat>() == null)
            {
                newCrop.AddComponent<PlantCombat>();
            }
        }

        EnemyHealth[] existingEnemies = Object.FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None);
        foreach(var e in existingEnemies) Destroy(e.gameObject);

        EnemySpawner spawner = Object.FindFirstObjectByType<EnemySpawner>();
        if (spawner != null && lastSavedData.activeEnemies != null)
        {
            spawner.RestoreWaveState(lastSavedData.waveNumber, lastSavedData.spawningActive);

            foreach(var eData in lastSavedData.activeEnemies)
            {
                GameObject prefabToSpawn = null;
                if (spawner.enemyTypes != null)
                {
                    foreach(var p in spawner.enemyTypes)
                    {
                        if (eData.enemyName.Contains(p.name)) { prefabToSpawn = p; break; }
                    }
                    if (prefabToSpawn == null && spawner.enemyTypes.Length > 0) prefabToSpawn = spawner.enemyTypes[0];
                }

                if (prefabToSpawn != null)
                {
                    GameObject newEnemy = Instantiate(prefabToSpawn, eData.position, Quaternion.identity);
                    EnemyHealth eh = newEnemy.GetComponent<EnemyHealth>();
                    if (eh != null)
                    {
                        eh.maxHealth = eData.maxHealth;
                        eh.currentHealth = eData.currentHealth;
                    }
                    newEnemy.tag = "Enemy";
                }
            }
        }

        fm.heldCrop = lastSavedData.heldCrop;
        fm.isHoldingCrop = lastSavedData.isHoldingCrop;

        Debug.Log("Farm state restored successfully.");
    }
}

using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Linq;

public class FarmingManager : MonoBehaviour
{
    public static FarmingManager Instance;
    
    public enum ToolType { None, Shovel, Hoe, Bucket, Seeds, Move, Sickle }
    
    [Header("Current Selection")]
    public ToolType activeTool = ToolType.None;
    public SeedItem selectedSeed;
    public List<CropData> allCropAssets = new List<CropData>();
    
    [System.NonSerialized] public CropSaveData heldCrop;
    [System.NonSerialized] public bool isHoldingCrop = false;
    [System.NonSerialized] public Vector3 originalPickupPos;
    
    [Header("Tilemaps")]
    public Tilemap groundMap;
    public Tilemap dirtMap;
    public Tilemap soilMap;
    public Tilemap waterMap;
    public Tilemap shrubsMap;
    
    [Header("Tiles")]
    public TileBase dirtTile;
    public TileBase soilTile;
    
    [Header("Energy Costs")]
    public float shovelCost = 5f;
    public float hoeCost = 4f;
    public float bucketCost = 2f;
    public float seedCost = 2f;
    public float moveCost = 2f;
    public float sickleCost = 3f;
    
    private Camera cam;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            transform.SetParent(null);
            DontDestroyOnLoad(gameObject);
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
            OnSceneLoaded(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), UnityEngine.SceneManagement.LoadSceneMode.Single);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        cam = Camera.main;
        groundMap = GameObject.Find("ground")?.GetComponent<Tilemap>();
        dirtMap = GameObject.Find("dirt")?.GetComponent<Tilemap>();
        soilMap = GameObject.Find("tilled_soil")?.GetComponent<Tilemap>();
        waterMap = GameObject.Find("water")?.GetComponent<Tilemap>();
        shrubsMap = GameObject.Find("shrubs")?.GetComponent<Tilemap>();
    }

    void Start()
    {
        if (PlayerStatsManager.Instance == null)
        {
            new GameObject("PlayerStats").AddComponent<PlayerStatsManager>();
        }

        if (InventoryManager.Instance == null)
        {
            var inv = new GameObject("Inventory").AddComponent<InventoryManager>();
            inv.AddSeed("Corn", null, 2);
            inv.AddSeed("Wheat", null, 2);
        }

        RefreshCropList();
    }

    [ContextMenu("Refresh Crop List")]
    public void RefreshCropList()
    {
        CropData[] allCrops = Resources.LoadAll<CropData>("Crops");
        allCropAssets.Clear();
        foreach (var crop in allCrops)
        {
            if (crop != null && crop.cropPrefab != null)
                allCropAssets.Add(crop);
        }
        Debug.Log("Farming system ready with " + allCropAssets.Count + " crop types found in Resources.");
    }

    void Update()
    {
        var kb = Keyboard.current;
        var ms = Mouse.current;
        if (ms == null || kb == null) return;

        if (ms.leftButton.wasPressedThisFrame)
        {
            HandleInteraction();
        }
        
        if (kb.digit1Key.wasPressedThisFrame) activeTool = ToolType.Shovel;
        if (kb.digit2Key.wasPressedThisFrame) activeTool = ToolType.Hoe;
        if (kb.digit3Key.wasPressedThisFrame) activeTool = ToolType.Bucket;
        
        if (kb.digit4Key.wasPressedThisFrame)
        {
            if (activeTool != ToolType.Seeds)
            {
                activeTool = ToolType.Seeds;
                if (selectedSeed == null || !InventoryManager.Instance.HasSeed(selectedSeed))
                {
                    var available = InventoryManager.Instance.GetAllAvailableSeeds();
                    if (available.Count > 0) selectedSeed = available[0];
                }
            }
            else
            {
                CycleCrops();
            }
        }

        if (kb.digit5Key.wasPressedThisFrame)
        {
            if (activeTool == ToolType.Move && isHoldingCrop)
            {
                CancelMove();
            }
            else
            {
                activeTool = ToolType.Move;
            }
        }

        if (kb.digit6Key.wasPressedThisFrame) activeTool = ToolType.Sickle;
    }

    void CycleCrops()
    {
        var available = InventoryManager.Instance.GetAllAvailableSeeds();
        if (available.Count == 0)
        {
            Debug.LogWarning("No seeds in inventory!");
            selectedSeed = null;
            return;
        }
        
        int currentIndex = -1;
        for (int i = 0; i < available.Count; i++)
        {
            if (available[i].IsSameAs(selectedSeed))
            {
                currentIndex = i;
                break;
            }
        }

        int nextIndex = (currentIndex + 1) % available.Count;
        selectedSeed = available[nextIndex];
        Debug.Log("Selected Seed: " + selectedSeed.GetDisplayName());
    }

    void HandleInteraction()
    {
        if (cam == null) return;
        
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPos = cam.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, -cam.transform.position.z));
        mouseWorldPos.z = 0;
        
        Vector3Int cellPos = groundMap != null ? groundMap.WorldToCell(mouseWorldPos) : Vector3Int.zero;
        Vector3 cellCenter = soilMap != null ? soilMap.GetCellCenterWorld(cellPos) : mouseWorldPos;
        
        PlayerStatsManager stats = PlayerStatsManager.Instance;

        switch (activeTool)
        {
            case ToolType.Shovel:
                if (stats.currentEnergy < shovelCost) break;
                bool removed = false;
                if (groundMap != null && groundMap.HasTile(cellPos))
                {
                    groundMap.SetTile(cellPos, null);
                    removed = true;
                }
                if (shrubsMap != null && shrubsMap.HasTile(cellPos))
                {
                    shrubsMap.SetTile(cellPos, null);
                    removed = true;
                }

                if (removed && stats.UseEnergy(shovelCost))
                {
                    dirtMap.SetTile(cellPos, dirtTile);
                }
                break;
                
            case ToolType.Hoe:
                if (stats.currentEnergy < hoeCost) break;
                if (dirtMap != null && dirtMap.HasTile(cellPos))
                {
                    if (stats.UseEnergy(hoeCost))
                    {
                        dirtMap.SetTile(cellPos, null);
                        soilMap.SetTile(cellPos, soilTile);
                    }
                }
                break;
                
            case ToolType.Bucket:
                if (waterMap != null && waterMap.HasTile(cellPos))
                {
                    stats.bucketUses = stats.maxBucketUses;
                    Debug.Log("Bucket refilled!");
                }
                else if (stats.bucketUses > 0 && stats.currentEnergy >= bucketCost)
                {
                    if (WaterCropAt(mouseWorldPos))
                    {
                        stats.UseEnergy(bucketCost);
                    }
                }
                break;
                
            case ToolType.Seeds:
                if (selectedSeed == null || !InventoryManager.Instance.HasSeed(selectedSeed))
                {
                    Debug.Log("No seeds selected or available!");
                    break;
                }
                if (stats.currentEnergy < seedCost) break;
                if (soilMap != null && soilMap.HasTile(cellPos))
                {
                    if (PlantCropAt(cellPos))
                    {
                        stats.UseEnergy(seedCost);
                    }
                }
                break;

            case ToolType.Move:
                if (stats.currentEnergy < moveCost) break;
                if (!isHoldingCrop)
                {
                    CropInstance[] sceneCrops = Object.FindObjectsByType<CropInstance>(FindObjectsSortMode.None);
                    float bestDist = 0.8f;
                    CropInstance bestCrop = null;
                    foreach (var ci in sceneCrops)
                    {
                        if (ci.data == null) continue;
                        float d = Vector2.Distance((Vector2)mouseWorldPos, (Vector2)ci.transform.position);
                        if (d < bestDist) { bestDist = d; bestCrop = ci; }
                    }

                    if (bestCrop != null)
                    {
                        originalPickupPos = bestCrop.transform.position;
                        string resolvedName = !string.IsNullOrEmpty(bestCrop.data.cropName) ? bestCrop.data.cropName : bestCrop.data.name;
                        heldCrop = new CropSaveData
                        {
                            cropName = resolvedName,
                            currentStage = bestCrop.currentStage,
                            growthTimer = bestCrop.growthTimer,
                            isWatered = bestCrop.isWatered,
                            traits = new List<string>(bestCrop.traits)
                        };
                        isHoldingCrop = true;
                        Destroy(bestCrop.gameObject);
                        stats.UseEnergy(moveCost);
                        Debug.Log("Picked up " + heldCrop.cropName);
                    }
                }
                else
                {
                    if (soilMap != null && soilMap.HasTile(cellPos))
                    {
                        Vector3 placePos = soilMap.GetCellCenterWorld(cellPos);
                        bool occupied = false;
                        foreach (var ci in Object.FindObjectsByType<CropInstance>(FindObjectsSortMode.None))
                        {
                            if (Vector2.Distance(ci.transform.position, placePos) < 0.4f)
                            {
                                occupied = true;
                                break;
                            }
                        }

                        if (!occupied)
                        {
                            CropData asset = allCropAssets.FirstOrDefault(c => 
                                (!string.IsNullOrEmpty(c.cropName) && c.cropName == heldCrop.cropName) || 
                                c.name == heldCrop.cropName);

                            if (asset != null && asset.cropPrefab != null)
                            {
                                GameObject newCrop = Instantiate(asset.cropPrefab, placePos, Quaternion.identity);
                                newCrop.name = asset.name;
                                newCrop.tag = "Plant";
                                
                                CropInstance placed = newCrop.GetComponent<CropInstance>() ?? newCrop.AddComponent<CropInstance>();
                                placed.data = asset;
                                placed.currentStage = heldCrop.currentStage;
                                placed.growthTimer = heldCrop.growthTimer;
                                placed.isWatered = heldCrop.isWatered;
                                placed.traits = new List<string>(heldCrop.traits);
                                placed.isModded = placed.traits.Count > 0;
                                
                                if (newCrop.GetComponent<Collider2D>() == null)
                                {
                                    CircleCollider2D col = newCrop.AddComponent<CircleCollider2D>();
                                    col.radius = 0.4f;
                                    col.offset = Vector2.zero;
                                    col.isTrigger = true;
                                }
                                if (newCrop.GetComponent<PlantCombat>() == null)
                                {
                                    newCrop.AddComponent<PlantCombat>();
                                }
                                
                                Debug.Log("Placed " + heldCrop.cropName);
                                heldCrop = null;
                                isHoldingCrop = false;
                                stats.UseEnergy(moveCost);
                            }
                        }
                        else
                        {
                            Debug.Log("Tile occupied.");
                        }
                    }
                }
                break;

            case ToolType.Sickle:
                if (stats.currentEnergy < sickleCost) break;
                if (HarvestCropAt(mouseWorldPos))
                {
                    stats.UseEnergy(sickleCost);
                }
                break;
        }
    }

    void CancelMove()
    {
        if (isHoldingCrop && heldCrop != null)
        {
            CropData asset = allCropAssets.FirstOrDefault(c => 
                (!string.IsNullOrEmpty(c.cropName) && c.cropName == heldCrop.cropName) || 
                c.name == heldCrop.cropName);
                
            if (asset != null && asset.cropPrefab != null)
            {
                GameObject newCrop = Instantiate(asset.cropPrefab, originalPickupPos, Quaternion.identity);
                newCrop.name = asset.name;
                newCrop.tag = "Plant";
                
                CropInstance placed = newCrop.GetComponent<CropInstance>() ?? newCrop.AddComponent<CropInstance>();
                placed.data = asset;
                placed.currentStage = heldCrop.currentStage;
                placed.growthTimer = heldCrop.growthTimer;
                placed.isWatered = heldCrop.isWatered;
                placed.traits = new List<string>(heldCrop.traits);
                placed.isModded = placed.traits.Count > 0;
                
                if (newCrop.GetComponent<Collider2D>() == null)
                {
                    CircleCollider2D col = newCrop.AddComponent<CircleCollider2D>();
                    col.radius = 0.4f;
                    col.offset = Vector2.zero;
                    col.isTrigger = true;
                }
                if (newCrop.GetComponent<PlantCombat>() == null)
                {
                    newCrop.AddComponent<PlantCombat>();
                }
                
                Debug.Log("Canceled Move. Returned " + heldCrop.cropName);
            }
            heldCrop = null;
            isHoldingCrop = false;
        }
    }

    bool WaterCropAt(Vector3 worldPos)
    {
        CropInstance[] sceneCrops = Object.FindObjectsByType<CropInstance>(FindObjectsSortMode.None);
        float bestDist = 0.8f;
        CropInstance bestCrop = null;
        foreach (var ci in sceneCrops)
        {
            if (ci.data == null) continue;
            float d = Vector2.Distance(worldPos, ci.transform.position);
            if (d < bestDist) { bestDist = d; bestCrop = ci; }
        }

        if (bestCrop != null && !bestCrop.isWatered)
        {
            bestCrop.Water();
            PlayerStatsManager.Instance.bucketUses--;
            return true;
        }
        return false;
    }

    bool HarvestCropAt(Vector3 worldPos)
    {
        CropInstance[] sceneCrops = Object.FindObjectsByType<CropInstance>(FindObjectsSortMode.None);
        float bestDist = 0.8f;
        CropInstance bestCrop = null;
        foreach (var ci in sceneCrops)
        {
            if (ci.data == null) continue;
            float d = Vector2.Distance(worldPos, ci.transform.position);
            if (d < bestDist) { bestDist = d; bestCrop = ci; }
        }

        if (bestCrop != null && bestCrop.currentStage >= bestCrop.data.maxGrowthStages - 1)
        {
            PlayerStatsManager stats = PlayerStatsManager.Instance;
            stats.AddGold(bestCrop.data.goldValue);
            
            if (Random.value <= 0.5f)
            {
                InventoryManager.Instance.AddSeed(bestCrop.data.cropName, bestCrop.traits, 1);
            }
            
            if (bestCrop.isModded && Random.value <= 0.3f)
            {
                string[] types = {"red", "blue", "green"};
                stats.AddDNA(types[Random.Range(0,3)], 1);
            }
            
            Destroy(bestCrop.gameObject);
            Debug.Log("Harvested " + bestCrop.data.cropName);
            return true;
        }
        return false;
    }

    bool PlantCropAt(Vector3Int cellPos)
    {
        Vector3 worldPos = soilMap.GetCellCenterWorld(cellPos);
        bool occupied = false;
        foreach (var ci in Object.FindObjectsByType<CropInstance>(FindObjectsSortMode.None))
        {
            if (Vector2.Distance(ci.transform.position, worldPos) < 0.4f)
            { occupied = true; break; }
        }

        if (!occupied)
        {
            CropData asset = allCropAssets.FirstOrDefault(c => 
                (!string.IsNullOrEmpty(c.cropName) && c.cropName == selectedSeed.cropName) || 
                c.name == selectedSeed.cropName);

            if (asset != null && asset.cropPrefab != null)
            {
                if (InventoryManager.Instance.ConsumeSeed(selectedSeed))
                {
                    GameObject newCrop = Instantiate(asset.cropPrefab, worldPos, Quaternion.identity);
                    newCrop.name = asset.name;
                    newCrop.tag = "Plant";
                    
                    CropInstance instance = newCrop.AddComponent<CropInstance>();
                    instance.data = asset;
                    instance.traits = new List<string>(selectedSeed.traits);
                    instance.isModded = instance.traits.Count > 0;
                    
                    if (newCrop.GetComponent<Collider2D>() == null)
                    {
                        CircleCollider2D col = newCrop.AddComponent<CircleCollider2D>();
                        col.radius = 0.4f;
                        col.offset = Vector2.zero; // Explicitly zero offset
                        col.isTrigger = true;
                    }
                    
                    if (newCrop.GetComponent<PlantCombat>() == null)
                    {
                        newCrop.AddComponent<PlantCombat>();
                    }
                    
                    Debug.Log("Planted " + selectedSeed.GetDisplayName());
                    
                    if (!InventoryManager.Instance.HasSeed(selectedSeed))
                    {
                        var available = InventoryManager.Instance.GetAllAvailableSeeds();
                        selectedSeed = available.Count > 0 ? available[0] : null;
                    }
                    return true;
                }
            }
        }
        return false;
    }
}

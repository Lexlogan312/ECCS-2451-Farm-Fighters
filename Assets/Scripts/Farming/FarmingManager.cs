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
        
        AutoCycleSeed();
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

    public void AutoCycleSeed()
    {
        if (selectedSeed != null && InventoryManager.Instance.HasSeed(selectedSeed)) return;

        var available = InventoryManager.Instance.GetAllAvailableSeeds();
        selectedSeed = available.Count > 0 ? available[0] : null;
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
                    if (TryPickUpCrop(mouseWorldPos))
                    {
                        stats.UseEnergy(moveCost);
                    }
                }
                else
                {
                    if (soilMap != null && soilMap.HasTile(cellPos))
                    {
                        Vector3 placePos = soilMap.GetCellCenterWorld(cellPos);
                        if (!IsCellOccupied(placePos))
                        {
                            CropData asset = allCropAssets.FirstOrDefault(c => 
                                (!string.IsNullOrEmpty(c.cropName) && c.cropName == heldCrop.cropName) || 
                                c.name == heldCrop.cropName);

                            if (asset != null && asset.cropPrefab != null)
                            {
                                ForcePlant(cellPos, new SeedItem(heldCrop.cropName, heldCrop.traits), heldCrop.currentStage, heldCrop.growthTimer, heldCrop.isWatered);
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

    bool IsCellOccupied(Vector3 worldPos)
    {
        CropInstance[] sceneCrops = Object.FindObjectsByType<CropInstance>(FindObjectsSortMode.None);
        foreach (var ci in sceneCrops)
        {
            if (Vector2.Distance(ci.transform.position, worldPos) < 0.4f) return true;
        }
        return false;
    }

    public void ForcePlant(Vector3Int cellPos, SeedItem seed, int stage = 0, float timer = 0, bool watered = false)
    {
        CropData asset = allCropAssets.FirstOrDefault(c => 
                (!string.IsNullOrEmpty(c.cropName) && c.cropName == seed.cropName) || 
                c.name == seed.cropName);

        if (asset == null || asset.cropPrefab == null) return;

        Vector3 worldPos = soilMap.GetCellCenterWorld(cellPos);
        GameObject newCrop = Instantiate(asset.cropPrefab, worldPos, Quaternion.identity);
        newCrop.name = asset.name;
        newCrop.tag = "Plant";
        
        CropInstance ci = newCrop.GetComponent<CropInstance>() ?? newCrop.AddComponent<CropInstance>();
        ci.data = asset;
        ci.currentStage = stage;
        ci.growthTimer = timer;
        ci.isWatered = watered;
        ci.traits = new List<string>(seed.traits);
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

    void CancelMove()
    {
        if (isHoldingCrop && heldCrop != null)
        {
            Vector3Int cell = groundMap.WorldToCell(originalPickupPos);
            ForcePlant(cell, new SeedItem(heldCrop.cropName, heldCrop.traits), heldCrop.currentStage, heldCrop.growthTimer, heldCrop.isWatered);
            
            Debug.Log("Canceled Move. Returned " + heldCrop.cropName);
            heldCrop = null;
            isHoldingCrop = false;
        }
    }

    CropInstance GetClosestCrop(Vector3 pos, float maxRadius = 0.8f)
    {
        CropInstance[] sceneCrops = Object.FindObjectsByType<CropInstance>(FindObjectsSortMode.None);
        CropInstance bestCrop = null;
        float bestDist = maxRadius;
        foreach (var ci in sceneCrops)
        {
            if (ci.data == null) continue;
            float d = Vector2.Distance(pos, ci.transform.position);
            if (d < bestDist) { bestDist = d; bestCrop = ci; }
        }
        return bestCrop;
    }

    bool TryPickUpCrop(Vector3 pos)
    {
        CropInstance crop = GetClosestCrop(pos);
        if (crop != null)
        {
            originalPickupPos = crop.transform.position;
            string resolvedName = !string.IsNullOrEmpty(crop.data.cropName) ? crop.data.cropName : crop.data.name;
            heldCrop = new CropSaveData
            {
                cropName = resolvedName,
                currentStage = crop.currentStage,
                growthTimer = crop.growthTimer,
                isWatered = crop.isWatered,
                traits = new List<string>(crop.traits)
            };
            isHoldingCrop = true;
            Destroy(crop.gameObject);
            Debug.Log("Picked up " + heldCrop.cropName);
            return true;
        }
        return false;
    }

    bool WaterCropAt(Vector3 pos)
    {
        CropInstance bestCrop = GetClosestCrop(pos);
        if (bestCrop != null && !bestCrop.isWatered && bestCrop.currentStage < bestCrop.data.maxGrowthStages - 1)
        {
            bestCrop.Water();
            PlayerStatsManager.Instance.bucketUses--;
            return true;
        }
        return false;
    }

    bool HarvestCropAt(Vector3 pos)
    {
        CropInstance bestCrop = GetClosestCrop(pos);
        if (bestCrop != null && bestCrop.currentStage >= bestCrop.data.maxGrowthStages - 1)
        {
            PlayerStatsManager stats = PlayerStatsManager.Instance;
            
            MultiHarvestTrait multiTrait = bestCrop.GetComponent<MultiHarvestTrait>();
            if (multiTrait != null && multiTrait.harvestsLeft > 1)
            {
                multiTrait.harvestsLeft--;
                stats.AddGold(bestCrop.data.goldValue / 2);
                Debug.Log($"{bestCrop.data.cropName} harvested. {multiTrait.harvestsLeft} remaining.");
                return true;
            }

            stats.AddGold(bestCrop.data.goldValue);
            
            float rand = Random.value;
            int seedsToGive = 0;
            if (rand <= 0.1f) {
                seedsToGive = 0; // 10% chance for 0 seeds
            } else if (rand <= 0.8f) {
                seedsToGive = 1; // 70% chance for 1 seed
            } else {
                seedsToGive = 2; // 20% chance for 2 seeds
            }

            if (seedsToGive > 0)
            {
                InventoryManager.Instance.AddSeed(bestCrop.data.cropName, bestCrop.traits, seedsToGive);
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
        if (!IsCellOccupied(worldPos))
        {
            if (InventoryManager.Instance.ConsumeSeed(selectedSeed))
            {
                ForcePlant(cellPos, selectedSeed);
                Debug.Log("Planted " + selectedSeed.GetDisplayName());
                AutoCycleSeed();
                return true;
            }
        }
        return false;
    }
}

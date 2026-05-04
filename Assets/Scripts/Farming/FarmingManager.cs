using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Linq;

public class FarmingManager : MonoBehaviour
{
    public enum ToolType { None, Shovel, Hoe, Bucket, Seeds, Move, Sickle }
    
    [Header("Current Selection")]
    public ToolType activeTool = ToolType.None;
    public SeedItem selectedSeed;
    public List<CropData> allCropAssets = new List<CropData>();
    public CropSaveData heldCrop;
    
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

    void Start()
    {
        cam = Camera.main;
        if (!groundMap) groundMap = GameObject.Find("ground")?.GetComponent<Tilemap>();
        if (!dirtMap) dirtMap = GameObject.Find("dirt")?.GetComponent<Tilemap>();
        if (!soilMap) soilMap = GameObject.Find("tilled_soil")?.GetComponent<Tilemap>();
        if (!waterMap) waterMap = GameObject.Find("water")?.GetComponent<Tilemap>();
        if (!shrubsMap) shrubsMap = GameObject.Find("shrubs")?.GetComponent<Tilemap>();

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

        if (kb.digit5Key.wasPressedThisFrame) activeTool = ToolType.Move;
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
                if (heldCrop == null)
                {
                    Collider2D[] hits = Physics2D.OverlapCircleAll(mouseWorldPos, 0.5f);
                    foreach (var hit in hits)
                    {
                        CropInstance crop = hit.GetComponent<CropInstance>();
                        if (crop != null)
                        {
                            heldCrop = new CropSaveData
                            {
                                cropName = crop.data.cropName,
                                currentStage = crop.currentStage,
                                isWatered = crop.isWatered,
                                traits = new List<string>(crop.traits)
                            };
                            Destroy(crop.gameObject);
                            stats.UseEnergy(moveCost);
                            Debug.Log("Picked up " + heldCrop.cropName);
                            break;
                        }
                    }
                }
                else
                {
                    if (soilMap != null && soilMap.HasTile(cellPos))
                    {
                        Vector3 worldPos = soilMap.GetCellCenterWorld(cellPos);
                        if (Physics2D.OverlapPoint(worldPos) == null)
                        {
                            CropData asset = allCropAssets.FirstOrDefault(c => c.cropName == heldCrop.cropName);
                            if (asset != null && asset.cropPrefab != null)
                            {
                                GameObject newCrop = Instantiate(asset.cropPrefab, worldPos, Quaternion.identity);
                                newCrop.name = asset.cropName;
                                newCrop.tag = "Plant";
                                
                                CropInstance ci = newCrop.AddComponent<CropInstance>();
                                ci.data = asset;
                                ci.currentStage = heldCrop.currentStage;
                                ci.isWatered = heldCrop.isWatered;
                                ci.traits = new List<string>(heldCrop.traits);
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
                                
                                Debug.Log("Placed " + heldCrop.cropName);
                                heldCrop = null;
                                stats.UseEnergy(moveCost);
                            }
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

    bool WaterCropAt(Vector3 worldPos)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(worldPos, 0.5f);
        foreach (var hit in hits)
        {
            CropInstance crop = hit.GetComponent<CropInstance>();
            if (crop != null && !crop.isWatered)
            {
                crop.Water();
                PlayerStatsManager.Instance.bucketUses--;
                return true;
            }
        }
        return false;
    }

    bool PlantCropAt(Vector3Int cellPos)
    {
        Vector3 worldPos = soilMap.GetCellCenterWorld(cellPos);
        if (Physics2D.OverlapPoint(worldPos) == null)
        {
            CropData asset = allCropAssets.FirstOrDefault(c => c.cropName == selectedSeed.cropName);
            if (asset != null && asset.cropPrefab != null)
            {
                if (InventoryManager.Instance.ConsumeSeed(selectedSeed))
                {
                    GameObject newCrop = Instantiate(asset.cropPrefab, worldPos, Quaternion.identity);
                    newCrop.name = asset.cropName;
                    newCrop.tag = "Plant";
                    
                    CropInstance instance = newCrop.AddComponent<CropInstance>();
                    instance.data = asset;
                    instance.traits = new List<string>(selectedSeed.traits);
                    instance.isModded = instance.traits.Count > 0;
                    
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

    bool HarvestCropAt(Vector3 worldPos)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(worldPos, 0.5f);
        foreach (var hit in hits)
        {
            CropInstance crop = hit.GetComponent<CropInstance>();
            if (crop != null && crop.currentStage >= crop.data.maxGrowthStages - 1)
            {
                PlayerStatsManager stats = PlayerStatsManager.Instance;
                stats.AddGold(crop.data.goldValue);
                
                // 50% chance for seed
                if (Random.value <= 0.5f)
                {
                    InventoryManager.Instance.AddSeed(crop.data.cropName, crop.traits, 1);
                }
                
                // 30% chance for DNA (if modded)
                if (crop.isModded && Random.value <= 0.3f)
                {
                    string[] types = {"red", "blue", "green"};
                    stats.AddDNA(types[Random.Range(0,3)], 1);
                }
                
                Destroy(crop.gameObject);
                Debug.Log("Harvested " + crop.data.cropName);
                return true;
            }
        }
        return false;
    }
}
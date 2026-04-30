using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class FarmingManager : MonoBehaviour
{
    public enum ToolType { None, Shovel, Hoe, Bucket, Seeds, Sickle }
    
    [Header("Current Selection")]
    public ToolType activeTool = ToolType.None;
    public CropData selectedCrop;
    public List<CropData> availableCrops = new List<CropData>();
    
    [Header("Tilemaps")]
    public Tilemap groundMap;
    public Tilemap dirtMap;
    public Tilemap soilMap;
    public Tilemap waterMap;
    public Tilemap shrubsMap;
    
    [Header("Tiles")]
    public TileBase dirtTile;
    public TileBase soilTile;
    
    [Header("Bucket Settings")]
    public int bucketUses = 0;
    public int maxBucketUses = 10;

    [Header("Energy Costs")]
    public float shovelCost = 5f;
    public float hoeCost = 4f;
    public float bucketCost = 2f;
    public float seedCost = 2f;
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

        // Ensure PlayerStatsManager exists
        if (FindObjectOfType<PlayerStatsManager>() == null)
        {
            new GameObject("PlayerStats").AddComponent<PlayerStatsManager>();
        }

        RefreshCropList();
    }

    [ContextMenu("Refresh Crop List")]
    public void RefreshCropList()
    {
        CropData[] allCrops = Resources.LoadAll<CropData>("Crops");
        availableCrops.Clear();
        foreach (var crop in allCrops)
        {
            if (crop != null && crop.cropPrefab != null)
                availableCrops.Add(crop);
        }

        if (availableCrops.Count > 0 && (selectedCrop == null || !availableCrops.Contains(selectedCrop)))
            selectedCrop = availableCrops[0];
            
        Debug.Log("Farming system ready with " + availableCrops.Count + " crops.");
    }

    void Update()
    {
        if (Mouse.current == null || Keyboard.current == null) return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            HandleInteraction();
        }
        
        if (Keyboard.current.digit1Key.wasPressedThisFrame) activeTool = ToolType.Shovel;
        if (Keyboard.current.digit2Key.wasPressedThisFrame) activeTool = ToolType.Hoe;
        if (Keyboard.current.digit3Key.wasPressedThisFrame) activeTool = ToolType.Bucket;
        if (Keyboard.current.digit4Key.wasPressedThisFrame) activeTool = ToolType.Seeds;
        if (Keyboard.current.digit6Key.wasPressedThisFrame) activeTool = ToolType.Sickle;
        
        if (Keyboard.current.digit5Key.wasPressedThisFrame)
        {
            CycleCrops();
        }
    }

    void CycleCrops()
    {
        if (availableCrops.Count == 0) RefreshCropList();
        if (availableCrops.Count == 0) return;
        
        int currentIndex = availableCrops.IndexOf(selectedCrop);
        int nextIndex = (currentIndex + 1) % availableCrops.Count;
        selectedCrop = availableCrops[nextIndex];
        Debug.Log("Selected Crop: " + selectedCrop.cropName + " (" + (nextIndex + 1) + "/" + availableCrops.Count + ")");
    }

    void HandleInteraction()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPos = cam.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, -cam.transform.position.z));
        mouseWorldPos.z = 0;
        
        Vector3Int cellPos = groundMap.WorldToCell(mouseWorldPos);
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
                    Debug.Log("Digging dirt at " + cellPos);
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
                        Debug.Log("Tilling soil at " + cellPos);
                    }
                }
                break;
                
            case ToolType.Bucket:
                if (waterMap != null && waterMap.HasTile(cellPos))
                {
                    bucketUses = maxBucketUses;
                    Debug.Log("Bucket refilled!");
                }
                else if (bucketUses > 0 && stats.currentEnergy >= bucketCost)
                {
                    if (WaterCropAt(mouseWorldPos))
                    {
                        stats.UseEnergy(bucketCost);
                    }
                }
                break;
                
            case ToolType.Seeds:
                if (stats.currentEnergy < seedCost) break;
                if (soilMap != null && soilMap.HasTile(cellPos))
                {
                    if (PlantCropAt(cellPos))
                    {
                        stats.UseEnergy(seedCost);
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
        Collider2D hit = Physics2D.OverlapPoint(worldPos);
        if (hit != null)
        {
            CropInstance crop = hit.GetComponent<CropInstance>();
            if (crop != null && !crop.isWatered)
            {
                crop.Water();
                bucketUses--;
                Debug.Log("Watered " + crop.name + ". Bucket uses: " + bucketUses);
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
            if (selectedCrop != null && selectedCrop.cropPrefab != null)
            {
                GameObject newCrop = Instantiate(selectedCrop.cropPrefab, worldPos, Quaternion.identity);
                newCrop.name = selectedCrop.cropName;
                
                CropInstance instance = newCrop.AddComponent<CropInstance>();
                instance.data = selectedCrop;
                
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
                
                Debug.Log("Planted " + selectedCrop.cropName);
                return true;
            }
        }
        return false;
    }

    bool HarvestCropAt(Vector3 worldPos)
    {
        Collider2D hit = Physics2D.OverlapPoint(worldPos);
        if (hit != null)
        {
            CropInstance crop = hit.GetComponent<CropInstance>();
            // Only harvest if mature
            if (crop != null && crop.currentStage >= crop.data.maxGrowthStages - 1)
            {
                PlayerStatsManager stats = PlayerStatsManager.Instance;
                
                // 1. Give Gold (The crop item is "sold" automatically for simplicity, or we add inventory)
                stats.AddGold(crop.data.goldValue);
                
                // 2. 50% chance for seed
                if (Random.value <= 0.5f)
                {
                    Debug.Log("Bonus: Seed found!");
                    // In a real inventory we'd add it back, for now just log
                }
                
                // 3. 30% chance for DNA (if modded)
                if (crop.isModded && Random.value <= 0.3f)
                {
                    stats.AddDNA(5);
                    Debug.Log("Bonus: DNA Sample collected!");
                }
                
                Destroy(crop.gameObject);
                Debug.Log("Harvested " + crop.data.cropName);
                return true;
            }
        }
        return false;
    }
}

using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using TMPro;

public class CropInstance : MonoBehaviour
{
    public CropData data;
    public int currentStage = 0;
    public bool isWatered = false;
    public bool isModded = false;
    public List<string> traits = new List<string>();

    public float growthTimer = 0f;
    private SpriteSelectFrame spriteSelector;
    private PlantCombat combat;
    private SpriteRenderer spriteRenderer;

    private TextMeshPro waterIndicator;
    private TextMeshPro maxGrowthIndicator;
    private TextMeshPro hoverTooltip;
    private bool isHovered = false;

    void Start()
    {
        spriteSelector = GetComponent<SpriteSelectFrame>();
        combat = GetComponent<PlantCombat>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        CreateIndicators();
        ApplyTraits(); 
        
        if (data != null)
        {
            ApplyStats();
        }
        
        UpdateVisuals();
    }

    void ApplyTraits()
    {
        foreach (string traitName in traits)
        {
            switch (traitName.ToLower())
            {
                case "fire": gameObject.AddComponent<FireTrait>(); break;
                case "poison": gameObject.AddComponent<PoisonTrait>(); break;
                case "attack speed": gameObject.AddComponent<AttackSpeedTrait>(); break;
                case "piercing": gameObject.AddComponent<PiercingTrait>(); break;
                case "multi-shot": gameObject.AddComponent<MultiShotTrait>(); break;
                case "armor": gameObject.AddComponent<ArmorTrait>(); break;
                case "thorns": gameObject.AddComponent<ThornsTrait>(); break;
                case "regen": gameObject.AddComponent<RegenTrait>(); break;
                case "shield": gameObject.AddComponent<ShieldTrait>(); break;
                case "fast-grow": gameObject.AddComponent<FastGrowTrait>(); break;
                case "multi-harvest": gameObject.AddComponent<MultiHarvestTrait>(); break;
                case "gold generator": gameObject.AddComponent<GoldGenTrait>(); break;
                case "spread": gameObject.AddComponent<SpreadTrait>(); break;
            }
        }
        
        var appliedTraits = GetComponents<PlantTrait>();
        foreach (var t in appliedTraits) t.ApplyEffect();
        
        if (combat != null) combat.RefreshTraits();
    }

    void CreateIndicators()
    {
        // Water indicator (Drop icon)
        GameObject waterObj = new GameObject("WaterIndicator");
        waterObj.transform.SetParent(transform);
        waterObj.transform.localPosition = new Vector3(0f, 0.7f, -0.1f);
        waterIndicator = waterObj.AddComponent<TextMeshPro>();
        waterIndicator.text = "<color=#00BFFF>!</color>"; 
        waterIndicator.fontSize = 6f;
        waterIndicator.fontStyle = FontStyles.Bold;
        waterIndicator.outlineWidth = 0.25f;
        waterIndicator.outlineColor = new Color32(0, 0, 0, 255);
        waterIndicator.alignment = TextAlignmentOptions.Center;
        waterIndicator.sortingOrder = 20;
        waterObj.SetActive(false);

        // Max growth indicator (Star icon)
        GameObject growthObj = new GameObject("MaxGrowthIndicator");
        growthObj.transform.SetParent(transform);
        growthObj.transform.localPosition = new Vector3(0f, 0.7f, -0.1f);
        maxGrowthIndicator = growthObj.AddComponent<TextMeshPro>();
        maxGrowthIndicator.text = "<color=#FFD700>+</color>";
        maxGrowthIndicator.fontSize = 6f;
        maxGrowthIndicator.fontStyle = FontStyles.Bold;
        maxGrowthIndicator.outlineWidth = 0.25f;
        maxGrowthIndicator.outlineColor = new Color32(0, 0, 0, 255);
        maxGrowthIndicator.alignment = TextAlignmentOptions.Center;
        maxGrowthIndicator.sortingOrder = 20;
        growthObj.SetActive(false);

        // Hover Tooltip
        GameObject toolTipObj = new GameObject("HoverTooltip");
        toolTipObj.transform.SetParent(transform);
        toolTipObj.transform.localPosition = new Vector3(0, 1.2f, -0.2f);
        hoverTooltip = toolTipObj.AddComponent<TextMeshPro>();
        hoverTooltip.fontSize = 3.5f; // Decreased from 5
        hoverTooltip.fontStyle = FontStyles.Bold;
        hoverTooltip.outlineWidth = 0.15f;
        hoverTooltip.outlineColor = new Color32(0, 0, 0, 255);
        hoverTooltip.alignment = TextAlignmentOptions.Center;
        hoverTooltip.sortingOrder = 20;
        
        UpdateTooltipText();
        hoverTooltip.gameObject.SetActive(false);
    }

    void UpdateTooltipText()
    {
        if (hoverTooltip == null) return;
        
        Transform quad = hoverTooltip.transform.Find("QuadBG");

        if (traits.Count == 0)
        {
            hoverTooltip.text = "";
            if (quad != null) quad.gameObject.SetActive(false);
        }
        else
        {
            string traitList = string.Join("\n", traits.Select(t => $"{t}"));
            hoverTooltip.text = $"<color=#E022FF>{traitList}</color>";
            
            GameObject bgObj;
            if (quad == null)
            {
                bgObj = GameObject.CreatePrimitive(PrimitiveType.Quad);
                Destroy(bgObj.GetComponent<Collider>());
                bgObj.name = "QuadBG";
                bgObj.transform.SetParent(hoverTooltip.transform);
                bgObj.transform.localPosition = new Vector3(0, 0, 0.1f);
                
                Renderer bgRenderer = bgObj.GetComponent<Renderer>();
                Material mat = new Material(Shader.Find("Sprites/Default"));
                mat.color = new Color(0, 0, 0, 0.8f); // Slightly darker
                bgRenderer.material = mat;
                bgRenderer.sortingOrder = 19; 
            }
            else
            {
                bgObj = quad.gameObject;
                Renderer bgRenderer = bgObj.GetComponent<Renderer>();
                if (bgRenderer.sharedMaterial != null) {
                    bgRenderer.sharedMaterial.color = new Color(0, 0, 0, 0.8f);
                }
            }
            
            bgObj.SetActive(true);
            hoverTooltip.ForceMeshUpdate();
            Vector2 bounds = hoverTooltip.GetRenderedValues(false);
            // Reduced padding slightly to match smaller text
            bgObj.transform.localScale = new Vector3(bounds.x + 0.4f, bounds.y + 0.2f, 1f);
        }
    }

    void Update()
    {
        HandleHover();

        if (data == null) return;

        if (currentStage < data.maxGrowthStages - 1)
        {
            if (isWatered)
            {
                float multiplier = HasTrait("fast-grow") ? 2.0f : 1.0f;
                growthTimer += Time.deltaTime * multiplier;
                
                if (growthTimer >= data.timeBetweenStages)
                {
                    Grow();
                }
            }
        }
    }

    void HandleHover()
    {
        if (UnityEngine.InputSystem.Mouse.current == null) return;
        
        Camera cam = Camera.main;
        if (cam == null) return;

        Vector2 mousePos = UnityEngine.InputSystem.Mouse.current.position.ReadValue();
        Vector3 worldPos = cam.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, -cam.transform.position.z));
        worldPos.z = 0;

        float dist = Vector2.Distance(transform.position, worldPos);
        bool hovering = dist < 0.6f;

        if (hovering && !isHovered)
        {
            isHovered = true;
            hoverTooltip.gameObject.SetActive(true);
            UpdateTooltipText();
        }
        else if (!hovering && isHovered)
        {
            isHovered = false;
            hoverTooltip.gameObject.SetActive(false);
        }
    }

    public bool HasTrait(string name)
    {
        return traits.Exists(t => t.Equals(name, System.StringComparison.OrdinalIgnoreCase));
    }

    void Grow()
    {
        currentStage++;
        growthTimer = 0f;
        isWatered = false; 
        
        UpdateVisuals();
        ApplyStats();
        
        if (currentStage >= data.maxGrowthStages - 1)
        {
            if (combat != null) combat.isFullyGrown = true;
            Debug.Log(data.cropName + " is now fully grown!");
            
            if (HasTrait("spread")) TrySpread();
        }
    }

    void TrySpread()
    {
        if (Random.value <= 0.1f)
        {
            FarmingManager fm = FarmingManager.Instance;
            if (fm != null)
            {
                // Find adjacent tilled soil that is empty
                Vector3Int myCell = fm.groundMap.WorldToCell(transform.position);
                Vector3Int[] neighbors = {
                    myCell + Vector3Int.up, myCell + Vector3Int.down,
                    myCell + Vector3Int.left, myCell + Vector3Int.right
                };

                foreach (var n in neighbors)
                {
                    if (fm.soilMap.HasTile(n) && !IsOccupied(n))
                    {
                        // Plant same crop with same traits
                        SeedItem clone = new SeedItem(data.cropName, traits);
                        fm.ForcePlant(n, clone);
                        Debug.Log($"{gameObject.name} Spread to {n}!");
                        break;
                    }
                }
            }
        }
    }

    bool IsOccupied(Vector3Int cell)
    {
        Vector3 pos = FarmingManager.Instance.soilMap.GetCellCenterWorld(cell);
        CropInstance[] crops = Object.FindObjectsByType<CropInstance>(FindObjectsSortMode.None);
        foreach(var c in crops) {
            if (Vector2.Distance(c.transform.position, pos) < 0.1f) return true;
        }
        return false;
    }

    public void Water()
    {
        if (!isWatered && currentStage < data.maxGrowthStages - 1)
        {
            isWatered = true;
            UpdateVisuals();
        }
    }

    void UpdateVisuals()
    {
        if (spriteSelector != null)
        {
            spriteSelector.spriteIndex = currentStage;
            spriteSelector.ChangeSprite(currentStage);
        }

        bool isMature = currentStage >= data.maxGrowthStages - 1;
        
        if (waterIndicator != null)
            waterIndicator.gameObject.SetActive(!isWatered && !isMature);

        if (maxGrowthIndicator != null)
            maxGrowthIndicator.gameObject.SetActive(isMature);

        if (spriteRenderer != null)
        {
            if (!isWatered && !isMature)
                spriteRenderer.color = new Color(0.8f, 0.8f, 1f);
            else
                spriteRenderer.color = Color.white;
        }
    }

    void ApplyStats()
    {
        if (combat == null || data == null) return;

        float hpRatio = 1f;
        float dmgRatio = 1f;

        if (currentStage == 0) // Sprout
        {
            hpRatio = 0.2f;
            dmgRatio = 0.25f;
        }
        else if (currentStage < data.maxGrowthStages - 1) // Growing
        {
            hpRatio = 0.5f;
            dmgRatio = 0.5f;
        }

        combat.maxHealth = data.maxHealth * hpRatio;
        
        if (currentStage >= data.maxGrowthStages - 1)
        {
            var appliedTraits = GetComponents<PlantTrait>();
            foreach (var t in appliedTraits) t.ApplyEffect();
        }

        combat.currentHealth = combat.maxHealth;
        combat.damage = data.damage * dmgRatio;
        combat.attackRange = data.attackRange;
        combat.attackSpeed = data.attackSpeed;
        combat.baseAttackColor = data.attackColor;
        
        combat.isFullyGrown = (currentStage >= data.maxGrowthStages - 1);
    }
}

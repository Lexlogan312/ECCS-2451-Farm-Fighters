using UnityEngine;
using System.Collections.Generic;

public class CropInstance : MonoBehaviour
{
    public CropData data;
    public int currentStage = 0;
    public bool isWatered = false;
    public bool isModded = false;
    public List<string> traits = new List<string>();

    private float growthTimer = 0f;
    private SpriteSelectFrame spriteSelector;
    private PlantCombat combat;
    private SpriteRenderer spriteRenderer;

    private GameObject waterIndicator;
    private GameObject maxGrowthIndicator;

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
                case "multi-shot": gameObject.AddComponent<MultiShotTrait>(); break;
                case "piercing": gameObject.AddComponent<PiercingTrait>(); break;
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
    }

    void CreateIndicators()
    {
        waterIndicator = GameObject.CreatePrimitive(PrimitiveType.Quad);
        Destroy(waterIndicator.GetComponent<MeshCollider>());
        waterIndicator.name = "WaterIndicator";
        waterIndicator.transform.SetParent(transform);
        waterIndicator.transform.localPosition = new Vector3(0, 0.5f, -0.1f);
        waterIndicator.transform.localScale = new Vector3(0.2f, 0.2f, 1f);
        waterIndicator.GetComponent<Renderer>().material.color = Color.blue;
        waterIndicator.SetActive(false);

        maxGrowthIndicator = GameObject.CreatePrimitive(PrimitiveType.Quad);
        Destroy(maxGrowthIndicator.GetComponent<MeshCollider>());
        maxGrowthIndicator.name = "MaxGrowthIndicator";
        maxGrowthIndicator.transform.SetParent(transform);
        maxGrowthIndicator.transform.localPosition = new Vector3(0, 0.7f, -0.1f);
        maxGrowthIndicator.transform.localScale = new Vector3(0.15f, 0.15f, 1f);
        maxGrowthIndicator.GetComponent<Renderer>().material.color = Color.yellow;
        maxGrowthIndicator.SetActive(false);
    }

    void Update()
    {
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
        // 10% chance to plant adjacent
        if (Random.value <= 0.1f)
        {
            // Simple logic: FarmingManager would handle this, 
            // but we'll just log it for now as a "Trait Triggered"
            Debug.Log($"{gameObject.name} Spread Trait triggered!");
        }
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
            waterIndicator.SetActive(!isWatered && !isMature);

        if (maxGrowthIndicator != null)
            maxGrowthIndicator.SetActive(isMature);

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
        
        combat.isFullyGrown = (currentStage >= data.maxGrowthStages - 1);
    }
}

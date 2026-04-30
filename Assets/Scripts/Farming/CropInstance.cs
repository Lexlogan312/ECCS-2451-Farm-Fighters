using UnityEngine;

public class CropInstance : MonoBehaviour
{
    public CropData data;
    public int currentStage = 0;
    public bool isWatered = false;
    public bool isModded = false;

    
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
        
        if (data != null)
        {
            ApplyStats();
        }
        
        UpdateVisuals();
    }

    void CreateIndicators()
    {
        // Water indicator (Blue dot)
        waterIndicator = GameObject.CreatePrimitive(PrimitiveType.Quad);
        Destroy(waterIndicator.GetComponent<MeshCollider>());
        waterIndicator.name = "WaterIndicator";
        waterIndicator.transform.SetParent(transform);
        waterIndicator.transform.localPosition = new Vector3(0, 0.5f, -0.1f);
        waterIndicator.transform.localScale = new Vector3(0.2f, 0.2f, 1f);
        waterIndicator.GetComponent<Renderer>().material.color = Color.blue;
        waterIndicator.SetActive(false);

        // Max growth indicator (Gold/Yellow star-like dot)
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
                growthTimer += Time.deltaTime;
                if (growthTimer >= data.timeBetweenStages)
                {
                    Grow();
                }
            }
        }
    }

    void Grow()
    {
        currentStage++;
        growthTimer = 0f;
        isWatered = false; // Needs water for the next stage
        
        UpdateVisuals();
        ApplyStats();
        
        if (currentStage >= data.maxGrowthStages - 1)
        {
            if (combat != null) combat.isFullyGrown = true;
            Debug.Log(data.cropName + " is now fully grown!");
        }
    }

    public void Water()
    {
        if (!isWatered && currentStage < data.maxGrowthStages - 1)
        {
            isWatered = true;
            UpdateVisuals();
            Debug.Log(data.cropName + " has been watered!");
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
        {
            waterIndicator.SetActive(!isWatered && !isMature);
        }

        if (maxGrowthIndicator != null)
        {
            maxGrowthIndicator.SetActive(isMature);
        }

        if (spriteRenderer != null)
        {
            if (!isWatered && !isMature)
            {
                spriteRenderer.color = new Color(0.8f, 0.8f, 1f); // Subtle thirst tint
            }
            else
            {
                spriteRenderer.color = Color.white;
            }
        }
    }

    void ApplyStats()
    {
        if (combat == null || data == null) return;

        float ratio = (float)(currentStage + 1) / data.maxGrowthStages;
        combat.maxHealth = data.maxHealth * ratio;
        combat.currentHealth = combat.maxHealth;
        combat.damage = data.damage * ratio;
        combat.attackRange = data.attackRange;
        combat.attackSpeed = data.attackSpeed;
        
        combat.isFullyGrown = (currentStage >= data.maxGrowthStages - 1);

        // If stats are significantly higher than base, consider it modded
        // Or we let DNAManager set this flag
    }

}

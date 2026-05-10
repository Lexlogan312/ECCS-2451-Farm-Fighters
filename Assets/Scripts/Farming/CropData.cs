using UnityEngine;

[CreateAssetMenu(fileName = "NewCropData", menuName = "Farming/Crop Data")]
public class CropData : ScriptableObject
{
    public string cropName;
    public GameObject cropPrefab;
    public int maxGrowthStages = 4;
    public float timeBetweenStages = 10f;
    
    [Header("Combat Stats (at Maturity)")]
    public float maxHealth = 100f;
    public float damage = 15f;
    public float attackRange = 4f;
    public float attackSpeed = 1f;
    public Color attackColor = Color.yellow;
    public int goldValue = 50;

}

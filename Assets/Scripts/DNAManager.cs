using UnityEngine;

public class DNAManager : MonoBehaviour
{
    public int dnaPerUpgrade = 10;
    
    public void CollectDNA(int amount)
    {
        if (PlayerStatsManager.Instance != null)
        {
            PlayerStatsManager.Instance.AddDNA(amount);
        }
    }
    
    public bool CanUpgrade()
    {
        if (PlayerStatsManager.Instance == null) return false;
        return PlayerStatsManager.Instance.totalDNA >= dnaPerUpgrade;
    }
    
    public void UpgradePlant(PlantCombat plant)
    {
        if (!CanUpgrade()) return;
        
        PlayerStatsManager.Instance.totalDNA -= dnaPerUpgrade;
        
        plant.maxHealth *= 1.25f;
        plant.currentHealth = plant.maxHealth;
        plant.damage *= 1.25f;
        plant.attackRange *= 1.1f;
        
        // Set modded flag for harvest rewards
        CropInstance instance = plant.GetComponent<CropInstance>();
        if (instance != null) instance.isModded = true;
        
        plant.ShowUpgradeEffect();
        
        Debug.Log("✨ Plant UPGRADED! DNA remaining: " + PlayerStatsManager.Instance.totalDNA);
    }
}

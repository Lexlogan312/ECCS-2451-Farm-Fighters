using UnityEngine;

public class DNAManager : MonoBehaviour
{
    public int totalDNA = 0;
    public int dnaPerUpgrade = 10;
    
    public void CollectDNA(int amount)
    {
        totalDNA += amount;
        Debug.Log("🧬 DNA +"+amount+"! Total: " + totalDNA);
    }
    
    public bool CanUpgrade()
    {
        return totalDNA >= dnaPerUpgrade;
    }
    
    public void UpgradePlant(PlantCombat plant)
    {
        if (!CanUpgrade()) return;
        
        totalDNA -= dnaPerUpgrade;
        
        plant.maxHealth *= 1.25f;
        plant.currentHealth = plant.maxHealth;
        plant.damage *= 1.25f;
        plant.attackRange *= 1.1f;
        
        plant.ShowUpgradeEffect(); // Add this line
        
        Debug.Log("✨ Plant UPGRADED! DNA remaining: " + totalDNA);
    }
}
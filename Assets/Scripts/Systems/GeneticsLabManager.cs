using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class GeneticsLabManager : MonoBehaviour
{
    public static GeneticsLabManager Instance;
    public int splicingCost = 100;
    public int dnaCost = 1;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    public void Splice(SeedItem baseSeed, string dnaType)
    {
        string trait = GetRandomTrait(dnaType);
        SpliceSpecific(baseSeed, dnaType, trait);
    }

    public bool SpliceSpecific(SeedItem baseSeed, string dnaType, string specificTrait)
    {
        PlayerStatsManager stats = PlayerStatsManager.Instance;
        if (stats == null || baseSeed == null || string.IsNullOrEmpty(baseSeed.cropName)) 
        {
            Debug.Log("❌ No valid seed selected for splicing!");
            return false;
        }

        if (stats.gold < splicingCost)
        {
            Debug.Log("❌ Not enough gold to splice!");
            return false;
        }

        bool hasDNA = false;
        if (dnaType.ToLower() == "red" && stats.redDNA >= dnaCost) hasDNA = true;
        if (dnaType.ToLower() == "blue" && stats.blueDNA >= dnaCost) hasDNA = true;
        if (dnaType.ToLower() == "green" && stats.greenDNA >= dnaCost) hasDNA = true;

        if (!hasDNA)
        {
            Debug.Log($"❌ Not enough {dnaType} DNA!");
            return false;
        }

        if (baseSeed.traits.Any(t => t.Equals(specificTrait, System.StringComparison.OrdinalIgnoreCase)))
        {
            Debug.Log($"❌ Seed already has the {specificTrait} trait!");
            return false;
        }

        if (baseSeed.traits.Count >= 2)
        {
            Debug.Log("❌ Seed already has max (2) traits!");
            return false;
        }

        stats.gold -= splicingCost;
        stats.AddDNA(dnaType, -dnaCost);

        List<string> newTraits = new List<string>(baseSeed.traits);
        newTraits.Add(specificTrait);
        
        string cropName = baseSeed.cropName;
        InventoryManager.Instance.ConsumeSeed(baseSeed);
        InventoryManager.Instance.AddSeed(cropName, newTraits, 1);
        
        if (FarmingManager.Instance != null)
        {
            FarmingManager.Instance.AutoCycleSeed();
        }
        
        Debug.Log($"✨ Spliced {specificTrait} onto {cropName}!");
        return true;
    }

    string GetRandomTrait(string type)
    {
        string[] red = { "Fire", "Poison", "Attack Speed", "Piercing", "Multi-Shot" };
        string[] blue = { "Armor", "Thorns", "Regen", "Shield" };
        string[] green = { "Fast-Grow", "Multi-Harvest", "Gold Generator", "Spread" };

        switch (type.ToLower())
        {
            case "red": return red[Random.Range(0, red.Length)];
            case "blue": return blue[Random.Range(0, blue.Length)];
            case "green": return green[Random.Range(0, green.Length)];
            default: return "Fire";
        }
    }
}

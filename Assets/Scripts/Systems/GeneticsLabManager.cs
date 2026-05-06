using UnityEngine;
using System.Collections.Generic;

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
        PlayerStatsManager stats = PlayerStatsManager.Instance;
        if (stats == null) return;

        // 1. Check Gold
        if (stats.gold < splicingCost)
        {
            Debug.Log("❌ Not enough gold to splice!");
            return;
        }

        // 2. Check DNA
        bool hasDNA = false;
        if (dnaType.ToLower() == "red" && stats.redDNA >= dnaCost) hasDNA = true;
        if (dnaType.ToLower() == "blue" && stats.blueDNA >= dnaCost) hasDNA = true;
        if (dnaType.ToLower() == "green" && stats.greenDNA >= dnaCost) hasDNA = true;

        if (!hasDNA)
        {
            Debug.Log($"❌ Not enough {dnaType} DNA!");
            return;
        }

        // 3. Consume resources
        stats.gold -= splicingCost;
        stats.AddDNA(dnaType, -dnaCost);

        // 4. Create modded seed
        List<string> newTraits = new List<string>(baseSeed.traits);
        string newTrait = GetRandomTrait(dnaType);
        
        if (newTraits.Count < 2)
        {
            newTraits.Add(newTrait);
            InventoryManager.Instance.ConsumeSeed(baseSeed);
            InventoryManager.Instance.AddSeed(baseSeed.cropName, newTraits, 1);
            Debug.Log($"✨ Spliced {newTrait} onto {baseSeed.cropName}!");
        }
        else
        {
            Debug.Log("❌ Seed already has max (2) traits!");
        }
    }

    public bool SpliceSpecific(SeedItem baseSeed, string dnaType, string specificTrait)
    {
        PlayerStatsManager stats = PlayerStatsManager.Instance;
        if (stats == null) return false;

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

        List<string> newTraits = new List<string>(baseSeed.traits);
        
        if (newTraits.Count < 2)
        {
            stats.gold -= splicingCost;
            stats.AddDNA(dnaType, -dnaCost);

            newTraits.Add(specificTrait);
            InventoryManager.Instance.ConsumeSeed(baseSeed);
            InventoryManager.Instance.AddSeed(baseSeed.cropName, newTraits, 1);
            Debug.Log($"✨ Spliced {specificTrait} onto {baseSeed.cropName}!");
            return true;
        }
        else
        {
            Debug.Log("❌ Seed already has max (2) traits!");
            return false;
        }
    }

    string GetRandomTrait(string type)
    {
        string[] red = { "Fire", "Poison", "Multi-Shot", "Piercing" };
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

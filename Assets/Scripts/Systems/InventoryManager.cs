using UnityEngine;
using System.Collections.Generic;
using System.Linq;

[System.Serializable]
public class SeedItem
{
    public string cropName;
    public List<string> traits = new List<string>();

    public SeedItem(string name)
    {
        cropName = name;
        traits = new List<string>();
    }

    public SeedItem(string name, List<string> existingTraits)
    {
        cropName = name;
        traits = new List<string>(existingTraits);
    }

    public bool IsSameAs(SeedItem other)
    {
        if (other == null) return false;
        if (cropName != other.cropName) return false;
        if (traits.Count != other.traits.Count) return false;

        var t1 = traits.OrderBy(t => t).ToList();
        var t2 = other.traits.OrderBy(t => t).ToList();

        for (int i = 0; i < t1.Count; i++)
        {
            if (t1[i] != t2[i]) return false;
        }
        return true;
    }

    public string GetDisplayName()
    {
        if (traits.Count == 0) return cropName;
        return string.Join(" ", traits) + " " + cropName;
    }
}

[System.Serializable]
public class SeedStack
{
    public SeedItem item;
    public int count;

    public SeedStack(SeedItem item, int count)
    {
        this.item = item;
        this.count = count;
    }
}

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    public List<SeedStack> seedInventory = new List<SeedStack>();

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

    public void AddSeed(string cropName, List<string> traits = null, int count = 1)
    {
        SeedItem newItem = new SeedItem(cropName, traits ?? new List<string>());
        
        SeedStack existing = seedInventory.FirstOrDefault(s => s.item.IsSameAs(newItem));
        if (existing != null)
        {
            existing.count += count;
        }
        else
        {
            seedInventory.Add(new SeedStack(newItem, count));
        }
        
        Debug.Log($"Added {count} {newItem.GetDisplayName()} to inventory.");

        if (FarmingManager.Instance != null)
        {
            FarmingManager.Instance.AutoCycleSeed();
        }
    }

    public bool HasSeed(SeedItem item)
    {
        if (item == null) return false;
        SeedStack stack = seedInventory.FirstOrDefault(s => s.item.IsSameAs(item));
        return stack != null && stack.count > 0;
    }

    public bool ConsumeSeed(SeedItem item)
    {
        if (item == null) return false;
        SeedStack stack = seedInventory.FirstOrDefault(s => s.item.IsSameAs(item));
        if (stack != null && stack.count > 0)
        {
            stack.count--;
            if (stack.count <= 0)
            {
                seedInventory.Remove(stack);
            }
            return true;
        }
        return false;
    }

    public List<SeedItem> GetAllAvailableSeeds()
    {
        return seedInventory.Select(s => s.item).ToList();
    }
}

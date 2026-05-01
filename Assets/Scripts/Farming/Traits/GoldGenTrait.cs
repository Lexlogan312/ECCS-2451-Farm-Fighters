using UnityEngine;

public class GoldGenTrait : PlantTrait
{
    public override string TraitName => "Gold Generator";
    public override string DNAColor => "green";

    public int goldPerDay = 10;

    public override void ApplyEffect()
    {
        TimeManager tm = Object.FindFirstObjectByType<TimeManager>();
        if (tm != null)
        {
            tm.OnDayStart.AddListener(GenerateGold);
        }
    }

    void GenerateGold()
    {
        if (PlayerStatsManager.Instance != null && crop.currentStage >= crop.data.maxGrowthStages - 1)
        {
            PlayerStatsManager.Instance.AddGold(goldPerDay);
            Debug.Log($"{gameObject.name} generated {goldPerDay} gold!");
        }
    }

    private void OnDestroy()
    {
        TimeManager tm = Object.FindFirstObjectByType<TimeManager>();
        if (tm != null)
        {
            tm.OnDayStart.RemoveListener(GenerateGold);
        }
    }
}

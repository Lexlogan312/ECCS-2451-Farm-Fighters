using UnityEngine;

public class MultiHarvestTrait : PlantTrait
{
    public override string TraitName => "Multi-Harvest";
    public override string DNAColor => "green";
    public int harvestsLeft = 3;
    public override void ApplyEffect() => Debug.Log($"{gameObject.name} Multi-Harvest: Can be harvested 3 times!");
}

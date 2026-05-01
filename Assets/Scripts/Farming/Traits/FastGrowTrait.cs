using UnityEngine;

public class FastGrowTrait : PlantTrait
{
    public override string TraitName => "Fast-Grow";
    public override string DNAColor => "green";

    public override void ApplyEffect()
    {
        // This trait is handled in CropInstance or by reducing the stage timer here
        Debug.Log($"{gameObject.name} Fast-Grow Trait: Growth speed increased!");
    }
}

using UnityEngine;

public class MultiShotTrait : PlantTrait
{
    public override string TraitName => "Multi-Shot";
    public override string DNAColor => "red";
    public override void ApplyEffect() => Debug.Log($"{gameObject.name} Multi-Shot: Double projectiles active!");
}

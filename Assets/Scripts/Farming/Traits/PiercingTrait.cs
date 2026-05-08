using UnityEngine;

public class PiercingTrait : PlantTrait
{
    public override string TraitName => "Piercing";
    public override string DNAColor => "red";
    public override void ApplyEffect() => Debug.Log($"{gameObject.name} Piercing: Projectiles pass through enemies!");
}

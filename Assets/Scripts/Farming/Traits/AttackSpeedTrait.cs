using UnityEngine;

public class AttackSpeedTrait : PlantTrait
{
    public override string TraitName => "Attack Speed";
    public override string DNAColor => "red";

    public override void ApplyEffect()
    {
        if (combat != null)
        {
            combat.attackSpeed *= 0.7f; // 30% faster (lower cooldown)
            Debug.Log($"{gameObject.name} Attack Speed Trait: Cooldown reduced to {combat.attackSpeed}");
        }
    }
}

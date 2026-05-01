using UnityEngine;

public class FireTrait : PlantTrait
{
    public override string TraitName => "Fire";
    public override string DNAColor => "red";

    public override void ApplyEffect()
    {
        if (combat != null)
        {
            combat.damage *= 1.5f;
            Debug.Log($"{gameObject.name} Fire Trait: Damage increased to {combat.damage}");
        }
    }
}

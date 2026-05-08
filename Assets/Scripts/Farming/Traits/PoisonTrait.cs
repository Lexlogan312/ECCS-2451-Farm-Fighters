using UnityEngine;
using System.Collections;

public class PoisonTrait : PlantTrait
{
    public override string TraitName => "Poison";
    public override string DNAColor => "red";

    public float poisonDamage = 2f;
    public float duration = 5f;

    public override void ApplyEffect()
    {
        Debug.Log($"{gameObject.name} Poison Trait: Attacks now poison enemies!");
    }

    public override void OnAttack()
    {
        // This is a hook. The actual application is handled in PlantCombat.ApplyDamage
    }
}

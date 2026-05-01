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
        // For simplicity, we'll assume there's a target being handled by PlantCombat
        // We'll let the EnemyHealth handle the DoT logic if possible, 
        // or just apply it here if we can find the target.
    }
}

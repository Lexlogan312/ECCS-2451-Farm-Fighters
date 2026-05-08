using UnityEngine;

public class ShieldTrait : PlantTrait
{
    public override string TraitName => "Shield";
    public override string DNAColor => "blue";
    public float shieldAmount = 50f;
    public bool isShieldActive = true;

    public override void ApplyEffect() => Debug.Log($"{gameObject.name} Shield: Absorbing first 50 damage!");

    public override void OnTakeDamage(float amount) {
        // Implementation logic will be checked in PlantCombat
    }
}

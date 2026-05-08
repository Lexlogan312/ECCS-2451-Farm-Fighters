using UnityEngine;

public class RegenTrait : PlantTrait
{
    public override string TraitName => "Regen";
    public override string DNAColor => "blue";
    public override void ApplyEffect() { InvokeRepeating("Heal", 1f, 1f); }
    void Heal() { if(combat != null) combat.currentHealth = Mathf.Min(combat.currentHealth + 5f, combat.maxHealth); }
}

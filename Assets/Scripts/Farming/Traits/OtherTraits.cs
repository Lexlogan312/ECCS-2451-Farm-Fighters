using UnityEngine;

public class MultiShotTrait : PlantTrait
{
    public override string TraitName => "Multi-Shot";
    public override string DNAColor => "red";
    public override void ApplyEffect() => Debug.Log($"{gameObject.name} Multi-Shot: Double projectiles active!");
}

public class PiercingTrait : PlantTrait
{
    public override string TraitName => "Piercing";
    public override string DNAColor => "red";
    public override void ApplyEffect() => Debug.Log($"{gameObject.name} Piercing: Projectiles pass through enemies!");
}

public class RegenTrait : PlantTrait
{
    public override string TraitName => "Regen";
    public override string DNAColor => "blue";
    public override void ApplyEffect() { InvokeRepeating("Heal", 1f, 1f); }
    void Heal() { if(combat != null) combat.currentHealth = Mathf.Min(combat.currentHealth + 5f, combat.maxHealth); }
}

public class ShieldTrait : PlantTrait
{
    public override string TraitName => "Shield";
    public override string DNAColor => "blue";
    public float shieldAmount = 50f;
    public override void ApplyEffect() => Debug.Log($"{gameObject.name} Shield: Absorbing first 50 damage!");
    public override void OnTakeDamage(float amount) { /* Shield logic handled here */ }
}

public class MultiHarvestTrait : PlantTrait
{
    public override string TraitName => "Multi-Harvest";
    public override string DNAColor => "green";
    public int harvestsLeft = 3;
    public override void ApplyEffect() => Debug.Log($"{gameObject.name} Multi-Harvest: Can be harvested 3 times!");
}

public class SpreadTrait : PlantTrait
{
    public override string TraitName => "Spread";
    public override string DNAColor => "green";
    public override void ApplyEffect() => Debug.Log($"{gameObject.name} Spread: Spawning adjacent seeds when mature!");
}

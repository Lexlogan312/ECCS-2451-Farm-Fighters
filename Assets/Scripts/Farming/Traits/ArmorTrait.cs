using UnityEngine;

public class ArmorTrait : PlantTrait
{
    public override string TraitName => "Armor";
    public override string DNAColor => "blue";

    public override void ApplyEffect()
    {
        if (combat != null)
        {
            combat.maxHealth *= 2f;
            combat.currentHealth = combat.maxHealth;
            Debug.Log($"{gameObject.name} Armor Trait: Max HP doubled to {combat.maxHealth}");
        }
    }
}

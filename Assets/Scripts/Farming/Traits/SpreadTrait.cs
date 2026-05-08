using UnityEngine;

public class SpreadTrait : PlantTrait
{
    public override string TraitName => "Spread";
    public override string DNAColor => "green";
    public override void ApplyEffect() => Debug.Log($"{gameObject.name} Spread: Spawning adjacent seeds when mature!");
}

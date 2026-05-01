using UnityEngine;
using System.Collections.Generic;

public abstract class PlantTrait : MonoBehaviour
{
    public abstract string TraitName { get; }
    public abstract string DNAColor { get; } // red, blue, green
    
    protected CropInstance crop;
    protected PlantCombat combat;

    protected virtual void Awake()
    {
        crop = GetComponent<CropInstance>();
        combat = GetComponent<PlantCombat>();
    }

    public abstract void ApplyEffect();
    public virtual void OnAttack() { }
    public virtual void OnTakeDamage(float amount) { }
}

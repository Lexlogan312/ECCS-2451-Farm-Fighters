using UnityEngine;

public class ThornsTrait : PlantTrait
{
    public override string TraitName => "Thorns";
    public override string DNAColor => "blue";

    public float reflectPercentage = 0.3f;

    public override void ApplyEffect() { }

    public override void OnTakeDamage(float amount)
    {
        // Find nearby enemies and damage them back
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (var enemy in enemies)
        {
            if (Vector3.Distance(transform.position, enemy.transform.position) <= 1.5f)
            {
                var health = enemy.GetComponent<EnemyHealth>();
                if (health != null)
                {
                    health.TakeDamage(amount * reflectPercentage);
                    Debug.Log($"{gameObject.name} Thorns reflected {amount * reflectPercentage} damage!");
                }
            }
        }
    }
}

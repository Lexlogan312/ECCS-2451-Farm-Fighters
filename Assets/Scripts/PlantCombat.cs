using UnityEngine;

public class PlantCombat : MonoBehaviour
{
    [Header("Combat Stats")]
    public float maxHealth = 100f;
    public float currentHealth;
    public float damage = 15f;
    public float attackRange = 4f;
    public float attackSpeed = 1f;
    
    [Header("Status")]
    public bool isFullyGrown = false;
    
    private float lastAttackTime;
    private PlantTrait[] traits;
    
    void Start()
    {
        currentHealth = maxHealth;
        traits = GetComponents<PlantTrait>();
    }
    
    void Update()
    {
        if (!isFullyGrown) return;
        
        if (Time.time >= lastAttackTime + attackSpeed)
        {
            AttackNearestEnemy();
        }
    }
    
    void AttackNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject nearest = null;
        float nearestDist = attackRange;
        
        foreach (GameObject enemy in enemies)
        {
            float dist = Vector3.Distance(transform.position, enemy.transform.position);
            if (dist < nearestDist)
            {
                nearestDist = dist;
                nearest = enemy;
            }
        }
        
        if (nearest != null)
        {
            EnemyHealth enemyHealth = nearest.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
                lastAttackTime = Time.time;
                
                // Trait Hook
                foreach(var trait in traits) trait.OnAttack();
                
                // Visual feedback
                Debug.Log(gameObject.name + " attacked for " + damage + " damage!");
                CreateAttackEffect(nearest.transform.position);
            }
        }
    }
    
    public void TakeDamage(float dmg)
    {
        currentHealth -= dmg;
        Debug.Log(gameObject.name + " took " + dmg + " damage. HP: " + currentHealth);
        
        // Trait Hook
        foreach(var trait in traits) trait.OnTakeDamage(dmg);

        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    void Die()
    {
        Debug.Log(gameObject.name + " was destroyed!");
        Destroy(gameObject);
    }
    
    void CreateAttackEffect(Vector3 position)
    {
        for (int i = 0; i < 3; i++)
        {
            GameObject effect = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            effect.transform.position = position + Random.insideUnitSphere * 0.3f;
            effect.transform.localScale = Vector3.one * Random.Range(0.2f, 0.4f);
            
            Renderer rend = effect.GetComponent<Renderer>();
            rend.material.color = new Color(1f, Random.Range(0.5f, 1f), 0f); // Orange/yellow
            
            Destroy(effect.GetComponent<Collider>());
            Destroy(effect, 0.3f);
        }
    }

    public void ShowUpgradeEffect()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = Color.green;
            Invoke("ResetColor", 0.5f);
        }
    }

    void ResetColor()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.color = Color.white;
    }
}

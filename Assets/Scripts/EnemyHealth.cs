using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Stats")]
    public float maxHealth = 50f;
    public float currentHealth;
    public float moveSpeed = 2f;
    public float damage = 10f;
    public float attackRange = 0.5f;
    public float attackSpeed = 1f;
    
    private Transform target;
    private float lastAttackTime;
    
    void Start()
    {
        currentHealth = maxHealth;
        FindNewTarget();
    }
    
    void Update()
    {
        if (target == null)
        {
            FindNewTarget();
            return;
        }
        
        float distToTarget = Vector3.Distance(transform.position, target.position);
        
        if (distToTarget > attackRange)
        {
            // Move toward target
            Vector3 direction = (target.position - transform.position).normalized;
            transform.position += direction * moveSpeed * Time.deltaTime;
            
            // Flip sprite based on direction
            if (direction.x < 0)
                transform.localScale = new Vector3(-1, 1, 1);
            else if (direction.x > 0)
                transform.localScale = new Vector3(1, 1, 1);
        }
        else
        {
            // Attack target
            if (Time.time >= lastAttackTime + attackSpeed)
            {
                AttackTarget();
                lastAttackTime = Time.time;
            }
        }
    }
    
    void FindNewTarget()
    {
        // 1. First priority: Plants
        GameObject[] plants = GameObject.FindGameObjectsWithTag("Plant");
        if (plants.Length > 0)
        {
            float nearestDist = Mathf.Infinity;
            GameObject nearest = null;
            
            foreach (GameObject plant in plants)
            {
                float dist = Vector3.Distance(transform.position, plant.transform.position);
                if (dist < nearestDist)
                {
                    nearestDist = dist;
                    nearest = plant;
                }
            }
            
            if (nearest != null)
            {
                target = nearest.transform;
                return;
            }
        }
        
        // 2. Second priority: The House
        if (HouseHealth.Instance != null)
        {
            target = HouseHealth.Instance.transform;
            return;
        }

        // 3. Third priority: Player
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            target = player.transform;
        }
    }
    
    void AttackTarget()
    {
        // Damage Plants
        PlantCombat plant = target.GetComponent<PlantCombat>();
        if (plant != null)
        {
            plant.TakeDamage(damage);
            return;
        }

        // Damage House
        HouseHealth house = target.GetComponent<HouseHealth>();
        if (house != null)
        {
            house.TakeDamage(damage);
            return;
        }

        // Damage Player (future proofing)
        // if (target.CompareTag("Player")) ...
    }
    
    public void TakeDamage(float dmg)
    {
        currentHealth -= dmg;
        
        // Flash red
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = Color.red;
            Invoke("ResetColor", 0.1f);
        }
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    void ResetColor()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.color = Color.white;
    }
    
    void Die()
    {
        Debug.Log(gameObject.name + " died!");
        
        // Drop DNA based on types (simple random for now)
        if (PlayerStatsManager.Instance != null)
        {
            string[] types = {"red", "blue", "green"};
            if (Random.value <= 0.3f)
            {
                PlayerStatsManager.Instance.AddDNA(types[Random.Range(0, 3)], 1);
            }
        }
        
        Destroy(gameObject);
    }
}

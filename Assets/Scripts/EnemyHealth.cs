using UnityEngine;
using System.Collections.Generic;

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
    
    // Status Effects
    private class StatusEffect {
        public string type;
        public float endTime;
        public float damagePerTick;
        public float nextTickTime;
    }
    private List<StatusEffect> activeEffects = new List<StatusEffect>();

    void Start()
    {
        currentHealth = maxHealth;
        FindNewTarget();
    }
    
    void Update()
    {
        HandleStatusEffects();

        if (target == null)
        {
            FindNewTarget();
            return;
        }
        
        float distToTarget = Vector3.Distance(transform.position, target.position);
        
        if (distToTarget > attackRange)
        {
            Vector3 direction = (target.position - transform.position).normalized;
            transform.position += direction * moveSpeed * Time.deltaTime;
            
            if (direction.x < 0) transform.localScale = new Vector3(-1, 1, 1);
            else if (direction.x > 0) transform.localScale = new Vector3(1, 1, 1);
        }
        else
        {
            if (Time.time >= lastAttackTime + attackSpeed)
            {
                AttackTarget();
                lastAttackTime = Time.time;
            }
        }
    }

    public void ApplyStatus(string type, float duration, float dmgPerTick)
    {
        activeEffects.Add(new StatusEffect {
            type = type,
            endTime = Time.time + duration,
            damagePerTick = dmgPerTick,
            nextTickTime = Time.time + 1f
        });
        
        // Visual indicator (simple color change)
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.color = type == "burn" ? Color.red : Color.green;
    }

    void HandleStatusEffects()
    {
        for (int i = activeEffects.Count - 1; i >= 0; i--)
        {
            var effect = activeEffects[i];
            if (Time.time >= effect.endTime)
            {
                activeEffects.RemoveAt(i);
                if (activeEffects.Count == 0) ResetColor();
                continue;
            }

            if (Time.time >= effect.nextTickTime)
            {
                TakeDamage(effect.damagePerTick);
                effect.nextTickTime = Time.time + 1f;
            }
        }
    }
    
    void FindNewTarget()
    {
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
            if (nearest != null) { target = nearest.transform; return; }
        }
        
        if (HouseHealth.Instance != null) { target = HouseHealth.Instance.transform; return; }

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) target = player.transform;
    }
    
    void AttackTarget()
    {
        PlantCombat plant = target.GetComponent<PlantCombat>();
        if (plant != null) { plant.TakeDamage(damage); return; }

        HouseHealth house = target.GetComponent<HouseHealth>();
        if (house != null) { house.TakeDamage(damage); return; }
    }
    
    public void TakeDamage(float dmg)
    {
        currentHealth -= dmg;
        
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null && activeEffects.Count == 0)
        {
            sr.color = Color.red;
            Invoke("ResetColor", 0.1f);
        }
        
        if (currentHealth <= 0) Die();
    }
    
    void ResetColor()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.color = Color.white;
    }
    
    void Die()
    {
        if (PlayerStatsManager.Instance != null)
        {
            string[] types = {"red", "blue", "green"};
            if (Random.value <= 0.3f) PlayerStatsManager.Instance.AddDNA(types[Random.Range(0, 3)], 1);
        }
        Destroy(gameObject);
    }
}

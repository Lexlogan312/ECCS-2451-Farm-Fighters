using UnityEngine;
using System.Collections.Generic;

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

    // Trait Caches
    private bool hasMultiShot;
    private bool hasPiercing;
    private bool hasFire;
    private bool hasPoison;
    private ShieldTrait shieldTrait;

    void Start()
    {
        currentHealth = maxHealth;
        RefreshTraits();
    }

    public Color baseAttackColor = Color.yellow;


    public void RefreshTraits()
    {
        traits = GetComponents<PlantTrait>();
        hasMultiShot = false;
        hasPiercing = false;
        hasFire = false;
        hasPoison = false;
        shieldTrait = null;

        foreach (var t in traits)
        {
            if (t is MultiShotTrait) hasMultiShot = true;
            if (t is PiercingTrait) hasPiercing = true;
            if (t is FireTrait) hasFire = true;
            if (t is PoisonTrait) hasPoison = true;
            if (t is ShieldTrait) shieldTrait = (ShieldTrait)t;
        }
    }
    
    void Update()
    {
        if (!isFullyGrown) return;
        
        if (Time.time >= lastAttackTime + attackSpeed)
        {
            AttackEnemies();
        }
    }
    
    void AttackEnemies()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        List<EnemyHealth> targets = new List<EnemyHealth>();

        if (hasPiercing)
        {
            // Hit ALL enemies in range
            foreach (var e in enemies)
            {
                if (Vector3.Distance(transform.position, e.transform.position) <= attackRange)
                {
                    var eh = e.GetComponent<EnemyHealth>();
                    if (eh != null) targets.Add(eh);
                }
            }
        }
        else if (hasMultiShot)
        {
            // Hit nearest 2 enemies
            var sortedEnemies = GetSortedEnemies(enemies);
            for (int i = 0; i < Mathf.Min(2, sortedEnemies.Count); i++)
            {
                targets.Add(sortedEnemies[i]);
            }
        }
        else
        {
            // Hit nearest 1 enemy
            var sortedEnemies = GetSortedEnemies(enemies);
            if (sortedEnemies.Count > 0) targets.Add(sortedEnemies[0]);
        }

        if (targets.Count > 0)
        {
            foreach (var target in targets)
            {
                ApplyDamage(target);
            }
            lastAttackTime = Time.time;
            foreach(var trait in traits) trait.OnAttack();
        }
    }

    List<EnemyHealth> GetSortedEnemies(GameObject[] enemyObjs)
    {
        List<EnemyHealth> list = new List<EnemyHealth>();
        foreach (var e in enemyObjs)
        {
            float dist = Vector3.Distance(transform.position, e.transform.position);
            if (dist <= attackRange)
            {
                var eh = e.GetComponent<EnemyHealth>();
                if (eh != null) list.Add(eh);
            }
        }
        list.Sort((a, b) => Vector3.Distance(transform.position, a.transform.position).CompareTo(Vector3.Distance(transform.position, b.transform.position)));
        return list;
    }

    void ApplyDamage(EnemyHealth enemy)
    {
        enemy.TakeDamage(damage);
        
        if (hasFire) enemy.ApplyStatus("burn", 3f, damage * 0.2f);
        if (hasPoison) enemy.ApplyStatus("poison", 5f, 2f);

        CreateAttackEffect(enemy.transform.position);
    }
    
    public void TakeDamage(float dmg)
    {
        float actualDamage = dmg;

        // Shield Logic
        if (shieldTrait != null && shieldTrait.isShieldActive)
        {
            float absorb = Mathf.Min(actualDamage, shieldTrait.shieldAmount);
            shieldTrait.shieldAmount -= absorb;
            actualDamage -= absorb;
            
            if (shieldTrait.shieldAmount <= 0)
            {
                shieldTrait.isShieldActive = false;
                Debug.Log($"{gameObject.name} Shield broken!");
            }
            else
            {
                Debug.Log($"{gameObject.name} Shield absorbed {absorb} damage. Remaining: {shieldTrait.shieldAmount}");
            }
        }

        currentHealth -= actualDamage;
        Debug.Log(gameObject.name + " took " + actualDamage + " damage. HP: " + currentHealth);
        
        foreach(var trait in traits) trait.OnTakeDamage(actualDamage);

        if (currentHealth <= 0) Die();
    }
    
    void Die()
    {
        Debug.Log(gameObject.name + " was destroyed!");
        Destroy(gameObject);
    }
    
    void CreateAttackEffect(Vector3 position)
    {
        GameObject effect = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        effect.transform.position = position;
        effect.transform.localScale = Vector3.one * 0.3f;
        var rend = effect.GetComponent<Renderer>();
        rend.material.color = hasFire ? Color.red : (hasPoison ? Color.green : baseAttackColor);
        Destroy(effect.GetComponent<Collider>());
        Destroy(effect, 0.2f);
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

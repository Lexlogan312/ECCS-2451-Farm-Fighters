using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Ruccho
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class OnMapPlayerController : MonoBehaviour
    {
        [Header("Movement & Energy")]
        public float baseSpeed = 4f;
        public float runMultiplier = 1.8f;
        public float runEnergyCost = 5f; // Per second
        
        [Header("Combat")]
        public float attackDamage = 25f;
        public float attackRange = 1.2f;
        public float attackCooldown = 0.5f;
        public float attackEnergyCost = 5f;
        
        private float speedPerFrame;
        Vector2 currentPos;
        Vector2 targetPos;
        Vector2 velocity = Vector2.zero;
        Rigidbody2D rigidBody2DRef;
        SpriteRenderer spriteRenderer;

        // State
        private bool isAttacking = false;
        private float lastAttackTime = 0f;
        private string facing = "DOWN"; // UP, DOWN, LEFT, RIGHT
        
        // Sprite Caches
        private Dictionary<string, Sprite[]> idleSprites = new Dictionary<string, Sprite[]>();
        private Dictionary<string, Sprite[]> runSprites = new Dictionary<string, Sprite[]>();
        private Dictionary<string, Sprite[]> attackSprites = new Dictionary<string, Sprite[]>();
        private int animationFrame = 0;
        private float animationTimer = 0f;

        void Start()
        {
            rigidBody2DRef = GetComponent<Rigidbody2D>();
            rigidBody2DRef.bodyType = RigidbodyType2D.Kinematic;
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            if (spriteRenderer == null) spriteRenderer = gameObject.AddComponent<SpriteRenderer>();

            transform.position = new Vector2(Mathf.FloorToInt(transform.position.x) + 0.5f, Mathf.FloorToInt(transform.position.y) + 0.5f);
            currentPos = transform.position;
            targetPos = currentPos;
            speedPerFrame = baseSpeed;

            LoadSprites();
        }

        void LoadSprites()
        {
            string basePath = "Hero/hero/color_1/";
            string[] dirs = { "UP", "DOWN", "LEFT", "RIGHT" };
            
            foreach(var d in dirs)
            {
                idleSprites[d] = Resources.LoadAll<Sprite>($"{basePath}idle/hero_idle_{d}");
                runSprites[d] = Resources.LoadAll<Sprite>($"{basePath}run/hero_run_{d}");
                attackSprites[d] = Resources.LoadAll<Sprite>($"{basePath}attack/hero_attack_{d}");
            }
        }

        private void Update()
        {
            HandleCombat();
            
            if (isAttacking) return;

            bool isRunning = Keyboard.current != null && Keyboard.current.shiftKey.isPressed;
            bool hasEnergy = PlayerStatsManager.Instance != null && PlayerStatsManager.Instance.currentEnergy > 0;
            
            if (isRunning && hasEnergy)
            {
                speedPerFrame = baseSpeed * runMultiplier;
            }
            else
            {
                speedPerFrame = baseSpeed;
            }

            if (Vector2.Distance(targetPos, transform.position) < speedPerFrame * Time.deltaTime)
            {
                transform.position = targetPos;
                UpdateTarget();
            }
            else
            {
                velocity = (targetPos - currentPos).normalized * speedPerFrame;
                transform.position += (Vector3)velocity * Time.deltaTime;
                
                // Drain energy while moving and running
                if (isRunning && hasEnergy && PlayerStatsManager.Instance != null)
                {
                    PlayerStatsManager.Instance.UseEnergy(runEnergyCost * Time.deltaTime);
                }
            }

            UpdateAnimation(velocity.magnitude > 0.1f, isRunning);
        }

        private void HandleCombat()
        {
            if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                if (Time.time >= lastAttackTime + attackCooldown)
                {
                    if (PlayerStatsManager.Instance != null && PlayerStatsManager.Instance.UseEnergy(attackEnergyCost))
                    {
                        PerformAttack();
                    }
                    else if (PlayerStatsManager.Instance == null)
                    {
                        // Fallback if no stats manager
                        PerformAttack();
                    }
                }
            }
        }

        private void PerformAttack()
        {
            isAttacking = true;
            lastAttackTime = Time.time;
            
            // Set Attack Sprite
            if (attackSprites.ContainsKey(facing) && attackSprites[facing].Length > 0)
            {
                spriteRenderer.sprite = attackSprites[facing][0]; 
            }

            Vector2 attackDir = Vector2.down;
            if (facing == "UP") attackDir = Vector2.up;
            if (facing == "LEFT") attackDir = Vector2.left;
            if (facing == "RIGHT") attackDir = Vector2.right;

            Vector2 attackPoint = (Vector2)transform.position + attackDir * 0.8f;
            Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint, attackRange);
            bool hitSomething = false;

            foreach (var hit in hits)
            {
                if (hit.CompareTag("Enemy"))
                {
                    EnemyHealth enemy = hit.GetComponent<EnemyHealth>();
                    if (enemy != null)
                    {
                        enemy.TakeDamage(attackDamage);
                        hitSomething = true;
                    }
                }
            }

            if (hitSomething) Debug.Log("Hit an enemy!");

            Invoke("ResetAttack", 0.25f);
        }

        private void ResetAttack()
        {
            isAttacking = false;
        }

        private void UpdateAnimation(bool isMoving, bool isRunning)
        {
            if (isAttacking) return;

            animationTimer += Time.deltaTime;
            float frameRate = isRunning ? 0.1f : 0.15f;

            if (animationTimer >= frameRate)
            {
                animationTimer = 0f;
                animationFrame++;
            }

            Sprite[] currentSheet = null;

            if (isMoving)
            {
                if (runSprites.ContainsKey(facing)) currentSheet = runSprites[facing];
            }
            else
            {
                if (idleSprites.ContainsKey(facing)) currentSheet = idleSprites[facing];
            }

            if (currentSheet != null && currentSheet.Length > 0)
            {
                spriteRenderer.sprite = currentSheet[animationFrame % currentSheet.Length];
            }
        }

        private void UpdateTarget()
        {
            int x = 0;
            int y = 0;
            
            if (Keyboard.current != null)
            {
                if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed) x += 1;
                if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed) x -= 1;
                if (Keyboard.current.upArrowKey.isPressed || Keyboard.current.wKey.isPressed) y += 1;
                if (Keyboard.current.downArrowKey.isPressed || Keyboard.current.sKey.isPressed) y -= 1;
            }

            // Determine Facing
            if (x > 0) facing = "RIGHT";
            else if (x < 0) facing = "LEFT";
            else if (y > 0) facing = "UP";
            else if (y < 0) facing = "DOWN";

            currentPos = new Vector2(Mathf.FloorToInt(transform.position.x) + 0.5f, Mathf.FloorToInt(transform.position.y) + 0.5f);
            targetPos = currentPos + new Vector2(x, y);
            WalkableTestX = Physics2D.Raycast(currentPos, new Vector2(x, 0), 1.0f);
            if (WalkableTestX)
            {
                if (Mathf.Abs(WalkableTestX.point.x - currentPos.x) > 0.25f)
                {
                    x = 0;
                }
            }
            WalkableTestY = Physics2D.Raycast(currentPos, new Vector2(0, y), 1.0f);
            if (WalkableTestY)
            {
                if (Mathf.Abs(WalkableTestY.point.y - currentPos.y) > 0.25f)
                {
                    y = 0;
                }
            }
            if (x != 0 && y != 0)
            {
                WalkableTestT = Physics2D.Raycast(currentPos, targetPos - currentPos, 1.0f);
                if (WalkableTestT)
                {
                    if (Mathf.Abs(WalkableTestT.point.x - currentPos.x) > 0.25f) x = 0;
                    if (Mathf.Abs(WalkableTestT.point.y - currentPos.y) > 0.25f) x = 0;
                }
            }
            targetPos = currentPos + new Vector2(x, y);
        }
        RaycastHit2D WalkableTestT;
        RaycastHit2D WalkableTestX;
        RaycastHit2D WalkableTestY;
    }
}

using UnityEngine;
using UnityEngine.InputSystem; // This tells Unity we are using the New System

public class PlayerMovement : MonoBehaviour
{
    public float baseSpeed = 4f;
    public float runMultiplier = 1.8f;
    public float runEnergyCost = 5f; // Per second
    
    [Header("Combat")]
    public float attackDamage = 25f;
    public float attackRange = 1.2f;
    public float attackCooldown = 0.5f;
    public float attackEnergyCost = 5f;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private SpriteRenderer spriteRenderer;
    
    private bool isAttacking = false;
    private float lastAttackTime = 0f;
    private string facing = "DOWN"; // UP, DOWN, LEFT, RIGHT

    public string Facing 
    { 
        get { return facing; } 
        set { facing = value; UpdateAnimation(false, false); } 
    }

    public void TeleportTo(Vector3 newPos, string newFacing)
    {
        transform.position = newPos;
        if (rb != null) rb.position = newPos;
        if (!string.IsNullOrEmpty(newFacing))
        {
            Facing = newFacing;
        }
    }
    
    // Sprite Caches
    private System.Collections.Generic.Dictionary<string, Sprite[]> idleSprites = new System.Collections.Generic.Dictionary<string, Sprite[]>();
    private System.Collections.Generic.Dictionary<string, Sprite[]> runSprites = new System.Collections.Generic.Dictionary<string, Sprite[]>();
    private System.Collections.Generic.Dictionary<string, Sprite[]> attackSprites = new System.Collections.Generic.Dictionary<string, Sprite[]>();
    private int animationFrame = 0;
    private float animationTimer = 0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        // Disable the old CharacterAppearance and Animator since we are manually controlling sprites
        CharacterAppearance ca = GetComponent<CharacterAppearance>();
        if (ca != null) ca.enabled = false;
        
        Animator anim = GetComponent<Animator>();
        if (anim != null) anim.enabled = false;

        LoadSprites();
    }

    // This specific function is called automatically by the PlayerInput component
    // when you move the WASD keys or an Analog stick.
    void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
        
        if (moveInput.x > 0) facing = "RIGHT";
        else if (moveInput.x < 0) facing = "LEFT";
        else if (moveInput.y > 0) facing = "UP";
        else if (moveInput.y < 0) facing = "DOWN";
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

    void Update()
    {
        HandleCombat();
        
        bool isRunning = Keyboard.current != null && Keyboard.current.shiftKey.isPressed;
        bool hasEnergy = PlayerStatsManager.Instance != null && PlayerStatsManager.Instance.currentEnergy > 0;
        bool isMoving = moveInput.magnitude > 0.1f;

        UpdateAnimation(isMoving, isRunning && hasEnergy);
    }

    void FixedUpdate()
    {
        if (isAttacking) 
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        bool isRunning = Keyboard.current != null && Keyboard.current.shiftKey.isPressed;
        bool hasEnergy = PlayerStatsManager.Instance != null && PlayerStatsManager.Instance.currentEnergy > 0;
        
        float currentSpeed = baseSpeed;

        if (isRunning && hasEnergy)
        {
            currentSpeed = baseSpeed * runMultiplier;
            if (moveInput.magnitude > 0.1f && PlayerStatsManager.Instance != null)
            {
                PlayerStatsManager.Instance.UseEnergy(runEnergyCost * Time.fixedDeltaTime);
            }
        }

        rb.linearVelocity = moveInput * currentSpeed;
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
                    PerformAttack();
                }
            }
        }
    }

    private void PerformAttack()
    {
        isAttacking = true;
        lastAttackTime = Time.time;
        
        // Reset animation timer for the attack animation
        animationTimer = 0f;
        animationFrame = 0;

        Vector2 attackDir = Vector2.down;
        if (facing == "UP") attackDir = Vector2.up;
        if (facing == "LEFT") attackDir = Vector2.left;
        if (facing == "RIGHT") attackDir = Vector2.right;

        Vector2 attackPoint = (Vector2)transform.position + attackDir * 0.8f;
        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint, attackRange);

        foreach (var hit in hits)
        {
            if (hit.CompareTag("Enemy"))
            {
                EnemyHealth enemy = hit.GetComponent<EnemyHealth>();
                if (enemy != null)
                {
                    enemy.TakeDamage(attackDamage);
                }
            }
        }

        Invoke("ResetAttack", 0.3f);
    }

    private void ResetAttack()
    {
        isAttacking = false;
    }

    private void UpdateAnimation(bool isMoving, bool isRunning)
    {
        animationTimer += Time.deltaTime;
        
        float frameRate = 0.15f;
        if (isRunning) frameRate = 0.1f;
        if (isAttacking) frameRate = 0.05f;

        if (animationTimer >= frameRate)
        {
            animationTimer = 0f;
            animationFrame++;
        }

        Sprite[] currentSheet = null;

        if (isAttacking)
        {
            if (attackSprites.ContainsKey(facing)) currentSheet = attackSprites[facing];
        }
        else if (isMoving)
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
}
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Player : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;
    [SerializeField] private Image hpBar;
    [SerializeField] private GameManager gameManager;
    
    [Header("Overclock Mode")]
    private bool isOverclockActive = false;
    [SerializeField] private float overclockDuration = 5f;
    [SerializeField] private float overclockCooldown = 10f;
    private float overclockTimer = 0f;
    private float overclockCooldownTimer = 0f;
    [SerializeField] private float overclockDamageMultiplier = 1.5f;
    [SerializeField] private float overclockFireRateMultiplier = 2f;
    [SerializeField] private float overclockDamageTakenMultiplier = 1.5f;
    private Color originalColor;
    private Gun playerGun;
    
    [Header("Dash System")]
    [SerializeField] private float dashSpeed = 15f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 1.5f;
    [SerializeField] private float iFrameDuration = 0.25f;
    private bool isDashing = false;
    private bool isInvincible = false;
    private float dashTimer = 0f;
    private float dashCooldownTimer = 0f;
    private float iFrameTimer = 0f;
    private Vector2 dashDirection;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        originalColor = spriteRenderer.color;
        playerGun = GetComponentInChildren<Gun>();
    }
    void Start()
    {
        if (gameManager == null)
        {
            gameManager = FindFirstObjectByType<GameManager>();
        }
        
        if (GameManager.Instance != null)
        {
            maxHealth *= GameManager.Instance.GetDifficultyMultiplier("PlayerHealth");
        }
        
        currentHealth = maxHealth;
        UpdateHpBar();
    }

    
    void Update()
    {
        if (!isDashing)
        {
            MovePlayer();
        }
        HandleDash();
        HandleOverclock();
        if (Input.GetKeyDown(KeyCode.Escape) && gameManager != null)
        {
            gameManager.ShowPauseMenu();
        }
    }

    void MovePlayer()
    {
        Vector2 playerInput = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
        rb.linearVelocity = playerInput.normalized * moveSpeed;
        if (playerInput != Vector2.zero)
        {
            dashDirection = playerInput.normalized;
        }

        if (playerInput.x < 0)
        {
            spriteRenderer.flipX = true;
        }
        else if (playerInput.x > 0)
        {
            spriteRenderer.flipX = false;
        }

        if (animator != null)
        {
            if (playerInput != Vector2.zero)
            {
                animator.SetBool("isRun", true);
            }
            else
            {
                animator.SetBool("isRun", false);
            }
        }
    }

    public void TakeDamage(float damage)
    {
        // I-frame khi đang dash
        if (isInvincible)
        {
            return;
        }
        
        float finalDamage = isOverclockActive ? damage * overclockDamageTakenMultiplier : damage;
        currentHealth -= finalDamage;
        currentHealth = Mathf.Max(currentHealth, 0);
        UpdateHpBar();
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(float healValue)
    {
        currentHealth += healValue;
        currentHealth = Mathf.Min(currentHealth, maxHealth);
        UpdateHpBar();
    }

    private void Die()
    {
        if (gameManager != null)
        {
            gameManager.ShowGameOverMenu();
        }
        Destroy(gameObject);
    }

    private void UpdateHpBar()
    {
        if (hpBar != null)
        {
            hpBar.fillAmount = currentHealth / maxHealth;
        }
    }
    
    void HandleOverclock()
    {
        if (overclockCooldownTimer > 0)
        {
            overclockCooldownTimer -= Time.deltaTime;
        }
        
        if (Input.GetKeyDown(KeyCode.F) && !isOverclockActive && overclockCooldownTimer <= 0)
        {
            ActivateOverclock();
        }
        
        if (isOverclockActive)
        {
            overclockTimer -= Time.deltaTime;
            if (overclockTimer <= 0)
            {
                DeactivateOverclock();
            }
        }
    }
    
    void ActivateOverclock()
    {
        isOverclockActive = true;
        overclockTimer = overclockDuration;
        
        spriteRenderer.color = new Color(1f, 0.3f, 0f);
        
        if (playerGun != null)
        {
            playerGun.SetOverclockMultipliers(overclockDamageMultiplier, overclockFireRateMultiplier);
        }
        
        Debug.Log("OVERCLOCK ACTIVATED!");
    }
    
    void DeactivateOverclock()
    {
        isOverclockActive = false;
        overclockCooldownTimer = overclockCooldown;
        
        spriteRenderer.color = originalColor;
        
        if (playerGun != null)
        {
            playerGun.SetOverclockMultipliers(1f, 1f);
        }
        
        Debug.Log("Overclock ended - Cooldown: " + overclockCooldown + "s");
    }
    
    void HandleDash()
    {
        if (dashCooldownTimer > 0)
        {
            dashCooldownTimer -= Time.deltaTime;
        }
        
        if (iFrameTimer > 0)
        {
            iFrameTimer -= Time.deltaTime;
            if (iFrameTimer <= 0)
            {
                isInvincible = false;
                spriteRenderer.color = originalColor;
            }
            else
            {
                float alpha = Mathf.PingPong(Time.time * 15f, 1f) * 0.5f + 0.5f;
                Color c = originalColor;
                c.a = alpha;
                spriteRenderer.color = c;
            }
        }
        
        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.LeftShift)) 
            && !isDashing && dashCooldownTimer <= 0 && dashDirection != Vector2.zero)
        {
            StartDash();
        }
        
        if (isDashing)
        {
            dashTimer -= Time.deltaTime;
            rb.linearVelocity = dashDirection * dashSpeed;
            
            if (dashTimer <= 0)
            {
                EndDash();
            }
        }
    }
    
    void StartDash()
    {
        isDashing = true;
        isInvincible = true;
        dashTimer = dashDuration;
        iFrameTimer = iFrameDuration;
        
        spriteRenderer.color = new Color(0.5f, 1f, 1f, 0.8f);
        
        Debug.Log("DASH! I-Frame active for " + iFrameDuration + "s");
    }
    
    void EndDash()
    {
        isDashing = false;
        dashCooldownTimer = dashCooldown;
        rb.linearVelocity = Vector2.zero;
        spriteRenderer.color = originalColor;
        
        Debug.Log("Dash ended - Cooldown: " + dashCooldown + "s");
    }
    
    public bool IsInvincible()
    {
        return isInvincible;
    }
}
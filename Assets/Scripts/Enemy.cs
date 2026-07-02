using UnityEngine;
using UnityEngine.UI;

public abstract class Enemy : MonoBehaviour
{
   [SerializeField] protected float enemyMoveSpeed = 1f;
   protected Player player;
   [SerializeField] protected float maxHealth = 100f;
    protected float currentHealth;
    [SerializeField] protected Image hpBar;
    [SerializeField] protected float enterDamage = 10f;
    [SerializeField] protected float stayDamage = 1f;

   protected virtual void Start()
   {
       player = FindAnyObjectByType<Player>();
       
       // Áp dụng difficulty multiplier
       if (GameManager.Instance != null)
       {
           maxHealth *= GameManager.Instance.GetDifficultyMultiplier("EnemyHealth");
           enterDamage *= GameManager.Instance.GetDifficultyMultiplier("EnemyDamage");
           stayDamage *= GameManager.Instance.GetDifficultyMultiplier("EnemyDamage");
       }
       
       currentHealth = maxHealth;
       UpdateHpBar();
    }

    protected virtual void Update()
    {
        MoveTowardsPlayer();
    }

    protected void MoveTowardsPlayer()
    {
        if (player != null)
        {
            transform.position = Vector2.MoveTowards(transform.position, player.transform.position, enemyMoveSpeed * Time.deltaTime);
            FlipEnemy();
        }
        
    }

    protected void FlipEnemy()
    {
        if (player != null)
        {
            if (transform.position.x < player.transform.position.x)
            {
                transform.localScale = new Vector3(1, 1, 1);
            }
            else
            {
                transform.localScale = new Vector3(-1, 1, 1);
            }
        }
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);
        UpdateHpBar();
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        // Cộng điểm khi tiêu diệt enemy
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(GetScoreValue());
        }
        
        Destroy(gameObject);
    }
    
    // Override ở các subclass để trả về điểm khác nhau
    protected virtual int GetScoreValue()
    {
        return 10; // Điểm cơ bản
    }

    protected void UpdateHpBar()
    {
        if (hpBar != null)
        {
            hpBar.fillAmount = currentHealth / maxHealth;
        }
    }


}

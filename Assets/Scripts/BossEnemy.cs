using System;
using UnityEngine;

public class BossEnemy : Enemy
{
    [SerializeField] private GameObject bulletPrefabs;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float bulletSpeed = 20f;
    [SerializeField] private float danTronSpeed = 10f;
    [SerializeField] private float healAmount = 50f;
    [SerializeField] private float bulletDamage = 15f;
    [SerializeField] private GameObject minionPrefabs;
    [SerializeField] private float skillInterval = 2f;
    private float nextSkillTime = 0f;
    [SerializeField] private GameObject usbPrefabs;
    
    // Phase 2 System
    private bool isPhaseTwo = false;
    [SerializeField] private float phaseTwoThreshold = 0.5f;
    [SerializeField] private float phaseTwoSkillInterval = 1f;
    [SerializeField] private Color phaseTwoColor = Color.red;
    private SpriteRenderer spriteRenderer;


    protected override void Start()
    {
        base.Start();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        if (GameManager.Instance != null)
        {
            bulletDamage *= GameManager.Instance.GetDifficultyMultiplier("EnemyDamage");
        }
    }
    
    protected override void Update()
    {
        base.Update();
        
        CheckPhaseTwo();
        
        if (Time.time >= nextSkillTime)
        {
            UseSkill();
        }
    }

    protected override void Die()
    {
        Instantiate(usbPrefabs, transform.position, Quaternion.identity);
        base.Die();
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (player != null)
            {
                player.TakeDamage(enterDamage);
            }
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (player != null)
            {
                player.TakeDamage(stayDamage);
            }
        }
    }

    private void BanDanThuong()
    {
        if (player != null)
        {
            Vector3 directionToPlayer = (player.transform.position - firePoint.position).normalized;
            GameObject bullet = Instantiate(bulletPrefabs, firePoint.position, Quaternion.identity);
            EnemyBullet enemyBullet = bullet.GetComponent<EnemyBullet>();
            if (enemyBullet == null)
            {
                enemyBullet = bullet.AddComponent<EnemyBullet>();
            }
            enemyBullet.SetMovementDirection(directionToPlayer * bulletSpeed);
            enemyBullet.SetDamage(bulletDamage);
        }
    }

    private void BanDanVong()
    {
        const int numberOfBullets = 12;
        float angleStep = 360f / numberOfBullets;
        for (int i = 0; i < numberOfBullets; i++)
        {
            float angle = i * angleStep;
            Vector3 bulletDirection = new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad), 0).normalized;
            GameObject bullet = Instantiate(bulletPrefabs, firePoint.position, Quaternion.identity);
            EnemyBullet enemyBullet = bullet.GetComponent<EnemyBullet>();
            if (enemyBullet == null)
            {
                enemyBullet = bullet.AddComponent<EnemyBullet>();
            }
            enemyBullet.SetMovementDirection(bulletDirection * danTronSpeed);
            enemyBullet.SetDamage(bulletDamage);
        }
    }

    private void HealSelf(float hpAmount)
    {
        currentHealth = Mathf.Min(currentHealth + hpAmount, maxHealth);
        UpdateHpBar();
    }

    private void CreateMinion()
    {
        Instantiate(minionPrefabs, transform.position, Quaternion.identity);
    }

    private void DichChuyen()
    {
        if (player != null)
        {
           transform.position = player.transform.position;
        }
    }

    private void CheckPhaseTwo()
    {
        if (!isPhaseTwo && currentHealth <= maxHealth * phaseTwoThreshold)
        {
            EnterPhaseTwo();
        }
    }
    
    private void EnterPhaseTwo()
    {
        isPhaseTwo = true;
        
        if (spriteRenderer != null)
        {
            spriteRenderer.color = phaseTwoColor;
        }
        
        skillInterval = phaseTwoSkillInterval;

    }
    
    private void RanDomSkill()
    {
        if (isPhaseTwo)
        {
            int skillIndex = UnityEngine.Random.Range(0, 9);
            if (skillIndex < 3)
            {
                BanDanThuong();
                DichChuyen();
            }
            else if (skillIndex < 6)
            {
                BanDanVong();
                DichChuyen();
            }
            else if (skillIndex < 8)
            {
                CreateMinion();
                HealSelf(healAmount);
            }
        }
        else
        {
            int skillIndex = UnityEngine.Random.Range(0, 5);
            switch (skillIndex)
            {
                case 0:
                    BanDanThuong();
                    break;
                case 1:
                    BanDanVong();
                    break;
                case 2:
                    HealSelf(healAmount);
                    break;
                case 3:
                    CreateMinion();
                    break;
                case 4:
                    DichChuyen();
                    break;
            }
        }
    }

    private void UseSkill()
    {
        nextSkillTime = Time.time + skillInterval;
        RanDomSkill();
    }
    
    protected override int GetScoreValue()
    {
        return 500;
    }

}

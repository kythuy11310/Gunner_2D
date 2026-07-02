using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    private Vector3 movementDirection;
    [SerializeField] private float damage = 10f;

    [SerializeField] private GameObject hitEffectPrefab;
    
    void Start()
    {
        Destroy(gameObject, 3f);
    }

    void Update()
    {
        if (movementDirection == Vector3.zero) return;
        transform.position += movementDirection * Time.deltaTime;
        
    }

    public void SetMovementDirection(Vector3 dir)
    {
        movementDirection = dir;
    }
    
    public void SetDamage(float dmg)
    {
        damage = dmg;
    }
    
    public float GetDamage()
    {
        return damage;
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (hitEffectPrefab != null)
            {
                GameObject effect = Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
                Destroy(effect, 1f);
            }
            Destroy(gameObject);
        }
    }
}

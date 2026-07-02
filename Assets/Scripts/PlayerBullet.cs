using UnityEngine;

public class PlayerBullet : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 25f;
    [SerializeField] private float timeToDestroy = 0.5f;

    [SerializeField] private float damage = 20f;
    private float damageMultiplier = 1f;
    [SerializeField] GameObject bloodPrefabs;
    
    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            Physics2D.IgnoreCollision(GetComponent<Collider2D>(), player.GetComponent<Collider2D>());
        }
        
        Destroy(gameObject, timeToDestroy);
    }

    void Update()
    {
        MoveBullet();
    }
    void MoveBullet()
    {
        transform.Translate(Vector2.right * moveSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Enemy enemy = collision.GetComponent<Enemy>();
        if (enemy != null)
        {
            float finalDamage = damage * damageMultiplier;
            enemy.TakeDamage(finalDamage);
            GameObject blood = Instantiate(bloodPrefabs, transform.position, Quaternion.identity);
            Destroy(blood, 1f);
        }
        Destroy(gameObject);
    }
    
    public void SetDamageMultiplier(float multiplier)
    {
        damageMultiplier = multiplier;
    }
}

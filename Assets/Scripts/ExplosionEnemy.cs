using UnityEngine;

public class ExplosionEnemy : Enemy
{
    [SerializeField] private GameObject explosionPrefabs;

     protected override int GetScoreValue()
    {
        return 30; // Nguy hiểm hơn nên điểm cao hơn
    }
    
    private void CreateExplosion()
    {
        if (explosionPrefabs != null)
        {
            Instantiate(explosionPrefabs, transform.position, Quaternion.identity);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (player != null)
            {
                CreateExplosion();
            }
        }
    }


    protected override void Die()
    {
        CreateExplosion();
        base.Die();
    }


}


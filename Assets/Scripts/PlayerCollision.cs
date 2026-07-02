using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private AudioManager audioManager;
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision == null) return;
        
        if (collision.CompareTag("EnemyBullet"))
        {
            Player player = GetComponent<Player>();
            if (player != null)
            {
                EnemyBullet bullet = collision.GetComponent<EnemyBullet>();
                float damage = (bullet != null) ? bullet.GetDamage() : 10f;
                player.TakeDamage(damage);
            }
        }
        else if (collision.CompareTag("Usb"))
        {
            gameManager.ShowWinMenu();
            Destroy(collision.gameObject);
        }
        else if (collision.CompareTag("Energy"))
        {
            if (gameManager != null)
            {
                gameManager.AddEnergy();
            }
            Destroy(collision.gameObject);
            if (audioManager != null)
            {
                audioManager.PlayEnergyCollectSound();
            }
        }
        
    }


}
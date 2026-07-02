using UnityEngine;
using TMPro;

public class Gun : MonoBehaviour
{
    private float rotateOffset = 180f;
    [SerializeField] private Transform firePos;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float shotDelay = 0.15f;
    private float nextShot;
    [SerializeField] private int maxAmmo = 24;
    public int currentAmmo;
    [SerializeField] private TextMeshProUGUI ammoText;
    [SerializeField] private AudioManager audioManager;

    [SerializeField] private float reloadTime = 1.5f;
    private bool isReloading = false;
    private float reloadTimer = 0f;
    
    // Overclock multipliers
    private float damageMultiplier = 1f;
    private float fireRateMultiplier = 1f;
    void Start()
    {
        currentAmmo = maxAmmo;
        UpdateAmmoText();
    }
    void Update()
    {
        RotateGun();
        Shoot();
        Reload();
        HandleReloadTimer();
    }

    void RotateGun()
    {
        // Kiểm tra chuột có trong màn hình không
        Vector3 mousePos = Input.mousePosition;
        if (mousePos.x < 0 || mousePos.x > Screen.width || mousePos.y < 0 || mousePos.y > Screen.height)
        {
            return;
        }
        
        // Kiểm tra camera
        if (Camera.main == null) return;
        
        Vector3 worldMousePos = Camera.main.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, Camera.main.nearClipPlane));
        Vector3 displacement = transform.position - worldMousePos;
        float angle = Mathf.Atan2(displacement.y, displacement.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle + rotateOffset);

        if (angle < -90 || angle > 90)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        else
        {
            transform.localScale = new Vector3(1, -1, 1);
        }
    }

    void Shoot()
    {
        if (Input.GetMouseButton(0) && currentAmmo > 0 && Time.time >= nextShot && !isReloading)
        { 
            Vector3 spawnOffset = firePos.right * 0.3f;
            GameObject bullet = Instantiate(bulletPrefab, firePos.position + spawnOffset, firePos.rotation);
            
            // Áp dụng damage multiplier cho bullet
            PlayerBullet bulletScript = bullet.GetComponent<PlayerBullet>();
            if (bulletScript != null)
            {
                bulletScript.SetDamageMultiplier(damageMultiplier);
            }
            
            // Áp dụng fire rate multiplier
            float adjustedShotDelay = shotDelay / fireRateMultiplier;
            nextShot = Time.time + adjustedShotDelay;
            currentAmmo--;
            UpdateAmmoText();
            if (audioManager != null)
            {
                audioManager.PlayShootSound();
            }
        } 
    }

    void Reload()
    {
        if (!isReloading && (Input.GetKeyDown(KeyCode.R) || Input.GetMouseButtonDown(1)) && currentAmmo < maxAmmo)
        {
            isReloading = true;
            reloadTimer = reloadTime;
            audioManager.PlayReloadSound();
        }
        
    }

    private void UpdateAmmoText()
    {
       if (ammoText != null)
       {
            if (isReloading)
            {
                ammoText.text = $"{reloadTimer:F2}s";
            }
            else
            {
                if (currentAmmo > 0)
                {
                    ammoText.text = currentAmmo.ToString() + " / " + maxAmmo.ToString();
                }
                else
                {
                    ammoText.text = "Empty";
                }
            }
       }
    }

    private void HandleReloadTimer()
    {
        if (isReloading)
        {
            reloadTimer -= Time.deltaTime;
            if (reloadTimer > 0f)
        {
            UpdateAmmoText();
        }
        else
        {
            currentAmmo = maxAmmo;
            isReloading = false;
            UpdateAmmoText();
            }
        }
    }
    
    public void SetOverclockMultipliers(float damage, float fireRate)
    {
        damageMultiplier = damage;
        fireRateMultiplier = fireRate;
    }
}

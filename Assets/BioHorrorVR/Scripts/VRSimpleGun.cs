using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class VRSimpleGun : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform muzzlePoint;
    public float bulletSpeed = 30f;
    public int ammo = 10;
    
    public ParticleSystem muzzleFlash;
    public AudioSource shotSound;
    public TextMeshProUGUI ammoText;

    public InputActionReference fireActionRef;
    public string fireActionName = "Player/Attack"; // Default
    public int maxAmmo = 50; // Increased from 30
    
    private InputAction fireAction;

    void Start()
    {
        ammo = maxAmmo;
        UpdateUI();
        
        if (fireActionRef != null)
        {
            fireAction = fireActionRef.action;
        }
        else
        {
             fireAction = InputSystem.actions.FindAction(fireActionName);
        }
        
        if (fireAction != null) fireAction.Enable();
    }

    void Update()
    {
        if (fireAction != null && fireAction.WasPressedThisFrame())
        {
            Shoot();
        }
        // Mouse fallback for testing
        else if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Shoot();
        }
    }

    void Shoot()
    {
        if (ammo <= 0) 
        {
            if (shotSound != null && !shotSound.isPlaying)
            {
                // Play empty sound?
            }
            return;
        }

        ammo--;
        UpdateUI();

        if (bulletPrefab != null && muzzlePoint != null)
        {
            GameObject bullet = Instantiate(bulletPrefab, muzzlePoint.position, muzzlePoint.rotation);
            Rigidbody rb = bullet.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = muzzlePoint.forward * bulletSpeed;
            }
        }

        if (muzzleFlash != null) muzzleFlash.Play();
        if (shotSound != null) 
        {
            shotSound.Stop();
            shotSound.Play();
        }
    }

    void UpdateUI()
    {
        if (ammoText != null) ammoText.text = "AMMO: " + ammo;
    }
}

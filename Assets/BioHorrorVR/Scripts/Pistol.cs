using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class Pistol : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform muzzlePoint;
    public float bulletSpeed = 50f;
    public int maxAmmo = 10;
    public int currentAmmo;
    
    public ParticleSystem muzzleFlash;
    public AudioSource shotSound;
    public float recoilAmount = 0.1f;

    private XRGrabInteractable grabInteractable;

    void Start()
    {
        currentAmmo = maxAmmo;
        grabInteractable = GetComponent<XRGrabInteractable>();
        if (grabInteractable != null)
        {
            grabInteractable.activated.AddListener(OnTriggerPressed);
        }
    }

    void OnTriggerPressed(ActivateEventArgs args)
    {
        Shoot();
    }

    public void Shoot()
    {
        if (currentAmmo <= 0) return;

        currentAmmo--;

        if (bulletPrefab != null && muzzlePoint != null)
        {
            GameObject bullet = Instantiate(bulletPrefab, muzzlePoint.position, muzzlePoint.rotation);
            Rigidbody rb = bullet.GetComponent<Rigidbody>();
            if (rb != null) rb.linearVelocity = muzzlePoint.forward * bulletSpeed;
        }

        if (muzzleFlash != null) muzzleFlash.Play();
        if (shotSound != null) shotSound.Play();

        transform.localPosition -= Vector3.forward * recoilAmount;
    }

    public void Reload()
    {
        currentAmmo = maxAmmo;
    }
}

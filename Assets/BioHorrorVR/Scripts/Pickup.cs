using UnityEngine;

public class Pickup : MonoBehaviour
{
    public enum PickupType { Ammo, Health }
    public PickupType type;
    public float amount = 50f;
    public int ammoAmount = 30; // Increased from 10
    public AudioClip collectSound;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            bool collected = false;

            if (type == PickupType.Health)
            {
                PlayerHealth ph = other.GetComponent<PlayerHealth>();
                if (ph != null && ph.currentHealth < ph.maxHealth)
                {
                    ph.currentHealth = Mathf.Min(ph.maxHealth, ph.currentHealth + amount);
                    ph.OnHealthChanged?.Invoke(ph.currentHealth / ph.maxHealth);
                    collected = true;
                }
            }
            else if (type == PickupType.Ammo)
            {
                VRSimpleGun gun = other.GetComponentInChildren<VRSimpleGun>();
                if (gun != null)
                {
                    gun.ammo += ammoAmount;
                    // Use reflection or a public method to update UI if needed, 
                    // but VRSimpleGun usually updates in its UpdateUI which is private.
                    // We can call a public UpdateUI if we add it, or just let it happen on next shoot.
                    // For now, let's assume we can trigger it.
                    gun.SendMessage("UpdateUI", SendMessageOptions.DontRequireReceiver);
                    collected = true;
                }
            }

            if (collected)
            {
                if (collectSound != null) AudioSource.PlayClipAtPoint(collectSound, transform.position);
                Destroy(gameObject);
            }
        }
    }
}


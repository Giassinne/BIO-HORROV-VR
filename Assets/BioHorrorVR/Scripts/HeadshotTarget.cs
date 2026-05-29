using UnityEngine;

public class HeadshotTarget : MonoBehaviour
{
    public BossHealth health;
    public float damageMultiplier = 20f; // High multiplier for headshots

    void Start()
    {
        if (health == null) health = GetComponentInParent<BossHealth>();
    }

    public void TakeHeadshot()
    {
        if (health != null)
        {
            // Take half of max health as requested
            float damage = health.maxHealth * 0.5f;
            health.TakeDamage(damage);
            Debug.Log("CRITICAL HEADSHOT! Damage dealt: " + damage);
        }
    }
}

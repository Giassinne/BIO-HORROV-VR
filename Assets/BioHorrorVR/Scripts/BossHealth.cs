using UnityEngine;
using UnityEngine.Events;

public class BossHealth : MonoBehaviour
{
    public float maxHealth = 1500f;
    public float currentHealth;
    
    public UnityEvent<float> OnHealthChanged;
    public UnityEvent OnDeath;
    public UnityEvent OnHalfHealth;

    public GameObject impactEffectPrefab;
    public Transform effectSpawnPoint;

    private bool isDead = false;
    private bool halfHealthTriggered = false;

    void Start()
    {
        currentHealth = maxHealth;
        if (effectSpawnPoint == null) effectSpawnPoint = transform;
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        currentHealth -= amount;
        OnHealthChanged?.Invoke(currentHealth / maxHealth);

        if (impactEffectPrefab != null)
        {
            Instantiate(impactEffectPrefab, effectSpawnPoint.position, effectSpawnPoint.rotation);
        }

        if (!halfHealthTriggered && currentHealth <= maxHealth * 0.5f)
        {
            halfHealthTriggered = true;
            OnHalfHealth?.Invoke();
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;
        
        Debug.Log("Boss Defeated: " + gameObject.name);
        OnDeath?.Invoke();
        
        if (VRSimpleGameManager.Instance != null)
        {
            VRSimpleGameManager.Instance.EndGame(true);
        }
    }
}


using UnityEngine;

public class VRSimpleBullet : MonoBehaviour
{
    public float damage = 20f;
    public float lifeTime = 5f;
    public GameObject impactEffect;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void OnCollisionEnter(Collision collision)
    {
        // Check for shootable buttons
        ShootableButton shootableBtn = collision.gameObject.GetComponent<ShootableButton>();
        if (shootableBtn != null)
        {
            shootableBtn.OnHit();
        }

        // Try BossHealth first
        BossHealth bossH = collision.gameObject.GetComponentInParent<BossHealth>();
        if (bossH != null)
        {
            bossH.TakeDamage(damage);
        }
        else
        {
            // Fallback to VRSimpleBoss if it exists
            VRSimpleBoss bossS = collision.gameObject.GetComponentInParent<VRSimpleBoss>();
            if (bossS != null)
            {
                bossS.TakeDamage(damage);
            }
        }

        if (impactEffect != null)
        {
            GameObject impact = Instantiate(impactEffect, collision.contacts[0].point, Quaternion.LookRotation(collision.contacts[0].normal));
            Destroy(impact, 2f);
        }

        Destroy(gameObject);
    }
}

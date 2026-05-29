using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float damage = 25f;
    public float lifeTime = 3f;
    public GameObject impactEffect;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void OnCollisionEnter(Collision collision)
    {
        HeadshotTarget head = collision.gameObject.GetComponent<HeadshotTarget>();
        ShootableButton shootableBtn = collision.gameObject.GetComponent<ShootableButton>();

        if (head != null)
        {
            head.TakeHeadshot();
        }
        else if (shootableBtn != null)
        {
            shootableBtn.OnHit();
        }
        else
        {
            BossHealth boss = collision.gameObject.GetComponentInParent<BossHealth>();
            if (boss != null)
            {
                boss.TakeDamage(damage);
            }
        }

        if (impactEffect != null)
        {
            Instantiate(impactEffect, collision.contacts[0].point, Quaternion.LookRotation(collision.contacts[0].normal));
        }

        Destroy(gameObject);
    }
}

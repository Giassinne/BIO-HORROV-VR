using UnityEngine;
using UnityEngine.AI;

public class VRSimpleBoss : MonoBehaviour
{
    public float health = 100f;
    public float damage = 10f;
    public float attackRange = 2f;
    public float attackRate = 1.5f;
    
    private NavMeshAgent agent;
    private Transform player;
    private float nextAttackTime;
    private bool isDead = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        GameObject pObj = GameObject.FindWithTag("Player");
        if (pObj != null) player = pObj.transform;
    }

    void Update()
    {
        if (isDead || player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);
        
        if (distance <= attackRange)
        {
            if (Time.time >= nextAttackTime)
            {
                Attack();
                nextAttackTime = Time.time + attackRate;
            }
            agent.isStopped = true;
        }
        else
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);
        }
    }

    void Attack()
    {
        VRSimplePlayer p = player.GetComponent<VRSimplePlayer>();
        if (p != null)
        {
            p.TakeDamage(damage);
        }
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;
        health -= amount;
        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;
        VRSimpleGameManager.Instance.EndGame(true);
        Destroy(gameObject, 0.5f);
    }
}

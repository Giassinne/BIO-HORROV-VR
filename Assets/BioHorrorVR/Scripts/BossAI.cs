using UnityEngine;
using UnityEngine.AI;

public class BossAI : MonoBehaviour
{
    public Transform player;
    public float attackRange = 4.0f;
    public float attackDamage = 35f;
    public float attackInterval = 1.2f;
    
    [Header("Detection")]
    public float visionRange = 25f;
    public float visionAngle = 120f;
    public LayerMask obstacleMask;
    public float losePlayerTime = 5f;

    private NavMeshAgent agent;
    private Animator animator;
    private float nextAttackTime;
    private BossHealth health;
    private float timeSincePlayerLost;
    private Vector3 lastKnownPosition;
    private bool isPlayerVisible;
    
    private float smoothedSpeed;
    private float velocitySmooth;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        health = GetComponent<BossHealth>();
        
        if (animator != null)
        {
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            animator.applyRootMotion = false;
        }

        if (player == null)
            player = GameObject.FindWithTag("Player")?.transform;

        if (health != null)
        {
            health.OnHalfHealth.AddListener(IncreaseSpeed);
            health.OnHealthChanged.AddListener(OnDamaged);
        }
        
        lastKnownPosition = transform.position;
    }

    void Update()
    {
        if (VRSimpleGameManager.Instance != null && !VRSimpleGameManager.Instance.IsGameStarted)
        {
            StopBoss();
            return;
        }

        if (player == null || (health != null && health.currentHealth <= 0)) 
        {
            StopBoss();
            return;
        }

        UpdateVision();
        UpdateMovementAndBehavior();
        UpdateAnimations();
    }

    void UpdateVision()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        
        // If very close, always visible (sense the player)
        if (distanceToPlayer < 5f)
        {
            isPlayerVisible = true;
            lastKnownPosition = player.position;
            timeSincePlayerLost = 0;
            return;
        }

        if (distanceToPlayer <= visionRange)
        {
            Vector3 directionToPlayer = (player.position - transform.position).normalized;
            float angleToPlayer = Vector3.Angle(transform.forward, directionToPlayer);

            if (angleToPlayer < visionAngle / 2f)
            {
                if (!Physics.Raycast(transform.position + Vector3.up, directionToPlayer, out RaycastHit hit, distanceToPlayer, obstacleMask) || hit.transform == player)
                {
                    isPlayerVisible = true;
                    lastKnownPosition = player.position;
                    timeSincePlayerLost = 0;
                    return;
                }
            }
        }
        isPlayerVisible = false;
        timeSincePlayerLost += Time.deltaTime;
    }

    void UpdateMovementAndBehavior()
    {
        float distanceToTarget = Vector3.Distance(transform.position, isPlayerVisible ? player.position : lastKnownPosition);

        if (isPlayerVisible)
        {
            if (distanceToTarget <= attackRange)
            {
                AttackBehavior();
            }
            else
            {
                ChaseBehavior(player.position);
            }
        }
        else
        {
            if (timeSincePlayerLost < losePlayerTime)
            {
                ChaseBehavior(lastKnownPosition);
            }
            else
            {
                SearchBehavior();
            }
        }
    }

    void ChaseBehavior(Vector3 target)
    {
        if (agent != null && agent.enabled)
        {
            agent.isStopped = false;
            agent.SetDestination(target);
        }
    }

    void AttackBehavior()
    {
        if (agent != null && agent.enabled) agent.isStopped = true;
        if (Time.time >= nextAttackTime)
        {
            Attack();
            nextAttackTime = Time.time + attackInterval;
        }
    }

    void SearchBehavior()
    {
        if (agent != null && agent.enabled) agent.isStopped = true;
    }

    void StopBoss()
    {
        if (agent != null && agent.enabled) agent.isStopped = true;
        if (animator != null) animator.SetFloat("Speed", 0);
    }

    void UpdateAnimations()
    {
        if (animator != null && agent != null)
        {
            float targetSpeed = agent.velocity.magnitude / agent.speed;
            smoothedSpeed = Mathf.SmoothDamp(smoothedSpeed, targetSpeed, ref velocitySmooth, 0.2f);
            
            float animSpeed = smoothedSpeed > 0.05f ? Mathf.Max(smoothedSpeed, 0.4f) : 0f;
            animator.SetFloat("Speed", animSpeed, 0.15f, Time.deltaTime);
        }
    }

    void Attack()
    {
        if (animator != null) animator.SetTrigger("Attack");

        PlayerHealth ph = player.GetComponent<PlayerHealth>();
        if (ph != null) ph.TakeDamage(attackDamage);
        else
        {
            VRSimplePlayer vsp = player.GetComponent<VRSimplePlayer>();
            if (vsp != null) vsp.TakeDamage(attackDamage);
        }
    }

    void IncreaseSpeed()
    {
        if (agent != null)
        {
            agent.speed *= 1.4f;
            agent.acceleration *= 1.4f;
            agent.angularSpeed *= 1.4f;
        }
    }

    void OnDamaged(float healthPercent)
    {
        if (player != null)
        {
            lastKnownPosition = player.position;
            timeSincePlayerLost = 0;
            isPlayerVisible = true;
        }
    }
}

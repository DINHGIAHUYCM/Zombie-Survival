using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class ZombieAI : MonoBehaviour
{
    [Header("Stats")]
    public float damage = 10f;
    public float attackRate = 1f;
    public float attackRange = 1.5f;

    [Header("Performance")]
    public float updateRate = 0.2f; // quan trọng
    public float attackCooldown;

    [Header("Animator")]
    public Animator animator;

    private static readonly int SpeedHash =
        Animator.StringToHash("Speed");

    private static readonly int AttackHash =
        Animator.StringToHash("Attack");

    private NavMeshAgent agent;
    private Transform player;

    private float timer;
    private float attackTimer;

    private bool isActive;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void OnEnable()
    {
        isActive = true;

        player = PlayerReference.Instance;

        attackTimer = 0f;
        timer = Random.Range(0f, updateRate); 
        // random offset để tránh ALL zombie update cùng frame

        SafeReset();
    }

    void OnDisable()
    {
        isActive = false;
    }

    void Update()
    {
        if (!isActive)
            return;

        if (player == null)
            return;

        if (!agent.enabled || !agent.isOnNavMesh)
            return;

        timer -= Time.deltaTime;

        float distance = Vector3.SqrMagnitude(
            transform.position - player.position
        );

        float attackRangeSqr = attackRange * attackRange;

        if (distance <= attackRangeSqr)
        {
            HandleAttack();
            return;
        }

        HandleChase(timer <= 0f);
    }

    void HandleChase(bool canUpdatePath)
    {
        agent.isStopped = false;

        if (canUpdatePath)
        {
            timer = updateRate;
            agent.SetDestination(player.position);
        }

        if (animator != null)
        {
            animator.SetFloat(SpeedHash, agent.velocity.magnitude);
        }
    }

    void HandleAttack()
    {
        agent.isStopped = true;

        attackTimer -= Time.deltaTime;

        if (animator != null)
        {
            animator.SetFloat(SpeedHash, 0f);
        }

        if (attackTimer > 0f)
            return;

        attackTimer = 1f / attackRate;

        if (animator != null)
        {
            animator.SetTrigger(AttackHash);
        }

        PlayerHealth hp = player.GetComponent<PlayerHealth>();
        if (hp != null)
        {
            hp.TakeDamage(damage);
        }
    }

    void SafeReset()
    {
        if (agent == null)
            return;

        agent.enabled = true;

        if (agent.isOnNavMesh)
        {
            agent.isStopped = false;
            agent.ResetPath();
        }
    }
}
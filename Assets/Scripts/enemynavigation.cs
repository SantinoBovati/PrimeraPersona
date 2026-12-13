using UnityEngine;
using UnityEngine.AI;

public class enemynavigation : MonoBehaviour
{

    public NavMeshAgent agent;
    public Transform target;

    public Animator EnemyAnimator;

    public bool isDead = false;
    public bool canChasePlayer = true;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        target = GameObject.FindGameObjectWithTag("Player").transform;
        EnemyAnimator = GetComponentInChildren<Animator>();

        if (agent != null && agent.enabled && !canChasePlayer)
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
        }

        InvokeRepeating("UpdateTarget", 0.5f, 0.5f);
    }

    // Update is called once per frame
    void Update()
    {

        if (isDead)
        {
            return;
        }

        if (!canChasePlayer || target == null || agent == null || !agent.enabled)
        {
            if (EnemyAnimator != null)
            {
                EnemyAnimator.SetBool("IsAttacking", false);
                EnemyAnimator.SetBool("IsMoving", false);
            }
            return;
        }

        float distancia = Vector3.Distance(transform.position, target.position);

        if (distancia <= 1.5f)
        {
            EnemyAnimator.SetBool("IsAttacking", true);
        }
        else
        {
            EnemyAnimator.SetBool("IsAttacking", false);
        }

        if (isDead)
        {
            return;
        }

        bool isMoving = agent.velocity.magnitude > 0.1f && !agent.isStopped;

        if (isMoving)
        {
            EnemyAnimator.SetBool("IsMoving", true);
        }
        else
        {
            EnemyAnimator.SetBool("IsMoving", false);
        }
    }

    private void UpdateTarget()
    {
        if (isDead || !canChasePlayer || target == null || agent == null || !agent.enabled)
        {
            return;
        }
        agent.destination = target.position;
    }

    public void ActivarPersecucion()
    {
        if (isDead) return;

        canChasePlayer = true;

        if (agent != null && agent.enabled)
        {
            agent.isStopped = false;
            if (target != null)
            {
                agent.destination = target.position;
            }
        }
    }

    public void die()
    {
        isDead = true;
        canChasePlayer = false;

        if (EnemyAnimator != null)
        {
            EnemyAnimator.SetBool("IsAttacking", false);
            EnemyAnimator.SetBool("IsMoving", false);
            EnemyAnimator.SetTrigger("die");
        }

        if (agent != null && agent.enabled)
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
        }
    }
}

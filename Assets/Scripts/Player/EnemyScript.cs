using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class EnemyScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] Animator _animator;

    [SerializeField]
    private float AttackDistance = 0f;

    [SerializeField]
    private float AgroDistance = 10f;

    [SerializeField]
    private float Speed = 5f;

    [SerializeField]
    private float rotationSpeed = 2f;

    public int level = 1;

    private EnemyState state;


    private CharacterController _character;
    private NavMeshAgent _agent;

    //------------------


    [Header("Shooting Stats")]
    [SerializeField] float fireRate = 1f;      // Shots per second
    private float nextFireTime = 0f;

    [Header("Raycast Setup")]
    // public Transform firePoint;      // The tip of the enemy's gun (where the ray starts)
    public LayerMask hitLayers;      // Layers the raycast can hit (e.g., Player, Walls)


    float stateSwitchTime = 0f;

    [SerializeField] int damage;
    private Coroutine _attackCoroutine;
    [Header("Targeting")]

    private GameObject target;

    private void Awake()
    {
        //_animator = GetComponent<Animator>();
        _character = GetComponent<CharacterController>();
        _agent = GetComponent<NavMeshAgent>();
    }

    void Start()
    {
        InvokeRepeating(nameof(LogState), 0f, 1f);
        target = PlayerController.Instance.gameObject;
        if (_agent != null)
        {
            // Set stopping distance slightly within attack distance so the agent reliably reaches firing range
            _agent.stoppingDistance = Mathf.Max(0.5f, AttackDistance - 0.5f);
        }
        damage = damage + damage / 5 * level;
        ChangeState(EnemyState.Idle);
        GetComponent<EnemyHealth>().IntializeHealth();
    }

    private void OnDisable()
    {
        EndAttacking();
    }

    void Update()
    {
        if (state == EnemyState.Death)
        {
            return;
        }
        if (target == null)
        {
            ChangeState(EnemyState.Idle);
            return;
        }

        Vector3 playerPos = target.transform.position;
        float dist = Vector3.Distance(playerPos, transform.position);

        // Debug.Log("distance:" + dist);

        if (dist < AgroDistance)
        {
            RotateEnemy();

            if (dist <= AttackDistance)
            {
                ChangeState(EnemyState.Attack);
            }
            else
            {
                ChangeState(EnemyState.Run);
            }
        }
        else
        {
            ChangeState(EnemyState.Idle);
        }

        if (state == EnemyState.Run)
        {
            MoveEnemy();
        }
    }

    private void ChangeState(EnemyState newState)
    {
        if (state == newState)
            return;

        if (state == EnemyState.Attack)
        {
            EndAttacking();
        }

        state = newState;
        stateSwitchTime = Time.time;

        switch (newState)
        {
            case EnemyState.Idle:
                SetAnimationTrigger("Idle");
                if (_agent != null && _agent.isActiveAndEnabled)
                {
                    _agent.isStopped = true;
                }
                break;

            case EnemyState.Run:
                SetAnimationTrigger("Run");
                if (_agent != null && _agent.isActiveAndEnabled)
                {
                    _agent.isStopped = false;
                }
                break;

            case EnemyState.Attack:
                SetAnimationTrigger("Attack");
                if (_agent != null && _agent.isActiveAndEnabled)
                {
                    _agent.isStopped = true;
                }
                BeginAttacking();
                break;
            case EnemyState.Death:
                SetAnimationTrigger("Death");
                if (_agent != null && _agent.isActiveAndEnabled)
                {
                    _agent.isStopped = true;
                }
                break;
        }
    }

    private void SetAnimationTrigger(string triggerName)
    {
        if (_animator == null)
            return;
        _animator.ResetTrigger("Idle");
        _animator.ResetTrigger("Run");
        _animator.ResetTrigger("Attack");
        _animator.SetTrigger(triggerName);
    }

    private void BeginAttacking()
    {
        if (_attackCoroutine == null)
        {
            _attackCoroutine = StartCoroutine(StartAttacking());
        }
    }

    private void EndAttacking()
    {
        if (_attackCoroutine != null)
        {
            StopCoroutine(_attackCoroutine);
            _attackCoroutine = null;
        }
    }

    bool checkStateTimer()
    {
        return Time.time - stateSwitchTime > 0.1f;
    }

    void MoveEnemy()
    {
        if (target != null && _agent != null && _agent.isActiveAndEnabled)
        {
            Vector3 playerPos = target.transform.position;
            _agent.SetDestination(playerPos);
        }
    }

    void RotateEnemy()
    {
        if (this.target == null)
            return;

        Vector3 playerPos = this.target.transform.position;
        Vector3 target = playerPos;

        target.y = transform.position.y;
        Debug.DrawLine(transform.position, target, Color.green);

        // Get the direction to the player
        Vector3 direction = (target - transform.position).normalized;

        if (direction.sqrMagnitude > 0.01f)
        {
            transform.LookAt(target);
        }
    }
    public void SetLevel(int level)
    {
        this.level = level;
        //GetComponent<EnemyHealth>().IntializeHealth();
    }
    void LogState()
    {
        //Debug.Log("enemy:" + state);
    }

    public IEnumerator StartAttacking()
    {
        while (state == EnemyState.Attack)
        {
            Attack();
            yield return new WaitForSeconds(fireRate);
        }

        _attackCoroutine = null;
    }

    void Attack()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        //Debug.Log("Mob Attacking");
        RaycastHit[] hits = Physics.SphereCastAll(ray, 1f, 5f, hitLayers);
        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.CompareTag("Player"))
            {
                hit.collider.GetComponent<PlayerHealth>().TakeDamage(damage);
                break;
            }
        }
    }

    public void OnDeath()
    {
        ChangeState(EnemyState.Death);
        _character.enabled = false;
        EndAttacking();
        Invoke(nameof(HideEnemy), 3f);
    }
    public void HideEnemy()
    {
        gameObject.SetActive(false);
    }
}


enum EnemyState
{
    Idle,
    Attack,
    Run,
    Death
}
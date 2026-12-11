using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class enemy_AI : MonoBehaviour, IDamageable
{
    public enemy_stat stats;

    public enum EnemyState { Idle, Move, Chase, Attack, Return }

    [Header("Enemy Settings")]
    public EnemyState currentState = EnemyState.Idle;
    public float detectRange = 8f;       // 플레이어 감지 거리
    public float attackRange = 1.2f;     // 공격 사거리
    public float patrolDistance = 3f;    // 순찰(Move) 반경

    [Header("Platformer Ground Check")]
    public Transform groundCheck;        // 적 발 앞쪽 빈 오브젝트 (낭떠러지 감지용)
    public float groundCheckDistance = 0.5f;
    public LayerMask groundLayer;

    [Header("Contact Damage")]
    public Vector2 attacksize = new Vector2(0.9f, 0.9f);

    private Rigidbody2D rb;
    private Transform player;
    private Vector2 startPosition;
    private int moveDirection = 1;       // 1: 오른쪽, -1: 왼쪽

    private float maxHealth;
    private float health;
    private float attack;
    private float defense;
    private float speed;
    private float collisioning_delay;
    private float collisioning_delaying;
    private float idleTimer;

    public bool skilling = false;

    
    void Awake()
    {
        // 태그로 플레이어 찾기
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }
    void Start()
    {
        if (stats != null)
        {
            maxHealth = stats.Health;
            health = maxHealth;
            attack = stats.Attack;
            collisioning_delay = stats.collisioning_delay;
            defense = stats.Defense;
            speed = stats.speed;
        }

        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true; // 적이 넘어지지 않도록 Z축 회전 고정

        startPosition = transform.position;

        
        
    }

    void Update()
    {
        // 1. 몸통 박치기(접촉) 데미지 처리
        HandleContactDamage();

        if (collisioning_delaying > 0f)
        {
            collisioning_delaying -= Time.deltaTime;
        }

        // 2. 상태 머신 실행
        switch (currentState)
        {
            case EnemyState.Idle:
                Idle();
                break;
            case EnemyState.Move:
                Move();
                break;
            case EnemyState.Chase:
                Chase();
                break;
            case EnemyState.Attack:
                Attack();
                break;
            case EnemyState.Return:
                Return();
                break;
        }
    }

    public void TakeDamage(float damage)
    {
        

        health -= damage;
        Debug.Log("현체력" + health);

        if (health <= 0f) Die();
    }

    void HandleContactDamage()
    {
        if (collisioning_delaying > 0f) return;

        Collider2D[] hit = Physics2D.OverlapBoxAll(transform.position, attacksize, 0f);
        foreach (Collider2D col in hit)
        {
            if (col.CompareTag("Player"))
            {
                Player_contllor playerController = col.GetComponent<Player_contllor>();
                if (playerController != null)
                {
                    playerController.Damageing(attack);
                    collisioning_delaying = collisioning_delay;
                    break;
                }
            }
        }
    }

    void Idle()
    {
        StopMoving();

        if (CanSeePlayer(detectRange))
        {
            currentState = EnemyState.Chase;
            return;
        }

        // 2초 대기 후 순찰(Move) 상태로 전환
        idleTimer += Time.deltaTime;
        if (idleTimer >= 2f)
        {
            idleTimer = 0f;
            currentState = EnemyState.Move;
        }
    }

    public void Move() // 순찰(Patrol)
    {
        if (CanSeePlayer(detectRange))
        {
            currentState = EnemyState.Chase;
            return;
        }

        // 앞에 땅이 없거나, 초기 위치에서 순찰 범위를 벗어나면 방향 전환
        if (!IsGroundAhead() || Mathf.Abs(transform.position.x - startPosition.x) >= patrolDistance)
        {
            // 범위를 벗어났을 때 안쪽을 향하도록 보정
            if (transform.position.x > startPosition.x + patrolDistance) moveDirection = -1;
            else if (transform.position.x < startPosition.x - patrolDistance) moveDirection = 1;
            else moveDirection *= -1;

            currentState = EnemyState.Idle;
            return;
        }

        MoveHorizontal(moveDirection, speed * 0.6f); // 순찰은 추격보다 약간 느리게
    }

    void Chase()
    {
        if (player == null)
        {
            currentState = EnemyState.Return;
            return;
        }

        float distance = Vector2.Distance(transform.position, player.position);

        // 감지 범위의 1.5배를 벗어나면 복귀
        if (distance > detectRange * 1.5f)
        {
            currentState = EnemyState.Return;
            return;
        }

        // 공격 사거리 진입
        if (distance <= attackRange)
        {
            currentState = EnemyState.Attack;
            return;
        }

        // 플레이어가 있는 X축 방향 결정
        int dirToPlayer = (player.position.x > transform.position.x) ? 1 : -1;
        Flip(dirToPlayer);

        // 낭떠러지 앞에서는 떨어지지 않고 멈춰서 대기
        if (!IsGroundAhead())
        {
            StopMoving();
            return;
        }

        MoveHorizontal(dirToPlayer, speed);
    }

    void Attack()
    {
        StopMoving();

        if (player == null)
        {
            currentState = EnemyState.Return;
            return;
        }

        float distance = Vector2.Distance(transform.position, player.position);
        if (distance > attackRange)
        {
            currentState = EnemyState.Chase;
            return;
        }

        // TODO: 여기에 공격 애니메이션 트리거 또는 투사체/근접 판정 추가
        // 예: animator.SetTrigger("Attack");
    }

    void Return()
    {
        if (CanSeePlayer(detectRange))
        {
            currentState = EnemyState.Chase;
            return;
        }

        float distToStart = Mathf.Abs(startPosition.x - transform.position.x);

        if (distToStart < 0.2f)
        {
            StopMoving();
            currentState = EnemyState.Idle;
            return;
        }

        int dirToStart = (startPosition.x > transform.position.x) ? 1 : -1;

        // 복귀 중 낭떠러지를 만나면 그 자리에서 대기
        if (!IsGroundAhead())
        {
            StopMoving();
            currentState = EnemyState.Idle;
            return;
        }

        MoveHorizontal(dirToStart, speed);
    }

    // --- 이동 및 물리 헬퍼 메서드 ---

    void MoveHorizontal(int direction, float moveSpeed)
    {
        Flip(direction);
        // Unity 6 기준 linearVelocity 사용 (구버전 Unity 2022 이하라면 rb.velocity로 변경)
        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);
    }

    void StopMoving()
    {
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
    }

    void Flip(int direction)
    {
        if (direction == 0) return;
        moveDirection = direction;
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * direction;
        transform.localScale = scale;
    }

    bool IsGroundAhead()
    {
        if (groundCheck == null) return true; // 설정 안 했을 경우 무시
        RaycastHit2D hit = Physics2D.Raycast(groundCheck.position, Vector2.down, groundCheckDistance, groundLayer);
        return hit.collider != null;
    }

    bool CanSeePlayer(float range)
    {
        if (player == null) return false;
        return Vector2.Distance(transform.position, player.position) <= range;
    }

    

    void Die()
    {
        // 사망 처리 (이펙트, 드롭 아이템 등 추가 가능)
        Destroy(gameObject);
    }

    private void OnDrawGizmos()
    {
        // 접촉 공격 범위 (빨간 박스)
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, attacksize);

        //// 감지 및 공격 사거리 (노란색/파란색 원)
        //Gizmos.color = Color.yellow;
        //Gizmos.DrawWireSphere(transform.position, detectRange);

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        // 낭떠러지 감지 레이 (초록색 선)
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(groundCheck.position, groundCheck.position + Vector3.down * groundCheckDistance);
        }
    }
}
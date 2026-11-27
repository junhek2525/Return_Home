
using UnityEngine;

public class Player_contllor : MonoBehaviour
{


    [Header("Player Stats")]
    [SerializeField] public float Speed = 5f;
    [SerializeField] public float jumpPower = 10f;
    [SerializeField] public float MaxHealth = 100f;
    [SerializeField] public float Health;
    [SerializeField] public float Attack = 10;
    [SerializeField] public float Defense = 10;





    
    public LayerMask layerMask;

    public Transform groundpos;
    
    public float groundCheckRadius = 0.2f;

    private Rigidbody2D rb;
    private float moveInput;
    private bool Jumping;

    public enum direction { L, R, U, D }
    public direction Current_direction = direction.R;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Health = MaxHealth;


    }

    void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");

        directions();

        // 바닥 체크
        Jumping = !Physics2D.OverlapCircle(
            groundpos.position,
            groundCheckRadius,
            layerMask
        );
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(
            moveInput * Speed,
            rb.linearVelocity.y
        );
    }

    void directions()
    {
        if (Input.GetKey(KeyCode.A))
        {
            if (Current_direction != direction.L)
            {
                Current_direction = direction.L;
                
            }
        }

        if (Input.GetKey(KeyCode.D))
        {
            if (Current_direction != direction.R)
            {
                Current_direction = direction.R;
               
            }
        }

        if (Input.GetKeyDown(KeyCode.Space) && !Jumping)
            Jump();

        //if (Input.GetKeyDown(KeyCode.E))
        //    Attacking();
    }

    // 공격 위치 계산
    
    public void Damageing(float damage)
    {
        Health -= damage;

        if(Health <= 0f)
        {

        }
    }
    public void Jump()
    {
        Jumping = true;

        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            jumpPower
        );
    }

    private void OnDrawGizmos()
    {
        // 바닥 체크 범위
        if (groundpos != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(
                groundpos.position,
                groundCheckRadius
            );
        }

        // 공격 범위
        

    }
}

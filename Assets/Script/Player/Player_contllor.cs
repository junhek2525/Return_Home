
using UnityEngine;

public class Player_contllor : MonoBehaviour
{
    public Animator animator;

    public LayerMask layerMask;
    public Transform groundpos;
    public float groundCheckRadius = 0.2f;

    private Player_Stat Player_Stat;
    private Rigidbody2D rb;
    public SpriteRenderer spriteRenderer;


    private float moveInput;
    private bool Jumping;

    public enum direction { L, R, U, D }
    public direction Current_direction = direction.R;

    void Start()
    {
        Player_Stat = GetComponent<Player_Stat>();
        rb = GetComponent<Rigidbody2D>();
        

        Player_Stat.Health = Player_Stat.MaxHealth;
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

        // 애니메이션 처리
        AnimationUpdate();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(
            moveInput * Player_Stat.Speed,
            rb.linearVelocity.y
        );
    }

    void directions()
    {
        if (Input.GetKey(KeyCode.A))
        {
            Current_direction = direction.L;
            spriteRenderer.flipX = true;
        }

        if (Input.GetKey(KeyCode.D))
        {
            Current_direction = direction.R;
            spriteRenderer.flipX = false;
        }

        if (Input.GetKeyDown(KeyCode.Space) && !Jumping)
        {
            Jump();
        }
    }

    // 애니메이션 업데이트
    void AnimationUpdate()
    {
        // 이동 애니메이션
        animator.SetBool("Walk", moveInput != 0);

        // 점프 애니메이션
        animator.SetBool("Jump", Jumping);

        
    }

    public void Damageing(float damage)
    {
        Player_Stat.Health -= damage;

        if (Player_Stat.Health <= 0f)
        {

        }
    }

    public void Jump()
    {
        Jumping = true;

        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            Player_Stat.jumpPower
        );
    }

    private void OnDrawGizmos()
    {
        if (groundpos != null)
        {
            Gizmos.color = Color.green;

            Gizmos.DrawWireSphere(
                groundpos.position,
                groundCheckRadius
            );
        }
    }
}

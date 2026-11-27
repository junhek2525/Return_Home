using UnityEngine;
using static Player_contllor;

public class knife : MonoBehaviour
{
    private Player_contllor player_Contllor;

    public Vector2 attacksize = new Vector2(0.9f, 0.9f);
    public float attackDistance = 0.8f;

    public LayerMask enemyLayer;
    public Transform attackpos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player_Contllor = GetComponent<Player_contllor>();

        
    }

    // Update is called once per frame
    void Update()
    {
        SetAttackPosition();
    }

    void SetAttackPosition()
    {
        float dir = player_Contllor.Current_direction == direction.L ? -1f : 1f;

        attackpos.localPosition = new Vector3(
            dir * attackDistance,
            0f,
            0f
        );
    }

    void Attacking()
    {
        Collider2D[] hitEnemies = Physics2D.OverlapBoxAll(
            attackpos.position,
            attacksize,
            0f,
            enemyLayer
        );

        foreach (Collider2D enemy in hitEnemies)
        {
            Debug.Log("적 공격 성공!");
        }
        //근접공격,근접공격(밀치기)
    }
    private void OnDrawGizmos()
    {
        if (attackpos != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(attackpos.position, attacksize);
        }
    }
}

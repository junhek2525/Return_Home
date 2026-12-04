using UnityEngine;

public class AttackRangeVisualizer : MonoBehaviour
{
    [Header("Attack Settings")]
    public Vector2 attackSize = new Vector2(0.9f, 0.9f);
    public float attackDistance = 0.8f;
    public float heightOffset = 0f;

    private Player_contllor playerController;

    private void Awake()
    {
        playerController = GetComponent<Player_contllor>();
    }

    private void OnDrawGizmos()
    {
        if (playerController == null)
            playerController = GetComponent<Player_contllor>();

        float direction = 1f;

        if (playerController != null &&
            playerController.Current_direction == Player_contllor.direction.L)
        {
            direction = -1f;
        }

        Vector2 center =
            (Vector2)transform.position
            + Vector2.right * direction * attackDistance
            + Vector2.up * heightOffset;

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(center, attackSize);

        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(center, 0.05f);
    }
}

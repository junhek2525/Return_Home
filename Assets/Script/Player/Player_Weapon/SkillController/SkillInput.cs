using UnityEngine;

public class SkillInput : MonoBehaviour
{
    private SkillController skillController;
    private Player_contllor playerController;

    private void Awake()
    {
        skillController = GetComponent<SkillController>();
        playerController = GetComponent<Player_contllor>();
    }

    private void Update()
    {
        if (skillController == null || playerController == null)
            return;

        Vector2 direction = new Vector2(
            playerController.Current_direction ==
            Player_contllor.direction.L ? -1 : 1,
            0
        );

        if (Input.GetMouseButtonDown(0))
        {
            skillController.UseSkill(0, direction);
        }

        if (Input.GetMouseButtonDown(1))
        {
            skillController.UseSkill(1, direction);
        }
    }
}

using UnityEngine;

public class SkillInput : MonoBehaviour
{
    private WeaponController weaponController;
    private Player_contllor playerController;

    private void Awake()
    {
        weaponController = GetComponent<WeaponController>();
        playerController = GetComponent<Player_contllor>();
    }

    private void Update()
    {
        if (weaponController == null || playerController == null)
            return;

        Vector2 direction = new Vector2(
            playerController.Current_direction ==
            Player_contllor.direction.L ? -1 : 1,
            0
        );

        if (Input.GetMouseButtonDown(0))
        {
            weaponController.UseSkill(0, direction);
            
        }

        if (Input.GetMouseButtonDown(1))
        {
            weaponController.UseSkill(1, direction);
        }
    }
}

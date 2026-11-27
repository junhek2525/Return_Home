using UnityEngine;

public class WeaponController : MonoBehaviour
{
    [SerializeField] private SkillController skillController;

    private WeaponDefinition currentWeapon;

    public void EquipWeapon(WeaponDefinition weapon)
    {
        if (weapon == null)
            return;

        currentWeapon = weapon;

        skillController.SetSkills(currentWeapon.skills);
    }
}
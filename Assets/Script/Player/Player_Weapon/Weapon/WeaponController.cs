
using UnityEngine;

public class WeaponController : MonoBehaviour
{
    [Header("Weapon Settings")]
    [SerializeField] private WeaponBase startingWeaponPrefab;
    [SerializeField] private Transform weaponHolder;

    private WeaponBase currentWeapon;

    private void Start()
    {
        if (startingWeaponPrefab != null)
        {
            EquipWeapon(startingWeaponPrefab);
        }
    }

    public void EquipWeapon(WeaponBase weaponPrefab)
    {
        if (weaponPrefab == null)
            return;

        if (currentWeapon != null)
        {
            Destroy(currentWeapon.gameObject);
            currentWeapon = null;
        }

        currentWeapon = Instantiate(
            weaponPrefab,
            weaponHolder
        );

        currentWeapon.transform.localPosition = Vector3.zero;
        currentWeapon.transform.localRotation = Quaternion.identity;

        currentWeapon.Initialize(transform);

        Debug.Log("무기 장착 완료: " + weaponPrefab.name);
    }

    public bool UseSkill(int index, Vector2 direction)
    {
        if (currentWeapon == null)
            return false;

        return currentWeapon.UseSkill(index, direction);
    }
}


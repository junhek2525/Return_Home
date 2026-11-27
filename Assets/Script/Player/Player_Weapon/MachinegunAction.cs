using UnityEngine;

[CreateAssetMenu(menuName = "Game/Skills/Actions/Machinegun")]
public class MachinegunAction : SkillAction
{
    [Header("Bullet Settings")]
    public GameObject bulletPrefab;

    public float bulletSpeed = 15f;
    public float bulletLifeTime = 3f;

    public override void Execute(SkillContext context)
    {
        GameObject bullet = Instantiate(
            bulletPrefab,
            context.Origin,
            Quaternion.identity
        );

        machinegun_bullet bulletScript =
            bullet.GetComponent<machinegun_bullet>();

        if (bulletScript != null)
        {
            bulletScript.Initialize(
                context.Skill.damage,
                bulletSpeed,
                bulletLifeTime,
                context.Direction
            );
        }
    }
}
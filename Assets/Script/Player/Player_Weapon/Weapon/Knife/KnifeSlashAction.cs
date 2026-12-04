using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Game/Skills/Actions/Knife Slash")]
public class KnifeSlashAction : SkillAction
{
    [Header("Attack Settings")]
    public Vector2 attackSize = new Vector2(0.9f, 0.9f);
    public float attackDistance = 0.8f;
    public float heightOffset = 0f;

    [Header("Target Settings")]
    public LayerMask enemyLayer;

    public override void Execute(SkillContext context)
    {
        if (context == null || context.Caster == null)
            return;

        Vector2 direction = context.Direction;

        if (direction.sqrMagnitude < 0.001f)
            direction = Vector2.right;

        Vector2 attackCenter =
            context.Origin +
            direction.normalized * attackDistance +
            Vector2.up * heightOffset;

        Collider2D[] hitEnemies = Physics2D.OverlapBoxAll(
            attackCenter,
            attackSize,
            0f,
            enemyLayer
        );

        HashSet<IDamageable> damagedEnemies = new HashSet<IDamageable>();

        foreach (Collider2D enemy in hitEnemies)
        {
            IDamageable target = enemy.GetComponentInParent<IDamageable>();

            if (target == null || damagedEnemies.Contains(target))
                continue;

            damagedEnemies.Add(target);

            target.TakeDamage(context.Skill.damage);
        }
    }
}
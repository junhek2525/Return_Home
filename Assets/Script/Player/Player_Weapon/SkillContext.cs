using UnityEngine;

public class SkillContext
{
    public GameObject Caster { get; }
    public Vector2 Origin { get; }
    public Vector2 Direction { get; }
    public SkillDefinition Skill { get; }

    public SkillContext(
        GameObject caster,
        Vector2 origin,
        Vector2 direction,
        SkillDefinition skill)
    {
        Caster = caster;
        Origin = origin;
        Direction = direction.normalized;
        Skill = skill;
    }
}
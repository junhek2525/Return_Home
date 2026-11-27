using UnityEngine;

public class SkillContext_Bulletshaped
{
    public GameObject Caster { get; }
    public Vector2 Origin { get; }
    public Vector2 Direction { get; }
    public SkillDefinition_Bulletshaped Skill { get; }

    public SkillContext_Bulletshaped(
        GameObject caster,
        Vector2 origin,
        Vector2 direction,
        SkillDefinition_Bulletshaped skill)
    {
        Caster = caster;
        Origin = origin;
        Direction = direction.normalized;
        Skill = skill;
    }
}
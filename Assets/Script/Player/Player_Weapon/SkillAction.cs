using UnityEngine;

public abstract class SkillAction : ScriptableObject
{
    public abstract void Execute(SkillContext context);
}
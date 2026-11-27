using UnityEngine;

[CreateAssetMenu(menuName = "Game/Skills/Skill Definition")]
public class SkillDefinition : ScriptableObject
{
    [Header("Info")]
    public string skillId;
    public string skillName;
    public Sprite icon;
    [TextArea] public string description;

    [Header("Settings")]
    public float cooldown = 1f;
    public float manaCost = 0f;
    public float damage = 10f;

    [Header("Actions")]
    public SkillAction[] actions;
}
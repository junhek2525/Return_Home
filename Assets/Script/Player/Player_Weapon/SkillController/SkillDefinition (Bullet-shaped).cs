using UnityEngine;

[CreateAssetMenu(menuName = "Game/Skills/Skill Definition (Bullet-shaped)")]
public class SkillDefinition_Bulletshaped : ScriptableObject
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

    [Header("Weapon Management")]
    public float cooltime = 0f;
    public int Bullet = 0;

    [Header("Actions")]
    public SkillAction[] actions;
}
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Weapons/Weapon Definition")]
public class WeaponDefinition : ScriptableObject
{
    [Header("Info")]
    public string weaponId;
    public string weaponName;
    public Sprite icon;

    [Header("Skills")]
    public SkillDefinition[] skills = new SkillDefinition[2];
}

using UnityEngine;

public class WeaponBase : MonoBehaviour
{
    [Header("Weapon Skills")]
    [SerializeField] private SkillDefinition[] skills = new SkillDefinition[2];

    private float[] cooldownTimers;
    private Transform owner;

    protected virtual void Awake()
    {
        cooldownTimers = new float[2];
    }

    public void Initialize(Transform player)
    {
        owner = player;
    }

    private void Update()
    {
        if (cooldownTimers == null)
            return;

        for (int i = 0; i < cooldownTimers.Length; i++)
        {
            cooldownTimers[i] =
                Mathf.Max(0f, cooldownTimers[i] - Time.deltaTime);
        }
    }

    public bool UseSkill(int index, Vector2 direction)
    {
        if (owner == null)
            return false;

        if (index < 0 || index >= skills.Length)
            return false;

        SkillDefinition skill = skills[index];

        if (skill == null || cooldownTimers[index] > 0f)
            return false;

        if (skill.actions == null || skill.actions.Length == 0)
            return false;

        if (direction.sqrMagnitude < 0.001f)
            return false;

        SkillContext context = new SkillContext(
            owner.gameObject,
            owner.position,
            direction,
            skill
        );

        foreach (SkillAction action in skill.actions)
        {
            if (action != null)
                action.Execute(context);
        }

        cooldownTimers[index] = Mathf.Max(0f, skill.cooldown);

        return true;
    }
}

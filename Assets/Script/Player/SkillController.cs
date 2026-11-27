using UnityEngine;

public class SkillController : MonoBehaviour
{
    [SerializeField] private SkillDefinition[] skills;

    private float[] cooldownTimers;

    private void Awake()
    {
        cooldownTimers = new float[skills.Length];
    }

    private void Update()
    {
        for (int i = 0; i < cooldownTimers.Length; i++)
        {
            cooldownTimers[i] =
                Mathf.Max(0, cooldownTimers[i] - Time.deltaTime);
        }
    }

    public bool UseSkill(int index, Vector2 direction)
    {
        if (index < 0 || index >= skills.Length)
            return false;

        SkillDefinition skill = skills[index];

        if (skill == null || cooldownTimers[index] > 0)
            return false;

        SkillContext context = new SkillContext(
            gameObject,
            transform.position,
            direction,
            skill
        );

        foreach (SkillAction action in skill.actions)
        {
            if (action != null)
                action.Execute(context);
        }

        cooldownTimers[index] = skill.cooldown;

        return true;
    }
}
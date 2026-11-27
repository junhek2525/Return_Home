using UnityEngine;

public class SkillController : MonoBehaviour
{
    [SerializeField] private SkillDefinition[] skills;

    private float[] cooldownTimers;

    private void Awake()
    {
        if (skills == null)
            skills = new SkillDefinition[2];

        cooldownTimers = new float[skills.Length];
    }

    private void Update()
    {
        for (int i = 0; i < cooldownTimers.Length; i++)
        {
            cooldownTimers[i] =
                Mathf.Max(0f, cooldownTimers[i] - Time.deltaTime);
        }
    }

    public void SetSkills(SkillDefinition[] newSkills)
    {
        if (newSkills == null || newSkills.Length != 2)
        {
            Debug.LogWarning("무기는 반드시 스킬 2개가 필요합니다.");
            return;
        }

        skills = (SkillDefinition[])newSkills.Clone();

        cooldownTimers = new float[skills.Length];
    }

    public bool UseSkill(int index, Vector2 direction)
    {
        if (index < 0 || index >= skills.Length)
            return false;

        SkillDefinition skill = skills[index];

        if (skill == null || cooldownTimers[index] > 0f)
            return false;

        if (skill.actions == null)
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

        cooldownTimers[index] = Mathf.Max(0f, skill.cooldown);

        return true;
    }
}
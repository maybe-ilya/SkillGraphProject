namespace SGP.Core.Skills
{
    public static class SkillsUtils
    {
        public const int INVALID_SKILL_ID = -1;

        public static void ResetSkillId(this ref int skillId)
            => skillId = INVALID_SKILL_ID;

        public static bool IsValidSkillId(this int skillId)
            => skillId > INVALID_SKILL_ID;
    }
}
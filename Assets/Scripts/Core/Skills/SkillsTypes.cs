using System;

namespace SGP.Core.Skills
{
    public enum SkillLearnState
    {
        NotLearned = 0,
        Learned = 1,
    }

    public interface ISkillData
    {
        int Id { get; }
        int Cost { get; }
        SkillLearnState LearnState { get; set; }
    }

    public struct SkillInfo
    {
        public readonly int Id;
        public readonly bool IsMainSkill;
        public readonly int Cost;
        public readonly bool IsLearned;

        public SkillInfo(int id, bool isMainSkill, int cost, bool isLearned)
        {
            Id = id;
            IsMainSkill = isMainSkill;
            Cost = cost;
            IsLearned = isLearned;
        }
    }

    public struct SelectedSkillInfo
    {
        public readonly int Id;
        public readonly int Cost;
        public readonly bool CanBeLearned;
        public readonly bool CanBeForgotten;

        public SelectedSkillInfo(int id, int cost, bool canBeLearned, bool canBeForgotten)
        {
            Id = id;
            Cost = cost;
            CanBeLearned = canBeLearned;
            CanBeForgotten = canBeForgotten;
        }
    }

    [Serializable]
    public struct SkillSetupData
    {
        public int Id;
        public int Cost;

        public SkillSetupData(int id, int cost)
        {
            Id = id;
            Cost = cost;
        }
    }
}
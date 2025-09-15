using System;
using System.Collections.Generic;
using SGP.Core.Graphs;

namespace SGP.Core.Skills
{
    public interface ISkillsHandler
    {
        int SkillPoints { get; }
        event Action SkillPointsChanged;
        event Action<int> SkillLearned;
        event Action<int> SkillForgotten;
        event Action AllSkillsForgotten;
        void SetGraph(IGraph<ISkillData> graph);
        bool IsSkillLearned(int id);
        int GetSkillCost(int id);
        bool CanSkillBeLearned(int skillId);
        bool CanSkillBeForgotten(int skillId);
        void LearnSkill(int skillId);
        void ForgetSkill(int skillId);
        void ForgetAllSkills();
        void AddSkillPoints(int delta);
        void RemoveSkillPoints(int delta);
        bool IsMainSkill(int skillId);
        IReadOnlyList<SkillInfo> GetAllSkillsInfo();
    }
}
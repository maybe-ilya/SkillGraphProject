using System;
using System.Collections.Generic;
using SGP.Core.Skills;

namespace SGP.Core.UI
{
    public interface ISkillHandlerWindow : IWidget
    {
        event Action<int> SkillClicked;
        event Action MissClicked;
        event Action AddSkillPointsClicked;
        event Action RemoveSkillPointsClicked;
        event Action LearnSkillClicked;
        event Action ForgetSkillClicked;
        event Action ForgetAllSkillsClicked;

        void SetGraphView(ISkillGraphView skillsGraphView);
        
        void SelectSkill(SelectedSkillInfo selectedSkillInfo);
        void UnselectSkill(int skillId);
        void ClearSelection();

        void SetSkillPoints(int amount);

        void LearnSkill(int skillId);
        void ForgetSkill(int skillId);

        void UpdateSkillsGraphView(IReadOnlyList<SkillInfo> skillsInfo);
    }
}
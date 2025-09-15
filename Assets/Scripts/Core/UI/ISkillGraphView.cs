using System.Collections.Generic;
using SGP.Core.Skills;

namespace SGP.Core.UI
{
    public interface ISkillGraphView : IWidget
    {
        void SetClickObserver(ISkillClickObserver skillClickObserver);
        void SelectSkill(int skillId);
        void UnselectSkill(int skillId);
        void ClearSelection();
        void LearnSkill(int skillId);
        void ForgetSkill(int skillId);
        void UpdateView(IReadOnlyList<SkillInfo> skillsInfo);
    }
}
using System.Collections.Generic;
using SGP.Core.Graphs;
using SGP.Core.Skills;
using SGP.Core.UI;

namespace SGP.UI.SkillsGraph
{
    public abstract class BaseSkillGraphView : BaseWidget, ISkillGraphView
    {
        protected ISkillClickObserver SkillClickObserver { get; private set; }

        public void SetClickObserver(ISkillClickObserver skillClickObserver)
            => SkillClickObserver = skillClickObserver;

        public abstract void SelectSkill(int skillId);
        public abstract void UnselectSkill(int skillId);
        public abstract void ClearSelection();
        public abstract void LearnSkill(int skillId);
        public abstract void ForgetSkill(int skillId);
        public abstract void UpdateView(IReadOnlyList<SkillInfo> skillsInfo);
        public abstract void Setup(IGraphTopology graphTopology);
    }
}
using System;
using SGP.Core.Skills;

namespace SGP.UI.SkillsGraph
{
    public abstract class BaseSkillLearnWidget : BaseWidget
    {
        public event Action LearnSkillClicked;
        public event Action ForgetSkillClicked;
        public event Action ForgetAllSkillsClicked;

        public abstract void SelectSkill(SelectedSkillInfo selectedSkillInfo);
        public abstract void ClearSelection();

        protected void InvokeLearnSkillClicked()
            => LearnSkillClicked?.Invoke();

        protected void InvokeForgetSkillClicked()
            => ForgetSkillClicked?.Invoke();

        protected void InvokeForgetAllSkillsClicked()
            => ForgetAllSkillsClicked?.Invoke();
    }
}
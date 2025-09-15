using System;

namespace SGP.UI.SkillsGraph
{
    public abstract class BaseSkillGraphNode : BaseWidget
    {
        public event Action<BaseSkillGraphNode> NodeClicked;

        public int SkillNodeId { get; private set; }
        protected bool IsLearned { get; private set; }
        protected bool IsMainSkillNode { get; private set; }
        protected bool IsSelected { get; private set; }

        public void SetNodeId(int skillNodeId)
        {
            SkillNodeId = skillNodeId;
            OnSkillNodeIdChanged();
        }

        public void SetIsLearned(bool isLearned)
        {
            IsLearned = isLearned;
            OnIsLearnedChanged();
        }

        public void SetIsMainSkill(bool isMainSkill)
        {
            IsMainSkillNode = isMainSkill;
            OnIsMailSkillChanged();
        }

        public void SetIsSelected(bool isSelected)
        {
            IsSelected = isSelected;
            OnIsSelectedChanged();
        }

        protected void InvokeNodeClicked()
            => NodeClicked?.Invoke(this);

        protected virtual void OnSkillNodeIdChanged()
        {
        }

        protected virtual void OnIsMailSkillChanged()
        {
        }

        protected virtual void OnIsLearnedChanged()
        {
        }

        protected virtual void OnIsSelectedChanged()
        {
        }
    }
}
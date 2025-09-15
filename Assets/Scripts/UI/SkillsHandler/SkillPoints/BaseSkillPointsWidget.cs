using System;

namespace SGP.UI.SkillsGraph
{
    public abstract class BaseSkillPointsWidget : BaseWidget
    {
        public abstract event Action AddSkillPointsClicked;
        public abstract event Action RemoveSkillPointsClicked;
        public abstract void SetSkillPoints(int resources);
    }
}
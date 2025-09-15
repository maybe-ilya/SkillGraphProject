using SGP.Core.Skills;

namespace SGP.Skills
{
    public sealed class SkillData : ISkillData
    {
        private readonly int _id;
        private int _cost;
        private SkillLearnState _learnState;

        public SkillData(
            int id,
            int cost,
            SkillLearnState learnState)
        {
            _id = id;
            _cost = cost;
            _learnState = learnState;
        }

        public int Id => _id;

        public int Cost => _cost;

        public SkillLearnState LearnState
        {
            get => _learnState;
            set => _learnState = value;
        }
    }
}
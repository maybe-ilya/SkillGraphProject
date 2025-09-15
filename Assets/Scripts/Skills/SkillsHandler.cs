using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SGP.Core.Graphs;
using SGP.Core.Skills;

namespace SGP.Skills
{
    public sealed class SkillsHandler : ISkillsHandler
    {
        private IGraph<ISkillData> _skillsGraph;
        private int _skillPoints;

        public int SkillPoints
        {
            get => _skillPoints;
            private set
            {
                if (_skillPoints == value)
                {
                    return;
                }

                _skillPoints = value;
                SkillPointsChanged?.Invoke();
            }
        }

        public event Action SkillPointsChanged;
        public event Action<int> SkillLearned;
        public event Action<int> SkillForgotten;
        public event Action AllSkillsForgotten;

        public void SetGraph(IGraph<ISkillData> graph)
        {
            _skillsGraph = graph;
        }

        public bool IsSkillLearned(int id)
        {
            var node = _skillsGraph.GetNode(id);
            if (IsEmptyNode(node))
            {
                return false;
            }

            return node.LearnState == SkillLearnState.Learned;
        }

        public int GetSkillCost(int id)
        {
            var node = _skillsGraph.GetNode(id);
            return !IsEmptyNode(node) ? node.Cost : 0;
        }

        public bool CanSkillBeLearned(int skillId)
        {
            var skillToLearn = _skillsGraph.GetNode(skillId);
            if (IsEmptyNode(skillToLearn)
                || IsMainSkillId(skillId)
                || skillToLearn.LearnState == SkillLearnState.Learned
                || SkillPoints < skillToLearn.Cost)
            {
                return false;
            }

            foreach (var adjacentSkillId in _skillsGraph.GetAdjacentNodesIds(skillId))
            {
                var adjacentSkill = _skillsGraph.GetNode(adjacentSkillId);

                if (IsMainSkillId(adjacentSkillId) || adjacentSkill.LearnState == SkillLearnState.Learned)
                {
                    return true;
                }
            }

            return false;
        }

        public bool CanSkillBeForgotten(int skillId)
        {
            if (IsMainSkillId(skillId))
            {
                return false;
            }

            var checkSkill = _skillsGraph.GetNode(skillId);
            if (checkSkill.LearnState != SkillLearnState.Learned)
            {
                return false;
            }

            foreach (var adjacentSkillId in _skillsGraph.GetAdjacentNodesIds(skillId))
            {
                var adjacentSkill = _skillsGraph.GetNode(adjacentSkillId);
                if (adjacentSkill.LearnState != SkillLearnState.Learned)
                {
                    continue;
                }

                if (!DoesPathExist(adjacentSkillId, _skillsGraph.RootNodeId,
                        skill => skill.LearnState == SkillLearnState.Learned, skillId))
                {
                    return false;
                }
            }

            return true;
        }

        public void LearnSkill(int skillId)
        {
            var skillToLearn = _skillsGraph.GetNode(skillId);
            if (IsEmptyNode(skillToLearn))
            {
                return;
            }

            RemoveSkillPoints(skillToLearn.Cost);
            skillToLearn.LearnState = SkillLearnState.Learned;
            SkillLearned?.Invoke(skillId);
        }

        public void ForgetSkill(int skillId)
        {
            var skillToForget = _skillsGraph.GetNode(skillId);
            if (IsEmptyNode(skillToForget))
            {
                return;
            }

            AddSkillPoints(skillToForget.Cost);
            skillToForget.LearnState = SkillLearnState.NotLearned;
            SkillForgotten?.Invoke(skillId);
        }

        public void ForgetAllSkills()
        {
            foreach (var (skillId, skill) in _skillsGraph)
            {
                if (IsMainSkillId(skillId) || skill.LearnState == SkillLearnState.NotLearned)
                {
                    continue;
                }

                skill.LearnState = SkillLearnState.NotLearned;
                AddSkillPoints(skill.Cost);
            }

            AllSkillsForgotten?.Invoke();
        }

        public void AddSkillPoints(int delta)
            => SkillPoints += Math.Max(delta, 0);

        public void RemoveSkillPoints(int delta)
            => SkillPoints = Math.Max(0, SkillPoints - Math.Max(delta, 0));

        public bool IsMainSkill(int skillId)
            => IsMainSkillId(skillId);

        public IReadOnlyList<SkillInfo> GetAllSkillsInfo()
        {
            var result = new SkillInfo[_skillsGraph.Count];

            int index = 0;
            foreach (var (skillId, skillData) in _skillsGraph)
            {
                result[index] = new SkillInfo(
                    skillId,
                    IsMainSkillId(skillId),
                    skillData.Cost,
                    skillData.LearnState == SkillLearnState.Learned);
                index++;
            }

            return result;
        }

        private bool IsMainSkillId(int skillId)
            => _skillsGraph.RootNodeId == skillId;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private bool IsEmptyNode(ISkillData node)
            => ReferenceEquals(node, null);

        private bool DoesPathExist(int originSkillId, int targetSkillId,
            Predicate<ISkillData> pathCondition, params int[] ignoredSkillIds)
        {
            if (originSkillId == targetSkillId)
            {
                return true;
            }

            var checkedSkillIds = new HashSet<int>();
            foreach (var skillId in ignoredSkillIds)
            {
                checkedSkillIds.Add(skillId);
            }

            var skillIdsToCheck = new Stack<int>();
            skillIdsToCheck.Push(originSkillId);

            while (skillIdsToCheck.TryPeek(out _))
            {
                var checkSkillId = skillIdsToCheck.Pop();

                if (checkSkillId == targetSkillId)
                {
                    return true;
                }

                if (!checkedSkillIds.Add(checkSkillId) || !pathCondition(_skillsGraph.GetNode(checkSkillId)))
                {
                    continue;
                }

                foreach (var adjacentSkillId in _skillsGraph.GetAdjacentNodesIds(checkSkillId))
                {
                    skillIdsToCheck.Push(adjacentSkillId);
                }
            }

            return false;
        }
    }
}
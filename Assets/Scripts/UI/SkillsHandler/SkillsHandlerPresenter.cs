using System;
using SGP.Core.Skills;
using SGP.Core.UI;
using UnityEngine;

namespace SGP.UI.SkillsHandler
{
    public sealed class SkillsHandlerPresenter : ISkillsHandlerPresenter
    {
        private readonly ISkillsHandler _skillsHandler;
        private readonly ISkillHandlerWindow _skillHandlerWindow;

        private readonly ISkillGraphProvider _skillGraphProvider;
        private readonly ISkillGraphViewProvider _skillGraphViewProvider;

        private readonly int _skillPointsDelta;

        private string _selectedGraphName;
        private int _lastSelectedSkillId = SkillsUtils.INVALID_SKILL_ID;

        private bool IsAnyGraphSelected
            => !string.IsNullOrWhiteSpace(_selectedGraphName);

        public SkillsHandlerPresenter(
            ISkillsHandler skillsHandler,
            ISkillHandlerWindow skillHandlerWindow,
            ISkillGraphProvider skillGraphProvider,
            ISkillGraphViewProvider skillGraphViewProvider,
            int skillPointsDelta)
        {
            _skillsHandler = skillsHandler;
            _skillHandlerWindow = skillHandlerWindow;
            _skillGraphProvider = skillGraphProvider;
            _skillGraphViewProvider = skillGraphViewProvider;
            _skillPointsDelta = skillPointsDelta;
        }

        public void Show()
        {
            _skillsHandler.SkillPointsChanged += OnSkillPointsChanged;
            _skillsHandler.SkillLearned += TryUpdateSelectedSkillInfo;
            _skillsHandler.SkillForgotten += TryUpdateSelectedSkillInfo;
            _skillsHandler.AllSkillsForgotten += UpdateSkillsGraph;

            _skillHandlerWindow.AddSkillPointsClicked += OnAddResourcesClicked;
            _skillHandlerWindow.RemoveSkillPointsClicked += OnRemoveResourcesClicked;
            _skillHandlerWindow.SkillClicked += OnSkillClicked;
            _skillHandlerWindow.MissClicked += OnMissClicked;
            _skillHandlerWindow.LearnSkillClicked += OnLearnSkillClicked;
            _skillHandlerWindow.ForgetSkillClicked += OnForgetSkillClicked;
            _skillHandlerWindow.ForgetAllSkillsClicked += OnForgetAllSkillsClicked;

            UpdateViewSkillPoints();
            UpdateSkillsGraph();

            _skillHandlerWindow.Show();
        }

        public void Hide()
        {
            _skillsHandler.SkillPointsChanged -= OnSkillPointsChanged;
            _skillsHandler.SkillLearned -= TryUpdateSelectedSkillInfo;
            _skillsHandler.SkillForgotten -= TryUpdateSelectedSkillInfo;
            _skillsHandler.AllSkillsForgotten -= UpdateSkillsGraph;

            _skillHandlerWindow.AddSkillPointsClicked -= OnAddResourcesClicked;
            _skillHandlerWindow.RemoveSkillPointsClicked -= OnRemoveResourcesClicked;
            _skillHandlerWindow.SkillClicked -= OnSkillClicked;
            _skillHandlerWindow.MissClicked -= OnMissClicked;
            _skillHandlerWindow.LearnSkillClicked -= OnLearnSkillClicked;
            _skillHandlerWindow.ForgetSkillClicked -= OnForgetSkillClicked;
            _skillHandlerWindow.ForgetAllSkillsClicked -= OnForgetAllSkillsClicked;

            _skillHandlerWindow.Hide();
        }

        public void SetGraph(string graphName)
        {
            if (string.IsNullOrWhiteSpace(graphName))
            {
                Debug.LogWarning("Empty graph name. Aborting.");
                return;
            }

            if (IsAnyGraphSelected && graphName.Equals(_selectedGraphName))
            {
                Debug.LogWarning("Passing already selected graph. Aborting.");
                return;
            }

            var newGraph = _skillGraphProvider.GetSkillGraph(graphName);
            if (newGraph is null)
            {
                throw new ArgumentException($"Graph with name {graphName} does not exist.");
            }

            var newGraphView = _skillGraphViewProvider.GetSkillGraphView(graphName);
            if (newGraphView is null)
            {
                throw new ArgumentException($"Graph View with name {graphName} does not exist.");
            }

            _skillHandlerWindow.ClearSelection();

            _skillsHandler.SetGraph(newGraph);
            _skillHandlerWindow.SetGraphView(newGraphView);

            _lastSelectedSkillId.ResetSkillId();
            _selectedGraphName = graphName;

            UpdateSkillsGraph();

            Debug.Log($"New Graph Set = {_selectedGraphName}");
        }

        private void OnSkillPointsChanged()
        {
            UpdateViewSkillPoints();

            if (!IsAnySkillSelected())
            {
                return;
            }

            SetSkillInfoForSelectedSkill();
        }

        private void OnAddResourcesClicked()
            => _skillsHandler.AddSkillPoints(_skillPointsDelta);

        private void OnRemoveResourcesClicked()
            => _skillsHandler.RemoveSkillPoints(_skillPointsDelta);

        private void UpdateViewSkillPoints()
            => _skillHandlerWindow.SetSkillPoints(_skillsHandler.SkillPoints);

        private bool IsAnySkillSelected()
            => _lastSelectedSkillId.IsValidSkillId();

        private void OnSkillClicked(int skillId)
        {
            if (_lastSelectedSkillId == skillId || _skillsHandler.IsMainSkill(skillId))
            {
                return;
            }

            if (IsAnySkillSelected())
            {
                UnselectCurrentlySelectedSkill();
            }

            SelectSkill(skillId);
        }

        private void OnMissClicked()
        {
            if (!IsAnySkillSelected())
            {
                return;
            }

            UnselectCurrentlySelectedSkill();
            _lastSelectedSkillId.ResetSkillId();
        }

        private void OnLearnSkillClicked()
        {
            if (!IsAnySkillSelected() || !_skillsHandler.CanSkillBeLearned(_lastSelectedSkillId))
            {
                return;
            }

            _skillsHandler.LearnSkill(_lastSelectedSkillId);
            _skillHandlerWindow.LearnSkill(_lastSelectedSkillId);

            Debug.Log($"Learned skill {_lastSelectedSkillId}");
        }

        private void OnForgetSkillClicked()
        {
            if (!IsAnySkillSelected() || !_skillsHandler.CanSkillBeForgotten(_lastSelectedSkillId))
            {
                return;
            }

            _skillsHandler.ForgetSkill(_lastSelectedSkillId);
            _skillHandlerWindow.ForgetSkill(_lastSelectedSkillId);

            Debug.Log($"Forgot skill {_lastSelectedSkillId}");
        }

        private void OnForgetAllSkillsClicked()
        {
            _skillsHandler.ForgetAllSkills();
            Debug.Log("Forgot all skills");
        }

        private void UpdateSkillsGraph()
            => _skillHandlerWindow.UpdateSkillsGraphView(_skillsHandler.GetAllSkillsInfo());

        private void TryUpdateSelectedSkillInfo(int skillId)
        {
            if (!IsAnySkillSelected() || _lastSelectedSkillId != skillId)
            {
                return;
            }

            SetSkillInfoForSelectedSkill();
        }

        private void SelectSkill(int skillId)
        {
            _lastSelectedSkillId = skillId;
            SetSkillInfoForSelectedSkill();
            Debug.Log($"Selected skill {_lastSelectedSkillId}");
        }

        private void SetSkillInfoForSelectedSkill()
            => _skillHandlerWindow.SelectSkill(GetSelectedSkillInfo(_lastSelectedSkillId));

        private void UnselectCurrentlySelectedSkill()
        {
            _skillHandlerWindow.UnselectSkill(_lastSelectedSkillId);
            Debug.Log($"Unselected skill {_lastSelectedSkillId}");
        }

        private SelectedSkillInfo GetSelectedSkillInfo(int skillId)
        {
            return new SelectedSkillInfo(
                skillId,
                _skillsHandler.GetSkillCost(skillId),
                _skillsHandler.CanSkillBeLearned(skillId),
                _skillsHandler.CanSkillBeForgotten(skillId));
        }
    }
}
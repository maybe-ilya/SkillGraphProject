using System;
using System.Collections.Generic;
using SGP.Core.Skills;
using SGP.Core.UI;
using SGP.UI.SkillsGraph;
using UnityEngine;
using UnityEngine.UI;

namespace SGP.UI.SkillsHandler
{
    public sealed class SkillsHandlerWindow :
        BaseWidget,
        ISkillHandlerWindow,
        ISkillClickObserver
    {
        [SerializeField]
        private BaseSkillPointsWidget _skillPointsWidget;

        [SerializeField]
        private BaseSkillLearnWidget _skillLearnWidget;

        [SerializeField]
        private Transform _skillGraphViewRoot;

        [SerializeField]
        private Button _missClickButton;

        private ISkillGraphView _skillsGraphView;

        public event Action<int> SkillClicked;
        public event Action MissClicked;
        public event Action AddSkillPointsClicked;
        public event Action RemoveSkillPointsClicked;
        public event Action LearnSkillClicked;
        public event Action ForgetSkillClicked;
        public event Action ForgetAllSkillsClicked;

        public void SetGraphView(ISkillGraphView skillsGraphView)
        {
            var wasShown = _skillsGraphView?.IsShown ?? false;
            _skillsGraphView?.Hide();
            _skillsGraphView = skillsGraphView;
            _skillsGraphView.SetClickObserver(this);
            _skillsGraphView.AttachTo(_skillGraphViewRoot);
            if (wasShown)
            {
                _skillsGraphView.Show();
            }
        }

        public void SelectSkill(SelectedSkillInfo selectedSkillInfo)
        {
            _skillsGraphView.SelectSkill(selectedSkillInfo.Id);
            _skillLearnWidget.SelectSkill(selectedSkillInfo);
        }

        public void UnselectSkill(int skillId)
        {
            _skillsGraphView.UnselectSkill(skillId);
            _skillLearnWidget.ClearSelection();
        }

        public void ClearSelection()
        {
            _skillsGraphView?.ClearSelection();
            _skillLearnWidget.ClearSelection();
        }

        public void SetSkillPoints(int amount)
            => _skillPointsWidget.SetSkillPoints(amount);

        public void LearnSkill(int skillId)
            => _skillsGraphView.LearnSkill(skillId);

        public void ForgetSkill(int skillId)
            => _skillsGraphView.ForgetSkill(skillId);

        public void UpdateSkillsGraphView(IReadOnlyList<SkillInfo> skillsInfo)
            => _skillsGraphView.UpdateView(skillsInfo);

        void ISkillClickObserver.OnSkillNodeClick(int skillId)
            => SkillClicked?.Invoke(skillId);

        protected override void OnShow()
        {
            _missClickButton.onClick.AddListener(OnMissClicked);

            _skillPointsWidget.AddSkillPointsClicked += OnAddSkillPointsClicked;
            _skillPointsWidget.RemoveSkillPointsClicked += OnRemoveSkillPointsClicked;

            _skillLearnWidget.LearnSkillClicked += OnLearnSkillClicked;
            _skillLearnWidget.ForgetSkillClicked += OnForgetSkillClicked;
            _skillLearnWidget.ForgetAllSkillsClicked += OnForgetAllSkillsClicked;

            _skillPointsWidget.Show();
            _skillLearnWidget.Show();
            _skillsGraphView?.Show();
        }

        protected override void OnHide()
        {
            _missClickButton.onClick.RemoveListener(OnMissClicked);

            _skillPointsWidget.AddSkillPointsClicked -= OnAddSkillPointsClicked;
            _skillPointsWidget.RemoveSkillPointsClicked -= OnRemoveSkillPointsClicked;

            _skillPointsWidget.Hide();
            _skillLearnWidget.Hide();
            _skillsGraphView?.Hide();
        }

        private void OnAddSkillPointsClicked()
            => AddSkillPointsClicked?.Invoke();

        private void OnRemoveSkillPointsClicked()
            => RemoveSkillPointsClicked?.Invoke();

        private void OnMissClicked()
            => MissClicked?.Invoke();

        private void OnLearnSkillClicked()
            => LearnSkillClicked?.Invoke();

        private void OnForgetSkillClicked()
            => ForgetSkillClicked?.Invoke();

        private void OnForgetAllSkillsClicked()
            => ForgetAllSkillsClicked?.Invoke();
    }
}
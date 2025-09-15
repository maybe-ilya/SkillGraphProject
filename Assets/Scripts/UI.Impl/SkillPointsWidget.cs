using System;
using SGP.UI.SkillsGraph;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SGP.UI.Impl
{
    internal sealed class SkillPointsWidget : BaseSkillPointsWidget
    {
        [SerializeField]
        private TMP_Text _skillPointsCounterText;

        [SerializeField]
        private Button _addSkillPointsButton;

        [SerializeField]
        private Button _removeSkillPointsButton;

        public override event Action AddSkillPointsClicked;
        public override event Action RemoveSkillPointsClicked;

        public override void SetSkillPoints(int resources)
            => _skillPointsCounterText.text = resources.ToString();

        protected override void OnShow()
        {
            _addSkillPointsButton.onClick.AddListener(OnAddSkillPointsButtonClick);
            _removeSkillPointsButton.onClick.AddListener(OnRemoveSkillPointsButtonClick);
        }

        protected override void OnHide()
        {
            _addSkillPointsButton.onClick.RemoveListener(OnAddSkillPointsButtonClick);
            _removeSkillPointsButton.onClick.RemoveListener(OnRemoveSkillPointsButtonClick);
        }

        private void OnAddSkillPointsButtonClick()
            => AddSkillPointsClicked?.Invoke();

        private void OnRemoveSkillPointsButtonClick()
            => RemoveSkillPointsClicked?.Invoke();
    }
}
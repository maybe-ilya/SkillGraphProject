using SGP.Core.Skills;
using SGP.UI.SkillsGraph;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SGP.UI.Impl
{
    public sealed class SkillLearnWidget : BaseSkillLearnWidget
    {
        [Header("Dependencies")]
        [SerializeField]
        private Button _learnSkillButton;

        [SerializeField]
        private Button _forgetSkillButton;

        [SerializeField]
        private Button _forgetAllSkillsButton;

        [SerializeField]
        private TMP_Text _selectedSkillIdsLabel;

        [SerializeField]
        private TMP_Text _selectedSkillCostLabel;

        [Header("Properties")]
        [SerializeField]
        private string _selectedSkillIdFormat;

        [SerializeField]
        private string _selectedSkillCostFormat;

        protected override void OnShow()
        {
            base.OnShow();

            ClearSelection();

            _learnSkillButton.onClick.AddListener(InvokeLearnSkillClicked);
            _forgetSkillButton.onClick.AddListener(InvokeForgetSkillClicked);
            _forgetAllSkillsButton.onClick.AddListener(InvokeForgetAllSkillsClicked);
        }

        protected override void OnHide()
        {
            base.OnHide();

            ClearSelection();

            _learnSkillButton.onClick.RemoveListener(InvokeLearnSkillClicked);
            _forgetSkillButton.onClick.RemoveListener(InvokeForgetSkillClicked);
            _forgetAllSkillsButton.onClick.RemoveListener(InvokeForgetAllSkillsClicked);
        }

        public override void SelectSkill(SelectedSkillInfo selectedSkillInfo)
        {
            _selectedSkillIdsLabel.text = string.Format(_selectedSkillIdFormat, selectedSkillInfo.Id);
            _selectedSkillCostLabel.text = string.Format(_selectedSkillCostFormat, selectedSkillInfo.Cost);

            _selectedSkillIdsLabel.gameObject.SetActive(true);
            _selectedSkillCostLabel.gameObject.SetActive(true);

            _learnSkillButton.gameObject.SetActive(selectedSkillInfo.CanBeLearned);
            _forgetSkillButton.gameObject.SetActive(selectedSkillInfo.CanBeForgotten);
        }

        public override void ClearSelection()
        {
            _selectedSkillIdsLabel.gameObject.SetActive(false);
            _selectedSkillCostLabel.gameObject.SetActive(false);

            _learnSkillButton.gameObject.SetActive(false);
            _forgetSkillButton.gameObject.SetActive(false);
        }
    }
}
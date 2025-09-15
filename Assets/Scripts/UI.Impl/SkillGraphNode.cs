using SGP.UI.SkillsGraph;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SGP.UI.Impl
{
    [SelectionBase]
    internal sealed class SkillGraphNode : BaseSkillGraphNode
    {
        [Header("Dependencies")]
        [SerializeField]
        private TMP_Text _text;

        [SerializeField]
        private Button _button;

        [SerializeField]
        private Image _selectionSprite;

        [SerializeField]
        private Image _nodeColorSprite;

        [Header("Color Properties")]
        [SerializeField]
        private Color _defaultNodeColor;

        [SerializeField]
        private Color _learnedNodeColor;

        [Header("Size Properties")]
        [SerializeField]
        private Vector2 _defaultSize;

        [SerializeField]
        private Vector2 _mainNodeSize;

        [Header("Misc")]
        [SerializeField]
        private string _mainNodeText;

        private RectTransform rectTransform => transform as RectTransform;

        protected override void OnShow()
        {
            base.OnShow();
            _button.onClick.AddListener(InvokeNodeClicked);
        }

        protected override void OnHide()
        {
            base.OnHide();
            _button.onClick.RemoveListener(InvokeNodeClicked);
        }

        protected override void OnSkillNodeIdChanged()
        {
            base.OnSkillNodeIdChanged();
            SetNodeText(SkillNodeId.ToString());
        }

        protected override void OnIsLearnedChanged()
        {
            base.OnIsLearnedChanged();
            SetNodeColor(IsLearned ? _learnedNodeColor : _defaultNodeColor);
        }

        protected override void OnIsMailSkillChanged()
        {
            base.OnIsMailSkillChanged();
            if (IsMainSkillNode)
            {
                SetNodeSize(_mainNodeSize);
                SetNodeColor(_learnedNodeColor);
                SetNodeText(_mainNodeText);
            }
            else
            {
                SetNodeSize(_defaultSize);
            }
        }

        protected override void OnIsSelectedChanged()
        {
            base.OnIsSelectedChanged();
            _selectionSprite.gameObject.SetActive(IsSelected);
        }

        private void SetNodeText(string text)
            => _text.text = text;

        private void SetNodeColor(Color color)
            => _nodeColorSprite.color = color;

        private void SetNodeSize(Vector2 size)
            => rectTransform.sizeDelta = size;
    }
}
using SGP.UI.SkillsGraph;
using UnityEngine;

namespace SGP.UI.Impl
{
    internal sealed class SkillGraphNodeLink : MonoBehaviour
    {
        [SerializeField]
        private BaseSkillGraphNode _parentNode, _childNode;

        public void SetNodes(BaseSkillGraphNode parent, BaseSkillGraphNode child)
        {
            _parentNode = parent;
            _childNode = child;
            UpdateTransform();
        }

        [ContextMenu("Update Transform")]
        private void UpdateTransform()
        {
            var thisRectTransform = transform as RectTransform;

            var parentPosition = (_parentNode.transform as RectTransform).anchoredPosition;
            var childPosition = (_childNode.transform as RectTransform).anchoredPosition;

            thisRectTransform.anchoredPosition = Vector2.Lerp(parentPosition, childPosition, 0.5f);
            thisRectTransform.sizeDelta =
                new Vector2(thisRectTransform.sizeDelta.x, (childPosition - parentPosition).magnitude);

            thisRectTransform.rotation =
                Quaternion.Euler(Vector3.back * Vector2.SignedAngle(parentPosition - childPosition, Vector2.up));
        }
    }
}
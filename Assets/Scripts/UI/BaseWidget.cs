using SGP.Core.UI;
using UnityEngine;

namespace SGP.UI
{
    public abstract class BaseWidget : MonoBehaviour, IWidget
    {
        public bool IsShown { get; private set; }

        public void Show()
        {
            IsShown = true;
            UpdateWidgetObjectVisibility();
            OnShow();
        }

        public void Hide()
        {
            IsShown = false;
            UpdateWidgetObjectVisibility();
            OnHide();
        }

        public void AttachTo(Transform newParent)
            => transform.SetParent(newParent, worldPositionStays: false);

        public void Detach()
            => transform.SetParent(null);

        protected virtual void OnShow()
        {
        }

        protected virtual void OnHide()
        {
        }

        private void UpdateWidgetObjectVisibility()
            => gameObject.SetActive(IsShown);
    }
}
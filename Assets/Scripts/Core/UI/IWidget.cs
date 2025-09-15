using UnityEngine;

namespace SGP.Core.UI
{
    public interface IWidget
    {
        bool IsShown { get; }
        void Show();
        void Hide();
        void AttachTo(Transform newParent);
        void Detach();
    }
}
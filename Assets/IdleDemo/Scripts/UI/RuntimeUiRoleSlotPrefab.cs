using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed class RuntimeUiRoleSlotPrefab : MonoBehaviour
    {
        public RectTransform rectTransform;
        public Image background;
        public RectTransform portraitRoot;
        public Text roleText;
        public RectTransform actionRoot;
        public LayoutElement layoutElement;
    }
}

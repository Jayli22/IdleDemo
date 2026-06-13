using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed class RuntimeUiMatchLineupPanelPrefab : MonoBehaviour
    {
        public RectTransform rectTransform;
        public Image background;
        public Text titleText;
        public RectTransform slotRoot;
        public RectTransform actionRoot;
        public LayoutElement layoutElement;
    }
}

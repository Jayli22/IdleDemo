using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed class RuntimeUiMatchConfigPanelPrefab : MonoBehaviour
    {
        public RectTransform rectTransform;
        public Image background;
        public Text titleText;
        public RectTransform contentRoot;
        public RectTransform actionRoot;
        public LayoutElement layoutElement;
    }
}

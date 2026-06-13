using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed class RuntimeUiListPanelPrefab : MonoBehaviour
    {
        public RectTransform rectTransform;
        public Image background;
        public Text titleText;
        public RectTransform contentRoot;
        public LayoutElement layoutElement;
    }
}

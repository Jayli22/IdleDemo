using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed class RuntimeUiReportPanelPrefab : MonoBehaviour
    {
        public RectTransform rectTransform;
        public Image background;
        public Text titleText;
        public RectTransform tabRoot;
        public RectTransform contentRoot;
        public LayoutElement layoutElement;
    }
}

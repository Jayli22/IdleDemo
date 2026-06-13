using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed class RuntimeUiPlayerCardPrefab : MonoBehaviour
    {
        public RectTransform rectTransform;
        public Image background;
        public Button selectButton;
        public RectTransform portraitRoot;
        public RectTransform detailRoot;
        public RectTransform roleIconRoot;
        public Text titleText;
        public Text subtitleText;
        public RectTransform statRoot;
        public RectTransform actionRoot;
        public LayoutElement layoutElement;
    }
}

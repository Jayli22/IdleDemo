using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed class RuntimeUiSharePosterTemplatePrefab : MonoBehaviour
    {
        public RectTransform rectTransform;
        public Image background;
        public RectTransform shade;
        public RectTransform ambientRoot;
        public Image[] accentDecorations;
        public Image[] secondaryDecorations;
        public RectTransform contentRoot;
        public LayoutElement rootLayout;
    }
}

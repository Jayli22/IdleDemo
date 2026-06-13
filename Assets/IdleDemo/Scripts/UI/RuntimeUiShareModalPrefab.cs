using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed class RuntimeUiShareModalPrefab : MonoBehaviour
    {
        public RectTransform rectTransform;
        public Image overlay;
        public RectTransform modalRoot;
        public Image modalBackground;
        public Text titleText;
        public RectTransform metaRoot;
        public Text metaText;
        public RectTransform themeActionRoot;
        public RectTransform previewRoot;
        public RectTransform footerActionRoot;
    }
}

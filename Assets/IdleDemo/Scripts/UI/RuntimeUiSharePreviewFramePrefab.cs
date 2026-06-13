using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed class RuntimeUiSharePreviewFramePrefab : MonoBehaviour
    {
        public RectTransform rectTransform;
        public Image background;
        public Image safeArea;
        public RectTransform contentRoot;
        public LayoutElement layoutElement;
    }
}

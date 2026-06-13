using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed class RuntimeUiToastPrefab : MonoBehaviour
    {
        public RectTransform rectTransform;
        public Image background;
        public Text label;
        public CanvasGroup canvasGroup;
    }
}

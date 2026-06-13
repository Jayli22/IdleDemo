using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed class RuntimeUiButtonPrefab : MonoBehaviour
    {
        public RectTransform rectTransform;
        public Image background;
        public Button button;
        public Text label;
        public LayoutElement layoutElement;
    }
}

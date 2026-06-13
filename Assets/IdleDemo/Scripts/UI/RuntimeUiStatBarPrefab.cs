using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed class RuntimeUiStatBarPrefab : MonoBehaviour
    {
        public RectTransform rectTransform;
        public Text nameText;
        public Image frameImage;
        public Image fillImage;
        public Text valueText;
        public LayoutElement layoutElement;
        public LayoutElement nameLayout;
        public LayoutElement frameLayout;
        public LayoutElement valueLayout;
    }
}

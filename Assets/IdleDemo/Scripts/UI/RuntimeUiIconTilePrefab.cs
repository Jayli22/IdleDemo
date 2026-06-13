using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed class RuntimeUiIconTilePrefab : MonoBehaviour
    {
        public RectTransform rectTransform;
        public Image background;
        public Image iconImage;
        public Text titleText;
        public Text detailText;
        public LayoutElement rootLayout;
        public LayoutElement iconLayout;
    }
}

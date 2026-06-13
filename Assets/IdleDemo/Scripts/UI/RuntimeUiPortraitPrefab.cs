using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed class RuntimeUiPortraitPrefab : MonoBehaviour
    {
        public RectTransform rectTransform;
        public Image frameImage;
        public Image portraitImage;
        public Text nameText;
        public LayoutElement rootLayout;
        public LayoutElement imageLayout;
        public LayoutElement nameLayout;
    }
}

using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed class RuntimeUiArtHeroPrefab : MonoBehaviour
    {
        public RectTransform rectTransform;
        public Image backgroundImage;
        public Image stripImage;
        public Text headerText;
        public Text detailText;
        public LayoutElement rootLayout;
        public LayoutElement stripLayout;
        public LayoutElement textLayout;
    }
}

using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed class RuntimeUiTrainingFacilityCardPrefab : MonoBehaviour
    {
        public RectTransform rectTransform;
        public Image background;
        public RectTransform iconRoot;
        public Text titleText;
        public Text detailText;
        public Button actionButton;
        public Image actionBackground;
        public Text actionLabel;
        public LayoutElement layoutElement;
    }
}

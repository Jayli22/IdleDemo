using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed class RuntimeUiShareLineupCardPrefab : MonoBehaviour
    {
        public RectTransform rectTransform;
        public Image background;
        public LayoutElement layoutElement;
        public Text badgeText;
        public Text topicText;
        public Text kickerText;
        public Text titleText;
        public Text subtitleText;
        public Text footerText;
        public Text[] slotNameTexts;
        public Text[] slotRoleTexts;
        public Text[] metricValueTexts;
        public Text[] metricLabelTexts;
    }
}

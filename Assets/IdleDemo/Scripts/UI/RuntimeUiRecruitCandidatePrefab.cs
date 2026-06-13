using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed class RuntimeUiRecruitCandidatePrefab : MonoBehaviour
    {
        public RectTransform rectTransform;
        public Image background;
        public Image rarityStripe;
        public RectTransform portraitRoot;
        public Text nameText;
        public Text metaText;
        public Text traitText;
        public RectTransform actionRoot;
        public LayoutElement layoutElement;
    }
}

using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed class RuntimeUiTeamCandidateItemPrefab : MonoBehaviour
    {
        public RectTransform rectTransform;
        public Image background;
        public RectTransform portraitRoot;
        public Text nameText;
        public Text metaText;
        public Button actionButton;
        public Image actionBackground;
        public Text actionLabel;
        public LayoutElement layoutElement;
    }
}

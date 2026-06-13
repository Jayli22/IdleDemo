using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed class RuntimeUiSelectedPlayerPanelPrefab : MonoBehaviour
    {
        public RectTransform rectTransform;
        public Image background;
        public RectTransform portraitRoot;
        public Text titleText;
        public Text subtitleText;
        public Text traitText;
        public RectTransform roleActionRoot;
        public RectTransform trainingActionRoot;
        public RectTransform executeActionRoot;
        public LayoutElement layoutElement;
    }
}

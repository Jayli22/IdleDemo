using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed class RuntimeUiPagePrefab : MonoBehaviour
    {
        public RectTransform rectTransform;
        public Image background;
        public LayoutElement layoutElement;
        public RectTransform heroRoot;
        public Image heroBackgroundImage;
        public Image heroShadeImage;
        public LayoutElement heroLayoutElement;
        public Text heroEyebrowText;
        public Text heroTitleText;
        public Text heroBodyText;
        public Text heroCalloutText;
        public RectTransform primarySectionRoot;
        public Text primaryTitleText;
        public Text primarySubtitleText;
        public RectTransform primaryRoot;
        public RectTransform secondarySectionRoot;
        public Text secondaryTitleText;
        public Text secondarySubtitleText;
        public RectTransform secondaryRoot;
        public RectTransform tertiarySectionRoot;
        public Text tertiaryTitleText;
        public Text tertiarySubtitleText;
        public RectTransform tertiaryRoot;
    }
}

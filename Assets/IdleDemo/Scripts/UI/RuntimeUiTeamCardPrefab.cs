using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed class RuntimeUiTeamCardPrefab : MonoBehaviour
    {
        public RectTransform rectTransform;
        public Image background;
        public Text titleText;
        public RectTransform portraitRoot;
        public Text statusText;
        public RectTransform actionRoot;
        public LayoutElement layoutElement;
    }
}

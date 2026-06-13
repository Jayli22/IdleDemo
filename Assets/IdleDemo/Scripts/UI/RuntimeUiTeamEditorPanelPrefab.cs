using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed class RuntimeUiTeamEditorPanelPrefab : MonoBehaviour
    {
        public RectTransform rectTransform;
        public Image background;
        public Text titleText;
        public RectTransform rosterRoot;
        public RectTransform actionRoot;
        public Text candidateTitleText;
        public RectTransform candidateRoot;
        public RectTransform activityRoot;
        public LayoutElement layoutElement;
    }
}

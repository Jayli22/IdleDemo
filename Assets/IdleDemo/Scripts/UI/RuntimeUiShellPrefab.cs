using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed class RuntimeUiShellPrefab : MonoBehaviour
    {
        public RectTransform root;
        public Text clubText;
        public Text resourceText;
        public Button debugButton;
        public Button homeButton;
        public Button recruitButton;
        public Button playersButton;
        public Button teamsButton;
        public Button trainingButton;
        public Button matchButton;
        public Button showcaseButton;
        public Button questionsButton;
        public Text timeTitle;
        public Text idleText;
        public Text tournamentText;
        public Image idleFill;
        public Image tournamentFill;
        public RectTransform contentRoot;
        public RectTransform actionRoot;
        public RectTransform modalRoot;
        public RectTransform toastRoot;
    }
}

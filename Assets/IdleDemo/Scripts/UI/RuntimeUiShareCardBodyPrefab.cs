using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed class RuntimeUiShareCardBodyPrefab : MonoBehaviour
    {
        public RectTransform rectTransform;
        public RectTransform topBandRoot;
        public Text badgeText;
        public Text topicText;
        public RectTransform contentRoot;
        public LayoutElement layoutElement;
    }
}

#if IDLEDEMO_LEGACY_ONGUI
using UnityEngine;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        private void EnsureStyles()
        {
            if (titleStyle != null)
            {
                return;
            }

            titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 30,
                fontStyle = FontStyle.Bold,
                normal = { textColor = Color.white }
            };

            bodyStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 19,
                wordWrap = true,
                richText = true,
                normal = { textColor = new Color(0.92f, 0.94f, 0.97f) }
            };

            cardTitleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 22,
                fontStyle = FontStyle.Bold,
                richText = true,
                wordWrap = false,
                normal = { textColor = Color.white }
            };

            cardMetaStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 16,
                wordWrap = false,
                normal = { textColor = new Color(0.78f, 0.86f, 0.92f) }
            };

            statStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 16,
                wordWrap = true,
                normal = { textColor = new Color(0.90f, 0.93f, 0.96f) }
            };

            timeStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 15,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                wordWrap = false,
                normal = { textColor = Color.white }
            };

            buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 17,
                fontStyle = FontStyle.Bold
            };

            panelStyle = new GUIStyle(GUI.skin.box)
            {
                padding = new RectOffset(18, 18, 16, 16)
            };
        }
    }
}
#endif

using IdleDemo.Data;
using IdleDemo.Training;
using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        private static readonly Color VisualPanel = RuntimeUiTheme.Surface;
        private static readonly Color VisualPanelStrong = RuntimeUiTheme.SurfaceStrong;
        private static readonly Color VisualGold = RuntimeUiTheme.AccentGold;
        private static readonly Color VisualCyan = RuntimeUiTheme.AccentCyan;
        private static readonly Color VisualMuted = RuntimeUiTheme.TextSecondary;

        private RuntimeUiArtViewBinder CreateArtViewBinder()
        {
            return new RuntimeUiArtViewBinder(artAssets, uguiFont);
        }

        private RectTransform AddUguiArtHero(ArtBackgroundKey background, string eyebrow, string title, string body, string callout)
        {
            return CreateArtViewBinder().AddArtHero(uguiContentRoot, background, eyebrow, title, body, callout);
        }

        private RectTransform AddUguiVisualPanel(RectTransform parent, Color color, float minHeight)
        {
            var panel = AddUguiPanel(parent, RuntimeUiTheme.PanelizeStrong(color));
            panel.gameObject.GetComponent<LayoutElement>().minHeight = minHeight;
            return panel;
        }

        private RectTransform AddUguiPortrait(RectTransform parent, PlayerData player, float width, float height, bool showLabel = false)
        {
            return CreateArtViewBinder().AddPortrait(parent, player, width, height, showLabel);
        }

        private RectTransform AddUguiIconTile(RectTransform parent, ArtIconKey icon, string title, string detail, Color color)
        {
            return CreateArtViewBinder().AddIconTile(parent, icon, title, detail, color);
        }

        private RectTransform AddUguiSmallIcon(RectTransform parent, ArtIconKey icon, float minWidth)
        {
            return CreateArtViewBinder().AddSmallIcon(parent, icon, minWidth);
        }

        private void AddUguiResourceCapsules(RectTransform parent)
        {
            AddUguiMetricRow(parent,
                "资金\n" + club.funds,
                "训练点\n" + club.trainingPoints,
                "试训券\n" + club.tryoutTickets,
                "评级\n" + GetClubRating());
        }

        private string FirstUsefulLine(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return "暂无建议";
            }

            var lines = text.Split('\n');
            for (var i = 0; i < lines.Length; i++)
            {
                var line = lines[i].Trim('-', ' ', '\r', '\t');
                if (!string.IsNullOrEmpty(line))
                {
                    return ShortenVisualText(line, 34);
                }
            }

            return "暂无建议";
        }

        private static string ShortenVisualText(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value) || value.Length <= maxLength)
            {
                return value;
            }

            return value.Substring(0, Mathf.Max(1, maxLength - 1)) + "...";
        }

        private static string SafeObjectName(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return "Empty";
            }

            var chars = value.ToCharArray();
            for (var i = 0; i < chars.Length; i++)
            {
                if (!char.IsLetterOrDigit(chars[i]))
                {
                    chars[i] = '_';
                }
            }

            return new string(chars);
        }
    }
}

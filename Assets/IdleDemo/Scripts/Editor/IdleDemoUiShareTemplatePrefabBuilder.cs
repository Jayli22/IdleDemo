using IdleDemo.UI;
using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.EditorTools
{
    public static partial class IdleDemoUiPrefabBuilder
    {
        private static GameObject CreateSharePreviewFramePrefab()
        {
            var root = CreateRect("UI_SharePreviewFrame");
            var background = AddImage(root, new Color(0.02f, 0.05f, 0.06f, 0.94f));
            ApplyGraphicTreatment(background, RuntimeUiTheme.WithAlpha(RuntimeUiTheme.AccentCyan, 0.42f));
            background.raycastTarget = false;
            root.gameObject.AddComponent<RectMask2D>();

            var layout = root.gameObject.AddComponent<LayoutElement>();
            layout.minWidth = 286f;
            layout.preferredWidth = 286f;
            layout.minHeight = 380f;
            layout.preferredHeight = 380f;
            layout.flexibleWidth = 0f;
            layout.flexibleHeight = 0f;

            var safeArea = CreateRect("SafeArea", root, Vector2.zero, Vector2.one, new Vector2(8f, 8f), new Vector2(-8f, -8f));
            var safeAreaImage = AddImage(safeArea, RuntimeUiTheme.WithAlpha(RuntimeUiTheme.AccentCyan, 0.10f));
            safeAreaImage.raycastTarget = false;
            var safeOutline = safeArea.gameObject.AddComponent<Outline>();
            safeOutline.effectColor = RuntimeUiTheme.WithAlpha(RuntimeUiTheme.AccentCyan, 0.30f);
            safeOutline.effectDistance = new Vector2(1f, -1f);

            var contentRoot = CreateRect("Content", root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            contentRoot.pivot = new Vector2(0.5f, 0.5f);
            contentRoot.sizeDelta = new Vector2(270f, 364f);

            var binding = root.gameObject.AddComponent<RuntimeUiSharePreviewFramePrefab>();
            binding.rectTransform = root;
            binding.background = background;
            binding.safeArea = safeAreaImage;
            binding.contentRoot = contentRoot;
            binding.layoutElement = layout;
            return root.gameObject;
        }

        private static GameObject CreateShareLineupCardV3Prefab()
        {
            var accent = new Color(0.25f, 1.00f, 0.70f, 1f);
            var mutedAccent = new Color(0.10f, 0.58f, 0.42f, 1f);
            var textPrimary = new Color(0.94f, 0.98f, 0.96f, 1f);
            var textBody = new Color(0.78f, 0.92f, 0.86f, 1f);
            var root = CreateRect("UI_ShareCard_Lineup_V3");
            root.sizeDelta = new Vector2(720f, 960f);
            var background = AddImage(root, new Color(0.015f, 0.07f, 0.055f, 1f));
            root.gameObject.AddComponent<RectMask2D>();
            var layout = root.gameObject.AddComponent<LayoutElement>();
            layout.minWidth = 720f;
            layout.preferredWidth = 720f;
            layout.minHeight = 960f;
            layout.preferredHeight = 960f;
            layout.flexibleWidth = 0f;
            layout.flexibleHeight = 0f;

            AddPosterRect(root, "OuterTop", new Vector2(0.03f, 0.975f), new Vector2(0.97f, 0.982f), accent);
            AddPosterRect(root, "OuterBottom", new Vector2(0.03f, 0.020f), new Vector2(0.97f, 0.027f), accent);
            AddPosterRect(root, "OuterLeft", new Vector2(0.03f, 0.020f), new Vector2(0.038f, 0.982f), accent);
            AddPosterRect(root, "OuterRight", new Vector2(0.962f, 0.020f), new Vector2(0.97f, 0.982f), accent);
            AddPosterRect(root, "HeaderRule", new Vector2(0.06f, 0.895f), new Vector2(0.31f, 0.902f), accent);
            AddPosterRect(root, "HeaderRuleLong", new Vector2(0.36f, 0.895f), new Vector2(0.94f, 0.898f), new Color(accent.r, accent.g, accent.b, 0.58f));
            AddPosterRect(root, "MiddleBand", new Vector2(0.03f, 0.305f), new Vector2(0.97f, 0.555f), new Color(accent.r, accent.g, accent.b, 0.07f));

            for (var i = 0; i < 7; i++)
            {
                var y = 0.28f + i * 0.085f;
                AddPosterRect(root, "PerspectiveGrid" + i, new Vector2(-0.10f, y), new Vector2(1.10f, y + 0.003f), new Color(accent.r, accent.g, accent.b, 0.12f), 11f);
            }

            for (var i = 0; i < 5; i++)
            {
                var x = 0.20f + i * 0.17f;
                AddPosterRect(root, "VerticalGrid" + i, new Vector2(x, 0.22f), new Vector2(x + 0.004f, 0.88f), new Color(accent.r, accent.g, accent.b, 0.07f), -11f);
            }

            var badgePlate = AddPosterPlate(root, "SharePosterBadge", new Vector2(0.06f, 0.91f), new Vector2(0.30f, 0.965f), new Color(0.02f, 0.18f, 0.13f, 0.72f), accent);
            var badgeText = AddPosterText(badgePlate, "Badge", "LINEUP DROP", new Vector2(0.08f, 0.12f), new Vector2(0.92f, 0.88f), 27, accent, FontStyle.Bold, TextAnchor.MiddleLeft);
            var topicText = AddPosterText(root, "SharePosterTopic", "#RoadToBooyah", new Vector2(0.62f, 0.91f), new Vector2(0.95f, 0.965f), 24, textPrimary, FontStyle.Bold, TextAnchor.MiddleRight);

            var titlePlate = AddPosterPlate(root, "SharePosterTitle", new Vector2(0.05f, 0.57f), new Vector2(0.78f, 0.87f), new Color(0.015f, 0.09f, 0.07f, 0.86f), mutedAccent);
            var kickerText = AddPosterText(titlePlate, "Kicker", "Design Direction", new Vector2(0.05f, 0.73f), new Vector2(0.95f, 0.94f), 26, accent, FontStyle.Bold, TextAnchor.MiddleLeft);
            var titleText = AddPosterText(titlePlate, "Title", "主力阵容\n发布", new Vector2(0.05f, 0.28f), new Vector2(0.95f, 0.76f), 58, textPrimary, FontStyle.Bold, TextAnchor.MiddleLeft);
            var subtitleText = AddPosterText(titlePlate, "Subtitle", "四个槽位是主体，不再只是一行名单。", new Vector2(0.05f, 0.06f), new Vector2(0.95f, 0.28f), 23, textBody, FontStyle.Bold, TextAnchor.MiddleLeft);

            var slotNameTexts = new Text[4];
            var slotRoleTexts = new Text[4];
            for (var i = 0; i < 4; i++)
            {
                var left = 0.07f + i * 0.215f;
                var slot = AddPosterPlate(root, "LineupSlot" + i, new Vector2(left, 0.32f), new Vector2(left + 0.17f, 0.575f), new Color(0.04f, 0.32f, 0.22f, 0.42f), accent);
                AddPosterText(slot, "LineupHead" + i, "○", new Vector2(0.20f, 0.56f), new Vector2(0.80f, 0.92f), 82, accent, FontStyle.Normal, TextAnchor.MiddleCenter);
                AddPosterRect(slot, "LineupBodyLeft" + i, new Vector2(0.30f, 0.14f), new Vector2(0.34f, 0.58f), accent, -5f);
                AddPosterRect(slot, "LineupBodyRight" + i, new Vector2(0.66f, 0.14f), new Vector2(0.70f, 0.58f), accent, 5f);
                AddPosterRect(slot, "LineupBodyBase" + i, new Vector2(0.25f, 0.13f), new Vector2(0.75f, 0.16f), accent);

                var namePlate = AddPosterPlate(root, "LineupNamePlate" + i, new Vector2(left, 0.235f), new Vector2(left + 0.17f, 0.305f), new Color(0.02f, 0.14f, 0.10f, 0.86f), accent);
                slotNameTexts[i] = AddPosterText(namePlate, "Name", "Slot " + (i + 1), new Vector2(0.07f, 0.45f), new Vector2(0.93f, 0.94f), 25, accent, FontStyle.Bold, TextAnchor.MiddleLeft);
                slotRoleTexts[i] = AddPosterText(namePlate, "Role", "定位", new Vector2(0.07f, 0.04f), new Vector2(0.93f, 0.49f), 17, textPrimary, FontStyle.Bold, TextAnchor.MiddleLeft);
            }

            var metricValueTexts = new Text[3];
            var metricLabelTexts = new Text[3];
            var lefts = new[] { 0.05f, 0.36f, 0.66f };
            var rights = new[] { 0.34f, 0.64f, 0.95f };
            for (var i = 0; i < 3; i++)
            {
                var metric = AddPosterPlate(root, "PosterMetric" + i, new Vector2(lefts[i], 0.12f), new Vector2(rights[i], 0.225f), new Color(0.03f, 0.24f, 0.17f, 0.88f), mutedAccent);
                metricValueTexts[i] = AddPosterText(metric, "Value", i == 0 ? "4/4" : i == 1 ? "64" : "A", new Vector2(0.08f, 0.34f), new Vector2(0.92f, 0.94f), 56, accent, FontStyle.Bold, TextAnchor.MiddleLeft);
                metricLabelTexts[i] = AddPosterText(metric, "Label", i == 0 ? "满编" : i == 1 ? "默契" : "阵容", new Vector2(0.08f, 0.07f), new Vector2(0.92f, 0.36f), 21, textPrimary, FontStyle.Bold, TextAnchor.MiddleLeft);
            }

            var footer = AddPosterPlate(root, "SharePosterFooter", new Vector2(0.05f, 0.035f), new Vector2(0.95f, 0.10f), new Color(0.015f, 0.08f, 0.06f, 0.88f), mutedAccent);
            var footerText = AddPosterText(footer, "FooterText", "姓名和定位用独立小承托，避免压在人物剪影上。", new Vector2(0.04f, 0.08f), new Vector2(0.96f, 0.92f), 24, textBody, FontStyle.Bold, TextAnchor.MiddleLeft);
            AddPosterRect(footer, "FooterSlashA", new Vector2(0.82f, 0.52f), new Vector2(0.96f, 0.58f), new Color(textBody.r, textBody.g, textBody.b, 0.58f), -12f);
            AddPosterRect(footer, "FooterSlashB", new Vector2(0.84f, 0.36f), new Vector2(0.98f, 0.42f), new Color(textBody.r, textBody.g, textBody.b, 0.32f), -12f);

            var binding = root.gameObject.AddComponent<RuntimeUiShareLineupCardPrefab>();
            binding.rectTransform = root;
            binding.background = background;
            binding.layoutElement = layout;
            binding.badgeText = badgeText;
            binding.topicText = topicText;
            binding.kickerText = kickerText;
            binding.titleText = titleText;
            binding.subtitleText = subtitleText;
            binding.footerText = footerText;
            binding.slotNameTexts = slotNameTexts;
            binding.slotRoleTexts = slotRoleTexts;
            binding.metricValueTexts = metricValueTexts;
            binding.metricLabelTexts = metricLabelTexts;
            return root.gameObject;
        }

        private static RectTransform AddPosterRect(RectTransform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Color color, float rotation = 0f)
        {
            var rect = CreateRect(name, parent, anchorMin, anchorMax, Vector2.zero, Vector2.zero);
            rect.localRotation = Quaternion.Euler(0f, 0f, rotation);
            var image = AddImage(rect, color);
            image.raycastTarget = false;
            return rect;
        }

        private static RectTransform AddPosterPlate(RectTransform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Color fill, Color stroke)
        {
            var rect = CreateRect(name, parent, anchorMin, anchorMax, Vector2.zero, Vector2.zero);
            var image = AddImage(rect, fill);
            image.raycastTarget = false;
            var shadow = rect.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.26f);
            shadow.effectDistance = new Vector2(2f, -2f);
            var outline = rect.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(stroke.r, stroke.g, stroke.b, 0.36f);
            outline.effectDistance = new Vector2(1f, -1f);
            return rect;
        }

        private static Text AddPosterText(RectTransform parent, string name, string text, Vector2 anchorMin, Vector2 anchorMax, int fontSize, Color color, FontStyle style, TextAnchor alignment)
        {
            var label = AddText(parent, name, text, fontSize, color, style);
            var rect = label.rectTransform;
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            label.alignment = alignment;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Truncate;
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = Mathf.Max(10, fontSize - 10);
            label.resizeTextMaxSize = fontSize;
            var shadow = label.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.52f);
            shadow.effectDistance = new Vector2(1f, -1f);
            return label;
        }
    }
}

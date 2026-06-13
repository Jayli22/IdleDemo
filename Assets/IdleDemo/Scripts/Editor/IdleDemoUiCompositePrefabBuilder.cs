using IdleDemo.UI;
using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.EditorTools
{
    public static partial class IdleDemoUiPrefabBuilder
    {
        private static GameObject CreateActionRowPrefab()
        {
            var root = CreateHorizontalGroup("UI_ActionRow");
            var group = root.GetComponent<HorizontalLayoutGroup>();
            group.padding = new RectOffset(0, 0, 0, 0);
            group.spacing = 6f;
            var layout = root.gameObject.AddComponent<LayoutElement>();
            layout.minHeight = RuntimeUiTheme.ButtonHeight;
            layout.flexibleWidth = 1f;

            var binding = root.gameObject.AddComponent<RuntimeUiActionRowPrefab>();
            binding.rectTransform = root;
            binding.layoutGroup = group;
            binding.layoutElement = layout;
            return root.gameObject;
        }

        private static GameObject CreateColumnPrefab()
        {
            var root = CreateVerticalGroup("UI_Column");
            var group = root.GetComponent<VerticalLayoutGroup>();
            group.padding = new RectOffset(0, 0, 0, 0);
            group.spacing = RuntimeUiTheme.PageSpacing;
            var layout = root.gameObject.AddComponent<LayoutElement>();
            layout.minWidth = 320f;
            layout.flexibleWidth = 1f;

            var binding = root.gameObject.AddComponent<RuntimeUiColumnPrefab>();
            binding.rectTransform = root;
            binding.layoutGroup = group;
            binding.layoutElement = layout;
            return root.gameObject;
        }

        private static GameObject CreateMetricChipPrefab()
        {
            var root = CreateVerticalGroup("UI_MetricChip");
            var image = AddImage(root, RuntimeUiTheme.SurfaceInset);
            ApplyGraphicTreatment(image, RuntimeUiTheme.WithAlpha(RuntimeUiTheme.AccentCyan, 0.18f));
            var layout = root.gameObject.AddComponent<LayoutElement>();
            layout.minHeight = 48f;
            layout.flexibleWidth = 1f;
            var label = AddText(root, "Label", string.Empty, 13, RuntimeUiTheme.TextSecondary, FontStyle.Bold);
            label.alignment = TextAnchor.MiddleCenter;

            var binding = root.gameObject.AddComponent<RuntimeUiMetricChipPrefab>();
            binding.rectTransform = root;
            binding.background = image;
            binding.labelText = label;
            binding.layoutElement = layout;
            return root.gameObject;
        }

        private static GameObject CreateInfoCardPrefab()
        {
            var root = CreatePanelPrefab();
            root.name = "UI_InfoCard";
            Object.DestroyImmediate(root.GetComponent<RuntimeUiPanelPrefab>());
            var rootRect = root.GetComponent<RectTransform>();
            var layout = root.GetComponent<LayoutElement>();
            layout.minHeight = 58f;

            var title = AddText(rootRect, "Title", string.Empty, 14, RuntimeUiTheme.TextSecondary, FontStyle.Bold);
            var value = AddText(rootRect, "Value", string.Empty, 21, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            var detail = AddText(rootRect, "Detail", string.Empty, 12, RuntimeUiTheme.TextSecondary, FontStyle.Normal);

            var binding = root.AddComponent<RuntimeUiInfoCardPrefab>();
            binding.rectTransform = rootRect;
            binding.background = root.GetComponent<Image>();
            binding.titleText = title;
            binding.valueText = value;
            binding.detailText = detail;
            binding.layoutElement = layout;
            return root;
        }

        private static GameObject CreateListPanelPrefab()
        {
            var root = CreatePanelPrefab();
            root.name = "UI_ListPanel";
            Object.DestroyImmediate(root.GetComponent<RuntimeUiPanelPrefab>());
            var rootRect = root.GetComponent<RectTransform>();
            var layout = root.GetComponent<LayoutElement>();
            layout.minHeight = 88f;

            var title = AddText(rootRect, "Title", string.Empty, 16, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            title.gameObject.AddComponent<LayoutElement>().minHeight = 20f;
            var content = CreateVerticalGroup("Content", rootRect);
            content.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(0, 0, 0, 0);
            content.gameObject.AddComponent<LayoutElement>().minHeight = 28f;

            var binding = root.AddComponent<RuntimeUiListPanelPrefab>();
            binding.rectTransform = rootRect;
            binding.background = root.GetComponent<Image>();
            binding.titleText = title;
            binding.contentRoot = content;
            binding.layoutElement = layout;
            return root;
        }

        private static GameObject CreateTimelineRowPrefab()
        {
            var root = CreatePanelPrefab();
            root.name = "UI_TimelineRow";
            Object.DestroyImmediate(root.GetComponent<RuntimeUiPanelPrefab>());
            var rootRect = root.GetComponent<RectTransform>();
            var layout = root.GetComponent<LayoutElement>();
            layout.minHeight = 28f;

            var label = AddText(rootRect, "Label", string.Empty, 13, RuntimeUiTheme.TextSecondary, FontStyle.Normal);
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Overflow;

            var binding = root.AddComponent<RuntimeUiTimelineRowPrefab>();
            binding.rectTransform = rootRect;
            binding.background = root.GetComponent<Image>();
            binding.labelText = label;
            binding.layoutElement = layout;
            return root;
        }

        private static GameObject CreateStatBarPrefab()
        {
            var root = CreateHorizontalGroup("UI_StatBar");
            var group = root.GetComponent<HorizontalLayoutGroup>();
            group.padding = new RectOffset(0, 0, 0, 0);
            group.spacing = 6f;
            var layout = root.gameObject.AddComponent<LayoutElement>();
            layout.minHeight = 18f;

            var name = AddText(root, "Name", string.Empty, 13, RuntimeUiTheme.TextSecondary, FontStyle.Bold);
            name.alignment = TextAnchor.MiddleLeft;
            var nameLayout = name.gameObject.AddComponent<LayoutElement>();
            nameLayout.minWidth = 42f;
            nameLayout.flexibleWidth = 0f;

            var frame = CreateRect("Frame", root);
            var frameImage = AddImage(frame, RuntimeUiTheme.SurfaceInset);
            var frameLayout = frame.gameObject.AddComponent<LayoutElement>();
            frameLayout.minHeight = 12f;
            frameLayout.flexibleWidth = 1f;
            var fill = CreateRect("Fill", frame, Vector2.zero, Vector2.one, new Vector2(2f, 2f), new Vector2(-2f, -2f));
            var fillImage = AddImage(fill, RuntimeUiTheme.AccentGreen);

            var value = AddText(root, "Value", string.Empty, 13, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            value.alignment = TextAnchor.MiddleRight;
            var valueLayout = value.gameObject.AddComponent<LayoutElement>();
            valueLayout.minWidth = 34f;
            valueLayout.flexibleWidth = 0f;

            var binding = root.gameObject.AddComponent<RuntimeUiStatBarPrefab>();
            binding.rectTransform = root;
            binding.nameText = name;
            binding.frameImage = frameImage;
            binding.fillImage = fillImage;
            binding.valueText = value;
            binding.layoutElement = layout;
            binding.nameLayout = nameLayout;
            binding.frameLayout = frameLayout;
            binding.valueLayout = valueLayout;
            return root.gameObject;
        }

        private static GameObject CreateBattlefieldMapPrefab()
        {
            var root = CreateRect("UI_BattlefieldMap");
            var background = AddImage(root, RuntimeUiTheme.WithAlpha(Color.white, 0.92f));
            ApplyGraphicTreatment(background, RuntimeUiTheme.WithAlpha(RuntimeUiTheme.AccentCyan, 0.42f));
            background.raycastTarget = false;
            var layout = root.gameObject.AddComponent<LayoutElement>();
            layout.minHeight = 190f;
            layout.flexibleWidth = 1f;
            var overlayRoot = CreateRect("Overlay", root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            var binding = root.gameObject.AddComponent<RuntimeUiBattlefieldMapPrefab>();
            binding.rectTransform = root;
            binding.background = background;
            binding.overlayRoot = overlayRoot;
            binding.layoutElement = layout;
            return root.gameObject;
        }

        private static GameObject CreateBattlefieldMapBackdropPrefab()
        {
            var root = CreateRect("UI_BattlefieldMap_Backdrop");
            var background = AddImage(root, Color.clear);
            background.raycastTarget = false;

            AddBackdropRect(root, "StaticMapGridA", new Vector2(0f, 0.33f), new Vector2(1f, 0.33f), new Vector2(8f, 0f), new Vector2(-8f, 2f), new Color(0.25f, 0.35f, 0.38f, 0.35f));
            AddBackdropRect(root, "StaticMapGridB", new Vector2(0f, 0.66f), new Vector2(1f, 0.66f), new Vector2(8f, 0f), new Vector2(-8f, 2f), new Color(0.25f, 0.35f, 0.38f, 0.35f));
            AddBackdropRect(root, "StaticMapGridC", new Vector2(0.33f, 0f), new Vector2(0.33f, 1f), new Vector2(0f, 8f), new Vector2(2f, -8f), new Color(0.25f, 0.35f, 0.38f, 0.35f));
            AddBackdropRect(root, "StaticMapGridD", new Vector2(0.66f, 0f), new Vector2(0.66f, 1f), new Vector2(0f, 8f), new Vector2(2f, -8f), new Color(0.25f, 0.35f, 0.38f, 0.35f));

            var binding = root.gameObject.AddComponent<RuntimeUiBattlefieldMapBackdropPrefab>();
            binding.rectTransform = root;
            binding.background = background;
            return root.gameObject;
        }

        private static GameObject CreateMapOverlayPrefab()
        {
            var root = CreateRect("UI_MapOverlay");
            var image = AddImage(root, Color.white);
            image.raycastTarget = false;

            var binding = root.gameObject.AddComponent<RuntimeUiMapOverlayPrefab>();
            binding.rectTransform = root;
            binding.background = image;
            return root.gameObject;
        }

        private static GameObject CreateMapMarkerPrefab()
        {
            var root = CreateRect("UI_MapMarker");
            var image = AddImage(root, RuntimeUiTheme.WithAlpha(RuntimeUiTheme.SurfaceStrong, 0.70f));
            image.raycastTarget = false;
            var label = AddText(root, "Label", string.Empty, 12, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            label.alignment = TextAnchor.MiddleCenter;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Truncate;

            var binding = root.gameObject.AddComponent<RuntimeUiMapMarkerPrefab>();
            binding.rectTransform = root;
            binding.background = image;
            binding.labelText = label;
            return root.gameObject;
        }

        private static GameObject CreateRealtimeMemberMarkerPrefab()
        {
            var root = CreateRect("UI_RealtimeMemberMarker");
            var dot = CreateRect("Dot", root);
            var dotImage = AddImage(dot, Color.white);
            dotImage.raycastTarget = false;
            var ping = CreateRect("Ping", root);
            var pingImage = AddImage(ping, RuntimeUiTheme.WithAlpha(Color.white, 0.18f));
            pingImage.raycastTarget = false;
            var card = CreateRect("Card", root);
            var cardImage = AddImage(card, RuntimeUiTheme.WithAlpha(RuntimeUiTheme.AccentCyan, 0.82f));
            cardImage.raycastTarget = false;
            var name = AddText(card, "Name", string.Empty, 9, Color.white, FontStyle.Bold);
            name.alignment = TextAnchor.MiddleCenter;
            name.horizontalOverflow = HorizontalWrapMode.Overflow;
            name.verticalOverflow = VerticalWrapMode.Truncate;

            var binding = root.gameObject.AddComponent<RuntimeUiRealtimeMemberMarkerPrefab>();
            binding.rectTransform = root;
            binding.dotRect = dot;
            binding.dotImage = dotImage;
            binding.pingRect = ping;
            binding.pingImage = pingImage;
            binding.cardRect = card;
            binding.cardImage = cardImage;
            binding.nameText = name;
            return root.gameObject;
        }

        private static GameObject CreateSharePosterTextPrefab()
        {
            var root = CreateRect("UI_SharePosterText");
            var label = AddText(root, "Label", string.Empty, 12, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = 7;
            label.resizeTextMaxSize = 16;
            var layout = root.gameObject.AddComponent<LayoutElement>();
            layout.ignoreLayout = true;
            var shadow = label.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.55f);
            shadow.effectDistance = new Vector2(1f, -1f);

            var binding = root.gameObject.AddComponent<RuntimeUiSharePosterTextPrefab>();
            binding.rectTransform = root;
            binding.labelText = label;
            binding.layoutElement = layout;
            binding.shadow = shadow;
            return root.gameObject;
        }

        private static GameObject CreateSharePosterTimelinePrefab()
        {
            var root = CreateRect("UI_SharePosterTimeline");
            var image = AddImage(root, new Color(0.02f, 0.05f, 0.08f, 0.30f));
            image.raycastTarget = false;
            var outline = root.gameObject.AddComponent<Outline>();
            outline.effectColor = RuntimeUiTheme.WithAlpha(RuntimeUiTheme.AccentCyan, 0.16f);
            outline.effectDistance = new Vector2(1f, -1f);
            var layout = root.gameObject.AddComponent<LayoutElement>();
            layout.ignoreLayout = true;

            var phase = AddText(root, "Phase", string.Empty, 11, RuntimeUiTheme.AccentCyan, FontStyle.Bold);
            phase.alignment = TextAnchor.MiddleCenter;
            phase.rectTransform.anchorMin = new Vector2(0.03f, 0.12f);
            phase.rectTransform.anchorMax = new Vector2(0.22f, 0.88f);
            phase.rectTransform.offsetMin = Vector2.zero;
            phase.rectTransform.offsetMax = Vector2.zero;
            var copy = AddText(root, "Copy", string.Empty, 11, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            copy.alignment = TextAnchor.MiddleLeft;
            copy.rectTransform.anchorMin = new Vector2(0.25f, 0.12f);
            copy.rectTransform.anchorMax = new Vector2(0.97f, 0.88f);
            copy.rectTransform.offsetMin = Vector2.zero;
            copy.rectTransform.offsetMax = Vector2.zero;

            var binding = root.gameObject.AddComponent<RuntimeUiSharePosterTimelinePrefab>();
            binding.rectTransform = root;
            binding.background = image;
            binding.outline = outline;
            binding.phaseText = phase;
            binding.copyText = copy;
            binding.layoutElement = layout;
            return root.gameObject;
        }

        private static GameObject CreateSharePosterCalloutPrefab()
        {
            var root = CreateRect("UI_SharePosterCallout");
            var image = AddImage(root, new Color(0.02f, 0.05f, 0.08f, 0.34f));
            image.raycastTarget = false;
            var outline = root.gameObject.AddComponent<Outline>();
            outline.effectColor = RuntimeUiTheme.WithAlpha(RuntimeUiTheme.AccentCyan, 0.16f);
            outline.effectDistance = new Vector2(1f, -1f);
            var layout = root.gameObject.AddComponent<LayoutElement>();
            layout.ignoreLayout = true;

            var body = AddText(root, "Body", string.Empty, 11, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            body.alignment = TextAnchor.MiddleLeft;
            body.horizontalOverflow = HorizontalWrapMode.Wrap;
            body.verticalOverflow = VerticalWrapMode.Truncate;
            body.rectTransform.anchorMin = new Vector2(0.04f, 0.08f);
            body.rectTransform.anchorMax = new Vector2(0.96f, 0.92f);
            body.rectTransform.offsetMin = Vector2.zero;
            body.rectTransform.offsetMax = Vector2.zero;

            var binding = root.gameObject.AddComponent<RuntimeUiSharePosterCalloutPrefab>();
            binding.rectTransform = root;
            binding.background = image;
            binding.outline = outline;
            binding.bodyText = body;
            binding.layoutElement = layout;
            return root.gameObject;
        }
    }
}

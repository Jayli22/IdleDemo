using IdleDemo.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.EditorTools
{
    public static partial class IdleDemoUiPrefabBuilder
    {
        private static GameObject CreateSharePosterTemplatePrefab()
        {
            var root = CreateRect("UI_ShareCard_Poster_V3");
            var background = AddImage(root, RuntimeUiTheme.AppBackground);
            ApplyGraphicTreatment(background, RuntimeUiTheme.GoldStroke);
            var layout = root.gameObject.AddComponent<LayoutElement>();
            layout.minWidth = 286f;
            layout.minHeight = 380f;
            layout.flexibleWidth = 0f;
            layout.flexibleHeight = 0f;

            var shade = CreateRect("Shade", root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var shadeImage = AddImage(shade, new Color(0f, 0f, 0f, 0.48f));
            shadeImage.raycastTarget = false;

            var ambientRoot = CreateRect("AmbientRoot", root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var accentDecorations = new[]
            {
                CreatePosterDecoration(ambientRoot, "FrameTop", new Vector2(0.04f, 0.955f), new Vector2(0.96f, 0.963f), RuntimeUiTheme.AccentCyan, 0f),
                CreatePosterDecoration(ambientRoot, "FrameBottom", new Vector2(0.04f, 0.035f), new Vector2(0.96f, 0.043f), RuntimeUiTheme.AccentCyan, 0f),
                CreatePosterDecoration(ambientRoot, "CornerA", new Vector2(0.05f, 0.84f), new Vector2(0.25f, 0.855f), RuntimeUiTheme.AccentCyan, -14f),
                CreatePosterDecoration(ambientRoot, "CornerB", new Vector2(0.75f, 0.14f), new Vector2(0.95f, 0.155f), RuntimeUiTheme.AccentCyan, -14f),
                CreatePosterDecoration(ambientRoot, "FocusBand", new Vector2(0.03f, 0.68f), new Vector2(0.97f, 0.82f), RuntimeUiTheme.AccentCyan, -8f)
            };
            var secondaryDecorations = new[]
            {
                CreatePosterDecoration(ambientRoot, "GridH0", new Vector2(0.06f, 0.20f), new Vector2(0.94f, 0.204f), RuntimeUiTheme.AccentGreen, -8f),
                CreatePosterDecoration(ambientRoot, "GridH1", new Vector2(0.06f, 0.36f), new Vector2(0.94f, 0.364f), RuntimeUiTheme.AccentGreen, -8f),
                CreatePosterDecoration(ambientRoot, "GridH2", new Vector2(0.06f, 0.52f), new Vector2(0.94f, 0.524f), RuntimeUiTheme.AccentGreen, -8f),
                CreatePosterDecoration(ambientRoot, "GridV0", new Vector2(0.18f, 0.08f), new Vector2(0.184f, 0.92f), RuntimeUiTheme.AccentGreen, 0f),
                CreatePosterDecoration(ambientRoot, "GridV1", new Vector2(0.50f, 0.08f), new Vector2(0.504f, 0.92f), RuntimeUiTheme.AccentGreen, 0f),
                CreatePosterDecoration(ambientRoot, "GridV2", new Vector2(0.82f, 0.08f), new Vector2(0.824f, 0.92f), RuntimeUiTheme.AccentGreen, 0f)
            };

            var contentRoot = CreateRect("ContentRoot", root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var binding = root.gameObject.AddComponent<RuntimeUiSharePosterTemplatePrefab>();
            binding.rectTransform = root;
            binding.background = background;
            binding.shade = shade;
            binding.ambientRoot = ambientRoot;
            binding.accentDecorations = accentDecorations;
            binding.secondaryDecorations = secondaryDecorations;
            binding.contentRoot = contentRoot;
            binding.rootLayout = layout;
            return root.gameObject;
        }

        private static Image CreatePosterDecoration(RectTransform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Color color, float rotation)
        {
            var rect = CreateRect(name, parent, anchorMin, anchorMax, Vector2.zero, Vector2.zero);
            rect.localRotation = Quaternion.Euler(0f, 0f, rotation);
            var image = AddImage(rect, RuntimeUiTheme.WithAlpha(color, 0.18f));
            image.raycastTarget = false;
            return image;
        }

        private static GameObject CreateShareActionPanelPrefab()
        {
            var root = CreatePanelPrefab();
            root.name = "UI_ShareActionPanel";
            Object.DestroyImmediate(root.GetComponent<RuntimeUiPanelPrefab>());
            var rootRect = root.GetComponent<RectTransform>();
            var layout = root.GetComponent<LayoutElement>();
            layout.minHeight = RuntimeUiTheme.ShareActionPanelHeight;
            ConfigureCompactPanel(rootRect);

            var title = AddText(rootRect, "Title", string.Empty, 18, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            title.gameObject.AddComponent<LayoutElement>().minHeight = 24f;
            var actionRoot = CreateVerticalGroup("Actions", rootRect);
            ConfigureActionRoot(actionRoot, RuntimeUiTheme.ButtonHeight);

            var binding = root.AddComponent<RuntimeUiShareActionPanelPrefab>();
            binding.rectTransform = rootRect;
            binding.background = root.GetComponent<Image>();
            binding.titleText = title;
            binding.actionRoot = actionRoot;
            binding.layoutElement = layout;
            return root;
        }

        private static GameObject CreateDebugMenuPrefab()
        {
            var root = CreatePanelPrefab();
            root.name = "UI_DebugMenu";
            Object.DestroyImmediate(root.GetComponent<RuntimeUiPanelPrefab>());
            var rootRect = root.GetComponent<RectTransform>();
            var layout = root.GetComponent<LayoutElement>();
            layout.minHeight = 308f;
            ConfigureCompactPanel(rootRect);

            var title = AddText(rootRect, "Title", string.Empty, 18, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            title.gameObject.AddComponent<LayoutElement>().minHeight = 24f;
            var actionRoot = CreateVerticalGroup("Actions", rootRect);
            ConfigureActionRoot(actionRoot, 260f);

            var binding = root.AddComponent<RuntimeUiDebugMenuPrefab>();
            binding.rectTransform = rootRect;
            binding.background = root.GetComponent<Image>();
            binding.titleText = title;
            binding.actionRoot = actionRoot;
            binding.layoutElement = layout;
            return root;
        }

        private static GameObject CreateHomeTeamStatusPanelPrefab()
        {
            var root = CreatePanelPrefab();
            root.name = "UI_HomeTeamStatusPanel";
            Object.DestroyImmediate(root.GetComponent<RuntimeUiPanelPrefab>());
            var rootRect = root.GetComponent<RectTransform>();
            var layout = root.GetComponent<LayoutElement>();
            layout.minHeight = RuntimeUiTheme.HomeTeamStatusPanelHeight;
            ConfigureCompactPanel(rootRect);

            var title = AddText(rootRect, "Title", string.Empty, 20, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            title.gameObject.AddComponent<LayoutElement>().minHeight = 26f;
            var teamRoot = CreateVerticalGroup("TeamRoot", rootRect);
            ConfigureActionRoot(teamRoot, RuntimeUiTheme.TeamCardHeight);

            var binding = root.AddComponent<RuntimeUiHomeTeamStatusPanelPrefab>();
            binding.rectTransform = rootRect;
            binding.background = root.GetComponent<Image>();
            binding.titleText = title;
            binding.teamRoot = teamRoot;
            binding.layoutElement = layout;
            return root;
        }

        private static GameObject CreateHomePrimaryActionPanelPrefab()
        {
            var root = CreatePanelPrefab();
            root.name = "UI_HomePrimaryActionPanel";
            Object.DestroyImmediate(root.GetComponent<RuntimeUiPanelPrefab>());
            var rootRect = root.GetComponent<RectTransform>();
            var layout = root.GetComponent<LayoutElement>();
            layout.minHeight = RuntimeUiTheme.HomePrimaryActionPanelHeight;
            ConfigureCompactPanel(rootRect);

            var title = AddText(rootRect, "Title", string.Empty, 18, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            title.gameObject.AddComponent<LayoutElement>().minHeight = 24f;
            var actionRoot = CreateVerticalGroup("Actions", rootRect);
            ConfigureActionRoot(actionRoot, RuntimeUiTheme.ButtonHeight);

            var binding = root.AddComponent<RuntimeUiHomePrimaryActionPanelPrefab>();
            binding.rectTransform = rootRect;
            binding.background = root.GetComponent<Image>();
            binding.titleText = title;
            binding.actionRoot = actionRoot;
            binding.layoutElement = layout;
            return root;
        }

        private static GameObject CreateRecruitResourcePanelPrefab()
        {
            var root = CreatePanelPrefab();
            root.name = "UI_RecruitResourcePanel";
            Object.DestroyImmediate(root.GetComponent<RuntimeUiPanelPrefab>());
            var rootRect = root.GetComponent<RectTransform>();
            var layout = root.GetComponent<LayoutElement>();
            layout.minHeight = RuntimeUiTheme.RecruitResourcePanelHeight;
            ConfigureCompactPanel(rootRect);

            var summary = AddText(rootRect, "Summary", string.Empty, 16, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            summary.gameObject.AddComponent<LayoutElement>().minHeight = 24f;
            var actionRoot = CreateVerticalGroup("Actions", rootRect);
            ConfigureActionRoot(actionRoot, RuntimeUiTheme.ButtonHeight);

            var binding = root.AddComponent<RuntimeUiRecruitResourcePanelPrefab>();
            binding.rectTransform = rootRect;
            binding.background = root.GetComponent<Image>();
            binding.summaryText = summary;
            binding.actionRoot = actionRoot;
            binding.layoutElement = layout;
            return root;
        }

        private static GameObject CreateMatchLineupPanelPrefab()
        {
            var root = CreatePanelPrefab();
            root.name = "UI_MatchLineupPanel";
            Object.DestroyImmediate(root.GetComponent<RuntimeUiPanelPrefab>());
            var rootRect = root.GetComponent<RectTransform>();
            var layout = root.GetComponent<LayoutElement>();
            layout.minHeight = RuntimeUiTheme.MatchLineupPanelHeight;
            ConfigureCompactPanel(rootRect);

            var title = AddText(rootRect, "Title", string.Empty, 18, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            title.gameObject.AddComponent<LayoutElement>().minHeight = 24f;
            var slotRoot = CreateHorizontalGroup("SlotRoot", rootRect);
            var slotGroup = slotRoot.GetComponent<HorizontalLayoutGroup>();
            slotGroup.padding = new RectOffset(0, 0, 0, 0);
            slotGroup.spacing = 8f;
            slotRoot.gameObject.AddComponent<LayoutElement>().minHeight = RuntimeUiTheme.RoleSlotHeight;
            var actionRoot = CreateVerticalGroup("Actions", rootRect);
            ConfigureActionRoot(actionRoot, RuntimeUiTheme.ButtonHeight);

            var binding = root.AddComponent<RuntimeUiMatchLineupPanelPrefab>();
            binding.rectTransform = rootRect;
            binding.background = root.GetComponent<Image>();
            binding.titleText = title;
            binding.slotRoot = slotRoot;
            binding.actionRoot = actionRoot;
            binding.layoutElement = layout;
            return root;
        }

        private static GameObject CreateReportPlaybackControlsPrefab()
        {
            var root = CreatePanelPrefab();
            root.name = "UI_ReportPlaybackControls";
            Object.DestroyImmediate(root.GetComponent<RuntimeUiPanelPrefab>());
            var rootRect = root.GetComponent<RectTransform>();
            var layout = root.GetComponent<LayoutElement>();
            layout.minHeight = RuntimeUiTheme.ReportPlaybackControlsHeight;
            ConfigureCompactPanel(rootRect);
            var actionRoot = CreateVerticalGroup("Actions", rootRect);
            ConfigureActionRoot(actionRoot, RuntimeUiTheme.ButtonHeight);

            var binding = root.AddComponent<RuntimeUiReportPlaybackControlsPrefab>();
            binding.rectTransform = rootRect;
            binding.background = root.GetComponent<Image>();
            binding.actionRoot = actionRoot;
            binding.layoutElement = layout;
            return root;
        }

        private static GameObject CreateShowcasePagePrefab()
        {
            return CreatePagePrefab(
                "UI_Page_Showcase",
                "分享摘要",
                "荣誉墙 / 阵容 / 最近卡面",
                "分享操作",
                "开发阶段保留完整入口",
                string.Empty,
                string.Empty,
                250f,
                740f,
                1f,
                420f,
                0.58f,
                false,
                0f);
        }

        private static void ConfigureCompactPanel(RectTransform root)
        {
            var group = root.GetComponent<VerticalLayoutGroup>();
            group.padding = new RectOffset(8, 8, 8, 8);
            group.spacing = 6f;
            group.childForceExpandHeight = false;
        }

        private static void ConfigureActionRoot(RectTransform root, float minHeight)
        {
            var group = root.GetComponent<VerticalLayoutGroup>();
            group.padding = new RectOffset(0, 0, 0, 0);
            group.spacing = 6f;
            var layout = root.gameObject.AddComponent<LayoutElement>();
            layout.minHeight = minHeight;
            layout.preferredHeight = minHeight;
            layout.flexibleHeight = 0f;
        }
    }
}

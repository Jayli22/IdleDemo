using IdleDemo.UI;
using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.EditorTools
{
    public static partial class IdleDemoUiPrefabBuilder
    {
        private static GameObject CreateHomePagePrefab()
        {
            return CreatePagePrefab(
                "UI_Page_Home",
                "基地全景",
                "4 个工位 / 4 名首发",
                "下一步",
                "只保留一个明确主行动",
                string.Empty,
                string.Empty,
                300f,
                720f,
                1f,
                380f,
                0.48f,
                false,
                0f);
        }

        private static GameObject CreateRecruitPagePrefab()
        {
            return CreatePagePrefab(
                "UI_Page_Recruit",
                "招募资源",
                "试训券 / 资金 / 数据点",
                "候选名单",
                "刷新后保留候选动态卡",
                string.Empty,
                string.Empty,
                260f,
                360f,
                0.42f,
                760f,
                1f,
                false,
                0f);
        }

        private static GameObject CreatePlayersPagePrefab()
        {
            return CreatePagePrefab(
                "UI_Page_Players",
                "当前培养对象",
                "定位 / 推荐训练 / 执行",
                "选手卡库",
                "默认只看核心成长",
                string.Empty,
                string.Empty,
                400f,
                390f,
                0.52f,
                680f,
                1f,
                false,
                0f);
        }

        private static GameObject CreateTeamsPagePrefab()
        {
            return CreatePagePrefab(
                "UI_Page_Teams",
                "队伍槽位",
                "评级决定可管理队伍数",
                "编成工作台",
                "首发四人 / 候选池 / 最近动态",
                string.Empty,
                string.Empty,
                430f,
                360f,
                0.44f,
                760f,
                1f,
                false,
                0f);
        }

        private static GameObject CreateTrainingPagePrefab()
        {
            return CreatePagePrefab(
                "UI_Page_Training",
                "训练对象",
                "先确认人，再选设施",
                "设施矩阵",
                "按战报短板选择成长方向",
                "可切换选手",
                "点击卡片后左侧训练对象更新",
                360f,
                390f,
                0.48f,
                720f,
                1f,
                true,
                300f);
        }

        private static GameObject CreateMatchPagePrefab()
        {
            return CreatePagePrefab(
                "UI_Page_Match",
                "赛前作战台",
                "对手情报 / 战术方案 / 定位槽",
                "参赛队伍",
                "选择队伍后确认参赛",
                string.Empty,
                string.Empty,
                388f,
                760f,
                1f,
                360f,
                0.46f,
                false,
                0f);
        }

        private static GameObject CreatePagePrefab(
            string prefabName,
            string primaryTitle,
            string primarySubtitle,
            string secondaryTitle,
            string secondarySubtitle,
            string tertiaryTitle,
            string tertiarySubtitle,
            float workbenchMinHeight,
            float primaryMinWidth,
            float primaryFlexibleWidth,
            float secondaryMinWidth,
            float secondaryFlexibleWidth,
            bool showTertiary,
            float tertiaryMinHeight)
        {
            var root = CreateVerticalGroup(prefabName);
            var rootGroup = root.GetComponent<VerticalLayoutGroup>();
            rootGroup.padding = new RectOffset(0, 0, 0, 0);
            rootGroup.spacing = RuntimeUiTheme.PageSpacing;
            var background = AddImage(root, RuntimeUiTheme.WithAlpha(RuntimeUiTheme.SurfaceSoft, 0.20f));
            ApplyGraphicTreatment(background, RuntimeUiTheme.WithAlpha(RuntimeUiTheme.Stroke, 0.34f));
            var rootLayout = root.gameObject.AddComponent<LayoutElement>();
            rootLayout.minHeight = RuntimeUiTheme.HeroHeight + workbenchMinHeight + (showTertiary ? tertiaryMinHeight + RuntimeUiTheme.PageSpacing : 0f) + RuntimeUiTheme.PageSpacing;
            rootLayout.flexibleWidth = 1f;

            var hero = CreatePageHero(root, out var heroBackground, out var heroShade, out var heroLayout, out var eyebrowText, out var titleText, out var bodyText, out var calloutText);

            var workbench = CreateHorizontalGroup("Workbench", root);
            var workbenchGroup = workbench.GetComponent<HorizontalLayoutGroup>();
            workbenchGroup.padding = new RectOffset(0, 0, 0, 0);
            workbenchGroup.spacing = RuntimeUiTheme.PageSpacing;
            var workbenchLayout = workbench.gameObject.AddComponent<LayoutElement>();
            workbenchLayout.minHeight = workbenchMinHeight;
            workbenchLayout.flexibleWidth = 1f;

            var primarySection = CreatePageSection(
                "PrimarySection",
                workbench,
                primaryTitle,
                primarySubtitle,
                primaryMinWidth,
                primaryFlexibleWidth,
                workbenchMinHeight,
                true,
                out var primaryRoot,
                out var primaryTitleText,
                out var primarySubtitleText);
            var secondarySection = CreatePageSection(
                "SecondarySection",
                workbench,
                secondaryTitle,
                secondarySubtitle,
                secondaryMinWidth,
                secondaryFlexibleWidth,
                workbenchMinHeight,
                true,
                out var secondaryRoot,
                out var secondaryTitleText,
                out var secondarySubtitleText);
            var tertiarySection = CreatePageSection(
                "TertiarySection",
                root,
                tertiaryTitle,
                tertiarySubtitle,
                0f,
                1f,
                showTertiary ? tertiaryMinHeight : 0f,
                showTertiary,
                out var tertiaryRoot,
                out var tertiaryTitleText,
                out var tertiarySubtitleText);

            var binding = root.gameObject.AddComponent<RuntimeUiPagePrefab>();
            binding.rectTransform = root;
            binding.background = background;
            binding.layoutElement = rootLayout;
            binding.heroRoot = hero;
            binding.heroBackgroundImage = heroBackground;
            binding.heroShadeImage = heroShade;
            binding.heroLayoutElement = heroLayout;
            binding.heroEyebrowText = eyebrowText;
            binding.heroTitleText = titleText;
            binding.heroBodyText = bodyText;
            binding.heroCalloutText = calloutText;
            binding.primarySectionRoot = primarySection;
            binding.primaryTitleText = primaryTitleText;
            binding.primarySubtitleText = primarySubtitleText;
            binding.primaryRoot = primaryRoot;
            binding.secondarySectionRoot = secondarySection;
            binding.secondaryTitleText = secondaryTitleText;
            binding.secondarySubtitleText = secondarySubtitleText;
            binding.secondaryRoot = secondaryRoot;
            binding.tertiarySectionRoot = tertiarySection;
            binding.tertiaryTitleText = tertiaryTitleText;
            binding.tertiarySubtitleText = tertiarySubtitleText;
            binding.tertiaryRoot = tertiaryRoot;
            return root.gameObject;
        }

        private static RectTransform CreatePageHero(
            Transform parent,
            out Image background,
            out Image shade,
            out LayoutElement layout,
            out Text eyebrowText,
            out Text titleText,
            out Text bodyText,
            out Text calloutText)
        {
            var hero = CreateRect("Hero", parent);
            background = AddImage(hero, RuntimeUiTheme.SurfaceStrong);
            ApplyGraphicTreatment(background, RuntimeUiTheme.GoldStroke);
            layout = hero.gameObject.AddComponent<LayoutElement>();
            layout.minHeight = RuntimeUiTheme.HeroHeight;
            layout.preferredHeight = RuntimeUiTheme.HeroHeight;
            layout.flexibleHeight = 0f;
            layout.flexibleWidth = 1f;

            var shadeRect = CreateRect("HeroShade", hero, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            shade = AddImage(shadeRect, RuntimeUiTheme.WithAlpha(RuntimeUiTheme.AppBackground, 0.36f));
            shade.raycastTarget = false;

            eyebrowText = AddText(hero, "HeroEyebrow", string.Empty, 13, RuntimeUiTheme.AccentCyan, FontStyle.Bold);
            ConfigureHeroText(eyebrowText, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(14f, -9f), new Vector2(360f, 18f), TextAnchor.MiddleLeft);
            titleText = AddText(hero, "HeroTitle", string.Empty, 24, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            ConfigureHeroText(titleText, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(14f, -31f), new Vector2(520f, 30f), TextAnchor.MiddleLeft);
            bodyText = AddText(hero, "HeroBody", string.Empty, 14, RuntimeUiTheme.TextSecondary, FontStyle.Bold);
            ConfigureHeroText(bodyText, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(14f, -65f), new Vector2(760f, 36f), TextAnchor.UpperLeft);
            calloutText = AddText(hero, "HeroCallout", string.Empty, 14, RuntimeUiTheme.AccentGold, FontStyle.Bold);
            ConfigureHeroText(calloutText, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-14f, -62f), new Vector2(330f, 28f), TextAnchor.UpperRight);
            return hero;
        }

        private static RectTransform CreatePageSection(
            string name,
            Transform parent,
            string title,
            string subtitle,
            float minWidth,
            float flexibleWidth,
            float minHeight,
            bool active,
            out RectTransform contentRoot,
            out Text titleText,
            out Text subtitleText)
        {
            var section = CreateVerticalGroup(name, parent);
            var sectionGroup = section.GetComponent<VerticalLayoutGroup>();
            sectionGroup.padding = new RectOffset(0, 0, 0, 0);
            sectionGroup.spacing = RuntimeUiTheme.CompactSpacing;
            var sectionLayout = section.gameObject.AddComponent<LayoutElement>();
            sectionLayout.minWidth = minWidth;
            sectionLayout.minHeight = minHeight;
            sectionLayout.flexibleWidth = flexibleWidth;

            var header = CreateHorizontalGroup("Header", section);
            var headerGroup = header.GetComponent<HorizontalLayoutGroup>();
            headerGroup.padding = new RectOffset(0, 0, 0, 0);
            headerGroup.spacing = 6f;
            headerGroup.childForceExpandHeight = false;
            var headerLayout = header.gameObject.AddComponent<LayoutElement>();
            headerLayout.minHeight = 38f;
            headerLayout.flexibleWidth = 1f;

            titleText = AddText(header, "Title", title, 20, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            titleText.alignment = TextAnchor.MiddleLeft;
            titleText.gameObject.AddComponent<LayoutElement>().minWidth = 210f;
            subtitleText = AddText(header, "Subtitle", subtitle, 13, RuntimeUiTheme.TextSecondary, FontStyle.Bold);
            subtitleText.alignment = TextAnchor.MiddleRight;
            var subtitleLayout = subtitleText.gameObject.AddComponent<LayoutElement>();
            subtitleLayout.minWidth = 150f;
            subtitleLayout.flexibleWidth = 1f;

            contentRoot = CreateVerticalGroup("Content", section);
            var contentGroup = contentRoot.GetComponent<VerticalLayoutGroup>();
            contentGroup.padding = new RectOffset(0, 0, 0, 0);
            contentGroup.spacing = RuntimeUiTheme.PageSpacing;
            var contentLayout = contentRoot.gameObject.AddComponent<LayoutElement>();
            contentLayout.minHeight = Mathf.Max(0f, minHeight - 44f);
            contentLayout.flexibleWidth = 1f;
            contentLayout.flexibleHeight = 1f;

            section.gameObject.SetActive(active);
            return section;
        }

        private static void ConfigureHeroText(Text text, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, Vector2 size, TextAnchor alignment)
        {
            text.alignment = alignment;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            var rect = text.rectTransform;
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = new Vector2(anchorMax.x, 1f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;
        }

        private static GameObject CreateMatchConfigPanelPrefab()
        {
            var root = CreatePanelPrefab();
            root.name = "UI_MatchConfigPanel";
            var panelBinding = root.GetComponent<RuntimeUiPanelPrefab>();
            Object.DestroyImmediate(panelBinding);
            var rootRect = root.GetComponent<RectTransform>();
            var rootLayout = root.GetComponent<LayoutElement>();
            rootLayout.minHeight = RuntimeUiTheme.MatchConfigPanelHeight;

            var title = AddText(rootRect, "Title", string.Empty, 20, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            title.gameObject.AddComponent<LayoutElement>().minHeight = 24f;
            var contentRoot = CreateVerticalGroup("Content", rootRect);
            contentRoot.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(0, 0, 0, 0);
            contentRoot.gameObject.AddComponent<LayoutElement>().minHeight = 70f;
            var actionRoot = CreateVerticalGroup("Actions", rootRect);
            actionRoot.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(0, 0, 0, 0);
            actionRoot.gameObject.AddComponent<LayoutElement>().minHeight = 64f;

            var binding = root.AddComponent<RuntimeUiMatchConfigPanelPrefab>();
            binding.rectTransform = rootRect;
            binding.background = root.GetComponent<Image>();
            binding.titleText = title;
            binding.contentRoot = contentRoot;
            binding.actionRoot = actionRoot;
            binding.layoutElement = rootLayout;
            return root;
        }

        private static GameObject CreateRoleSlotPrefab()
        {
            var root = CreatePanelPrefab();
            root.name = "UI_RoleSlot";
            var panelBinding = root.GetComponent<RuntimeUiPanelPrefab>();
            Object.DestroyImmediate(panelBinding);
            var rootRect = root.GetComponent<RectTransform>();
            var rootLayout = root.GetComponent<LayoutElement>();
            rootLayout.minHeight = RuntimeUiTheme.RoleSlotHeight;

            var portraitRoot = CreateRect("PortraitRoot", rootRect);
            portraitRoot.gameObject.AddComponent<LayoutElement>().minHeight = 58f;
            var roleText = AddText(rootRect, "RoleText", string.Empty, 13, RuntimeUiTheme.TextSecondary, FontStyle.Bold);
            roleText.alignment = TextAnchor.MiddleCenter;
            roleText.gameObject.AddComponent<LayoutElement>().minHeight = 18f;
            var actionRoot = CreateVerticalGroup("Actions", rootRect);
            actionRoot.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(0, 0, 0, 0);
            actionRoot.gameObject.AddComponent<LayoutElement>().minHeight = 60f;

            var binding = root.AddComponent<RuntimeUiRoleSlotPrefab>();
            binding.rectTransform = rootRect;
            binding.background = root.GetComponent<Image>();
            binding.portraitRoot = portraitRoot;
            binding.roleText = roleText;
            binding.actionRoot = actionRoot;
            binding.layoutElement = rootLayout;
            return root;
        }

        private static GameObject CreateRealtimeBattleMapPrefab()
        {
            var root = CreateRect("UI_RealtimeBattleMap");
            var background = AddImage(root, RuntimeUiTheme.WithAlpha(RuntimeUiTheme.SurfaceStrong, 0.88f));
            ApplyGraphicTreatment(background, RuntimeUiTheme.WithAlpha(RuntimeUiTheme.AccentCyan, 0.48f));
            background.raycastTarget = false;
            var layout = root.gameObject.AddComponent<LayoutElement>();
            layout.minHeight = 360f;
            layout.flexibleWidth = 1f;
            var overlayRoot = CreateRect("Overlay", root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            var binding = root.gameObject.AddComponent<RuntimeUiRealtimeBattleMapPrefab>();
            binding.rectTransform = root;
            binding.background = background;
            binding.overlayRoot = overlayRoot;
            binding.layoutElement = layout;
            return root.gameObject;
        }

        private static GameObject CreateRealtimeMapBackdropPrefab()
        {
            var root = CreateRect("UI_RealtimeMap_Backdrop");
            var background = AddImage(root, Color.clear);
            background.raycastTarget = false;

            AddRealtimeBackdropGrid(root);
            AddRealtimeBackdropIslands(root);
            AddRealtimeBackdropRoads(root);
            AddRealtimeBackdropLootAndZones(root);
            AddRealtimeBackdropFlightPath(root);

            var binding = root.gameObject.AddComponent<RuntimeUiRealtimeMapBackdropPrefab>();
            binding.rectTransform = root;
            binding.background = background;
            return root.gameObject;
        }

        private static void AddRealtimeBackdropGrid(RectTransform root)
        {
            var letters = new[] { "A", "B", "C", "D", "E", "F", "G", "H" };
            for (var i = 0; i <= 8; i++)
            {
                var x = i / 8f;
                AddBackdropRect(root, "StaticGridV", new Vector2(x, 0f), new Vector2(x, 1f), new Vector2(0f, 0f), new Vector2(1.2f, 0f), new Color(0.20f, 0.42f, 0.50f, 0.30f));
                if (i < letters.Length)
                {
                    AddBackdropLabel(root, "StaticGridLetter", new Vector2(x + 0.055f, 1f), new Vector2(-10f, -22f), new Vector2(10f, -6f), letters[i], 10, new Color(0.70f, 0.86f, 0.92f, 0.82f));
                }
            }

            for (var i = 0; i <= 6; i++)
            {
                var y = i / 6f;
                AddBackdropRect(root, "StaticGridH", new Vector2(0f, y), new Vector2(1f, y), new Vector2(0f, 0f), new Vector2(0f, 1.2f), new Color(0.20f, 0.42f, 0.50f, 0.30f));
            }
        }

        private static void AddRealtimeBackdropIslands(RectTransform root)
        {
            AddBackdropBlob(root, "StaticMainIsland", 0.50f, 0.54f, 560f, 350f, new Color(0.25f, 0.34f, 0.23f, 0.88f), -3f);
            AddBackdropBlob(root, "StaticNorthIsland", 0.48f, 0.86f, 210f, 92f, new Color(0.30f, 0.38f, 0.26f, 0.86f), 4f);
            AddBackdropBlob(root, "StaticWestIsland", 0.16f, 0.28f, 190f, 118f, new Color(0.24f, 0.33f, 0.24f, 0.86f), -8f);
            AddBackdropBlob(root, "StaticSentosaIsland", 0.73f, 0.20f, 220f, 122f, new Color(0.28f, 0.36f, 0.25f, 0.86f), 8f);
            AddBackdropBlob(root, "StaticEastCape", 0.82f, 0.52f, 178f, 155f, new Color(0.24f, 0.32f, 0.23f, 0.86f), 7f);
            AddBackdropBlob(root, "StaticCoastShade", 0.50f, 0.54f, 610f, 392f, new Color(0.82f, 0.78f, 0.57f, 0.14f), -3f);
        }

        private static void AddRealtimeBackdropRoads(RectTransform root)
        {
            AddBackdropLine(root, "StaticRoadNorth", 0.33f, 0.79f, 0.73f, 0.73f, new Color(0.72f, 0.70f, 0.58f, 0.55f), 3.0f);
            AddBackdropLine(root, "StaticRoadCenter", 0.31f, 0.45f, 0.70f, 0.51f, new Color(0.72f, 0.70f, 0.58f, 0.55f), 3.0f);
            AddBackdropLine(root, "StaticRoadSouth", 0.36f, 0.22f, 0.76f, 0.25f, new Color(0.72f, 0.70f, 0.58f, 0.55f), 3.0f);
            AddBackdropLine(root, "StaticBridgeWest", 0.24f, 0.32f, 0.33f, 0.40f, new Color(0.78f, 0.82f, 0.78f, 0.62f), 4.0f);
            AddBackdropLine(root, "StaticBridgeSentosa", 0.62f, 0.31f, 0.73f, 0.21f, new Color(0.78f, 0.82f, 0.78f, 0.62f), 4.0f);
        }

        private static void AddRealtimeBackdropLootAndZones(RectTransform root)
        {
            AddBackdropLabel(root, "StaticZonePeak", new Vector2(0.48f, 0.58f), new Vector2(-44f, -11f), new Vector2(44f, 11f), "Peak", 11, new Color(0.86f, 0.90f, 0.78f, 0.92f));
            AddBackdropLabel(root, "StaticZoneClock", new Vector2(0.24f, 0.69f), new Vector2(-50f, -11f), new Vector2(50f, 11f), "Clock", 11, new Color(0.86f, 0.90f, 0.78f, 0.92f));
            AddBackdropLabel(root, "StaticZoneFactory", new Vector2(0.62f, 0.34f), new Vector2(-54f, -11f), new Vector2(54f, 11f), "Factory", 11, new Color(0.86f, 0.90f, 0.78f, 0.92f));
            AddBackdropLabel(root, "StaticZoneMars", new Vector2(0.73f, 0.55f), new Vector2(-62f, -11f), new Vector2(62f, 11f), "Mars Electric", 10, new Color(0.86f, 0.90f, 0.78f, 0.92f));
            AddBackdropLabel(root, "StaticZoneMill", new Vector2(0.50f, 0.86f), new Vector2(-40f, -11f), new Vector2(40f, 11f), "Mill", 11, new Color(0.86f, 0.90f, 0.78f, 0.92f));
            AddBackdropLabel(root, "StaticZoneSentosa", new Vector2(0.74f, 0.20f), new Vector2(-54f, -11f), new Vector2(54f, 11f), "Sentosa", 11, new Color(0.86f, 0.90f, 0.78f, 0.92f));

            AddBackdropLoot(root, 0.48f, 0.58f);
            AddBackdropLoot(root, 0.24f, 0.69f);
            AddBackdropLoot(root, 0.62f, 0.34f);
            AddBackdropLoot(root, 0.73f, 0.55f);
            AddBackdropLoot(root, 0.50f, 0.86f);
            AddBackdropLoot(root, 0.74f, 0.20f);
        }

        private static void AddRealtimeBackdropFlightPath(RectTransform root)
        {
            AddBackdropLine(root, "StaticFlightPath", 0.45f, 0.05f, 0.58f, 0.98f, new Color(1f, 1f, 1f, 0.82f), 3.5f);
            var arrow = AddBackdropRect(root, "StaticFlightArrow", new Vector2(0.45f, 0.05f), new Vector2(0.45f, 0.05f), new Vector2(-11f, -2f), new Vector2(11f, 20f), new Color(1f, 1f, 1f, 0.88f));
            arrow.localRotation = Quaternion.Euler(0f, 0f, -8f);
        }

        private static void AddBackdropBlob(RectTransform root, string name, float x, float y, float width, float height, Color color, float rotation)
        {
            var rect = AddBackdropRect(root, name, new Vector2(x, y), new Vector2(x, y), new Vector2(-width * 0.5f, -height * 0.5f), new Vector2(width * 0.5f, height * 0.5f), color);
            rect.localRotation = Quaternion.Euler(0f, 0f, rotation);
        }

        private static RectTransform AddBackdropRect(RectTransform root, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax, Color color)
        {
            var rect = CreateRect(name, root, anchorMin, anchorMax, offsetMin, offsetMax);
            var image = AddImage(rect, color);
            image.raycastTarget = false;
            return rect;
        }

        private static void AddBackdropLine(RectTransform root, string name, float ax, float ay, float bx, float by, Color color, float thickness)
        {
            var midX = (ax + bx) * 0.5f;
            var midY = (ay + by) * 0.5f;
            var dx = bx - ax;
            var dy = by - ay;
            var length = Mathf.Sqrt(dx * dx + dy * dy) * 820f;
            var line = AddBackdropRect(root, name, new Vector2(midX, midY), new Vector2(midX, midY), new Vector2(-length * 0.5f, -thickness * 0.5f), new Vector2(length * 0.5f, thickness * 0.5f), color);
            line.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dy, dx) * Mathf.Rad2Deg);
        }

        private static void AddBackdropLabel(RectTransform root, string name, Vector2 anchor, Vector2 offsetMin, Vector2 offsetMax, string label, int fontSize, Color textColor)
        {
            var frame = AddBackdropRect(root, name, anchor, anchor, offsetMin, offsetMax, new Color(0.04f, 0.05f, 0.04f, 0.24f));
            var text = AddText(frame, "Label", label, fontSize, textColor, FontStyle.Bold);
            text.alignment = TextAnchor.MiddleCenter;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
        }

        private static void AddBackdropLoot(RectTransform root, float x, float y)
        {
            for (var i = 0; i < 4; i++)
            {
                var px = Mathf.Clamp01(x + Mathf.Sin((i + 1) * 11.31f + x * 7f) * 0.034f);
                var py = Mathf.Clamp01(y + Mathf.Cos((i + 1) * 8.17f + y * 5f) * 0.026f);
                AddBackdropRect(root, "StaticLootDot", new Vector2(px, py), new Vector2(px, py), new Vector2(-3.2f, -3.2f), new Vector2(3.2f, 3.2f), new Color(1.00f, 0.86f, 0.20f, 0.82f));
            }
        }

        private static GameObject CreateReportPanelPrefab()
        {
            var root = CreatePanelPrefab();
            root.name = "UI_ReportPanel";
            var panelBinding = root.GetComponent<RuntimeUiPanelPrefab>();
            Object.DestroyImmediate(panelBinding);
            var rootRect = root.GetComponent<RectTransform>();
            var rootLayout = root.GetComponent<LayoutElement>();
            rootLayout.minHeight = 142f;
            var title = AddText(rootRect, "Title", string.Empty, 20, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            title.gameObject.AddComponent<LayoutElement>().minHeight = 24f;
            var tabRoot = CreateVerticalGroup("Tabs", rootRect);
            tabRoot.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(0, 0, 0, 0);
            tabRoot.gameObject.AddComponent<LayoutElement>().minHeight = 32f;
            var contentRoot = CreateVerticalGroup("Content", rootRect);
            contentRoot.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(0, 0, 0, 0);
            contentRoot.gameObject.AddComponent<LayoutElement>().minHeight = 78f;

            var binding = root.AddComponent<RuntimeUiReportPanelPrefab>();
            binding.rectTransform = rootRect;
            binding.background = root.GetComponent<Image>();
            binding.titleText = title;
            binding.tabRoot = tabRoot;
            binding.contentRoot = contentRoot;
            binding.layoutElement = rootLayout;
            return root;
        }

        private static GameObject CreateShareCardBodyPrefab()
        {
            var root = CreateVerticalGroup("UI_ShareCardBody");
            root.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(0, 0, 0, 0);
            var layout = root.gameObject.AddComponent<LayoutElement>();
            layout.minHeight = 248f;
            layout.flexibleWidth = 1f;

            var topBand = CreateHorizontalGroup("TopBand", root);
            topBand.GetComponent<HorizontalLayoutGroup>().padding = new RectOffset(8, 8, 5, 5);
            topBand.gameObject.AddComponent<LayoutElement>().minHeight = 32f;
            var topBandImage = AddImage(topBand, RuntimeUiTheme.SurfaceSoft);
            ApplyGraphicTreatment(topBandImage, RuntimeUiTheme.Stroke);
            var badgeText = AddText(topBand, "Badge", string.Empty, 17, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            badgeText.alignment = TextAnchor.MiddleLeft;
            badgeText.gameObject.AddComponent<LayoutElement>().minWidth = 150f;
            var topicText = AddText(topBand, "Topic", string.Empty, 16, RuntimeUiTheme.TextSecondary, FontStyle.Bold);
            topicText.alignment = TextAnchor.MiddleRight;
            topicText.gameObject.AddComponent<LayoutElement>().minWidth = 120f;

            var contentRoot = CreateVerticalGroup("Content", root);
            contentRoot.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(0, 0, 0, 0);
            contentRoot.gameObject.AddComponent<LayoutElement>().minHeight = 204f;

            var binding = root.gameObject.AddComponent<RuntimeUiShareCardBodyPrefab>();
            binding.rectTransform = root;
            binding.topBandRoot = topBand;
            binding.badgeText = badgeText;
            binding.topicText = topicText;
            binding.contentRoot = contentRoot;
            binding.layoutElement = layout;
            return root.gameObject;
        }
    }
}

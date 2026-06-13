using System;
using System.IO;
using IdleDemo.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace IdleDemo.EditorTools
{
    public static partial class IdleDemoUiPrefabBuilder
    {
        private const string PrefabFolder = "Assets/IdleDemo/Resources/IdleDemo/Prefabs/UI";

        private readonly struct PrefabFactory
        {
            public readonly string name;
            public readonly Func<GameObject> create;

            public PrefabFactory(string name, Func<GameObject> create)
            {
                this.name = name;
                this.create = create;
            }
        }

        private static readonly PrefabFactory[] PrefabFactories =
        {
            new PrefabFactory("UI_EventSystem", CreateEventSystemPrefab),
            new PrefabFactory("UI_Rect", CreateRectPrefab),
            new PrefabFactory("UI_Text", CreateTextPrefab),
            new PrefabFactory("UI_VerticalGroup", CreateVerticalGroupPrefab),
            new PrefabFactory("UI_HorizontalGroup", CreateHorizontalGroupPrefab),
            new PrefabFactory("UI_Panel", CreatePanelPrefab),
            new PrefabFactory("UI_Button", CreateButtonPrefab),
            new PrefabFactory("UI_ArtHero", CreateArtHeroPrefab),
            new PrefabFactory("UI_Portrait", CreatePortraitPrefab),
            new PrefabFactory("UI_IconTile", CreateIconTilePrefab),
            new PrefabFactory("UI_SmallIcon", CreateSmallIconPrefab),
            new PrefabFactory("UI_ShareCard", CreateShareCardPrefab),
            new PrefabFactory("UI_SharePreviewFrame", CreateSharePreviewFramePrefab),
            new PrefabFactory("UI_ShareCard_Poster_V3", CreateSharePosterTemplatePrefab),
            new PrefabFactory("UI_ShareCard_Lineup_V3", CreateShareLineupCardV3Prefab),
            new PrefabFactory("UI_ShareActionPanel", CreateShareActionPanelPrefab),
            new PrefabFactory("UI_DebugMenu", CreateDebugMenuPrefab),
            new PrefabFactory("UI_HomeTeamStatusPanel", CreateHomeTeamStatusPanelPrefab),
            new PrefabFactory("UI_HomePrimaryActionPanel", CreateHomePrimaryActionPanelPrefab),
            new PrefabFactory("UI_RecruitResourcePanel", CreateRecruitResourcePanelPrefab),
            new PrefabFactory("UI_PlayerCard", CreatePlayerCardPrefab),
            new PrefabFactory("UI_TeamCard", CreateTeamCardPrefab),
            new PrefabFactory("UI_RecruitCandidateCard", CreateRecruitCandidateCardPrefab),
            new PrefabFactory("UI_TrainingFacilityPanel", CreateTrainingFacilityPanelPrefab),
            new PrefabFactory("UI_TrainingFacilityCard", CreateTrainingFacilityCardPrefab),
            new PrefabFactory("UI_TeamEditorPanel", CreateTeamEditorPanelPrefab),
            new PrefabFactory("UI_TeamCandidateItem", CreateTeamCandidateItemPrefab),
            new PrefabFactory("UI_SelectedPlayerPanel", CreateSelectedPlayerPanelPrefab),
            new PrefabFactory("UI_ShareModal", CreateShareModalPrefab),
            new PrefabFactory("UI_MatchConfigPanel", CreateMatchConfigPanelPrefab),
            new PrefabFactory("UI_MatchLineupPanel", CreateMatchLineupPanelPrefab),
            new PrefabFactory("UI_RoleSlot", CreateRoleSlotPrefab),
            new PrefabFactory("UI_RealtimeBattleMap", CreateRealtimeBattleMapPrefab),
            new PrefabFactory("UI_RealtimeMap_Backdrop", CreateRealtimeMapBackdropPrefab),
            new PrefabFactory("UI_ReportPanel", CreateReportPanelPrefab),
            new PrefabFactory("UI_ReportPlaybackControls", CreateReportPlaybackControlsPrefab),
            new PrefabFactory("UI_ShareCardBody", CreateShareCardBodyPrefab),
            new PrefabFactory("UI_SharePosterPlate", CreateSharePosterPlatePrefab),
            new PrefabFactory("UI_SharePosterMetric", CreateSharePosterMetricPrefab),
            new PrefabFactory("UI_ActionRow", CreateActionRowPrefab),
            new PrefabFactory("UI_Column", CreateColumnPrefab),
            new PrefabFactory("UI_MetricChip", CreateMetricChipPrefab),
            new PrefabFactory("UI_InfoCard", CreateInfoCardPrefab),
            new PrefabFactory("UI_ListPanel", CreateListPanelPrefab),
            new PrefabFactory("UI_TimelineRow", CreateTimelineRowPrefab),
            new PrefabFactory("UI_StatBar", CreateStatBarPrefab),
            new PrefabFactory("UI_BattlefieldMap", CreateBattlefieldMapPrefab),
            new PrefabFactory("UI_BattlefieldMap_Backdrop", CreateBattlefieldMapBackdropPrefab),
            new PrefabFactory("UI_MapOverlay", CreateMapOverlayPrefab),
            new PrefabFactory("UI_MapMarker", CreateMapMarkerPrefab),
            new PrefabFactory("UI_RealtimeMemberMarker", CreateRealtimeMemberMarkerPrefab),
            new PrefabFactory("UI_SharePosterText", CreateSharePosterTextPrefab),
            new PrefabFactory("UI_SharePosterTimeline", CreateSharePosterTimelinePrefab),
            new PrefabFactory("UI_SharePosterCallout", CreateSharePosterCalloutPrefab),
            new PrefabFactory("UI_Toast", CreateToastPrefab),
            new PrefabFactory("UI_Page_Home", CreateHomePagePrefab),
            new PrefabFactory("UI_Page_Recruit", CreateRecruitPagePrefab),
            new PrefabFactory("UI_Page_Players", CreatePlayersPagePrefab),
            new PrefabFactory("UI_Page_Teams", CreateTeamsPagePrefab),
            new PrefabFactory("UI_Page_Training", CreateTrainingPagePrefab),
            new PrefabFactory("UI_Page_Match", CreateMatchPagePrefab),
            new PrefabFactory("UI_Page_Showcase", CreateShowcasePagePrefab),
            new PrefabFactory("UI_AppShell", CreateAppShellPrefab)
        };

        [MenuItem("IdleDemo/Ensure UI Prefabs")]
        public static void BuildUiPrefabs()
        {
            EnsureUiPrefabs();
        }

        [MenuItem("IdleDemo/Developer/Rebuild Generated UI Prefabs")]
        public static void RebuildGeneratedUiPrefabs()
        {
            Directory.CreateDirectory(PrefabFolder);

            AssetDatabase.StartAssetEditing();
            try
            {
                for (var i = 0; i < PrefabFactories.Length; i++)
                {
                    SavePrefab(PrefabFactories[i].create(), PrefabFactories[i].name);
                }
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
            }

            AssetDatabase.SaveAssets();
            Debug.Log("Regenerated IdleDemo UI prefabs in " + PrefabFolder + ". Use this only for bootstrap or intentional resets; hand-maintained prefab edits are overwritten.");
        }

        public static void EnsureUiPrefabs()
        {
            Directory.CreateDirectory(PrefabFolder);
            if (AreRequiredPrefabsPresent())
            {
                return;
            }

            var created = 0;

            AssetDatabase.StartAssetEditing();
            try
            {
                for (var i = 0; i < PrefabFactories.Length; i++)
                {
                    var factory = PrefabFactories[i];
                    if (IsPrefabPresent(factory.name))
                    {
                        continue;
                    }

                    SavePrefab(factory.create(), factory.name);
                    created++;
                }
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
            }

            if (created > 0)
            {
                AssetDatabase.SaveAssets();
                Debug.Log("Created " + created + " missing IdleDemo UI prefabs in " + PrefabFolder);
            }
        }

        public static void RunPrefabValidation()
        {
            Debug.Log("IdleDemo prefab validation entry started.");
            DemoSceneAndBuildTools.RunBasicValidation();
        }

        public static void RunPrefabBuild()
        {
            Debug.Log("IdleDemo prefab build entry started.");
            try
            {
                Debug.Log("IdleDemo prefab build handoff started.");
                DemoSceneAndBuildTools.BuildWindowsDemo();
                Debug.Log("IdleDemo prefab build handoff returned.");
            }
            catch (System.Exception ex)
            {
                Debug.LogError("IdleDemo prefab build entry failed: " + ex);
                if (Application.isBatchMode)
                {
                    EditorApplication.Exit(1);
                }
            }
        }

        private static bool AreRequiredPrefabsPresent()
        {
            foreach (var prefabName in RuntimeUiPrefabCatalog.RequiredPrefabNames)
            {
                if (!IsPrefabPresent(prefabName))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsPrefabPresent(string prefabName)
        {
            return File.Exists(Path.Combine(PrefabFolder, prefabName + ".prefab"));
        }

        private static GameObject CreateEventSystemPrefab()
        {
            var root = new GameObject("UI_EventSystem");
            root.AddComponent<EventSystem>();
            root.AddComponent<StandaloneInputModule>();
            return root;
        }

        private static GameObject CreateRectPrefab()
        {
            var root = CreateRect("UI_Rect");
            var image = AddImage(root, Color.clear);
            image.raycastTarget = false;
            return root.gameObject;
        }

        private static GameObject CreateTextPrefab()
        {
            var root = CreateRect("UI_Text");
            var text = root.gameObject.AddComponent<Text>();
            ConfigureText(text, string.Empty, 16, Color.white, FontStyle.Normal);
            var fitter = root.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var layout = root.gameObject.AddComponent<LayoutElement>();
            layout.flexibleWidth = 1f;
            return root.gameObject;
        }

        private static GameObject CreateVerticalGroupPrefab()
        {
            var root = CreateVerticalGroup("UI_VerticalGroup");
            var image = AddImage(root, Color.clear);
            image.raycastTarget = false;
            return root.gameObject;
        }

        private static GameObject CreateHorizontalGroupPrefab()
        {
            var root = CreateHorizontalGroup("UI_HorizontalGroup");
            var image = AddImage(root, Color.clear);
            image.raycastTarget = false;
            return root.gameObject;
        }

        private static GameObject CreatePanelPrefab()
        {
            var root = CreateVerticalGroup("UI_Panel");
            var image = AddImage(root, RuntimeUiTheme.Surface);
            ApplyGraphicTreatment(image, RuntimeUiTheme.Stroke);
            var layout = root.gameObject.AddComponent<LayoutElement>();
            layout.minHeight = 44f;
            layout.flexibleWidth = 1f;

            var binding = root.gameObject.AddComponent<RuntimeUiPanelPrefab>();
            binding.rectTransform = root;
            binding.background = image;
            binding.layoutGroup = root.GetComponent<VerticalLayoutGroup>();
            binding.layoutElement = layout;
            return root.gameObject;
        }

        private static GameObject CreateButtonPrefab()
        {
            var root = CreateRect("UI_Button");
            var image = AddImage(root, RuntimeUiTheme.ButtonSurface);
            ApplyGraphicTreatment(image, RuntimeUiTheme.Stroke);
            var button = root.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            var layout = root.gameObject.AddComponent<LayoutElement>();
            layout.minHeight = RuntimeUiTheme.ButtonHeight;
            layout.minWidth = RuntimeUiTheme.ButtonMinWidth;
            layout.flexibleWidth = 1f;

            var label = AddText(root, "Label", string.Empty, 14, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            label.alignment = TextAnchor.MiddleCenter;
            label.rectTransform.offsetMin = new Vector2(10f, 0f);
            label.rectTransform.offsetMax = new Vector2(-10f, 0f);

            var binding = root.gameObject.AddComponent<RuntimeUiButtonPrefab>();
            binding.rectTransform = root;
            binding.background = image;
            binding.button = button;
            binding.label = label;
            binding.layoutElement = layout;
            return root.gameObject;
        }

        private static GameObject CreateArtHeroPrefab()
        {
            var root = CreateHorizontalGroup("UI_ArtHero");
            root.GetComponent<HorizontalLayoutGroup>().padding = new RectOffset(10, 10, 8, 8);
            var background = AddImage(root, RuntimeUiTheme.SurfaceStrong);
            ApplyGraphicTreatment(background, RuntimeUiTheme.GoldStroke);
            var rootLayout = root.gameObject.AddComponent<LayoutElement>();
            rootLayout.minHeight = RuntimeUiTheme.HeroHeight;
            rootLayout.preferredHeight = RuntimeUiTheme.HeroHeight;
            rootLayout.flexibleHeight = 0f;

            var strip = CreateRect("HeroVisualStrip", root);
            var stripLayout = strip.gameObject.AddComponent<LayoutElement>();
            stripLayout.minWidth = RuntimeUiTheme.HeroStripWidth;
            stripLayout.preferredWidth = RuntimeUiTheme.HeroStripWidth;
            stripLayout.minHeight = RuntimeUiTheme.HeroStripHeight;
            stripLayout.preferredHeight = RuntimeUiTheme.HeroStripHeight;
            stripLayout.flexibleWidth = 0f;
            stripLayout.flexibleHeight = 0f;
            var stripImage = AddImage(strip, RuntimeUiTheme.WithAlpha(RuntimeUiTheme.AccentCyan, 0.22f));
            ApplyGraphicTreatment(stripImage, RuntimeUiTheme.WithAlpha(RuntimeUiTheme.AccentCyan, 0.50f));

            var textPanel = CreateVerticalGroup("HeroText", root);
            textPanel.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(10, 10, 8, 8);
            var textLayout = textPanel.gameObject.AddComponent<LayoutElement>();
            textLayout.minHeight = RuntimeUiTheme.HeroStripHeight;
            textLayout.preferredHeight = RuntimeUiTheme.HeroStripHeight;
            textLayout.flexibleHeight = 0f;
            var header = AddText(textPanel, "Header", string.Empty, 20, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            header.gameObject.AddComponent<LayoutElement>().minHeight = 26f;
            var detail = AddText(textPanel, "Detail", string.Empty, 13, RuntimeUiTheme.TextSecondary, FontStyle.Bold);
            detail.gameObject.AddComponent<LayoutElement>().minHeight = 34f;

            var binding = root.gameObject.AddComponent<RuntimeUiArtHeroPrefab>();
            binding.rectTransform = root;
            binding.backgroundImage = background;
            binding.stripImage = stripImage;
            binding.headerText = header;
            binding.detailText = detail;
            binding.rootLayout = rootLayout;
            binding.stripLayout = stripLayout;
            binding.textLayout = textLayout;
            return root.gameObject;
        }

        private static GameObject CreatePortraitPrefab()
        {
            var root = CreateVerticalGroup("UI_Portrait");
            var group = root.GetComponent<VerticalLayoutGroup>();
            group.padding = new RectOffset(0, 0, 0, 0);
            group.spacing = 0f;
            group.childAlignment = TextAnchor.MiddleCenter;
            group.childForceExpandHeight = false;
            var frameImage = AddImage(root, RuntimeUiTheme.SurfaceInset);
            ApplyGraphicTreatment(frameImage, RuntimeUiTheme.WithAlpha(RuntimeUiTheme.AccentCyan, 0.34f));
            var rootLayout = root.gameObject.AddComponent<LayoutElement>();

            var portrait = CreateRect("PortraitImage", root);
            var imageLayout = portrait.gameObject.AddComponent<LayoutElement>();
            var portraitImage = AddImage(portrait, Color.white);
            portraitImage.preserveAspect = true;
            portraitImage.raycastTarget = false;

            var name = AddText(root, "Name", string.Empty, 14, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            name.alignment = TextAnchor.LowerCenter;
            var nameLayout = name.gameObject.AddComponent<LayoutElement>();
            nameLayout.minHeight = 22f;

            var binding = root.gameObject.AddComponent<RuntimeUiPortraitPrefab>();
            binding.rectTransform = root;
            binding.frameImage = frameImage;
            binding.portraitImage = portraitImage;
            binding.nameText = name;
            binding.rootLayout = rootLayout;
            binding.imageLayout = imageLayout;
            binding.nameLayout = nameLayout;
            return root.gameObject;
        }

        private static GameObject CreateIconTilePrefab()
        {
            var root = CreatePanelPrefab();
            root.name = "UI_IconTile";
            var rootRect = root.GetComponent<RectTransform>();
            var rootLayout = root.GetComponent<LayoutElement>();
            rootLayout.minHeight = RuntimeUiTheme.IconTileHeight;

            var row = CreateHorizontalGroup("IconTileRow", rootRect);
            row.gameObject.AddComponent<LayoutElement>().minHeight = 58f;

            var icon = CreateRect("Icon", row);
            var iconLayout = icon.gameObject.AddComponent<LayoutElement>();
            iconLayout.minWidth = RuntimeUiTheme.IconSize;
            iconLayout.preferredWidth = RuntimeUiTheme.IconSize;
            iconLayout.minHeight = RuntimeUiTheme.IconSize;
            iconLayout.preferredHeight = RuntimeUiTheme.IconSize;
            iconLayout.flexibleWidth = 0f;
            iconLayout.flexibleHeight = 0f;
            var iconImage = AddImage(icon, Color.white);
            iconImage.preserveAspect = true;
            iconImage.raycastTarget = false;

            var textPanel = CreateVerticalGroup("IconText", row);
            textPanel.GetComponent<VerticalLayoutGroup>().spacing = 2f;
            var title = AddText(textPanel, "Title", string.Empty, 15, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            title.gameObject.AddComponent<LayoutElement>().minHeight = 21f;
            var detail = AddText(textPanel, "Detail", string.Empty, 12, RuntimeUiTheme.TextSecondary, FontStyle.Normal);
            detail.gameObject.AddComponent<LayoutElement>().minHeight = 28f;

            var panelBinding = root.GetComponent<RuntimeUiPanelPrefab>();
            UnityEngine.Object.DestroyImmediate(panelBinding);
            var binding = root.AddComponent<RuntimeUiIconTilePrefab>();
            binding.rectTransform = rootRect;
            binding.background = root.GetComponent<Image>();
            binding.iconImage = iconImage;
            binding.titleText = title;
            binding.detailText = detail;
            binding.rootLayout = rootLayout;
            binding.iconLayout = iconLayout;
            return root;
        }

        private static GameObject CreateSmallIconPrefab()
        {
            var root = CreateRect("UI_SmallIcon");
            var layout = root.gameObject.AddComponent<LayoutElement>();
            layout.minWidth = RuntimeUiTheme.SmallIconSize;
            layout.preferredWidth = RuntimeUiTheme.SmallIconSize;
            layout.minHeight = RuntimeUiTheme.SmallIconSize;
            layout.preferredHeight = RuntimeUiTheme.SmallIconSize;
            layout.flexibleWidth = 0f;
            layout.flexibleHeight = 0f;
            var image = AddImage(root, Color.white);
            image.preserveAspect = true;
            image.raycastTarget = false;

            var binding = root.gameObject.AddComponent<RuntimeUiSmallIconPrefab>();
            binding.rectTransform = root;
            binding.iconImage = image;
            binding.layoutElement = layout;
            return root.gameObject;
        }

        private static GameObject CreateShareCardPrefab()
        {
            var root = CreateVerticalGroup("UI_ShareCard");
            var image = AddImage(root, RuntimeUiTheme.AppBackground);
            ApplyGraphicTreatment(image, RuntimeUiTheme.GoldStroke);
            var layout = root.gameObject.AddComponent<LayoutElement>();
            layout.minHeight = 326f;

            var shade = CreateRect("ShareBackdropShade", root);
            var shadeLayout = shade.gameObject.AddComponent<LayoutElement>();
            shadeLayout.ignoreLayout = true;
            var shadeImage = AddImage(shade, new Color(0f, 0f, 0f, 0.22f));
            shadeImage.raycastTarget = false;

            var binding = root.gameObject.AddComponent<RuntimeUiShareCardPrefab>();
            binding.rectTransform = root;
            binding.background = image;
            binding.shade = shade;
            binding.rootLayout = layout;
            return root.gameObject;
        }

        private static GameObject CreateSharePosterPlatePrefab()
        {
            var root = CreateRect("UI_SharePosterPlate");
            var image = AddImage(root, new Color(0.02f, 0.05f, 0.08f, 0.34f));
            image.raycastTarget = false;
            var shadow = root.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.26f);
            shadow.effectDistance = new Vector2(1.5f, -1.5f);
            var outline = root.gameObject.AddComponent<Outline>();
            outline.effectColor = RuntimeUiTheme.WithAlpha(RuntimeUiTheme.AccentCyan, 0.20f);
            outline.effectDistance = new Vector2(1f, -1f);
            var layout = root.gameObject.AddComponent<LayoutElement>();
            layout.ignoreLayout = true;

            var binding = root.gameObject.AddComponent<RuntimeUiSharePosterPlatePrefab>();
            binding.rectTransform = root;
            binding.background = image;
            binding.outline = outline;
            binding.layoutElement = layout;
            return root.gameObject;
        }

        private static GameObject CreateSharePosterMetricPrefab()
        {
            var root = CreateRect("UI_SharePosterMetric");
            var image = AddImage(root, new Color(0.02f, 0.05f, 0.08f, 0.30f));
            image.raycastTarget = false;
            var shadow = root.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.24f);
            shadow.effectDistance = new Vector2(1.5f, -1.5f);
            var outline = root.gameObject.AddComponent<Outline>();
            outline.effectColor = RuntimeUiTheme.WithAlpha(RuntimeUiTheme.AccentCyan, 0.20f);
            outline.effectDistance = new Vector2(1f, -1f);
            var layout = root.gameObject.AddComponent<LayoutElement>();
            layout.ignoreLayout = true;

            var value = AddText(root, "Value", string.Empty, 20, RuntimeUiTheme.AccentCyan, FontStyle.Bold);
            value.alignment = TextAnchor.MiddleLeft;
            value.resizeTextForBestFit = true;
            value.resizeTextMinSize = 9;
            value.resizeTextMaxSize = 20;
            var valueShadow = value.gameObject.AddComponent<Shadow>();
            valueShadow.effectColor = new Color(0f, 0f, 0f, 0.55f);
            valueShadow.effectDistance = new Vector2(1f, -1f);
            value.rectTransform.anchorMin = new Vector2(0.08f, 0.34f);
            value.rectTransform.anchorMax = new Vector2(0.92f, 0.92f);
            value.rectTransform.offsetMin = Vector2.zero;
            value.rectTransform.offsetMax = Vector2.zero;

            var label = AddText(root, "Label", string.Empty, 9, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            label.alignment = TextAnchor.MiddleLeft;
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = 7;
            label.resizeTextMaxSize = 9;
            var labelShadow = label.gameObject.AddComponent<Shadow>();
            labelShadow.effectColor = new Color(0f, 0f, 0f, 0.55f);
            labelShadow.effectDistance = new Vector2(1f, -1f);
            label.rectTransform.anchorMin = new Vector2(0.08f, 0.04f);
            label.rectTransform.anchorMax = new Vector2(0.92f, 0.36f);
            label.rectTransform.offsetMin = Vector2.zero;
            label.rectTransform.offsetMax = Vector2.zero;

            var binding = root.gameObject.AddComponent<RuntimeUiSharePosterMetricPrefab>();
            binding.rectTransform = root;
            binding.background = image;
            binding.outline = outline;
            binding.valueText = value;
            binding.labelText = label;
            binding.layoutElement = layout;
            return root.gameObject;
        }

        private static GameObject CreateToastPrefab()
        {
            var root = CreateRect("UI_Toast");
            root.anchorMin = new Vector2(0.5f, 1f);
            root.anchorMax = new Vector2(0.5f, 1f);
            root.pivot = new Vector2(0.5f, 1f);
            root.sizeDelta = new Vector2(640f, 38f);
            var image = AddImage(root, RuntimeUiTheme.WithAlpha(RuntimeUiTheme.AccentGreen, 0.86f));
            ApplyGraphicTreatment(image, RuntimeUiTheme.WithAlpha(RuntimeUiTheme.AccentGreen, 0.42f));
            image.raycastTarget = false;
            var group = root.gameObject.AddComponent<CanvasGroup>();
            group.interactable = false;
            group.blocksRaycasts = false;
            var label = AddText(root, "Label", string.Empty, 16, Color.white, FontStyle.Bold);
            label.alignment = TextAnchor.MiddleCenter;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Truncate;
            label.rectTransform.offsetMin = new Vector2(14f, 2f);
            label.rectTransform.offsetMax = new Vector2(-14f, -2f);

            var binding = root.gameObject.AddComponent<RuntimeUiToastPrefab>();
            binding.rectTransform = root;
            binding.background = image;
            binding.label = label;
            binding.canvasGroup = group;
            return root.gameObject;
        }

        private static GameObject CreatePlayerCardPrefab()
        {
            var root = CreatePanelPrefab();
            root.name = "UI_PlayerCard";
            var panelBinding = root.GetComponent<RuntimeUiPanelPrefab>();
            UnityEngine.Object.DestroyImmediate(panelBinding);
            var rootRect = root.GetComponent<RectTransform>();
            var rootLayout = root.GetComponent<LayoutElement>();
            rootLayout.minHeight = RuntimeUiTheme.PlayerCardHeight;
            var rootGroup = root.GetComponent<VerticalLayoutGroup>();
            rootGroup.padding = new RectOffset(8, 8, 8, 8);
            var selectButton = root.AddComponent<Button>();
            selectButton.targetGraphic = root.GetComponent<Image>();

            var body = CreateHorizontalGroup("Body", rootRect);
            var bodyGroup = body.GetComponent<HorizontalLayoutGroup>();
            bodyGroup.childForceExpandWidth = false;
            bodyGroup.childForceExpandHeight = false;
            body.gameObject.AddComponent<LayoutElement>().minHeight = 88f;
            var portraitRoot = CreateRect("PortraitRoot", body);
            var portraitLayout = portraitRoot.gameObject.AddComponent<LayoutElement>();
            portraitLayout.minWidth = 86f;
            portraitLayout.preferredWidth = 86f;
            portraitLayout.minHeight = 86f;
            portraitLayout.preferredHeight = 86f;
            portraitLayout.flexibleWidth = 0f;
            portraitLayout.flexibleHeight = 0f;

            var detailRoot = CreateVerticalGroup("DetailRoot", body);
            var detailImage = AddImage(detailRoot, RuntimeUiTheme.SurfaceInset);
            ApplyGraphicTreatment(detailImage, RuntimeUiTheme.WithAlpha(RuntimeUiTheme.Stroke, 0.34f));
            var detailLayout = detailRoot.gameObject.AddComponent<LayoutElement>();
            detailLayout.minHeight = 88f;
            detailLayout.flexibleWidth = 1f;
            var titleRow = CreateHorizontalGroup("TitleRow", detailRoot);
            titleRow.gameObject.AddComponent<LayoutElement>().minHeight = 28f;
            var roleIconRoot = CreateRect("RoleIconRoot", titleRow);
            var iconLayout = roleIconRoot.gameObject.AddComponent<LayoutElement>();
            iconLayout.minWidth = 30f;
            iconLayout.preferredWidth = 30f;
            iconLayout.flexibleWidth = 0f;
            var title = AddText(titleRow, "Title", string.Empty, 16, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            title.gameObject.AddComponent<LayoutElement>().minHeight = 22f;
            var subtitle = AddText(detailRoot, "Subtitle", string.Empty, 12, RuntimeUiTheme.TextSecondary, FontStyle.Normal);
            subtitle.gameObject.AddComponent<LayoutElement>().minHeight = 18f;
            var statRoot = CreateVerticalGroup("StatRoot", detailRoot);
            statRoot.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(2, 2, 0, 0);
            statRoot.gameObject.AddComponent<LayoutElement>().minHeight = 48f;

            var actionRoot = CreateVerticalGroup("ActionRoot", rootRect);
            actionRoot.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(0, 0, 0, 0);
            actionRoot.gameObject.AddComponent<LayoutElement>().minHeight = 0f;

            var binding = root.AddComponent<RuntimeUiPlayerCardPrefab>();
            binding.rectTransform = rootRect;
            binding.background = root.GetComponent<Image>();
            binding.selectButton = selectButton;
            binding.portraitRoot = portraitRoot;
            binding.detailRoot = detailRoot;
            binding.roleIconRoot = roleIconRoot;
            binding.titleText = title;
            binding.subtitleText = subtitle;
            binding.statRoot = statRoot;
            binding.actionRoot = actionRoot;
            binding.layoutElement = rootLayout;
            return root;
        }

        private static GameObject CreateTeamCardPrefab()
        {
            var root = CreatePanelPrefab();
            root.name = "UI_TeamCard";
            var panelBinding = root.GetComponent<RuntimeUiPanelPrefab>();
            UnityEngine.Object.DestroyImmediate(panelBinding);
            var rootRect = root.GetComponent<RectTransform>();
            var rootLayout = root.GetComponent<LayoutElement>();
            rootLayout.minHeight = RuntimeUiTheme.TeamCardHeight;

            var title = AddText(rootRect, "Title", string.Empty, 15, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            title.gameObject.AddComponent<LayoutElement>().minHeight = 21f;
            var portraitRoot = CreateHorizontalGroup("PortraitRoot", rootRect);
            var portraitGroup = portraitRoot.GetComponent<HorizontalLayoutGroup>();
            portraitGroup.padding = new RectOffset(0, 0, 0, 0);
            portraitGroup.childForceExpandWidth = false;
            portraitGroup.childForceExpandHeight = false;
            portraitGroup.childAlignment = TextAnchor.MiddleLeft;
            portraitRoot.gameObject.AddComponent<LayoutElement>().minHeight = 50f;
            var status = AddText(rootRect, "Status", string.Empty, 12, RuntimeUiTheme.TextSecondary, FontStyle.Bold);
            status.gameObject.AddComponent<LayoutElement>().minHeight = 18f;
            var actionRoot = CreateVerticalGroup("ActionRoot", rootRect);
            actionRoot.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(0, 0, 0, 0);
            actionRoot.gameObject.AddComponent<LayoutElement>().minHeight = 30f;

            var binding = root.AddComponent<RuntimeUiTeamCardPrefab>();
            binding.rectTransform = rootRect;
            binding.background = root.GetComponent<Image>();
            binding.titleText = title;
            binding.portraitRoot = portraitRoot;
            binding.statusText = status;
            binding.actionRoot = actionRoot;
            binding.layoutElement = rootLayout;
            return root;
        }

        private static GameObject CreateRecruitCandidateCardPrefab()
        {
            var root = CreatePanelPrefab();
            root.name = "UI_RecruitCandidateCard";
            var panelBinding = root.GetComponent<RuntimeUiPanelPrefab>();
            UnityEngine.Object.DestroyImmediate(panelBinding);
            var rootRect = root.GetComponent<RectTransform>();
            var rootLayout = root.GetComponent<LayoutElement>();
            rootLayout.minHeight = RuntimeUiTheme.RecruitCardHeight;

            var stripe = CreateRect("RarityStripe", rootRect);
            var stripeLayout = stripe.gameObject.AddComponent<LayoutElement>();
            stripeLayout.minHeight = 4f;
            stripeLayout.preferredHeight = 4f;
            var stripeImage = AddImage(stripe, Color.white);
            var portraitRoot = CreateRect("PortraitRoot", rootRect);
            portraitRoot.gameObject.AddComponent<LayoutElement>().minHeight = 88f;
            var name = AddText(rootRect, "Name", string.Empty, 16, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            name.alignment = TextAnchor.MiddleCenter;
            name.gameObject.AddComponent<LayoutElement>().minHeight = 22f;
            var meta = AddText(rootRect, "Meta", string.Empty, 12, RuntimeUiTheme.TextSecondary, FontStyle.Bold);
            meta.alignment = TextAnchor.MiddleCenter;
            meta.gameObject.AddComponent<LayoutElement>().minHeight = 18f;
            var trait = AddText(rootRect, "Trait", string.Empty, 12, RuntimeUiTheme.TextSecondary, FontStyle.Normal);
            trait.alignment = TextAnchor.MiddleCenter;
            trait.gameObject.AddComponent<LayoutElement>().minHeight = 20f;
            var actionRoot = CreateVerticalGroup("ActionRoot", rootRect);
            actionRoot.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(0, 0, 0, 0);
            actionRoot.gameObject.AddComponent<LayoutElement>().minHeight = 30f;

            var binding = root.AddComponent<RuntimeUiRecruitCandidatePrefab>();
            binding.rectTransform = rootRect;
            binding.background = root.GetComponent<Image>();
            binding.rarityStripe = stripeImage;
            binding.portraitRoot = portraitRoot;
            binding.nameText = name;
            binding.metaText = meta;
            binding.traitText = trait;
            binding.actionRoot = actionRoot;
            binding.layoutElement = rootLayout;
            return root;
        }

        private static GameObject CreateSelectedPlayerPanelPrefab()
        {
            var root = CreatePanelPrefab();
            root.name = "UI_SelectedPlayerPanel";
            var panelBinding = root.GetComponent<RuntimeUiPanelPrefab>();
            UnityEngine.Object.DestroyImmediate(panelBinding);
            var rootRect = root.GetComponent<RectTransform>();
            var rootLayout = root.GetComponent<LayoutElement>();
            rootLayout.minHeight = RuntimeUiTheme.SelectedPlayerPanelHeight;
            var rootGroup = root.GetComponent<VerticalLayoutGroup>();
            rootGroup.padding = new RectOffset(8, 8, 8, 8);

            var body = CreateHorizontalGroup("Body", rootRect);
            var bodyGroup = body.GetComponent<HorizontalLayoutGroup>();
            bodyGroup.childForceExpandWidth = false;
            bodyGroup.childForceExpandHeight = false;
            body.gameObject.AddComponent<LayoutElement>().minHeight = 92f;
            var portraitRoot = CreateRect("PortraitRoot", body);
            var portraitLayout = portraitRoot.gameObject.AddComponent<LayoutElement>();
            portraitLayout.minWidth = 92f;
            portraitLayout.preferredWidth = 92f;
            portraitLayout.minHeight = 92f;
            portraitLayout.preferredHeight = 92f;
            portraitLayout.flexibleWidth = 0f;
            var summary = CreateVerticalGroup("Summary", body);
            var summaryImage = AddImage(summary, RuntimeUiTheme.SurfaceInset);
            ApplyGraphicTreatment(summaryImage, RuntimeUiTheme.WithAlpha(RuntimeUiTheme.Stroke, 0.32f));
            summary.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
            var title = AddText(summary, "Title", string.Empty, 18, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            title.gameObject.AddComponent<LayoutElement>().minHeight = 24f;
            var subtitle = AddText(summary, "Subtitle", string.Empty, 13, RuntimeUiTheme.TextSecondary, FontStyle.Normal);
            subtitle.gameObject.AddComponent<LayoutElement>().minHeight = 20f;
            var trait = AddText(summary, "Trait", string.Empty, 13, RuntimeUiTheme.AccentGold, FontStyle.Bold);
            trait.gameObject.AddComponent<LayoutElement>().minHeight = 20f;

            var roleActionRoot = CreateVerticalGroup("RoleActions", rootRect);
            roleActionRoot.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(0, 0, 0, 0);
            roleActionRoot.gameObject.AddComponent<LayoutElement>().minHeight = 30f;
            var trainingActionRoot = CreateVerticalGroup("TrainingActions", rootRect);
            trainingActionRoot.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(0, 0, 0, 0);
            trainingActionRoot.gameObject.AddComponent<LayoutElement>().minHeight = 30f;
            var executeActionRoot = CreateVerticalGroup("ExecuteActions", rootRect);
            executeActionRoot.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(0, 0, 0, 0);
            executeActionRoot.gameObject.AddComponent<LayoutElement>().minHeight = 30f;

            var binding = root.AddComponent<RuntimeUiSelectedPlayerPanelPrefab>();
            binding.rectTransform = rootRect;
            binding.background = root.GetComponent<Image>();
            binding.portraitRoot = portraitRoot;
            binding.titleText = title;
            binding.subtitleText = subtitle;
            binding.traitText = trait;
            binding.roleActionRoot = roleActionRoot;
            binding.trainingActionRoot = trainingActionRoot;
            binding.executeActionRoot = executeActionRoot;
            binding.layoutElement = rootLayout;
            return root;
        }

        private static GameObject CreateShareModalPrefab()
        {
            var root = CreateRect("UI_ShareModal");
            var overlay = AddImage(root, new Color(0f, 0f, 0f, 0.58f));
            var modal = CreateVerticalGroup("Modal", root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-410f, -290f), new Vector2(410f, 290f), 6f);
            var modalBackground = AddImage(modal, RuntimeUiTheme.SurfaceStrong);
            ApplyGraphicTreatment(modalBackground, RuntimeUiTheme.GoldStroke);
            var title = AddText(modal, "Title", string.Empty, 24, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            title.gameObject.AddComponent<LayoutElement>().minHeight = 30f;
            var metaRoot = CreateVerticalGroup("Meta", modal);
            var metaImage = AddImage(metaRoot, RuntimeUiTheme.Surface);
            ApplyGraphicTreatment(metaImage, RuntimeUiTheme.Stroke);
            metaRoot.gameObject.AddComponent<LayoutElement>().minHeight = 76f;
            var metaText = AddText(metaRoot, "MetaText", string.Empty, 17, RuntimeUiTheme.TextSecondary, FontStyle.Normal);
            metaText.gameObject.AddComponent<LayoutElement>().minHeight = 42f;
            var themeActionRoot = CreateVerticalGroup("ThemeActions", metaRoot);
            themeActionRoot.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(0, 0, 0, 0);
            themeActionRoot.gameObject.AddComponent<LayoutElement>().minHeight = 30f;
            var previewRoot = CreateVerticalGroup("PreviewRoot", modal);
            previewRoot.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(0, 0, 0, 0);
            previewRoot.gameObject.AddComponent<LayoutElement>().minHeight = 254f;
            var footerActionRoot = CreateVerticalGroup("FooterActions", modal);
            footerActionRoot.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(0, 0, 0, 0);
            footerActionRoot.gameObject.AddComponent<LayoutElement>().minHeight = 32f;

            var binding = root.gameObject.AddComponent<RuntimeUiShareModalPrefab>();
            binding.rectTransform = root;
            binding.overlay = overlay;
            binding.modalRoot = modal;
            binding.modalBackground = modalBackground;
            binding.titleText = title;
            binding.metaRoot = metaRoot;
            binding.metaText = metaText;
            binding.themeActionRoot = themeActionRoot;
            binding.previewRoot = previewRoot;
            binding.footerActionRoot = footerActionRoot;
            return root.gameObject;
        }

    }
}

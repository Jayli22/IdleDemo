using IdleDemo.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.EditorTools
{
    public static partial class IdleDemoUiPrefabBuilder
    {
        private static GameObject CreateTrainingFacilityPanelPrefab()
        {
            var root = CreatePanelPrefab();
            root.name = "UI_TrainingFacilityPanel";
            Object.DestroyImmediate(root.GetComponent<RuntimeUiPanelPrefab>());
            var rootRect = root.GetComponent<RectTransform>();
            var rootLayout = root.GetComponent<LayoutElement>();
            rootLayout.minHeight = RuntimeUiTheme.TrainingFacilityPanelHeight;
            var rootGroup = root.GetComponent<VerticalLayoutGroup>();
            rootGroup.padding = new RectOffset(8, 8, 8, 8);
            rootGroup.spacing = 6f;

            var title = AddText(rootRect, "Title", string.Empty, 18, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            title.gameObject.AddComponent<LayoutElement>().minHeight = 24f;

            var facilityRoot = CreateHorizontalGroup("FacilityRoot", rootRect);
            var facilityGroup = facilityRoot.GetComponent<HorizontalLayoutGroup>();
            facilityGroup.padding = new RectOffset(0, 0, 0, 0);
            facilityGroup.spacing = 8f;
            facilityGroup.childForceExpandWidth = true;
            facilityGroup.childForceExpandHeight = false;
            facilityRoot.gameObject.AddComponent<LayoutElement>().minHeight = RuntimeUiTheme.TrainingFacilityCardHeight;

            var binding = root.AddComponent<RuntimeUiTrainingFacilityPanelPrefab>();
            binding.rectTransform = rootRect;
            binding.background = root.GetComponent<Image>();
            binding.titleText = title;
            binding.facilityRoot = facilityRoot;
            binding.layoutElement = rootLayout;
            return root;
        }

        private static GameObject CreateTrainingFacilityCardPrefab()
        {
            var root = CreatePanelPrefab();
            root.name = "UI_TrainingFacilityCard";
            Object.DestroyImmediate(root.GetComponent<RuntimeUiPanelPrefab>());
            var rootRect = root.GetComponent<RectTransform>();
            var rootLayout = root.GetComponent<LayoutElement>();
            rootLayout.minHeight = RuntimeUiTheme.TrainingFacilityCardHeight;
            var rootGroup = root.GetComponent<VerticalLayoutGroup>();
            rootGroup.padding = new RectOffset(8, 8, 8, 8);
            rootGroup.spacing = 6f;

            var body = CreateHorizontalGroup("Body", rootRect);
            var bodyGroup = body.GetComponent<HorizontalLayoutGroup>();
            bodyGroup.padding = new RectOffset(0, 0, 0, 0);
            bodyGroup.spacing = 8f;
            bodyGroup.childForceExpandWidth = false;
            bodyGroup.childForceExpandHeight = false;
            body.gameObject.AddComponent<LayoutElement>().minHeight = 74f;

            var iconRoot = CreateRect("IconRoot", body);
            var iconLayout = iconRoot.gameObject.AddComponent<LayoutElement>();
            iconLayout.minWidth = 54f;
            iconLayout.preferredWidth = 54f;
            iconLayout.minHeight = 54f;
            iconLayout.preferredHeight = 54f;
            iconLayout.flexibleWidth = 0f;

            var summary = CreateVerticalGroup("Summary", body);
            var summaryGroup = summary.GetComponent<VerticalLayoutGroup>();
            summaryGroup.padding = new RectOffset(0, 0, 0, 0);
            summaryGroup.spacing = 2f;
            summary.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
            var title = AddText(summary, "Title", string.Empty, 15, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            title.gameObject.AddComponent<LayoutElement>().minHeight = 22f;
            var detail = AddText(summary, "Detail", string.Empty, 12, RuntimeUiTheme.TextSecondary, FontStyle.Bold);
            detail.gameObject.AddComponent<LayoutElement>().minHeight = 34f;

            var actionButton = CreateShellButton(rootRect, "设为方向", 14);
            actionButton.gameObject.name = "ActionButton";
            var actionLayout = actionButton.GetComponent<LayoutElement>();
            actionLayout.minHeight = RuntimeUiTheme.ButtonHeight;
            actionLayout.flexibleWidth = 1f;

            var binding = root.AddComponent<RuntimeUiTrainingFacilityCardPrefab>();
            binding.rectTransform = rootRect;
            binding.background = root.GetComponent<Image>();
            binding.iconRoot = iconRoot;
            binding.titleText = title;
            binding.detailText = detail;
            binding.actionButton = actionButton;
            binding.actionBackground = actionButton.targetGraphic as Image;
            binding.actionLabel = actionButton.GetComponentInChildren<Text>(true);
            binding.layoutElement = rootLayout;
            return root;
        }

        private static GameObject CreateTeamEditorPanelPrefab()
        {
            var root = CreatePanelPrefab();
            root.name = "UI_TeamEditorPanel";
            Object.DestroyImmediate(root.GetComponent<RuntimeUiPanelPrefab>());
            var rootRect = root.GetComponent<RectTransform>();
            var rootLayout = root.GetComponent<LayoutElement>();
            rootLayout.minHeight = RuntimeUiTheme.TeamEditorPanelHeight;
            var rootGroup = root.GetComponent<VerticalLayoutGroup>();
            rootGroup.padding = new RectOffset(8, 8, 8, 8);
            rootGroup.spacing = 6f;

            var title = AddText(rootRect, "Title", string.Empty, 20, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            title.gameObject.AddComponent<LayoutElement>().minHeight = 26f;

            var rosterRoot = CreateHorizontalGroup("RosterRoot", rootRect);
            var rosterImage = AddImage(rosterRoot, RuntimeUiTheme.SurfaceInset);
            ApplyGraphicTreatment(rosterImage, RuntimeUiTheme.WithAlpha(RuntimeUiTheme.Stroke, 0.32f));
            var rosterGroup = rosterRoot.GetComponent<HorizontalLayoutGroup>();
            rosterGroup.padding = new RectOffset(8, 8, 5, 5);
            rosterGroup.spacing = 5f;
            rosterGroup.childForceExpandWidth = false;
            rosterGroup.childForceExpandHeight = false;
            rosterGroup.childAlignment = TextAnchor.MiddleLeft;
            rosterRoot.gameObject.AddComponent<LayoutElement>().minHeight = 56f;

            var actionRoot = CreateVerticalGroup("ActionRoot", rootRect);
            actionRoot.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(0, 0, 0, 0);
            actionRoot.gameObject.AddComponent<LayoutElement>().minHeight = RuntimeUiTheme.ButtonHeight;

            var candidateTitle = AddText(rootRect, "CandidateTitle", string.Empty, 18, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            candidateTitle.gameObject.AddComponent<LayoutElement>().minHeight = 22f;

            var candidateRoot = CreateVerticalGroup("CandidateRoot", rootRect);
            var candidateGroup = candidateRoot.GetComponent<VerticalLayoutGroup>();
            candidateGroup.padding = new RectOffset(0, 0, 0, 0);
            candidateGroup.spacing = 6f;
            candidateRoot.gameObject.AddComponent<LayoutElement>().minHeight = RuntimeUiTheme.TeamCandidateItemHeight * 2f + 6f;

            var activityRoot = CreateVerticalGroup("ActivityRoot", rootRect);
            activityRoot.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(0, 0, 0, 0);
            activityRoot.gameObject.AddComponent<LayoutElement>().minHeight = RuntimeUiTheme.IconTileHeight;

            var binding = root.AddComponent<RuntimeUiTeamEditorPanelPrefab>();
            binding.rectTransform = rootRect;
            binding.background = root.GetComponent<Image>();
            binding.titleText = title;
            binding.rosterRoot = rosterRoot;
            binding.actionRoot = actionRoot;
            binding.candidateTitleText = candidateTitle;
            binding.candidateRoot = candidateRoot;
            binding.activityRoot = activityRoot;
            binding.layoutElement = rootLayout;
            return root;
        }

        private static GameObject CreateTeamCandidateItemPrefab()
        {
            var root = CreatePanelPrefab();
            root.name = "UI_TeamCandidateItem";
            Object.DestroyImmediate(root.GetComponent<RuntimeUiPanelPrefab>());
            var rootRect = root.GetComponent<RectTransform>();
            var rootLayout = root.GetComponent<LayoutElement>();
            rootLayout.minHeight = RuntimeUiTheme.TeamCandidateItemHeight;
            var rootGroup = root.GetComponent<VerticalLayoutGroup>();
            rootGroup.padding = new RectOffset(6, 6, 6, 6);
            rootGroup.spacing = 0f;

            var body = CreateHorizontalGroup("Body", rootRect);
            var bodyGroup = body.GetComponent<HorizontalLayoutGroup>();
            bodyGroup.padding = new RectOffset(0, 0, 0, 0);
            bodyGroup.spacing = 8f;
            bodyGroup.childForceExpandWidth = false;
            bodyGroup.childForceExpandHeight = false;
            bodyGroup.childAlignment = TextAnchor.MiddleLeft;
            body.gameObject.AddComponent<LayoutElement>().minHeight = 58f;

            var portraitRoot = CreateRect("PortraitRoot", body);
            var portraitLayout = portraitRoot.gameObject.AddComponent<LayoutElement>();
            portraitLayout.minWidth = 46f;
            portraitLayout.preferredWidth = 46f;
            portraitLayout.minHeight = 46f;
            portraitLayout.preferredHeight = 46f;
            portraitLayout.flexibleWidth = 0f;

            var summary = CreateVerticalGroup("Summary", body);
            var summaryGroup = summary.GetComponent<VerticalLayoutGroup>();
            summaryGroup.padding = new RectOffset(0, 0, 0, 0);
            summaryGroup.spacing = 1f;
            summary.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
            var name = AddText(summary, "Name", string.Empty, 14, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            name.gameObject.AddComponent<LayoutElement>().minHeight = 22f;
            var meta = AddText(summary, "Meta", string.Empty, 12, RuntimeUiTheme.TextSecondary, FontStyle.Bold);
            meta.gameObject.AddComponent<LayoutElement>().minHeight = 20f;

            var actionButton = CreateShellButton(body, "加入", 13);
            actionButton.gameObject.name = "ActionButton";
            var actionLayout = actionButton.GetComponent<LayoutElement>();
            actionLayout.minWidth = 74f;
            actionLayout.preferredWidth = 74f;
            actionLayout.flexibleWidth = 0f;

            var binding = root.AddComponent<RuntimeUiTeamCandidateItemPrefab>();
            binding.rectTransform = rootRect;
            binding.background = root.GetComponent<Image>();
            binding.portraitRoot = portraitRoot;
            binding.nameText = name;
            binding.metaText = meta;
            binding.actionButton = actionButton;
            binding.actionBackground = actionButton.targetGraphic as Image;
            binding.actionLabel = actionButton.GetComponentInChildren<Text>(true);
            binding.layoutElement = rootLayout;
            return root;
        }
    }
}

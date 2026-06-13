using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public static class RuntimeUiPrefabCatalog
    {
        private const string RootPath = "IdleDemo/Prefabs/UI/";

        public static readonly string[] RequiredPrefabNames =
        {
            "UI_EventSystem",
            "UI_AppShell",
            "UI_Rect",
            "UI_Text",
            "UI_VerticalGroup",
            "UI_HorizontalGroup",
            "UI_Panel",
            "UI_Button",
            "UI_ArtHero",
            "UI_Portrait",
            "UI_IconTile",
            "UI_SmallIcon",
            "UI_ShareCard",
            "UI_SharePreviewFrame",
            "UI_ShareCard_Poster_V3",
            "UI_ShareCard_Lineup_V3",
            "UI_ShareActionPanel",
            "UI_DebugMenu",
            "UI_HomeTeamStatusPanel",
            "UI_HomePrimaryActionPanel",
            "UI_RecruitResourcePanel",
            "UI_PlayerCard",
            "UI_TeamCard",
            "UI_RecruitCandidateCard",
            "UI_TrainingFacilityPanel",
            "UI_TrainingFacilityCard",
            "UI_TeamEditorPanel",
            "UI_TeamCandidateItem",
            "UI_SelectedPlayerPanel",
            "UI_ShareModal",
            "UI_MatchConfigPanel",
            "UI_MatchLineupPanel",
            "UI_RoleSlot",
            "UI_RealtimeBattleMap",
            "UI_RealtimeMap_Backdrop",
            "UI_ReportPanel",
            "UI_ReportPlaybackControls",
            "UI_ShareCardBody",
            "UI_SharePosterPlate",
            "UI_SharePosterMetric",
            "UI_ActionRow",
            "UI_Column",
            "UI_MetricChip",
            "UI_InfoCard",
            "UI_ListPanel",
            "UI_TimelineRow",
            "UI_StatBar",
            "UI_BattlefieldMap",
            "UI_BattlefieldMap_Backdrop",
            "UI_MapOverlay",
            "UI_MapMarker",
            "UI_RealtimeMemberMarker",
            "UI_SharePosterText",
            "UI_SharePosterTimeline",
            "UI_SharePosterCallout",
            "UI_Toast",
            "UI_Page_Home",
            "UI_Page_Recruit",
            "UI_Page_Players",
            "UI_Page_Teams",
            "UI_Page_Training",
            "UI_Page_Match",
            "UI_Page_Showcase"
        };

        public static EventSystem InstantiateEventSystem()
        {
            var instance = InstantiateComponent<EventSystem>("UI_EventSystem", null);
            return instance;
        }

        public static RuntimeUiShellPrefab InstantiateShell()
        {
            return InstantiateComponent<RuntimeUiShellPrefab>("UI_AppShell", null);
        }

        public static RectTransform InstantiateRect(string name, Transform parent)
        {
            return InstantiateRectPrefab("UI_Rect", name, parent);
        }

        public static Text InstantiateText(Transform parent)
        {
            return InstantiateComponent<Text>("UI_Text", parent);
        }

        public static RectTransform InstantiateVerticalGroup(string name, Transform parent)
        {
            return InstantiateRectPrefab("UI_VerticalGroup", name, parent);
        }

        public static RectTransform InstantiateHorizontalGroup(string name, Transform parent)
        {
            return InstantiateRectPrefab("UI_HorizontalGroup", name, parent);
        }

        public static RuntimeUiPanelPrefab InstantiatePanel(Transform parent)
        {
            return InstantiateComponent<RuntimeUiPanelPrefab>("UI_Panel", parent);
        }

        public static RuntimeUiButtonPrefab InstantiateButton(Transform parent)
        {
            return InstantiateComponent<RuntimeUiButtonPrefab>("UI_Button", parent);
        }

        public static RuntimeUiArtHeroPrefab InstantiateArtHero(Transform parent)
        {
            return InstantiateComponent<RuntimeUiArtHeroPrefab>("UI_ArtHero", parent);
        }

        public static RuntimeUiPortraitPrefab InstantiatePortrait(Transform parent)
        {
            return InstantiateComponent<RuntimeUiPortraitPrefab>("UI_Portrait", parent);
        }

        public static RuntimeUiIconTilePrefab InstantiateIconTile(Transform parent)
        {
            return InstantiateComponent<RuntimeUiIconTilePrefab>("UI_IconTile", parent);
        }

        public static RuntimeUiSmallIconPrefab InstantiateSmallIcon(Transform parent)
        {
            return InstantiateComponent<RuntimeUiSmallIconPrefab>("UI_SmallIcon", parent);
        }

        public static RuntimeUiShareCardPrefab InstantiateShareCard(Transform parent)
        {
            return InstantiateComponent<RuntimeUiShareCardPrefab>("UI_ShareCard", parent);
        }

        public static RuntimeUiSharePreviewFramePrefab InstantiateSharePreviewFrame(Transform parent)
        {
            return InstantiateComponent<RuntimeUiSharePreviewFramePrefab>("UI_SharePreviewFrame", parent);
        }

        public static RuntimeUiSharePosterTemplatePrefab InstantiateSharePosterTemplate(Transform parent)
        {
            return InstantiateComponent<RuntimeUiSharePosterTemplatePrefab>("UI_ShareCard_Poster_V3", parent);
        }

        public static RuntimeUiShareLineupCardPrefab InstantiateShareLineupCardV3(Transform parent)
        {
            return InstantiateComponent<RuntimeUiShareLineupCardPrefab>("UI_ShareCard_Lineup_V3", parent);
        }

        public static RuntimeUiShareActionPanelPrefab InstantiateShareActionPanel(Transform parent)
        {
            return InstantiateComponent<RuntimeUiShareActionPanelPrefab>("UI_ShareActionPanel", parent);
        }

        public static RuntimeUiDebugMenuPrefab InstantiateDebugMenu(Transform parent)
        {
            return InstantiateComponent<RuntimeUiDebugMenuPrefab>("UI_DebugMenu", parent);
        }

        public static RuntimeUiHomeTeamStatusPanelPrefab InstantiateHomeTeamStatusPanel(Transform parent)
        {
            return InstantiateComponent<RuntimeUiHomeTeamStatusPanelPrefab>("UI_HomeTeamStatusPanel", parent);
        }

        public static RuntimeUiHomePrimaryActionPanelPrefab InstantiateHomePrimaryActionPanel(Transform parent)
        {
            return InstantiateComponent<RuntimeUiHomePrimaryActionPanelPrefab>("UI_HomePrimaryActionPanel", parent);
        }

        public static RuntimeUiRecruitResourcePanelPrefab InstantiateRecruitResourcePanel(Transform parent)
        {
            return InstantiateComponent<RuntimeUiRecruitResourcePanelPrefab>("UI_RecruitResourcePanel", parent);
        }

        public static RuntimeUiPlayerCardPrefab InstantiatePlayerCard(Transform parent)
        {
            return InstantiateComponent<RuntimeUiPlayerCardPrefab>("UI_PlayerCard", parent);
        }

        public static RuntimeUiTeamCardPrefab InstantiateTeamCard(Transform parent)
        {
            return InstantiateComponent<RuntimeUiTeamCardPrefab>("UI_TeamCard", parent);
        }

        public static RuntimeUiRecruitCandidatePrefab InstantiateRecruitCandidateCard(Transform parent)
        {
            return InstantiateComponent<RuntimeUiRecruitCandidatePrefab>("UI_RecruitCandidateCard", parent);
        }

        public static RuntimeUiTrainingFacilityPanelPrefab InstantiateTrainingFacilityPanel(Transform parent)
        {
            return InstantiateComponent<RuntimeUiTrainingFacilityPanelPrefab>("UI_TrainingFacilityPanel", parent);
        }

        public static RuntimeUiTrainingFacilityCardPrefab InstantiateTrainingFacilityCard(Transform parent)
        {
            return InstantiateComponent<RuntimeUiTrainingFacilityCardPrefab>("UI_TrainingFacilityCard", parent);
        }

        public static RuntimeUiTeamEditorPanelPrefab InstantiateTeamEditorPanel(Transform parent)
        {
            return InstantiateComponent<RuntimeUiTeamEditorPanelPrefab>("UI_TeamEditorPanel", parent);
        }

        public static RuntimeUiTeamCandidateItemPrefab InstantiateTeamCandidateItem(Transform parent)
        {
            return InstantiateComponent<RuntimeUiTeamCandidateItemPrefab>("UI_TeamCandidateItem", parent);
        }

        public static RuntimeUiSelectedPlayerPanelPrefab InstantiateSelectedPlayerPanel(Transform parent)
        {
            return InstantiateComponent<RuntimeUiSelectedPlayerPanelPrefab>("UI_SelectedPlayerPanel", parent);
        }

        public static RuntimeUiShareModalPrefab InstantiateShareModal(Transform parent)
        {
            return InstantiateComponent<RuntimeUiShareModalPrefab>("UI_ShareModal", parent);
        }

        public static RuntimeUiMatchConfigPanelPrefab InstantiateMatchConfigPanel(Transform parent)
        {
            return InstantiateComponent<RuntimeUiMatchConfigPanelPrefab>("UI_MatchConfigPanel", parent);
        }

        public static RuntimeUiMatchLineupPanelPrefab InstantiateMatchLineupPanel(Transform parent)
        {
            return InstantiateComponent<RuntimeUiMatchLineupPanelPrefab>("UI_MatchLineupPanel", parent);
        }

        public static RuntimeUiRoleSlotPrefab InstantiateRoleSlot(Transform parent)
        {
            return InstantiateComponent<RuntimeUiRoleSlotPrefab>("UI_RoleSlot", parent);
        }

        public static RuntimeUiRealtimeBattleMapPrefab InstantiateRealtimeBattleMap(Transform parent)
        {
            return InstantiateComponent<RuntimeUiRealtimeBattleMapPrefab>("UI_RealtimeBattleMap", parent);
        }

        public static RuntimeUiRealtimeMapBackdropPrefab InstantiateRealtimeMapBackdrop(Transform parent)
        {
            return InstantiateComponent<RuntimeUiRealtimeMapBackdropPrefab>("UI_RealtimeMap_Backdrop", parent);
        }

        public static RuntimeUiReportPanelPrefab InstantiateReportPanel(Transform parent)
        {
            return InstantiateComponent<RuntimeUiReportPanelPrefab>("UI_ReportPanel", parent);
        }

        public static RuntimeUiReportPlaybackControlsPrefab InstantiateReportPlaybackControls(Transform parent)
        {
            return InstantiateComponent<RuntimeUiReportPlaybackControlsPrefab>("UI_ReportPlaybackControls", parent);
        }

        public static RuntimeUiShareCardBodyPrefab InstantiateShareCardBody(Transform parent)
        {
            return InstantiateComponent<RuntimeUiShareCardBodyPrefab>("UI_ShareCardBody", parent);
        }

        public static RuntimeUiSharePosterPlatePrefab InstantiateSharePosterPlate(Transform parent)
        {
            return InstantiateComponent<RuntimeUiSharePosterPlatePrefab>("UI_SharePosterPlate", parent);
        }

        public static RuntimeUiSharePosterMetricPrefab InstantiateSharePosterMetric(Transform parent)
        {
            return InstantiateComponent<RuntimeUiSharePosterMetricPrefab>("UI_SharePosterMetric", parent);
        }

        public static RuntimeUiActionRowPrefab InstantiateActionRow(Transform parent)
        {
            return InstantiateComponent<RuntimeUiActionRowPrefab>("UI_ActionRow", parent);
        }

        public static RuntimeUiColumnPrefab InstantiateColumn(Transform parent)
        {
            return InstantiateComponent<RuntimeUiColumnPrefab>("UI_Column", parent);
        }

        public static RuntimeUiMetricChipPrefab InstantiateMetricChip(Transform parent)
        {
            return InstantiateComponent<RuntimeUiMetricChipPrefab>("UI_MetricChip", parent);
        }

        public static RuntimeUiInfoCardPrefab InstantiateInfoCard(Transform parent)
        {
            return InstantiateComponent<RuntimeUiInfoCardPrefab>("UI_InfoCard", parent);
        }

        public static RuntimeUiListPanelPrefab InstantiateListPanel(Transform parent)
        {
            return InstantiateComponent<RuntimeUiListPanelPrefab>("UI_ListPanel", parent);
        }

        public static RuntimeUiTimelineRowPrefab InstantiateTimelineRow(Transform parent)
        {
            return InstantiateComponent<RuntimeUiTimelineRowPrefab>("UI_TimelineRow", parent);
        }

        public static RuntimeUiStatBarPrefab InstantiateStatBar(Transform parent)
        {
            return InstantiateComponent<RuntimeUiStatBarPrefab>("UI_StatBar", parent);
        }

        public static RuntimeUiBattlefieldMapPrefab InstantiateBattlefieldMap(Transform parent)
        {
            return InstantiateComponent<RuntimeUiBattlefieldMapPrefab>("UI_BattlefieldMap", parent);
        }

        public static RuntimeUiBattlefieldMapBackdropPrefab InstantiateBattlefieldMapBackdrop(Transform parent)
        {
            return InstantiateComponent<RuntimeUiBattlefieldMapBackdropPrefab>("UI_BattlefieldMap_Backdrop", parent);
        }

        public static RuntimeUiMapOverlayPrefab InstantiateMapOverlay(Transform parent)
        {
            return InstantiateComponent<RuntimeUiMapOverlayPrefab>("UI_MapOverlay", parent);
        }

        public static RuntimeUiMapMarkerPrefab InstantiateMapMarker(Transform parent)
        {
            return InstantiateComponent<RuntimeUiMapMarkerPrefab>("UI_MapMarker", parent);
        }

        public static RuntimeUiRealtimeMemberMarkerPrefab InstantiateRealtimeMemberMarker(Transform parent)
        {
            return InstantiateComponent<RuntimeUiRealtimeMemberMarkerPrefab>("UI_RealtimeMemberMarker", parent);
        }

        public static RuntimeUiSharePosterTextPrefab InstantiateSharePosterText(Transform parent)
        {
            return InstantiateComponent<RuntimeUiSharePosterTextPrefab>("UI_SharePosterText", parent);
        }

        public static RuntimeUiSharePosterTimelinePrefab InstantiateSharePosterTimeline(Transform parent)
        {
            return InstantiateComponent<RuntimeUiSharePosterTimelinePrefab>("UI_SharePosterTimeline", parent);
        }

        public static RuntimeUiSharePosterCalloutPrefab InstantiateSharePosterCallout(Transform parent)
        {
            return InstantiateComponent<RuntimeUiSharePosterCalloutPrefab>("UI_SharePosterCallout", parent);
        }

        public static RuntimeUiToastPrefab InstantiateToast(Transform parent)
        {
            return InstantiateComponent<RuntimeUiToastPrefab>("UI_Toast", parent);
        }

        public static RuntimeUiPagePrefab InstantiateHomePage(Transform parent)
        {
            return InstantiateComponent<RuntimeUiPagePrefab>("UI_Page_Home", parent);
        }

        public static RuntimeUiPagePrefab InstantiateRecruitPage(Transform parent)
        {
            return InstantiateComponent<RuntimeUiPagePrefab>("UI_Page_Recruit", parent);
        }

        public static RuntimeUiPagePrefab InstantiatePlayersPage(Transform parent)
        {
            return InstantiateComponent<RuntimeUiPagePrefab>("UI_Page_Players", parent);
        }

        public static RuntimeUiPagePrefab InstantiateTeamsPage(Transform parent)
        {
            return InstantiateComponent<RuntimeUiPagePrefab>("UI_Page_Teams", parent);
        }

        public static RuntimeUiPagePrefab InstantiateTrainingPage(Transform parent)
        {
            return InstantiateComponent<RuntimeUiPagePrefab>("UI_Page_Training", parent);
        }

        public static RuntimeUiPagePrefab InstantiateMatchPage(Transform parent)
        {
            return InstantiateComponent<RuntimeUiPagePrefab>("UI_Page_Match", parent);
        }

        public static RuntimeUiPagePrefab InstantiateShowcasePage(Transform parent)
        {
            return InstantiateComponent<RuntimeUiPagePrefab>("UI_Page_Showcase", parent);
        }

        public static bool HasPrefab(string prefabName)
        {
            return Resources.Load<GameObject>(RootPath + prefabName) != null;
        }

        private static RectTransform InstantiateRectPrefab(string prefabName, string instanceName, Transform parent)
        {
            var rect = InstantiateComponent<RectTransform>(prefabName, parent);
            if (rect != null)
            {
                rect.gameObject.name = instanceName;
            }

            return rect;
        }

        private static T InstantiateComponent<T>(string prefabName, Transform parent) where T : Component
        {
            var prefab = Resources.Load<GameObject>(RootPath + prefabName);
            if (prefab == null)
            {
                throw new InvalidOperationException("Required UI prefab is missing from Resources: " + RootPath + prefabName);
            }

            var instance = UnityEngine.Object.Instantiate(prefab, parent, false);
            instance.name = prefab.name;
            var component = instance.GetComponent<T>();
            if (component == null)
            {
                UnityEngine.Object.Destroy(instance);
                throw new InvalidOperationException("Required UI prefab is missing component " + typeof(T).Name + ": " + RootPath + prefabName);
            }

            return component;
        }
    }
}

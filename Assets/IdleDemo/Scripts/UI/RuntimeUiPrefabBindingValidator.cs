using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    internal static partial class RuntimeUiPrefabBindingValidator
    {
        private const string RootPath = "IdleDemo/Prefabs/UI/";

        public static List<string> CollectErrors()
        {
            var errors = new List<string>();
            foreach (var prefabName in RuntimeUiPrefabCatalog.RequiredPrefabNames)
            {
                RequirePrefab(prefabName, errors);
            }

            ValidateEventSystem(errors);
            ValidateFoundation(errors);
            ValidateAtomicBindings(errors);
            ValidateBusinessBindings(errors);
            ValidateCommercialUiRules(errors);
            return errors;
        }

        private static void ValidateEventSystem(List<string> errors)
        {
            var prefab = RequirePrefab("UI_EventSystem", errors);
            if (prefab == null)
            {
                return;
            }

            Require(prefab.GetComponent<EventSystem>(), "UI_EventSystem", "EventSystem", errors);
            Require(prefab.GetComponent<StandaloneInputModule>(), "UI_EventSystem", "StandaloneInputModule", errors);
        }

        private static void ValidateFoundation(List<string> errors)
        {
            RequireComponent<RectTransform>("UI_Rect", errors);
            RequireComponent<Image>("UI_Rect", errors);
            RequireComponent<Text>("UI_Text", errors);
            RequireComponent<ContentSizeFitter>("UI_Text", errors);
            RequireComponent<LayoutElement>("UI_Text", errors);
            RequireComponent<VerticalLayoutGroup>("UI_VerticalGroup", errors);
            RequireComponent<Image>("UI_VerticalGroup", errors);
            RequireComponent<HorizontalLayoutGroup>("UI_HorizontalGroup", errors);
            RequireComponent<Image>("UI_HorizontalGroup", errors);
        }

        private static void ValidateAtomicBindings(List<string> errors)
        {
            var shell = RequireComponent<RuntimeUiShellPrefab>("UI_AppShell", errors);
            if (shell != null)
            {
                Require(shell.root, "UI_AppShell", "root", errors);
                Require(shell.clubText, "UI_AppShell", "clubText", errors);
                Require(shell.resourceText, "UI_AppShell", "resourceText", errors);
                Require(shell.debugButton, "UI_AppShell", "debugButton", errors);
                Require(shell.homeButton, "UI_AppShell", "homeButton", errors);
                Require(shell.recruitButton, "UI_AppShell", "recruitButton", errors);
                Require(shell.playersButton, "UI_AppShell", "playersButton", errors);
                Require(shell.teamsButton, "UI_AppShell", "teamsButton", errors);
                Require(shell.trainingButton, "UI_AppShell", "trainingButton", errors);
                Require(shell.matchButton, "UI_AppShell", "matchButton", errors);
                Require(shell.showcaseButton, "UI_AppShell", "showcaseButton", errors);
                Require(shell.questionsButton, "UI_AppShell", "questionsButton", errors);
                Require(shell.timeTitle, "UI_AppShell", "timeTitle", errors);
                Require(shell.idleText, "UI_AppShell", "idleText", errors);
                Require(shell.tournamentText, "UI_AppShell", "tournamentText", errors);
                Require(shell.idleFill, "UI_AppShell", "idleFill", errors);
                Require(shell.tournamentFill, "UI_AppShell", "tournamentFill", errors);
                Require(shell.contentRoot, "UI_AppShell", "contentRoot", errors);
                Require(shell.actionRoot, "UI_AppShell", "actionRoot", errors);
                Require(shell.modalRoot, "UI_AppShell", "modalRoot", errors);
                Require(shell.toastRoot, "UI_AppShell", "toastRoot", errors);
            }

            var panel = RequireComponent<RuntimeUiPanelPrefab>("UI_Panel", errors);
            if (panel != null)
            {
                Require(panel.rectTransform, "UI_Panel", "rectTransform", errors);
                Require(panel.background, "UI_Panel", "background", errors);
                Require(panel.layoutGroup, "UI_Panel", "layoutGroup", errors);
                Require(panel.layoutElement, "UI_Panel", "layoutElement", errors);
            }

            var button = RequireComponent<RuntimeUiButtonPrefab>("UI_Button", errors);
            if (button != null)
            {
                Require(button.rectTransform, "UI_Button", "rectTransform", errors);
                Require(button.background, "UI_Button", "background", errors);
                Require(button.button, "UI_Button", "button", errors);
                Require(button.label, "UI_Button", "label", errors);
                Require(button.layoutElement, "UI_Button", "layoutElement", errors);
            }

            var hero = RequireComponent<RuntimeUiArtHeroPrefab>("UI_ArtHero", errors);
            if (hero != null)
            {
                Require(hero.rectTransform, "UI_ArtHero", "rectTransform", errors);
                Require(hero.backgroundImage, "UI_ArtHero", "backgroundImage", errors);
                Require(hero.stripImage, "UI_ArtHero", "stripImage", errors);
                Require(hero.headerText, "UI_ArtHero", "headerText", errors);
                Require(hero.detailText, "UI_ArtHero", "detailText", errors);
                Require(hero.rootLayout, "UI_ArtHero", "rootLayout", errors);
                Require(hero.stripLayout, "UI_ArtHero", "stripLayout", errors);
                Require(hero.textLayout, "UI_ArtHero", "textLayout", errors);
            }

            var portrait = RequireComponent<RuntimeUiPortraitPrefab>("UI_Portrait", errors);
            if (portrait != null)
            {
                Require(portrait.rectTransform, "UI_Portrait", "rectTransform", errors);
                Require(portrait.frameImage, "UI_Portrait", "frameImage", errors);
                Require(portrait.portraitImage, "UI_Portrait", "portraitImage", errors);
                Require(portrait.nameText, "UI_Portrait", "nameText", errors);
                Require(portrait.rootLayout, "UI_Portrait", "rootLayout", errors);
                Require(portrait.imageLayout, "UI_Portrait", "imageLayout", errors);
                Require(portrait.nameLayout, "UI_Portrait", "nameLayout", errors);
            }

            var iconTile = RequireComponent<RuntimeUiIconTilePrefab>("UI_IconTile", errors);
            if (iconTile != null)
            {
                Require(iconTile.rectTransform, "UI_IconTile", "rectTransform", errors);
                Require(iconTile.background, "UI_IconTile", "background", errors);
                Require(iconTile.iconImage, "UI_IconTile", "iconImage", errors);
                Require(iconTile.titleText, "UI_IconTile", "titleText", errors);
                Require(iconTile.detailText, "UI_IconTile", "detailText", errors);
                Require(iconTile.rootLayout, "UI_IconTile", "rootLayout", errors);
                Require(iconTile.iconLayout, "UI_IconTile", "iconLayout", errors);
            }

            var smallIcon = RequireComponent<RuntimeUiSmallIconPrefab>("UI_SmallIcon", errors);
            if (smallIcon != null)
            {
                Require(smallIcon.rectTransform, "UI_SmallIcon", "rectTransform", errors);
                Require(smallIcon.iconImage, "UI_SmallIcon", "iconImage", errors);
                Require(smallIcon.layoutElement, "UI_SmallIcon", "layoutElement", errors);
            }

            var shareCard = RequireComponent<RuntimeUiShareCardPrefab>("UI_ShareCard", errors);
            if (shareCard != null)
            {
                Require(shareCard.rectTransform, "UI_ShareCard", "rectTransform", errors);
                Require(shareCard.background, "UI_ShareCard", "background", errors);
                Require(shareCard.shade, "UI_ShareCard", "shade", errors);
                Require(shareCard.rootLayout, "UI_ShareCard", "rootLayout", errors);
            }

            var previewFrame = RequireComponent<RuntimeUiSharePreviewFramePrefab>("UI_SharePreviewFrame", errors);
            if (previewFrame != null)
            {
                Require(previewFrame.rectTransform, "UI_SharePreviewFrame", "rectTransform", errors);
                Require(previewFrame.background, "UI_SharePreviewFrame", "background", errors);
                Require(previewFrame.safeArea, "UI_SharePreviewFrame", "safeArea", errors);
                Require(previewFrame.contentRoot, "UI_SharePreviewFrame", "contentRoot", errors);
                Require(previewFrame.layoutElement, "UI_SharePreviewFrame", "layoutElement", errors);
            }

            var sharePosterTemplate = RequireComponent<RuntimeUiSharePosterTemplatePrefab>("UI_ShareCard_Poster_V3", errors);
            if (sharePosterTemplate != null)
            {
                Require(sharePosterTemplate.rectTransform, "UI_ShareCard_Poster_V3", "rectTransform", errors);
                Require(sharePosterTemplate.background, "UI_ShareCard_Poster_V3", "background", errors);
                Require(sharePosterTemplate.shade, "UI_ShareCard_Poster_V3", "shade", errors);
                Require(sharePosterTemplate.ambientRoot, "UI_ShareCard_Poster_V3", "ambientRoot", errors);
                RequireArray(sharePosterTemplate.accentDecorations, 5, "UI_ShareCard_Poster_V3", "accentDecorations", errors);
                RequireArray(sharePosterTemplate.secondaryDecorations, 6, "UI_ShareCard_Poster_V3", "secondaryDecorations", errors);
                Require(sharePosterTemplate.contentRoot, "UI_ShareCard_Poster_V3", "contentRoot", errors);
                Require(sharePosterTemplate.rootLayout, "UI_ShareCard_Poster_V3", "rootLayout", errors);
            }

            var lineupCard = RequireComponent<RuntimeUiShareLineupCardPrefab>("UI_ShareCard_Lineup_V3", errors);
            if (lineupCard != null)
            {
                Require(lineupCard.rectTransform, "UI_ShareCard_Lineup_V3", "rectTransform", errors);
                Require(lineupCard.background, "UI_ShareCard_Lineup_V3", "background", errors);
                Require(lineupCard.layoutElement, "UI_ShareCard_Lineup_V3", "layoutElement", errors);
                Require(lineupCard.badgeText, "UI_ShareCard_Lineup_V3", "badgeText", errors);
                Require(lineupCard.topicText, "UI_ShareCard_Lineup_V3", "topicText", errors);
                Require(lineupCard.kickerText, "UI_ShareCard_Lineup_V3", "kickerText", errors);
                Require(lineupCard.titleText, "UI_ShareCard_Lineup_V3", "titleText", errors);
                Require(lineupCard.subtitleText, "UI_ShareCard_Lineup_V3", "subtitleText", errors);
                Require(lineupCard.footerText, "UI_ShareCard_Lineup_V3", "footerText", errors);
                RequireArray(lineupCard.slotNameTexts, 4, "UI_ShareCard_Lineup_V3", "slotNameTexts", errors);
                RequireArray(lineupCard.slotRoleTexts, 4, "UI_ShareCard_Lineup_V3", "slotRoleTexts", errors);
                RequireArray(lineupCard.metricValueTexts, 3, "UI_ShareCard_Lineup_V3", "metricValueTexts", errors);
                RequireArray(lineupCard.metricLabelTexts, 3, "UI_ShareCard_Lineup_V3", "metricLabelTexts", errors);
                if (lineupCard.layoutElement != null
                    && (Mathf.Abs(lineupCard.layoutElement.preferredWidth - 720f) > 1f || Mathf.Abs(lineupCard.layoutElement.preferredHeight - 960f) > 1f))
                {
                    errors.Add("UI_ShareCard_Lineup_V3 layout must keep the 720x960 design canvas.");
                }
            }

            var posterPlate = RequireComponent<RuntimeUiSharePosterPlatePrefab>("UI_SharePosterPlate", errors);
            if (posterPlate != null)
            {
                Require(posterPlate.rectTransform, "UI_SharePosterPlate", "rectTransform", errors);
                Require(posterPlate.background, "UI_SharePosterPlate", "background", errors);
                Require(posterPlate.outline, "UI_SharePosterPlate", "outline", errors);
                Require(posterPlate.layoutElement, "UI_SharePosterPlate", "layoutElement", errors);
            }

            var posterMetric = RequireComponent<RuntimeUiSharePosterMetricPrefab>("UI_SharePosterMetric", errors);
            if (posterMetric != null)
            {
                Require(posterMetric.rectTransform, "UI_SharePosterMetric", "rectTransform", errors);
                Require(posterMetric.background, "UI_SharePosterMetric", "background", errors);
                Require(posterMetric.outline, "UI_SharePosterMetric", "outline", errors);
                Require(posterMetric.valueText, "UI_SharePosterMetric", "valueText", errors);
                Require(posterMetric.labelText, "UI_SharePosterMetric", "labelText", errors);
                Require(posterMetric.layoutElement, "UI_SharePosterMetric", "layoutElement", errors);
            }

            var actionRow = RequireComponent<RuntimeUiActionRowPrefab>("UI_ActionRow", errors);
            if (actionRow != null)
            {
                Require(actionRow.rectTransform, "UI_ActionRow", "rectTransform", errors);
                Require(actionRow.layoutGroup, "UI_ActionRow", "layoutGroup", errors);
                Require(actionRow.layoutElement, "UI_ActionRow", "layoutElement", errors);
            }

            var column = RequireComponent<RuntimeUiColumnPrefab>("UI_Column", errors);
            if (column != null)
            {
                Require(column.rectTransform, "UI_Column", "rectTransform", errors);
                Require(column.layoutGroup, "UI_Column", "layoutGroup", errors);
                Require(column.layoutElement, "UI_Column", "layoutElement", errors);
            }

            var metricChip = RequireComponent<RuntimeUiMetricChipPrefab>("UI_MetricChip", errors);
            if (metricChip != null)
            {
                Require(metricChip.rectTransform, "UI_MetricChip", "rectTransform", errors);
                Require(metricChip.background, "UI_MetricChip", "background", errors);
                Require(metricChip.labelText, "UI_MetricChip", "labelText", errors);
                Require(metricChip.layoutElement, "UI_MetricChip", "layoutElement", errors);
            }

            var infoCard = RequireComponent<RuntimeUiInfoCardPrefab>("UI_InfoCard", errors);
            if (infoCard != null)
            {
                Require(infoCard.rectTransform, "UI_InfoCard", "rectTransform", errors);
                Require(infoCard.background, "UI_InfoCard", "background", errors);
                Require(infoCard.titleText, "UI_InfoCard", "titleText", errors);
                Require(infoCard.valueText, "UI_InfoCard", "valueText", errors);
                Require(infoCard.detailText, "UI_InfoCard", "detailText", errors);
                Require(infoCard.layoutElement, "UI_InfoCard", "layoutElement", errors);
            }

            var listPanel = RequireComponent<RuntimeUiListPanelPrefab>("UI_ListPanel", errors);
            if (listPanel != null)
            {
                Require(listPanel.rectTransform, "UI_ListPanel", "rectTransform", errors);
                Require(listPanel.background, "UI_ListPanel", "background", errors);
                Require(listPanel.titleText, "UI_ListPanel", "titleText", errors);
                Require(listPanel.contentRoot, "UI_ListPanel", "contentRoot", errors);
                Require(listPanel.layoutElement, "UI_ListPanel", "layoutElement", errors);
            }

            var timelineRow = RequireComponent<RuntimeUiTimelineRowPrefab>("UI_TimelineRow", errors);
            if (timelineRow != null)
            {
                Require(timelineRow.rectTransform, "UI_TimelineRow", "rectTransform", errors);
                Require(timelineRow.background, "UI_TimelineRow", "background", errors);
                Require(timelineRow.labelText, "UI_TimelineRow", "labelText", errors);
                Require(timelineRow.layoutElement, "UI_TimelineRow", "layoutElement", errors);
            }

            var statBar = RequireComponent<RuntimeUiStatBarPrefab>("UI_StatBar", errors);
            if (statBar != null)
            {
                Require(statBar.rectTransform, "UI_StatBar", "rectTransform", errors);
                Require(statBar.nameText, "UI_StatBar", "nameText", errors);
                Require(statBar.frameImage, "UI_StatBar", "frameImage", errors);
                Require(statBar.fillImage, "UI_StatBar", "fillImage", errors);
                Require(statBar.valueText, "UI_StatBar", "valueText", errors);
                Require(statBar.layoutElement, "UI_StatBar", "layoutElement", errors);
                Require(statBar.nameLayout, "UI_StatBar", "nameLayout", errors);
                Require(statBar.frameLayout, "UI_StatBar", "frameLayout", errors);
                Require(statBar.valueLayout, "UI_StatBar", "valueLayout", errors);
            }

            var battlefieldMap = RequireComponent<RuntimeUiBattlefieldMapPrefab>("UI_BattlefieldMap", errors);
            if (battlefieldMap != null)
            {
                Require(battlefieldMap.rectTransform, "UI_BattlefieldMap", "rectTransform", errors);
                Require(battlefieldMap.background, "UI_BattlefieldMap", "background", errors);
                Require(battlefieldMap.overlayRoot, "UI_BattlefieldMap", "overlayRoot", errors);
                Require(battlefieldMap.layoutElement, "UI_BattlefieldMap", "layoutElement", errors);
            }

            var battlefieldBackdrop = RequireComponent<RuntimeUiBattlefieldMapBackdropPrefab>("UI_BattlefieldMap_Backdrop", errors);
            if (battlefieldBackdrop != null)
            {
                Require(battlefieldBackdrop.rectTransform, "UI_BattlefieldMap_Backdrop", "rectTransform", errors);
                Require(battlefieldBackdrop.background, "UI_BattlefieldMap_Backdrop", "background", errors);
            }

            var mapOverlay = RequireComponent<RuntimeUiMapOverlayPrefab>("UI_MapOverlay", errors);
            if (mapOverlay != null)
            {
                Require(mapOverlay.rectTransform, "UI_MapOverlay", "rectTransform", errors);
                Require(mapOverlay.background, "UI_MapOverlay", "background", errors);
            }

            var mapMarker = RequireComponent<RuntimeUiMapMarkerPrefab>("UI_MapMarker", errors);
            if (mapMarker != null)
            {
                Require(mapMarker.rectTransform, "UI_MapMarker", "rectTransform", errors);
                Require(mapMarker.background, "UI_MapMarker", "background", errors);
                Require(mapMarker.labelText, "UI_MapMarker", "labelText", errors);
            }

            var memberMarker = RequireComponent<RuntimeUiRealtimeMemberMarkerPrefab>("UI_RealtimeMemberMarker", errors);
            if (memberMarker != null)
            {
                Require(memberMarker.rectTransform, "UI_RealtimeMemberMarker", "rectTransform", errors);
                Require(memberMarker.dotRect, "UI_RealtimeMemberMarker", "dotRect", errors);
                Require(memberMarker.dotImage, "UI_RealtimeMemberMarker", "dotImage", errors);
                Require(memberMarker.pingRect, "UI_RealtimeMemberMarker", "pingRect", errors);
                Require(memberMarker.pingImage, "UI_RealtimeMemberMarker", "pingImage", errors);
                Require(memberMarker.cardRect, "UI_RealtimeMemberMarker", "cardRect", errors);
                Require(memberMarker.cardImage, "UI_RealtimeMemberMarker", "cardImage", errors);
                Require(memberMarker.nameText, "UI_RealtimeMemberMarker", "nameText", errors);
            }

            var posterText = RequireComponent<RuntimeUiSharePosterTextPrefab>("UI_SharePosterText", errors);
            if (posterText != null)
            {
                Require(posterText.rectTransform, "UI_SharePosterText", "rectTransform", errors);
                Require(posterText.labelText, "UI_SharePosterText", "labelText", errors);
                Require(posterText.layoutElement, "UI_SharePosterText", "layoutElement", errors);
                Require(posterText.shadow, "UI_SharePosterText", "shadow", errors);
            }

            var posterTimeline = RequireComponent<RuntimeUiSharePosterTimelinePrefab>("UI_SharePosterTimeline", errors);
            if (posterTimeline != null)
            {
                Require(posterTimeline.rectTransform, "UI_SharePosterTimeline", "rectTransform", errors);
                Require(posterTimeline.background, "UI_SharePosterTimeline", "background", errors);
                Require(posterTimeline.outline, "UI_SharePosterTimeline", "outline", errors);
                Require(posterTimeline.phaseText, "UI_SharePosterTimeline", "phaseText", errors);
                Require(posterTimeline.copyText, "UI_SharePosterTimeline", "copyText", errors);
                Require(posterTimeline.layoutElement, "UI_SharePosterTimeline", "layoutElement", errors);
            }

            var posterCallout = RequireComponent<RuntimeUiSharePosterCalloutPrefab>("UI_SharePosterCallout", errors);
            if (posterCallout != null)
            {
                Require(posterCallout.rectTransform, "UI_SharePosterCallout", "rectTransform", errors);
                Require(posterCallout.background, "UI_SharePosterCallout", "background", errors);
                Require(posterCallout.outline, "UI_SharePosterCallout", "outline", errors);
                Require(posterCallout.bodyText, "UI_SharePosterCallout", "bodyText", errors);
                Require(posterCallout.layoutElement, "UI_SharePosterCallout", "layoutElement", errors);
            }

            var toast = RequireComponent<RuntimeUiToastPrefab>("UI_Toast", errors);
            if (toast != null)
            {
                Require(toast.rectTransform, "UI_Toast", "rectTransform", errors);
                Require(toast.background, "UI_Toast", "background", errors);
                Require(toast.label, "UI_Toast", "label", errors);
                Require(toast.canvasGroup, "UI_Toast", "canvasGroup", errors);
            }

            ValidatePagePrefab("UI_Page_Home", errors);
            ValidatePagePrefab("UI_Page_Recruit", errors);
            ValidatePagePrefab("UI_Page_Players", errors);
            ValidatePagePrefab("UI_Page_Teams", errors);
            ValidatePagePrefab("UI_Page_Training", errors);
            ValidatePagePrefab("UI_Page_Match", errors);
            ValidatePagePrefab("UI_Page_Showcase", errors);
        }

        private static void ValidateBusinessBindings(List<string> errors)
        {
            var playerCard = RequireComponent<RuntimeUiPlayerCardPrefab>("UI_PlayerCard", errors);
            if (playerCard != null)
            {
                Require(playerCard.rectTransform, "UI_PlayerCard", "rectTransform", errors);
                Require(playerCard.background, "UI_PlayerCard", "background", errors);
                Require(playerCard.selectButton, "UI_PlayerCard", "selectButton", errors);
                Require(playerCard.portraitRoot, "UI_PlayerCard", "portraitRoot", errors);
                Require(playerCard.detailRoot, "UI_PlayerCard", "detailRoot", errors);
                Require(playerCard.roleIconRoot, "UI_PlayerCard", "roleIconRoot", errors);
                Require(playerCard.titleText, "UI_PlayerCard", "titleText", errors);
                Require(playerCard.subtitleText, "UI_PlayerCard", "subtitleText", errors);
                Require(playerCard.statRoot, "UI_PlayerCard", "statRoot", errors);
                Require(playerCard.actionRoot, "UI_PlayerCard", "actionRoot", errors);
                Require(playerCard.layoutElement, "UI_PlayerCard", "layoutElement", errors);
            }

            var teamCard = RequireComponent<RuntimeUiTeamCardPrefab>("UI_TeamCard", errors);
            if (teamCard != null)
            {
                Require(teamCard.rectTransform, "UI_TeamCard", "rectTransform", errors);
                Require(teamCard.background, "UI_TeamCard", "background", errors);
                Require(teamCard.titleText, "UI_TeamCard", "titleText", errors);
                Require(teamCard.portraitRoot, "UI_TeamCard", "portraitRoot", errors);
                Require(teamCard.statusText, "UI_TeamCard", "statusText", errors);
                Require(teamCard.actionRoot, "UI_TeamCard", "actionRoot", errors);
                Require(teamCard.layoutElement, "UI_TeamCard", "layoutElement", errors);
            }

            var recruitCard = RequireComponent<RuntimeUiRecruitCandidatePrefab>("UI_RecruitCandidateCard", errors);
            if (recruitCard != null)
            {
                Require(recruitCard.rectTransform, "UI_RecruitCandidateCard", "rectTransform", errors);
                Require(recruitCard.background, "UI_RecruitCandidateCard", "background", errors);
                Require(recruitCard.rarityStripe, "UI_RecruitCandidateCard", "rarityStripe", errors);
                Require(recruitCard.portraitRoot, "UI_RecruitCandidateCard", "portraitRoot", errors);
                Require(recruitCard.nameText, "UI_RecruitCandidateCard", "nameText", errors);
                Require(recruitCard.metaText, "UI_RecruitCandidateCard", "metaText", errors);
                Require(recruitCard.traitText, "UI_RecruitCandidateCard", "traitText", errors);
                Require(recruitCard.actionRoot, "UI_RecruitCandidateCard", "actionRoot", errors);
                Require(recruitCard.layoutElement, "UI_RecruitCandidateCard", "layoutElement", errors);
            }

            var shareActionPanel = RequireComponent<RuntimeUiShareActionPanelPrefab>("UI_ShareActionPanel", errors);
            if (shareActionPanel != null)
            {
                Require(shareActionPanel.rectTransform, "UI_ShareActionPanel", "rectTransform", errors);
                Require(shareActionPanel.background, "UI_ShareActionPanel", "background", errors);
                Require(shareActionPanel.titleText, "UI_ShareActionPanel", "titleText", errors);
                Require(shareActionPanel.actionRoot, "UI_ShareActionPanel", "actionRoot", errors);
                Require(shareActionPanel.layoutElement, "UI_ShareActionPanel", "layoutElement", errors);
            }

            var debugMenu = RequireComponent<RuntimeUiDebugMenuPrefab>("UI_DebugMenu", errors);
            if (debugMenu != null)
            {
                Require(debugMenu.rectTransform, "UI_DebugMenu", "rectTransform", errors);
                Require(debugMenu.background, "UI_DebugMenu", "background", errors);
                Require(debugMenu.titleText, "UI_DebugMenu", "titleText", errors);
                Require(debugMenu.actionRoot, "UI_DebugMenu", "actionRoot", errors);
                Require(debugMenu.layoutElement, "UI_DebugMenu", "layoutElement", errors);
            }

            var homeTeamStatusPanel = RequireComponent<RuntimeUiHomeTeamStatusPanelPrefab>("UI_HomeTeamStatusPanel", errors);
            if (homeTeamStatusPanel != null)
            {
                Require(homeTeamStatusPanel.rectTransform, "UI_HomeTeamStatusPanel", "rectTransform", errors);
                Require(homeTeamStatusPanel.background, "UI_HomeTeamStatusPanel", "background", errors);
                Require(homeTeamStatusPanel.titleText, "UI_HomeTeamStatusPanel", "titleText", errors);
                Require(homeTeamStatusPanel.teamRoot, "UI_HomeTeamStatusPanel", "teamRoot", errors);
                Require(homeTeamStatusPanel.layoutElement, "UI_HomeTeamStatusPanel", "layoutElement", errors);
            }

            var homePrimaryActionPanel = RequireComponent<RuntimeUiHomePrimaryActionPanelPrefab>("UI_HomePrimaryActionPanel", errors);
            if (homePrimaryActionPanel != null)
            {
                Require(homePrimaryActionPanel.rectTransform, "UI_HomePrimaryActionPanel", "rectTransform", errors);
                Require(homePrimaryActionPanel.background, "UI_HomePrimaryActionPanel", "background", errors);
                Require(homePrimaryActionPanel.titleText, "UI_HomePrimaryActionPanel", "titleText", errors);
                Require(homePrimaryActionPanel.actionRoot, "UI_HomePrimaryActionPanel", "actionRoot", errors);
                Require(homePrimaryActionPanel.layoutElement, "UI_HomePrimaryActionPanel", "layoutElement", errors);
            }

            var recruitResourcePanel = RequireComponent<RuntimeUiRecruitResourcePanelPrefab>("UI_RecruitResourcePanel", errors);
            if (recruitResourcePanel != null)
            {
                Require(recruitResourcePanel.rectTransform, "UI_RecruitResourcePanel", "rectTransform", errors);
                Require(recruitResourcePanel.background, "UI_RecruitResourcePanel", "background", errors);
                Require(recruitResourcePanel.summaryText, "UI_RecruitResourcePanel", "summaryText", errors);
                Require(recruitResourcePanel.actionRoot, "UI_RecruitResourcePanel", "actionRoot", errors);
                Require(recruitResourcePanel.layoutElement, "UI_RecruitResourcePanel", "layoutElement", errors);
            }

            var trainingFacilityPanel = RequireComponent<RuntimeUiTrainingFacilityPanelPrefab>("UI_TrainingFacilityPanel", errors);
            if (trainingFacilityPanel != null)
            {
                Require(trainingFacilityPanel.rectTransform, "UI_TrainingFacilityPanel", "rectTransform", errors);
                Require(trainingFacilityPanel.background, "UI_TrainingFacilityPanel", "background", errors);
                Require(trainingFacilityPanel.titleText, "UI_TrainingFacilityPanel", "titleText", errors);
                Require(trainingFacilityPanel.facilityRoot, "UI_TrainingFacilityPanel", "facilityRoot", errors);
                Require(trainingFacilityPanel.layoutElement, "UI_TrainingFacilityPanel", "layoutElement", errors);
            }

            var trainingFacilityCard = RequireComponent<RuntimeUiTrainingFacilityCardPrefab>("UI_TrainingFacilityCard", errors);
            if (trainingFacilityCard != null)
            {
                Require(trainingFacilityCard.rectTransform, "UI_TrainingFacilityCard", "rectTransform", errors);
                Require(trainingFacilityCard.background, "UI_TrainingFacilityCard", "background", errors);
                Require(trainingFacilityCard.iconRoot, "UI_TrainingFacilityCard", "iconRoot", errors);
                Require(trainingFacilityCard.titleText, "UI_TrainingFacilityCard", "titleText", errors);
                Require(trainingFacilityCard.detailText, "UI_TrainingFacilityCard", "detailText", errors);
                Require(trainingFacilityCard.actionButton, "UI_TrainingFacilityCard", "actionButton", errors);
                Require(trainingFacilityCard.actionBackground, "UI_TrainingFacilityCard", "actionBackground", errors);
                Require(trainingFacilityCard.actionLabel, "UI_TrainingFacilityCard", "actionLabel", errors);
                Require(trainingFacilityCard.layoutElement, "UI_TrainingFacilityCard", "layoutElement", errors);
            }

            var teamEditorPanel = RequireComponent<RuntimeUiTeamEditorPanelPrefab>("UI_TeamEditorPanel", errors);
            if (teamEditorPanel != null)
            {
                Require(teamEditorPanel.rectTransform, "UI_TeamEditorPanel", "rectTransform", errors);
                Require(teamEditorPanel.background, "UI_TeamEditorPanel", "background", errors);
                Require(teamEditorPanel.titleText, "UI_TeamEditorPanel", "titleText", errors);
                Require(teamEditorPanel.rosterRoot, "UI_TeamEditorPanel", "rosterRoot", errors);
                Require(teamEditorPanel.actionRoot, "UI_TeamEditorPanel", "actionRoot", errors);
                Require(teamEditorPanel.candidateTitleText, "UI_TeamEditorPanel", "candidateTitleText", errors);
                Require(teamEditorPanel.candidateRoot, "UI_TeamEditorPanel", "candidateRoot", errors);
                Require(teamEditorPanel.activityRoot, "UI_TeamEditorPanel", "activityRoot", errors);
                Require(teamEditorPanel.layoutElement, "UI_TeamEditorPanel", "layoutElement", errors);
            }

            var teamCandidate = RequireComponent<RuntimeUiTeamCandidateItemPrefab>("UI_TeamCandidateItem", errors);
            if (teamCandidate != null)
            {
                Require(teamCandidate.rectTransform, "UI_TeamCandidateItem", "rectTransform", errors);
                Require(teamCandidate.background, "UI_TeamCandidateItem", "background", errors);
                Require(teamCandidate.portraitRoot, "UI_TeamCandidateItem", "portraitRoot", errors);
                Require(teamCandidate.nameText, "UI_TeamCandidateItem", "nameText", errors);
                Require(teamCandidate.metaText, "UI_TeamCandidateItem", "metaText", errors);
                Require(teamCandidate.actionButton, "UI_TeamCandidateItem", "actionButton", errors);
                Require(teamCandidate.actionBackground, "UI_TeamCandidateItem", "actionBackground", errors);
                Require(teamCandidate.actionLabel, "UI_TeamCandidateItem", "actionLabel", errors);
                Require(teamCandidate.layoutElement, "UI_TeamCandidateItem", "layoutElement", errors);
            }

            var selectedPanel = RequireComponent<RuntimeUiSelectedPlayerPanelPrefab>("UI_SelectedPlayerPanel", errors);
            if (selectedPanel != null)
            {
                Require(selectedPanel.rectTransform, "UI_SelectedPlayerPanel", "rectTransform", errors);
                Require(selectedPanel.background, "UI_SelectedPlayerPanel", "background", errors);
                Require(selectedPanel.portraitRoot, "UI_SelectedPlayerPanel", "portraitRoot", errors);
                Require(selectedPanel.titleText, "UI_SelectedPlayerPanel", "titleText", errors);
                Require(selectedPanel.subtitleText, "UI_SelectedPlayerPanel", "subtitleText", errors);
                Require(selectedPanel.traitText, "UI_SelectedPlayerPanel", "traitText", errors);
                Require(selectedPanel.roleActionRoot, "UI_SelectedPlayerPanel", "roleActionRoot", errors);
                Require(selectedPanel.trainingActionRoot, "UI_SelectedPlayerPanel", "trainingActionRoot", errors);
                Require(selectedPanel.executeActionRoot, "UI_SelectedPlayerPanel", "executeActionRoot", errors);
                Require(selectedPanel.layoutElement, "UI_SelectedPlayerPanel", "layoutElement", errors);
            }

            var shareModal = RequireComponent<RuntimeUiShareModalPrefab>("UI_ShareModal", errors);
            if (shareModal != null)
            {
                Require(shareModal.rectTransform, "UI_ShareModal", "rectTransform", errors);
                Require(shareModal.overlay, "UI_ShareModal", "overlay", errors);
                Require(shareModal.modalRoot, "UI_ShareModal", "modalRoot", errors);
                Require(shareModal.modalBackground, "UI_ShareModal", "modalBackground", errors);
                Require(shareModal.titleText, "UI_ShareModal", "titleText", errors);
                Require(shareModal.metaRoot, "UI_ShareModal", "metaRoot", errors);
                Require(shareModal.metaText, "UI_ShareModal", "metaText", errors);
                Require(shareModal.themeActionRoot, "UI_ShareModal", "themeActionRoot", errors);
                Require(shareModal.previewRoot, "UI_ShareModal", "previewRoot", errors);
                Require(shareModal.footerActionRoot, "UI_ShareModal", "footerActionRoot", errors);
            }

            var matchConfigPanel = RequireComponent<RuntimeUiMatchConfigPanelPrefab>("UI_MatchConfigPanel", errors);
            if (matchConfigPanel != null)
            {
                Require(matchConfigPanel.rectTransform, "UI_MatchConfigPanel", "rectTransform", errors);
                Require(matchConfigPanel.background, "UI_MatchConfigPanel", "background", errors);
                Require(matchConfigPanel.titleText, "UI_MatchConfigPanel", "titleText", errors);
                Require(matchConfigPanel.contentRoot, "UI_MatchConfigPanel", "contentRoot", errors);
                Require(matchConfigPanel.actionRoot, "UI_MatchConfigPanel", "actionRoot", errors);
                Require(matchConfigPanel.layoutElement, "UI_MatchConfigPanel", "layoutElement", errors);
            }

            var matchLineupPanel = RequireComponent<RuntimeUiMatchLineupPanelPrefab>("UI_MatchLineupPanel", errors);
            if (matchLineupPanel != null)
            {
                Require(matchLineupPanel.rectTransform, "UI_MatchLineupPanel", "rectTransform", errors);
                Require(matchLineupPanel.background, "UI_MatchLineupPanel", "background", errors);
                Require(matchLineupPanel.titleText, "UI_MatchLineupPanel", "titleText", errors);
                Require(matchLineupPanel.slotRoot, "UI_MatchLineupPanel", "slotRoot", errors);
                Require(matchLineupPanel.actionRoot, "UI_MatchLineupPanel", "actionRoot", errors);
                Require(matchLineupPanel.layoutElement, "UI_MatchLineupPanel", "layoutElement", errors);
            }

            var roleSlot = RequireComponent<RuntimeUiRoleSlotPrefab>("UI_RoleSlot", errors);
            if (roleSlot != null)
            {
                Require(roleSlot.rectTransform, "UI_RoleSlot", "rectTransform", errors);
                Require(roleSlot.background, "UI_RoleSlot", "background", errors);
                Require(roleSlot.portraitRoot, "UI_RoleSlot", "portraitRoot", errors);
                Require(roleSlot.roleText, "UI_RoleSlot", "roleText", errors);
                Require(roleSlot.actionRoot, "UI_RoleSlot", "actionRoot", errors);
                Require(roleSlot.layoutElement, "UI_RoleSlot", "layoutElement", errors);
            }

            var realtimeMap = RequireComponent<RuntimeUiRealtimeBattleMapPrefab>("UI_RealtimeBattleMap", errors);
            if (realtimeMap != null)
            {
                Require(realtimeMap.rectTransform, "UI_RealtimeBattleMap", "rectTransform", errors);
                Require(realtimeMap.background, "UI_RealtimeBattleMap", "background", errors);
                Require(realtimeMap.overlayRoot, "UI_RealtimeBattleMap", "overlayRoot", errors);
                Require(realtimeMap.layoutElement, "UI_RealtimeBattleMap", "layoutElement", errors);
            }

            var realtimeBackdrop = RequireComponent<RuntimeUiRealtimeMapBackdropPrefab>("UI_RealtimeMap_Backdrop", errors);
            if (realtimeBackdrop != null)
            {
                Require(realtimeBackdrop.rectTransform, "UI_RealtimeMap_Backdrop", "rectTransform", errors);
                Require(realtimeBackdrop.background, "UI_RealtimeMap_Backdrop", "background", errors);
            }

            var reportPanel = RequireComponent<RuntimeUiReportPanelPrefab>("UI_ReportPanel", errors);
            if (reportPanel != null)
            {
                Require(reportPanel.rectTransform, "UI_ReportPanel", "rectTransform", errors);
                Require(reportPanel.background, "UI_ReportPanel", "background", errors);
                Require(reportPanel.titleText, "UI_ReportPanel", "titleText", errors);
                Require(reportPanel.tabRoot, "UI_ReportPanel", "tabRoot", errors);
                Require(reportPanel.contentRoot, "UI_ReportPanel", "contentRoot", errors);
                Require(reportPanel.layoutElement, "UI_ReportPanel", "layoutElement", errors);
            }

            var reportControls = RequireComponent<RuntimeUiReportPlaybackControlsPrefab>("UI_ReportPlaybackControls", errors);
            if (reportControls != null)
            {
                Require(reportControls.rectTransform, "UI_ReportPlaybackControls", "rectTransform", errors);
                Require(reportControls.background, "UI_ReportPlaybackControls", "background", errors);
                Require(reportControls.actionRoot, "UI_ReportPlaybackControls", "actionRoot", errors);
                Require(reportControls.layoutElement, "UI_ReportPlaybackControls", "layoutElement", errors);
            }

            var shareBody = RequireComponent<RuntimeUiShareCardBodyPrefab>("UI_ShareCardBody", errors);
            if (shareBody != null)
            {
                Require(shareBody.rectTransform, "UI_ShareCardBody", "rectTransform", errors);
                Require(shareBody.topBandRoot, "UI_ShareCardBody", "topBandRoot", errors);
                Require(shareBody.badgeText, "UI_ShareCardBody", "badgeText", errors);
                Require(shareBody.topicText, "UI_ShareCardBody", "topicText", errors);
                Require(shareBody.contentRoot, "UI_ShareCardBody", "contentRoot", errors);
                Require(shareBody.layoutElement, "UI_ShareCardBody", "layoutElement", errors);
            }
        }

        private static GameObject RequirePrefab(string prefabName, List<string> errors)
        {
            var prefab = Resources.Load<GameObject>(RootPath + prefabName);
            if (prefab == null)
            {
                errors.Add(prefabName + " is missing.");
            }

            return prefab;
        }

        private static T RequireComponent<T>(string prefabName, List<string> errors) where T : Component
        {
            var prefab = RequirePrefab(prefabName, errors);
            if (prefab == null)
            {
                return null;
            }

            var component = prefab.GetComponent<T>();
            Require(component, prefabName, typeof(T).Name, errors);
            return component;
        }

        private static void ValidatePagePrefab(string prefabName, List<string> errors)
        {
            var page = RequireComponent<RuntimeUiPagePrefab>(prefabName, errors);
            if (page == null)
            {
                return;
            }

            Require(page.rectTransform, prefabName, "rectTransform", errors);
            Require(page.background, prefabName, "background", errors);
            Require(page.layoutElement, prefabName, "layoutElement", errors);
            Require(page.heroRoot, prefabName, "heroRoot", errors);
            Require(page.heroBackgroundImage, prefabName, "heroBackgroundImage", errors);
            Require(page.heroShadeImage, prefabName, "heroShadeImage", errors);
            Require(page.heroLayoutElement, prefabName, "heroLayoutElement", errors);
            Require(page.heroEyebrowText, prefabName, "heroEyebrowText", errors);
            Require(page.heroTitleText, prefabName, "heroTitleText", errors);
            Require(page.heroBodyText, prefabName, "heroBodyText", errors);
            Require(page.heroCalloutText, prefabName, "heroCalloutText", errors);
            Require(page.primarySectionRoot, prefabName, "primarySectionRoot", errors);
            Require(page.primaryTitleText, prefabName, "primaryTitleText", errors);
            Require(page.primarySubtitleText, prefabName, "primarySubtitleText", errors);
            Require(page.primaryRoot, prefabName, "primaryRoot", errors);
            Require(page.secondarySectionRoot, prefabName, "secondarySectionRoot", errors);
            Require(page.secondaryTitleText, prefabName, "secondaryTitleText", errors);
            Require(page.secondarySubtitleText, prefabName, "secondarySubtitleText", errors);
            Require(page.secondaryRoot, prefabName, "secondaryRoot", errors);
            Require(page.tertiarySectionRoot, prefabName, "tertiarySectionRoot", errors);
            Require(page.tertiaryTitleText, prefabName, "tertiaryTitleText", errors);
            Require(page.tertiarySubtitleText, prefabName, "tertiarySubtitleText", errors);
            Require(page.tertiaryRoot, prefabName, "tertiaryRoot", errors);
            RequireMin(page.heroLayoutElement, prefabName, "minHeight", RuntimeUiTheme.HeroHeight, errors);
            RequireOutline(page.background, prefabName, errors);
            RequireOutline(page.heroBackgroundImage, prefabName, errors);
        }

        private static void Require(Object value, string prefabName, string fieldName, List<string> errors)
        {
            if (value == null)
            {
                errors.Add(prefabName + "." + fieldName + " is not bound.");
            }
        }

        private static void RequireArray(Object[] values, int expectedLength, string prefabName, string fieldName, List<string> errors)
        {
            if (values == null || values.Length != expectedLength)
            {
                errors.Add(prefabName + "." + fieldName + " must bind " + expectedLength + " entries.");
                return;
            }

            for (var i = 0; i < values.Length; i++)
            {
                if (values[i] == null)
                {
                    errors.Add(prefabName + "." + fieldName + "[" + i + "] is not bound.");
                }
            }
        }

    }
}

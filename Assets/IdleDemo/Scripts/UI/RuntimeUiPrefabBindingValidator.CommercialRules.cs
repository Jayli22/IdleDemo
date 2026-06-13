using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    internal static partial class RuntimeUiPrefabBindingValidator
    {
        private static void ValidateCommercialUiRules(List<string> errors)
        {
            var button = Resources.Load<GameObject>(RootPath + "UI_Button");
            var buttonBinding = button == null ? null : button.GetComponent<RuntimeUiButtonPrefab>();
            if (buttonBinding != null)
            {
                RequireMin(buttonBinding.layoutElement, "UI_Button", "minHeight", RuntimeUiTheme.ButtonHeight, errors);
                RequireMin(buttonBinding.layoutElement, "UI_Button", "minWidth", RuntimeUiTheme.ButtonMinWidth, errors);
                RequireOutline(buttonBinding.background, "UI_Button", errors);
            }

            var panel = Resources.Load<GameObject>(RootPath + "UI_Panel");
            var panelBinding = panel == null ? null : panel.GetComponent<RuntimeUiPanelPrefab>();
            if (panelBinding != null)
            {
                RequireMin(panelBinding.layoutElement, "UI_Panel", "minHeight", 44f, errors);
                RequireOutline(panelBinding.background, "UI_Panel", errors);
            }

            var hero = Resources.Load<GameObject>(RootPath + "UI_ArtHero");
            var heroBinding = hero == null ? null : hero.GetComponent<RuntimeUiArtHeroPrefab>();
            if (heroBinding != null)
            {
                RequireMin(heroBinding.rootLayout, "UI_ArtHero", "minHeight", RuntimeUiTheme.HeroHeight, errors);
                RequireMin(heroBinding.stripLayout, "UI_ArtHero", "minWidth", RuntimeUiTheme.HeroStripWidth, errors);
                RequireMin(heroBinding.stripLayout, "UI_ArtHero", "minHeight", RuntimeUiTheme.HeroStripHeight, errors);
                RequireOutline(heroBinding.backgroundImage, "UI_ArtHero", errors);
            }

            var portrait = Resources.Load<GameObject>(RootPath + "UI_Portrait");
            var portraitBinding = portrait == null ? null : portrait.GetComponent<RuntimeUiPortraitPrefab>();
            if (portraitBinding != null && portraitBinding.portraitImage != null && !portraitBinding.portraitImage.preserveAspect)
            {
                errors.Add("UI_Portrait.portraitImage must preserve aspect.");
            }

            var playerCard = Resources.Load<GameObject>(RootPath + "UI_PlayerCard");
            var playerCardBinding = playerCard == null ? null : playerCard.GetComponent<RuntimeUiPlayerCardPrefab>();
            if (playerCardBinding != null)
            {
                RequireMin(playerCardBinding.layoutElement, "UI_PlayerCard", "minHeight", RuntimeUiTheme.PlayerCardHeight, errors);
            }

            var recruitCard = Resources.Load<GameObject>(RootPath + "UI_RecruitCandidateCard");
            var recruitCardBinding = recruitCard == null ? null : recruitCard.GetComponent<RuntimeUiRecruitCandidatePrefab>();
            if (recruitCardBinding != null)
            {
                RequireMin(recruitCardBinding.layoutElement, "UI_RecruitCandidateCard", "minHeight", RuntimeUiTheme.RecruitCardHeight, errors);
            }

            var shareActionPanel = Resources.Load<GameObject>(RootPath + "UI_ShareActionPanel");
            var shareActionPanelBinding = shareActionPanel == null ? null : shareActionPanel.GetComponent<RuntimeUiShareActionPanelPrefab>();
            if (shareActionPanelBinding != null)
            {
                RequireMin(shareActionPanelBinding.layoutElement, "UI_ShareActionPanel", "minHeight", RuntimeUiTheme.ShareActionPanelHeight, errors);
                RequireOutline(shareActionPanelBinding.background, "UI_ShareActionPanel", errors);
            }

            var homeTeamStatusPanel = Resources.Load<GameObject>(RootPath + "UI_HomeTeamStatusPanel");
            var homeTeamStatusPanelBinding = homeTeamStatusPanel == null ? null : homeTeamStatusPanel.GetComponent<RuntimeUiHomeTeamStatusPanelPrefab>();
            if (homeTeamStatusPanelBinding != null)
            {
                RequireMin(homeTeamStatusPanelBinding.layoutElement, "UI_HomeTeamStatusPanel", "minHeight", RuntimeUiTheme.HomeTeamStatusPanelHeight, errors);
                RequireOutline(homeTeamStatusPanelBinding.background, "UI_HomeTeamStatusPanel", errors);
            }

            var homePrimaryActionPanel = Resources.Load<GameObject>(RootPath + "UI_HomePrimaryActionPanel");
            var homePrimaryActionPanelBinding = homePrimaryActionPanel == null ? null : homePrimaryActionPanel.GetComponent<RuntimeUiHomePrimaryActionPanelPrefab>();
            if (homePrimaryActionPanelBinding != null)
            {
                RequireMin(homePrimaryActionPanelBinding.layoutElement, "UI_HomePrimaryActionPanel", "minHeight", RuntimeUiTheme.HomePrimaryActionPanelHeight, errors);
                RequireOutline(homePrimaryActionPanelBinding.background, "UI_HomePrimaryActionPanel", errors);
            }

            var recruitResourcePanel = Resources.Load<GameObject>(RootPath + "UI_RecruitResourcePanel");
            var recruitResourcePanelBinding = recruitResourcePanel == null ? null : recruitResourcePanel.GetComponent<RuntimeUiRecruitResourcePanelPrefab>();
            if (recruitResourcePanelBinding != null)
            {
                RequireMin(recruitResourcePanelBinding.layoutElement, "UI_RecruitResourcePanel", "minHeight", RuntimeUiTheme.RecruitResourcePanelHeight, errors);
                RequireOutline(recruitResourcePanelBinding.background, "UI_RecruitResourcePanel", errors);
            }

            var trainingFacilityPanel = Resources.Load<GameObject>(RootPath + "UI_TrainingFacilityPanel");
            var trainingFacilityPanelBinding = trainingFacilityPanel == null ? null : trainingFacilityPanel.GetComponent<RuntimeUiTrainingFacilityPanelPrefab>();
            if (trainingFacilityPanelBinding != null)
            {
                RequireMin(trainingFacilityPanelBinding.layoutElement, "UI_TrainingFacilityPanel", "minHeight", RuntimeUiTheme.TrainingFacilityPanelHeight, errors);
                RequireOutline(trainingFacilityPanelBinding.background, "UI_TrainingFacilityPanel", errors);
            }

            var trainingFacility = Resources.Load<GameObject>(RootPath + "UI_TrainingFacilityCard");
            var trainingFacilityBinding = trainingFacility == null ? null : trainingFacility.GetComponent<RuntimeUiTrainingFacilityCardPrefab>();
            if (trainingFacilityBinding != null)
            {
                RequireMin(trainingFacilityBinding.layoutElement, "UI_TrainingFacilityCard", "minHeight", RuntimeUiTheme.TrainingFacilityCardHeight, errors);
                RequireOutline(trainingFacilityBinding.background, "UI_TrainingFacilityCard", errors);
                RequireOutline(trainingFacilityBinding.actionBackground, "UI_TrainingFacilityCard.ActionButton", errors);
            }

            var teamEditorPanel = Resources.Load<GameObject>(RootPath + "UI_TeamEditorPanel");
            var teamEditorPanelBinding = teamEditorPanel == null ? null : teamEditorPanel.GetComponent<RuntimeUiTeamEditorPanelPrefab>();
            if (teamEditorPanelBinding != null)
            {
                RequireMin(teamEditorPanelBinding.layoutElement, "UI_TeamEditorPanel", "minHeight", RuntimeUiTheme.TeamEditorPanelHeight, errors);
                RequireOutline(teamEditorPanelBinding.background, "UI_TeamEditorPanel", errors);
            }

            var teamCandidate = Resources.Load<GameObject>(RootPath + "UI_TeamCandidateItem");
            var teamCandidateBinding = teamCandidate == null ? null : teamCandidate.GetComponent<RuntimeUiTeamCandidateItemPrefab>();
            if (teamCandidateBinding != null)
            {
                RequireMin(teamCandidateBinding.layoutElement, "UI_TeamCandidateItem", "minHeight", RuntimeUiTheme.TeamCandidateItemHeight, errors);
                RequireOutline(teamCandidateBinding.background, "UI_TeamCandidateItem", errors);
                RequireOutline(teamCandidateBinding.actionBackground, "UI_TeamCandidateItem.ActionButton", errors);
            }

            var matchLineupPanel = Resources.Load<GameObject>(RootPath + "UI_MatchLineupPanel");
            var matchLineupPanelBinding = matchLineupPanel == null ? null : matchLineupPanel.GetComponent<RuntimeUiMatchLineupPanelPrefab>();
            if (matchLineupPanelBinding != null)
            {
                RequireMin(matchLineupPanelBinding.layoutElement, "UI_MatchLineupPanel", "minHeight", RuntimeUiTheme.MatchLineupPanelHeight, errors);
                RequireOutline(matchLineupPanelBinding.background, "UI_MatchLineupPanel", errors);
            }

            var reportControls = Resources.Load<GameObject>(RootPath + "UI_ReportPlaybackControls");
            var reportControlsBinding = reportControls == null ? null : reportControls.GetComponent<RuntimeUiReportPlaybackControlsPrefab>();
            if (reportControlsBinding != null)
            {
                RequireMin(reportControlsBinding.layoutElement, "UI_ReportPlaybackControls", "minHeight", RuntimeUiTheme.ReportPlaybackControlsHeight, errors);
                RequireOutline(reportControlsBinding.background, "UI_ReportPlaybackControls", errors);
            }
        }

        private static void RequireMin(LayoutElement layout, string prefabName, string fieldName, float minValue, List<string> errors)
        {
            if (layout == null)
            {
                return;
            }

            var actual = fieldName == "minWidth" ? layout.minWidth : layout.minHeight;
            if (actual + 0.5f < minValue)
            {
                errors.Add(prefabName + "." + fieldName + " is below theme minimum: " + actual + " < " + minValue);
            }
        }

        private static void RequireOutline(Graphic graphic, string prefabName, List<string> errors)
        {
            if (graphic != null && graphic.GetComponent<Outline>() == null)
            {
                errors.Add(prefabName + " must include outline treatment to avoid flat color blocks.");
            }
        }
    }
}

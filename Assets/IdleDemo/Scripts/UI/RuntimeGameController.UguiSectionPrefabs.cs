using IdleDemo.Club;
using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        private RuntimeUiShareActionPanelPrefab AddUguiShareActionPanelPrefab(RectTransform parent, string title)
        {
            var panel = RuntimeUiPrefabCatalog.InstantiateShareActionPanel(parent);
            panel.gameObject.name = "ShareActionPanel";
            panel.background.color = RuntimeUiTheme.PanelizeStrong(VisualPanelStrong);
            panel.layoutElement.minHeight = RuntimeUiTheme.ShareActionPanelHeight;
            panel.layoutElement.preferredHeight = RuntimeUiTheme.ShareActionPanelHeight;
            panel.layoutElement.flexibleHeight = 0f;
            panel.layoutElement.flexibleWidth = 1f;
            SetBoundText(panel.titleText, title, 18, RuntimeUiTheme.TextPrimary, FontStyle.Bold, TextAnchor.MiddleLeft);
            ClearChildren(panel.actionRoot);
            return panel;
        }

        private RuntimeUiDebugMenuPrefab AddUguiDebugMenuPrefab(RectTransform parent)
        {
            var panel = RuntimeUiPrefabCatalog.InstantiateDebugMenu(parent);
            panel.gameObject.name = "DebugMenu";
            panel.background.color = RuntimeUiTheme.SurfaceStrong;
            panel.layoutElement.minHeight = 308f;
            panel.layoutElement.preferredHeight = 308f;
            panel.layoutElement.flexibleHeight = 0f;
            SetBoundText(panel.titleText, "Debug 菜单", 18, RuntimeUiTheme.TextPrimary, FontStyle.Bold, TextAnchor.MiddleLeft);
            ClearChildren(panel.actionRoot);
            return panel;
        }

        private RuntimeUiHomeTeamStatusPanelPrefab AddUguiHomeTeamStatusPanelPrefab(RectTransform parent)
        {
            var panel = RuntimeUiPrefabCatalog.InstantiateHomeTeamStatusPanel(parent);
            panel.gameObject.name = "HomeTeamStatusPanel";
            panel.background.color = RuntimeUiTheme.PanelizeStrong(VisualPanelStrong);
            panel.layoutElement.minHeight = RuntimeUiTheme.HomeTeamStatusPanelHeight;
            panel.layoutElement.preferredHeight = RuntimeUiTheme.HomeTeamStatusPanelHeight;
            panel.layoutElement.flexibleHeight = 0f;
            panel.layoutElement.flexibleWidth = 1f;
            SetBoundText(panel.titleText, "主队阵容", 20, RuntimeUiTheme.TextPrimary, FontStyle.Bold, TextAnchor.MiddleLeft);
            ClearChildren(panel.teamRoot);
            return panel;
        }

        private RuntimeUiHomePrimaryActionPanelPrefab AddUguiHomePrimaryActionPanelPrefab(RectTransform parent, string title)
        {
            var panel = RuntimeUiPrefabCatalog.InstantiateHomePrimaryActionPanel(parent);
            panel.gameObject.name = "HomePrimaryActionPanel";
            panel.background.color = RuntimeUiTheme.PanelizeStrong(VisualPanelStrong);
            panel.layoutElement.minHeight = RuntimeUiTheme.HomePrimaryActionPanelHeight;
            panel.layoutElement.preferredHeight = RuntimeUiTheme.HomePrimaryActionPanelHeight;
            panel.layoutElement.flexibleHeight = 0f;
            panel.layoutElement.flexibleWidth = 1f;
            SetBoundText(panel.titleText, title, 18, RuntimeUiTheme.TextPrimary, FontStyle.Bold, TextAnchor.MiddleLeft);
            ClearChildren(panel.actionRoot);
            return panel;
        }

        private RuntimeUiRecruitResourcePanelPrefab AddUguiRecruitResourcePanelPrefab(RectTransform parent, string summary)
        {
            var panel = RuntimeUiPrefabCatalog.InstantiateRecruitResourcePanel(parent);
            panel.gameObject.name = "RecruitResourcePanel";
            panel.background.color = RuntimeUiTheme.PanelizeStrong(VisualPanelStrong);
            panel.layoutElement.minHeight = RuntimeUiTheme.RecruitResourcePanelHeight;
            panel.layoutElement.preferredHeight = RuntimeUiTheme.RecruitResourcePanelHeight;
            panel.layoutElement.flexibleHeight = 0f;
            panel.layoutElement.flexibleWidth = 1f;
            SetBoundText(panel.summaryText, summary, 16, RuntimeUiTheme.TextPrimary, FontStyle.Bold, TextAnchor.MiddleLeft);
            ClearChildren(panel.actionRoot);
            return panel;
        }

        private RuntimeUiMatchLineupPanelPrefab AddUguiMatchLineupPanelPrefab(RectTransform parent, ManagedTeam selectedTeam)
        {
            var panel = RuntimeUiPrefabCatalog.InstantiateMatchLineupPanel(parent);
            panel.gameObject.name = "MatchLineupPanel_" + SafeObjectName(selectedTeam.teamName);
            panel.background.color = RuntimeUiTheme.PanelizeStrong(VisualPanelStrong);
            panel.layoutElement.minHeight = RuntimeUiTheme.MatchLineupPanelHeight;
            panel.layoutElement.preferredHeight = RuntimeUiTheme.MatchLineupPanelHeight;
            panel.layoutElement.flexibleHeight = 0f;
            panel.layoutElement.flexibleWidth = 1f;
            SetBoundText(panel.titleText, "出战名单：" + selectedTeam.teamName, 18, RuntimeUiTheme.TextPrimary, FontStyle.Bold, TextAnchor.MiddleLeft);
            ClearChildren(panel.slotRoot);
            ClearChildren(panel.actionRoot);
            return panel;
        }

        private RuntimeUiReportPlaybackControlsPrefab AddUguiReportPlaybackControls(RectTransform parent, params ButtonSpec[] specs)
        {
            var controls = RuntimeUiPrefabCatalog.InstantiateReportPlaybackControls(parent);
            controls.gameObject.name = "ReportPlaybackControls";
            controls.background.color = RuntimeUiTheme.Panelize(RuntimeUiTheme.SurfaceStrong);
            controls.layoutElement.minHeight = RuntimeUiTheme.ReportPlaybackControlsHeight;
            controls.layoutElement.preferredHeight = RuntimeUiTheme.ReportPlaybackControlsHeight;
            controls.layoutElement.flexibleHeight = 0f;
            controls.layoutElement.flexibleWidth = 1f;
            ClearChildren(controls.actionRoot);
            AddUguiButtonRow(controls.actionRoot, specs);
            return controls;
        }
    }
}

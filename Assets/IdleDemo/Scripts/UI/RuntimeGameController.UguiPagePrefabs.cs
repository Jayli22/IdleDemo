using IdleDemo.Data;
using IdleDemo.Share;
using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        private RuntimeUiMatchConfigPanelPrefab AddUguiMatchConfigPanel(RectTransform parent, string title, Color color, float minHeight)
        {
            var panel = RuntimeUiPrefabCatalog.InstantiateMatchConfigPanel(parent);
            panel.gameObject.name = "MatchConfigPanel_" + SafeObjectName(title);
            panel.background.color = RuntimeUiTheme.PanelizeStrong(color);
            panel.layoutElement.minHeight = minHeight;
            panel.layoutElement.flexibleWidth = 1f;
            SetBoundText(panel.titleText, title, 20, RuntimeUiTheme.TextPrimary, FontStyle.Bold, TextAnchor.MiddleLeft);
            ClearChildren(panel.contentRoot);
            ClearChildren(panel.actionRoot);
            return panel;
        }

        private RuntimeUiRoleSlotPrefab AddUguiRoleSlot(RectTransform parent, PlayerData player)
        {
            var slot = RuntimeUiPrefabCatalog.InstantiateRoleSlot(parent);
            slot.gameObject.name = "RoleSlot_" + SafeObjectName(player.displayName);
            slot.background.color = RuntimeUiTheme.Panelize(RuntimeUiTheme.ButtonSecondary);
            slot.layoutElement.minHeight = RuntimeUiTheme.RoleSlotHeight;
            slot.layoutElement.flexibleWidth = 1f;
            ClearChildren(slot.portraitRoot);
            ClearChildren(slot.actionRoot);
            AddUguiPortrait(slot.portraitRoot, player, 54f, 54f);
            SetBoundText(slot.roleText, DescribeRole(PlayerAttributeUtility.GetActiveRole(player)) + " / 适应 " + PlayerAttributeUtility.GetRoleAptitude(player, PlayerAttributeUtility.GetActiveRole(player)), 12, RuntimeUiTheme.TextSecondary, FontStyle.Bold, TextAnchor.MiddleCenter);
            return slot;
        }

        private RuntimeUiRealtimeBattleMapPrefab AddUguiRealtimeBattleMapPrefab(RectTransform parent)
        {
            var map = RuntimeUiPrefabCatalog.InstantiateRealtimeBattleMap(parent);
            map.gameObject.name = "RealtimeBattleMap";
            map.layoutElement.minHeight = 360f;
            map.layoutElement.flexibleWidth = 1f;
            map.background.color = new Color(0.055f, 0.075f, 0.09f, 0.98f);
            map.background.sprite = null;
            map.background.preserveAspect = false;
            map.background.raycastTarget = false;
            ClearChildren(map.overlayRoot);
            return map;
        }

        private RuntimeUiBattlefieldMapPrefab AddUguiBattlefieldMapPrefab(RectTransform parent)
        {
            var map = RuntimeUiPrefabCatalog.InstantiateBattlefieldMap(parent);
            map.gameObject.name = "BattlefieldMap";
            map.layoutElement.minHeight = 190f;
            map.layoutElement.flexibleWidth = 1f;
            map.background.color = RuntimeUiTheme.WithAlpha(Color.white, 0.92f);
            map.background.sprite = artAssets.GetBackgroundSprite(ArtBackgroundKey.TacticalMap);
            map.background.preserveAspect = false;
            map.background.raycastTarget = false;
            ClearChildren(map.overlayRoot);
            return map;
        }

        private RuntimeUiMapOverlayPrefab AddUguiMapOverlay(RectTransform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax, Color color)
        {
            var overlay = RuntimeUiPrefabCatalog.InstantiateMapOverlay(parent);
            ConfigureUguiAnchoredRect(overlay.rectTransform, name, anchorMin, anchorMax, offsetMin, offsetMax);
            overlay.background.color = color;
            overlay.background.raycastTarget = false;
            return overlay;
        }

        private RuntimeUiMapMarkerPrefab AddUguiMapMarker(RectTransform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax, Color background, string label, int fontSize, Color textColor)
        {
            var marker = RuntimeUiPrefabCatalog.InstantiateMapMarker(parent);
            ConfigureUguiAnchoredRect(marker.rectTransform, name, anchorMin, anchorMax, offsetMin, offsetMax);
            marker.background.color = background;
            marker.background.raycastTarget = false;
            SetBoundText(marker.labelText, label, fontSize, textColor, FontStyle.Bold, TextAnchor.MiddleCenter);
            marker.labelText.horizontalOverflow = HorizontalWrapMode.Wrap;
            marker.labelText.verticalOverflow = VerticalWrapMode.Truncate;
            return marker;
        }

        private RuntimeUiRealtimeMemberMarkerPrefab AddUguiRealtimeMemberMarker(RectTransform parent, string name, Vector2 anchor)
        {
            var marker = RuntimeUiPrefabCatalog.InstantiateRealtimeMemberMarker(parent);
            ConfigureUguiAnchoredRect(marker.rectTransform, name, anchor, anchor, Vector2.zero, Vector2.zero);
            return marker;
        }

        private static void ConfigureUguiAnchoredRect(RectTransform rect, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            rect.gameObject.name = name;
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
        }

        private RuntimeUiReportPanelPrefab AddUguiReportPanelPrefab(RectTransform parent, string title, float minHeight)
        {
            var reportPanel = RuntimeUiPrefabCatalog.InstantiateReportPanel(parent);
            reportPanel.gameObject.name = "ReportPanel";
            reportPanel.background.color = RuntimeUiTheme.WithAlpha(Color.white, 0.94f);
            reportPanel.background.sprite = artAssets.GetBackgroundSprite(ArtBackgroundKey.ReportVictory);
            reportPanel.background.preserveAspect = false;
            reportPanel.background.raycastTarget = false;
            reportPanel.layoutElement.minHeight = minHeight;
            reportPanel.layoutElement.flexibleWidth = 1f;
            SetBoundText(reportPanel.titleText, title, 20, RuntimeUiTheme.TextPrimary, FontStyle.Bold, TextAnchor.MiddleLeft);
            ClearChildren(reportPanel.tabRoot);
            ClearChildren(reportPanel.contentRoot);
            return reportPanel;
        }

        private RuntimeUiShareCardBodyPrefab AddUguiShareCardBodyPrefab(RectTransform parent, ShareCardVisualStyle style)
        {
            var body = RuntimeUiPrefabCatalog.InstantiateShareCardBody(parent);
            body.gameObject.name = "ShareCardBody";
            body.layoutElement.minHeight = selectedShareAspect == ShareAspectRatio.Vertical9x16 ? 278f : 204f;
            SetBoundText(body.badgeText, style.badge, 17, Color.white, FontStyle.Bold, TextAnchor.MiddleLeft);
            SetBoundText(body.topicText, currentShareCard.topicTag, 16, style.secondary, FontStyle.Bold, TextAnchor.MiddleRight);
            ClearChildren(body.contentRoot);
            return body;
        }
    }
}

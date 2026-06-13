using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        private void AddUguiMetricRow(RectTransform parent, params string[] metrics)
        {
            var row = AddUguiActionRow(parent, "MetricRow", 48f, 8f).rectTransform;
            foreach (var metric in metrics)
            {
                var chip = RuntimeUiPrefabCatalog.InstantiateMetricChip(row);
                chip.gameObject.name = "MetricChip";
                chip.background.color = RuntimeUiTheme.SurfaceInset;
                SetBoundText(chip.labelText, metric, 13, RuntimeUiTheme.TextSecondary, FontStyle.Bold, TextAnchor.MiddleCenter);
            }
        }

        private RuntimeUiInfoCardPrefab AddUguiInfoCard(Transform parent, string title, string value, string detail, Color color)
        {
            var card = RuntimeUiPrefabCatalog.InstantiateInfoCard(parent);
            card.gameObject.name = "InfoCard_" + SafeObjectName(title);
            card.background.color = color;
            card.layoutElement.flexibleWidth = 1f;
            SetBoundText(card.titleText, title, 14, RuntimeUiTheme.TextSecondary, FontStyle.Bold, TextAnchor.MiddleLeft);
            SetBoundText(card.valueText, value, 21, RuntimeUiTheme.TextPrimary, FontStyle.Bold, TextAnchor.MiddleLeft);
            SetBoundText(card.detailText, detail, 12, RuntimeUiTheme.TextSecondary, FontStyle.Normal, TextAnchor.MiddleLeft);
            return card;
        }

        private void AddUguiListPanel(RectTransform parent, string title, List<string> items, Color rowColor, int maxItems)
        {
            var panel = RuntimeUiPrefabCatalog.InstantiateListPanel(parent);
            panel.gameObject.name = "ListPanel_" + SafeObjectName(title);
            panel.background.color = RuntimeUiTheme.Panelize(rowColor);
            SetBoundText(panel.titleText, title, 16, RuntimeUiTheme.TextPrimary, FontStyle.Bold, TextAnchor.MiddleLeft);
            ClearChildren(panel.contentRoot);
            if (items == null || items.Count == 0)
            {
                AddUguiTimelineRow(panel.contentRoot, "暂无", rowColor, false);
                return;
            }

            var limit = maxItems <= 0 ? items.Count : Mathf.Min(maxItems, items.Count);
            for (var i = 0; i < limit; i++)
            {
                AddUguiTimelineRow(panel.contentRoot, items[i], rowColor, i % 2 == 0);
            }

            if (limit < items.Count)
            {
                AddUguiTimelineRow(panel.contentRoot, "还有 " + (items.Count - limit) + " 条，可在时间线页查看完整摘要。", RuntimeUiTheme.SurfaceStrong, false);
            }
        }

        private void AddUguiTimelineRow(RectTransform parent, string text, Color color, bool alternate)
        {
            var row = RuntimeUiPrefabCatalog.InstantiateTimelineRow(parent);
            row.gameObject.name = "TimelineRow";
            row.background.color = alternate ? new Color(color.r * 1.12f, color.g * 1.12f, color.b * 1.12f, 1f) : color;
            row.layoutElement.minHeight = 28f;
            SetBoundText(row.labelText, text, 13, RuntimeUiTheme.TextSecondary, FontStyle.Normal, TextAnchor.MiddleLeft);
        }

        private void AddUguiTeamStatusStrip(RectTransform parent)
        {
            if (teams.Count == 0)
            {
                AddUguiText(parent, "暂无队伍。", 16, RuntimeUiTheme.TextSecondary);
                return;
            }

            var row = AddUguiActionRow(parent, "TeamStatusStrip", RuntimeUiTheme.TeamCardHeight, 8f).rectTransform;
            for (var i = 0; i < teams.Count; i++)
            {
                var team = teams[i];
                var members = GetTeamPlayers(team);
                AddUguiTeamCardPrefab(row, team, members, i == selectedTeamIndex, DescribeTeamAction(team.actionType) + " / " + (members.Count >= TeamSize ? "可参赛" : "待补人"), RuntimeUiTheme.TeamCardHeight);
            }
        }

        private void AddUguiStatBar(RectTransform parent, string label, int value, Color fillColor)
        {
            var row = RuntimeUiPrefabCatalog.InstantiateStatBar(parent);
            row.gameObject.name = "StatBar_" + SafeObjectName(label);
            row.layoutElement.minHeight = 18f;
            SetBoundText(row.nameText, label, 13, RuntimeUiTheme.TextSecondary, FontStyle.Bold, TextAnchor.MiddleLeft);
            var normalizedValue = Mathf.Clamp01(value / 100f);
            row.frameImage.color = RuntimeUiTheme.SurfaceInset;
            row.fillImage.color = fillColor;
            row.fillImage.rectTransform.anchorMin = Vector2.zero;
            row.fillImage.rectTransform.anchorMax = new Vector2(normalizedValue, 1f);
            row.fillImage.rectTransform.offsetMin = new Vector2(2f, 2f);
            row.fillImage.rectTransform.offsetMax = new Vector2(-2f, -2f);
            SetBoundText(row.valueText, value.ToString(), 13, RuntimeUiTheme.TextPrimary, FontStyle.Bold, TextAnchor.MiddleRight);
        }
    }
}

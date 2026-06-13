using System.Collections.Generic;
using IdleDemo.Data;
using IdleDemo.Simulation;
using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        private void AddUguiBattlefieldPanel(RectTransform reportPanel)
        {
            if (lastReport == null || lastReport.battlefieldFrames.Count == 0)
            {
                AddUguiText(reportPanel, "暂无战场进程。", 16, RuntimeUiTheme.TextSecondary);
                return;
            }

            matchPlaybackFrameIndex = Mathf.Clamp(matchPlaybackFrameIndex, 0, lastReport.battlefieldFrames.Count - 1);
            var frame = lastReport.battlefieldFrames[matchPlaybackFrameIndex];
            var snapshot = FindBattlefieldSnapshot(frame);
            AddUguiReportPlaybackControls(reportPanel,
                new ButtonSpec(matchPlaybackActive ? "直播中" : "重播战场", StartBattlefieldReplay),
                new ButtonSpec("上一节点", delegate { StepBattlefieldFrame(-1); }),
                new ButtonSpec("下一节点", delegate { StepBattlefieldFrame(1); }));

            if (snapshot != null)
            {
                AddUguiRealtimeSnapshotStateRow(reportPanel, snapshot, "关键节点 " + (matchPlaybackFrameIndex + 1) + "/" + lastReport.battlefieldFrames.Count);
                AddUguiRealtimeBattleMap(reportPanel, snapshot);
            }
            else
            {
                AddUguiBattlefieldFrameFallback(reportPanel, frame);
            }

            AddUguiText(reportPanel, "战况播报\n" + frame.eventText, 16, RuntimeUiTheme.AccentGold, FontStyle.Bold);
            AddUguiListPanel(reportPanel, "战斗进程", BuildBattlefieldFeedItems(), RuntimeUiTheme.TonePanel(0), 0);
        }

        private RealtimeBattleSnapshot FindBattlefieldSnapshot(BattlefieldFrame frame)
        {
            if (frame == null || frame.snapshotTime < 0f || lastRealtimeBattle == null || lastRealtimeBattle.snapshots.Count == 0)
            {
                return null;
            }

            return RealtimeBattleQueryUtility.FindSnapshotAtOrAfter(lastRealtimeBattle, frame.snapshotTime);
        }

        private void AddUguiBattlefieldFrameFallback(RectTransform reportPanel, BattlefieldFrame frame)
        {
            var stateRow = AddUguiActionRow(reportPanel, "BattlefieldStateRow", 58f, 8f).rectTransform;
            AddUguiInfoCard(stateRow, "当前节点", frame.timeLabel, frame.phaseLabel + "  " + (matchPlaybackFrameIndex + 1) + "/" + lastReport.battlefieldFrames.Count, RuntimeUiTheme.TonePanel(2));
            AddUguiInfoCard(stateRow, "我方优势", frame.squadAdvantage.ToString(), matchPlaybackActive ? "回放播放中" : "可手动回放", RuntimeUiTheme.TonePanel(1));
            AddUguiInfoCard(stateRow, "敌方压力", frame.enemyPressure.ToString(), "圈压 " + frame.zonePressure, RuntimeUiTheme.WithAlpha(RuntimeUiTheme.AccentRed, 0.70f));
            AddUguiBattlefieldMap(reportPanel, frame);
        }

        private void AddUguiBattlefieldMap(RectTransform parent, BattlefieldFrame frame)
        {
            var mapPrefab = AddUguiBattlefieldMapPrefab(parent);
            AddBattlefieldMapBackdrop(mapPrefab);
            var map = mapPrefab.overlayRoot;

            AddBattlefieldRoute(map);
            foreach (var unit in frame.units)
            {
                AddBattlefieldUnit(map, unit);
            }
        }

        private static void AddBattlefieldMapBackdrop(RuntimeUiBattlefieldMapPrefab mapPrefab)
        {
            var backdrop = RuntimeUiPrefabCatalog.InstantiateBattlefieldMapBackdrop(mapPrefab.rectTransform);
            RuntimeUiPrefabGuard.Require(backdrop.rectTransform, "UI_BattlefieldMap_Backdrop", "rectTransform");
            RuntimeUiPrefabGuard.Require(backdrop.background, "UI_BattlefieldMap_Backdrop", "background");
            backdrop.gameObject.name = "BattlefieldMapBackdrop";
            backdrop.rectTransform.anchorMin = Vector2.zero;
            backdrop.rectTransform.anchorMax = Vector2.one;
            backdrop.rectTransform.offsetMin = Vector2.zero;
            backdrop.rectTransform.offsetMax = Vector2.zero;
            backdrop.background.raycastTarget = false;
            backdrop.rectTransform.SetAsFirstSibling();
            mapPrefab.overlayRoot.SetAsLastSibling();
        }

        private void AddBattlefieldRoute(RectTransform map)
        {
            if (lastReport == null)
            {
                return;
            }

            for (var i = 0; i <= matchPlaybackFrameIndex && i < lastReport.battlefieldFrames.Count; i++)
            {
                var squad = lastReport.battlefieldFrames[i].units.Find(u => u.unitType == BattlefieldUnitType.Squad);
                if (squad == null)
                {
                    continue;
                }

                AddUguiMapOverlay(map, "RouteNode", new Vector2(squad.x, squad.y), new Vector2(squad.x, squad.y), new Vector2(-5f, -5f), new Vector2(5f, 5f), i == matchPlaybackFrameIndex ? new Color(0.40f, 0.95f, 0.76f, 0.90f) : new Color(0.40f, 0.95f, 0.76f, 0.38f));
            }
        }

        private void AddBattlefieldUnit(RectTransform map, BattlefieldUnitState unit)
        {
            var size = unit.unitType == BattlefieldUnitType.SafeZone ? Mathf.Lerp(86f, 238f, Mathf.Clamp01(unit.intensity)) : 42f;
            var marker = AddUguiMapMarker(map, "BattlefieldUnit_" + unit.label, new Vector2(unit.x, unit.y), new Vector2(unit.x, unit.y), new Vector2(-size * 0.5f, -size * 0.5f), new Vector2(size * 0.5f, size * 0.5f), GetBattlefieldUnitColor(unit), GetBattlefieldUnitLabel(unit), unit.unitType == BattlefieldUnitType.SafeZone ? 13 : 12, RuntimeUiTheme.TextPrimary);
            marker.labelText.horizontalOverflow = HorizontalWrapMode.Wrap;
            marker.labelText.verticalOverflow = VerticalWrapMode.Overflow;
        }

        private static Color GetBattlefieldUnitColor(BattlefieldUnitState unit)
        {
            switch (unit.unitType)
            {
                case BattlefieldUnitType.Squad:
                    return new Color(0.16f, 0.76f, 0.58f, 0.92f);
                case BattlefieldUnitType.Enemy:
                    return new Color(0.86f, 0.24f, 0.24f, 0.88f);
                case BattlefieldUnitType.Objective:
                    return new Color(0.92f, 0.70f, 0.25f, 0.82f);
                default:
                    return new Color(0.25f, 0.50f, 0.92f, 0.16f);
            }
        }

        private static string GetBattlefieldUnitLabel(BattlefieldUnitState unit)
        {
            if (unit.unitType == BattlefieldUnitType.SafeZone)
            {
                return "安全区\n" + Mathf.RoundToInt(unit.intensity * 100f) + "%";
            }

            if (unit.unitType == BattlefieldUnitType.Enemy)
            {
                return "敌\n" + Mathf.RoundToInt(unit.intensity * 100f);
            }

            if (unit.unitType == BattlefieldUnitType.Squad)
            {
                return "我方\n" + Mathf.RoundToInt(unit.intensity * 100f);
            }

            return "目标";
        }

        private List<string> BuildBattlefieldFeedItems()
        {
            var items = new List<string>();
            if (lastReport == null || lastReport.battlefieldFrames.Count == 0)
            {
                items.Add("暂无");
                return items;
            }

            for (var i = 0; i < lastReport.battlefieldFrames.Count; i++)
            {
                var frame = lastReport.battlefieldFrames[i];
                var prefix = i == matchPlaybackFrameIndex ? "> " : i < matchPlaybackFrameIndex ? "✓ " : "- ";
                items.Add(prefix + frame.timeLabel + " " + frame.phaseLabel + "：我方 " + frame.squadAdvantage + " / 敌压 " + frame.enemyPressure + " / 圈压 " + frame.zonePressure + "｜" + frame.eventText);
            }

            return items;
        }
    }
}

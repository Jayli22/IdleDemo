using IdleDemo.Data;
using IdleDemo.Simulation;
using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        private void AddUguiRealtimeBattlePanel(RectTransform reportPanel)
        {
            if (lastRealtimeBattle == null || lastRealtimeBattle.snapshots.Count == 0)
            {
                realtimeBattleViewCache = null;
                AddUguiText(reportPanel, "暂无对局回放。完成一场大型比赛后会生成 16 队详细回放。", 16, RuntimeUiTheme.TextSecondary);
                return;
            }

            realtimeBattleSnapshotIndex = Mathf.Clamp(realtimeBattleSnapshotIndex, 0, lastRealtimeBattle.snapshots.Count - 1);
            AddUguiReportPlaybackControls(reportPanel,
                new ButtonSpec(realtimeBattleActive ? "暂停" : "播放", ToggleRealtimeBattlePlayback),
                new ButtonSpec("重播", StartRealtimeBattleReplay),
                new ButtonSpec("倍速 x" + realtimeBattleSpeed.ToString("0"), ToggleRealtimeBattleSpeed),
                new ButtonSpec("跳到结算", JumpRealtimeBattleToEnd));

            var dynamicRootPrefab = RuntimeUiPrefabCatalog.InstantiateColumn(reportPanel);
            realtimeBattleDynamicRoot = dynamicRootPrefab.rectTransform;
            realtimeBattleDynamicRoot.gameObject.name = "RealtimeBattleDynamicRoot";
            dynamicRootPrefab.layoutGroup.spacing = 8f;
            realtimeBattleViewCache = null;
            RefreshRealtimeBattleDynamicPanel();
        }

        private bool TryRefreshRealtimeBattleDynamicPanel()
        {
            if (currentPage != Page.Match || selectedReportTab != ReportTab.Realtime || realtimeBattleDynamicRoot == null)
            {
                return false;
            }

            RefreshRealtimeBattleDynamicPanel();
            return true;
        }

        private void RefreshRealtimeBattleDynamicPanel()
        {
            if (realtimeBattleDynamicRoot == null)
            {
                return;
            }

            if (lastRealtimeBattle == null || lastRealtimeBattle.snapshots.Count == 0)
            {
                realtimeBattleViewCache = null;
                ClearChildren(realtimeBattleDynamicRoot);
                AddUguiText(realtimeBattleDynamicRoot, "暂无对局回放。完成一场大型比赛后会生成 16 队详细回放。", 16, RuntimeUiTheme.TextSecondary);
                return;
            }

            realtimeBattleSnapshotIndex = Mathf.Clamp(realtimeBattleSnapshotIndex, 0, lastRealtimeBattle.snapshots.Count - 1);
            var snapshot = lastRealtimeBattle.snapshots[realtimeBattleSnapshotIndex];
            if (!IsRealtimeBattleViewCacheValid(lastRealtimeBattle, realtimeBattleDynamicRoot))
            {
                BuildRealtimeBattleViewCache(lastRealtimeBattle, snapshot);
            }

            UpdateRealtimeBattleViewCache(snapshot);
        }

        private void BuildRealtimeBattleViewCache(RealtimeBattleResult battle, RealtimeBattleSnapshot snapshot)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            ClearChildren(realtimeBattleDynamicRoot);
            var cache = new RealtimeBattleViewCache
            {
                battle = battle,
                root = realtimeBattleDynamicRoot
            };

            realtimeBattleViewCache = cache;
            var stateCards = AddUguiRealtimeSnapshotStateRow(realtimeBattleDynamicRoot, snapshot, "Bermuda 对局回放");
            cache.timeCard = stateCards.timeCard;
            cache.aliveCard = stateCards.aliveCard;
            cache.circleCard = stateCards.circleCard;

            var mapStartMs = stopwatch.ElapsedMilliseconds;
            AddRealtimeBattleCachedMap(cache, snapshot);
            var mapMs = stopwatch.ElapsedMilliseconds - mapStartMs;

            var eventRow = AddUguiActionRow(realtimeBattleDynamicRoot, "RealtimeEventSummary", 84f, 8f).rectTransform;
            cache.playerTeamTile = AddRealtimeEventTile(eventRow, ArtIconKey.Teamwork, "我方状态", RuntimeUiTheme.TonePanel(1));
            cache.eventTile = AddRealtimeEventTile(eventRow, ArtIconKey.Knockout, "对局事件", RuntimeUiTheme.TonePanel(4));
            cache.summaryTile = AddRealtimeEventTile(eventRow, ArtIconKey.SafeZone, "战局摘要", RuntimeUiTheme.TonePanel(2));
            LayoutRebuilder.MarkLayoutForRebuild(realtimeBattleDynamicRoot);
            Debug.Log("IdleDemo realtime battle UI cache built: total " + stopwatch.ElapsedMilliseconds + "ms / map " + mapMs + "ms / tiles " + (battle == null || battle.tileMap == null ? 0 : battle.tileMap.tiles.Count));
        }

        private RealtimeBattleStateCards AddUguiRealtimeSnapshotStateRow(RectTransform parent, RealtimeBattleSnapshot snapshot, string timeCaption)
        {
            var stateRow = AddUguiActionRow(parent, "RealtimeBattleStateRow", 58f, 8f).rectTransform;
            return new RealtimeBattleStateCards(
                AddUguiInfoCard(stateRow, "比赛时间", RealtimeBattlePresenter.FormatTime(snapshot.time), timeCaption, RuntimeUiTheme.TonePanel(2)),
                AddUguiInfoCard(stateRow, "存活", snapshot.aliveTeamCount + "队", snapshot.alivePlayerCount + "人", RuntimeUiTheme.TonePanel(1)),
                AddUguiInfoCard(stateRow, "安全区", "第" + snapshot.circle.circleIndex + "圈", RealtimeBattlePresenter.DescribeCircle(snapshot.circle), RuntimeUiTheme.TonePanel(0)));
        }

        private void AddUguiRealtimeBattleMap(RectTransform parent, RealtimeBattleSnapshot snapshot)
        {
            var mapPrefab = AddUguiRealtimeBattleMapPrefab(parent);
            AddRealtimeTileMapTerrain(mapPrefab, lastRealtimeBattle == null ? null : lastRealtimeBattle.tileMap);
            var map = mapPrefab.overlayRoot;

            AddRealtimeCircle(map, snapshot.circle, true);
            AddRealtimeCircle(map, snapshot.circle, false);
            AddRealtimeTeamMarkers(map, snapshot);
            AddRealtimeAliveMembers(map, snapshot);
        }

        private static void AddRealtimeMapBackdrop(RuntimeUiRealtimeBattleMapPrefab mapPrefab)
        {
            var backdrop = RuntimeUiPrefabCatalog.InstantiateRealtimeMapBackdrop(mapPrefab.rectTransform);
            RuntimeUiPrefabGuard.Require(backdrop.rectTransform, "UI_RealtimeMap_Backdrop", "rectTransform");
            RuntimeUiPrefabGuard.Require(backdrop.background, "UI_RealtimeMap_Backdrop", "background");
            backdrop.gameObject.name = "RealtimeMapBackdrop";
            backdrop.rectTransform.anchorMin = Vector2.zero;
            backdrop.rectTransform.anchorMax = Vector2.one;
            backdrop.rectTransform.offsetMin = Vector2.zero;
            backdrop.rectTransform.offsetMax = Vector2.zero;
            backdrop.background.raycastTarget = false;
            backdrop.rectTransform.SetAsFirstSibling();
            mapPrefab.overlayRoot.SetAsLastSibling();
        }

        private void AddRealtimeCircle(RectTransform map, RealtimeCircleState circle, bool nextCircle)
        {
            var fill = AddRealtimeCircleOverlay(map, nextCircle ? "NextCircle" : "CurrentCircle");
            UpdateRealtimeCircleOverlay(fill, circle, nextCircle, false);
            var edge = AddRealtimeCircleOverlay(map, nextCircle ? "NextCircleEdge" : "CurrentCircleEdge");
            UpdateRealtimeCircleOverlay(edge, circle, nextCircle, true);
        }

        private void AddRealtimeAliveMembers(RectTransform map, RealtimeBattleSnapshot snapshot)
        {
            if (snapshot.members == null)
            {
                return;
            }

            for (var i = 0; i < snapshot.members.Count; i++)
            {
                var member = snapshot.members[i];
                var team = RealtimeBattleQueryUtility.FindTeam(snapshot, member.teamId);
                if (team == null || !ShouldShowRealtimeMemberMarker(team, member, snapshot.time))
                {
                    continue;
                }

                AddRealtimePlayerCard(map, team, member, snapshot.time);
            }
        }

        private void AddRealtimeTeamMarkers(RectTransform map, RealtimeBattleSnapshot snapshot)
        {
            if (snapshot.teams == null)
            {
                return;
            }

            for (var i = 0; i < snapshot.teams.Count; i++)
            {
                var team = snapshot.teams[i];
                if (team.aliveCount <= 0)
                {
                    continue;
                }

                var marker = AddUguiMapMarker(
                    map,
                    "RealtimeTeamMarker_Pending",
                    Vector2.zero,
                    Vector2.zero,
                    Vector2.zero,
                    Vector2.zero,
                    Color.clear,
                    string.Empty,
                    8,
                    Color.white);
                UpdateRealtimeTeamMarker(marker, team);
            }
        }

        internal static bool ShouldShowRealtimeMemberMarker(RealtimeTeamState team, RealtimeMemberState member, float snapshotTime)
        {
            if (team.isPlayerTeam)
            {
                return true;
            }

            if (member.alive)
            {
                return true;
            }

            return member.eliminatedTime >= 0f && snapshotTime - member.eliminatedTime <= RealtimeEliminatedFadeSeconds;
        }

        private void AddRealtimePlayerCard(RectTransform map, RealtimeTeamState team, RealtimeMemberState member, float snapshotTime)
        {
            var anchor = new Vector2(member.x, member.y);
            var marker = AddUguiRealtimeMemberMarker(map, "RealtimeMemberMarker_" + member.teamId + "_" + member.slotIndex, anchor);
            if (!TryUpdateRealtimeMemberMarker(marker, team, member, snapshotTime))
            {
                marker.gameObject.SetActive(false);
            }
        }
    }
}

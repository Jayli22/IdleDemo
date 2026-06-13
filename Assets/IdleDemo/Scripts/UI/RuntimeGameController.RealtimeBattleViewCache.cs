using System.Collections.Generic;
using IdleDemo.Data;
using IdleDemo.Simulation;
using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        private sealed class RealtimeBattleViewCache
        {
            public RealtimeBattleResult battle;
            public RectTransform root;
            public RuntimeUiInfoCardPrefab timeCard;
            public RuntimeUiInfoCardPrefab aliveCard;
            public RuntimeUiInfoCardPrefab circleCard;
            public RuntimeUiRealtimeBattleMapPrefab mapPrefab;
            public RuntimeUiMapOverlayPrefab currentCircleFill;
            public RuntimeUiMapOverlayPrefab currentCircleEdge;
            public RuntimeUiMapOverlayPrefab nextCircleFill;
            public RuntimeUiMapOverlayPrefab nextCircleEdge;
            public RuntimeUiIconTilePrefab playerTeamTile;
            public RuntimeUiIconTilePrefab eventTile;
            public RuntimeUiIconTilePrefab summaryTile;
            public readonly List<RuntimeUiMapMarkerPrefab> teamMarkers = new List<RuntimeUiMapMarkerPrefab>();
            public readonly List<RuntimeUiRealtimeMemberMarkerPrefab> memberMarkers = new List<RuntimeUiRealtimeMemberMarkerPrefab>();
        }

        private readonly struct RealtimeBattleStateCards
        {
            public readonly RuntimeUiInfoCardPrefab timeCard;
            public readonly RuntimeUiInfoCardPrefab aliveCard;
            public readonly RuntimeUiInfoCardPrefab circleCard;

            public RealtimeBattleStateCards(RuntimeUiInfoCardPrefab timeCard, RuntimeUiInfoCardPrefab aliveCard, RuntimeUiInfoCardPrefab circleCard)
            {
                this.timeCard = timeCard;
                this.aliveCard = aliveCard;
                this.circleCard = circleCard;
            }
        }

        private RealtimeBattleViewCache realtimeBattleViewCache;

        private bool IsRealtimeBattleViewCacheValid(RealtimeBattleResult battle, RectTransform root)
        {
            return realtimeBattleViewCache != null
                   && realtimeBattleViewCache.battle == battle
                   && realtimeBattleViewCache.root == root
                   && realtimeBattleViewCache.mapPrefab != null;
        }

        private void AddRealtimeBattleCachedMap(RealtimeBattleViewCache cache, RealtimeBattleSnapshot snapshot)
        {
            cache.mapPrefab = AddUguiRealtimeBattleMapPrefab(cache.root);
            AddRealtimeTileMapTerrain(cache.mapPrefab, cache.battle == null ? null : cache.battle.tileMap);
            var map = cache.mapPrefab.overlayRoot;
            cache.nextCircleFill = AddRealtimeCircleOverlay(map, "NextCircle");
            cache.nextCircleEdge = AddRealtimeCircleOverlay(map, "NextCircleEdge");
            cache.currentCircleFill = AddRealtimeCircleOverlay(map, "CurrentCircle");
            cache.currentCircleEdge = AddRealtimeCircleOverlay(map, "CurrentCircleEdge");
            EnsureRealtimeTeamMarkerCount(cache, snapshot);
            EnsureRealtimeMemberMarkerCount(cache, snapshot);
        }

        private RuntimeUiIconTilePrefab AddRealtimeEventTile(RectTransform parent, ArtIconKey icon, string title, Color color)
        {
            var tile = AddUguiIconTile(parent, icon, title, "暂无建议", color);
            return RuntimeUiPrefabGuard.Require(tile.GetComponent<RuntimeUiIconTilePrefab>(), "UI_IconTile", "RuntimeUiIconTilePrefab");
        }

        private RuntimeUiMapOverlayPrefab AddRealtimeCircleOverlay(RectTransform map, string name)
        {
            return AddUguiMapOverlay(map, name, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero, Color.clear);
        }

        private void UpdateRealtimeBattleViewCache(RealtimeBattleSnapshot snapshot)
        {
            var cache = realtimeBattleViewCache;
            if (cache == null || snapshot == null)
            {
                return;
            }

            UpdateRealtimeInfoCard(cache.timeCard, RealtimeBattlePresenter.FormatTime(snapshot.time), "Bermuda 对局回放");
            UpdateRealtimeInfoCard(cache.aliveCard, snapshot.aliveTeamCount + "队", snapshot.alivePlayerCount + "人");
            UpdateRealtimeInfoCard(cache.circleCard, "第" + snapshot.circle.circleIndex + "圈", RealtimeBattlePresenter.DescribeCircle(snapshot.circle));
            UpdateRealtimeCircleOverlay(cache.nextCircleFill, snapshot.circle, true, false);
            UpdateRealtimeCircleOverlay(cache.nextCircleEdge, snapshot.circle, true, true);
            UpdateRealtimeCircleOverlay(cache.currentCircleFill, snapshot.circle, false, false);
            UpdateRealtimeCircleOverlay(cache.currentCircleEdge, snapshot.circle, false, true);
            EnsureRealtimeTeamMarkerCount(cache, snapshot);
            UpdateRealtimeTeamMarkers(cache, snapshot);
            EnsureRealtimeMemberMarkerCount(cache, snapshot);
            UpdateRealtimeMemberMarkers(cache, snapshot);

            var playerTeam = snapshot.teams == null ? null : snapshot.teams.Find(t => t.isPlayerTeam);
            UpdateRealtimeEventTile(cache.playerTeamTile, FirstUsefulLine(RealtimeBattlePresenter.BuildPlayerTeamText(playerTeam)));
            UpdateRealtimeEventTile(cache.eventTile, FirstUsefulLine(RealtimeBattlePresenter.BuildEventText(snapshot.recentEvents)));
            UpdateRealtimeEventTile(cache.summaryTile, FirstUsefulLine(BuildListText(cache.battle == null ? null : cache.battle.summaryLines)));
        }

        private static void UpdateRealtimeInfoCard(RuntimeUiInfoCardPrefab card, string value, string detail)
        {
            if (card == null)
            {
                return;
            }

            SetTextIfChanged(card.valueText, value);
            SetTextIfChanged(card.detailText, detail);
        }

        private static void UpdateRealtimeEventTile(RuntimeUiIconTilePrefab tile, string detail)
        {
            if (tile == null)
            {
                return;
            }

            SetTextIfChanged(tile.detailText, ShortenVisualText(detail, 50));
        }

        private static void SetTextIfChanged(Text label, string value)
        {
            if (label != null && label.text != value)
            {
                label.text = value;
            }
        }

        private void UpdateRealtimeCircleOverlay(RuntimeUiMapOverlayPrefab overlay, RealtimeCircleState circle, bool nextCircle, bool edge)
        {
            if (overlay == null || circle == null)
            {
                return;
            }

            var radius = nextCircle ? circle.nextRadius : circle.radius;
            var x = nextCircle ? circle.nextCenterX : circle.centerX;
            var y = nextCircle ? circle.nextCenterY : circle.centerY;
            var size = Mathf.Clamp(radius * 900f, 62f, 820f);
            var name = nextCircle ? (edge ? "NextCircleEdge" : "NextCircle") : (edge ? "CurrentCircleEdge" : "CurrentCircle");
            ConfigureUguiAnchoredRect(
                overlay.rectTransform,
                name,
                new Vector2(x, y),
                new Vector2(x, y),
                new Vector2(-size * 0.5f, -size * 0.5f),
                new Vector2(size * 0.5f, size * 0.5f));
            overlay.background.color = GetRealtimeCircleColor(nextCircle, edge);
            overlay.background.raycastTarget = false;
            overlay.gameObject.SetActive(true);
        }

        private static Color GetRealtimeCircleColor(bool nextCircle, bool edge)
        {
            if (nextCircle)
            {
                return edge ? new Color(0.70f, 0.82f, 1f, 0.13f) : new Color(0.32f, 0.50f, 1f, 0.10f);
            }

            return edge ? new Color(0.70f, 0.95f, 1f, 0.20f) : new Color(0.45f, 0.80f, 1f, 0.16f);
        }

        private void EnsureRealtimeTeamMarkerCount(RealtimeBattleViewCache cache, RealtimeBattleSnapshot snapshot)
        {
            var targetCount = snapshot == null || snapshot.teams == null ? 0 : snapshot.teams.Count;
            while (cache.teamMarkers.Count < targetCount)
            {
                var marker = AddUguiMapMarker(
                    cache.mapPrefab.overlayRoot,
                    "RealtimeTeamMarker_Pooled_" + cache.teamMarkers.Count,
                    Vector2.zero,
                    Vector2.zero,
                    Vector2.zero,
                    Vector2.zero,
                    Color.clear,
                    string.Empty,
                    8,
                    Color.white);
                marker.gameObject.SetActive(false);
                cache.teamMarkers.Add(marker);
            }
        }

        private void UpdateRealtimeTeamMarkers(RealtimeBattleViewCache cache, RealtimeBattleSnapshot snapshot)
        {
            var teamCount = snapshot.teams == null ? 0 : snapshot.teams.Count;
            for (var i = 0; i < cache.teamMarkers.Count; i++)
            {
                var marker = cache.teamMarkers[i];
                if (i >= teamCount || snapshot.teams[i].aliveCount <= 0)
                {
                    marker.gameObject.SetActive(false);
                    continue;
                }

                var team = snapshot.teams[i];
                UpdateRealtimeTeamMarker(marker, team);
            }
        }

        private void UpdateRealtimeTeamMarker(RuntimeUiMapMarkerPrefab marker, RealtimeTeamState team)
        {
            var baseColor = RealtimeBattlePresenter.GetTeamBaseColor(team.teamId);
            var markerSize = team.isPlayerTeam ? 36f : 24f;
            var label = team.isPlayerTeam ? "ALLY" : "T" + team.teamId.ToString("00");
            ConfigureUguiAnchoredRect(
                marker.rectTransform,
                "RealtimeTeamMarker_" + team.teamId,
                new Vector2(team.x, team.y),
                new Vector2(team.x, team.y),
                new Vector2(-markerSize * 0.5f, -markerSize * 0.5f),
                new Vector2(markerSize * 0.5f, markerSize * 0.5f));
            marker.background.color = new Color(baseColor.r, baseColor.g, baseColor.b, team.isPlayerTeam ? 0.90f : 0.72f);
            marker.background.raycastTarget = false;
            SetBoundText(marker.labelText, label, team.isPlayerTeam ? 9 : 8, Color.white, FontStyle.Bold, TextAnchor.MiddleCenter);
            marker.labelText.horizontalOverflow = HorizontalWrapMode.Overflow;
            marker.labelText.verticalOverflow = VerticalWrapMode.Truncate;
            marker.gameObject.SetActive(true);
        }

        private void EnsureRealtimeMemberMarkerCount(RealtimeBattleViewCache cache, RealtimeBattleSnapshot snapshot)
        {
            var targetCount = snapshot == null || snapshot.members == null ? 0 : snapshot.members.Count;
            while (cache.memberMarkers.Count < targetCount)
            {
                var marker = AddUguiRealtimeMemberMarker(cache.mapPrefab.overlayRoot, "RealtimeMemberMarker_Pooled_" + cache.memberMarkers.Count, Vector2.zero);
                marker.gameObject.SetActive(false);
                cache.memberMarkers.Add(marker);
            }
        }

        private void UpdateRealtimeMemberMarkers(RealtimeBattleViewCache cache, RealtimeBattleSnapshot snapshot)
        {
            var memberCount = snapshot.members == null ? 0 : snapshot.members.Count;
            for (var i = 0; i < cache.memberMarkers.Count; i++)
            {
                var marker = cache.memberMarkers[i];
                if (i >= memberCount)
                {
                    marker.gameObject.SetActive(false);
                    continue;
                }

                var member = snapshot.members[i];
                var team = RealtimeBattleQueryUtility.FindTeam(snapshot, member.teamId);
                if (team == null || !ShouldShowRealtimeMemberMarker(team, member, snapshot.time) || !TryUpdateRealtimeMemberMarker(marker, team, member, snapshot.time))
                {
                    marker.gameObject.SetActive(false);
                }
            }
        }

        private bool TryUpdateRealtimeMemberMarker(RuntimeUiRealtimeMemberMarkerPrefab marker, RealtimeTeamState team, RealtimeMemberState member, float snapshotTime)
        {
            var eliminatedAge = member.eliminatedTime < 0f ? 0f : snapshotTime - member.eliminatedTime;
            if (!member.alive && (member.eliminatedTime < 0f || eliminatedAge > RealtimeEliminatedFadeSeconds))
            {
                return false;
            }

            var baseColor = RealtimeBattlePresenter.GetTeamBaseColor(member.teamId);
            var anchor = new Vector2(member.x, member.y);
            var fadeAlpha = !member.alive ? Mathf.Clamp01(1f - eliminatedAge / RealtimeEliminatedFadeSeconds) : 1f;
            var isVisible = member.alive || fadeAlpha > 0f;
            var tagWidth = team.isPlayerTeam ? 76f : 58f;
            var tagHeight = team.isPlayerTeam ? 18f : 15f;
            var yOffset = 8f + (member.slotIndex % 2) * 7f;

            ConfigureUguiAnchoredRect(marker.rectTransform, "RealtimeMemberMarker_" + member.teamId + "_" + member.slotIndex, anchor, anchor, Vector2.zero, Vector2.zero);
            var dotSize = team.isPlayerTeam ? 9f : 7f;
            ConfigureUguiAnchoredRect(marker.dotRect, "Dot", Vector2.zero, Vector2.zero, new Vector2(-dotSize * 0.5f, -dotSize * 0.5f), new Vector2(dotSize * 0.5f, dotSize * 0.5f));
            marker.dotRect.gameObject.SetActive(isVisible);
            marker.dotImage.color = member.knocked ? new Color(1f, 0.90f, 0.18f, 0.96f) : baseColor;
            if (!member.alive)
            {
                marker.dotImage.color = new Color(0.62f, 0.62f, 0.66f, 0.42f * fadeAlpha);
            }

            ConfigureUguiAnchoredRect(marker.pingRect, "Ping", Vector2.zero, Vector2.zero, new Vector2(-11f, -11f), new Vector2(11f, 11f));
            marker.pingRect.gameObject.SetActive(isVisible && team.intent == RealtimeTeamIntent.Fight);
            marker.pingImage.color = new Color(baseColor.r, baseColor.g, baseColor.b, 0.22f);

            ConfigureUguiAnchoredRect(marker.cardRect, "Card", Vector2.zero, Vector2.zero, new Vector2(-tagWidth * 0.5f, yOffset), new Vector2(tagWidth * 0.5f, yOffset + tagHeight));
            var cardColor = member.alive ? new Color(baseColor.r, baseColor.g, baseColor.b, team.isPlayerTeam ? 0.88f : 0.76f) : new Color(0.34f, 0.34f, 0.38f, 0.48f * fadeAlpha);
            if (member.knocked)
            {
                cardColor = new Color(1f, 0.76f, 0.12f, 0.86f);
            }

            marker.cardImage.color = cardColor;
            SetBoundText(marker.nameText, RealtimeBattlePresenter.BuildMemberName(team, member), team.isPlayerTeam ? 9 : 8, Color.white, FontStyle.Bold, TextAnchor.MiddleCenter);
            marker.nameText.horizontalOverflow = HorizontalWrapMode.Overflow;
            marker.nameText.verticalOverflow = VerticalWrapMode.Truncate;
            marker.gameObject.SetActive(true);
            return true;
        }
    }
}

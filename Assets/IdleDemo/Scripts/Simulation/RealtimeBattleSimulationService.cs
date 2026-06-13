using System;
using System.Collections.Generic;
using IdleDemo.Data;

namespace IdleDemo.Simulation
{
    public sealed class RealtimeBattleSimulationService
    {
        private const float MatchDuration = 1030f;
        private const float TickSeconds = 0.25f;
        private const float SnapshotSeconds = 0.25f;
        private const float AirdropReadyTime = 600f;

        private readonly RealtimeBattleTeamBuilder teamBuilder = new RealtimeBattleTeamBuilder();

        public RealtimeBattleResult Simulate(MatchSetup setup)
        {
            var result = new RealtimeBattleResult();
            result.randomSeed = setup == null ? 0 : setup.randomSeed;
            var random = new Random(result.randomSeed + 917);
            var zones = RealtimeBattleMapData.CreateZones();
            var subZones = RealtimeBattleMapData.CreateSubZones(zones);
            var routes = RealtimeBattleMapData.CreateRoutes();
            var mobilityNodes = RealtimeBattleMapData.CreateMobilityNodes();
            var tileMap = RealtimeBattleTileMapBuilder.BuildBermuda(zones, subZones);
            result.tileMap = tileMap;
            result.zones.AddRange(zones);
            result.subZones.AddRange(subZones);
            result.routes.AddRange(routes);
            result.mobilityNodes.AddRange(mobilityNodes);

            var teamBuild = teamBuilder.Build(setup, zones, subZones, random);
            var teams = teamBuild.teams;
            var members = teamBuild.members;
            AssignInitialTiles(tileMap, teams, members);
            var circle = RealtimeCircleSystem.BuildState(0f, MatchDuration);
            var encounters = new Dictionary<int, RealtimeEncounterState>();
            var nextSnapshotTime = 0f;
            var airdropAnnounced = false;
            var lastCircleIndex = circle.circleIndex;
            var lastCirclePhase = circle.phase;

            AddEvent(result, 0f, RealtimeEventType.Drop, 1, -1, "flight", 3,
                "航线进入 Bermuda，16 支队伍开始根据热区和圈型预判跳点。");

            for (var time = 0f; time <= MatchDuration; time += TickSeconds)
            {
                circle = RealtimeCircleSystem.BuildState(time, MatchDuration);
                UpdateCircleEvent(result, circle, ref lastCircleIndex, ref lastCirclePhase, time);
                UpdateAirdropEvent(result, ref airdropAnnounced, time);
                RealtimeMemberDecisionSystem.UpdateDecisions(teams, members, zones, subZones, mobilityNodes, tileMap, circle, setup, random, time);
                RealtimeBattleMovementSystem.UpdateMovement(teams, members, zones, subZones, mobilityNodes, tileMap, circle, time);
                RealtimeBattleLootSystem.UpdateLoot(teams, members, zones, subZones, tileMap, result, random, time, TickSeconds);
                RealtimeBattlePerceptionSystem.UpdatePerception(teams, members, zones, subZones, tileMap, result, random, time, TickSeconds);
                RealtimeBattlePerceptionSystem.UpdateThirdPartyPressure(teams, members, zones, circle, result, random, time, TickSeconds);
                RealtimeBattleCombatSystem.UpdateCombat(teams, members, zones, tileMap, circle, result, random, time, TickSeconds, encounters);
                RealtimeMemberLifeStateSystem.UpdateKnockedLifecycle(teams, members, zones, result, random, time);
                RealtimeMemberLifeStateSystem.UpdateRecovery(teams, members, result, time);
                RealtimeMemberLifeStateSystem.UpdateZoneDamage(teams, members, circle, result, time);
                RealtimeBattleEndgamePressureSystem.ApplyLateEliminations(teams, members, result, time, TickSeconds);
                for (var i = 0; i < teams.Count; i++)
                {
                    RealtimeMemberDecisionSystem.SyncTeamDisplayFromMembers(teams[i], members, zones, subZones, tileMap, circle);
                }
                RealtimeBattleCircleTargeting.EnsureAllTeamTargetsInsideDamagingCircle(teams, circle);

                if (time + 0.001f >= nextSnapshotTime)
                {
                    var snapshot = RealtimeBattleSnapshotBuilder.Create(time, teams, members, circle, result.eventLog);
                    snapshot.mapId = result.mapId;
                    snapshot.tileMapVersion = tileMap.version;
                    result.snapshots.Add(snapshot);
                    nextSnapshotTime += SnapshotSeconds;
                }

                if (CountAliveTeams(teams) <= 1)
                {
                    break;
                }
            }

            var winner = PickWinner(teams);
            result.winnerTeamId = winner == null ? 1 : winner.teamId;
            result.duration = result.snapshots.Count == 0 ? 0f : result.snapshots[result.snapshots.Count - 1].time;
            var finalEventCount = result.eventLog.Count;
            AddEvent(result, result.duration, RealtimeEventType.FinalCircle, result.winnerTeamId, -1, "final", 5,
                TimeLabel(result.duration) + " " + (winner == null ? "队伍" : winner.teamName) + " 获得 Booyah，比赛结束。");
            if (result.snapshots.Count > 0 && result.eventLog.Count > finalEventCount)
            {
                result.snapshots[result.snapshots.Count - 1].recentEvents.Add(result.eventLog[result.eventLog.Count - 1]);
            }

            foreach (var member in members)
            {
                result.finalMembers.Add(RealtimeBattleSnapshotBuilder.CloneMember(member));
            }
            AddSummary(result, teams);
            return result;
        }

        private static void UpdateAirdropEvent(RealtimeBattleResult result, ref bool announced, float time)
        {
            if (announced || time < AirdropReadyTime)
            {
                return;
            }

            announced = true;
            AddEvent(result, time, RealtimeEventType.Airdrop, -1, -1, "airdrop", 4,
                TimeLabel(time) + " 支援空投在 Peak 东侧落下，高价值武器和护甲开始吸引附近队伍。");
        }

        private static void UpdateCircleEvent(RealtimeBattleResult result, RealtimeCircleState circle, ref int lastCircleIndex, ref RealtimeCirclePhase lastPhase, float time)
        {
            if (time <= 0f || (circle.circleIndex == lastCircleIndex && circle.phase == lastPhase))
            {
                return;
            }

            lastCircleIndex = circle.circleIndex;
            lastPhase = circle.phase;
            var type = circle.circleIndex >= 4 ? RealtimeEventType.FinalCircle : RealtimeEventType.Circle;
            var phase = circle.phase == RealtimeCirclePhase.Shrinking ? "开始收缩" : circle.phase == RealtimeCirclePhase.Locked ? "锁定" : "刷新";
            AddEvent(result, time, type, -1, -1, "circle", circle.circleIndex >= 4 ? 5 : 3,
                TimeLabel(time) + " 第 " + circle.circleIndex + " 圈" + phase + "，安全区半径 " + circle.radius.ToString("0.00") + "，全场队伍需要重新评估进圈路线。");
        }

        private static void AddSummary(RealtimeBattleResult result, List<RealtimeTeamState> teams)
        {
            var player = teams.Find(t => t.isPlayerTeam);
            var winner = teams.Find(t => t.teamId == result.winnerTeamId);
            var playerRank = 1;
            foreach (var team in teams)
            {
                if (team == player || team.eliminatedTime < 0f)
                {
                    continue;
                }

                if (player != null && (player.eliminatedTime < 0f || team.eliminatedTime < player.eliminatedTime))
                {
                    playerRank++;
                }
            }

            result.summaryLines.Add("对局回放：16 支队伍完成 Bermuda 全局推演。");
            result.summaryLines.Add("冠军：" + (winner == null ? "未知" : winner.teamName) + "。");
            result.summaryLines.Add("我方排名：" + playerRank + "/16，最终存活 " + (player == null ? 0 : player.aliveCount) + " 人。");
            result.summaryLines.Add("事件记录：" + result.eventLog.Count + " 条，可聚合为战报和关键节点。");
        }

        private static void AddEvent(RealtimeBattleResult result, float time, RealtimeEventType type, int primaryTeamId, int secondaryTeamId, string zoneId, int severity, string text)
        {
            RealtimeBattleEventLog.Add(result, time, type, primaryTeamId, secondaryTeamId, zoneId, severity, text);
        }

        private static void AssignInitialTiles(RealtimeBattleTileMap tileMap, List<RealtimeTeamState> teams, List<RealtimeMemberState> members)
        {
            if (tileMap == null)
            {
                return;
            }

            for (var i = 0; i < members.Count; i++)
            {
                var member = members[i];
                var tile = RealtimeBattleTileQueryService.FindNearestWalkableTile(tileMap, member.x, member.y);
                if (tile == null)
                {
                    continue;
                }

                member.currentTileId = tile.tileId;
                member.targetTileId = tile.tileId;
                member.coverScore = Math.Max(member.coverScore, tile.coverScore);
                if (string.IsNullOrEmpty(member.currentSubZoneId))
                {
                    member.currentSubZoneId = tile.subZoneId;
                }
            }

            for (var i = 0; i < teams.Count; i++)
            {
                RealtimeTeamStateUtility.RecenterTeamOnAliveMembers(teams[i], members);
                var tile = RealtimeBattleTileQueryService.FindNearestWalkableTile(tileMap, teams[i].x, teams[i].y);
                if (tile == null)
                {
                    continue;
                }

                teams[i].currentTileId = tile.tileId;
                teams[i].targetTileId = tile.tileId;
            }
        }

        private static RealtimeTeamState PickWinner(List<RealtimeTeamState> teams)
        {
            RealtimeTeamState winner = null;
            foreach (var team in teams)
            {
                if (team.aliveCount > 0)
                {
                    return team;
                }

                if (winner == null || team.eliminatedTime > winner.eliminatedTime)
                {
                    winner = team;
                }
            }

            return winner;
        }

        private static int CountAliveTeams(List<RealtimeTeamState> teams)
        {
            var count = 0;
            foreach (var team in teams)
            {
                if (team.aliveCount > 0)
                {
                    count++;
                }
            }

            return count;
        }

        private static string TimeLabel(float time)
        {
            return RealtimeBattleEventLog.TimeLabel(time);
        }

    }
}

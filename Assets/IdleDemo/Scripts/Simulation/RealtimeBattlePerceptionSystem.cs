using System;
using System.Collections.Generic;
using IdleDemo.Data;
using static IdleDemo.Simulation.RealtimeBattleMathUtility;

namespace IdleDemo.Simulation
{
    internal static class RealtimeBattlePerceptionSystem
    {
        public static void UpdatePerception(
            List<RealtimeTeamState> teams,
            List<RealtimeMemberState> members,
            List<BermudaZoneData> zones,
            List<BermudaSubZoneData> subZones,
            RealtimeBattleTileMap tileMap,
            RealtimeBattleResult result,
            Random random,
            float time,
            float tickSeconds)
        {
            for (var i = 0; i < members.Count; i++)
            {
                var member = members[i];
                if (!RealtimeMemberLifeStateSystem.IsCombatReady(member))
                {
                    continue;
                }

                var subZone = FindSubZone(subZones, member.currentSubZoneId) ?? FindNearestSubZone(subZones, member.x, member.y);
                var tile = RealtimeBattleTerrainContextService.ResolveMemberTile(tileMap, member);
                if (subZone != null)
                {
                    member.currentSubZoneId = subZone.subZoneId;
                    member.coverScore = ClampScore(subZone.coverDensity * 72f + (tile == null ? 0f : tile.coverScore * 0.28f));
                    member.sightRange = 0.026f + member.awarenessSkill * 0.00022f + subZone.sightValue * 0.020f + (tile == null ? 0f : tile.sightBonus * 0.018f);
                    member.hearingRange = 0.045f + member.awarenessSkill * 0.00028f + subZone.indoorRatio * 0.010f + (tile == null ? 0f : tile.soundPropagation * 0.008f);
                }
                else if (tile != null)
                {
                    member.coverScore = ClampScore(tile.coverScore);
                    member.sightRange = 0.026f + member.awarenessSkill * 0.00022f + tile.sightBonus * 0.024f;
                    member.hearingRange = 0.045f + member.awarenessSkill * 0.00028f + tile.soundPropagation * 0.010f;
                }

                member.noiseRadius = Math.Max(0f, member.noiseRadius - tickSeconds * 0.020f);
                if (member.combatState == RealtimeCombatState.Reset)
                {
                    member.combatState = RealtimeCombatState.None;
                }
            }

            for (var i = 0; i < members.Count; i++)
            {
                var observer = members[i];
                if (!RealtimeMemberLifeStateSystem.IsCombatReady(observer))
                {
                    continue;
                }

                for (var j = 0; j < members.Count; j++)
                {
                    var target = members[j];
                    if (!RealtimeMemberLifeStateSystem.IsCombatReady(target) || target.teamId == observer.teamId)
                    {
                        continue;
                    }

                    if (!CanPerceive(observer, target, subZones, tileMap, out var reason))
                    {
                        continue;
                    }

                    observer.knownEnemyTeamId = target.teamId;
                    observer.combatState = reason == "gunfire" ? RealtimeCombatState.Contact : RealtimeCombatState.Spotting;
                    var observerTeam = teams.Find(t => t.teamId == observer.teamId);
                    if (observerTeam != null)
                    {
                        observerTeam.knownEnemyTeamId = target.teamId;
                        observerTeam.dangerLevel = Math.Min(100f, observerTeam.dangerLevel + 3f);
                        if (reason == "gunfire")
                        {
                            observerTeam.lastGunfireHeardTime = time;
                        }
                    }

                    if (result != null && random.NextDouble() < (observer.teamId == 1 || target.teamId == 1 ? 0.018d : 0.004d) * tickSeconds)
                    {
                        var zone = FindNearestZone(zones, target.x, target.y);
                        RealtimeBattleEventLog.Add(result, time, reason == "gunfire" ? RealtimeEventType.GunfireHeard : RealtimeEventType.EnemySpotted, observer.teamId, target.teamId, zone.zoneId, observer.teamId == 1 || target.teamId == 1 ? 4 : 1,
                            RealtimeBattleEventLog.TimeLabel(time) + " " + observer.displayName + " 通过" + (reason == "gunfire" ? "枪声" : "视野") + "发现 " + target.displayName + "。");
                    }

                    break;
                }
            }
        }

        public static void UpdateThirdPartyPressure(
            List<RealtimeTeamState> teams,
            List<RealtimeMemberState> members,
            List<BermudaZoneData> zones,
            RealtimeCircleState circle,
            RealtimeBattleResult result,
            Random random,
            float time,
            float tickSeconds)
        {
            foreach (var team in teams)
            {
                if (team.aliveCount <= 0 || team.intent == RealtimeTeamIntent.Fight || team.intent == RealtimeTeamIntent.Retreat || team.knownEnemyTeamId <= 0)
                {
                    continue;
                }

                var profile = RealtimeTacticProfiles.ForTeam(team);
                if (RealtimeCirclePressureUtility.ShouldPrioritizeCircle(team, circle) || team.resourceScore < 54f || team.aliveCount <= 2)
                {
                    continue;
                }

                var enemyMember = members.Find(m => m.teamId == team.knownEnemyTeamId && m.alive);
                if (enemyMember == null)
                {
                    continue;
                }

                var distance = Distance(team.x, team.y, enemyMember.x, enemyMember.y);
                var styleBonus = team.style == RealtimeTeamStyle.AggressiveRush ? 0.16d : team.style == RealtimeTeamStyle.ZoneControl ? 0.06d : 0.02d;
                var chance = Math.Max(0d, 0.04d + styleBonus + profile.thirdPartyChanceBonus + Math.Max(0d, 0.12d - distance)) * tickSeconds;
                if (random.NextDouble() > chance)
                {
                    continue;
                }

                team.intent = RealtimeTeamIntent.ThirdParty;
                team.formationMode = profile.pressureFormation;
                team.targetX = enemyMember.x;
                team.targetY = enemyMember.y;
                team.combatTargetTeamId = enemyMember.teamId;
                if (result != null)
                {
                    var zone = FindNearestZone(zones, enemyMember.x, enemyMember.y);
                    RealtimeBattleEventLog.Add(result, time, RealtimeEventType.ThirdParty, team.teamId, enemyMember.teamId, zone.zoneId, team.isPlayerTeam ? 4 : 2,
                        RealtimeBattleEventLog.TimeLabel(time) + " " + team.teamName + " 听到交火后靠近 " + zone.displayName + "，准备劝架。");
                }
            }
        }

        private static bool CanPerceive(RealtimeMemberState observer, RealtimeMemberState target, List<BermudaSubZoneData> subZones, RealtimeBattleTileMap tileMap, out string reason)
        {
            var distance = Distance(observer.x, observer.y, target.x, target.y);
            var targetSubZone = FindSubZone(subZones, target.currentSubZoneId);
            var terrain = RealtimeBattleTerrainContextService.Build(tileMap, observer, target);
            var coverPenalty = targetSubZone == null ? target.coverScore * 0.00020f : targetSubZone.coverDensity * 0.015f;
            if (terrain.targetTile != null)
            {
                coverPenalty += terrain.targetTile.sightBlock * 0.012f;
            }

            var sightRange = observer.sightRange + observer.awarenessSkill * 0.00010f + (terrain.actorTile == null ? 0f : terrain.actorTile.sightBonus * 0.014f) - coverPenalty;
            if (target.noiseRadius > 0.001f && distance <= Math.Max(observer.hearingRange, target.noiseRadius))
            {
                reason = "gunfire";
                return true;
            }

            if (distance <= sightRange && RealtimeBattleTileQueryService.HasLineOfSightSampled(tileMap, observer.currentTileId, target.currentTileId, 2.4f))
            {
                reason = "sight";
                return true;
            }

            reason = string.Empty;
            return false;
        }

    }
}

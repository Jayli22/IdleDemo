using System;
using System.Collections.Generic;
using IdleDemo.Data;
using static IdleDemo.Simulation.RealtimeBattleMathUtility;

namespace IdleDemo.Simulation
{
    internal static class RealtimeMemberDecisionSystem
    {
        private const float AirdropReadyTime = 600f;
        private const float AirdropContestedUntil = 735f;

        public static void UpdateDecisions(
            List<RealtimeTeamState> teams,
            List<RealtimeMemberState> members,
            List<BermudaZoneData> zones,
            List<BermudaSubZoneData> subZones,
            List<RealtimeMobilityNodeData> mobilityNodes,
            RealtimeBattleTileMap tileMap,
            RealtimeCircleState circle,
            MatchSetup setup,
            Random random,
            float time)
        {
            for (var i = 0; i < teams.Count; i++)
            {
                RealtimeTeamStateUtility.SyncTeamCounts(teams[i], members);
                RealtimeTeamStateUtility.RecenterTeamOnAliveMembers(teams[i], members);
                if (teams[i].aliveCount <= 0)
                {
                    teams[i].intent = RealtimeTeamIntent.Eliminated;
                }
            }

            for (var i = 0; i < members.Count; i++)
            {
                var member = members[i];
                if (!member.alive)
                {
                    member.localIntent = RealtimeMemberIntent.Eliminated;
                    member.targetX = member.x;
                    member.targetY = member.y;
                    continue;
                }

                var team = teams.Find(t => t.teamId == member.teamId);
                if (team == null || team.aliveCount <= 0)
                {
                    continue;
                }

                UpdateMemberDecision(team, member, members, zones, subZones, mobilityNodes, tileMap, circle, setup, random, time);
            }

            for (var i = 0; i < teams.Count; i++)
            {
                SyncTeamDisplayFromMembers(teams[i], members, zones, subZones, tileMap, circle);
            }
        }

        public static void SyncTeamDisplayFromMembers(
            RealtimeTeamState team,
            List<RealtimeMemberState> members,
            List<BermudaZoneData> zones,
            List<BermudaSubZoneData> subZones,
            RealtimeBattleTileMap tileMap,
            RealtimeCircleState circle)
        {
            RealtimeTeamStateUtility.SyncTeamCounts(team, members);
            if (team.aliveCount <= 0)
            {
                team.intent = RealtimeTeamIntent.Eliminated;
                return;
            }

            var x = 0f;
            var y = 0f;
            var targetX = 0f;
            var targetY = 0f;
            var count = 0;
            var retreat = 0;
            var combat = 0;
            var rescue = 0;
            var loot = 0;
            var scout = 0;
            var hold = 0;

            for (var i = 0; i < members.Count; i++)
            {
                var member = members[i];
                if (member.teamId != team.teamId || !member.alive)
                {
                    continue;
                }

                x += member.x;
                y += member.y;
                targetX += member.targetX;
                targetY += member.targetY;
                count++;
                if (member.localIntent == RealtimeMemberIntent.Retreat) retreat++;
                else if (member.localIntent == RealtimeMemberIntent.Fire || member.localIntent == RealtimeMemberIntent.Flank) combat++;
                else if (member.localIntent == RealtimeMemberIntent.Rescue || member.localIntent == RealtimeMemberIntent.Heal) rescue++;
                else if (member.localIntent == RealtimeMemberIntent.Loot) loot++;
                else if (member.localIntent == RealtimeMemberIntent.Scout) scout++;
                else if (member.localIntent == RealtimeMemberIntent.HoldAngle) hold++;
            }

            if (count <= 0)
            {
                return;
            }

            team.x = Clamp01(x / count);
            team.y = Clamp01(y / count);
            team.targetX = Clamp01(targetX / count);
            team.targetY = Clamp01(targetY / count);
            team.visibleToPlayer = true;

            if (rescue > 0)
            {
                team.intent = RealtimeTeamIntent.Heal;
                team.formationMode = RealtimeFormationMode.RescueCluster;
            }
            else if (retreat > 0)
            {
                team.intent = RealtimeTeamIntent.Retreat;
                team.formationMode = RealtimeFormationMode.TravelColumn;
            }
            else if (combat > 0)
            {
                team.intent = RealtimeTeamIntent.Fight;
                team.formationMode = RealtimeFormationMode.CombatLine;
            }
            else if (loot >= Math.Max(1, count / 2))
            {
                team.intent = RealtimeTeamIntent.Loot;
                team.formationMode = RealtimeFormationMode.LootPairs;
            }
            else if (hold > 0)
            {
                team.intent = RealtimeTeamIntent.HoldChoke;
                team.formationMode = RealtimeFormationMode.CombatLine;
            }
            else if (scout > 0)
            {
                team.intent = RealtimeTeamIntent.Scout;
                team.formationMode = RealtimeFormationMode.SplitPressure;
            }
            else
            {
                team.intent = RealtimeTeamIntent.Rotate;
                team.formationMode = circle != null && circle.radius < 0.18f ? RealtimeFormationMode.FinalTight : RealtimeFormationMode.TravelColumn;
            }

            var zone = FindNearestZone(zones, team.x, team.y);
            team.currentZoneId = zone.zoneId;
            var subZone = FindNearestSubZone(subZones, team.x, team.y);
            if (subZone != null)
            {
                team.currentSubZoneId = subZone.subZoneId;
            }

            var currentTile = RealtimeBattleTileQueryService.FindNearestWalkableTile(tileMap, team.x, team.y);
            if (currentTile != null)
            {
                team.currentTileId = currentTile.tileId;
            }

            var targetTile = RealtimeBattleTileQueryService.FindNearestWalkableTile(tileMap, team.targetX, team.targetY);
            if (targetTile != null)
            {
                team.targetTileId = targetTile.tileId;
            }
        }

        private static void UpdateMemberDecision(
            RealtimeTeamState team,
            RealtimeMemberState member,
            List<RealtimeMemberState> members,
            List<BermudaZoneData> zones,
            List<BermudaSubZoneData> subZones,
            List<RealtimeMobilityNodeData> mobilityNodes,
            RealtimeBattleTileMap tileMap,
            RealtimeCircleState circle,
            MatchSetup setup,
            Random random,
            float time)
        {
            if (member.knocked)
            {
                member.localIntent = RealtimeMemberIntent.Heal;
                member.targetX = member.x;
                member.targetY = member.y;
                SetMemberTargetTile(tileMap, member);
                return;
            }

            var outsideDamagingCircle = circle != null
                                        && circle.damageLevel > 0
                                        && Distance(member.x, member.y, circle.centerX, circle.centerY) > circle.radius;
            var knockedMember = RealtimeMemberLifeStateSystem.FindKnockedMember(team, members);
            var knownEnemy = FindKnownEnemyMember(members, member);
            var urgent = outsideDamagingCircle
                         || knownEnemy != null
                         || knockedMember != null
                         || team.intent == RealtimeTeamIntent.Retreat;

            if (!urgent && time < member.nextTargetUpdateTime && Distance(member.x, member.y, member.targetX, member.targetY) > 0.010f)
            {
                SetMemberTargetTile(tileMap, member);
                return;
            }

            if (outsideDamagingCircle || team.intent == RealtimeTeamIntent.Retreat)
            {
                SetCircleTarget(tileMap, member, circle, random, time);
                member.localIntent = RealtimeMemberIntent.Retreat;
                return;
            }

            if (knockedMember != null && knockedMember != member)
            {
                SetRescueOrCoverTarget(member, knockedMember, time);
                return;
            }

            if (knownEnemy != null && ShouldTakeMemberFight(member, team, circle))
            {
                SetCombatTarget(member, knownEnemy, time);
                SetMemberTargetTile(tileMap, member);
                return;
            }

            if (ShouldContestAirdrop(team, member, setup, time))
            {
                SetAirdropTarget(member, time);
                SetMemberTargetTile(tileMap, member);
                return;
            }

            if (ShouldLootMember(team, member, circle, time))
            {
                member.localIntent = ResolveLootIntent(member);
                AssignIndependentLootTarget(team, member, subZones, time);
                SetMemberTargetTile(tileMap, member);
                return;
            }

            SetRotationOrHoldTarget(tileMap, member, circle, random, time);
        }

        private static bool ShouldTakeMemberFight(RealtimeMemberState member, RealtimeTeamState team, RealtimeCircleState circle)
        {
            if (member.personalResourceScore < 34f && member.role != PlayerRole.Assault)
            {
                return false;
            }

            if (circle != null && circle.damageLevel > 0 && Distance(member.x, member.y, circle.centerX, circle.centerY) > circle.radius * 0.94f)
            {
                return member.role == PlayerRole.Assault && team.aliveCount >= 3;
            }

            return member.role == PlayerRole.Assault
                   || member.role == PlayerRole.Sniper
                   || team.style == RealtimeTeamStyle.AggressiveRush
                   || team.tactic == TacticType.Aggressive;
        }

        private static bool ShouldContestAirdrop(RealtimeTeamState team, RealtimeMemberState member, MatchSetup setup, float time)
        {
            if (time < AirdropReadyTime || time >= AirdropContestedUntil)
            {
                return false;
            }

            if (team.isPlayerTeam && setup != null && setup.team != null && setup.team.midMatchDecision == MidMatchDecisionType.ChaseAirdrop)
            {
                return member.role == PlayerRole.Assault || member.role == PlayerRole.Commander || member.personalResourceScore >= 52f;
            }

            return !team.isPlayerTeam
                   && (team.style == RealtimeTeamStyle.AggressiveRush || team.style == RealtimeTeamStyle.EdgeLoot)
                   && member.personalResourceScore < 72f
                   && member.slotIndex < 2;
        }

        private static bool ShouldLootMember(RealtimeTeamState team, RealtimeMemberState member, RealtimeCircleState circle, float time)
        {
            if (circle != null && RealtimeCirclePressureUtility.ShouldPrioritizeCircle(team, circle))
            {
                return false;
            }

            var profile = RealtimeTacticProfiles.ForTeam(team);
            var desired = profile.desiredResourceScore;
            if (member.role == PlayerRole.Support) desired += 4f;
            if (member.role == PlayerRole.Assault) desired -= 4f;
            if (team.style == RealtimeTeamStyle.EdgeLoot) desired += 6f;
            if (time > 270f && (team.tactic == TacticType.Aggressive || member.knownEnemyTeamId > 0)) desired -= 10f;
            return member.personalResourceScore < desired || member.inventory.armorLevel < 2 && time < 540f;
        }

        private static RealtimeMemberIntent ResolveLootIntent(RealtimeMemberState member)
        {
            if (member.role == PlayerRole.Commander) return RealtimeMemberIntent.Scout;
            if (member.role == PlayerRole.Sniper) return RealtimeMemberIntent.HoldAngle;
            return RealtimeMemberIntent.Loot;
        }

        private static void AssignIndependentLootTarget(RealtimeTeamState team, RealtimeMemberState member, List<BermudaSubZoneData> subZones, float time)
        {
            var offset = RoleOffset(member, time, member.localIntent == RealtimeMemberIntent.Scout ? 0.026f : 0.018f);
            RealtimeMemberTacticSystem.AssignIndependentLootTarget(team, member, subZones, offset, time);
            member.nextTargetUpdateTime = time + 18f + member.slotIndex * 3f + (team.teamId % 5);
        }

        private static void SetRescueOrCoverTarget(RealtimeMemberState member, RealtimeMemberState knockedMember, float time)
        {
            var offset = RoleOffset(member, time, member.role == PlayerRole.Support ? 0.010f : 0.022f);
            if (member.role == PlayerRole.Support || member.role == PlayerRole.Commander || Distance(member.x, member.y, knockedMember.x, knockedMember.y) < 0.045f)
            {
                member.localIntent = RealtimeMemberIntent.Rescue;
                member.targetX = Clamp01(knockedMember.x + offset.Item1 * 0.45f);
                member.targetY = Clamp01(knockedMember.y + offset.Item2 * 0.45f);
            }
            else
            {
                member.localIntent = member.role == PlayerRole.Sniper ? RealtimeMemberIntent.HoldAngle : RealtimeMemberIntent.Fire;
                member.targetX = Clamp01(knockedMember.x + offset.Item1);
                member.targetY = Clamp01(knockedMember.y + offset.Item2);
            }

            member.nextTargetUpdateTime = time + 4f;
        }

        private static void SetCombatTarget(RealtimeMemberState member, RealtimeMemberState enemy, float time)
        {
            var radius = member.role == PlayerRole.Sniper ? 0.040f : member.role == PlayerRole.Assault ? 0.014f : 0.026f;
            var offset = RoleOffset(member, time, radius);
            if (member.role == PlayerRole.Assault)
            {
                member.localIntent = RealtimeMemberIntent.Flank;
            }
            else if (member.role == PlayerRole.Sniper)
            {
                member.localIntent = RealtimeMemberIntent.HoldAngle;
            }
            else
            {
                member.localIntent = RealtimeMemberIntent.Fire;
            }

            member.targetX = Clamp01(enemy.x + offset.Item1);
            member.targetY = Clamp01(enemy.y + offset.Item2);
            member.nextTargetUpdateTime = time + 3.5f + member.slotIndex;
        }

        private static void SetAirdropTarget(RealtimeMemberState member, float time)
        {
            var offset = RoleOffset(member, time, member.role == PlayerRole.Sniper ? 0.035f : 0.018f);
            member.localIntent = member.role == PlayerRole.Sniper ? RealtimeMemberIntent.HoldAngle : RealtimeMemberIntent.Scout;
            member.targetX = Clamp01(0.62f + offset.Item1);
            member.targetY = Clamp01(0.50f + offset.Item2);
            member.nextTargetUpdateTime = time + 8f + member.slotIndex * 2f;
        }

        private static void SetRotationOrHoldTarget(RealtimeBattleTileMap tileMap, RealtimeMemberState member, RealtimeCircleState circle, Random random, float time)
        {
            if (member.role == PlayerRole.Sniper || member.role == PlayerRole.Commander)
            {
                var highGround = FindUsefulHighGround(tileMap, member, circle);
                if (highGround != null)
                {
                    member.localIntent = member.role == PlayerRole.Sniper ? RealtimeMemberIntent.HoldAngle : RealtimeMemberIntent.Scout;
                    member.targetX = highGround.centerX;
                    member.targetY = highGround.centerY;
                    member.targetTileId = highGround.tileId;
                    member.nextTargetUpdateTime = time + 16f + member.slotIndex * 2f;
                    return;
                }
            }

            SetCircleTarget(tileMap, member, circle, random, time);
            member.localIntent = member.role == PlayerRole.Commander ? RealtimeMemberIntent.Scout : RealtimeMemberIntent.Follow;
        }

        private static void SetCircleTarget(RealtimeBattleTileMap tileMap, RealtimeMemberState member, RealtimeCircleState circle, Random random, float time)
        {
            var best = FindMemberCircleTile(tileMap, member, circle);
            if (best != null)
            {
                var offset = RoleOffset(member, time, circle != null && circle.radius < 0.18f ? 0.008f : 0.018f);
                member.targetX = Clamp01(best.centerX + offset.Item1 * 0.35f);
                member.targetY = Clamp01(best.centerY + offset.Item2 * 0.35f);
                member.targetTileId = best.tileId;
            }
            else if (circle != null)
            {
                var angle = random.NextDouble() * Math.PI * 2d;
                var radius = circle.radius * (0.18f + (float)random.NextDouble() * 0.30f);
                member.targetX = Clamp01(circle.centerX + (float)Math.Cos(angle) * radius);
                member.targetY = Clamp01(circle.centerY + (float)Math.Sin(angle) * radius);
            }

            member.nextTargetUpdateTime = time + 14f + member.slotIndex * 2f;
            SetMemberTargetTile(tileMap, member);
        }

        private static RealtimeBattleTile FindMemberCircleTile(RealtimeBattleTileMap tileMap, RealtimeMemberState member, RealtimeCircleState circle)
        {
            if (tileMap == null || circle == null)
            {
                return null;
            }

            RealtimeBattleTile best = null;
            var bestScore = float.MaxValue;
            for (var i = 0; i < tileMap.tiles.Count; i++)
            {
                var tile = tileMap.tiles[i];
                if (!tile.walkable || !RealtimeBattleTileQueryService.IsInsideCircle(tile, circle))
                {
                    continue;
                }

                var distance = Distance(member.x, member.y, tile.centerX, tile.centerY);
                var centerDistance = Distance(tile.centerX, tile.centerY, circle.centerX, circle.centerY);
                var score = distance + tile.moveCost * 0.035f + tile.openFieldRisk * 0.030f - tile.coverScore * 0.0007f;
                if (centerDistance > circle.radius * 0.84f)
                {
                    score += 0.06f;
                }

                if (member.role == PlayerRole.Sniper)
                {
                    score -= tile.elevation * 0.04f + tile.sightBonus * 0.05f;
                }

                if (score < bestScore)
                {
                    bestScore = score;
                    best = tile;
                }
            }

            return best;
        }

        private static RealtimeBattleTile FindUsefulHighGround(RealtimeBattleTileMap tileMap, RealtimeMemberState member, RealtimeCircleState circle)
        {
            if (tileMap == null)
            {
                return null;
            }

            RealtimeBattleTile best = null;
            var bestScore = float.MaxValue;
            for (var i = 0; i < tileMap.tiles.Count; i++)
            {
                var tile = tileMap.tiles[i];
                if (!tile.walkable || tile.elevation < 0.62f)
                {
                    continue;
                }

                if (circle != null && circle.damageLevel > 0 && !RealtimeBattleTileQueryService.IsInsideCircle(tile, circle))
                {
                    continue;
                }

                var distance = Distance(member.x, member.y, tile.centerX, tile.centerY);
                if (distance > 0.16f)
                {
                    continue;
                }

                var score = distance - tile.sightBonus * 0.05f - tile.coverScore * 0.0006f;
                if (score < bestScore)
                {
                    bestScore = score;
                    best = tile;
                }
            }

            return best;
        }

        private static RealtimeMemberState FindKnownEnemyMember(List<RealtimeMemberState> members, RealtimeMemberState member)
        {
            if (member.knownEnemyTeamId <= 0)
            {
                return null;
            }

            RealtimeMemberState best = null;
            var bestDistance = float.MaxValue;
            for (var i = 0; i < members.Count; i++)
            {
                var candidate = members[i];
                if (candidate.teamId != member.knownEnemyTeamId || !RealtimeMemberLifeStateSystem.IsCombatReady(candidate))
                {
                    continue;
                }

                var distance = Distance(member.x, member.y, candidate.x, candidate.y);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = candidate;
                }
            }

            return best;
        }

        private static void SetMemberTargetTile(RealtimeBattleTileMap tileMap, RealtimeMemberState member)
        {
            var target = RealtimeBattleTileQueryService.FindNearestWalkableTile(tileMap, member.targetX, member.targetY);
            if (target != null)
            {
                member.targetTileId = target.tileId;
            }
        }

        private static Tuple<float, float> RoleOffset(RealtimeMemberState member, float time, float radius)
        {
            var angle = member.teamId * 1.37f + member.slotIndex * 1.91f + time * 0.011f;
            if (member.role == PlayerRole.Sniper) angle += 1.2f;
            if (member.role == PlayerRole.Support) angle += 2.1f;
            return Tuple.Create((float)Math.Cos(angle) * radius, (float)Math.Sin(angle) * radius);
        }
    }
}

using System;
using System.Collections.Generic;
using IdleDemo.Data;
using static IdleDemo.Simulation.RealtimeBattleMathUtility;

namespace IdleDemo.Simulation
{
    internal static class RealtimeBattleMovementSystem
    {
        private const float MaxMemberSeparation = 0.070f;
        private const float LootMemberSeparation = 0.115f;

        public static void UpdateMovement(
            List<RealtimeTeamState> teams,
            List<RealtimeMemberState> members,
            List<BermudaZoneData> zones,
            List<BermudaSubZoneData> subZones,
            List<RealtimeMobilityNodeData> mobilityNodes,
            RealtimeBattleTileMap tileMap,
            RealtimeCircleState circle,
            float time)
        {
            foreach (var team in teams)
            {
                if (team.aliveCount <= 0)
                {
                    continue;
                }

                UpdateTeamTileState(tileMap, team);
                UpdateMemberMovement(team, members, subZones, tileMap, circle, mobilityNodes, time);
                RealtimeTeamStateUtility.RecenterTeamOnAliveMembers(team, members);
                RealtimeTeamStateUtility.SyncTeamCounts(team, members);
                UpdateTeamTileState(tileMap, team);

                var nearest = FindNearestZone(zones, team.x, team.y);
                team.currentZoneId = nearest.zoneId;
                var nearestSubZone = FindNearestSubZone(subZones, team.x, team.y);
                if (nearestSubZone != null)
                {
                    team.currentSubZoneId = nearestSubZone.subZoneId;
                }
            }
        }

        private static void UpdateMemberMovement(
            RealtimeTeamState team,
            List<RealtimeMemberState> members,
            List<BermudaSubZoneData> subZones,
            RealtimeBattleTileMap tileMap,
            RealtimeCircleState circle,
            List<RealtimeMobilityNodeData> mobilityNodes,
            float time)
        {
            for (var i = 0; i < members.Count; i++)
            {
                var member = members[i];
                if (member.teamId != team.teamId || !member.alive)
                {
                    continue;
                }

                if (member.knocked)
                {
                    member.localIntent = RealtimeMemberIntent.Heal;
                    member.combatState = RealtimeCombatState.Knocked;
                    member.targetX = member.x;
                    member.targetY = member.y;
                    member.targetTileId = member.currentTileId;
                    member.pathTileIds.Clear();
                    member.suppression = Math.Min(100f, member.suppression + 0.6f);
                    continue;
                }

                if (Distance(member.x, member.y, circle.centerX, circle.centerY) > circle.radius && circle.damageLevel > 0)
                {
                    member.targetX = Clamp01(circle.centerX + (member.x - circle.centerX) * 0.35f);
                    member.targetY = Clamp01(circle.centerY + (member.y - circle.centerY) * 0.35f);
                    member.localIntent = RealtimeMemberIntent.Retreat;
                }

                var maxSeparation = member.localIntent == RealtimeMemberIntent.Loot || member.localIntent == RealtimeMemberIntent.Scout
                    ? LootMemberSeparation
                    : MaxMemberSeparation;
                if (circle.damageLevel >= 2 || member.localIntent == RealtimeMemberIntent.Retreat || member.localIntent == RealtimeMemberIntent.Rescue)
                {
                    maxSeparation = Math.Min(maxSeparation, MaxMemberSeparation);
                }

                var teammate = FindClosestAliveTeammate(members, member);
                if (teammate != null && Distance(member.x, member.y, teammate.x, teammate.y) > maxSeparation)
                {
                    member.targetX = Clamp01((member.x + teammate.x) * 0.5f);
                    member.targetY = Clamp01((member.y + teammate.y) * 0.5f);
                }

                var speed = 0.00050f + member.movementSkill * 0.0000022f;
                if (member.localIntent == RealtimeMemberIntent.Loot) speed = 0.00058f + member.movementSkill * 0.0000024f;
                else if (member.localIntent == RealtimeMemberIntent.Scout) speed = 0.00074f + member.movementSkill * 0.0000027f;
                else if (member.localIntent == RealtimeMemberIntent.Flank) speed = 0.00070f + member.movementSkill * 0.0000025f;
                else if (member.localIntent == RealtimeMemberIntent.Fire || member.localIntent == RealtimeMemberIntent.HoldAngle) speed = 0.00034f + member.movementSkill * 0.0000014f;
                else if (member.localIntent == RealtimeMemberIntent.Rescue || member.localIntent == RealtimeMemberIntent.Heal) speed = 0.00036f + member.movementSkill * 0.0000016f;
                else if (member.localIntent == RealtimeMemberIntent.Retreat) speed = 0.00078f + member.movementSkill * 0.0000028f;
                if (member.localIntent == RealtimeMemberIntent.Scout || member.localIntent == RealtimeMemberIntent.Flank || member.localIntent == RealtimeMemberIntent.Retreat)
                {
                    speed *= RealtimeTacticProfiles.ForTeam(team).movementSpeedMultiplier;
                }
                if (Distance(member.x, member.y, circle.centerX, circle.centerY) > circle.radius) speed += 0.00058f;
                speed *= NearbyMobilitySpeedMultiplier(mobilityNodes, member);
                speed *= Math.Max(0.62f, 1f - team.fatigue / 220f);
                speed *= Math.Max(0.55f, 1f - member.suppression / 180f);

                MoveMemberByTilePath(tileMap, member, speed, circle);
                member.suppression = Math.Max(0f, member.suppression - 1.2f);
            }
        }

        private static float NearbyMobilitySpeedMultiplier(List<RealtimeMobilityNodeData> mobilityNodes, RealtimeMemberState member)
        {
            if (mobilityNodes == null)
            {
                return 1f;
            }

            for (var i = 0; i < mobilityNodes.Count; i++)
            {
                var node = mobilityNodes[i];
                if (node.available && Distance(member.x, member.y, node.x, node.y) <= 0.035f)
                {
                    member.noiseRadius = Math.Max(member.noiseRadius, node.noiseRadius);
                    return node.speedMultiplier;
                }
            }

            return 1f;
        }

        private static float IndexWeightedDelay(int teamId, int index)
        {
            return 4f + ((teamId * 3 + index * 5) % 8);
        }

        private static RealtimeMemberState FindClosestAliveTeammate(List<RealtimeMemberState> members, RealtimeMemberState member)
        {
            RealtimeMemberState best = null;
            var bestDistance = float.MaxValue;
            for (var i = 0; i < members.Count; i++)
            {
                var teammate = members[i];
                if (teammate == member || teammate.teamId != member.teamId || !teammate.alive || teammate.knocked)
                {
                    continue;
                }

                var distance = Distance(member.x, member.y, teammate.x, teammate.y);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = teammate;
                }
            }

            return best;
        }

        private static void MoveMemberToward(RealtimeMemberState member, float targetX, float targetY, float speed)
        {
            var dx = targetX - member.x;
            var dy = targetY - member.y;
            var distance = (float)Math.Sqrt(dx * dx + dy * dy);
            if (distance <= 0.001f)
            {
                return;
            }

            var step = Math.Min(speed, distance);
            member.x = Clamp01(member.x + dx / distance * step);
            member.y = Clamp01(member.y + dy / distance * step);
        }

        private static void MoveMemberByTilePath(RealtimeBattleTileMap tileMap, RealtimeMemberState member, float speed, RealtimeCircleState circle)
        {
            if (tileMap == null)
            {
                MoveMemberToward(member, member.targetX, member.targetY, speed);
                return;
            }

            var current = RealtimeBattleTileQueryService.GetTile(tileMap, member.currentTileId);
            if (current == null || !current.walkable)
            {
                current = RealtimeBattleTileQueryService.FindNearestWalkableTile(tileMap, member.x, member.y);
                if (current == null)
                {
                    MoveMemberToward(member, member.targetX, member.targetY, speed);
                    return;
                }

                member.currentTileId = current.tileId;
            }

            var target = RealtimeBattleTileQueryService.GetTile(tileMap, member.targetTileId);
            if (target == null || !target.walkable || Distance(target.centerX, target.centerY, member.targetX, member.targetY) > 0.045f)
            {
                target = RealtimeBattleTileQueryService.FindNearestWalkableTile(tileMap, member.targetX, member.targetY);
                if (target == null)
                {
                    MoveMemberToward(member, member.targetX, member.targetY, speed);
                    return;
                }

                member.targetTileId = target.tileId;
            }

            if (member.pathTileIds.Count == 0 || member.pathTileIds[member.pathTileIds.Count - 1] != member.targetTileId || !member.pathTileIds.Contains(member.currentTileId))
            {
                member.pathTileIds = RealtimeBattleTilePathService.FindPath(tileMap, member.currentTileId, member.targetTileId, circle, true);
            }

            if (member.pathTileIds.Count <= 1)
            {
                MoveMemberToward(member, target.centerX, target.centerY, speed);
                if (Distance(member.x, member.y, target.centerX, target.centerY) < 0.004f)
                {
                    member.currentTileId = target.tileId;
                }
                return;
            }

            var pathIndex = member.pathTileIds.IndexOf(member.currentTileId);
            if (pathIndex < 0)
            {
                pathIndex = 0;
            }

            var nextIndex = Math.Min(member.pathTileIds.Count - 1, pathIndex + 1);
            var next = RealtimeBattleTileQueryService.GetTile(tileMap, member.pathTileIds[nextIndex]);
            if (next == null || !next.walkable)
            {
                member.pathTileIds.Clear();
                MoveMemberToward(member, member.targetX, member.targetY, speed);
                return;
            }

            MoveMemberToward(member, next.centerX, next.centerY, speed);
            if (Distance(member.x, member.y, next.centerX, next.centerY) < 0.0045f)
            {
                member.x = next.centerX;
                member.y = next.centerY;
                member.currentTileId = next.tileId;
                if (next.subZoneId != null)
                {
                    member.currentSubZoneId = next.subZoneId;
                }
            }
        }

        private static void UpdateTeamTileState(RealtimeBattleTileMap tileMap, RealtimeTeamState team)
        {
            if (tileMap == null || team == null)
            {
                return;
            }

            var current = RealtimeBattleTileQueryService.FindNearestWalkableTile(tileMap, team.x, team.y);
            if (current != null)
            {
                team.currentTileId = current.tileId;
                if (!string.IsNullOrEmpty(current.poiId))
                {
                    team.currentZoneId = current.poiId;
                }

                if (!string.IsNullOrEmpty(current.subZoneId))
                {
                    team.currentSubZoneId = current.subZoneId;
                }
            }

            var target = RealtimeBattleTileQueryService.FindNearestWalkableTile(tileMap, team.targetX, team.targetY);
            if (target != null)
            {
                team.targetTileId = target.tileId;
            }
        }

    }
}

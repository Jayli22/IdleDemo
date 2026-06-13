using System;
using System.Collections.Generic;
using IdleDemo.Data;

namespace IdleDemo.Simulation
{
    internal static class RealtimeBattleSnapshotBuilder
    {
        public static RealtimeBattleSnapshot Create(float time, List<RealtimeTeamState> teams, List<RealtimeMemberState> members, RealtimeCircleState circle, List<RealtimeEventData> eventLog)
        {
            for (var i = 0; i < teams.Count; i++)
            {
                RealtimeTeamStateUtility.SyncTeamCounts(teams[i], members);
                if (teams[i].aliveCount <= 0 && teams[i].intent != RealtimeTeamIntent.Eliminated)
                {
                    teams[i].intent = RealtimeTeamIntent.Eliminated;
                }
            }

            var snapshot = new RealtimeBattleSnapshot
            {
                time = time,
                circle = CloneCircle(circle),
                aliveTeamCount = CountAliveTeams(teams),
                alivePlayerCount = CountAlivePlayers(teams)
            };

            foreach (var team in teams)
            {
                snapshot.teams.Add(CloneTeam(team));
            }

            foreach (var member in members)
            {
                snapshot.members.Add(CloneMember(member));
            }

            var start = Math.Max(0, eventLog.Count - 6);
            for (var i = start; i < eventLog.Count; i++)
            {
                snapshot.recentEvents.Add(eventLog[i]);
            }

            return snapshot;
        }

        public static RealtimeMemberState CloneMember(RealtimeMemberState member)
        {
            return new RealtimeMemberState
            {
                playerId = member.playerId,
                displayName = member.displayName,
                teamId = member.teamId,
                slotIndex = member.slotIndex,
                role = member.role,
                health = member.health,
                shield = member.shield,
                weaponType = member.weaponType,
                inventory = CloneInventory(member.inventory),
                shootingSkill = member.shootingSkill,
                awarenessSkill = member.awarenessSkill,
                brMastery = member.brMastery,
                movementSkill = member.movementSkill,
                rescueSkill = member.rescueSkill,
                weaponMastery = member.weaponMastery,
                personalResourceScore = member.personalResourceScore,
                x = member.x,
                y = member.y,
                targetX = member.targetX,
                targetY = member.targetY,
                suppression = member.suppression,
                sightRange = member.sightRange,
                hearingRange = member.hearingRange,
                noiseRadius = member.noiseRadius,
                coverScore = member.coverScore,
                currentSubZoneId = member.currentSubZoneId,
                currentTileId = member.currentTileId,
                targetTileId = member.targetTileId,
                pathTileIds = new List<int>(member.pathTileIds),
                groupId = member.groupId,
                localIntent = member.localIntent,
                combatState = member.combatState,
                knownEnemyTeamId = member.knownEnemyTeamId,
                lastGunfireTime = member.lastGunfireTime,
                nextTargetUpdateTime = member.nextTargetUpdateTime,
                knockedTime = member.knockedTime,
                eliminatedTime = member.eliminatedTime,
                knocked = member.knocked,
                alive = member.alive
            };
        }

        private static RealtimeTeamState CloneTeam(RealtimeTeamState source)
        {
            return new RealtimeTeamState
            {
                teamId = source.teamId,
                teamName = source.teamName,
                isPlayerTeam = source.isPlayerTeam,
                style = source.style,
                tactic = source.tactic,
                lootPreference = source.lootPreference,
                intent = source.intent,
                formationMode = source.formationMode,
                currentZoneId = source.currentZoneId,
                currentSubZoneId = source.currentSubZoneId,
                currentTileId = source.currentTileId,
                targetTileId = source.targetTileId,
                x = source.x,
                y = source.y,
                targetX = source.targetX,
                targetY = source.targetY,
                aliveCount = source.aliveCount,
                knockedCount = source.knockedCount,
                resourceScore = source.resourceScore,
                armorScore = source.armorScore,
                healingCount = source.healingCount,
                closeFirepower = source.closeFirepower,
                midFirepower = source.midFirepower,
                longFirepower = source.longFirepower,
                morale = source.morale,
                fatigue = source.fatigue,
                dangerLevel = source.dangerLevel,
                routeRisk = source.routeRisk,
                knownEnemyTeamId = source.knownEnemyTeamId,
                lastGunfireHeardTime = source.lastGunfireHeardTime,
                combatTargetTeamId = source.combatTargetTeamId,
                eliminatedTime = source.eliminatedTime,
                visibleToPlayer = true
            };
        }

        private static RealtimeInventoryState CloneInventory(RealtimeInventoryState source)
        {
            if (source == null)
            {
                return new RealtimeInventoryState();
            }

            return new RealtimeInventoryState
            {
                primaryWeapon = source.primaryWeapon,
                secondaryWeapon = source.secondaryWeapon,
                ammoScore = source.ammoScore,
                armorLevel = source.armorLevel,
                helmetLevel = source.helmetLevel,
                medkitCount = source.medkitCount,
                repairScore = source.repairScore,
                throwableScore = source.throwableScore,
                glooWallCount = source.glooWallCount
            };
        }

        private static RealtimeCircleState CloneCircle(RealtimeCircleState source)
        {
            return new RealtimeCircleState
            {
                circleIndex = source.circleIndex,
                centerX = source.centerX,
                centerY = source.centerY,
                radius = source.radius,
                nextCenterX = source.nextCenterX,
                nextCenterY = source.nextCenterY,
                nextRadius = source.nextRadius,
                phase = source.phase,
                timeToNext = source.timeToNext,
                damageLevel = source.damageLevel
            };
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

        private static int CountAlivePlayers(List<RealtimeTeamState> teams)
        {
            var count = 0;
            foreach (var team in teams)
            {
                count += Math.Max(0, team.aliveCount);
            }

            return count;
        }
    }
}

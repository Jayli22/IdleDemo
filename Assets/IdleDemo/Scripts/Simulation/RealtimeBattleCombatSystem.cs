using System;
using System.Collections.Generic;
using IdleDemo.Data;
using static IdleDemo.Simulation.RealtimeBattleMathUtility;

namespace IdleDemo.Simulation
{
    internal static class RealtimeBattleCombatSystem
    {
        private const float MemberContactDistance = 0.024f;
        private const float MemberFightDistance = 0.018f;

        private sealed class MemberEncounter
        {
            public RealtimeMemberState aMember;
            public RealtimeMemberState bMember;
            public float distance;
            public bool aCanFire;
            public bool bCanFire;
            public float aRangePower;
            public float bRangePower;
            public float midpointX;
            public float midpointY;
            public int aSupportCount;
            public int bSupportCount;
            public RealtimeBattleTerrainContext terrainContext;
        }

        public static void UpdateCombat(
            List<RealtimeTeamState> teams,
            List<RealtimeMemberState> members,
            List<BermudaZoneData> zones,
            RealtimeBattleTileMap tileMap,
            RealtimeCircleState circle,
            RealtimeBattleResult result,
            Random random,
            float time,
            float tickSeconds,
            Dictionary<int, RealtimeEncounterState> encounters)
        {
            for (var i = 0; i < teams.Count; i++)
            {
                var a = teams[i];
                if (a.aliveCount <= 0)
                {
                    continue;
                }

                for (var j = i + 1; j < teams.Count; j++)
                {
                    var b = teams[j];
                    if (b.aliveCount <= 0)
                    {
                        continue;
                    }

                    var encounter = FindMemberEncounter(a, b, members, tileMap);
                    if (encounter == null)
                    {
                        continue;
                    }

                    var state = RealtimeEncounterStateSystem.GetState(encounters, a.teamId, b.teamId, time);
                    RealtimeEncounterStateSystem.Touch(state, time);
                    var poiContest = IsPoiContest(a, b);
                    var shouldFight = ShouldEngageEncounter(a, b, encounter, circle)
                                      || a.intent == RealtimeTeamIntent.HoldChoke
                                      || b.intent == RealtimeTeamIntent.HoldChoke
                                      || a.intent == RealtimeTeamIntent.Fight
                                      || b.intent == RealtimeTeamIntent.Fight;
                    if (!shouldFight)
                    {
                        MarkEncounterPressure(a, b, encounter, state, zones, result, time);
                        continue;
                    }

                    var fightChance = (encounter.aCanFire && encounter.bCanFire ? 0.32d : 0.18d) * tickSeconds;
                    if (encounter.terrainContext != null)
                    {
                        fightChance *= Math.Max(0.55d, Math.Min(1.35d, encounter.terrainContext.exposureModifier));
                        fightChance *= Math.Max(0.70d, Math.Min(1.18d, encounter.terrainContext.soundModifier));
                    }
                    if (a.intent == RealtimeTeamIntent.HoldChoke || b.intent == RealtimeTeamIntent.HoldChoke) fightChance += 0.035d;
                    if (a.style == RealtimeTeamStyle.AggressiveRush || b.style == RealtimeTeamStyle.AggressiveRush) fightChance += 0.020d;
                    if (poiContest) fightChance += 0.060d;
                    fightChance *= TacticalFightModifier(a, circle, poiContest);
                    fightChance *= TacticalFightModifier(b, circle, poiContest);
                    fightChance *= RealtimeEncounterStateSystem.CommitModifier(state, time);
                    if (random.NextDouble() > fightChance)
                    {
                        MarkEncounterPressure(a, b, encounter, state, zones, result, time);
                        RealtimeDisengageDecisionSystem.TrySetDisengageTarget(a, b, circle, random, poiContest, time);
                        RealtimeDisengageDecisionSystem.TrySetDisengageTarget(b, a, circle, random, poiContest, time);
                        continue;
                    }

                    RealtimeEncounterStateSystem.MarkProbeFire(state);
                    a.intent = RealtimeTeamIntent.Fight;
                    b.intent = RealtimeTeamIntent.Fight;
                    a.formationMode = RealtimeFormationMode.CombatLine;
                    b.formationMode = RealtimeFormationMode.CombatLine;
                    a.combatTargetTeamId = b.teamId;
                    b.combatTargetTeamId = a.teamId;
                    var zone = FindNearestZone(zones, encounter.midpointX, encounter.midpointY);
                    ResolveCombat(a, b, members, encounter, zone, circle, result, random, time);
                }
            }
        }

        private static void MarkEncounterPressure(RealtimeTeamState a, RealtimeTeamState b, MemberEncounter encounter, RealtimeEncounterState state, List<BermudaZoneData> zones, RealtimeBattleResult result, float time)
        {
            if (!RealtimeEncounterStateSystem.MarkPressure(a, b, encounter.aMember, encounter.bMember, state, time))
            {
                return;
            }

            var zone = FindNearestZone(zones, encounter.midpointX, encounter.midpointY);
            var reason = encounter.terrainContext == null ? "掩体和枪线" : encounter.terrainContext.reason;
            RealtimeBattleEventLog.Add(result, time, RealtimeEventType.Fight, a.teamId, b.teamId, zone.zoneId, a.isPlayerTeam || b.isPlayerTeam ? 3 : 1,
                RealtimeBattleEventLog.TimeLabel(time) + " " + a.teamName + " 与 " + b.teamName + " 在 " + zone.displayName + " 互相发现，受" + reason + "影响先找位置压枪线。");
        }

        private static bool ShouldEngageEncounter(RealtimeTeamState a, RealtimeTeamState b, MemberEncounter encounter, RealtimeCircleState circle)
        {
            if (encounter == null || !(encounter.aCanFire || encounter.bCanFire))
            {
                return false;
            }

            var sameZone = a.currentZoneId == b.currentZoneId;
            var aOutside = Distance(a.x, a.y, circle.centerX, circle.centerY) > circle.radius;
            var bOutside = Distance(b.x, b.y, circle.centerX, circle.centerY) > circle.radius;
            var circlePressure = aOutside || bOutside
                                                || RealtimeCirclePressureUtility.ShouldPrioritizeCircle(a, circle)
                                                || RealtimeCirclePressureUtility.ShouldPrioritizeCircle(b, circle);
            var objectivePressure = a.intent == RealtimeTeamIntent.ChaseAirdrop
                                    || b.intent == RealtimeTeamIntent.ChaseAirdrop
                                    || a.intent == RealtimeTeamIntent.HoldChoke
                                    || b.intent == RealtimeTeamIntent.HoldChoke;

            return IsPoiContest(a, b)
                   || objectivePressure
                   || circlePressure
                   || sameZone && encounter.distance <= MemberContactDistance * 1.35f
                   || encounter.distance <= MemberFightDistance * 1.70f;
        }

        private static bool IsPoiContest(RealtimeTeamState a, RealtimeTeamState b)
        {
            if (a.currentZoneId != b.currentZoneId)
            {
                return false;
            }

            return a.intent == RealtimeTeamIntent.Drop
                   || b.intent == RealtimeTeamIntent.Drop
                   || a.intent == RealtimeTeamIntent.Loot
                   || b.intent == RealtimeTeamIntent.Loot;
        }

        private static double TacticalFightModifier(RealtimeTeamState team, RealtimeCircleState circle, bool poiContest)
        {
            var modifier = 1.0d;
            var profile = RealtimeTacticProfiles.ForTeam(team);
            var outside = Distance(team.x, team.y, circle.centerX, circle.centerY) > circle.radius;
            if (team.aliveCount <= 2)
            {
                modifier *= 0.62d;
            }

            if (team.resourceScore < profile.desiredResourceScore - 18f && !poiContest)
            {
                modifier *= 0.55d;
            }

            if (team.intent == RealtimeTeamIntent.Loot && !poiContest)
            {
                modifier *= 0.70d;
            }

            if (outside && team.intent != RealtimeTeamIntent.HoldChoke)
            {
                modifier *= 0.38d;
            }

            if (team.intent == RealtimeTeamIntent.HoldChoke || team.intent == RealtimeTeamIntent.ChaseAirdrop || circle.circleIndex >= 4)
            {
                modifier *= 1.18d;
            }

            modifier *= poiContest ? profile.poiFightMultiplier : profile.fightChanceMultiplier;
            return modifier;
        }

        private static MemberEncounter FindMemberEncounter(RealtimeTeamState a, RealtimeTeamState b, List<RealtimeMemberState> members, RealtimeBattleTileMap tileMap)
        {
            MemberEncounter best = null;
            var bestDistance = float.MaxValue;
            for (var i = 0; i < members.Count; i++)
            {
                var aMember = members[i];
                if (aMember.teamId != a.teamId || !RealtimeMemberLifeStateSystem.IsCombatReady(aMember))
                {
                    continue;
                }

                for (var j = 0; j < members.Count; j++)
                {
                    var bMember = members[j];
                    if (bMember.teamId != b.teamId || !RealtimeMemberLifeStateSystem.IsCombatReady(bMember))
                    {
                        continue;
                    }

                    var distance = Distance(aMember.x, aMember.y, bMember.x, bMember.y);
                    var aProfile = RealtimeCombatPowerSystem.GetWeaponRangeProfile(aMember.weaponType);
                    var bProfile = RealtimeCombatPowerSystem.GetWeaponRangeProfile(bMember.weaponType);
                    var spottingRange = Math.Max(MemberContactDistance, Math.Max(aProfile.spottingRange, bProfile.spottingRange));
                    var perceived = aMember.knownEnemyTeamId == b.teamId
                                    || bMember.knownEnemyTeamId == a.teamId
                                    || (aMember.currentSubZoneId == bMember.currentSubZoneId && !string.IsNullOrEmpty(aMember.currentSubZoneId));
                    if (!perceived && distance > Math.Min(aMember.sightRange, bMember.sightRange))
                    {
                        continue;
                    }

                    if (distance > spottingRange || distance >= bestDistance)
                    {
                        continue;
                    }

                    bestDistance = distance;
                    var terrain = RealtimeBattleTerrainContextService.Build(tileMap, aMember, bMember);
                    best = new MemberEncounter
                    {
                        aMember = aMember,
                        bMember = bMember,
                        distance = distance,
                        aCanFire = distance <= aProfile.effectiveRange * (terrain == null ? 1f : terrain.sightModifier),
                        bCanFire = distance <= bProfile.effectiveRange * (terrain == null ? 1f : Math.Max(0.65f, 2f - terrain.sightModifier)),
                        aRangePower = RealtimeCombatPowerSystem.CalculateWeaponRangePower(aProfile, distance) * (terrain == null ? 1f : terrain.sightModifier),
                        bRangePower = RealtimeCombatPowerSystem.CalculateWeaponRangePower(bProfile, distance),
                        midpointX = (aMember.x + bMember.x) * 0.5f,
                        midpointY = (aMember.y + bMember.y) * 0.5f,
                        aSupportCount = RealtimeMemberLifeStateSystem.CountSupportingMembers(a, members, aMember),
                        bSupportCount = RealtimeMemberLifeStateSystem.CountSupportingMembers(b, members, bMember),
                        terrainContext = terrain
                    };
                }
            }

            return best;
        }

        private static void ResolveCombat(RealtimeTeamState a, RealtimeTeamState b, List<RealtimeMemberState> members, MemberEncounter encounter, BermudaZoneData zone, RealtimeCircleState circle, RealtimeBattleResult result, Random random, float time)
        {
            var aPower = RealtimeCombatPowerSystem.CalculateTeamPower(a, zone, circle, random) + RealtimeCombatPowerSystem.CalculateMemberPower(encounter.aMember, encounter.distance, encounter.aRangePower, encounter.aCanFire) + encounter.aSupportCount * 5f;
            var bPower = RealtimeCombatPowerSystem.CalculateTeamPower(b, zone, circle, random) + RealtimeCombatPowerSystem.CalculateMemberPower(encounter.bMember, encounter.distance, encounter.bRangePower, encounter.bCanFire) + encounter.bSupportCount * 5f;
            if (encounter.terrainContext != null)
            {
                aPower *= Math.Max(0.72f, Math.Min(1.28f, encounter.terrainContext.elevationModifier));
                bPower *= Math.Max(0.74f, Math.Min(1.18f, encounter.terrainContext.coverModifier + (2f - encounter.terrainContext.exposureModifier) * 0.16f));
            }

            var delta = aPower - bPower;
            encounter.aMember.suppression = Math.Min(100f, encounter.aMember.suppression + Math.Max(4f, bPower * 0.04f));
            encounter.bMember.suppression = Math.Min(100f, encounter.bMember.suppression + Math.Max(4f, aPower * 0.04f));
            RealtimeCombatPowerSystem.MarkGunfire(encounter.aMember, time);
            RealtimeCombatPowerSystem.MarkGunfire(encounter.bMember, time);

            if (Math.Abs(delta) < 12f && random.NextDouble() > 0.28d)
            {
                encounter.aMember.combatState = RealtimeCombatState.Suppression;
                encounter.bMember.combatState = RealtimeCombatState.Suppression;
                var terrainReason = encounter.terrainContext == null ? "掩体和枪线" : encounter.terrainContext.reason;
                RealtimeBattleEventLog.Add(result, time, RealtimeEventType.Fight, a.teamId, b.teamId, zone.zoneId, 1,
                    RealtimeBattleEventLog.TimeLabel(time) + " " + a.teamName + " 的 " + encounter.aMember.displayName + " 与 " + b.teamName + " 的 " + encounter.bMember.displayName + " 在 " + zone.displayName + " 接触，双方被" + terrainReason + "拖入拉扯。");
                return;
            }

            var winner = delta >= 0f ? a : b;
            var loser = delta >= 0f ? b : a;
            var winnerMember = delta >= 0f ? encounter.aMember : encounter.bMember;
            var loserMember = delta >= 0f ? encounter.bMember : encounter.aMember;
            winnerMember.combatState = RealtimeCombatState.ProbeFire;
            loserMember.combatState = RealtimeCombatState.Suppression;
            if (RealtimeMemberLifeStateSystem.TryConfirmKnockedMember(winner, loser, members, result, random, time, zone, circle, encounter.distance))
            {
                return;
            }

            var winningRangePower = delta >= 0f ? encounter.aRangePower : encounter.bRangePower;
            var damage = 16f + Math.Abs(delta) * 0.42f + Math.Max(0f, winningRangePower) * 0.55f + RandomRange(random, 0f, 10f);
            damage += winnerMember.inventory.throwableScore * 0.035f + winnerMember.inventory.ammoScore * 0.020f;
            damage -= loserMember.inventory.armorLevel * 2.2f + loserMember.inventory.helmetLevel * 1.1f;
            if (encounter.terrainContext != null)
            {
                damage *= Math.Max(0.62f, Math.Min(1.30f, encounter.terrainContext.exposureModifier * encounter.terrainContext.coverModifier));
            }

            var knocked = RealtimeMemberLifeStateSystem.ApplyDamage(loser, members, loserMember, damage, time);
            if (knocked)
            {
                loserMember.combatState = RealtimeCombatState.Knocked;
                winnerMember.combatState = RealtimeCombatState.Confirm;
            }

            winner.resourceScore = ClampScore(winner.resourceScore + 4f);
            winner.morale = ClampScore(winner.morale + 2f);

            var resultReason = encounter.terrainContext == null ? string.Empty : "（" + encounter.terrainContext.reason + "）";
            RealtimeBattleEventLog.Add(result, time, knocked ? RealtimeEventType.Knock : RealtimeEventType.Fight, winner.teamId, loser.teamId, zone.zoneId, winner.isPlayerTeam || loser.isPlayerTeam ? 4 : 2,
                RealtimeBattleEventLog.TimeLabel(time) + " " + winner.teamName + " 的 " + winnerMember.displayName + " 在 " + zone.displayName + " 命中 " + loser.teamName + " 的 " + loserMember.displayName + resultReason + (knocked ? "，形成倒地。" : "，双方继续拉扯。"));

            if (loser.aliveCount > 0 && loser.knockedCount > 0)
            {
                RealtimeDisengageDecisionSystem.SetPostKnockPlan(loser, circle, random, time);
            }
        }

    }
}

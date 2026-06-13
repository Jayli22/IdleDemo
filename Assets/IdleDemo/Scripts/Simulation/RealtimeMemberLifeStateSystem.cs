using System;
using System.Collections.Generic;
using IdleDemo.Data;

namespace IdleDemo.Simulation
{
    internal static class RealtimeMemberLifeStateSystem
    {
        private const float TickSeconds = 0.25f;
        private const float MemberFightDistance = 0.018f;
        private const float MemberSupportRadius = 0.048f;
        private const float KnockedFinishDelay = 2.5f;
        private const float KnockedBleedOutTime = 32f;

        public static bool IsCombatReady(RealtimeMemberState member)
        {
            return member != null && member.alive && !member.knocked;
        }

        public static int CountSupportingMembers(RealtimeTeamState team, List<RealtimeMemberState> members, RealtimeMemberState focal)
        {
            var count = 0;
            for (var i = 0; i < members.Count; i++)
            {
                var member = members[i];
                if (member.teamId != team.teamId || !IsCombatReady(member) || member == focal)
                {
                    continue;
                }

                if (Distance(member.x, member.y, focal.x, focal.y) <= MemberSupportRadius)
                {
                    count++;
                }
            }

            return count;
        }

        public static bool ApplyDamage(RealtimeTeamState team, List<RealtimeMemberState> members, RealtimeMemberState member, float damage, float time)
        {
            if (member == null || !member.alive || member.knocked)
            {
                return false;
            }

            var shieldDamage = Math.Min(member.shield, (int)(damage * 0.55f));
            member.shield -= shieldDamage;
            var healthDamage = Math.Max(1, (int)(damage - shieldDamage));
            member.health -= healthDamage;
            member.suppression = Math.Min(100f, member.suppression + damage * 0.35f);
            member.combatState = RealtimeCombatState.Suppression;

            if (member.health > 0)
            {
                RealtimeTeamStateUtility.SyncTeamCounts(team, members);
                return false;
            }

            KnockMember(team, members, member, time);
            return true;
        }

        public static bool TryConfirmKnockedMember(RealtimeTeamState winner, RealtimeTeamState loser, List<RealtimeMemberState> members, RealtimeBattleResult result, Random random, float time, BermudaZoneData zone, RealtimeCircleState circle, float encounterDistance)
        {
            var knocked = FindKnockedMember(loser, members);
            if (knocked == null)
            {
                return false;
            }

            var downDuration = knocked.knockedTime < 0f ? 0f : time - knocked.knockedTime;
            if (downDuration < KnockedFinishDelay)
            {
                return false;
            }

            var chance = 0.16d + Math.Min(0.34d, downDuration * 0.018d);
            if (encounterDistance <= MemberFightDistance * 0.75f)
            {
                chance += 0.28d;
            }

            if (winner.style == RealtimeTeamStyle.AggressiveRush || winner.intent == RealtimeTeamIntent.Fight)
            {
                chance += 0.12d;
            }

            var defenderCanRescue = loser.healingCount > 0 && loser.aliveCount - loser.knockedCount >= 1;
            if (defenderCanRescue && time < 735f)
            {
                chance *= 0.52d;
            }

            if (loser.intent == RealtimeTeamIntent.Retreat || loser.intent == RealtimeTeamIntent.Heal)
            {
                chance *= 0.72d;
            }

            if (RealtimeCirclePressureUtility.ShouldPrioritizeCircle(winner, circle))
            {
                chance *= 0.78d;
            }

            if (random.NextDouble() > chance * TickSeconds)
            {
                return false;
            }

            FinishMember(loser, members, knocked, time);
            knocked.combatState = RealtimeCombatState.Confirm;
            RealtimeBattleEventLog.Add(result, time, RealtimeEventType.Elimination, winner.teamId, loser.teamId, zone.zoneId, winner.isPlayerTeam || loser.isPlayerTeam ? 5 : 3,
                RealtimeBattleEventLog.TimeLabel(time) + " " + winner.teamName + " 在 " + zone.displayName + " 确认淘汰 " + loser.teamName + " 的 " + knocked.displayName + "。");

            if (loser.aliveCount <= 0)
            {
                loser.intent = RealtimeTeamIntent.Eliminated;
                loser.eliminatedTime = time;
                RealtimeBattleEventLog.Add(result, time, RealtimeEventType.Elimination, winner.teamId, loser.teamId, zone.zoneId, winner.isPlayerTeam || loser.isPlayerTeam ? 5 : 3,
                    RealtimeBattleEventLog.TimeLabel(time) + " " + loser.teamName + " 被 " + winner.teamName + " 清队。");
            }

            return true;
        }

        public static void UpdateKnockedLifecycle(List<RealtimeTeamState> teams, List<RealtimeMemberState> members, List<BermudaZoneData> zones, RealtimeBattleResult result, Random random, float time)
        {
            for (var i = 0; i < teams.Count; i++)
            {
                var team = teams[i];
                if (team.aliveCount <= 0 || team.knockedCount <= 0)
                {
                    continue;
                }

                for (var j = 0; j < members.Count; j++)
                {
                    var knocked = members[j];
                    if (knocked.teamId != team.teamId || !knocked.alive || !knocked.knocked)
                    {
                        continue;
                    }

                    var downDuration = knocked.knockedTime < 0f ? 0f : time - knocked.knockedTime;
                    var zone = FindNearestZone(zones, knocked.x, knocked.y);
                    if (downDuration >= KnockedBleedOutTime)
                    {
                        FinishMember(team, members, knocked, time);
                        RealtimeBattleEventLog.Add(result, time, RealtimeEventType.Elimination, -1, team.teamId, zone.zoneId, team.isPlayerTeam ? 5 : 2,
                            RealtimeBattleEventLog.TimeLabel(time) + " " + team.teamName + " 的 " + knocked.displayName + " 倒地过久未被救起，被淘汰。");
                        MarkTeamEliminatedIfNeeded(team, result, time, zone.zoneId, -1);
                        continue;
                    }

                    if (downDuration < KnockedFinishDelay)
                    {
                        continue;
                    }

                    RealtimeTeamState threatTeam = null;
                    RealtimeMemberState threat = null;
                    var threatDistance = float.MaxValue;
                    for (var k = 0; k < members.Count; k++)
                    {
                        var enemy = members[k];
                        if (enemy.teamId == team.teamId || !IsCombatReady(enemy))
                        {
                            continue;
                        }

                        var profile = RealtimeCombatPowerSystem.GetWeaponRangeProfile(enemy.weaponType);
                        var distance = Distance(enemy.x, enemy.y, knocked.x, knocked.y);
                        if (distance > profile.effectiveRange || distance >= threatDistance)
                        {
                            continue;
                        }

                        threat = enemy;
                        threatTeam = teams.Find(t => t.teamId == enemy.teamId);
                        threatDistance = distance;
                    }

                    if (threat == null || threatTeam == null)
                    {
                        continue;
                    }

                    var finishChance = 0.34d + Math.Min(0.32d, downDuration * 0.020d);
                    finishChance += threat.shootingSkill * 0.002d + threat.weaponMastery * 0.0015d;
                    if (threatTeam.style == RealtimeTeamStyle.AggressiveRush) finishChance += 0.12d;
                    if (random.NextDouble() > finishChance * TickSeconds)
                    {
                        continue;
                    }

                    FinishMember(team, members, knocked, time);
                    threatTeam.resourceScore = ClampScore(threatTeam.resourceScore + 6f);
                    RealtimeBattleEventLog.Add(result, time, RealtimeEventType.Elimination, threatTeam.teamId, team.teamId, zone.zoneId, threatTeam.isPlayerTeam || team.isPlayerTeam ? 5 : 3,
                        RealtimeBattleEventLog.TimeLabel(time) + " " + threatTeam.teamName + " 的 " + threat.displayName + " 用 " + threat.weaponType + " 补掉 " + team.teamName + " 的 " + knocked.displayName + "。");
                    MarkTeamEliminatedIfNeeded(team, result, time, zone.zoneId, threatTeam.teamId);
                }
            }
        }

        public static void UpdateRecovery(List<RealtimeTeamState> teams, List<RealtimeMemberState> members, RealtimeBattleResult result, float time)
        {
            if (time % 7f >= TickSeconds)
            {
                return;
            }

            foreach (var team in teams)
            {
                if (team.aliveCount <= 0 || team.knockedCount <= 0 || team.healingCount <= 0)
                {
                    continue;
                }

                var revived = FindKnockedMember(team, members);
                if (revived == null)
                {
                    RealtimeTeamStateUtility.SyncTeamCounts(team, members);
                    continue;
                }

                var downDuration = revived.knockedTime < 0f ? 0f : time - revived.knockedTime;
                if (downDuration < 4f)
                {
                    continue;
                }

                var supportNearby = CountSupportingMembers(team, members, revived) > 0;
                if (!supportNearby && team.aliveCount > 1)
                {
                    continue;
                }

                if (HasEnemyThreatOnMember(team, members, revived))
                {
                    continue;
                }

                var rescueChance = 0.28d + BestRescueSkill(team, members, revived) * 0.006d + revived.inventory.glooWallCount * 0.035d;
                if (new Random((int)(time * 10f) + team.teamId * 31 + revived.slotIndex).NextDouble() > rescueChance)
                {
                    continue;
                }

                revived.knocked = false;
                revived.knockedTime = -1f;
                revived.health = 42;
                revived.shield = Math.Max(revived.shield, 12);
                revived.suppression = Math.Max(0f, revived.suppression - 30f);
                revived.combatState = RealtimeCombatState.Rescue;
                revived.localIntent = RealtimeMemberIntent.Heal;
                team.healingCount--;
                RealtimeTeamStateUtility.SyncTeamCounts(team, members);

                RealtimeBattleEventLog.Add(result, time, RealtimeEventType.Rescue, team.teamId, -1, team.currentZoneId, team.isPlayerTeam ? 4 : 1,
                    RealtimeBattleEventLog.TimeLabel(time) + " " + team.teamName + " 完成救援，" + revived.displayName + " 回到战斗。");
            }
        }

        public static void UpdateZoneDamage(List<RealtimeTeamState> teams, List<RealtimeMemberState> members, RealtimeCircleState circle, RealtimeBattleResult result, float time)
        {
            if (circle.damageLevel <= 0)
            {
                return;
            }

            foreach (var team in teams)
            {
                if (team.aliveCount <= 0)
                {
                    continue;
                }

                var damaged = 0;
                var knocked = 0;
                var eliminated = 0;
                for (var i = 0; i < members.Count; i++)
                {
                    var member = members[i];
                    if (member.teamId != team.teamId || !member.alive || Distance(member.x, member.y, circle.centerX, circle.centerY) <= circle.radius)
                    {
                        continue;
                    }

                    damaged++;
                    team.fatigue += (circle.damageLevel + 1) * 0.05f;

                    if (!member.knocked && member.health < 34 && team.healingCount > 0 && time % 10f < TickSeconds)
                    {
                        team.healingCount--;
                        member.health = Math.Min(100, member.health + 38);
                    }

                    var damage = ZoneDamagePerTick(circle, member.knocked);
                    member.health -= damage;
                    member.suppression = Math.Min(100f, member.suppression + damage * 0.8f);

                    if (member.health > 0)
                    {
                        continue;
                    }

                    if (!member.knocked && circle.damageLevel < 4)
                    {
                        KnockMember(team, members, member, time);
                        knocked++;
                    }
                    else
                    {
                        FinishMember(team, members, member, time);
                        eliminated++;
                    }
                }

                if (damaged <= 0)
                {
                    continue;
                }

                if (team.intent != RealtimeTeamIntent.Eliminated)
                {
                    team.intent = RealtimeTeamIntent.Rotate;
                    team.formationMode = RealtimeFormationMode.TravelColumn;
                    RealtimeBattleCircleTargeting.EnsureTeamTargetInsideCircle(team, circle, 0.72f);
                }

                RealtimeTeamStateUtility.SyncTeamCounts(team, members);
                if (time % 12f < TickSeconds)
                {
                    RealtimeBattleEventLog.Add(result, time, RealtimeEventType.ZoneDamage, team.teamId, -1, team.currentZoneId, team.isPlayerTeam ? 4 : 1,
                        RealtimeBattleEventLog.TimeLabel(time) + " " + team.teamName + " 有 " + damaged + " 名队员处在安全区外，持续损失 HP。");
                }

                if (knocked > 0)
                {
                    RealtimeBattleEventLog.Add(result, time, RealtimeEventType.ZoneDamage, team.teamId, -1, team.currentZoneId, team.isPlayerTeam ? 5 : 2,
                        RealtimeBattleEventLog.TimeLabel(time) + " " + team.teamName + " 因圈外伤害倒地 " + knocked + " 人。");
                }

                if (eliminated > 0)
                {
                    RealtimeBattleEventLog.Add(result, time, RealtimeEventType.Elimination, -1, team.teamId, team.currentZoneId, team.isPlayerTeam ? 5 : 2,
                        RealtimeBattleEventLog.TimeLabel(time) + " " + team.teamName + " 因圈外持续伤害被淘汰 " + eliminated + " 人。");
                }

                if (team.aliveCount <= 0)
                {
                    team.intent = RealtimeTeamIntent.Eliminated;
                    team.eliminatedTime = time;
                    RealtimeBattleEventLog.Add(result, time, RealtimeEventType.Elimination, -1, team.teamId, team.currentZoneId, team.isPlayerTeam ? 5 : 3,
                        RealtimeBattleEventLog.TimeLabel(time) + " " + team.teamName + " 因毒圈压力被淘汰。");
                }
            }
        }

        public static void EliminateMemberByPressure(RealtimeTeamState team, List<RealtimeMemberState> members, float time)
        {
            var target = FindKnockedMember(team, members);
            if (target == null)
            {
                for (var i = 0; i < members.Count; i++)
                {
                    if (members[i].teamId == team.teamId && members[i].alive)
                    {
                        target = members[i];
                        break;
                    }
                }
            }

            FinishMember(team, members, target, time);
        }

        public static RealtimeMemberState FindKnockedMember(RealtimeTeamState team, List<RealtimeMemberState> members)
        {
            for (var i = 0; i < members.Count; i++)
            {
                var member = members[i];
                if (member.teamId == team.teamId && member.alive && member.knocked)
                {
                    return member;
                }
            }

            return null;
        }

        public static void FinishMember(RealtimeTeamState team, List<RealtimeMemberState> members, RealtimeMemberState member, float time)
        {
            if (member == null || !member.alive)
            {
                return;
            }

            member.alive = false;
            member.knocked = false;
            member.health = 0;
            member.shield = 0;
            member.eliminatedTime = time;
            member.combatState = RealtimeCombatState.Reset;
            member.localIntent = RealtimeMemberIntent.Eliminated;
            member.targetX = member.x;
            member.targetY = member.y;
            RealtimeTeamStateUtility.SyncTeamCounts(team, members);
        }

        private static void KnockMember(RealtimeTeamState team, List<RealtimeMemberState> members, RealtimeMemberState member, float time)
        {
            member.health = 1;
            member.knocked = true;
            member.combatState = RealtimeCombatState.Knocked;
            member.localIntent = RealtimeMemberIntent.Heal;
            member.knockedTime = time;
            member.targetX = member.x;
            member.targetY = member.y;
            RealtimeTeamStateUtility.SyncTeamCounts(team, members);
        }

        private static void MarkTeamEliminatedIfNeeded(RealtimeTeamState team, RealtimeBattleResult result, float time, string zoneId, int killerTeamId)
        {
            if (team.aliveCount > 0 || team.eliminatedTime >= 0f)
            {
                return;
            }

            team.intent = RealtimeTeamIntent.Eliminated;
            team.eliminatedTime = time;
            RealtimeBattleEventLog.Add(result, time, RealtimeEventType.Elimination, killerTeamId, team.teamId, zoneId, team.isPlayerTeam ? 5 : 3,
                RealtimeBattleEventLog.TimeLabel(time) + " " + team.teamName + " 全员淘汰。");
        }

        private static bool HasEnemyThreatOnMember(RealtimeTeamState team, List<RealtimeMemberState> members, RealtimeMemberState target)
        {
            for (var i = 0; i < members.Count; i++)
            {
                var enemy = members[i];
                if (enemy.teamId == team.teamId || !IsCombatReady(enemy))
                {
                    continue;
                }

                var profile = RealtimeCombatPowerSystem.GetWeaponRangeProfile(enemy.weaponType);
                if (Distance(enemy.x, enemy.y, target.x, target.y) <= profile.effectiveRange)
                {
                    return true;
                }
            }

            return false;
        }

        private static float BestRescueSkill(RealtimeTeamState team, List<RealtimeMemberState> members, RealtimeMemberState target)
        {
            var best = target.rescueSkill * 0.4f;
            for (var i = 0; i < members.Count; i++)
            {
                var member = members[i];
                if (member.teamId != team.teamId || member == target || !member.alive || member.knocked)
                {
                    continue;
                }

                if (Distance(member.x, member.y, target.x, target.y) <= MemberSupportRadius)
                {
                    best = Math.Max(best, member.rescueSkill);
                }
            }

            return best;
        }

        private static int ZoneDamagePerTick(RealtimeCircleState circle, bool knocked)
        {
            var perSecond = 1.4f + circle.damageLevel * 1.25f;
            if (circle.circleIndex >= 5)
            {
                perSecond += 2.0f;
            }

            if (knocked)
            {
                perSecond *= 1.65f;
            }

            return Math.Max(1, (int)Math.Ceiling(perSecond * TickSeconds));
        }

        private static BermudaZoneData FindNearestZone(List<BermudaZoneData> zones, float x, float y)
        {
            var best = zones[0];
            var bestDistance = Distance(x, y, best.x, best.y);
            foreach (var zone in zones)
            {
                var distance = Distance(x, y, zone.x, zone.y);
                if (distance < bestDistance)
                {
                    best = zone;
                    bestDistance = distance;
                }
            }

            return best;
        }

        private static float Distance(float ax, float ay, float bx, float by)
        {
            var dx = ax - bx;
            var dy = ay - by;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        private static float ClampScore(float value)
        {
            if (value < 0f) return 0f;
            if (value > 100f) return 100f;
            return value;
        }
    }
}

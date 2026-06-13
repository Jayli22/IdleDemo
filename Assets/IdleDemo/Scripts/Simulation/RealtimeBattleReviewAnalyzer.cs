using System;
using System.Collections.Generic;
using IdleDemo.Data;

namespace IdleDemo.Simulation
{
    public sealed class RealtimeBattleReviewMetrics
    {
        public bool hasMemberSpread;
        public bool hasRetreatOrRescue;
        public bool hasPartialSquadSurvival;
        public bool hasSustainedCombatPressure;
        public bool hasFormationCoverage;
        public bool hasRoleIntentDiversity;
        public bool damagingCircleTargetsStayInside = true;
        public int aliveTeamsAtTwoMinutes;
        public int combatPressureSnapshotCount;
        public int distinctFormationCount;
        public int playerLootSnapshotCount;
        public int playerFightSnapshotCount;
        public int playerThirdPartySnapshotCount;
        public int playerHoldChokeSnapshotCount;
        public int playerRetreatSnapshotCount;
        public int playerAliveSnapshotCount;
        public int playerAliveTotal;
        public float maxMemberSpread;
        public float playerFirstFightTime = -1f;
        public string playerDropZoneId = string.Empty;
        public string firstOutsideTargetFailure = string.Empty;
    }

    public static class RealtimeBattleReviewAnalyzer
    {
        public static RealtimeBattleReviewMetrics Analyze(RealtimeBattleResult result)
        {
            var metrics = new RealtimeBattleReviewMetrics();
            if (result == null || result.snapshots == null)
            {
                return metrics;
            }

            var formations = new HashSet<RealtimeFormationMode>();
            for (var i = 0; i < result.snapshots.Count; i++)
            {
                var snapshot = result.snapshots[i];
                if (metrics.aliveTeamsAtTwoMinutes <= 0 && snapshot.time >= 120f)
                {
                    metrics.aliveTeamsAtTwoMinutes = snapshot.aliveTeamCount;
                }

                UpdateSpreadMetrics(snapshot, metrics);
                UpdateRetreatMetrics(snapshot, metrics);
                UpdateCombatPacingMetrics(snapshot, metrics);
                UpdateFormationAndIntentMetrics(snapshot, metrics, formations);
                UpdateCircleTargetMetrics(snapshot, metrics);
                UpdatePlayerTacticMetrics(snapshot, metrics);
            }

            metrics.distinctFormationCount = formations.Count;
            metrics.hasFormationCoverage = formations.Count >= 4;
            return metrics;
        }

        private static void UpdateSpreadMetrics(RealtimeBattleSnapshot snapshot, RealtimeBattleReviewMetrics metrics)
        {
            if (snapshot.time < 25f || snapshot.time > 240f)
            {
                return;
            }

            for (var i = 0; i < snapshot.teams.Count; i++)
            {
                var team = snapshot.teams[i];
                if (team.aliveCount < 3)
                {
                    continue;
                }

                var members = FindAliveMembers(snapshot.members, team.teamId);
                var spread = MaxDistance(members);
                metrics.maxMemberSpread = Math.Max(metrics.maxMemberSpread, spread);
                if (spread >= 0.045f || CountSubZones(members) >= 2)
                {
                    metrics.hasMemberSpread = true;
                }
            }
        }

        private static void UpdateRetreatMetrics(RealtimeBattleSnapshot snapshot, RealtimeBattleReviewMetrics metrics)
        {
            if (snapshot.time > 850f)
            {
                return;
            }

            for (var i = 0; i < snapshot.teams.Count; i++)
            {
                var team = snapshot.teams[i];
                if (team.intent == RealtimeTeamIntent.Retreat || team.intent == RealtimeTeamIntent.Heal)
                {
                    metrics.hasRetreatOrRescue = true;
                    return;
                }
            }

            for (var i = 0; i < snapshot.members.Count; i++)
            {
                var member = snapshot.members[i];
                if (member.localIntent == RealtimeMemberIntent.Retreat
                    || member.localIntent == RealtimeMemberIntent.Rescue
                    || member.combatState == RealtimeCombatState.Rescue
                    || member.combatState == RealtimeCombatState.Disengage)
                {
                    metrics.hasRetreatOrRescue = true;
                    return;
                }
            }
        }

        private static void UpdateCombatPacingMetrics(RealtimeBattleSnapshot snapshot, RealtimeBattleReviewMetrics metrics)
        {
            if (snapshot.time > 850f)
            {
                return;
            }

            for (var i = 0; i < snapshot.teams.Count; i++)
            {
                var team = snapshot.teams[i];
                if (team.aliveCount > 0 && team.aliveCount < 4 && team.intent != RealtimeTeamIntent.Eliminated)
                {
                    metrics.hasPartialSquadSurvival = true;
                    break;
                }
            }

            var pressuredMembers = 0;
            for (var i = 0; i < snapshot.members.Count; i++)
            {
                var member = snapshot.members[i];
                if (!member.alive || member.knocked)
                {
                    continue;
                }

                if (member.combatState == RealtimeCombatState.Contact
                    || member.combatState == RealtimeCombatState.Spotting
                    || member.combatState == RealtimeCombatState.ProbeFire
                    || member.combatState == RealtimeCombatState.Suppression)
                {
                    pressuredMembers++;
                }
            }

            if (pressuredMembers >= 2)
            {
                metrics.combatPressureSnapshotCount++;
                if (metrics.combatPressureSnapshotCount >= 8)
                {
                    metrics.hasSustainedCombatPressure = true;
                }
            }
        }

        private static void UpdateCircleTargetMetrics(RealtimeBattleSnapshot snapshot, RealtimeBattleReviewMetrics metrics)
        {
            if (!metrics.damagingCircleTargetsStayInside || snapshot.circle == null || snapshot.circle.damageLevel <= 0)
            {
                return;
            }

            var allowedRadius = snapshot.circle.radius * 1.08f + 0.005f;
            for (var i = 0; i < snapshot.teams.Count; i++)
            {
                var team = snapshot.teams[i];
                if (team.aliveCount <= 0)
                {
                    continue;
                }

                var distance = Distance(team.targetX, team.targetY, snapshot.circle.centerX, snapshot.circle.centerY);
                if (distance <= allowedRadius)
                {
                    continue;
                }

                metrics.damagingCircleTargetsStayInside = false;
                metrics.firstOutsideTargetFailure = "t=" + snapshot.time.ToString("0.0") + " team=" + team.teamId + " targetDistance=" + distance.ToString("0.000");
                return;
            }
        }

        private static void UpdateFormationAndIntentMetrics(RealtimeBattleSnapshot snapshot, RealtimeBattleReviewMetrics metrics, HashSet<RealtimeFormationMode> formations)
        {
            for (var i = 0; i < snapshot.teams.Count; i++)
            {
                var team = snapshot.teams[i];
                if (team.aliveCount > 0)
                {
                    formations.Add(team.formationMode);
                }

                if (metrics.hasRoleIntentDiversity || team.aliveCount < 4)
                {
                    continue;
                }

                var intents = new HashSet<RealtimeMemberIntent>();
                for (var j = 0; j < snapshot.members.Count; j++)
                {
                    var member = snapshot.members[j];
                    if (member.teamId == team.teamId && member.alive && !member.knocked)
                    {
                        intents.Add(member.localIntent);
                    }
                }

                if (intents.Count >= 3)
                {
                    metrics.hasRoleIntentDiversity = true;
                }
            }
        }

        private static void UpdatePlayerTacticMetrics(RealtimeBattleSnapshot snapshot, RealtimeBattleReviewMetrics metrics)
        {
            var player = FindPlayerTeam(snapshot);
            if (player == null)
            {
                return;
            }

            if (string.IsNullOrEmpty(metrics.playerDropZoneId))
            {
                metrics.playerDropZoneId = player.currentZoneId;
            }

            if (player.aliveCount > 0)
            {
                metrics.playerAliveSnapshotCount++;
                metrics.playerAliveTotal += player.aliveCount;
            }

            if (player.intent == RealtimeTeamIntent.Loot) metrics.playerLootSnapshotCount++;
            if (player.intent == RealtimeTeamIntent.Fight)
            {
                metrics.playerFightSnapshotCount++;
                if (metrics.playerFirstFightTime < 0f)
                {
                    metrics.playerFirstFightTime = snapshot.time;
                }
            }
            if (player.intent == RealtimeTeamIntent.ThirdParty) metrics.playerThirdPartySnapshotCount++;
            if (player.intent == RealtimeTeamIntent.HoldChoke) metrics.playerHoldChokeSnapshotCount++;
            if (player.intent == RealtimeTeamIntent.Retreat || player.intent == RealtimeTeamIntent.Heal) metrics.playerRetreatSnapshotCount++;
        }

        private static RealtimeTeamState FindPlayerTeam(RealtimeBattleSnapshot snapshot)
        {
            for (var i = 0; i < snapshot.teams.Count; i++)
            {
                if (snapshot.teams[i].isPlayerTeam || snapshot.teams[i].teamId == 1)
                {
                    return snapshot.teams[i];
                }
            }

            return null;
        }

        private static List<RealtimeMemberState> FindAliveMembers(List<RealtimeMemberState> members, int teamId)
        {
            var result = new List<RealtimeMemberState>();
            for (var i = 0; i < members.Count; i++)
            {
                var member = members[i];
                if (member.teamId == teamId && member.alive)
                {
                    result.Add(member);
                }
            }

            return result;
        }

        private static int CountSubZones(List<RealtimeMemberState> members)
        {
            var seen = new HashSet<string>();
            for (var i = 0; i < members.Count; i++)
            {
                if (!string.IsNullOrEmpty(members[i].currentSubZoneId))
                {
                    seen.Add(members[i].currentSubZoneId);
                }
            }

            return seen.Count;
        }

        private static float MaxDistance(List<RealtimeMemberState> members)
        {
            var max = 0f;
            for (var i = 0; i < members.Count; i++)
            {
                for (var j = i + 1; j < members.Count; j++)
                {
                    max = Math.Max(max, Distance(members[i].x, members[i].y, members[j].x, members[j].y));
                }
            }

            return max;
        }

        private static float Distance(float ax, float ay, float bx, float by)
        {
            var dx = ax - bx;
            var dy = ay - by;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }
    }
}

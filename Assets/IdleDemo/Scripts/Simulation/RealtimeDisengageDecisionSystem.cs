using System;
using IdleDemo.Data;

namespace IdleDemo.Simulation
{
    internal static class RealtimeDisengageDecisionSystem
    {
        public static void TrySetDisengageTarget(RealtimeTeamState team, RealtimeTeamState enemy, RealtimeCircleState circle, Random random, bool poiContest, float time)
        {
            var profile = RealtimeTacticProfiles.ForTeam(team);
            if (team.intent == RealtimeTeamIntent.Retreat && time < team.nextDecisionTime)
            {
                return;
            }

            if (team.intent == RealtimeTeamIntent.HoldChoke
                && !RealtimeCirclePressureUtility.ShouldPrioritizeCircle(team, circle)
                && team.aliveCount >= enemy.aliveCount)
            {
                return;
            }

            var weakState = team.aliveCount <= enemy.aliveCount - 1
                            || team.knockedCount > 0
                            || team.resourceScore + team.armorScore < enemy.resourceScore + enemy.armorScore - 24f;
            if (!weakState && !RealtimeCirclePressureUtility.ShouldPrioritizeCircle(team, circle) && !poiContest)
            {
                return;
            }

            var chance = poiContest ? 0.20d : 0.38d;
            if (RealtimeCirclePressureUtility.ShouldPrioritizeCircle(team, circle)) chance += 0.28d;
            if (weakState) chance += 0.20d;
            if (team.intent == RealtimeTeamIntent.Fight) chance += 0.16d;
            chance *= profile.disengageChanceMultiplier;
            if (random.NextDouble() > chance)
            {
                return;
            }

            team.intent = RealtimeTeamIntent.Retreat;
            team.formationMode = RealtimeFormationMode.TravelColumn;
            SetTeamTargetInsideCircle(team, circle, random, time, profile.retreatRadiusFactor);
            team.nextDecisionTime = Math.Max(team.nextDecisionTime, time + 12f + (float)random.NextDouble() * 8f);
        }

        public static void SetPostKnockPlan(RealtimeTeamState loser, RealtimeCircleState circle, Random random, float time)
        {
            var profile = RealtimeTacticProfiles.ForTeam(loser);
            var canAttemptRescue = loser.healingCount > 0 && loser.aliveCount - loser.knockedCount >= 1;
            if (canAttemptRescue && !RealtimeCirclePressureUtility.ShouldPrioritizeCircle(loser, circle) && (loser.aliveCount >= 3 || profile.allowsTwoMemberRescue && loser.aliveCount >= 2))
            {
                loser.intent = RealtimeTeamIntent.Heal;
                loser.formationMode = RealtimeFormationMode.RescueCluster;
                loser.nextDecisionTime = Math.Max(loser.nextDecisionTime, time + 8f);
                return;
            }

            loser.intent = RealtimeTeamIntent.Retreat;
            loser.formationMode = RealtimeFormationMode.TravelColumn;
            SetTeamTargetInsideCircle(loser, circle, random, time, profile.retreatRadiusFactor);
            loser.nextDecisionTime = Math.Max(loser.nextDecisionTime, time + 14f + (float)random.NextDouble() * 8f);
        }

        private static void SetTeamTargetInsideCircle(RealtimeTeamState team, RealtimeCircleState circle, Random random, float time, float radiusFactor)
        {
            var angle = random.NextDouble() * Math.PI * 2d;
            var radius = circle.radius * radiusFactor * (0.25f + (float)random.NextDouble() * 0.45f);
            team.targetX = Clamp01(circle.centerX + (float)Math.Cos(angle) * radius);
            team.targetY = Clamp01(circle.centerY + (float)Math.Sin(angle) * radius);
            team.nextDecisionTime = time + 18f + (float)random.NextDouble() * 12f;
        }

        private static float Clamp01(float value)
        {
            if (value < 0f) return 0f;
            if (value > 1f) return 1f;
            return value;
        }
    }
}

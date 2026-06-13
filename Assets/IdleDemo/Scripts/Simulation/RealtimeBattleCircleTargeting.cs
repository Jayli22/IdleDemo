using System;
using System.Collections.Generic;
using IdleDemo.Data;

namespace IdleDemo.Simulation
{
    internal static class RealtimeBattleCircleTargeting
    {
        public static void EnsureTeamTargetInsideCircle(RealtimeTeamState team, RealtimeCircleState circle, float radiusFactor)
        {
            if (team == null || circle == null || team.aliveCount <= 0)
            {
                return;
            }

            var teamOutside = Distance(team.x, team.y, circle.centerX, circle.centerY) > circle.radius * 0.96f;
            var urgentIntent = team.intent == RealtimeTeamIntent.Rotate
                               || team.intent == RealtimeTeamIntent.Retreat
                               || team.intent == RealtimeTeamIntent.Heal
                               || team.intent == RealtimeTeamIntent.ChaseAirdrop
                               || team.intent == RealtimeTeamIntent.HoldChoke;
            if (!teamOutside && !urgentIntent && circle.damageLevel <= 0)
            {
                return;
            }

            var safeRadius = Math.Max(0.015f, circle.radius * radiusFactor);
            var dx = team.targetX - circle.centerX;
            var dy = team.targetY - circle.centerY;
            var distance = (float)Math.Sqrt(dx * dx + dy * dy);
            if (distance <= safeRadius)
            {
                return;
            }

            if (distance < 0.001f)
            {
                var angle = team.teamId * 0.73f;
                dx = (float)Math.Cos(angle);
                dy = (float)Math.Sin(angle);
                distance = 1f;
            }

            team.targetX = Clamp01(circle.centerX + dx / distance * safeRadius);
            team.targetY = Clamp01(circle.centerY + dy / distance * safeRadius);
        }

        public static void EnsureAllTeamTargetsInsideDamagingCircle(List<RealtimeTeamState> teams, RealtimeCircleState circle)
        {
            if (teams == null || circle == null || circle.damageLevel <= 0)
            {
                return;
            }

            for (var i = 0; i < teams.Count; i++)
            {
                EnsureTeamTargetInsideCircle(teams[i], circle, 0.88f);
            }
        }

        private static float Distance(float ax, float ay, float bx, float by)
        {
            var dx = ax - bx;
            var dy = ay - by;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        private static float Clamp01(float value)
        {
            if (value < 0f) return 0f;
            if (value > 1f) return 1f;
            return value;
        }
    }
}

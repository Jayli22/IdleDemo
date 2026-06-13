using System;
using IdleDemo.Data;

namespace IdleDemo.Simulation
{
    internal static class RealtimeCirclePressureUtility
    {
        public static bool ShouldPrioritizeCircle(RealtimeTeamState team, RealtimeCircleState circle)
        {
            var distToNext = Distance(team.x, team.y, circle.nextCenterX, circle.nextCenterY);
            var outsideNextSafe = distToNext > circle.nextRadius * 0.92f;
            var currentPressure = Distance(team.x, team.y, circle.centerX, circle.centerY) > circle.radius * 0.88f;
            return currentPressure
                   || (circle.phase == RealtimeCirclePhase.Shrinking && outsideNextSafe)
                   || circle.damageLevel >= 3 && outsideNextSafe;
        }

        private static float Distance(float ax, float ay, float bx, float by)
        {
            var dx = ax - bx;
            var dy = ay - by;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }
    }
}

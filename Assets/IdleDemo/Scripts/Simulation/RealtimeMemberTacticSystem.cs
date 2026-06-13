using System;
using System.Collections.Generic;
using IdleDemo.Data;

namespace IdleDemo.Simulation
{
    internal static class RealtimeMemberTacticSystem
    {
        public static RealtimeMemberIntent ResolveMemberIntent(RealtimeTeamState team, RealtimeMemberState member)
        {
            if (team.intent == RealtimeTeamIntent.Loot || team.intent == RealtimeTeamIntent.Drop)
            {
                if (member.role == PlayerRole.Commander) return RealtimeMemberIntent.Scout;
                if (member.role == PlayerRole.Sniper) return RealtimeMemberIntent.HoldAngle;
                return RealtimeMemberIntent.Loot;
            }

            if (team.intent == RealtimeTeamIntent.Fight)
            {
                if (member.role == PlayerRole.Assault) return RealtimeMemberIntent.Flank;
                if (member.role == PlayerRole.Sniper) return RealtimeMemberIntent.HoldAngle;
                return RealtimeMemberIntent.Fire;
            }

            if (team.intent == RealtimeTeamIntent.Retreat) return RealtimeMemberIntent.Retreat;
            if (team.intent == RealtimeTeamIntent.Heal) return RealtimeMemberIntent.Rescue;
            if (team.intent == RealtimeTeamIntent.HoldChoke || team.intent == RealtimeTeamIntent.TakeHighGround) return RealtimeMemberIntent.HoldAngle;
            if (member.role == PlayerRole.Commander) return RealtimeMemberIntent.Scout;
            return RealtimeMemberIntent.Follow;
        }

        public static void AssignIndependentLootTarget(RealtimeTeamState team, RealtimeMemberState member, List<BermudaSubZoneData> subZones, Tuple<float, float> offset, float time)
        {
            var candidates = subZones == null ? null : subZones.FindAll(s => s.zoneId == team.currentZoneId);
            if (candidates == null || candidates.Count == 0)
            {
                member.targetX = Clamp01(member.x + offset.Item1);
                member.targetY = Clamp01(member.y + offset.Item2);
                return;
            }

            candidates.Sort((a, b) => ScoreSubZoneForMember(b, team, member).CompareTo(ScoreSubZoneForMember(a, team, member)));
            var pool = Math.Min(candidates.Count, 3);
            var pick = Math.Abs(team.teamId * 17 + member.slotIndex * 7 + (int)(time / 90f)) % pool;
            var subZone = candidates[pick];
            var phase = team.teamId * 1.71f + member.slotIndex * 2.13f + time * 0.013f;
            var radius = member.localIntent == RealtimeMemberIntent.Loot ? 0.018f : 0.024f;
            member.currentSubZoneId = subZone.subZoneId;
            member.targetX = Clamp01(subZone.x + (float)Math.Cos(phase) * radius + offset.Item1 * 0.25f);
            member.targetY = Clamp01(subZone.y + (float)Math.Sin(phase) * radius + offset.Item2 * 0.25f);
        }

        public static Tuple<float, float> GetFormationOffset(RealtimeTeamState team, RealtimeMemberState member, int index, float time, RealtimeCircleState circle)
        {
            var dx = team.targetX - team.x;
            var dy = team.targetY - team.y;
            var length = (float)Math.Sqrt(dx * dx + dy * dy);
            if (length < 0.001f)
            {
                dx = 1f;
                dy = 0f;
                length = 1f;
            }

            dx /= length;
            dy /= length;
            var px = -dy;
            var py = dx;

            var spread = 0.028f;
            if (team.intent == RealtimeTeamIntent.Drop) spread = 0.026f;
            else if (team.intent == RealtimeTeamIntent.Loot) spread = 0.032f;
            else if (team.intent == RealtimeTeamIntent.Fight) spread = 0.024f;
            else if (team.intent == RealtimeTeamIntent.ThirdParty) spread = 0.026f;
            else if (team.intent == RealtimeTeamIntent.Rotate) spread = 0.020f;
            else if (team.intent == RealtimeTeamIntent.Heal || team.intent == RealtimeTeamIntent.Retreat) spread = 0.012f;
            if (circle.radius < 0.18f) spread = Math.Min(spread, 0.014f);
            spread *= RealtimeTacticProfiles.ForTeam(team).formationSpreadMultiplier;

            float forward;
            float side;
            switch (member.role)
            {
                case PlayerRole.Assault:
                    forward = team.intent == RealtimeTeamIntent.Fight ? 0.70f : 0.35f;
                    side = index % 2 == 0 ? -0.35f : 0.35f;
                    break;
                case PlayerRole.Sniper:
                    forward = team.intent == RealtimeTeamIntent.Fight ? -0.45f : -0.15f;
                    side = index % 2 == 0 ? 0.80f : -0.80f;
                    break;
                case PlayerRole.Support:
                    forward = -0.25f;
                    side = index % 2 == 0 ? -0.25f : 0.25f;
                    break;
                case PlayerRole.Commander:
                    forward = 0.05f;
                    side = index % 2 == 0 ? 0.10f : -0.10f;
                    break;
                default:
                    forward = index < 2 ? 0.25f : -0.20f;
                    side = index % 2 == 0 ? -0.45f : 0.45f;
                    break;
            }

            var noise = (float)Math.Sin(time * 0.35f + team.teamId * 1.7f + index) * 0.0025f;
            return Tuple.Create(dx * spread * forward + px * spread * side + noise, dy * spread * forward + py * spread * side - noise);
        }

        private static float ScoreSubZoneForMember(BermudaSubZoneData subZone, RealtimeTeamState team, RealtimeMemberState member)
        {
            var score = subZone.lootDensity * 28f + subZone.coverDensity * 18f - subZone.routeRisk * 10f;
            if (member.role == PlayerRole.Assault) score += subZone.lootDensity * 16f + subZone.routeRisk * 6f;
            else if (member.role == PlayerRole.Sniper) score += subZone.verticalAdvantage * 24f + subZone.sightValue * 16f;
            else if (member.role == PlayerRole.Support) score += subZone.coverDensity * 22f + subZone.indoorRatio * 12f;
            else if (member.role == PlayerRole.Commander) score += subZone.sightValue * 10f - subZone.routeRisk * 8f;

            if (team.style == RealtimeTeamStyle.EdgeLoot) score -= subZone.routeRisk * 12f;
            if (team.style == RealtimeTeamStyle.AggressiveRush) score += subZone.lootDensity * 10f;
            return score;
        }

        private static float Clamp01(float value)
        {
            if (value < 0f) return 0f;
            if (value > 1f) return 1f;
            return value;
        }
    }
}

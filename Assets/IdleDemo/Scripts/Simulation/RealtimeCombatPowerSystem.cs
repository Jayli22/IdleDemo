using System;
using IdleDemo.Data;

namespace IdleDemo.Simulation
{
    internal readonly struct WeaponRangeProfile
    {
        public readonly float spottingRange;
        public readonly float effectiveRange;
        public readonly float optimalMin;
        public readonly float optimalMax;
        public readonly float closePenalty;
        public readonly float farPenalty;

        public WeaponRangeProfile(float spottingRange, float effectiveRange, float optimalMin, float optimalMax, float closePenalty, float farPenalty)
        {
            this.spottingRange = spottingRange;
            this.effectiveRange = effectiveRange;
            this.optimalMin = optimalMin;
            this.optimalMax = optimalMax;
            this.closePenalty = closePenalty;
            this.farPenalty = farPenalty;
        }
    }

    internal static class RealtimeCombatPowerSystem
    {
        public static WeaponRangeProfile GetWeaponRangeProfile(WeaponType weapon)
        {
            switch (weapon)
            {
                case WeaponType.Shotgun:
                    return new WeaponRangeProfile(0.018f, 0.010f, 0.000f, 0.007f, 0f, 26f);
                case WeaponType.Smg:
                    return new WeaponRangeProfile(0.026f, 0.018f, 0.004f, 0.014f, 0f, 14f);
                case WeaponType.Ar:
                    return new WeaponRangeProfile(0.040f, 0.030f, 0.010f, 0.026f, 5f, 10f);
                case WeaponType.Lmg:
                    return new WeaponRangeProfile(0.042f, 0.032f, 0.012f, 0.030f, 7f, 9f);
                case WeaponType.Marksman:
                    return new WeaponRangeProfile(0.058f, 0.046f, 0.020f, 0.043f, 12f, 8f);
                case WeaponType.Sniper:
                    return new WeaponRangeProfile(0.072f, 0.058f, 0.030f, 0.055f, 18f, 7f);
                default:
                    return new WeaponRangeProfile(0.035f, 0.026f, 0.008f, 0.022f, 6f, 10f);
            }
        }

        public static float CalculateWeaponRangePower(WeaponRangeProfile profile, float distance)
        {
            if (distance <= profile.effectiveRange && distance >= profile.optimalMin && distance <= profile.optimalMax)
            {
                return 12f;
            }

            if (distance < profile.optimalMin)
            {
                var shortfall = profile.optimalMin <= 0.001f ? 0f : (profile.optimalMin - distance) / profile.optimalMin;
                return -profile.closePenalty * Math.Max(0f, Math.Min(1f, shortfall));
            }

            if (distance <= profile.effectiveRange)
            {
                var span = Math.Max(0.001f, profile.effectiveRange - profile.optimalMax);
                var over = (distance - profile.optimalMax) / span;
                return 8f - profile.farPenalty * Math.Max(0f, Math.Min(1f, over));
            }

            return -profile.farPenalty - 10f;
        }

        public static float CalculateTeamPower(RealtimeTeamState team, BermudaZoneData zone, RealtimeCircleState circle, Random random)
        {
            var rangeProfile = zone.verticalAdvantage > 0.70f ? team.longFirepower : zone.coverDensity > 0.62f ? team.closeFirepower : team.midFirepower;
            var circlePenalty = Distance(team.x, team.y, circle.centerX, circle.centerY) > circle.radius ? 12f + circle.damageLevel * 6f : 0f;
            var tactic = RealtimeTacticProfiles.ForTeam(team);
            var holdBonus = team.intent == RealtimeTeamIntent.HoldChoke ? tactic.holdChokePowerBonus : 0f;
            var pressureBonus = team.intent == RealtimeTeamIntent.Fight || team.intent == RealtimeTeamIntent.ThirdParty || team.intent == RealtimeTeamIntent.ChaseAirdrop
                ? tactic.combatPowerModifier
                : tactic.combatPowerModifier * 0.35f;
            return rangeProfile * 0.45f
                   + team.resourceScore * 0.20f
                   + team.armorScore * 0.15f
                   + team.morale * 0.10f
                   + zone.coverDensity * 18f
                   + zone.verticalAdvantage * 12f
                   + holdBonus
                   + pressureBonus
                   - team.fatigue * 0.30f
                   - circlePenalty
                   + RandomRange(random, -9f, 9f);
        }

        public static float CalculateMemberPower(RealtimeMemberState member, float distance, float rangePower, bool canFire)
        {
            var power = 18f;
            var profile = GetWeaponRangeProfile(member.weaponType);
            if (!canFire)
            {
                power -= 18f;
            }

            if (member.role == PlayerRole.Assault) power += distance <= profile.optimalMax ? 9f : 2f;
            if (member.role == PlayerRole.Sniper) power += distance >= profile.optimalMin ? 10f : -4f;
            if (member.role == PlayerRole.Commander) power += 4f;
            if (member.role == PlayerRole.Support) power += 2f;

            if (member.weaponType == WeaponType.Smg || member.weaponType == WeaponType.Shotgun)
            {
                power += distance <= profile.optimalMax ? 10f : -2f;
            }
            else if (member.weaponType == WeaponType.Sniper || member.weaponType == WeaponType.Marksman)
            {
                power += distance >= profile.optimalMin ? 12f : -6f;
            }
            else if (member.weaponType == WeaponType.Lmg)
            {
                power += 4f;
            }
            else
            {
                power += 3f;
            }

            power += member.shield * 0.04f;
            power += member.inventory.armorLevel * 1.8f;
            power += member.inventory.helmetLevel * 0.9f;
            power += member.inventory.ammoScore * 0.030f;
            power += member.inventory.glooWallCount * 0.8f;
            power += member.coverScore * 0.035f;
            power += rangePower;
            power += member.shootingSkill * 0.15f;
            power += member.weaponMastery * 0.14f;
            power += member.awarenessSkill * 0.06f;
            power += member.brMastery * 0.05f;
            power -= member.suppression * 0.10f;
            return power;
        }

        public static void MarkGunfire(RealtimeMemberState member, float time)
        {
            var profile = GetWeaponRangeProfile(member.weaponType);
            member.noiseRadius = Math.Max(member.noiseRadius, profile.spottingRange * 1.65f);
            member.lastGunfireTime = time;
            member.inventory.ammoScore = Math.Max(0f, member.inventory.ammoScore - 0.18f);
        }

        private static float Distance(float ax, float ay, float bx, float by)
        {
            var dx = ax - bx;
            var dy = ay - by;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        private static float RandomRange(Random random, float min, float max)
        {
            return min + (float)random.NextDouble() * (max - min);
        }
    }
}

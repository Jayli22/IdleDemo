using System;
using System.Collections.Generic;
using IdleDemo.Data;

namespace IdleDemo.Simulation
{
    internal sealed class RealtimeTacticProfile
    {
        public readonly TacticType tactic;
        public readonly string label;
        public readonly float desiredResourceScore;
        public readonly float desiredArmorRatio;
        public readonly float rotateRadiusFactor;
        public readonly float retreatRadiusFactor;
        public readonly float formationSpreadMultiplier;
        public readonly float movementSpeedMultiplier;
        public readonly float combatPowerModifier;
        public readonly float holdChokePowerBonus;
        public readonly double fightChanceMultiplier;
        public readonly double poiFightMultiplier;
        public readonly double thirdPartyChanceBonus;
        public readonly double disengageChanceMultiplier;
        public readonly RealtimeFormationMode pressureFormation;
        public readonly bool prefersHoldChoke;
        public readonly bool pressuresKnownEnemies;
        public readonly bool allowsTwoMemberRescue;

        public RealtimeTacticProfile(
            TacticType tactic,
            string label,
            float desiredResourceScore,
            float desiredArmorRatio,
            float rotateRadiusFactor,
            float retreatRadiusFactor,
            float formationSpreadMultiplier,
            float movementSpeedMultiplier,
            float combatPowerModifier,
            float holdChokePowerBonus,
            double fightChanceMultiplier,
            double poiFightMultiplier,
            double thirdPartyChanceBonus,
            double disengageChanceMultiplier,
            RealtimeFormationMode pressureFormation,
            bool prefersHoldChoke,
            bool pressuresKnownEnemies,
            bool allowsTwoMemberRescue)
        {
            this.tactic = tactic;
            this.label = label;
            this.desiredResourceScore = desiredResourceScore;
            this.desiredArmorRatio = desiredArmorRatio;
            this.rotateRadiusFactor = rotateRadiusFactor;
            this.retreatRadiusFactor = retreatRadiusFactor;
            this.formationSpreadMultiplier = formationSpreadMultiplier;
            this.movementSpeedMultiplier = movementSpeedMultiplier;
            this.combatPowerModifier = combatPowerModifier;
            this.holdChokePowerBonus = holdChokePowerBonus;
            this.fightChanceMultiplier = fightChanceMultiplier;
            this.poiFightMultiplier = poiFightMultiplier;
            this.thirdPartyChanceBonus = thirdPartyChanceBonus;
            this.disengageChanceMultiplier = disengageChanceMultiplier;
            this.pressureFormation = pressureFormation;
            this.prefersHoldChoke = prefersHoldChoke;
            this.pressuresKnownEnemies = pressuresKnownEnemies;
            this.allowsTwoMemberRescue = allowsTwoMemberRescue;
        }
    }

    internal static class RealtimeTacticProfiles
    {
        private static readonly RealtimeTacticProfile Aggressive = new RealtimeTacticProfile(
            TacticType.Aggressive,
            "Aggressive",
            64f,
            0.58f,
            0.52f,
            0.50f,
            1.18f,
            1.06f,
            4f,
            0f,
            1.34d,
            1.18d,
            0.14d,
            0.78d,
            RealtimeFormationMode.SplitPressure,
            false,
            true,
            false);

        private static readonly RealtimeTacticProfile Stable = new RealtimeTacticProfile(
            TacticType.Stable,
            "Stable",
            84f,
            0.80f,
            0.32f,
            0.42f,
            0.82f,
            0.98f,
            -2f,
            8f,
            0.72d,
            0.82d,
            -0.03d,
            1.32d,
            RealtimeFormationMode.CombatLine,
            true,
            false,
            true);

        private static readonly RealtimeTacticProfile Balanced = new RealtimeTacticProfile(
            TacticType.Balanced,
            "Balanced",
            74f,
            0.72f,
            0.44f,
            0.54f,
            1.00f,
            1.00f,
            0f,
            3f,
            1.00d,
            1.00d,
            0.04d,
            1.00d,
            RealtimeFormationMode.CombatLine,
            false,
            true,
            false);

        public static RealtimeTacticProfile ForTeam(RealtimeTeamState team)
        {
            if (team == null)
            {
                return Balanced;
            }

            if (team.isPlayerTeam)
            {
                return ForTactic(team.tactic);
            }

            switch (team.style)
            {
                case RealtimeTeamStyle.AggressiveRush:
                    return Aggressive;
                case RealtimeTeamStyle.ZoneControl:
                case RealtimeTeamStyle.SniperNest:
                    return Stable;
                default:
                    return Balanced;
            }
        }

        public static RealtimeTacticProfile ForTactic(TacticType tactic)
        {
            switch (tactic)
            {
                case TacticType.Aggressive:
                    return Aggressive;
                case TacticType.Stable:
                    return Stable;
                default:
                    return Balanced;
            }
        }

        public static WeaponType ChooseLootUpgrade(RealtimeTeamState team, PlayerRole role, WeaponType current, BermudaZoneData zone, bool airdrop)
        {
            var style = team == null ? RealtimeTeamStyle.VeteranBalanced : team.style;
            var profile = ForTeam(team);
            if (airdrop)
            {
                if (role == PlayerRole.Sniper || style == RealtimeTeamStyle.SniperNest) return WeaponType.Sniper;
                if (role == PlayerRole.Support) return WeaponType.Lmg;
                return WeaponType.Ar;
            }

            if (profile.tactic == TacticType.Aggressive && role == PlayerRole.Assault) return zone.coverDensity > 0.52f ? WeaponType.Smg : WeaponType.Ar;
            if (profile.tactic == TacticType.Stable && role == PlayerRole.Sniper) return zone.verticalAdvantage > 0.58f ? WeaponType.Sniper : WeaponType.Marksman;
            if (role == PlayerRole.Sniper && zone.verticalAdvantage > 0.72f) return WeaponType.Marksman;
            if (role == PlayerRole.Assault && zone.coverDensity > 0.64f) return WeaponType.Smg;
            if (role == PlayerRole.Support && current != WeaponType.Lmg) return WeaponType.Lmg;
            return current;
        }

        public static BermudaZoneData PickPlayerDropZone(MatchSetup setup, List<BermudaZoneData> zones, Random random)
        {
            if (setup == null || setup.team == null)
            {
                return RealtimeBattleMathUtility.FindZone(zones, "peak");
            }

            var profile = ForTactic(setup.team.tactic);
            if (profile.tactic == TacticType.Aggressive)
            {
                return setup.team.lootPreference == LootPreferenceType.CloseRange
                    ? RealtimeBattleMathUtility.FindZone(zones, "clocktower")
                    : RealtimeBattleMathUtility.FindZone(zones, "peak");
            }

            if (profile.tactic == TacticType.Stable)
            {
                return setup.team.lootPreference == LootPreferenceType.LongRange
                    ? RealtimeBattleMathUtility.FindZone(zones, "mill")
                    : RealtimeBattleMathUtility.FindZone(zones, "pochinok");
            }

            return zones[random.Next(zones.Count)];
        }
    }
}

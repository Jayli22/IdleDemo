using System;
using System.Collections.Generic;
using IdleDemo.Data;

namespace IdleDemo.Simulation
{
    internal sealed class MatchScoreResult
    {
        public readonly List<PlayerWeaponResult> weaponResults = new List<PlayerWeaponResult>();
        public float lootScore;
        public float encounterScore;
        public float rotationScore;
        public float finalCircleScore;

        public float averageScore
        {
            get { return (lootScore + encounterScore + rotationScore + finalCircleScore) / 4f; }
        }
    }

    internal sealed class MatchScoringService
    {
        public MatchScoreResult Score(MatchSetup setup, Random random)
        {
            var result = new MatchScoreResult();
            result.weaponResults.AddRange(AssignWeapons(setup, random));
            result.lootScore = ScoreLoot(setup, result.weaponResults, random);
            result.encounterScore = ScoreEncounter(setup, result.weaponResults, random);
            result.rotationScore = ScoreRotation(setup, random);
            result.finalCircleScore = ScoreFinalCircle(setup, random);
            ApplyOpponentAndDecision(setup, result);
            return result;
        }

        public static int CalculateFallbackRank(float averageScore, int enemyDifficulty)
        {
            var delta = averageScore - enemyDifficulty;
            if (delta >= 25f) return 1;
            if (delta >= 18f) return 2;
            if (delta >= 12f) return 3;
            if (delta >= 7f) return 4;
            if (delta >= 3f) return 5;
            if (delta >= 0f) return 6;
            if (delta >= -3f) return 7;
            if (delta >= -6f) return 8;
            if (delta >= -9f) return 9;
            if (delta >= -12f) return 10;
            if (delta >= -16f) return 12;
            return 14;
        }

        public static float AverageWeaponAdaptation(List<PlayerWeaponResult> weapons)
        {
            if (weapons == null || weapons.Count == 0)
            {
                return 0f;
            }

            var sum = 0f;
            foreach (var weapon in weapons)
            {
                sum += weapon.adaptationScore;
            }

            return sum / weapons.Count;
        }

        public static float AverageChemistry(List<PlayerData> players)
        {
            return Average(players, p => p.growth.teamChemistry);
        }

        private static void ApplyOpponentAndDecision(MatchSetup setup, MatchScoreResult result)
        {
            switch (setup.opponentStyle)
            {
                case OpponentStyleType.AggressiveRush:
                    result.encounterScore -= setup.team.tactic == TacticType.Stable ? 2f : 6f;
                    result.finalCircleScore += setup.team.tactic == TacticType.Stable ? 4f : 0f;
                    break;
                case OpponentStyleType.ZoneControl:
                    result.rotationScore -= setup.team.tactic == TacticType.Aggressive ? 2f : 6f;
                    result.lootScore += setup.team.tactic == TacticType.Aggressive ? 4f : 0f;
                    break;
                case OpponentStyleType.SniperNest:
                    result.encounterScore -= setup.team.lootPreference == LootPreferenceType.LongRange ? 2f : 7f;
                    result.rotationScore += setup.team.lootPreference == LootPreferenceType.LongRange ? 4f : 0f;
                    break;
                case OpponentStyleType.VeteranBalanced:
                    result.lootScore -= 2f;
                    result.encounterScore -= 2f;
                    result.rotationScore -= 2f;
                    result.finalCircleScore -= 2f;
                    break;
            }

            switch (setup.team.midMatchDecision)
            {
                case MidMatchDecisionType.ChaseAirdrop:
                    result.lootScore += 7f;
                    result.encounterScore += setup.team.tactic == TacticType.Aggressive ? 4f : -3f;
                    result.finalCircleScore -= 2f;
                    break;
                case MidMatchDecisionType.HoldEdge:
                    result.rotationScore += 6f;
                    result.finalCircleScore += setup.team.tactic == TacticType.Stable ? 4f : 1f;
                    result.encounterScore -= 1f;
                    break;
                case MidMatchDecisionType.HuntSolo:
                    result.encounterScore += 6f;
                    result.rotationScore -= 3f;
                    break;
                case MidMatchDecisionType.ProtectPlacement:
                    result.rotationScore += 2f;
                    result.finalCircleScore += 6f;
                    result.lootScore -= 2f;
                    break;
            }

            result.lootScore = Clamp01Score(result.lootScore);
            result.encounterScore = Clamp01Score(result.encounterScore);
            result.rotationScore = Clamp01Score(result.rotationScore);
            result.finalCircleScore = Clamp01Score(result.finalCircleScore);
        }

        private static List<PlayerWeaponResult> AssignWeapons(MatchSetup setup, Random random)
        {
            var results = new List<PlayerWeaponResult>();
            foreach (var player in setup.team.players)
            {
                var preferred = PreferredWeaponForLoot(setup.team.lootPreference);
                var weapon = random.NextDouble() < 0.65d ? preferred : WeaponType.Ar;
                var mastery = PlayerAttributeUtility.GetWeaponMastery(player, weapon);
                var roleFit = IsWeaponRoleFit(weapon, PlayerAttributeUtility.GetActiveRole(player)) ? 20 : 0;
                var tacticFit = IsWeaponTacticFit(weapon, setup.team.tactic) ? 20 : 0;

                results.Add(new PlayerWeaponResult
                {
                    playerId = player.playerId,
                    weaponType = weapon,
                    adaptationScore = Math.Min(100, mastery + roleFit + tacticFit)
                });
            }

            return results;
        }

        private static float ScoreLoot(MatchSetup setup, List<PlayerWeaponResult> weapons, Random random)
        {
            var players = setup.team.players;
            return Clamp01Score(
                Average(players, p => p.growth.mapMastery) * 0.30f +
                Average(players, p => p.natural.awareness) * 0.25f +
                Average(players, p => p.growth.brMastery) * 0.15f +
                Average(players, p => PlayerAttributeUtility.GetTacticUnderstanding(p, setup.team.tactic)) * 0.10f +
                AverageWeaponAdaptation(weapons) * 0.20f +
                RandomSwing(random, setup.randomVariance));
        }

        private static float ScoreEncounter(MatchSetup setup, List<PlayerWeaponResult> weapons, Random random)
        {
            var players = setup.team.players;
            return Clamp01Score(
                Average(players, p => p.growth.shooting) * 0.30f +
                AverageWeaponMastery(players, weapons) * 0.25f +
                Average(players, p => PlayerAttributeUtility.GetRoleEffectiveness(p, PlayerAttributeUtility.GetActiveRole(p))) * 0.15f +
                Average(players, p => p.natural.reaction) * 0.15f +
                Average(players, p => p.growth.teamChemistry) * 0.10f +
                Average(players, p => PlayerAttributeUtility.GetMoraleModifier(p.state.morale) * 50f) * 0.05f +
                RandomSwing(random, setup.randomVariance));
        }

        private static float ScoreRotation(MatchSetup setup, Random random)
        {
            var players = setup.team.players;
            return Clamp01Score(
                Average(players, p => p.natural.awareness) * 0.25f +
                Average(players, p => p.growth.mapMastery) * 0.20f +
                Average(players, p => PlayerAttributeUtility.GetRoleEffectiveness(p, PlayerAttributeUtility.GetActiveRole(p))) * 0.20f +
                Average(players, p => PlayerAttributeUtility.GetTacticUnderstanding(p, setup.team.tactic)) * 0.15f +
                Average(players, p => p.growth.teamChemistry) * 0.10f +
                Average(players, p => p.natural.communication) * 0.10f +
                RandomSwing(random, setup.randomVariance));
        }

        private static float ScoreFinalCircle(MatchSetup setup, Random random)
        {
            var players = setup.team.players;
            return Clamp01Score(
                Average(players, p => p.growth.matchExperience) * 0.20f +
                Average(players, p => p.natural.pressureResistance) * 0.20f +
                Average(players, p => p.growth.shooting) * 0.20f +
                Average(players, p => p.natural.awareness) * 0.15f +
                Average(players, p => PlayerAttributeUtility.GetTacticUnderstanding(p, setup.team.tactic)) * 0.10f +
                Average(players, p => p.growth.teamChemistry) * 0.10f +
                Average(players, p => PlayerAttributeUtility.GetLateMatchStaminaModifier(p.state.currentStamina) * 50f) * 0.05f +
                RandomSwing(random, setup.randomVariance));
        }

        private static WeaponType PreferredWeaponForLoot(LootPreferenceType preference)
        {
            switch (preference)
            {
                case LootPreferenceType.CloseRange:
                    return WeaponType.Smg;
                case LootPreferenceType.LongRange:
                    return WeaponType.Sniper;
                case LootPreferenceType.Rifle:
                    return WeaponType.Ar;
                default:
                    return WeaponType.Ar;
            }
        }

        private static bool IsWeaponRoleFit(WeaponType weapon, PlayerRole role)
        {
            return role == PlayerRole.Assault && (weapon == WeaponType.Smg || weapon == WeaponType.Shotgun)
                   || role == PlayerRole.Sniper && (weapon == WeaponType.Sniper || weapon == WeaponType.Marksman)
                   || role == PlayerRole.Commander && weapon == WeaponType.Ar
                   || role == PlayerRole.Support && (weapon == WeaponType.Lmg || weapon == WeaponType.Ar);
        }

        private static bool IsWeaponTacticFit(WeaponType weapon, TacticType tactic)
        {
            return tactic == TacticType.Aggressive && (weapon == WeaponType.Smg || weapon == WeaponType.Shotgun)
                   || tactic == TacticType.Stable && (weapon == WeaponType.Sniper || weapon == WeaponType.Marksman)
                   || tactic == TacticType.Balanced && (weapon == WeaponType.Ar || weapon == WeaponType.Lmg);
        }

        private static float AverageWeaponMastery(List<PlayerData> players, List<PlayerWeaponResult> weapons)
        {
            if (players == null || weapons == null || players.Count == 0)
            {
                return 0f;
            }

            var sum = 0f;
            foreach (var player in players)
            {
                var weapon = weapons.Find(w => w.playerId == player.playerId);
                sum += weapon == null ? 0f : PlayerAttributeUtility.GetWeaponMastery(player, weapon.weaponType);
            }

            return sum / players.Count;
        }

        private static float Average(List<PlayerData> players, Func<PlayerData, float> selector)
        {
            if (players == null || players.Count == 0)
            {
                return 0f;
            }

            var sum = 0f;
            foreach (var player in players)
            {
                sum += selector(player);
            }

            return sum / players.Count;
        }

        private static float RandomSwing(Random random, float variance)
        {
            return (float)((random.NextDouble() * 2d - 1d) * variance * 100f);
        }

        private static float Clamp01Score(float value)
        {
            if (value < 0f) return 0f;
            if (value > 100f) return 100f;
            return value;
        }
    }
}

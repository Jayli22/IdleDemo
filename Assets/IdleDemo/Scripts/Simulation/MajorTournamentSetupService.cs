using System;
using System.Collections.Generic;
using IdleDemo.Data;

namespace IdleDemo.Simulation
{
    public sealed class MajorTournamentSetupService
    {
        public MatchSetup BuildSetup(
            List<PlayerData> lineup,
            int majorTournamentSeason,
            int matchesPlayed,
            TacticType tactic,
            LootPreferenceType lootPreference,
            MidMatchDecisionType midMatchDecision,
            OpponentStyleType opponentStyle)
        {
            var safeSeason = Math.Max(1, majorTournamentSeason);
            var setup = DemoScenarioFactory.CreateRookieCupScenario();
            setup.randomSeed = BuildRandomSeed(safeSeason, matchesPlayed);
            setup.tournamentId = "major_cup_s" + safeSeason;
            setup.team.players = lineup == null ? new List<PlayerData>() : new List<PlayerData>(lineup);
            setup.team.tactic = tactic;
            setup.team.lootPreference = lootPreference;
            setup.team.midMatchDecision = midMatchDecision;
            setup.opponentStyle = opponentStyle;
            setup.enemyDifficulty = CalculateDifficulty(lineup, safeSeason);
            setup.randomVariance = 0.12f;
            return setup;
        }

        public OpponentStyleType GetSeasonOpponentStyle(int majorTournamentSeason, int matchesPlayed)
        {
            var index = (Math.Max(1, majorTournamentSeason) + Math.Max(0, matchesPlayed)) % 4;
            if (index == 0) return OpponentStyleType.AggressiveRush;
            if (index == 1) return OpponentStyleType.ZoneControl;
            if (index == 2) return OpponentStyleType.SniperNest;
            return OpponentStyleType.VeteranBalanced;
        }

        public int CalculateDifficulty(List<PlayerData> lineup, int majorTournamentSeason)
        {
            if (lineup == null || lineup.Count == 0)
            {
                return 58;
            }

            var powerSum = 0f;
            foreach (var player in lineup)
            {
                var activeRole = PlayerAttributeUtility.GetActiveRole(player);
                powerSum += player.growth.shooting * 0.22f
                            + player.growth.brMastery * 0.18f
                            + player.growth.mapMastery * 0.14f
                            + player.growth.matchExperience * 0.14f
                            + player.growth.teamChemistry * 0.10f
                            + player.natural.awareness * 0.10f
                            + player.natural.pressureResistance * 0.06f
                            + PlayerAttributeUtility.GetRoleEffectiveness(player, activeRole) * 0.06f;
            }

            var teamPower = powerSum / lineup.Count;
            var seasonPressure = Math.Min(10f, Math.Max(1, majorTournamentSeason) * 0.8f);
            return Clamp(RoundToInt(teamPower - 2f + seasonPressure), 48, 76);
        }

        public int BuildRandomSeed(int majorTournamentSeason, int matchesPlayed)
        {
            return 2001 + Math.Max(1, majorTournamentSeason) * 31 + Math.Max(0, matchesPlayed) * 17;
        }

        private static int RoundToInt(float value)
        {
            return (int)Math.Floor(value + 0.5f);
        }

        private static int Clamp(int value, int min, int max)
        {
            return Math.Max(min, Math.Min(max, value));
        }
    }
}

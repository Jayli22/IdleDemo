using System.Collections.Generic;
using System.Diagnostics;
using IdleDemo.Club;
using IdleDemo.Data;
using IdleDemo.MatchReport;
using IdleDemo.Share;
using IdleDemo.Simulation;
using IdleDemo.Training;

namespace IdleDemo.Gameplay
{
    public sealed class MajorTournamentPlayResult
    {
        public MatchSetup setup;
        public RealtimeBattleResult realtimeBattle;
        public MatchSimulationResult simulationResult;
        public MatchReportData report;
        public ShareTriggerData shareTrigger;
        public TournamentRewardResult rewards;
        public MajorTournamentPlayTiming timing;
    }

    public sealed class MajorTournamentPlayTiming
    {
        public long setupMs;
        public long realtimeMs;
        public long simulationMs;
        public long reportMs;
        public long shareMs;
        public long totalMs;

        public string BuildSummary()
        {
            return "setup " + setupMs + "ms / realtime " + realtimeMs + "ms / result " + simulationMs + "ms / report " + reportMs + "ms / share " + shareMs + "ms / total " + totalMs + "ms";
        }
    }

    public sealed class MajorTournamentPlayService
    {
        private readonly MajorTournamentSetupService setupService = new MajorTournamentSetupService();
        private readonly RealtimeBattleSimulationService realtimeBattleService = new RealtimeBattleSimulationService();
        private readonly MatchSimulationService simulationService = new MatchSimulationService();
        private readonly MatchReportService reportService = new MatchReportService();
        private readonly ShareCardService shareCardService = new ShareCardService();
        private readonly ClubProgressionService clubProgressionService = new ClubProgressionService();
        private readonly PlayerProgressionService playerProgressionService = new PlayerProgressionService();

        public OpponentStyleType GetSeasonOpponentStyle(int majorTournamentSeason, int matchesPlayed)
        {
            return setupService.GetSeasonOpponentStyle(majorTournamentSeason, matchesPlayed);
        }

        public MajorTournamentPlayResult Play(
            ClubState club,
            List<PlayerData> lineup,
            int majorTournamentSeason,
            TacticType tactic,
            LootPreferenceType lootPreference,
            MidMatchDecisionType midMatchDecision,
            OpponentStyleType opponentStyle,
            bool isFirstMatch = false,
            List<WeaknessTag> previousWeaknessTags = null)
        {
            var matchesPlayed = club == null ? 0 : club.matchesPlayed;
            var firstBooyahEligible = club != null && club.trophies == 0;
            var result = Simulate(
                lineup,
                majorTournamentSeason,
                matchesPlayed,
                firstBooyahEligible,
                tactic,
                lootPreference,
                midMatchDecision,
                opponentStyle,
                isFirstMatch,
                previousWeaknessTags);
            return result;
        }

        public MajorTournamentPlayResult Simulate(
            List<PlayerData> lineup,
            int majorTournamentSeason,
            int matchesPlayed,
            bool firstBooyahEligible,
            TacticType tactic,
            LootPreferenceType lootPreference,
            MidMatchDecisionType midMatchDecision,
            OpponentStyleType opponentStyle,
            bool isFirstMatch = false,
            List<WeaknessTag> previousWeaknessTags = null)
        {
            var timing = new MajorTournamentPlayTiming();
            var stopwatch = Stopwatch.StartNew();
            var lastMark = 0L;
            var simulationLineup = CloneLineupForSimulation(lineup);
            var setup = setupService.BuildSetup(
                simulationLineup,
                majorTournamentSeason,
                matchesPlayed,
                tactic,
                lootPreference,
                midMatchDecision,
                opponentStyle);
            timing.setupMs = MarkElapsed(stopwatch, ref lastMark);

            var realtimeBattle = realtimeBattleService.Simulate(setup);
            timing.realtimeMs = MarkElapsed(stopwatch, ref lastMark);

            var simulationResult = simulationService.Simulate(setup, realtimeBattle);
            timing.simulationMs = MarkElapsed(stopwatch, ref lastMark);

            var report = reportService.BuildReport(simulationResult, isFirstMatch, previousWeaknessTags);
            timing.reportMs = MarkElapsed(stopwatch, ref lastMark);

            var isFirstBooyah = simulationResult.booyah && firstBooyahEligible;
            var shareTrigger = shareCardService.BuildTrigger(simulationResult, report, setup.team, isFirstBooyah);
            timing.shareMs = MarkElapsed(stopwatch, ref lastMark);
            timing.totalMs = stopwatch.ElapsedMilliseconds;
            var rewards = clubProgressionService.CalculateMajorTournamentReward(simulationResult);

            return new MajorTournamentPlayResult
            {
                setup = setup,
                realtimeBattle = realtimeBattle,
                simulationResult = simulationResult,
                report = report,
                shareTrigger = shareTrigger,
                rewards = rewards,
                timing = timing
            };
        }

        public TournamentRewardResult ApplyProgression(ClubState club, List<PlayerData> lineup, MatchSimulationResult simulationResult)
        {
            var rewards = club == null
                ? clubProgressionService.CalculateMajorTournamentReward(simulationResult)
                : clubProgressionService.ApplyMajorTournamentResult(club, simulationResult);

            if (lineup != null && simulationResult != null)
            {
                playerProgressionService.ApplyMajorTournamentGrowth(lineup, simulationResult);
            }

            return rewards;
        }

        public static List<PlayerData> CloneLineupForSimulation(List<PlayerData> lineup)
        {
            var result = new List<PlayerData>();
            if (lineup == null)
            {
                return result;
            }

            for (var i = 0; i < lineup.Count; i++)
            {
                result.Add(ClonePlayer(lineup[i]));
            }

            return result;
        }

        private static long MarkElapsed(Stopwatch stopwatch, ref long lastMark)
        {
            var now = stopwatch.ElapsedMilliseconds;
            var elapsed = now - lastMark;
            lastMark = now;
            return elapsed;
        }

        private static PlayerData ClonePlayer(PlayerData source)
        {
            if (source == null)
            {
                return null;
            }

            var clone = new PlayerData
            {
                playerId = source.playerId,
                displayName = source.displayName,
                rarity = source.rarity,
                preferredRole = source.preferredRole,
                assignedRole = source.assignedRole,
                trainingFocus = source.trainingFocus,
                learningAbility = source.learningAbility,
                styleTag = source.styleTag,
                natural = new NaturalAttributes
                {
                    awareness = source.natural.awareness,
                    reaction = source.natural.reaction,
                    communication = source.natural.communication,
                    pressureResistance = source.natural.pressureResistance
                },
                growth = new GrowthAttributes
                {
                    brMastery = source.growth.brMastery,
                    mapMastery = source.growth.mapMastery,
                    shooting = source.growth.shooting,
                    matchExperience = source.growth.matchExperience,
                    staminaBase = source.growth.staminaBase,
                    teamChemistry = source.growth.teamChemistry
                },
                state = new PlayerState
                {
                    morale = source.state.morale,
                    currentStamina = source.state.currentStamina,
                    mindset = source.state.mindset
                }
            };

            CopyDictionary(source.weaponMastery, clone.weaponMastery);
            CopyDictionary(source.roleMastery, clone.roleMastery);
            CopyDictionary(source.roleAptitude, clone.roleAptitude);
            CopyDictionary(source.tacticUnderstanding, clone.tacticUnderstanding);
            return clone;
        }

        private static void CopyDictionary<TKey>(Dictionary<TKey, int> source, Dictionary<TKey, int> target)
        {
            if (source == null || target == null)
            {
                return;
            }

            foreach (var pair in source)
            {
                target[pair.Key] = pair.Value;
            }
        }
    }
}

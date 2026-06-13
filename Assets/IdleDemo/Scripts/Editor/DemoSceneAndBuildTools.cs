using System;
using System.Collections.Generic;
using System.IO;
using IdleDemo.Club;
using IdleDemo.Data;
using IdleDemo.MatchReport;
using IdleDemo.Recruitment;
using IdleDemo.Share;
using IdleDemo.Simulation;
using IdleDemo.Tests;
using IdleDemo.Training;
using IdleDemo.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace IdleDemo.EditorTools
{
    public static class DemoSceneAndBuildTools
    {
        private const string ScenePath = "Assets/IdleDemo/Scenes/MainScene.unity";
        private const string BuildPath = "Builds/IdleDemo/IdleDemo.exe";

        [MenuItem("IdleDemo/Create Main Scene")]
        public static void CreateMainScene()
        {
            Directory.CreateDirectory("Assets/IdleDemo/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cameraObject = new GameObject("Main Camera");
            var camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.05f, 0.06f, 0.08f, 1f);
            cameraObject.tag = "MainCamera";

            var controllerObject = new GameObject("IdleDemoGame");
            controllerObject.AddComponent<RuntimeGameController>();

            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log("Created scene: " + ScenePath);
        }

        [MenuItem("IdleDemo/Run Basic Validation")]
        public static void RunBasicValidationMenu()
        {
            RunBasicValidation();
        }

        public static void RunBasicValidation()
        {
            try
            {
                IdleDemoUiPrefabBuilder.EnsureUiPrefabs();
                ValidateCoreLoop();
                Debug.Log("IdleDemo basic validation passed.");
            }
            catch (Exception ex)
            {
                Debug.LogError("IdleDemo basic validation failed: " + ex);
                if (Application.isBatchMode)
                {
                    EditorApplication.Exit(1);
                }
            }

            if (Application.isBatchMode)
            {
                EditorApplication.Exit(0);
            }
        }

        [MenuItem("IdleDemo/Build Windows Demo")]
        public static void BuildWindowsDemo()
        {
            Debug.Log("IdleDemo BuildWindowsDemo started.");
            if (!File.Exists(ScenePath))
            {
                CreateMainScene();
            }

            IdleDemoUiPrefabBuilder.EnsureUiPrefabs();
            ValidateCoreLoop();
            Debug.Log("IdleDemo BuildWindowsDemo validation completed.");
            var absoluteBuildPath = Path.Combine(Path.GetDirectoryName(Application.dataPath), BuildPath);
            Directory.CreateDirectory(Path.GetDirectoryName(absoluteBuildPath));

            Debug.Log("IdleDemo BuildWindowsDemo BuildPipeline starting.");
            var report = BuildPipeline.BuildPlayer(
                new[] { ScenePath },
                absoluteBuildPath,
                BuildTarget.StandaloneWindows64,
                BuildOptions.CleanBuildCache);

            if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            {
                Debug.LogError("Build failed: " + report.summary.result);
                if (Application.isBatchMode)
                {
                    EditorApplication.Exit(1);
                }

                return;
            }

            Debug.Log("Build succeeded: " + absoluteBuildPath);
            if (Application.isBatchMode)
            {
                EditorApplication.Exit(0);
            }
        }

        private static void ValidateCoreLoop()
        {
            var setup = DemoScenarioFactory.CreateRookieCupScenario();
            Require(setup.team.players.Count >= 4, "Initial team must contain at least four players.");
            Require(PlayerAttributeUtility.GetRoleAptitude(setup.team.players[0], PlayerRole.Assault) > 0, "Players must include role aptitude data.");
            setup.team.players[0].assignedRole = PlayerRole.Support;
            Require(PlayerAttributeUtility.GetActiveRole(setup.team.players[0]) == PlayerRole.Support, "Assigned role must be player configurable.");

            var simulation = new MatchSimulationService();
            var result = simulation.Simulate(setup);
            Require(result.rank >= 1 && result.rank <= 16, "Rank must be within 1-16.");
            Require(result.phaseScores.Count >= 4, "Simulation must output phase scores.");
            Require(result.keyEvents.Count > 0, "Simulation must output key events.");
            Require(result.fullTimeline.Count >= 8, "Simulation must output a full match timeline.");
            Require(result.playerActions.Count >= setup.team.players.Count * 5, "Simulation must output all-player actions.");
            Require(result.battlefieldFrames.Count >= 6, "Simulation must output battlefield visualization frames.");
            Require(result.battlefieldFrames.TrueForAll(f => f.snapshotTime >= 0f), "Battlefield frames must point back to realtime snapshots.");
            Require(!string.IsNullOrEmpty(result.opponentStyleLabel), "Simulation must output opponent style.");
            Require(!string.IsNullOrEmpty(result.midMatchDecisionLabel), "Simulation must output mid-match decision.");
            Require(!string.IsNullOrEmpty(result.mvp), "Simulation must output MVP.");

            var report = new MatchReportService().BuildReport(result);
            Require(!string.IsNullOrEmpty(report.headline), "Report headline must exist.");
            Require(report.coreStats.Count >= 4, "Report must include core stats.");
            Require(report.highlights.Count >= 4, "Report must include match highlights.");
            Require(report.battleInsights.Count >= 4, "Report must include battlefield insights.");
            Require(report.battlefieldFrames.Count >= 6, "Report must include battlefield frames.");
            Require(report.fullTimeline.Count >= 8, "Report must include a full match timeline.");
            Require(report.playerActions.Count >= setup.team.players.Count * 5, "Report must include all-player actions.");
            Require(report.suggestions.Count > 0, "Report must include suggestions.");

            var realtime = new RealtimeBattleSimulationService().Simulate(setup);
            Require(realtime.zones.Count >= 16, "Realtime battlefield must include Bermuda zones.");
            Require(realtime.snapshots.Count >= 120, "Realtime battlefield must include continuous snapshots.");
            Require(realtime.snapshots[0].teams.Count == 16, "Realtime battlefield must simulate 16 teams.");
            Require(realtime.snapshots.Exists(s => s.aliveTeamCount < 16), "Realtime battlefield must reduce alive team count over time.");
            Require(realtime.eventLog.Count > 0, "Realtime battlefield must output events.");

            var shareService = new ShareCardService();
            var trigger = shareService.BuildTrigger(result, report, setup.team, result.booyah);
            Require(trigger.triggerType != ShareTriggerType.None, "Share trigger must exist for a report highlight.");
            var shareCard = shareService.BuildCard(result, report, setup.team, trigger, ShareAspectRatio.Vertical9x16, ShareThemeType.Default, "Booyah Academy", "D", 0, "#RoadToBooyah");
            Require(shareCard != null, "Share card must be generated.");
            Require(!string.IsNullOrEmpty(shareCard.title), "Share card title must exist.");
            Require(shareCard.title == "Booyah Academy", "Share card must lead with club name.");
            Require(shareCard.statLines.Count >= 6, "Share card must include club and match stats.");
            var clubProfileCard = shareService.BuildClubProfileCard("Booyah Academy", "D", 0, 4, 1, 1, 80, 120, setup.team.players[0].displayName, ShareAspectRatio.Vertical9x16, ShareThemeType.Default, "#RoadToBooyah");
            Require(clubProfileCard != null && clubProfileCard.cardType == ShareCardType.ClubProfile, "Club profile share card must be generated.");
            var lineupCard = shareService.BuildClubLineupCard("Booyah Academy", "D", 0, "Alpha", "Ryan/突击 | Luca/狙击 | Mina/指挥 | Diego/支援", setup.team.players[0].displayName, ShareAspectRatio.Square1x1, ShareThemeType.Default, "#RoadToBooyah");
            Require(lineupCard != null && lineupCard.cardType == ShareCardType.ClubLineup, "Club lineup share card must be generated.");
            var trophyCard = shareService.BuildTrophyHonorCard("Booyah Academy", "D", 0, result.rank, report.headline, ShareAspectRatio.Vertical9x16, ShareThemeType.Default, "#RoadToBooyah");
            Require(trophyCard != null && trophyCard.cardType == ShareCardType.TrophyHonor, "Trophy honor share card must be generated.");
            var strongestPlayerCard = shareService.BuildStrongestPlayerCard("Booyah Academy", "D", 0, setup.team.players[0].displayName, "Elite", "Support", 86, "Stable carry", ShareAspectRatio.Vertical9x16, ShareThemeType.Default, "#RoadToBooyah");
            Require(strongestPlayerCard != null && strongestPlayerCard.cardType == ShareCardType.StrongestPlayer, "Strongest player share card must be generated.");
            var trophyWallCard = shareService.BuildTrophyWallCard("Booyah Academy", "D", 0, result.rank, 1, report.headline, ShareAspectRatio.Vertical9x16, ShareThemeType.Default, "#RoadToBooyah");
            Require(trophyWallCard != null && trophyWallCard.cardType == ShareCardType.TrophyWall, "Trophy wall share card must be generated.");
            var seasonSummaryCard = shareService.BuildSeasonSummaryCard("Booyah Academy", "D", 0, 1, 1, result.rank, 120, 80, report.headline, ShareAspectRatio.Vertical9x16, ShareThemeType.Default, "#RoadToBooyah");
            Require(seasonSummaryCard != null && seasonSummaryCard.cardType == ShareCardType.SeasonSummary, "Season summary share card must be generated.");
            var recruitLuckCard = shareService.BuildRecruitLuckCard("Booyah Academy", "D", 0, setup.team.players[0].displayName, "Elite", "Support", 4, 300, true, ShareAspectRatio.Square1x1, ShareThemeType.Default, "#RoadToBooyah");
            Require(recruitLuckCard != null && recruitLuckCard.cardType == ShareCardType.RecruitLuck, "Recruit luck share card must be generated.");

            var training = new TrainingService().Calculate(new TrainingSession
            {
                player = setup.team.players[0],
                trainingType = TrainingType.WeaponMastery,
                baseGainPerHour = 1f,
                facilityLevel = 1,
                hours = 2f
            });
            Require(training.gainedValue > 0f, "Training gain must be positive.");

            var club = new ClubState();
            Require(GetDemoTeamLimit(club) == 1, "D rating club must start with one team slot.");
            Require(GetDemoTeamLimit(new ClubState { reputation = 220, fans = 650 }) >= 2, "Higher rating club must unlock more team slots.");
            var owned = new List<PlayerData>(setup.team.players);
            var recruitmentService = new RecruitmentService();
            var offers = recruitmentService.RefreshOffers(club, owned);
            Require(offers.Count == 3, "Recruitment refresh must return three offers.");
            Require(offers[0].candidate != null, "Recruitment offer must include candidate data.");
            var recruitment = recruitmentService.TrySignOffer(club, owned, offers[0]);
            Require(!string.IsNullOrEmpty(recruitment.message), "Recruitment signing must return a message.");
            Require(owned.Count >= 5, "Recruitment signing must add a player when candidate is not owned.");

            var famousClub = new ClubState { reputation = 420 };
            var highReputationOffers = recruitmentService.RefreshOffers(famousClub, new List<PlayerData>());
            Require(highReputationOffers.Count == 3, "High reputation recruitment must still return three offers.");
            Require(highReputationOffers.Exists(o => o.candidate.rarity == PlayerRarity.Elite || o.candidate.rarity == PlayerRarity.Star),
                "High reputation recruitment must expose elite or star candidates.");

            var superStarClub = new ClubState { reputation = 520, tryoutTickets = 2 };
            var firstSuperStarOffers = recruitmentService.RefreshOffers(superStarClub, new List<PlayerData>());
            var secondSuperStarOffers = recruitmentService.RefreshOffers(superStarClub, new List<PlayerData>());
            Require(firstSuperStarOffers.Exists(o => o.candidate.rarity == PlayerRarity.SuperStar)
                    || secondSuperStarOffers.Exists(o => o.candidate.rarity == PlayerRarity.SuperStar),
                "Superstar reputation recruitment must expose superstar candidates.");

            IdleDemoAutomationSuite.RunOrThrow();
        }

        private static void Require(bool condition, string message)
        {
            if (!condition)
            {
                throw new InvalidOperationException(message);
            }
        }

        private static int GetDemoTeamLimit(ClubState club)
        {
            var score = club.reputation + club.fans / 4 + club.trophies * 120 + Math.Max(0, 16 - club.bestRank) * 18;
            if (score >= 900) return 5;
            if (score >= 620) return 4;
            if (score >= 380) return 3;
            if (score >= 180) return 2;
            return 1;
        }
    }
}

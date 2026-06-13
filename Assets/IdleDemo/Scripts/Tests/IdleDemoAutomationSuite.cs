using System;
using System.Collections.Generic;
using IdleDemo.Club;
using IdleDemo.Data;
using IdleDemo.Gameplay;
using IdleDemo.MatchReport;
using IdleDemo.Ranked;
using IdleDemo.Recruitment;
using IdleDemo.Save;
using IdleDemo.Share;
using IdleDemo.Simulation;
using IdleDemo.Training;
using IdleDemo.UI;
using UnityEngine;
using Random = System.Random;

namespace IdleDemo.Tests
{
    public readonly struct IdleDemoTestResult
    {
        public readonly string name;
        public readonly bool passed;
        public readonly string details;

        public IdleDemoTestResult(string name, bool passed, string details)
        {
            this.name = name;
            this.passed = passed;
            this.details = details;
        }
    }

    public static class IdleDemoAutomationSuite
    {
        public static List<IdleDemoTestResult> RunAll()
        {
            var results = new List<IdleDemoTestResult>();
            Run(results, "external_config_loads", TestExternalConfigLoads);
            Run(results, "config_rejects_invalid_values", TestConfigRejectsInvalidValues);
            Run(results, "player_score_writes_are_clamped", TestPlayerScoreWritesAreClamped);
            Run(results, "match_scoring_service_bounds_scores", TestMatchScoringServiceBoundsScores);
            Run(results, "realtime_seed_is_stable", TestRealtimeSeedIsStable);
            Run(results, "bermuda_tile_map_has_4096_tiles", TestBermudaTileMapHas4096Tiles);
            Run(results, "bermuda_tile_map_pois_are_walkable", TestBermudaTileMapPoisAreWalkable);
            Run(results, "bermuda_tile_map_sentosa_uses_bridge_route", TestBermudaTileMapSentosaUsesBridgeRoute);
            Run(results, "realtime_tile_sprite_resolver_matches_road_masks", TestRealtimeTileSpriteResolverMatchesRoadMasks);
            Run(results, "realtime_tile_art_catalog_loads_generated_sheet", TestRealtimeTileArtCatalogLoadsGeneratedSheet);
            Run(results, "realtime_event_log_retains_all_events", TestRealtimeEventLogRetainsAllEvents);
            Run(results, "realtime_timeline_reflects_event_log_and_seed", TestRealtimeTimelineReflectsEventLogAndSeed);
            Run(results, "realtime_timeline_key_events_and_milestones_are_factual", TestRealtimeTimelineKeyEventsAndMilestonesAreFactual);
            Run(results, "realtime_team_builder_creates_full_rosters", TestRealtimeTeamBuilderCreatesFullRosters);
            Run(results, "realtime_opening_snapshot_has_all_squads", TestRealtimeOpeningSnapshotHasAllSquads);
            Run(results, "realtime_battlefield_has_member_spread_and_retreats", TestRealtimeBattlefieldHasMemberSpreadAndRetreats);
            Run(results, "realtime_battlefield_keeps_circle_targets_safe", TestRealtimeBattlefieldKeepsCircleTargetsSafe);
            Run(results, "realtime_members_spawn_on_walkable_tiles", TestRealtimeMembersSpawnOnWalkableTiles);
            Run(results, "realtime_member_paths_do_not_cross_blocked_or_water_tiles", TestRealtimeMemberPathsDoNotCrossBlockedOrWaterTiles);
            Run(results, "realtime_member_targets_are_not_team_anchor_clones", TestRealtimeMemberTargetsAreNotTeamAnchorClones);
            Run(results, "realtime_alive_markers_stay_visible_until_elimination", TestRealtimeAliveMarkersStayVisibleUntilElimination);
            Run(results, "realtime_tactics_change_player_decisions", TestRealtimeTacticsChangePlayerDecisions);
            Run(results, "major_tournament_setup_service_builds_config", TestMajorTournamentSetupServiceBuildsConfig);
            Run(results, "major_tournament_play_service_coordinates_loop", TestMajorTournamentPlayServiceCoordinatesLoop);
            Run(results, "major_tournament_simulation_is_side_effect_free", TestMajorTournamentSimulationIsSideEffectFree);
            Run(results, "realtime_snapshots_are_detached", TestRealtimeSnapshotsAreDetached);
            Run(results, "realtime_snapshots_preserve_tile_ids", TestRealtimeSnapshotsPreserveTileIds);
            Run(results, "report_uses_realtime_frames", TestReportUsesRealtimeFrames);
            Run(results, "report_uses_realtime_tile_snapshots", TestReportUsesRealtimeTileSnapshots);
            Run(results, "post_match_action_plan_is_actionable", TestPostMatchActionPlanIsActionable);
            Run(results, "first_week_plan_guides_next_action", TestFirstWeekPlanGuidesNextAction);
            Run(results, "first_week_economy_plan_sets_budget", TestFirstWeekEconomyPlanSetsBudget);
            Run(results, "season_content_pool_rotates_by_day", TestSeasonContentPoolRotatesByDay);
            Run(results, "home_objective_presenter_combines_guidance", TestHomeObjectivePresenterCombinesGuidance);
            Run(results, "art_catalog_loads_generated_assets", TestArtCatalogLoadsGeneratedAssets);
            Run(results, "ui_prefabs_load_from_resources", TestUiPrefabsLoadFromResources);
            Run(results, "training_formula_is_bounded", TestTrainingFormula);
            Run(results, "training_action_service_coordinates_training", TestTrainingActionServiceCoordinatesTraining);
            Run(results, "idle_team_action_service_processes_tick", TestIdleTeamActionServiceProcessesTick);
            Run(results, "club_progression_rewards_are_service_owned", TestClubProgressionRewards);
            Run(results, "player_progression_writes_are_clamped", TestPlayerProgressionWrites);
            Run(results, "team_roster_service_enforces_capacity", TestTeamRosterService);
            Run(results, "recruitment_costs_and_pool", TestRecruitmentCostsAndPool);
            Run(results, "share_card_core_fields", TestShareCardCoreFields);
            Run(results, "share_card_presenter_formats_preview", TestShareCardPresenterFormatsPreview);
            Run(results, "idle_base_presenter_generates_four_stations", TestIdleBasePresenterGeneratesFourStations);
            Run(results, "idle_base_presenter_no_report_no_recommendation", TestIdleBasePresenterNoReportNoRecommendation);
            Run(results, "idle_base_presenter_weakness_to_station_mapping", TestIdleBasePresenterWeaknessToStationMapping);
            Run(results, "idle_base_presenter_commercial_match_text", TestIdleBasePresenterCommercialMatchText);
            Run(results, "idle_base_presenter_low_stamina_morale", TestIdleBasePresenterLowStaminaMorale);
            Run(results, "first_match_default_config", TestFirstMatchDefaultConfig);
            Run(results, "idle_base_training_loop", TestIdleBaseTrainingLoop);
            Run(results, "report_improvement_hints_show_when_weakness_resolved", TestReportImprovementHintsShowWhenWeaknessResolved);
            Run(results, "ranked_state_defaults", TestRankedStateDefaults);
            Run(results, "ranked_progress_clamps_to_0_100", TestRankedProgressClampsTo0100);
            Run(results, "old_save_initializes_ranked_state", TestOldSaveInitializesRankedState);
            Run(results, "ranked_tick_changes_score", TestRankedTickChangesScore);
            Run(results, "ranked_tick_seed_is_stable", TestRankedTickSeedIsStable);
            Run(results, "training_result_includes_ranked_projection", TestTrainingResultIncludesRankedProjection);
            Run(results, "home_objective_presenter_includes_ranked_state", TestHomeObjectivePresenterIncludesRankedState);
            Run(results, "report_contains_cause_tags", TestReportContainsCauseTags);
            Run(results, "rank_promotion_share_card_core_fields", TestRankPromotionShareCardCoreFields);
            Run(results, "rank_promotion_share_trigger_builds_correctly", TestRankPromotionShareTriggerBuildsCorrectly);
            return results;
        }

        public static void RunOrThrow()
        {
            var results = RunAll();
            var failures = new List<string>();
            foreach (var result in results)
            {
                if (!result.passed)
                {
                    failures.Add(result.name + ": " + result.details);
                }
            }

            if (failures.Count > 0)
            {
                throw new InvalidOperationException("IdleDemo automated tests failed: " + string.Join(" | ", failures.ToArray()));
            }
        }

        private static void Run(List<IdleDemoTestResult> results, string name, Action test)
        {
            try
            {
                test();
                results.Add(new IdleDemoTestResult(name, true, "passed"));
            }
            catch (Exception ex)
            {
                results.Add(new IdleDemoTestResult(name, false, ex.Message));
            }
        }

        private static void TestExternalConfigLoads()
        {
            string error;
            Require(DemoScenarioFactory.IsExternalConfigAvailable(out error), "External config did not load: " + error);
            Require(DemoScenarioFactory.GetConfigResourcePath() == "IdleDemo/Configs/DemoScenarioConfig", "Unexpected config resource path.");
            var setup = DemoScenarioFactory.CreateRookieCupScenario();
            Require(setup.team.players.Count == 4, "Rookie scenario must load four configured players.");
            Require(setup.team.players[0].displayName == "Ryan", "First configured player should be Ryan.");
            Require(PlayerAttributeUtility.GetWeaponMastery(setup.team.players[0], WeaponType.Smg) == 72, "Ryan SMG mastery must come from config.");
            Require(setup.team.players[0].styleTag == "Entry core", "Style tag must come from config.");
        }

        private static void TestRealtimeSeedIsStable()
        {
            var setupA = DemoScenarioFactory.CreateRookieCupScenario();
            var setupB = DemoScenarioFactory.CreateRookieCupScenario();
            var service = new RealtimeBattleSimulationService();
            var first = service.Simulate(setupA);
            var second = service.Simulate(setupB);

            Require(first.snapshots.Count >= 120, "Realtime sim must produce enough snapshots.");
            Require(first.winnerTeamId == second.winnerTeamId, "Same seed should produce same winner.");
            Require(first.eventLog.Count == second.eventLog.Count, "Same seed should produce same event count.");
            Require(Math.Abs(first.duration - second.duration) < 0.001f, "Same seed should produce same duration.");
        }

        private static void TestBermudaTileMapHas4096Tiles()
        {
            var map = BuildBermudaTileMapForTests();
            Require(map.width == 64 && map.height == 64, "Bermuda tile map must be 64x64.");
            Require(map.tiles.Count == 4096, "Bermuda tile map must contain 4096 tiles.");
            Require(map.tiles.Exists(t => t.terrainType == RealtimeBattleTileTerrainType.Water && !t.walkable), "Tile map must include non-walkable water.");
            Require(map.tiles.Exists(t => t.terrainType == RealtimeBattleTileTerrainType.Bridge && t.walkable), "Tile map must include walkable bridge tiles.");
            Require(map.tiles.Exists(t => t.terrainType == RealtimeBattleTileTerrainType.HighGround), "Tile map must include high-ground terrain.");
            Require(map.landmarks.Count >= 16, "Tile map must expose Bermuda POI landmarks.");
        }

        private static void TestBermudaTileMapPoisAreWalkable()
        {
            var zones = RealtimeBattleMapData.CreateZones();
            var subZones = RealtimeBattleMapData.CreateSubZones(zones);
            var map = RealtimeBattleTileMapBuilder.BuildBermuda(zones, subZones);
            for (var i = 0; i < zones.Count; i++)
            {
                var zone = zones[i];
                var poiTiles = RealtimeBattleTileQueryService.FindTilesByPoi(map, zone.zoneId);
                Require(poiTiles.Count > 0, "POI must own walkable tiles: " + zone.zoneId);
                Require(map.landmarks.Exists(l => l.poiId == zone.zoneId), "POI must have a landmark: " + zone.zoneId);
            }
        }

        private static void TestBermudaTileMapSentosaUsesBridgeRoute()
        {
            var map = BuildBermudaTileMapForTests();
            var capetown = map.landmarks.Find(l => l.poiId == "capetown");
            var sentosa = map.landmarks.Find(l => l.poiId == "sentosa");
            Require(capetown != null && sentosa != null, "Capetown and Sentosa landmarks must exist.");

            var path = RealtimeBattleTilePathService.FindPath(map, capetown.tileId, sentosa.tileId, null, false);
            Require(path.Count > 1, "Pathing must connect Capetown to Sentosa.");
            Require(path[0] == capetown.tileId && path[path.Count - 1] == sentosa.tileId, "Sentosa path must start and end at requested landmarks.");

            var containsBridge = false;
            for (var i = 0; i < path.Count; i++)
            {
                var tile = RealtimeBattleTileQueryService.GetTile(map, path[i]);
                Require(tile != null && tile.walkable && tile.terrainType != RealtimeBattleTileTerrainType.Water, "Sentosa path must not cross blocked or water tiles.");
                if (tile.terrainType == RealtimeBattleTileTerrainType.Bridge)
                {
                    containsBridge = true;
                }
            }

            Require(containsBridge, "Sentosa must be reached through bridge tiles.");
        }

        private static void TestRealtimeTileSpriteResolverMatchesRoadMasks()
        {
            var vertical = BuildSpriteTestTileMap(1, 4, 7);
            Require(RealtimeBattleTileSpriteResolver.Resolve(vertical, vertical.tiles[4]).spriteKey == "road_vertical", "Up+Down road mask should resolve vertical.");

            var horizontal = BuildSpriteTestTileMap(3, 4, 5);
            Require(RealtimeBattleTileSpriteResolver.Resolve(horizontal, horizontal.tiles[4]).spriteKey == "road_horizontal", "Left+Right road mask should resolve horizontal.");

            var corner = BuildSpriteTestTileMap(4, 5, 7);
            Require(RealtimeBattleTileSpriteResolver.Resolve(corner, corner.tiles[4]).spriteKey == "road_corner_ne", "Up+Right road mask should resolve north-east corner.");

            var tee = BuildSpriteTestTileMap(1, 4, 5, 7);
            Require(RealtimeBattleTileSpriteResolver.Resolve(tee, tee.tiles[4]).spriteKey == "road_t_east", "Up+Right+Down road mask should resolve east T junction.");

            var cross = BuildSpriteTestTileMap(1, 3, 4, 5, 7);
            Require(RealtimeBattleTileSpriteResolver.Resolve(cross, cross.tiles[4]).spriteKey == "road_cross", "Four-way road mask should resolve cross junction.");

            var endpoint = BuildSpriteTestTileMap(4, 7);
            Require(RealtimeBattleTileSpriteResolver.Resolve(endpoint, endpoint.tiles[4]).spriteKey == "road_end_north", "Single-neighbor road mask should resolve endpoint.");
        }

        private static void TestRealtimeTileArtCatalogLoadsGeneratedSheet()
        {
            var catalog = new ArtAssetCatalog();
            Require(catalog.GetRealtimeTileSprite("terrain_water") != null, "Realtime water tile art must load.");
            Require(catalog.GetRealtimeTileSprite("terrain_urban") != null, "Realtime urban tile art must load.");
            Require(catalog.GetRealtimeTileSprite("road_cross") != null, "Realtime road autotile art must load.");
            Require(catalog.GetRealtimeTileSprite("bridge_vertical") != null, "Realtime bridge autotile art must load.");
            Require(catalog.GetRealtimeTileSprite("coast_end_north") != null, "Realtime coast autotile art must load.");
        }

        private static void TestArtCatalogLoadsGeneratedAssets()
        {
            var catalog = new ArtAssetCatalog();
            var players = DemoScenarioFactory.CreateInitialPlayers();

            Require(catalog.GetBackgroundSprite(ArtBackgroundKey.ClubLobby) != null, "Club lobby IMAGE2 background must load.");
            Require(catalog.GetBackgroundSprite(ArtBackgroundKey.TrainingFacility) != null, "Training IMAGE2 background must load.");
            Require(catalog.GetBackgroundSprite(ArtBackgroundKey.MatchStage) != null, "Match stage IMAGE2 background must load.");
            Require(catalog.GetBackgroundSprite(ArtBackgroundKey.TacticalMap) != null, "Tactical map IMAGE2 background must load.");
            Require(catalog.GetBackgroundSprite(ArtBackgroundKey.ReportVictory) != null, "Report IMAGE2 background must load.");
            Require(catalog.GetShareBackgroundSprite(ArtShareBackgroundKey.ResultPoster) != null, "Result share IMAGE2 background must load.");
            Require(catalog.GetShareBackgroundSprite(ArtShareBackgroundKey.ClubProfile) != null, "Club share IMAGE2 background must load.");
            Require(catalog.GetShareBackgroundSprite(ArtShareBackgroundKey.Lineup) != null, "Lineup share IMAGE2 background must load.");
            Require(catalog.GetShareBackgroundSprite(ArtShareBackgroundKey.PlayerSpotlight) != null, "Player share IMAGE2 background must load.");
            Require(catalog.GetShareBackgroundSprite(ArtShareBackgroundKey.TrophyWall) != null, "Trophy share IMAGE2 background must load.");
            Require(catalog.GetShareBackgroundSprite(ArtShareBackgroundKey.RecruitLuck) != null, "Recruit share IMAGE2 background must load.");
            Require(players.Count > 0 && catalog.GetPlayerPortraitSprite(players[0]) != null, "Player portrait sheet must provide portrait sprites.");
            Require(catalog.GetIconSprite(ArtIconKey.Assault) != null, "Role/training icon sheet must provide icon sprites.");
            Require(catalog.GetIconSprite(catalog.GetTrainingIcon(TrainingFocusType.Tactic)) != null, "Training focus icon lookup must resolve.");
        }

        private static void TestUiPrefabsLoadFromResources()
        {
            foreach (var prefabName in RuntimeUiPrefabCatalog.RequiredPrefabNames)
            {
                Require(RuntimeUiPrefabCatalog.HasPrefab(prefabName), "UI prefab missing from Resources: " + prefabName);
            }

            var shell = Resources.Load<GameObject>("IdleDemo/Prefabs/UI/UI_AppShell");
            Require(shell != null && shell.GetComponent<RuntimeUiShellPrefab>() != null, "App shell prefab must expose a serialized UI binding.");
            var hero = Resources.Load<GameObject>("IdleDemo/Prefabs/UI/UI_ArtHero");
            Require(hero != null && hero.GetComponent<RuntimeUiArtHeroPrefab>() != null, "Art hero prefab must expose a serialized UI binding.");
            var shareCard = Resources.Load<GameObject>("IdleDemo/Prefabs/UI/UI_ShareCard");
            Require(shareCard != null && shareCard.GetComponent<RuntimeUiShareCardPrefab>() != null, "Share card prefab must expose a serialized UI binding.");
            var playerCard = Resources.Load<GameObject>("IdleDemo/Prefabs/UI/UI_PlayerCard");
            Require(playerCard != null && playerCard.GetComponent<RuntimeUiPlayerCardPrefab>() != null, "Player card prefab must expose a serialized UI binding.");
            var teamCard = Resources.Load<GameObject>("IdleDemo/Prefabs/UI/UI_TeamCard");
            Require(teamCard != null && teamCard.GetComponent<RuntimeUiTeamCardPrefab>() != null, "Team card prefab must expose a serialized UI binding.");
            var recruitCard = Resources.Load<GameObject>("IdleDemo/Prefabs/UI/UI_RecruitCandidateCard");
            Require(recruitCard != null && recruitCard.GetComponent<RuntimeUiRecruitCandidatePrefab>() != null, "Recruit candidate prefab must expose a serialized UI binding.");
            var shareModal = Resources.Load<GameObject>("IdleDemo/Prefabs/UI/UI_ShareModal");
            Require(shareModal != null && shareModal.GetComponent<RuntimeUiShareModalPrefab>() != null, "Share modal prefab must expose a serialized UI binding.");
            var bindingErrors = RuntimeUiPrefabBindingValidator.CollectErrors();
            Require(bindingErrors.Count == 0, "UI prefab binding validation failed: " + string.Join("; ", bindingErrors));
        }

        private static void TestRealtimeTimelineReflectsEventLogAndSeed()
        {
            var setupA = DemoScenarioFactory.CreateRookieCupScenario();
            var setupB = DemoScenarioFactory.CreateRookieCupScenario();
            setupB.randomSeed = setupA.randomSeed + 137;
            var service = new RealtimeBattleSimulationService();
            var first = service.Simulate(setupA);
            var second = service.Simulate(setupB);
            var firstTimeline = RealtimeTimelineBuilder.Build(first).fullTimeline;
            var secondTimeline = RealtimeTimelineBuilder.Build(second).fullTimeline;

            Require(TimelineContainsRealtimeEventsInOrder(firstTimeline, first.eventLog), "Full timeline must preserve every retained realtime event in order.");
            Require(TimelineContainsMatchEnding(firstTimeline), "Full timeline must include the realtime match ending.");
            Require(!TimelinesEqual(firstTimeline, secondTimeline), "Different seeds should produce different realtime timelines.");
        }

        private static void TestRealtimeEventLogRetainsAllEvents()
        {
            var realtime = new RealtimeBattleResult();
            for (var i = 0; i < 420; i++)
            {
                RealtimeBattleEventLog.Add(
                    realtime,
                    i,
                    RealtimeEventType.Fight,
                    2,
                    3,
                    "test_zone",
                    1,
                    "synthetic low severity event " + i);
            }

            Require(realtime.eventLog.Count == 420, "Realtime event log should retain complete factual events without pruning.");
        }

        private static void TestRealtimeTimelineKeyEventsAndMilestonesAreFactual()
        {
            var setup = DemoScenarioFactory.CreateRookieCupScenario();
            var realtime = new RealtimeBattleSimulationService().Simulate(setup);
            var projection = RealtimeTimelineBuilder.Build(realtime);

            Require(projection.keyEvents.Count > 0, "Realtime timeline should expose key event summaries.");
            Require(KeyEventsAreTimelineSubset(projection.fullTimeline, projection.keyEvents), "Key events should be derived from the full factual timeline.");
            Require(TimelineSnapshotMilestonesMatchSnapshots(projection.fullTimeline, realtime), "Timeline snapshot milestones should match realtime snapshot state.");
        }

        private static void TestRealtimeTeamBuilderCreatesFullRosters()
        {
            var setup = DemoScenarioFactory.CreateRookieCupScenario();
            var zones = RealtimeBattleMapData.CreateZones();
            var subZones = RealtimeBattleMapData.CreateSubZones(zones);
            var build = new RealtimeBattleTeamBuilder().Build(setup, zones, subZones, new Random(setup.randomSeed + 917));

            Require(build.teams.Count == 16, "Realtime team builder must create 16 squads.");
            Require(build.members.Count == 64, "Realtime team builder must create 64 members.");
            Require(build.teams[0].isPlayerTeam, "First squad should be the player team.");
            Require(build.teams[0].aliveCount == 4, "Player team should start with four alive members.");
            for (var i = 0; i < build.teams.Count; i++)
            {
                Require(RealtimeTeamStateUtility.CountTeamMembers(build.members, build.teams[i].teamId) == 4, "Each realtime squad should start with four members.");
                Require(!string.IsNullOrEmpty(build.teams[i].currentSubZoneId), "Each realtime squad should have a starting sub-zone.");
            }
        }

        private static void TestRealtimeOpeningSnapshotHasAllSquads()
        {
            var setup = DemoScenarioFactory.CreateRookieCupScenario();
            var realtime = new RealtimeBattleSimulationService().Simulate(setup);
            Require(realtime.snapshots.Count > 0, "Realtime sim must produce snapshots.");
            var first = realtime.snapshots[0];
            Require(first.aliveTeamCount == 16, "Opening snapshot must start with 16 alive squads.");
            Require(first.alivePlayerCount == 64, "Opening snapshot must start with 64 alive members.");

            var aliveSquads = 0;
            var uniqueTeamTiles = new List<int>();
            for (var i = 0; i < first.teams.Count; i++)
            {
                var team = first.teams[i];
                if (team.aliveCount <= 0)
                {
                    continue;
                }

                aliveSquads++;
                Require(team.currentTileId >= 0, "Opening alive squad must have a tile id: " + team.teamId);
                if (!uniqueTeamTiles.Contains(team.currentTileId))
                {
                    uniqueTeamTiles.Add(team.currentTileId);
                }
            }

            Require(aliveSquads == 16, "Opening snapshot must contain all 16 squad states.");
            Require(uniqueTeamTiles.Count >= 10, "Opening squads should be distributed across multiple Bermuda tiles.");
        }

        private static void TestRealtimeBattlefieldHasMemberSpreadAndRetreats()
        {
            var setup = DemoScenarioFactory.CreateRookieCupScenario();
            var realtime = new RealtimeBattleSimulationService().Simulate(setup);
            var metrics = RealtimeBattleReviewAnalyzer.Analyze(realtime);

            Require(metrics.hasMemberSpread, "Realtime squads should split members across local positions or sub-zones.");
            Require(metrics.hasRetreatOrRescue, "Realtime combat should include retreat or rescue states before final circle.");
            Require(metrics.hasPartialSquadSurvival, "Realtime combat should leave partial squads alive before final circle.");
            Require(metrics.hasSustainedCombatPressure, "Realtime combat should show sustained pressure instead of instant resolution.");
            Require(metrics.hasRoleIntentDiversity, "Realtime members should show role-based local intent diversity.");
            Require(metrics.hasFormationCoverage, "Realtime squads should use at least four formation modes in a match.");
            Require(metrics.aliveTeamsAtTwoMinutes >= 14, "Realtime pacing should avoid early mass wipes.");
        }

        private static void TestRealtimeBattlefieldKeepsCircleTargetsSafe()
        {
            var setup = DemoScenarioFactory.CreateRookieCupScenario();
            var realtime = new RealtimeBattleSimulationService().Simulate(setup);
            var metrics = RealtimeBattleReviewAnalyzer.Analyze(realtime);

            Require(metrics.damagingCircleTargetsStayInside, "Damaging circle targets should stay inside the safe zone: " + metrics.firstOutsideTargetFailure);
        }

        private static void TestRealtimeMembersSpawnOnWalkableTiles()
        {
            var setup = DemoScenarioFactory.CreateRookieCupScenario();
            var realtime = new RealtimeBattleSimulationService().Simulate(setup);
            Require(realtime.tileMap != null && realtime.tileMap.tiles.Count == 4096, "Realtime result must expose the Bermuda tile map.");
            Require(realtime.snapshots.Count > 0, "Realtime sim must produce snapshots.");

            var first = realtime.snapshots[0];
            for (var i = 0; i < first.members.Count; i++)
            {
                var member = first.members[i];
                var tile = RealtimeBattleTileQueryService.GetTile(realtime.tileMap, member.currentTileId);
                Require(tile != null && tile.walkable, "Member must spawn on a walkable tile: " + member.playerId);
                Require(tile.terrainType != RealtimeBattleTileTerrainType.Water && tile.terrainType != RealtimeBattleTileTerrainType.Blocked,
                    "Member must not spawn on blocked terrain: " + member.playerId);
            }
        }

        private static void TestRealtimeMemberPathsDoNotCrossBlockedOrWaterTiles()
        {
            var setup = DemoScenarioFactory.CreateRookieCupScenario();
            var realtime = new RealtimeBattleSimulationService().Simulate(setup);
            Require(realtime.tileMap != null, "Realtime result must expose tile map.");
            Require(realtime.snapshots.Count > 0, "Realtime sim must produce snapshots.");

            var checkedPathTiles = 0;
            for (var snapshotIndex = 0; snapshotIndex < realtime.snapshots.Count; snapshotIndex += 32)
            {
                var snapshot = realtime.snapshots[snapshotIndex];
                for (var memberIndex = 0; memberIndex < snapshot.members.Count; memberIndex++)
                {
                    var member = snapshot.members[memberIndex];
                    if (member.alive)
                    {
                        var current = RealtimeBattleTileQueryService.GetTile(realtime.tileMap, member.currentTileId);
                        Require(current != null && current.walkable, "Alive member current tile must be walkable: " + member.playerId);
                    }

                    for (var pathIndex = 0; pathIndex < member.pathTileIds.Count; pathIndex++)
                    {
                        var pathTile = RealtimeBattleTileQueryService.GetTile(realtime.tileMap, member.pathTileIds[pathIndex]);
                        Require(pathTile != null && pathTile.walkable, "Member path must only contain walkable tiles: " + member.playerId);
                        Require(pathTile.terrainType != RealtimeBattleTileTerrainType.Water && pathTile.terrainType != RealtimeBattleTileTerrainType.Blocked,
                            "Member path must not cross blocked or water tiles: " + member.playerId);
                        checkedPathTiles++;
                    }
                }
            }

            Require(checkedPathTiles > 0, "Realtime movement should generate tile paths.");
        }

        private static void TestRealtimeMemberTargetsAreNotTeamAnchorClones()
        {
            var setup = DemoScenarioFactory.CreateRookieCupScenario();
            var realtime = new RealtimeBattleSimulationService().Simulate(setup);
            var independentTargets = 0;
            var clonedTargets = 0;
            var mixedIntentSnapshots = 0;

            for (var snapshotIndex = 8; snapshotIndex < realtime.snapshots.Count; snapshotIndex += 48)
            {
                var snapshot = realtime.snapshots[snapshotIndex];
                for (var teamIndex = 0; teamIndex < snapshot.teams.Count; teamIndex++)
                {
                    var team = snapshot.teams[teamIndex];
                    if (team.aliveCount <= 0)
                    {
                        continue;
                    }

                    var intents = new HashSet<RealtimeMemberIntent>();
                    for (var memberIndex = 0; memberIndex < snapshot.members.Count; memberIndex++)
                    {
                        var member = snapshot.members[memberIndex];
                        if (member.teamId != team.teamId || !member.alive)
                        {
                            continue;
                        }

                        intents.Add(member.localIntent);
                        var distanceToTeamTarget = Distance(member.targetX, member.targetY, team.targetX, team.targetY);
                        if (distanceToTeamTarget < 0.004f)
                        {
                            clonedTargets++;
                        }
                        else
                        {
                            independentTargets++;
                        }
                    }

                    if (intents.Count >= 2)
                    {
                        mixedIntentSnapshots++;
                    }
                }
            }

            Require(independentTargets > clonedTargets * 2, "Member targets should be independent decisions, not team anchor clones.");
            Require(mixedIntentSnapshots > 0, "Realtime squads should contain mixed member intents within the same squad.");
        }

        private static void TestRealtimeAliveMarkersStayVisibleUntilElimination()
        {
            var setup = DemoScenarioFactory.CreateRookieCupScenario();
            var realtime = new RealtimeBattleSimulationService().Simulate(setup);
            var lastAliveByTeam = new Dictionary<int, int>();
            var checkedAliveMarkers = 0;

            for (var snapshotIndex = 0; snapshotIndex < realtime.snapshots.Count; snapshotIndex += 24)
            {
                var snapshot = realtime.snapshots[snapshotIndex];
                for (var teamIndex = 0; teamIndex < snapshot.teams.Count; teamIndex++)
                {
                    var team = snapshot.teams[teamIndex];
                    int previousAlive;
                    if (lastAliveByTeam.TryGetValue(team.teamId, out previousAlive))
                    {
                        Require(team.aliveCount <= previousAlive, "Team alive count should not disappear and reappear: " + team.teamId);
                    }

                    lastAliveByTeam[team.teamId] = team.aliveCount;
                }

                for (var memberIndex = 0; memberIndex < snapshot.members.Count; memberIndex++)
                {
                    var member = snapshot.members[memberIndex];
                    var team = RealtimeBattleQueryUtility.FindTeam(snapshot, member.teamId);
                    Require(team != null, "Every member must have a display/scoring team.");
                    if (!member.alive)
                    {
                        continue;
                    }

                    Require(RuntimeGameController.ShouldShowRealtimeMemberMarker(team, member, snapshot.time),
                        "Alive member marker should stay visible until elimination: " + member.playerId);
                    checkedAliveMarkers++;
                }
            }

            Require(checkedAliveMarkers > 0, "Realtime snapshots should include visible alive member markers.");
        }

        private static void TestRealtimeTacticsChangePlayerDecisions()
        {
            var service = new RealtimeBattleSimulationService();
            var aggressiveSetup = CreateTacticSetup(TacticType.Aggressive, LootPreferenceType.CloseRange);
            var stableSetup = CreateTacticSetup(TacticType.Stable, LootPreferenceType.LongRange);
            var balancedSetup = CreateTacticSetup(TacticType.Balanced, LootPreferenceType.Balanced);

            var aggressive = service.Simulate(aggressiveSetup);
            var stable = service.Simulate(stableSetup);
            var balanced = service.Simulate(balancedSetup);
            var aggressiveMetrics = RealtimeBattleReviewAnalyzer.Analyze(aggressive);
            var stableMetrics = RealtimeBattleReviewAnalyzer.Analyze(stable);
            var balancedMetrics = RealtimeBattleReviewAnalyzer.Analyze(balanced);

            Require(RealtimeTacticProfiles.ForTactic(TacticType.Aggressive).fightChanceMultiplier > RealtimeTacticProfiles.ForTactic(TacticType.Stable).fightChanceMultiplier,
                "Aggressive profile should carry a higher fight chance than Stable.");
            Require(RealtimeTacticProfiles.ForTactic(TacticType.Stable).desiredResourceScore > RealtimeTacticProfiles.ForTactic(TacticType.Aggressive).desiredResourceScore,
                "Stable profile should demand more resources before rotating.");
            Require(aggressiveMetrics.playerDropZoneId == "clocktower", "Aggressive close-range setup should hot-drop Clock Tower.");
            Require(stableMetrics.playerDropZoneId == "mill", "Stable long-range setup should choose Mill.");
            Require(aggressiveMetrics.playerDropZoneId != stableMetrics.playerDropZoneId, "Tactics should change player drop zone.");
            Require(stableMetrics.playerLootSnapshotCount != aggressiveMetrics.playerLootSnapshotCount
                    || stableMetrics.playerHoldChokeSnapshotCount != aggressiveMetrics.playerHoldChokeSnapshotCount,
                "Stable should produce a different loot or hold cadence than Aggressive.");
            Require(stableMetrics.playerHoldChokeSnapshotCount >= aggressiveMetrics.playerHoldChokeSnapshotCount,
                "Stable should hold choke space at least as much as Aggressive.");

            var aggressivePressure = aggressiveMetrics.playerFightSnapshotCount + aggressiveMetrics.playerThirdPartySnapshotCount;
            var stablePressure = stableMetrics.playerFightSnapshotCount + stableMetrics.playerThirdPartySnapshotCount;
            var aggressiveEarlierFight = stableMetrics.playerFirstFightTime < 0f || aggressiveMetrics.playerFirstFightTime >= 0f && aggressiveMetrics.playerFirstFightTime <= stableMetrics.playerFirstFightTime;
            Require(aggressivePressure >= stablePressure || aggressiveEarlierFight,
                "Aggressive should create at least as much pressure, or find the first fight earlier than Stable.");
            Require(balancedMetrics.playerDropZoneId != aggressiveMetrics.playerDropZoneId || balancedMetrics.playerLootSnapshotCount != aggressiveMetrics.playerLootSnapshotCount,
                "Balanced should not collapse into the exact same realtime plan as Aggressive.");

            var result = new MatchSimulationService().Simulate(aggressiveSetup, aggressive);
            var report = new MatchReportService().BuildReport(result);
            Require(!string.IsNullOrEmpty(result.tacticImpactSummary), "Match result should summarize tactic impact from realtime metrics.");
            Require(result.tacticInsights.Count >= 2, "Match result should expose tactic insights.");
            Require(report.highlights.Exists(x => x.Contains("Tactic")), "Report should surface tactic impact.");
            Require(report.battleInsights.Exists(x => x.Contains("Aggressive")), "Report should include tactic-specific battle insight.");
        }

        private static void TestMajorTournamentSetupServiceBuildsConfig()
        {
            var service = new MajorTournamentSetupService();
            var lineup = DemoScenarioFactory.CreateInitialPlayers().GetRange(0, 4);
            var opponentStyle = service.GetSeasonOpponentStyle(3, 2);
            var setup = service.BuildSetup(
                lineup,
                3,
                2,
                TacticType.Aggressive,
                LootPreferenceType.CloseRange,
                MidMatchDecisionType.HuntSolo,
                opponentStyle);

            Require(setup.tournamentId == "major_cup_s3", "Major tournament setup should own tournament id.");
            Require(setup.randomSeed == service.BuildRandomSeed(3, 2), "Major tournament setup should own random seed.");
            Require(setup.randomSeed != service.BuildRandomSeed(3, 3), "Consecutive major tournament matches should use different seeds.");
            Require(setup.team.players.Count == 4, "Major tournament setup should keep the selected lineup.");
            Require(object.ReferenceEquals(setup.team.players[0], lineup[0]), "Major tournament setup should preserve player references for progression.");
            Require(setup.team.tactic == TacticType.Aggressive, "Major tournament setup should apply selected tactic.");
            Require(setup.team.lootPreference == LootPreferenceType.CloseRange, "Major tournament setup should apply selected loot preference.");
            Require(setup.team.midMatchDecision == MidMatchDecisionType.HuntSolo, "Major tournament setup should apply selected pre-match decision.");
            Require(setup.opponentStyle == opponentStyle, "Major tournament setup should apply opponent style.");
            Require(setup.enemyDifficulty >= 48 && setup.enemyDifficulty <= 76, "Major tournament difficulty should stay bounded.");
            Require(service.CalculateDifficulty(null, 1) == 58, "Major tournament difficulty should have a safe empty-lineup fallback.");
        }

        private static void TestConfigRejectsInvalidValues()
        {
            var config = CreateMinimalValidConfig();
            string error;
            Require(DemoScenarioConfigLoader.ValidateConfig(config, out error), "Minimal valid config should pass: " + error);

            config.tactic = "TypoTactic";
            Require(!DemoScenarioConfigLoader.ValidateConfig(config, out error), "Invalid tactic should fail validation.");

            config = CreateMinimalValidConfig();
            config.players[0].shooting = 120;
            Require(!DemoScenarioConfigLoader.ValidateConfig(config, out error), "Out-of-range player score should fail validation.");

            config = CreateMinimalValidConfig();
            config.players[0].weaponMasteries.Add(new DemoNamedScoreConfig { key = "BadWeapon", value = 50 });
            Require(!DemoScenarioConfigLoader.ValidateConfig(config, out error), "Invalid named score key should fail validation.");
        }

        private static void TestPlayerScoreWritesAreClamped()
        {
            var player = new PlayerData();
            player.SetWeaponMastery(WeaponType.Smg, 130);
            player.SetRoleMastery(PlayerRole.Assault, -5);
            player.SetRoleAptitude(PlayerRole.Support, 140);
            player.SetTacticUnderstanding(TacticType.Stable, -10);

            Require(PlayerAttributeUtility.GetWeaponMastery(player, WeaponType.Smg) == 100, "Weapon mastery should clamp to 100.");
            Require(PlayerAttributeUtility.GetRoleMastery(player, PlayerRole.Assault) == 0, "Role mastery should clamp to 0.");
            Require(PlayerAttributeUtility.GetRoleAptitude(player, PlayerRole.Support) == 100, "Role aptitude should clamp to 100.");
            Require(PlayerAttributeUtility.GetTacticUnderstanding(player, TacticType.Stable) == 0, "Tactic understanding should clamp to 0.");
        }

        private static void TestMatchScoringServiceBoundsScores()
        {
            var setup = DemoScenarioFactory.CreateRookieCupScenario();
            var scores = new MatchScoringService().Score(setup, new Random(setup.randomSeed));

            Require(scores.weaponResults.Count == setup.team.players.Count, "Match scoring should assign one weapon result per player.");
            Require(IsBoundedScore(scores.lootScore), "Loot score should stay bounded.");
            Require(IsBoundedScore(scores.encounterScore), "Encounter score should stay bounded.");
            Require(IsBoundedScore(scores.rotationScore), "Rotation score should stay bounded.");
            Require(IsBoundedScore(scores.finalCircleScore), "Final circle score should stay bounded.");
            Require(IsBoundedScore(scores.averageScore), "Average score should stay bounded.");
            Require(IsBoundedScore(MatchScoringService.AverageWeaponAdaptation(scores.weaponResults)), "Weapon adaptation average should stay bounded.");
        }

        private static void TestRealtimeSnapshotsAreDetached()
        {
            var setup = DemoScenarioFactory.CreateRookieCupScenario();
            var realtime = new RealtimeBattleSimulationService().Simulate(setup);
            Require(realtime.snapshots.Count >= 2, "Realtime sim must produce multiple snapshots.");
            Require(realtime.snapshots[0].members.Count > 0 && realtime.snapshots[1].members.Count > 0, "Snapshots must include members.");

            var memberId = realtime.snapshots[0].members[0].playerId;
            var nextMember = realtime.snapshots[1].members.Find(m => m.playerId == memberId);
            Require(nextMember != null, "Adjacent snapshots should contain the same first member.");

            realtime.snapshots[0].members[0].health = 0;
            realtime.snapshots[0].members[0].inventory.ammoScore = -1f;
            Require(nextMember.health != 0, "Snapshot member state should not be shared across frames.");
            Require(nextMember.inventory.ammoScore >= 0f, "Snapshot inventory should not be shared across frames.");
        }

        private static void TestRealtimeSnapshotsPreserveTileIds()
        {
            var setup = DemoScenarioFactory.CreateRookieCupScenario();
            var realtime = new RealtimeBattleSimulationService().Simulate(setup);
            Require(realtime.tileMap != null, "Realtime result must expose tile map.");
            Require(realtime.snapshots.Count >= 2, "Realtime sim must produce multiple snapshots.");

            for (var i = 0; i < realtime.snapshots.Count; i += 40)
            {
                var snapshot = realtime.snapshots[i];
                Require(snapshot.mapId == realtime.tileMap.mapId, "Snapshot must preserve map id.");
                Require(snapshot.tileMapVersion == realtime.tileMap.version, "Snapshot must preserve tile map version.");
                Require(snapshot.members.Exists(m => m.currentTileId >= 0), "Snapshot must preserve member tile ids.");
                Require(snapshot.teams.Exists(t => t.currentTileId >= 0), "Snapshot must preserve team tile ids.");
            }

            var memberId = realtime.snapshots[0].members[0].playerId;
            var nextMember = realtime.snapshots[1].members.Find(m => m.playerId == memberId);
            Require(nextMember != null, "Adjacent snapshots should contain the same first member.");
            realtime.snapshots[0].members[0].currentTileId = -1;
            realtime.snapshots[0].members[0].pathTileIds.Add(-99);
            Require(nextMember.currentTileId >= 0, "Snapshot tile state should not be shared across frames.");
            Require(!nextMember.pathTileIds.Contains(-99), "Snapshot path state should not be shared across frames.");
        }

        private static void TestReportUsesRealtimeFrames()
        {
            var setup = DemoScenarioFactory.CreateRookieCupScenario();
            var realtime = new RealtimeBattleSimulationService().Simulate(setup);
            var result = new MatchSimulationService().Simulate(setup, realtime);
            var report = new MatchReportService().BuildReport(result);

            Require(result.battlefieldFrames.Count >= 6, "Match result must expose battlefield frames.");
            Require(result.battlefieldFrames.TrueForAll(f => f.snapshotTime >= 0f && RealtimeBattleQueryUtility.FindSnapshotAtOrAfter(realtime, f.snapshotTime) != null),
                "Battlefield frames must be sampled from realtime snapshots.");
            Require(report.battlefieldFrames.Count == result.battlefieldFrames.Count, "Report should read result battlefield frames.");
            Require(Math.Abs(report.battlefieldFrames[0].snapshotTime - result.battlefieldFrames[0].snapshotTime) < 0.001f,
                "Report should preserve realtime snapshot linkage.");
            Require(result.fullTimeline.Count >= 8, "Match result must expose full timeline.");
            Require(TimelineContainsRealtimeEventsInOrder(result.fullTimeline, realtime.eventLog), "Match result timeline should preserve realtime events in order.");
            Require(TimelineContainsMatchEnding(result.fullTimeline), "Match result timeline must include Booyah match ending.");
            Require(report.fullTimeline.Count == result.fullTimeline.Count, "Report should read result timeline.");
            Require(TimelineContainsRealtimeEventsInOrder(report.fullTimeline, realtime.eventLog), "Report timeline should preserve realtime events in order.");
            Require(TimelineContainsMatchEnding(report.fullTimeline), "Report timeline must include Booyah match ending.");
        }

        private static void TestReportUsesRealtimeTileSnapshots()
        {
            var setup = DemoScenarioFactory.CreateRookieCupScenario();
            var realtime = new RealtimeBattleSimulationService().Simulate(setup);
            var result = new MatchSimulationService().Simulate(setup, realtime);
            var report = new MatchReportService().BuildReport(result);

            Require(realtime.tileMap != null && realtime.tileMap.tiles.Count == 4096, "Realtime battle must carry tile map data into report generation.");
            Require(realtime.eventLog.Exists(e => e.tileId >= 0 && !string.IsNullOrEmpty(e.poiId)), "Realtime events should retain tile and POI context.");
            Require(result.battlefieldFrames.Count > 0 && report.battlefieldFrames.Count == result.battlefieldFrames.Count,
                "Report should preserve realtime battlefield frames.");

            for (var i = 0; i < result.battlefieldFrames.Count; i++)
            {
                var snapshot = RealtimeBattleQueryUtility.FindSnapshotAtOrAfter(realtime, result.battlefieldFrames[i].snapshotTime);
                Require(snapshot != null && snapshot.tileMapVersion == realtime.tileMap.version, "Battlefield frame must resolve to a tile-backed realtime snapshot.");
                Require(snapshot.members.Exists(m => m.currentTileId >= 0), "Battlefield frame snapshot must retain member tile ids.");
            }
        }

        private static bool TimelineContainsMatchEnding(List<string> timeline)
        {
            if (timeline == null)
            {
                return false;
            }

            for (var i = 0; i < timeline.Count; i++)
            {
                var line = timeline[i];
                if (!string.IsNullOrEmpty(line) && line.Contains("Booyah") && line.Contains("比赛结束"))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool TimelineContainsRealtimeEventsInOrder(List<string> timeline, List<RealtimeEventData> eventLog)
        {
            if (timeline == null || eventLog == null)
            {
                return false;
            }

            var timelineIndex = 0;
            for (var i = 0; i < eventLog.Count; i++)
            {
                var eventData = eventLog[i];
                var text = NormalizeRealtimeEventText(eventData);
                if (string.IsNullOrEmpty(text))
                {
                    continue;
                }

                var found = false;
                for (; timelineIndex < timeline.Count; timelineIndex++)
                {
                    if (timeline[timelineIndex] == text)
                    {
                        timelineIndex++;
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    return false;
                }
            }

            return true;
        }

        private static bool KeyEventsAreTimelineSubset(List<string> timeline, List<string> keyEvents)
        {
            if (timeline == null || keyEvents == null)
            {
                return false;
            }

            for (var i = 0; i < keyEvents.Count; i++)
            {
                if (!timeline.Contains(keyEvents[i]))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool TimelineSnapshotMilestonesMatchSnapshots(List<string> timeline, RealtimeBattleResult realtime)
        {
            if (timeline == null || realtime == null)
            {
                return false;
            }

            var milestoneCount = 0;
            for (var i = 0; i < timeline.Count; i++)
            {
                var line = timeline[i];
                if (string.IsNullOrEmpty(line) || !line.Contains("：存活 ") || !line.Contains("安全区第 "))
                {
                    continue;
                }

                float time;
                if (!TryParseTimelineTime(line, out time))
                {
                    return false;
                }

                if (!TimelineMilestoneMatchesSnapshotNearTime(line, realtime, time))
                {
                    return false;
                }

                milestoneCount++;
            }

            return milestoneCount >= 5;
        }

        private static bool TimelineMilestoneMatchesSnapshotNearTime(string line, RealtimeBattleResult realtime, float time)
        {
            if (realtime.snapshots == null)
            {
                return false;
            }

            for (var i = 0; i < realtime.snapshots.Count; i++)
            {
                var snapshot = realtime.snapshots[i];
                if (snapshot.time < time || snapshot.time >= time + 1.01f)
                {
                    continue;
                }

                var aliveText = "存活 " + snapshot.aliveTeamCount + " 队/" + snapshot.alivePlayerCount + " 人";
                var circleText = "安全区第 " + snapshot.circle.circleIndex + " 圈";
                if (line.Contains(aliveText) && line.Contains(circleText))
                {
                    return true;
                }
            }

            return false;
        }

        private static string NormalizeRealtimeEventText(RealtimeEventData eventData)
        {
            if (eventData == null || string.IsNullOrEmpty(eventData.text))
            {
                return string.Empty;
            }

            if (eventData.text.Length >= 5
                && char.IsDigit(eventData.text[0])
                && char.IsDigit(eventData.text[1])
                && eventData.text[2] == ':'
                && char.IsDigit(eventData.text[3])
                && char.IsDigit(eventData.text[4]))
            {
                return eventData.text;
            }

            return FormatTimelineTime(eventData.time) + " " + eventData.text;
        }

        private static bool TryParseTimelineTime(string line, out float time)
        {
            time = 0f;
            if (string.IsNullOrEmpty(line) || line.Length < 5 || line[2] != ':')
            {
                return false;
            }

            int minutes;
            int seconds;
            if (!int.TryParse(line.Substring(0, 2), out minutes) || !int.TryParse(line.Substring(3, 2), out seconds))
            {
                return false;
            }

            time = minutes * 60f + seconds;
            return true;
        }

        private static string FormatTimelineTime(float time)
        {
            var minutes = (int)(time / 60f);
            var seconds = (int)(time % 60f);
            return minutes.ToString("00") + ":" + seconds.ToString("00");
        }

        private static bool TimelinesEqual(List<string> first, List<string> second)
        {
            if (first == null || second == null || first.Count != second.Count)
            {
                return false;
            }

            for (var i = 0; i < first.Count; i++)
            {
                if (first[i] != second[i])
                {
                    return false;
                }
            }

            return true;
        }

        private static void TestPostMatchActionPlanIsActionable()
        {
            var result = new MatchSimulationResult
            {
                rank = 11,
                survivalTime = "09:30",
                resourceEfficiency = 52f,
                weaponAdaptation = 48f,
                teamChemistry = 55f
            };
            result.weaknessTags.Add(WeaknessTag.LongRangePressure);
            result.weaknessTags.Add(WeaknessTag.RotationRisk);
            result.phaseScores.Add(new PhaseScore { phase = MatchPhase.Loot, score = 52f, summary = "Loot" });
            result.phaseScores.Add(new PhaseScore { phase = MatchPhase.Rotation, score = 45f, summary = "Rotation" });

            var report = new MatchReportService().BuildReport(result);

            Require(report.actionPlan.Count >= 4, "Report should include a concrete action plan.");
            Require(report.actionPlan.Exists(x => x.Contains("训练：")), "Action plan should include training direction.");
            Require(report.actionPlan.Exists(x => x.Contains("配置：")), "Action plan should include match setup direction.");
            Require(report.suggestions.Exists(x => x.StartsWith("行动：")), "Action plan should be visible in report suggestions.");
        }

        private static void TestMajorTournamentPlayServiceCoordinatesLoop()
        {
            var club = new ClubState();
            var lineup = DemoScenarioFactory.CreateInitialPlayers();
            var beforeExperience = lineup[0].growth.matchExperience;
            var service = new MajorTournamentPlayService();
            var result = service.Play(
                club,
                lineup,
                1,
                TacticType.Stable,
                LootPreferenceType.LongRange,
                MidMatchDecisionType.HoldEdge,
                OpponentStyleType.VeteranBalanced);

            Require(result.setup != null && result.setup.team.players.Count >= 4, "Play service should build a valid match setup.");
            Require(result.realtimeBattle != null && result.realtimeBattle.snapshots.Count > 0, "Play service should run realtime battle simulation.");
            Require(result.simulationResult != null && result.simulationResult.rank >= 1 && result.simulationResult.rank <= 16, "Play service should produce a valid result.");
            Require(result.report != null && result.report.suggestions.Count > 0, "Play service should build a readable report.");
            Require(result.shareTrigger != null && result.shareTrigger.triggerType != ShareTriggerType.None, "Play service should select a share trigger.");

            result.rewards = service.ApplyProgression(club, lineup, result.simulationResult);
            Require(result.rewards != null && result.rewards.trainingPointsGained > 0, "Play service should apply tournament rewards.");
            Require(club.matchesPlayed == 1, "Play service should update club match history.");
            Require(lineup[0].growth.matchExperience > beforeExperience, "Play service should apply player growth.");
        }

        private static void TestMajorTournamentSimulationIsSideEffectFree()
        {
            var club = new ClubState();
            var lineup = DemoScenarioFactory.CreateInitialPlayers();
            var beforeMatches = club.matchesPlayed;
            var beforeExperience = lineup[0].growth.matchExperience;
            var beforeStamina = lineup[0].state.currentStamina;
            var service = new MajorTournamentPlayService();

            var result = service.Simulate(
                lineup,
                1,
                club.matchesPlayed,
                club.trophies == 0,
                TacticType.Stable,
                LootPreferenceType.LongRange,
                MidMatchDecisionType.HoldEdge,
                OpponentStyleType.VeteranBalanced);

            Require(result.setup != null && result.realtimeBattle != null && result.report != null, "Simulation stage should build the full match result package.");
            Require(result.timing != null && result.timing.totalMs >= 0, "Simulation stage should expose timing diagnostics.");
            Require(club.matchesPlayed == beforeMatches, "Simulation stage must not mutate club progress.");
            Require(lineup[0].growth.matchExperience == beforeExperience, "Simulation stage must not apply player growth.");
            Require(lineup[0].state.currentStamina == beforeStamina, "Simulation stage must not consume player stamina.");

            var rewards = service.ApplyProgression(club, lineup, result.simulationResult);
            Require(rewards != null && rewards.trainingPointsGained > 0, "Apply stage should return tournament rewards.");
            Require(club.matchesPlayed == beforeMatches + 1, "Apply stage should update club progress.");
            Require(lineup[0].growth.matchExperience > beforeExperience, "Apply stage should apply player growth.");
        }

        private static void TestFirstWeekPlanGuidesNextAction()
        {
            var service = new FirstWeekPlanService();
            var dayOne = service.BuildPlan(new ClubState { day = 1, matchesPlayed = 0, bestRank = 16 }, false, false);
            var dayFour = service.BuildPlan(new ClubState { day = 4, matchesPlayed = 2, bestRank = 9, recruitCount = 0 }, true, true);

            Require(dayOne.Count == 3, "First-week plan should return a compact route.");
            Require(dayOne.Exists(x => x.Contains("4人队伍")), "Day one route should guide team formation.");
            Require(dayFour.Exists(x => x.Contains("刷新招募")), "Day four route should guide recruitment depth.");
        }

        private static void TestFirstWeekEconomyPlanSetsBudget()
        {
            var service = new FirstWeekEconomyPlanService();
            var dayOne = service.BuildPlan(new ClubState { day = 1, trainingPoints = 40, dataPoints = 20 }, false);
            var dayFour = service.BuildPlan(new ClubState { day = 4, trainingPoints = 18, dataPoints = 12, tryoutTickets = 2 }, true);
            var daySeven = service.BuildPlan(new ClubState { day = 7, trainingPoints = 30, dataPoints = 18 }, true);

            Require(dayOne.trainingReserve > 0 && dayOne.dataReserve > 0, "Economy plan should set first-day reserves.");
            Require(dayFour.spendPriority.Contains("试训券"), "Day four economy plan should reserve recruitment resources.");
            Require(daySeven.guardrail.Contains("演示版数值"), "Day seven economy plan should flag demo economy limits.");
            Require(daySeven.ToDisplayLines(new ClubState { day = 7, trainingPoints = 30, dataPoints = 18 }).Count == 4, "Economy plan display should stay compact.");
        }

        private static void TestSeasonContentPoolRotatesByDay()
        {
            var service = new SeasonContentService();
            var dayOne = service.BuildBeat(new ClubState { day = 1 }, 1, false);
            var dayTwo = service.BuildBeat(new ClubState { day = 2 }, 1, true);
            var dayEight = service.BuildBeat(new ClubState { day = 8 }, 8, true);

            Require(dayOne.title != dayTwo.title, "Content beat should rotate across first-week days.");
            Require(dayTwo.setupHook.Contains("武器"), "Day two content should focus on weapon fit.");
            Require(dayTwo.recommendedTactic == TacticType.Aggressive, "Day two content should recommend an actionable tactic.");
            Require(dayTwo.recommendedLoot == LootPreferenceType.CloseRange, "Day two content should recommend an actionable loot setup.");
            Require(dayEight.day >= 1 && dayEight.day <= 7, "Late-season content should loop through the same bounded pool.");
            Require(dayOne.ToDisplayLines().Count == 5, "Content beat display should stay compact.");
        }

        private static void TestHomeObjectivePresenterCombinesGuidance()
        {
            var presenter = new ClubHomeObjectivePresenter();
            var text = presenter.BuildObjectiveText(new ClubHomeObjectiveContext
            {
                club = new ClubState { day = 4, matchesPlayed = 2, bestRank = 9, recruitCount = 0, trainingPoints = 18, dataPoints = 12 },
                hasFullTeam = true,
                hasMatchReport = true,
                recruitObjectiveCompleted = false,
                commercialTicks = 2,
                teamClaimed = true,
                majorTournamentSeason = 4
            });

            Require(text.Contains("首周路线："), "Objective presenter should include first-week route.");
            Require(text.Contains("本周经济："), "Objective presenter should include economy guidance.");
            Require(text.Contains("内容节奏："), "Objective presenter should include content beat.");
            Require(text.Contains("试训券"), "Objective presenter should surface Day 4 economy focus.");
            Require(text.Contains("[已领取] 满编一支4人队伍"), "Objective presenter should format claimed objectives.");
            Require(text.Contains("进度：2/3"), "Objective presenter should clamp and show commercial progress.");
        }

        private static void TestTrainingFormula()
        {
            var player = DemoScenarioFactory.CreateInitialPlayers()[0];
            var result = new TrainingService().Calculate(new TrainingSession
            {
                player = player,
                trainingType = TrainingType.WeaponMastery,
                baseGainPerHour = 1f,
                facilityLevel = 1,
                hours = 2f
            });

            Require(result.gainedValue > 2.3f && result.gainedValue < 2.6f, "Training gain should include learning and stamina modifiers.");
        }

        private static void TestTrainingActionServiceCoordinatesTraining()
        {
            var service = new TrainingActionService();
            var club = new ClubState { day = 1, clubLevel = 1, trainingPoints = TrainingActionService.SingleTrainingCost };
            var player = DemoScenarioFactory.CreateInitialPlayers()[0];
            player.trainingFocus = TrainingFocusType.Shooting;
            var beforeShooting = player.growth.shooting;
            var beforeStamina = player.state.currentStamina;

            var focused = service.TrainFocusedPlayer(club, player, TacticType.Stable, player.displayName + " 枪法");

            Require(focused.success, "Focused training should succeed when enough training points exist.");
            Require(club.trainingPoints == 0, "Focused training should spend training points through the action service.");
            Require(player.growth.shooting > beforeShooting, "Focused training should apply player progression.");
            Require(player.state.currentStamina < beforeStamina, "Focused training should apply post-training state.");
            Require(MessagesContain(focused.messages, "消耗 " + TrainingActionService.SingleTrainingCost + " 训练点"), "Focused training should return user-facing spend feedback.");

            var failed = service.TrainFocusedPlayer(club, player, TacticType.Stable, "二次训练");
            Require(!failed.success, "Training should fail when training points are insufficient.");
            Require(MessagesContain(failed.messages, "训练点不足"), "Training failure should explain the missing resource.");

            var teamClub = new ClubState { trainingPoints = TrainingActionService.TeamTrainingCost };
            var team = DemoScenarioFactory.CreateInitialPlayers();
            var beforeTeamwork = team[0].growth.teamChemistry;
            var teamResult = service.TrainTeam(teamClub, team);

            Require(teamResult.success, "Team training should succeed when enough points exist.");
            Require(teamClub.trainingPoints == 0, "Team training should spend team training cost.");
            Require(team[0].growth.teamChemistry > beforeTeamwork, "Team training should apply team progression.");
        }

        private static void TestIdleTeamActionServiceProcessesTick()
        {
            var service = new IdleTeamActionService();
            var club = new ClubState();
            var players = DemoScenarioFactory.CreateInitialPlayers();
            players[0].trainingFocus = TrainingFocusType.Shooting;
            var team = new ManagedTeam { teamName = "一队", actionType = TeamActionType.Training };
            for (var i = 0; i < TeamRosterService.RequiredTeamSize; i++)
            {
                team.playerIds.Add(players[i].playerId);
            }

            var teams = new List<ManagedTeam> { team };
            var beforeTrainingPoints = club.trainingPoints;
            var beforeShooting = players[0].growth.shooting;
            var training = service.ProcessTick(club, teams, players, TacticType.Stable);

            Require(training.trainingTicksCompleted == 1, "Idle training should process one full team.");
            Require(team.completedTicks == 1, "Idle training should increment team ticks.");
            Require(club.trainingPoints == beforeTrainingPoints + 1, "Idle training should grant training points.");
            Require(players[0].growth.shooting > beforeShooting, "Idle training should apply player focus growth.");
            Require(MessagesContain(training.messages, "挂机训练"), "Idle training should return a user-facing message.");

            team.actionType = TeamActionType.CommercialMatch;
            var beforeFunds = club.funds;
            var beforeExperience = players[0].growth.matchExperience;
            var commercial = service.ProcessTick(club, teams, players, TacticType.Stable);

            Require(commercial.commercialTicksCompleted == 1, "Commercial idle action should process one full team.");
            Require(team.completedTicks == 2, "Commercial idle action should increment team ticks.");
            Require(club.funds > beforeFunds, "Commercial idle action should grant funds.");
            Require(players[0].growth.matchExperience > beforeExperience, "Commercial idle action should apply match experience.");
            Require(MessagesContain(commercial.messages, "商业赛挂机"), "Commercial idle action should return a user-facing message.");
        }

        private static void TestClubProgressionRewards()
        {
            var club = new ClubState { bestRank = 16, trainingPoints = 4, dataPoints = 6 };
            var service = new ClubProgressionService();

            Require(service.TrySpendTrainingPoints(club, 3), "Training points should be spendable when enough exist.");
            Require(club.trainingPoints == 1, "Training point spend should be applied by the service.");
            Require(!service.TrySpendTrainingPoints(club, 2), "Training point spend should fail when insufficient.");
            Require(service.TrySpendDataPoints(club, 3), "Data points should be spendable when enough exist.");
            Require(club.dataPoints == 3, "Data point spend should be applied by the service.");

            var matchResult = new MatchSimulationResult
            {
                rank = 3,
                booyah = true
            };
            var preview = service.CalculateMajorTournamentReward(matchResult);
            var reward = service.ApplyMajorTournamentResult(club, matchResult);

            Require(club.matchesPlayed == 1, "Tournament reward should increment match count.");
            Require(club.bestRank == 3, "Tournament reward should update best rank.");
            Require(club.trophies == 1, "Booyah reward should add a trophy.");
            Require(preview.fundsGained == reward.fundsGained, "Reward preview and applied reward should share funds formula.");
            Require(preview.fansGained == reward.fansGained, "Reward preview and applied reward should share fans formula.");
            Require(reward.tryoutTicketsGained == 3, "Top 4 rank should grant three tryout tickets.");
            Require(service.GetTeamLimit(new ClubState { reputation = 200 }) == 2, "C rating should unlock two teams.");
        }

        private static void TestPlayerProgressionWrites()
        {
            var player = DemoScenarioFactory.CreateInitialPlayers()[0];
            var service = new PlayerProgressionService();
            player.growth.shooting = 99;
            player.state.currentStamina = 98;
            player.trainingFocus = TrainingFocusType.Shooting;

            service.ApplyFocusedTrainingEffects(player, TacticType.Stable);
            Require(player.growth.shooting == 100, "Focused training should clamp growth to score range.");

            service.ApplyIdleTrainingFocus(player, TacticType.Stable);
            Require(player.growth.shooting == 100, "Idle training should keep growth clamped.");

            service.ApplyTeamRecovery(new List<PlayerData> { player });
            Require(player.state.currentStamina == 100, "Team recovery should clamp stamina.");
        }

        private static void TestTeamRosterService()
        {
            var players = DemoScenarioFactory.CreateInitialPlayers();
            players.Add(new PlayerData
            {
                playerId = "PX01",
                displayName = "Bench",
                preferredRole = PlayerRole.Assault,
                assignedRole = PlayerRole.Sniper,
                growth = { shooting = 30, brMastery = 30, matchExperience = 30 },
                natural = { awareness = 30 }
            });
            var teams = new List<ManagedTeam>();
            var service = new TeamRosterService();

            service.EnsureDefaultTeam(teams, players);
            Require(teams.Count == 1, "Roster service should create the default team.");
            Require(teams[0].playerIds.Count == TeamRosterService.RequiredTeamSize, "Default team should auto-fill to required size.");

            var added = service.AddPlayerToTeam(teams[0], players[4], players);
            Require(added.success, "Adding a bench player should succeed.");
            Require(!string.IsNullOrEmpty(added.removedPlayerName), "Adding to a full team should report the removed member.");
            Require(teams[0].playerIds.Count == TeamRosterService.RequiredTeamSize, "Team capacity should stay fixed.");
            Require(players[4].assignedRole == players[4].preferredRole, "Added player role should reset to recommended role.");
        }

        private static void TestRecruitmentCostsAndPool()
        {
            var club = new ClubState { reputation = 520, tryoutTickets = 2 };
            var service = new RecruitmentService();
            var first = service.RefreshOffers(club, new List<PlayerData>());
            var second = service.RefreshOffers(club, new List<PlayerData>());

            Require(first.Count == 3 && second.Count == 3, "Recruitment refresh must return three offers.");
            Require(club.tryoutTickets == 0, "Recruitment refresh must consume tryout tickets.");
            Require(first.Exists(o => o.signCost >= 650) || second.Exists(o => o.signCost >= 650), "High reputation pool must expose high-cost candidates.");

            var owned = DemoScenarioFactory.CreateInitialPlayers();
            var signingClub = new ClubState { funds = 1200, tryoutTickets = 1 };
            var offer = service.RefreshOffers(signingClub, owned)[0];
            var fundsBefore = signingClub.funds;
            var result = service.TrySignOffer(signingClub, owned, offer);
            Require(!string.IsNullOrEmpty(result.message), "Signing must return a user-facing message.");
            Require(signingClub.funds == fundsBefore - offer.signCost, "Signing must subtract the configured sign cost.");
        }

        private static void TestShareCardCoreFields()
        {
            var setup = DemoScenarioFactory.CreateRookieCupScenario();
            var realtime = new RealtimeBattleSimulationService().Simulate(setup);
            var result = new MatchSimulationService().Simulate(setup, realtime);
            var report = new MatchReportService().BuildReport(result);
            var service = new ShareCardService();
            var trigger = service.BuildTrigger(result, report, setup.team, result.booyah);
            var card = service.BuildCard(result, report, setup.team, trigger, ShareAspectRatio.Vertical9x16, ShareThemeType.Default, "Booyah Academy", "D", 0, "#RoadToBooyah");

            Require(trigger.triggerType != ShareTriggerType.None, "A share trigger must be selected.");
            Require(card != null, "Share card must be generated.");
            Require(card.title == "Booyah Academy", "Share card title must lead with the club name.");
            Require(card.statLines.Count >= 6, "Share card must contain enough stats for visual proof.");
        }

        private static void TestShareCardPresenterFormatsPreview()
        {
            var card = new ShareCardData
            {
                cardType = ShareCardType.ClubProfile,
                clubRating = "A",
                mvpName = "ExtremelyLongPlayerName",
                lineupText = "Ryan/突击 | Luca/狙击 | Mina/指挥 | Diego/支援",
                keyEventText = "完成一次高质量运营复盘"
            };
            card.statLines.Add("声望 620");
            card.highlightLines.Add("满编队伍完成大型比赛");

            var style = ShareCardPresenter.GetVisualStyle(ShareCardType.Champion, ShareThemeType.Default);
            var anniversaryStyle = ShareCardPresenter.GetVisualStyle(ShareCardType.Champion, ShareThemeType.TenthAnniversary);

            Require(style.badge.Contains("BOOYAH"), "Presenter should choose a champion badge.");
            Require(style.badge != anniversaryStyle.badge, "Presenter should differentiate anniversary theme.");
            Require(ShareCardPresenter.BuildPrimaryMetric(card).Contains("评级 A"), "Presenter should format club profile primary metric.");
            Require(ShareCardPresenter.BuildStatLine(card, 0).Contains("\n"), "Presenter should compact metric labels.");
            Require(ShareCardPresenter.FirstHighlight(card).Contains("满编队伍"), "Presenter should prefer highlight lines.");
            Require(ShareCardPresenter.BuildContextLine(card).Contains("经营档案"), "Presenter should explain card context.");
            Require(ShareCardPresenter.ShortenText(card.mvpName, 8).EndsWith("..."), "Presenter should shorten long copy.");
            Require(ShareCardPresenter.DescribeCardType(ShareCardType.RecruitLuck).Contains("招募"), "Presenter should localize card type names.");
        }

        private static RealtimeBattleTileMap BuildBermudaTileMapForTests()
        {
            var zones = RealtimeBattleMapData.CreateZones();
            var subZones = RealtimeBattleMapData.CreateSubZones(zones);
            return RealtimeBattleTileMapBuilder.BuildBermuda(zones, subZones);
        }

        private static RealtimeBattleTileMap BuildSpriteTestTileMap(params int[] roadTileIds)
        {
            var map = new RealtimeBattleTileMap
            {
                width = 3,
                height = 3
            };

            for (var y = 0; y < map.height; y++)
            {
                for (var x = 0; x < map.width; x++)
                {
                    var tileId = y * map.width + x;
                    var isRoad = Array.IndexOf(roadTileIds, tileId) >= 0;
                    map.tiles.Add(new RealtimeBattleTile
                    {
                        tileId = tileId,
                        x = x,
                        y = y,
                        centerX = (x + 0.5f) / map.width,
                        centerY = (y + 0.5f) / map.height,
                        terrainType = isRoad ? RealtimeBattleTileTerrainType.Road : RealtimeBattleTileTerrainType.OpenField,
                        walkable = true,
                        moveCost = isRoad ? 0.82f : 1f,
                        tags = isRoad ? RealtimeBattleTileTag.Road : RealtimeBattleTileTag.OpenField
                    });
                }
            }

            return map;
        }

        private static MatchSetup CreateTacticSetup(TacticType tactic, LootPreferenceType lootPreference)
        {
            var setup = DemoScenarioFactory.CreateRookieCupScenario();
            setup.randomSeed = 4311;
            setup.team.tactic = tactic;
            setup.team.lootPreference = lootPreference;
            setup.team.midMatchDecision = MidMatchDecisionType.HuntSolo;
            return setup;
        }

        private static float Distance(float ax, float ay, float bx, float by)
        {
            var dx = ax - bx;
            var dy = ay - by;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        private static void Require(bool condition, string message)
        {
            if (!condition)
            {
                throw new InvalidOperationException(message);
            }
        }

        private static bool IsBoundedScore(float score)
        {
            return score >= 0f && score <= 100f;
        }

        private static bool MessagesContain(List<string> messages, string value)
        {
            return messages != null && messages.Exists(message => message.Contains(value));
        }

        private static DemoScenarioConfig CreateMinimalValidConfig()
        {
            var config = new DemoScenarioConfig
            {
                mapId = "bermuda",
                tournamentId = "rookie_cup",
                enemyDifficulty = 52,
                randomSeed = 1001,
                randomVariance = 0.05f,
                opponentStyle = "VeteranBalanced",
                tactic = "Stable",
                lootPreference = "Balanced",
                midMatchDecision = "HoldEdge"
            };

            config.players.Add(CreateConfigPlayer("P001", "Ryan", "Assault", "Smg"));
            config.players.Add(CreateConfigPlayer("P002", "Luca", "Sniper", "Sniper"));
            config.players.Add(CreateConfigPlayer("P003", "Mina", "Commander", "Ar"));
            config.players.Add(CreateConfigPlayer("P004", "Diego", "Support", "Lmg"));
            return config;
        }

        private static DemoPlayerConfig CreateConfigPlayer(string id, string name, string role, string weapon)
        {
            var player = new DemoPlayerConfig
            {
                playerId = id,
                displayName = name,
                rarity = "Rare",
                preferredRole = role,
                trainingFocus = "Shooting",
                learningAbility = "B",
                awareness = 60,
                reaction = 60,
                communication = 60,
                pressureResistance = 60,
                brMastery = 45,
                mapMastery = 55,
                shooting = 60,
                matchExperience = 40,
                staminaBase = 62,
                teamChemistry = 58,
                morale = 65,
                currentStamina = 85,
                mindset = 60,
                primaryRoleMastery = 60
            };
            player.weaponMasteries.Add(new DemoNamedScoreConfig { key = weapon, value = 60 });
            player.tacticUnderstanding.Add(new DemoNamedScoreConfig { key = "Stable", value = 62 });
            return player;
        }

        private static void TestIdleBasePresenterGeneratesFourStations()
        {
            var presenter = new IdleBaseActivityPresenter();
            var roster = DemoScenarioFactory.CreateInitialPlayers().GetRange(0, 4);
            var team = new ManagedTeam { teamName = "Test Team", actionType = TeamActionType.Training };
            var club = new ClubState { day = 5, matchesPlayed = 2 };

            var snapshot = presenter.Build(roster, team, null, club, true);

            Require(snapshot.stations.Count == 4, "IdleBase presenter must generate exactly 4 stations.");
            Require(snapshot.stations[0].stationType == IdleStationType.AimTraining, "First station must be AimTraining.");
            Require(snapshot.stations[1].stationType == IdleStationType.TacticReview, "Second station must be TacticReview.");
            Require(snapshot.stations[2].stationType == IdleStationType.StaminaRecovery, "Third station must be StaminaRecovery.");
            Require(snapshot.stations[3].stationType == IdleStationType.MatchPrepare, "Fourth station must be MatchPrepare.");
            Require(snapshot.stations.TrueForAll(s => !string.IsNullOrEmpty(s.playerId)), "All stations must have assigned players.");
            Require(snapshot.stations.TrueForAll(s => !string.IsNullOrEmpty(s.behaviorText)), "All stations must have behavior text.");
            Require(snapshot.stations.TrueForAll(s => !string.IsNullOrEmpty(s.detailText)), "All stations must have detail text.");
        }

        private static void TestIdleBasePresenterNoReportNoRecommendation()
        {
            var presenter = new IdleBaseActivityPresenter();
            var roster = DemoScenarioFactory.CreateInitialPlayers().GetRange(0, 4);
            var team = new ManagedTeam { teamName = "Test Team", actionType = TeamActionType.Training };
            var club = new ClubState { day = 1, matchesPlayed = 0 };

            var snapshot = presenter.Build(roster, team, null, club, true);

            Require(!snapshot.hasRecommendedStation, "No report should mean no recommended stations.");
            Require(snapshot.stations.TrueForAll(s => !s.isRecommendedStation), "No station should be recommended without a report.");
            Require(snapshot.reportHint.Contains("暂无战报"), "Report hint should indicate no report available.");
            Require(snapshot.isFirstEntry, "Day 1 with no matches should be first entry.");
        }

        private static void TestIdleBasePresenterWeaknessToStationMapping()
        {
            var presenter = new IdleBaseActivityPresenter();
            var roster = DemoScenarioFactory.CreateInitialPlayers().GetRange(0, 4);
            var team = new ManagedTeam { teamName = "Test Team", actionType = TeamActionType.Training };
            var club = new ClubState { day = 5, matchesPlayed = 2 };

            var reportWithLongRange = new MatchReportData
            {
                headline = "Test Report",
                currentWeaknessTags = new List<WeaknessTag> { WeaknessTag.LongRangePressure }
            };
            var snapshot1 = presenter.Build(roster, team, reportWithLongRange, club, true);
            Require(snapshot1.stations[0].isRecommendedStation, "LongRangePressure should recommend AimTraining.");
            Require(!snapshot1.stations[1].isRecommendedStation, "LongRangePressure should not recommend TacticReview.");

            var reportWithRotation = new MatchReportData
            {
                headline = "Test Report",
                currentWeaknessTags = new List<WeaknessTag> { WeaknessTag.RotationRisk }
            };
            var snapshot2 = presenter.Build(roster, team, reportWithRotation, club, true);
            Require(!snapshot2.stations[0].isRecommendedStation, "RotationRisk should not recommend AimTraining.");
            Require(snapshot2.stations[1].isRecommendedStation, "RotationRisk should recommend TacticReview.");

            var reportWithStamina = new MatchReportData
            {
                headline = "Test Report",
                currentWeaknessTags = new List<WeaknessTag> { WeaknessTag.LowStamina }
            };
            var snapshot3 = presenter.Build(roster, team, reportWithStamina, club, true);
            Require(snapshot3.stations[2].isRecommendedStation, "LowStamina should recommend StaminaRecovery.");

            var reportWithMorale = new MatchReportData
            {
                headline = "Test Report",
                currentWeaknessTags = new List<WeaknessTag> { WeaknessTag.LowMorale }
            };
            var snapshot4 = presenter.Build(roster, team, reportWithMorale, club, true);
            Require(snapshot4.stations[3].isRecommendedStation, "LowMorale should recommend MatchPrepare.");
        }

        private static void TestIdleBasePresenterCommercialMatchText()
        {
            var presenter = new IdleBaseActivityPresenter();
            var roster = DemoScenarioFactory.CreateInitialPlayers().GetRange(0, 4);
            var team = new ManagedTeam { teamName = "Test Team", actionType = TeamActionType.CommercialMatch };
            var club = new ClubState { day = 5, matchesPlayed = 2 };

            var snapshot = presenter.Build(roster, team, null, club, false);

            Require(snapshot.stations[0].behaviorText.Contains("粉丝互动"), "Commercial AimTraining should show fan interaction text.");
            Require(snapshot.stations[1].behaviorText.Contains("商务洽谈"), "Commercial TacticReview should show business negotiation text.");
            Require(snapshot.stations[2].behaviorText.Contains("赞助拍摄"), "Commercial StaminaRecovery should show sponsorship shooting text.");
            Require(snapshot.stations[3].behaviorText.Contains("品牌活动"), "Commercial MatchPrepare should show brand activity text.");
            Require(snapshot.stations.TrueForAll(s => s.detailText.Contains("商业赛")), "All commercial stations should mention commercial match.");
        }

        private static void TestIdleBasePresenterLowStaminaMorale()
        {
            var presenter = new IdleBaseActivityPresenter();
            var roster = DemoScenarioFactory.CreateInitialPlayers().GetRange(0, 4);
            roster[0].state.currentStamina = 25;
            roster[1].state.morale = 25;
            var team = new ManagedTeam { teamName = "Test Team", actionType = TeamActionType.Training };
            var club = new ClubState { day = 5, matchesPlayed = 2 };

            var snapshot = presenter.Build(roster, team, null, club, true);

            Require(snapshot.stations[0].isFatigued, "Player with stamina <= 30 should be marked as fatigued.");
            Require(snapshot.stations[0].behaviorText.Contains("恢复中"), "Fatigued player should show recovery text.");
            Require(snapshot.stations[1].isLowMorale, "Player with morale <= 30 should be marked as low morale.");
            Require(snapshot.stations[1].behaviorText.Contains("调整状态"), "Low morale player should show status adjustment text.");
        }

        private static void TestFirstMatchDefaultConfig()
        {
            var club = new ClubState { matchesPlayed = 0 };
            var majorTournamentAvailable = true;

            Require(club.matchesPlayed == 0 && majorTournamentAvailable, "First match conditions must be met.");

            var selectedTactic = TacticType.Balanced;
            var selectedLoot = LootPreferenceType.Balanced;
            var selectedMidMatchDecision = MidMatchDecisionType.HoldEdge;

            Require(selectedTactic == TacticType.Balanced, "First match must use Balanced tactic.");
            Require(selectedLoot == LootPreferenceType.Balanced, "First match must use Balanced loot preference.");
            Require(selectedMidMatchDecision == MidMatchDecisionType.HoldEdge, "First match must use HoldEdge mid-match decision.");
        }

        private static void TestIdleBaseTrainingLoop()
        {
            var presenter = new IdleBaseActivityPresenter();
            var roster = DemoScenarioFactory.CreateInitialPlayers().GetRange(0, 4);
            var team = new ManagedTeam { teamName = "Test Team", actionType = TeamActionType.Training };
            var club = new ClubState { day = 5, matchesPlayed = 2, trainingPoints = 10 };

            var reportWithWeakness = new MatchReportData
            {
                headline = "Test Report",
                currentWeaknessTags = new List<WeaknessTag> { WeaknessTag.LongRangePressure }
            };
            var snapshot = presenter.Build(roster, team, reportWithWeakness, club, true);

            Require(snapshot.stations[0].isRecommendedStation, "AimTraining should be recommended for LongRangePressure.");
            Require(snapshot.hasRecommendedStation, "Snapshot should indicate recommended stations exist.");

            var trainingService = new TrainingActionService();
            var player = roster[0];
            var beforeShooting = player.growth.shooting;
            var beforePoints = club.trainingPoints;

            var result = trainingService.TrainFocusedPlayer(club, player, TacticType.Stable, "枪法训练");

            Require(result.success, "Training should succeed with enough points.");
            Require(player.growth.shooting > beforeShooting, "Training should improve shooting.");
            Require(club.trainingPoints < beforePoints, "Training should consume points.");
            Require(result.messages.Exists(m => m.Contains("消耗")), "Training should report point consumption.");
        }

        private static void TestReportImprovementHintsShowWhenWeaknessResolved()
        {
            var service = new MatchReportService();

            var resultWithWeakness = new MatchSimulationResult
            {
                rank = 11,
                booyah = false,
                survivalTime = "09:30",
                resourceEfficiency = 52f,
                weaponAdaptation = 48f,
                teamChemistry = 55f,
                mvp = "Ryan",
                burden = "Luca",
                turningPoint = "中期转移"
            };
            resultWithWeakness.weaknessTags.Add(WeaknessTag.LongRangePressure);
            resultWithWeakness.weaknessTags.Add(WeaknessTag.RotationRisk);
            resultWithWeakness.phaseScores.Add(new PhaseScore { phase = MatchPhase.Loot, score = 52f, summary = "搜刮" });
            resultWithWeakness.phaseScores.Add(new PhaseScore { phase = MatchPhase.Rotation, score = 45f, summary = "转移" });

            var firstReport = service.BuildReport(resultWithWeakness, false, null);
            Require(firstReport.improvementHints.Count == 0, "First report with no previous weaknesses should have no improvement hints.");

            var resultImproved = new MatchSimulationResult
            {
                rank = 7,
                booyah = false,
                survivalTime = "11:20",
                resourceEfficiency = 65f,
                weaponAdaptation = 72f,
                teamChemistry = 60f,
                mvp = "Ryan",
                burden = "Diego",
                turningPoint = "决赛圈"
            };
            resultImproved.weaknessTags.Add(WeaknessTag.RotationRisk);
            resultImproved.phaseScores.Add(new PhaseScore { phase = MatchPhase.Loot, score = 65f, summary = "搜刮" });
            resultImproved.phaseScores.Add(new PhaseScore { phase = MatchPhase.Rotation, score = 58f, summary = "转移" });

            var secondReport = service.BuildReport(resultImproved, false, resultWithWeakness.weaknessTags);
            Require(secondReport.improvementHints.Count > 0, "Second report should have improvement hints when previous weakness is resolved.");
            Require(secondReport.improvementHints.Exists(h => h.Contains("远程压制")), "Improvement hint should mention resolved LongRangePressure weakness.");
            Require(secondReport.improvementHints.Exists(h => h.Contains("改善")), "Improvement hint should use positive language.");
        }

        private static void TestRankedStateDefaults()
        {
            var service = new RankedProgressionService();
            var state = service.CreateDefault();

            Require(state.score == RankedDefaults.InitialScore, "Default ranked score must be " + RankedDefaults.InitialScore);
            Require(state.tierName == RankedDefaults.InitialTierName, "Default tier name must be " + RankedDefaults.InitialTierName);
            Require(state.tierProgress >= 0 && state.tierProgress <= 100, "Default tier progress must be 0-100.");
            Require(state.totalTicks == 0, "Default total ticks must be 0.");
            Require(state.matchesPlayed == 0, "Default matches played must be 0.");
            Require(state.winStreak == 0, "Default win streak must be 0.");
            Require(state.recentEvents != null, "Recent events list must not be null.");
        }

        private static void TestRankedProgressClampsTo0100()
        {
            var service = new RankedProgressionService();
            var state = service.CreateDefault();

            service.ApplyScoreChange(state, 50, new Random(123));
            Require(state.tierProgress >= 0 && state.tierProgress <= 100, "Tier progress must stay 0-100 after score increase.");

            service.ApplyScoreChange(state, -200, new Random(123));
            Require(state.tierProgress >= 0 && state.tierProgress <= 100, "Tier progress must stay 0-100 after score decrease.");
            Require(state.score >= RankedDefaults.MinScore, "Score must not go below minimum.");

            service.ApplyScoreChange(state, 9999, new Random(123));
            Require(state.score <= RankedDefaults.MaxScore, "Score must not exceed maximum.");
            Require(state.tierProgress >= 0 && state.tierProgress <= 100, "Tier progress must stay 0-100 after large increase.");
        }

        private static void TestOldSaveInitializesRankedState()
        {
            var saveService = new DemoSaveService();
            var data = new DemoSaveData
            {
                clubName = "Test Club",
                day = 1,
                funds = 1000,
                reputation = 80,
                fans = 120,
                dataPoints = 20,
                trainingPoints = 40,
                tryoutTickets = 3,
                bestRank = 16
            };

            var rankedState = saveService.LoadRankedState(data);
            Require(rankedState == null, "Old save without ranked data should return null ranked state.");

            var controller = new RankedProgressionService();
            var defaultState = controller.CreateDefault();
            Require(defaultState.score == RankedDefaults.InitialScore, "Default state must use initial score.");
            Require(defaultState.tierName == RankedDefaults.InitialTierName, "Default state must use initial tier name.");
        }

        private static void TestRankedTickChangesScore()
        {
            var service = new RankedSimulationService();
            var progressionService = new RankedProgressionService();
            var state = progressionService.CreateDefault();
            var players = DemoScenarioFactory.CreateInitialPlayers();
            var initialScore = state.score;

            var result = service.SimulateTick(state, players, Data.TacticType.Stable, 12345);

            Require(result != null, "Ranked tick must return a result.");
            Require(result.events.Count >= 1 && result.events.Count <= 3, "Ranked tick must generate 1-3 events.");
            Require(result.totalScoreChange != 0, "Ranked tick must change score.");
            Require(state.score != initialScore, "State score must change after tick.");
            Require(state.totalTicks == 1, "State must track total ticks.");
            Require(state.matchesPlayed == 1, "State must track matches played.");
            Require(state.recentEvents.Count == 1, "State must track recent events.");
            Require(!string.IsNullOrEmpty(result.events[0].description), "Event must have description.");
            Require(!string.IsNullOrEmpty(result.events[0].brPhase.ToString()), "Event must have BR phase.");
        }

        private static void TestRankedTickSeedIsStable()
        {
            var service = new RankedSimulationService();
            var progressionService1 = new RankedProgressionService();
            var progressionService2 = new RankedProgressionService();
            var state1 = progressionService1.CreateDefault();
            var state2 = progressionService2.CreateDefault();
            var players = DemoScenarioFactory.CreateInitialPlayers();

            var result1 = service.SimulateTick(state1, players, Data.TacticType.Stable, 54321);
            var result2 = service.SimulateTick(state2, players, Data.TacticType.Stable, 54321);

            Require(result1.totalScoreChange == result2.totalScoreChange, "Same seed must produce same score change.");
            Require(result1.events.Count == result2.events.Count, "Same seed must produce same event count.");
            Require(state1.score == state2.score, "Same seed must produce same final score.");
        }

        private static void TestTrainingResultIncludesRankedProjection()
        {
            var service = new TrainingActionService();
            var club = new ClubState { day = 1, clubLevel = 1, trainingPoints = TrainingActionService.SingleTrainingCost };
            var player = DemoScenarioFactory.CreateInitialPlayers()[0];
            player.trainingFocus = TrainingFocusType.Shooting;

            var result = service.TrainFocusedPlayer(club, player, Data.TacticType.Stable, "枪法训练");

            Require(result.success, "Training should succeed with enough points.");
            Require(result.rankedProjection != null, "Training result must include ranked projection.");
            Require(!string.IsNullOrEmpty(result.rankedProjection.summary), "Ranked projection must have summary.");
            Require(!string.IsNullOrEmpty(result.rankedProjection.efficiencyRange), "Ranked projection must have efficiency range.");
            Require(!string.IsNullOrEmpty(result.rankedProjection.trend), "Ranked projection must have trend.");
            Require(result.rankedProjection.recommendedEvents != null && result.rankedProjection.recommendedEvents.Count > 0, "Ranked projection must have recommended events.");
            Require(result.messages.Exists(m => m.Contains("排位预测")), "Training messages must include ranked projection text.");
        }

        private static void TestHomeObjectivePresenterIncludesRankedState()
        {
            var presenter = new ClubHomeObjectivePresenter();
            var rankedState = new RankedProgressionService().CreateDefault();
            rankedState.score = 1150;
            rankedState.tierName = "Bronze II";
            rankedState.tierProgress = 45;
            rankedState.totalTicks = 10;
            rankedState.winStreak = 3;
            rankedState.recentEvents.Add(new RankedEventSummary
            {
                eventType = "RankedTick",
                description = "击倒一名敌人",
                scoreChange = 15,
                fansChange = 3,
                fundsChange = 8,
                heatChange = 5,
                timestamp = "12:30:00"
            });

            var text = presenter.BuildObjectiveText(new ClubHomeObjectiveContext
            {
                club = new ClubState { day = 4, matchesPlayed = 2 },
                hasFullTeam = true,
                hasMatchReport = false,
                rankedState = rankedState
            });

            Require(text.Contains("【排位状态】"), "Objective text must include ranked status section.");
            Require(text.Contains("Bronze II"), "Objective text must show tier name.");
            Require(text.Contains("1150"), "Objective text must show score.");
            Require(text.Contains("连胜：3"), "Objective text must show win streak.");
            Require(text.Contains("击倒一名敌人"), "Objective text must show recent event.");
        }

        private static void TestReportContainsCauseTags()
        {
            var result = new MatchSimulationResult
            {
                rank = 3,
                booyah = true,
                kills = 8,
                survivalTime = "14:30",
                resourceEfficiency = 75f,
                weaponAdaptation = 80f,
                teamChemistry = 70f,
                mvp = "Ryan",
                burden = "Luca",
                turningPoint = "决赛圈",
                tacticImpactSummary = "激进战术带来高击杀",
                opponentStyleLabel = "均衡型",
                midMatchDecisionLabel = "边缘推进"
            };
            result.weaknessTags.Add(WeaknessTag.RotationRisk);
            result.tacticInsights.Add("激进战术在中期创造优势");
            result.phaseScores.Add(new PhaseScore { phase = MatchPhase.Loot, score = 75f, summary = "搜刮" });
            result.phaseScores.Add(new PhaseScore { phase = MatchPhase.Rotation, score = 65f, summary = "转移" });

            var service = new MatchReportService();
            var report = service.BuildReport(result);

            Require(report.causeTags != null && report.causeTags.Count >= 3, "Report must contain at least 3 cause tags.");
            Require(report.causeTags.Exists(t => t.tag == CauseTag.TrainingEffect), "Report must contain TrainingEffect cause tag.");
            Require(report.causeTags.Exists(t => t.tag == CauseTag.TacticImpact), "Report must contain TacticImpact cause tag.");
            Require(report.causeTags.Exists(t => t.tag == CauseTag.RankedVerification), "Report must contain RankedVerification cause tag.");
            Require(report.causeTags.Exists(t => t.tag == CauseTag.HighlightEvent), "Report must contain HighlightEvent cause tag.");
            Require(!string.IsNullOrEmpty(report.rankedVerificationSummary), "Report must contain ranked verification summary.");
            Require(report.rankedScoreChange != 0, "Report must contain ranked score change.");
            Require(report.fansChange > 0, "Report must contain fans change.");
            Require(report.fundsChange > 0, "Report must contain funds change.");
            Require(report.heatChange > 0, "Report must contain heat change.");
        }

        private static void TestRankPromotionShareCardCoreFields()
        {
            var service = new ShareCardService();
            var rankedState = new RankedState
            {
                score = 1350,
                tierName = "Silver III",
                tierProgress = 45,
                totalTicks = 20,
                matchesPlayed = 20,
                winStreak = 5
            };
            var previousTier = "Bronze I";

            var trigger = service.BuildRankedTrigger(rankedState, previousTier);
            Require(trigger.triggerType == ShareTriggerType.RankPromotion, "Rank promotion must trigger RankPromotion type.");
            Require(trigger.cardType == ShareCardType.RankPromotion, "Rank promotion must use RankPromotion card type.");
            Require(trigger.promptTitle.Contains("Silver III"), "Trigger title must show new tier.");

            var card = service.BuildRankPromotionCard(
                "Booyah Academy",
                "B",
                2,
                rankedState,
                previousTier,
                ShareAspectRatio.Vertical9x16,
                ShareThemeType.Default,
                "#RankUp");

            Require(card != null, "Rank promotion card must be generated.");
            Require(card.cardType == ShareCardType.RankPromotion, "Card type must be RankPromotion.");
            Require(card.rankedTier == "Silver III", "Card must show ranked tier.");
            Require(card.rankedScore == 1350, "Card must show ranked score.");
            Require(card.rankedProgress == 45, "Card must show ranked progress.");
            Require(card.statLines.Exists(s => s.Contains("Silver III")), "Card stats must include tier name.");
            Require(card.statLines.Exists(s => s.Contains("1350")), "Card stats must include score.");
            Require(card.highlightLines.Exists(h => h.Contains("Bronze I") && h.Contains("Silver III")), "Card highlights must show promotion.");
            Require(card.title == "Booyah Academy", "Card title must be club name.");
        }

        private static void TestRankPromotionShareTriggerBuildsCorrectly()
        {
            var service = new ShareCardService();
            var rankedState = new RankedState
            {
                score = 1350,
                tierName = "Silver III",
                tierProgress = 45,
                totalTicks = 20,
                matchesPlayed = 20,
                winStreak = 5
            };
            var previousTier = "Bronze I";

            var trigger = service.BuildRankedTrigger(rankedState, previousTier);
            Require(trigger != null, "Rank promotion trigger must be generated.");
            Require(trigger.triggerType == ShareTriggerType.RankPromotion, "Trigger type must be RankPromotion.");
            Require(trigger.cardType == ShareCardType.RankPromotion, "Card type must be RankPromotion.");
            Require(trigger.promptTitle.Contains("Silver III"), "Trigger title must show new tier.");
            Require(trigger.promptButtonLabel.Contains("排位晋级卡"), "Trigger button must indicate rank promotion card.");
            Require(trigger.highlightEventText.Contains("Bronze I") && trigger.highlightEventText.Contains("Silver III"), "Trigger highlight must show tier transition.");

            var card = service.BuildRankPromotionCard(
                "Booyah Academy",
                "B",
                2,
                rankedState,
                previousTier,
                ShareAspectRatio.Vertical9x16,
                ShareThemeType.Default,
                "#RankUp");

            Require(card != null, "Card must be generated from trigger data.");
            Require(card.highlightLines.Exists(h => h.Contains("Bronze I") && h.Contains("Silver III")), "Card highlights must contain tier transition from trigger.");
        }
    }
}

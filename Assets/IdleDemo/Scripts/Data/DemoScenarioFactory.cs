using System.Collections.Generic;

namespace IdleDemo.Data
{
    public static class DemoScenarioFactory
    {
        public static MatchSetup CreateRookieCupScenario()
        {
            var config = DemoScenarioConfigLoader.LoadRookieCupConfig();
            return new MatchSetup
            {
                mapId = config.mapId,
                tournamentId = config.tournamentId,
                enemyDifficulty = config.enemyDifficulty,
                randomSeed = config.randomSeed,
                randomVariance = config.randomVariance,
                opponentStyle = ParseEnum(config.opponentStyle, OpponentStyleType.VeteranBalanced),
                team = new TeamSetup
                {
                    tactic = ParseEnum(config.tactic, TacticType.Stable),
                    lootPreference = ParseEnum(config.lootPreference, LootPreferenceType.Balanced),
                    midMatchDecision = ParseEnum(config.midMatchDecision, MidMatchDecisionType.HoldEdge),
                    players = CreatePlayers(config)
                }
            };
        }

        public static List<PlayerData> CreateInitialPlayers()
        {
            return CreatePlayers(DemoScenarioConfigLoader.LoadRookieCupConfig());
        }

        public static bool IsExternalConfigAvailable(out string error)
        {
            return DemoScenarioConfigLoader.TryLoadExternalRookieCupConfig(out _, out error);
        }

        public static string GetConfigResourcePath()
        {
            return DemoScenarioConfigLoader.ResourcePath;
        }

        private static List<PlayerData> CreatePlayers(DemoScenarioConfig config)
        {
            var players = new List<PlayerData>();
            if (config.players == null || config.players.Count == 0)
            {
                return players;
            }

            foreach (var playerConfig in config.players)
            {
                players.Add(CreatePlayer(playerConfig));
            }

            return players;
        }

        private static PlayerData CreatePlayer(DemoPlayerConfig config)
        {
            var role = ParseEnum(config.preferredRole, PlayerRole.Assault);
            var learning = ParseEnum(config.learningAbility, LearningAbility.B);
            var player = new PlayerData
            {
                playerId = config.playerId,
                displayName = config.displayName,
                rarity = ParseEnum(config.rarity, PlayerRarity.Rare),
                preferredRole = role,
                assignedRole = role,
                trainingFocus = ParseEnum(config.trainingFocus, TrainingFocusType.Shooting),
                learningAbility = learning,
                styleTag = string.IsNullOrEmpty(config.styleTag) ? CreateStyleTag(role, learning) : config.styleTag,
                natural =
                {
                    awareness = config.awareness,
                    reaction = config.reaction,
                    communication = config.communication,
                    pressureResistance = config.pressureResistance
                },
                growth =
                {
                    brMastery = config.brMastery,
                    mapMastery = config.mapMastery,
                    shooting = config.shooting,
                    matchExperience = config.matchExperience,
                    staminaBase = config.staminaBase,
                    teamChemistry = config.teamChemistry
                },
                state =
                {
                    morale = config.morale,
                    currentStamina = config.currentStamina,
                    mindset = config.mindset
                }
            };

            ApplyWeaponMastery(player, config.weaponMasteries);
            SetRoleData(player, role, config.primaryRoleMastery);
            ApplyRoleScores(player.roleMastery, config.roleMasteries);
            ApplyRoleScores(player.roleAptitude, config.roleAptitudes);
            ApplyTacticScores(player, config.tacticUnderstanding);
            return player;
        }

        private static string CreateStyleTag(PlayerRole role, LearningAbility learning)
        {
            if (role == PlayerRole.Assault)
            {
                return learning == LearningAbility.A || learning == LearningAbility.S ? "Entry core" : "Close-range finisher";
            }

            if (role == PlayerRole.Sniper)
            {
                return "Long-range pressure";
            }

            if (role == PlayerRole.Commander)
            {
                return "Calm shot caller";
            }

            return "Team stabilizer";
        }

        private static void SetRoleData(PlayerData player, PlayerRole preferredRole, int preferredMastery)
        {
            var playerSeed = GetPlayerSeed(player.playerId);
            foreach (PlayerRole role in System.Enum.GetValues(typeof(PlayerRole)))
            {
                var distance = role == preferredRole ? 0 : 1;
                player.SetRoleMastery(role, distance == 0 ? preferredMastery : 42 + (int)role * 3);
                player.SetRoleAptitude(role, distance == 0 ? 82 : 50 + ((playerSeed + (int)role * 11) % 16));
            }
        }

        private static int GetPlayerSeed(string playerId)
        {
            var seed = 0;
            for (var i = 0; i < playerId.Length; i++)
            {
                seed += playerId[i];
            }

            return seed;
        }

        private static T ParseEnum<T>(string value, T fallback) where T : struct
        {
            T parsed;
            return !string.IsNullOrEmpty(value) && System.Enum.TryParse(value, true, out parsed) ? parsed : fallback;
        }

        private static void ApplyWeaponMastery(PlayerData player, List<DemoNamedScoreConfig> scores)
        {
            if (scores == null)
            {
                return;
            }

            foreach (var score in scores)
            {
                player.SetWeaponMastery(ParseEnum(score.key, WeaponType.Ar), score.value);
            }
        }

        private static void ApplyRoleScores(Dictionary<PlayerRole, int> target, List<DemoNamedScoreConfig> scores)
        {
            if (scores == null)
            {
                return;
            }

            foreach (var score in scores)
            {
                target[ParseEnum(score.key, PlayerRole.Assault)] = score.value;
            }
        }

        private static void ApplyTacticScores(PlayerData player, List<DemoNamedScoreConfig> scores)
        {
            if (scores == null || scores.Count == 0)
            {
                player.SetTacticUnderstanding(TacticType.Aggressive, 55);
                player.SetTacticUnderstanding(TacticType.Stable, 62);
                player.SetTacticUnderstanding(TacticType.Balanced, 58);
                return;
            }

            foreach (var score in scores)
            {
                player.SetTacticUnderstanding(ParseEnum(score.key, TacticType.Stable), score.value);
            }
        }
    }
}

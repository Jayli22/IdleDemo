using System;
using System.Collections.Generic;
using UnityEngine;

namespace IdleDemo.Data
{
    [Serializable]
    internal sealed class DemoScenarioConfig
    {
        public string mapId = "bermuda";
        public string tournamentId = "rookie_cup";
        public int enemyDifficulty = 52;
        public int randomSeed = 1001;
        public float randomVariance = 0.05f;
        public string opponentStyle = "VeteranBalanced";
        public string tactic = "Stable";
        public string lootPreference = "Balanced";
        public string midMatchDecision = "HoldEdge";
        public List<DemoPlayerConfig> players = new List<DemoPlayerConfig>();
    }

    [Serializable]
    internal sealed class DemoPlayerConfig
    {
        public string playerId;
        public string displayName;
        public string rarity = "Rare";
        public string preferredRole = "Assault";
        public string trainingFocus = "Shooting";
        public string learningAbility = "B";
        public string styleTag;
        public int awareness = 60;
        public int reaction = 62;
        public int communication = 55;
        public int pressureResistance = 64;
        public int brMastery = 45;
        public int mapMastery = 55;
        public int shooting = 58;
        public int matchExperience = 38;
        public int staminaBase = 62;
        public int teamChemistry = 58;
        public int morale = 65;
        public int currentStamina = 85;
        public int mindset = 60;
        public int primaryRoleMastery = 60;
        public List<DemoNamedScoreConfig> weaponMasteries = new List<DemoNamedScoreConfig>();
        public List<DemoNamedScoreConfig> roleMasteries = new List<DemoNamedScoreConfig>();
        public List<DemoNamedScoreConfig> roleAptitudes = new List<DemoNamedScoreConfig>();
        public List<DemoNamedScoreConfig> tacticUnderstanding = new List<DemoNamedScoreConfig>();
    }

    [Serializable]
    internal sealed class DemoNamedScoreConfig
    {
        public string key;
        public int value;
    }

    internal static class DemoScenarioConfigLoader
    {
        public const string ResourcePath = "IdleDemo/Configs/DemoScenarioConfig";

        public static DemoScenarioConfig LoadRookieCupConfig()
        {
            DemoScenarioConfig config;
            string error;
            if (TryLoadExternalRookieCupConfig(out config, out error))
            {
                return config;
            }

            Debug.LogWarning("IdleDemo scenario config fallback used: " + error);
            return CreateFallback();
        }

        public static bool TryLoadExternalRookieCupConfig(out DemoScenarioConfig config, out string error)
        {
            config = null;
            var asset = Resources.Load<TextAsset>(ResourcePath);
            if (asset == null)
            {
                error = "Missing Resources/" + ResourcePath + ".json";
                return false;
            }

            try
            {
                config = JsonUtility.FromJson<DemoScenarioConfig>(asset.text);
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }

            return ValidateConfig(config, out error);
        }

        internal static bool ValidateConfig(DemoScenarioConfig config, out string error)
        {
            if (config == null)
            {
                error = "Config JSON parsed to null.";
                return false;
            }

            if (config.players == null || config.players.Count < 4)
            {
                error = "Config must define at least four players.";
                return false;
            }

            if (string.IsNullOrEmpty(config.mapId) || string.IsNullOrEmpty(config.tournamentId))
            {
                error = "Config must define mapId and tournamentId.";
                return false;
            }

            if (config.enemyDifficulty < 1 || config.enemyDifficulty > 100)
            {
                error = "enemyDifficulty must be in range 1-100.";
                return false;
            }

            if (config.randomVariance < 0f || config.randomVariance > 1f)
            {
                error = "randomVariance must be in range 0-1.";
                return false;
            }

            if (!IsEnum<OpponentStyleType>(config.opponentStyle)
                || !IsEnum<TacticType>(config.tactic)
                || !IsEnum<LootPreferenceType>(config.lootPreference)
                || !IsEnum<MidMatchDecisionType>(config.midMatchDecision))
            {
                error = "Config contains an invalid match enum value.";
                return false;
            }

            for (var i = 0; i < config.players.Count; i++)
            {
                var player = config.players[i];
                if (string.IsNullOrEmpty(player.playerId) || string.IsNullOrEmpty(player.displayName))
                {
                    error = "Player config at index " + i + " is missing id or display name.";
                    return false;
                }

                if (!IsEnum<PlayerRarity>(player.rarity)
                    || !IsEnum<PlayerRole>(player.preferredRole)
                    || !IsEnum<TrainingFocusType>(player.trainingFocus)
                    || !IsEnum<LearningAbility>(player.learningAbility))
                {
                    error = "Player config at index " + i + " contains an invalid enum value.";
                    return false;
                }

                if (!IsScore(player.awareness) || !IsScore(player.reaction) || !IsScore(player.communication)
                    || !IsScore(player.pressureResistance) || !IsScore(player.brMastery) || !IsScore(player.mapMastery)
                    || !IsScore(player.shooting) || !IsScore(player.matchExperience) || !IsScore(player.staminaBase)
                    || !IsScore(player.teamChemistry) || !IsScore(player.morale) || !IsScore(player.currentStamina)
                    || !IsScore(player.mindset) || !IsScore(player.primaryRoleMastery))
                {
                    error = "Player config at index " + i + " has a score outside 0-100.";
                    return false;
                }

                if (!ValidateNamedScores<WeaponType>(player.weaponMasteries, out error)
                    || !ValidateNamedScores<PlayerRole>(player.roleMasteries, out error)
                    || !ValidateNamedScores<PlayerRole>(player.roleAptitudes, out error)
                    || !ValidateNamedScores<TacticType>(player.tacticUnderstanding, out error))
                {
                    error = "Player config at index " + i + ": " + error;
                    return false;
                }
            }

            error = null;
            return true;
        }

        private static bool ValidateNamedScores<T>(List<DemoNamedScoreConfig> scores, out string error) where T : struct
        {
            if (scores == null)
            {
                error = null;
                return true;
            }

            foreach (var score in scores)
            {
                if (!IsEnum<T>(score.key))
                {
                    error = "invalid score key " + score.key + ".";
                    return false;
                }

                if (!IsScore(score.value))
                {
                    error = "score " + score.key + " is outside 0-100.";
                    return false;
                }
            }

            error = null;
            return true;
        }

        private static bool IsEnum<T>(string value) where T : struct
        {
            T parsed;
            return !string.IsNullOrEmpty(value) && Enum.TryParse(value, true, out parsed);
        }

        private static bool IsScore(int value)
        {
            return value >= 0 && value <= 100;
        }

        private static DemoScenarioConfig CreateFallback()
        {
            var config = new DemoScenarioConfig();
            config.players.Add(CreateFallbackPlayer("P001", "Ryan", "Assault", "A", "Smg", 72, 70, "Entry core"));
            config.players.Add(CreateFallbackPlayer("P002", "Luca", "Sniper", "B", "Sniper", 68, 62, "Long-range pressure"));
            config.players.Add(CreateFallbackPlayer("P003", "Mina", "Commander", "A", "Ar", 60, 58, "Calm shot caller"));
            config.players.Add(CreateFallbackPlayer("P004", "Diego", "Support", "B", "Lmg", 56, 54, "Team stabilizer"));
            return config;
        }

        private static DemoPlayerConfig CreateFallbackPlayer(string id, string name, string role, string learning, string weapon, int weaponMastery, int roleMastery, string styleTag)
        {
            var config = new DemoPlayerConfig
            {
                playerId = id,
                displayName = name,
                rarity = "Rare",
                preferredRole = role,
                trainingFocus = "Shooting",
                learningAbility = learning,
                styleTag = styleTag,
                awareness = 60,
                reaction = role == "Assault" ? 78 : 62,
                communication = role == "Commander" || role == "Support" ? 72 : 55,
                pressureResistance = 64,
                brMastery = 45,
                mapMastery = 55,
                shooting = role == "Assault" || role == "Sniper" ? 70 : 58,
                matchExperience = 38,
                staminaBase = 62,
                teamChemistry = 58,
                morale = 65,
                currentStamina = 85,
                mindset = 60,
                primaryRoleMastery = roleMastery
            };
            config.weaponMasteries.Add(new DemoNamedScoreConfig { key = weapon, value = weaponMastery });
            config.tacticUnderstanding.Add(new DemoNamedScoreConfig { key = "Aggressive", value = 55 });
            config.tacticUnderstanding.Add(new DemoNamedScoreConfig { key = "Stable", value = 62 });
            config.tacticUnderstanding.Add(new DemoNamedScoreConfig { key = "Balanced", value = 58 });
            return config;
        }
    }
}

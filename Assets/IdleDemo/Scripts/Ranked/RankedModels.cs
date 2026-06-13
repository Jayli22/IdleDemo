using System;
using System.Collections.Generic;

namespace IdleDemo.Ranked
{
    [Serializable]
    public sealed class RankedState
    {
        public int score = RankedDefaults.InitialScore;
        public string tierName = RankedDefaults.InitialTierName;
        public int tierProgress;
        public int totalTicks;
        public int matchesPlayed;
        public int winStreak;
        public List<RankedEventSummary> recentEvents = new List<RankedEventSummary>();
    }

    [Serializable]
    public sealed class RankedEventSummary
    {
        public string eventType;
        public string description;
        public int scoreChange;
        public int fansChange;
        public int fundsChange;
        public int heatChange;
        public string timestamp;
    }

    public static class RankedDefaults
    {
        public const int InitialScore = 1000;
        public const string InitialTierName = "Bronze III";
        public const int MinScore = 0;
        public const int MaxScore = 9999;
        public const int MinProgress = 0;
        public const int MaxProgress = 100;
        public const int MaxRecentEvents = 10;
    }

    public sealed class RankedTierConfig
    {
        public readonly string tierName;
        public readonly int minScore;
        public readonly int maxScore;

        public RankedTierConfig(string tierName, int minScore, int maxScore)
        {
            this.tierName = tierName;
            this.minScore = minScore;
            this.maxScore = maxScore;
        }
    }

    public static class RankedTierCatalog
    {
        public static readonly List<RankedTierConfig> Tiers = new List<RankedTierConfig>
        {
            new RankedTierConfig("Bronze III", 0, 1099),
            new RankedTierConfig("Bronze II", 1100, 1199),
            new RankedTierConfig("Bronze I", 1200, 1299),
            new RankedTierConfig("Silver III", 1300, 1399),
            new RankedTierConfig("Silver II", 1400, 1499),
            new RankedTierConfig("Silver I", 1500, 1599),
            new RankedTierConfig("Gold III", 1600, 1699),
            new RankedTierConfig("Gold II", 1700, 1799),
            new RankedTierConfig("Gold I", 1800, 1999),
            new RankedTierConfig("Platinum", 2000, 2499),
            new RankedTierConfig("Diamond", 2500, 2999),
            new RankedTierConfig("Heroic", 3000, 3999),
            new RankedTierConfig("Grandmaster", 4000, 9999)
        };

        public static RankedTierConfig ResolveTier(int score)
        {
            for (var i = Tiers.Count - 1; i >= 0; i--)
            {
                if (score >= Tiers[i].minScore)
                {
                    return Tiers[i];
                }
            }

            return Tiers[0];
        }
    }
}

using System;

namespace IdleDemo.Ranked
{
    public sealed class RankedProgressionService
    {
        public RankedState CreateDefault()
        {
            return new RankedState
            {
                score = RankedDefaults.InitialScore,
                tierName = RankedDefaults.InitialTierName,
                tierProgress = 0,
                totalTicks = 0,
                matchesPlayed = 0,
                winStreak = 0
            };
        }

        public void ApplyScoreChange(RankedState state, int scoreChange, Random rng)
        {
            if (state == null)
            {
                return;
            }

            state.score = Math.Max(RankedDefaults.MinScore, Math.Min(RankedDefaults.MaxScore, state.score + scoreChange));
            var tier = RankedTierCatalog.ResolveTier(state.score);
            state.tierName = tier.tierName;
            state.tierProgress = CalculateTierProgress(state.score, tier);
        }

        public void AddEvent(RankedState state, RankedEventSummary summary)
        {
            if (state == null || summary == null)
            {
                return;
            }

            state.recentEvents.Add(summary);
            while (state.recentEvents.Count > RankedDefaults.MaxRecentEvents)
            {
                state.recentEvents.RemoveAt(0);
            }
        }

        public int CalculateTierProgress(int score, RankedTierConfig tier)
        {
            if (tier == null || tier.maxScore <= tier.minScore)
            {
                return 0;
            }

            var range = tier.maxScore - tier.minScore + 1;
            var offset = score - tier.minScore;
            var progress = (int)(offset * 100.0 / range);
            return Math.Max(RankedDefaults.MinProgress, Math.Min(RankedDefaults.MaxProgress, progress));
        }

        public bool IsTierPromotion(RankedState before, RankedState after)
        {
            if (before == null || after == null)
            {
                return false;
            }

            return before.tierName != after.tierName;
        }
    }
}

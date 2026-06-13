using IdleDemo.Ranked;
using IdleDemo.Share;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        private void ProcessRankedTick()
        {
            if (rankedState == null)
            {
                rankedState = rankedProgressionService.CreateDefault();
            }

            var previousTier = rankedState.tierName;
            var previousProgress = rankedState.tierProgress;

            var randomSeed = club.day * 1000 + rankedState.totalTicks + (int)(UnityEngine.Time.time * 100) % 1000;
            var result = rankedSimulationService.SimulateTick(rankedState, players, selectedTactic, randomSeed);

            var summary = RankedEventTextService.FormatTickResult(result);
            AddLog(summary, false);

            club.fans += result.totalFansChange;
            club.funds += result.totalFundsChange;

            if (result.isTierPromotion)
            {
                AddLog("段位晋升: " + result.previousTier + " -> " + result.newTier);
                lastRankedPreviousTier = previousTier;
                currentShareSource = ShareModalSource.RankPromotion;
                currentShareTrigger = shareCardService.BuildRankedTrigger(rankedState, previousTier);
            }
            else if (previousProgress < 80 && rankedState.tierProgress >= 80)
            {
                AddLog("段位突破: " + rankedState.tierName + " 进度达到 " + rankedState.tierProgress + "%");
                lastRankedPreviousTier = previousTier;
                currentShareSource = ShareModalSource.TierBreakthrough;
                currentShareTrigger = shareCardService.BuildRankedTrigger(rankedState, previousTier);
            }

            MarkUguiDirty();
        }

        public RankedState GetRankedState()
        {
            return rankedState;
        }
    }
}

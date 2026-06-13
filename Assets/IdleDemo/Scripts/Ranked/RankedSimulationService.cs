using System;
using System.Collections.Generic;
using IdleDemo.Data;

namespace IdleDemo.Ranked
{
    public sealed class RankedSimulationService
    {
        private const int MinEventsPerTick = 1;
        private const int MaxEventsPerTick = 3;

        public RankedTickResult SimulateTick(
            RankedState state,
            List<PlayerData> players,
            Data.TacticType tactic,
            int randomSeed)
        {
            if (state == null)
            {
                state = new RankedState();
            }

            var rng = new Random(randomSeed);
            var eventCount = rng.Next(MinEventsPerTick, MaxEventsPerTick + 1);
            var events = new List<RankedTickEvent>();
            var totalScoreChange = 0;
            var totalFansChange = 0;
            var totalFundsChange = 0;
            var totalHeatChange = 0;

            for (var i = 0; i < eventCount; i++)
            {
                var evt = GenerateEvent(state, players, tactic, rng);
                events.Add(evt);
                totalScoreChange += evt.scoreChange;
                totalFansChange += evt.fansChange;
                totalFundsChange += evt.fundsChange;
                totalHeatChange += evt.heatChange;
            }

            var previousTier = state.tierName;
            state.score = Math.Max(RankedDefaults.MinScore, Math.Min(RankedDefaults.MaxScore, state.score + totalScoreChange));
            var newTier = RankedTierCatalog.ResolveTier(state.score);
            state.tierName = newTier.tierName;
            state.tierProgress = CalculateProgress(state.score, newTier);
            state.totalTicks++;
            state.matchesPlayed++;

            if (totalScoreChange > 0)
            {
                state.winStreak++;
            }
            else if (totalScoreChange < 0)
            {
                state.winStreak = 0;
            }

            var summary = new RankedEventSummary
            {
                eventType = "RankedTick",
                description = BuildTickDescription(events),
                scoreChange = totalScoreChange,
                fansChange = totalFansChange,
                fundsChange = totalFundsChange,
                heatChange = totalHeatChange,
                timestamp = DateTime.Now.ToString("HH:mm:ss")
            };
            state.recentEvents.Add(summary);
            while (state.recentEvents.Count > RankedDefaults.MaxRecentEvents)
            {
                state.recentEvents.RemoveAt(0);
            }

            return new RankedTickResult
            {
                events = events,
                totalScoreChange = totalScoreChange,
                totalFansChange = totalFansChange,
                totalFundsChange = totalFundsChange,
                totalHeatChange = totalHeatChange,
                previousTier = previousTier,
                newTier = newTier.tierName,
                isTierPromotion = previousTier != newTier.tierName,
                newScore = state.score,
                newProgress = state.tierProgress,
                winStreak = state.winStreak
            };
        }

        private RankedTickEvent GenerateEvent(
            RankedState state,
            List<PlayerData> players,
            Data.TacticType tactic,
            Random rng)
        {
            var eventType = SelectEventType(tactic, rng);
            var scoreChange = CalculateScoreChange(eventType, players, tactic, rng);
            var fansChange = CalculateFansChange(eventType, rng);
            var fundsChange = CalculateFundsChange(eventType, rng);
            var heatChange = CalculateHeatChange(eventType, rng);

            return new RankedTickEvent
            {
                eventType = eventType,
                description = GenerateEventDescription(eventType, rng),
                scoreChange = scoreChange,
                fansChange = fansChange,
                fundsChange = fundsChange,
                heatChange = heatChange,
                brPhase = SelectBrPhase(eventType, rng)
            };
        }

        private RankedEventType SelectEventType(Data.TacticType tactic, Random rng)
        {
            var roll = rng.Next(100);
            if (tactic == Data.TacticType.Aggressive)
            {
                if (roll < 35) return RankedEventType.Elimination;
                if (roll < 55) return RankedEventType.Assist;
                if (roll < 70) return RankedEventType.Rotation;
                if (roll < 85) return RankedEventType.Loot;
                return RankedEventType.Circle;
            }
            else if (tactic == Data.TacticType.Stable)
            {
                if (roll < 20) return RankedEventType.Elimination;
                if (roll < 35) return RankedEventType.Assist;
                if (roll < 55) return RankedEventType.Rotation;
                if (roll < 75) return RankedEventType.Loot;
                return RankedEventType.Circle;
            }
            else
            {
                if (roll < 25) return RankedEventType.Elimination;
                if (roll < 45) return RankedEventType.Assist;
                if (roll < 60) return RankedEventType.Rotation;
                if (roll < 80) return RankedEventType.Loot;
                return RankedEventType.Circle;
            }
        }

        private int CalculateScoreChange(RankedEventType eventType, List<PlayerData> players, Data.TacticType tactic, Random rng)
        {
            var baseChange = 0;
            switch (eventType)
            {
                case RankedEventType.Elimination:
                    baseChange = rng.Next(8, 18);
                    break;
                case RankedEventType.Assist:
                    baseChange = rng.Next(3, 10);
                    break;
                case RankedEventType.Rotation:
                    baseChange = rng.Next(2, 8);
                    break;
                case RankedEventType.Loot:
                    baseChange = rng.Next(1, 5);
                    break;
                case RankedEventType.Circle:
                    baseChange = rng.Next(1, 4);
                    break;
            }

            if (players != null && players.Count > 0)
            {
                var avgSkill = 0f;
                foreach (var p in players)
                {
                    avgSkill += (p.growth.shooting + p.growth.brMastery + p.growth.mapMastery) / 3f;
                }
                avgSkill /= players.Count;
                var skillMultiplier = 0.8f + (avgSkill / 100f) * 0.4f;
                baseChange = (int)(baseChange * skillMultiplier);
            }

            return baseChange;
        }

        private int CalculateFansChange(RankedEventType eventType, Random rng)
        {
            switch (eventType)
            {
                case RankedEventType.Elimination:
                    return rng.Next(2, 6);
                case RankedEventType.Assist:
                    return rng.Next(1, 3);
                default:
                    return rng.Next(0, 2);
            }
        }

        private int CalculateFundsChange(RankedEventType eventType, Random rng)
        {
            switch (eventType)
            {
                case RankedEventType.Elimination:
                    return rng.Next(5, 15);
                case RankedEventType.Assist:
                    return rng.Next(2, 8);
                default:
                    return rng.Next(0, 5);
            }
        }

        private int CalculateHeatChange(RankedEventType eventType, Random rng)
        {
            switch (eventType)
            {
                case RankedEventType.Elimination:
                    return rng.Next(3, 8);
                case RankedEventType.Assist:
                    return rng.Next(1, 4);
                default:
                    return rng.Next(0, 2);
            }
        }

        private string GenerateEventDescription(RankedEventType eventType, Random rng)
        {
            switch (eventType)
            {
                case RankedEventType.Elimination:
                    var eliminations = new[] { "击倒一名敌人", "精准射击淘汰对手", "近战击杀", "远程狙击淘汰" };
                    return eliminations[rng.Next(eliminations.Length)];
                case RankedEventType.Assist:
                    var assists = new[] { "助攻队友击杀", "火力压制配合淘汰", "提供视野支援" };
                    return assists[rng.Next(assists.Length)];
                case RankedEventType.Rotation:
                    var rotations = new[] { "安全转移至新区域", "提前进圈占据有利位置", "避开战斗成功转移" };
                    return rotations[rng.Next(rotations.Length)];
                case RankedEventType.Loot:
                    var loots = new[] { "搜刮到优质装备", "找到高级武器配件", "收集到充足补给" };
                    return loots[rng.Next(loots.Length)];
                case RankedEventType.Circle:
                    var circles = new[] { "成功进入安全区", "卡住毒圈边缘位置", "提前预判缩圈方向" };
                    return circles[rng.Next(circles.Length)];
                default:
                    return "完成排位事件";
            }
        }

        private BrPhase SelectBrPhase(RankedEventType eventType, Random rng)
        {
            switch (eventType)
            {
                case RankedEventType.Loot:
                    return BrPhase.Loot;
                case RankedEventType.Rotation:
                    return rng.Next(2) == 0 ? BrPhase.MidGame : BrPhase.LateGame;
                case RankedEventType.Circle:
                    return BrPhase.Circle;
                case RankedEventType.Elimination:
                case RankedEventType.Assist:
                    var roll = rng.Next(100);
                    if (roll < 30) return BrPhase.EarlyGame;
                    if (roll < 60) return BrPhase.MidGame;
                    return BrPhase.LateGame;
                default:
                    return BrPhase.MidGame;
            }
        }

        private string BuildTickDescription(List<RankedTickEvent> events)
        {
            var parts = new List<string>();
            foreach (var evt in events)
            {
                parts.Add(evt.description);
            }
            return string.Join("; ", parts.ToArray());
        }

        private int CalculateProgress(int score, RankedTierConfig tier)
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
    }

    public sealed class RankedTickResult
    {
        public List<RankedTickEvent> events;
        public int totalScoreChange;
        public int totalFansChange;
        public int totalFundsChange;
        public int totalHeatChange;
        public string previousTier;
        public string newTier;
        public bool isTierPromotion;
        public int newScore;
        public int newProgress;
        public int winStreak;
    }

    public sealed class RankedTickEvent
    {
        public RankedEventType eventType;
        public string description;
        public int scoreChange;
        public int fansChange;
        public int fundsChange;
        public int heatChange;
        public BrPhase brPhase;
    }

    public enum RankedEventType
    {
        Elimination,
        Assist,
        Rotation,
        Loot,
        Circle
    }

    public enum BrPhase
    {
        EarlyGame,
        Loot,
        MidGame,
        LateGame,
        Circle,
        FinalCircle
    }
}

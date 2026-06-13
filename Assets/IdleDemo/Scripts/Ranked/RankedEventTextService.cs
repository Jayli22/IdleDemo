using System.Collections.Generic;

namespace IdleDemo.Ranked
{
    public static class RankedEventTextService
    {
        public static string FormatTickResult(RankedTickResult result)
        {
            if (result == null)
            {
                return string.Empty;
            }

            var lines = new List<string>();
            lines.Add("【排位验证】");
            lines.Add("排位分变化: " + FormatScoreChange(result.totalScoreChange));
            lines.Add("粉丝变化: " + FormatChange(result.totalFansChange));
            lines.Add("资金变化: " + FormatChange(result.totalFundsChange));
            lines.Add("热度变化: " + FormatChange(result.totalHeatChange));

            if (result.isTierPromotion)
            {
                lines.Add("段位变化: " + result.previousTier + " -> " + result.newTier);
            }
            else
            {
                lines.Add("当前段位: " + result.newTier + " (" + result.newProgress + "%)");
            }

            lines.Add("");
            lines.Add("事件详情:");
            foreach (var evt in result.events)
            {
                lines.Add("  - " + evt.description + " " + FormatScoreChange(evt.scoreChange));
            }

            return string.Join("\n", lines.ToArray());
        }

        public static string FormatScoreChange(int change)
        {
            if (change > 0)
            {
                return "+" + change;
            }
            return change.ToString();
        }

        public static string FormatChange(int change)
        {
            if (change > 0)
            {
                return "+" + change;
            }
            return change.ToString();
        }

        public static string GetBrPhaseName(BrPhase phase)
        {
            switch (phase)
            {
                case BrPhase.EarlyGame:
                    return "前期";
                case BrPhase.Loot:
                    return "搜刮";
                case BrPhase.MidGame:
                    return "中期";
                case BrPhase.LateGame:
                    return "后期";
                case BrPhase.Circle:
                    return "进圈";
                case BrPhase.FinalCircle:
                    return "决赛圈";
                default:
                    return "未知";
            }
        }

        public static string GetEventTypeName(RankedEventType eventType)
        {
            switch (eventType)
            {
                case RankedEventType.Elimination:
                    return "击倒";
                case RankedEventType.Assist:
                    return "助攻";
                case RankedEventType.Rotation:
                    return "转移";
                case RankedEventType.Loot:
                    return "搜刮";
                case RankedEventType.Circle:
                    return "进圈";
                default:
                    return "其他";
            }
        }

        public static string BuildEventDetailLine(RankedTickEvent evt)
        {
            return GetBrPhaseName(evt.brPhase) + " - " + evt.description + " " + FormatScoreChange(evt.scoreChange);
        }
    }
}

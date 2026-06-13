using System;
using System.Collections.Generic;
using IdleDemo.Data;

namespace IdleDemo.Club
{
    public readonly struct SeasonContentBeat
    {
        public readonly int day;
        public readonly string title;
        public readonly string opponentBrief;
        public readonly string setupHook;
        public readonly string shareHook;
        public readonly TacticType recommendedTactic;
        public readonly LootPreferenceType recommendedLoot;
        public readonly MidMatchDecisionType recommendedDecision;

        public SeasonContentBeat(
            int day,
            string title,
            string opponentBrief,
            string setupHook,
            string shareHook,
            TacticType recommendedTactic,
            LootPreferenceType recommendedLoot,
            MidMatchDecisionType recommendedDecision)
        {
            this.day = day;
            this.title = title;
            this.opponentBrief = opponentBrief;
            this.setupHook = setupHook;
            this.shareHook = shareHook;
            this.recommendedTactic = recommendedTactic;
            this.recommendedLoot = recommendedLoot;
            this.recommendedDecision = recommendedDecision;
        }

        public List<string> ToDisplayLines()
        {
            var lines = new List<string>();
            lines.Add("第 " + day + " 天：" + title);
            lines.Add("对手：" + opponentBrief);
            lines.Add("配置：" + setupHook);
            lines.Add(BuildRecommendedSetupLine());
            lines.Add("分享：" + shareHook);
            return lines;
        }

        public string BuildRecommendedSetupLine()
        {
            return "推荐：" + DescribeTactic(recommendedTactic) + " / " + DescribeLoot(recommendedLoot) + " / " + DescribeDecision(recommendedDecision);
        }

        private static string DescribeTactic(TacticType tactic)
        {
            switch (tactic)
            {
                case TacticType.Aggressive:
                    return "激进进攻";
                case TacticType.Stable:
                    return "稳健运营";
                case TacticType.Balanced:
                    return "均衡推进";
                default:
                    return tactic.ToString();
            }
        }

        private static string DescribeLoot(LootPreferenceType preference)
        {
            switch (preference)
            {
                case LootPreferenceType.CloseRange:
                    return "近战武器";
                case LootPreferenceType.Rifle:
                    return "稳定步枪";
                case LootPreferenceType.LongRange:
                    return "远程武器";
                case LootPreferenceType.Balanced:
                    return "均衡装备";
                default:
                    return preference.ToString();
            }
        }

        private static string DescribeDecision(MidMatchDecisionType decision)
        {
            switch (decision)
            {
                case MidMatchDecisionType.ChaseAirdrop:
                    return "追空投";
                case MidMatchDecisionType.HoldEdge:
                    return "稳圈边";
                case MidMatchDecisionType.HuntSolo:
                    return "抓独狼";
                case MidMatchDecisionType.ProtectPlacement:
                    return "保排名";
                default:
                    return decision.ToString();
            }
        }
    }

    public sealed class SeasonContentService
    {
        public SeasonContentBeat BuildBeat(ClubState club, int majorTournamentSeason, bool hasMatchReport)
        {
            var day = ClampDay(club == null ? 1 : club.day);
            var lateSeasonOffset = Math.Max(0, majorTournamentSeason - 7);
            if (club != null && club.day > 7)
            {
                day = 1 + ((club.day + lateSeasonOffset - 1) % 7);
            }

            switch (day)
            {
                case 1:
                    return new SeasonContentBeat(
                        day,
                        "新秀训练赛",
                        "均衡学院队，会暴露第一处弱势阶段。",
                        hasMatchReport ? "做一次战报驱动训练后再重打一场。" : "先用稳定战术入场，等待首份战报。",
                        "等第一次提升能被看见后再分享。",
                        TacticType.Stable,
                        LootPreferenceType.Balanced,
                        MidMatchDecisionType.HoldEdge);
                case 2:
                    return new SeasonContentBeat(
                        day,
                        "武器实验室",
                        "近战队伍，会惩罚武器适配差的阵容。",
                        "杯赛前让每个定位尽量匹配最高武器熟练度。",
                        "记录武器适配提升的前后变化。",
                        TacticType.Aggressive,
                        LootPreferenceType.CloseRange,
                        MidMatchDecisionType.HuntSolo);
                case 3:
                    return new SeasonContentBeat(
                        day,
                        "百慕大搜刮演练",
                        "贪资源的队伍，会制造资源压力和转移陷阱。",
                        "只调整一次搜刮偏好，再对比资源评分。",
                        "只有搜刮变化打出明确战报高光时再分享。",
                        TacticType.Balanced,
                        LootPreferenceType.Rifle,
                        MidMatchDecisionType.HoldEdge);
                case 4:
                    return new SeasonContentBeat(
                        day,
                        "试训焦点",
                        "灵活对手，会暴露阵容定位缺口。",
                        "等战报指出最弱定位后再打开招募。",
                        "把新签约选手作为故事钩子。",
                        TacticType.Stable,
                        LootPreferenceType.LongRange,
                        MidMatchDecisionType.ProtectPlacement);
                case 5:
                    return new SeasonContentBeat(
                        day,
                        "体能杯",
                        "消耗型队伍，会惩罚疲劳阵容。",
                        "重复使用核心阵容前先轮换或恢复体能。",
                        "展示队伍健康度变化，不只晒排名。",
                        TacticType.Stable,
                        LootPreferenceType.Balanced,
                        MidMatchDecisionType.ProtectPlacement);
                case 6:
                    return new SeasonContentBeat(
                        day,
                        "高光夜",
                        "激进主播队，会制造高击杀局面。",
                        "选择一种高上限战术，并保护高光选手。",
                        "从战报触发点生成最强分享卡。",
                        TacticType.Aggressive,
                        LootPreferenceType.CloseRange,
                        MidMatchDecisionType.ChaseAirdrop);
                default:
                    return new SeasonContentBeat(
                        day,
                        "小杯赛决赛",
                        "老牌均衡队，会检验首周完整循环。",
                        "把存下来的资源投向最新战报点名的阻塞点。",
                        "分享奖杯证据，或明确下一目标。",
                        TacticType.Balanced,
                        LootPreferenceType.LongRange,
                        MidMatchDecisionType.HoldEdge);
            }
        }

        private static int ClampDay(int day)
        {
            return Math.Max(1, Math.Min(7, day));
        }
    }
}

using System;
using System.Text;
using IdleDemo.Club;
using IdleDemo.Ranked;

namespace IdleDemo.UI
{
    public sealed class ClubHomeObjectiveContext
    {
        public ClubState club;
        public bool hasFullTeam;
        public bool hasMatchReport;
        public bool recruitObjectiveCompleted;
        public int commercialTicks;
        public bool teamClaimed;
        public bool recruitClaimed;
        public bool commercialClaimed;
        public bool tournamentClaimed;
        public int majorTournamentSeason = 1;
        public RankedState rankedState;
    }

    public sealed class ClubHomeObjectivePresenter
    {
        private readonly FirstWeekPlanService firstWeekPlanService = new FirstWeekPlanService();
        private readonly FirstWeekEconomyPlanService firstWeekEconomyPlanService = new FirstWeekEconomyPlanService();
        private readonly SeasonContentService seasonContentService = new SeasonContentService();

        public string BuildObjectiveText(ClubHomeObjectiveContext context)
        {
            var safeContext = context ?? new ClubHomeObjectiveContext();
            var club = safeContext.club ?? new ClubState();
            var sb = new StringBuilder();

            AppendRankedStatus(sb, safeContext);
            sb.AppendLine();
            AppendFirstWeekGuidance(sb, safeContext, club);
            sb.AppendLine();
            sb.AppendLine(FormatObjective("满编一支4人队伍", safeContext.hasFullTeam, safeContext.teamClaimed, "奖励：训练点 +6"));
            sb.AppendLine(FormatObjective("完成一次招募/签约", safeContext.recruitObjectiveCompleted, safeContext.recruitClaimed, "奖励：声望 +20，试训券 +1"));
            sb.AppendLine(FormatObjective("完成3次商业赛挂机", safeContext.commercialTicks >= 3, safeContext.commercialClaimed, "进度：" + Math.Min(3, Math.Max(0, safeContext.commercialTicks)) + "/3，奖励：资金 +600，粉丝 +120"));
            sb.AppendLine(FormatObjective("参加一次大型比赛", club.matchesPlayed > 0, safeContext.tournamentClaimed, "奖励：数据点 +10，友情点 +5"));
            return sb.ToString();
        }

        private void AppendRankedStatus(StringBuilder sb, ClubHomeObjectiveContext context)
        {
            var rankedState = context.rankedState;
            if (rankedState == null)
            {
                sb.AppendLine("排位状态：未初始化");
                return;
            }

            sb.AppendLine("【排位状态】");
            sb.AppendLine("段位：" + rankedState.tierName + " (" + rankedState.tierProgress + "%)");
            sb.AppendLine("排位分：" + rankedState.score);
            sb.AppendLine("连胜：" + rankedState.winStreak);

            sb.AppendLine();
            sb.AppendLine("【推荐行动】");
            var recommendation = BuildRecommendation(context);
            sb.AppendLine(recommendation);

            sb.AppendLine();
            sb.AppendLine("【预计收益】");
            var projection = BuildProjection(rankedState);
            sb.AppendLine(projection);

            if (rankedState.recentEvents != null && rankedState.recentEvents.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("【正在发生】");
                var count = Math.Min(5, rankedState.recentEvents.Count);
                for (var i = rankedState.recentEvents.Count - count; i < rankedState.recentEvents.Count; i++)
                {
                    var evt = rankedState.recentEvents[i];
                    sb.AppendLine("  - " + evt.description + " " + FormatScoreChange(evt.scoreChange));
                }
            }
        }

        private static string BuildRecommendation(ClubHomeObjectiveContext context)
        {
            if (!context.hasFullTeam)
            {
                return "优先满编 4 人队伍，解锁团队训练和大型比赛。";
            }

            if (!context.hasMatchReport)
            {
                return "完成一次大型比赛，获取战报和排位验证数据。";
            }

            if (context.rankedState != null && context.rankedState.winStreak >= 3)
            {
                return "连胜状态良好，继续训练保持势头冲击更高段位。";
            }

            return "进行一次训练，然后通过排位验证成长效果。";
        }

        private static string BuildProjection(RankedState rankedState)
        {
            if (rankedState == null)
            {
                return "暂无预测数据。";
            }

            var nextTierScore = GetNextTierScore(rankedState.score);
            var scoreNeeded = nextTierScore - rankedState.score;
            if (scoreNeeded <= 0)
            {
                return "已达到最高段位，继续冲击连胜纪录！";
            }

            var estimatedTicks = scoreNeeded / 15;
            return "距离下一段位约需 " + estimatedTicks + " 次验证，预计收益：排位分 +" + (estimatedTicks * 15) + "，粉丝 +" + (estimatedTicks * 5) + "。";
        }

        private static int GetNextTierScore(int currentScore)
        {
            for (var i = 0; i < RankedTierCatalog.Tiers.Count; i++)
            {
                if (currentScore < RankedTierCatalog.Tiers[i].maxScore)
                {
                    return RankedTierCatalog.Tiers[i].maxScore + 1;
                }
            }
            return 9999;
        }

        private static string FormatScoreChange(int change)
        {
            if (change > 0)
            {
                return "+" + change;
            }
            return change.ToString();
        }

        private void AppendFirstWeekGuidance(StringBuilder sb, ClubHomeObjectiveContext context, ClubState club)
        {
            sb.AppendLine("首周路线：");
            var firstWeekPlan = firstWeekPlanService.BuildPlan(club, context.hasFullTeam, context.hasMatchReport);
            foreach (var item in firstWeekPlan)
            {
                sb.AppendLine("- " + item);
            }

            sb.AppendLine("本周经济：");
            var economyPlan = firstWeekEconomyPlanService.BuildPlan(club, context.hasFullTeam);
            foreach (var item in economyPlan.ToDisplayLines(club))
            {
                sb.AppendLine("- " + item);
            }

            sb.AppendLine("内容节奏：");
            var contentBeat = seasonContentService.BuildBeat(club, context.majorTournamentSeason, context.hasMatchReport);
            foreach (var item in contentBeat.ToDisplayLines())
            {
                sb.AppendLine("- " + item);
            }
        }

        private static string FormatObjective(string title, bool completed, bool claimed, string reward)
        {
            return (claimed ? "[已领取] " : completed ? "[可领取] " : "[进行中] ") + title + " / " + reward;
        }
    }
}

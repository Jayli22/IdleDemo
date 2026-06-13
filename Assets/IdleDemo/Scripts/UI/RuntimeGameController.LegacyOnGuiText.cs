#if IDLEDEMO_LEGACY_ONGUI
using System.Text;
using IdleDemo.Data;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        private string BuildPageText()
        {
            switch (currentPage)
            {
                case Page.Players:
                    return BuildPlayersText();
                case Page.Teams:
                    return BuildTeamsText();
                case Page.Training:
                    return BuildTrainingText();
                case Page.Match:
                    return BuildMatchText();
                case Page.Recruit:
                    return BuildRecruitText();
                case Page.Showcase:
                    return BuildShowcaseText();
                case Page.Questions:
                    return BuildQuestionsText();
                default:
                    return BuildHomeText();
            }
        }

        private string BuildHomeText()
        {
            return BuildHeader()
                   + "\n\n核心闭环：招募选手 -> 编成4人队伍 -> 指派队伍挂机行动 -> 手动参加定时大型比赛\n"
                   + "\n俱乐部评级：" + GetClubRating() + " / " + GetNextClubRatingHint()
                   + "\n队伍上限：" + teams.Count + "/" + GetTeamLimit()
                   + "\n当前招募档位：" + recruitmentService.DescribeReputationTier(club.reputation)
                   + "\n大型比赛：" + (majorTournamentAvailable ? "可参加" : "冷却中，约 " + GetMajorTournamentRemainingSeconds().ToString("0") + " 秒后开放")
                   + "\n今日目标：\n" + BuildObjectiveText()
                   + "\n挂机队伍：\n" + BuildTeamsText()
                   + "\n最新大型比赛战报：\n" + (lastReport == null ? "暂无，等待大型比赛开放后选择队伍参赛。" : lastReport.headline + "\n" + lastReport.summary)
                   + "\n\n活动记录：\n" + BuildLog();
        }

        private string BuildPlayersText()
        {
            var sb = new StringBuilder();
            sb.AppendLine(BuildHeader());
            sb.AppendLine();
            foreach (var player in players)
            {
                sb.AppendLine(DescribePlayer(player));
                sb.AppendLine();
            }

            return sb.ToString();
        }

        private string BuildTeamsText()
        {
            if (teams.Count == 0)
            {
                return "暂无队伍。";
            }

            var sb = new StringBuilder();
            for (var i = 0; i < teams.Count; i++)
            {
                var team = teams[i];
                sb.AppendLine((i == selectedTeamIndex ? "* " : "- ") + team.teamName
                              + " [" + DescribeTeamAction(team.actionType) + "] "
                              + GetTeamPlayers(team).Count + "/" + TeamSize
                              + " Tick " + team.completedTicks);
                sb.AppendLine("  " + DescribeTeamRoster(team));
            }

            return sb.ToString();
        }

        private string BuildTrainingText()
        {
            return BuildHeader()
                   + "\n\n训练设施：枪械训练场、地图分析室、团队训练室、复盘室、体能中心、心理辅导室\n"
                   + "Demo 使用占位收益，不作为正式经济数值。\n\n"
                   + BuildLog();
        }

        private string BuildMatchText()
        {
            return BuildHeader()
                   + "\n\n当前战术：" + selectedTactic
                   + "\n当前搜刮偏好：" + selectedLoot
                   + "\n对手情报：" + DescribeOpponentStyle(selectedOpponentStyle)
                   + "\n赛中决策：" + DescribeMidMatchDecision(selectedMidMatchDecision)
                   + "\n大型比赛：赛季杯 S" + majorTournamentSeason + " / Bermuda / 16队 / " + (majorTournamentAvailable ? "可参加" : "冷却中")
                   + "\n当前参赛队伍：" + (GetSelectedTeam() == null ? "无" : GetSelectedTeam().teamName + " - " + DescribeTeamRoster(GetSelectedTeam()))
                   + "\n说明：大型比赛不是常驻入口，开放后手动选择 4 人队伍参赛，奖励远高于商业赛挂机。\n\n"
                   + "最近战报：\n" + BuildReportText();
        }

        private string BuildRecruitText()
        {
            return BuildHeader()
                   + "\n\n试训券：" + club.tryoutTickets
                   + "\n资金：" + club.funds
                   + "\n碎片：" + club.playerFragments
                   + "\n俱乐部声望：" + club.reputation
                   + "\n招募档位：" + recruitmentService.DescribeReputationTier(club.reputation)
                   + "\n流程：消耗 1 张试训券刷新 3 名候选 -> 声望影响候选品质 -> 查看属性 -> 花资金签约其中若干名。"
                   + "\n新手保护：Demo 按固定候选顺序展示，不作为正式概率。签约价格为 Demo 占位数值。\n\n"
                   + BuildRecruitOffersText()
                   + "\n"
                   + BuildLog();
        }
    }
}
#endif

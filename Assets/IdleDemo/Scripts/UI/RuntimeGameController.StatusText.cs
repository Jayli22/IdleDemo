using System.Text;
using UnityEngine;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        private string BuildShowcaseText()
        {
            return BuildHeader()
                   + "\n\n当前阵容：" + players.Count + "名选手"
                   + "\n最强选手：" + FindBestPlayer().displayName
                   + "\n冠军奖杯：" + club.trophies
                   + "\n历史最佳排名：" + club.bestRank
                   + "\n大型比赛：" + club.matchesPlayed + " 场 / 当前赛季杯 S" + majorTournamentSeason
                   + "\n最近签约：" + (lastRecruitedPlayer == null ? "暂无" : lastRecruitedPlayer.displayName + " / " + GetRarityLabel(lastRecruitedPlayer.rarity))
                   + "\n常用战术：" + selectedTactic
                   + "\n当前队伍：" + (GetSelectedTeam() == null ? "暂无" : GetSelectedTeam().teamName + " - " + DescribeTeamRoster(GetSelectedTeam()))
                   + "\n\n最佳战报摘要：\n" + (lastReport == null ? "暂无" : lastReport.headline)
                   + "\n\n最近分享卡：\n" + (currentShareCard == null ? "暂无" : currentShareCard.title + " / " + currentShareCard.templateId);
        }

        private static string BuildQuestionsText()
        {
            return "本 Demo 已按本地可玩版本推进。\n\n"
                   + "仍需后续确认：\n"
                   + "1. 是否升级为软测/上线版本。\n"
                   + "2. 配置最终使用 ScriptableObject、JSON、CSV 或混合。\n"
                   + "3. 是否接服务端和真实好友关系。\n"
                   + "4. 正式奖励、资源、招募概率和风控规则。\n"
                   + "5. 移动端横竖屏、美术资源、本地化规范。\n\n"
                   + "这些内容已记录到 Docs/project_docs/28_open_questions.md。";
        }

        private string BuildHeader()
        {
            return club.clubName
                   + "  Day " + club.day
                   + "  Lv." + club.clubLevel
                   + "  评级 " + GetClubRating()
                   + "\n资金 " + club.funds
                   + " / 声望 " + club.reputation
                   + " / 粉丝 " + club.fans
                   + " / 训练点 " + club.trainingPoints
                   + " / 数据点 " + club.dataPoints
                   + " / 试训券 " + club.tryoutTickets
                   + " / 友情点 " + club.friendshipPoints;
        }

        private string GetClubRating()
        {
            return clubProgressionService.GetClubRating(club);
        }

        private int GetTeamLimit()
        {
            return clubProgressionService.GetTeamLimit(club);
        }

        private void RefreshClubLevel()
        {
            clubProgressionService.RefreshClubLevel(club);
        }

        private string GetNextClubRatingHint()
        {
            var rating = GetClubRating();
            if (rating == "S")
            {
                return "已进入顶级俱乐部档位，继续冲击冠军奖杯。";
            }

            if (rating == "A")
            {
                return "冲击 S 级：提高声望、粉丝，并争取前4或冠军。";
            }

            if (rating == "B")
            {
                return "冲击 A 级：参加大型比赛并稳定前8。";
            }

            if (rating == "C")
            {
                return "冲击 B 级：补满队伍、完成商业赛挂机、提升声望。";
            }

            return "冲击 C 级：先完成今日目标并刷新试训候选。";
        }


        private string BuildRecruitOffersText()
        {
            if (currentRecruitOffers == null || currentRecruitOffers.Count == 0)
            {
                return "当前没有候选。点击“刷新3名候选”开始试训。";
            }

            var sb = new StringBuilder();
            sb.AppendLine("当前候选：");
            for (var i = 0; i < currentRecruitOffers.Count; i++)
            {
                var offer = currentRecruitOffers[i];
                sb.AppendLine("候选 " + (i + 1) + (offer.resolved ? " [已处理]" : string.Empty));
                sb.AppendLine("签约价：" + offer.signCost + " 资金" + (offer.alreadyOwned ? " / 已拥有，签约会转碎片" : string.Empty));
                if (offer.detailedScouted)
                {
                    sb.AppendLine("深度试训：已完成，特质 " + DescribePlayerTrait(offer.candidate) + "。");
                    sb.AppendLine(DescribePlayer(offer.candidate));
                }
                else
                {
                    sb.AppendLine(offer.candidate.displayName + " " + GetRarityRichLabel(offer.candidate.rarity)
                                  + " / 推荐" + DescribeRole(offer.candidate.preferredRole)
                                  + " / 学习 " + offer.candidate.learningAbility
                                  + " / 枪法 " + offer.candidate.growth.shooting
                                  + " / BR " + offer.candidate.growth.brMastery);
                    sb.AppendLine("隐藏信息：特质、完整定位适应度、心态抗压。花费 3 数据点可深度试训。");
                }
                sb.AppendLine();
            }

            return sb.ToString();
        }

        private string BuildLog()
        {
            if (activityLog.Count == 0)
            {
                return "暂无。";
            }

            var sb = new StringBuilder();
            foreach (var item in activityLog)
            {
                sb.AppendLine("- " + item);
            }

            return sb.ToString();
        }
    }
}

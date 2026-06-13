using System;
using System.Collections.Generic;
using System.Text;
using IdleDemo.Data;
using IdleDemo.MatchReport;
using IdleDemo.Ranked;

namespace IdleDemo.Share
{
    public sealed class ShareCardService
    {
        public ShareTriggerData BuildTrigger(
            MatchSimulationResult result,
            MatchReportData report,
            TeamSetup team,
            bool isFirstBooyah)
        {
            if (result == null || report == null)
            {
                return BuildEmptyTrigger();
            }

            if (isFirstBooyah)
            {
                return BuildTrigger(ShareTriggerType.FirstBooyah, ShareCardType.Champion, 100, true, result, report, "俱乐部首次 Booyah！", "生成俱乐部冠军卡");
            }

            if (result.booyah)
            {
                return BuildTrigger(ShareTriggerType.Booyah, ShareCardType.Champion, 90, false, result, report, "Booyah 冠军俱乐部", "生成俱乐部冠军卡");
            }

            if (IsComeback(result))
            {
                return BuildTrigger(ShareTriggerType.Comeback, ShareCardType.Comeback, 80, false, result, report, "俱乐部逆风翻盘", "生成俱乐部翻盘卡");
            }

            if (IsSpecialLineup(team, result))
            {
                return BuildTrigger(ShareTriggerType.SpecialLineup, ShareCardType.Lineup, 65, false, result, report, "俱乐部特殊阵容高光", "生成俱乐部阵容卡");
            }

            if (IsEndgameHighlight(result))
            {
                return BuildTrigger(ShareTriggerType.Endgame, ShareCardType.Endgame, 60, false, result, report, "俱乐部极限决赛圈", "生成俱乐部高光卡");
            }

            if (!string.IsNullOrEmpty(result.mvp) && result.rank <= 8)
            {
                return BuildTrigger(ShareTriggerType.Mvp, ShareCardType.Mvp, 50, false, result, report, "俱乐部 MVP 高光", "生成俱乐部 MVP 卡");
            }

            if (!string.IsNullOrEmpty(result.mvp))
            {
                return BuildTrigger(ShareTriggerType.Mvp, ShareCardType.Mvp, 35, false, result, report, "俱乐部战报高光", "生成俱乐部 MVP 卡");
            }

            return BuildEmptyTrigger();
        }

        public ShareCardData BuildCard(
            MatchSimulationResult result,
            MatchReportData report,
            TeamSetup team,
            ShareTriggerData trigger,
            ShareAspectRatio aspectRatio,
            ShareThemeType themeType,
            string clubName,
            string clubRating,
            int trophyCount,
            string topicTag)
        {
            if (result == null || report == null || trigger == null || trigger.triggerType == ShareTriggerType.None)
            {
                return null;
            }

            var card = new ShareCardData
            {
                cardId = DateTime.UtcNow.ToString("yyyyMMddHHmmss") + "_" + trigger.triggerType,
                cardType = trigger.cardType,
                aspectRatio = aspectRatio,
                themeType = themeType,
                templateId = BuildTemplateId(trigger.cardType, aspectRatio, themeType),
                clubName = string.IsNullOrEmpty(clubName) ? "Booyah Academy" : clubName,
                clubRating = string.IsNullOrEmpty(clubRating) ? "D" : clubRating,
                trophyCount = trophyCount,
                title = string.IsNullOrEmpty(clubName) ? "Booyah Academy" : clubName,
                subtitle = BuildClubAchievement(trigger, result, themeType),
                lineupText = BuildLineupText(team),
                mvpName = string.IsNullOrEmpty(result.mvp) ? "全队" : result.mvp,
                keyEventText = PickKeyEvent(trigger, result, report),
                topicTag = string.IsNullOrEmpty(topicTag) ? "#RoadToBooyah" : topicTag
            };

            card.resultCopy = BuildResultCopy(card, result, trigger);
            card.statLines.Add("俱乐部评级 " + card.clubRating);
            card.statLines.Add("冠军奖杯 " + card.trophyCount);
            card.statLines.Add("排名 " + result.rank + "/16");
            card.statLines.Add("击倒 " + result.kills);
            card.statLines.Add("生存 " + result.survivalTime);
            card.statLines.Add("决赛圈 " + GetFinalCircleGrade(result));

            AddHighlights(card, report, result);
            return card;
        }

        public string BuildPlainTextExport(ShareCardData card)
        {
            if (card == null)
            {
                return "No share card.";
            }

            var sb = new StringBuilder();
            sb.AppendLine(card.title);
            sb.AppendLine(card.subtitle);
            sb.AppendLine("Club: " + card.clubName);
            sb.AppendLine("Club Rating: " + card.clubRating);
            sb.AppendLine("Trophies: " + card.trophyCount);
            sb.AppendLine("Lineup: " + card.lineupText);
            sb.AppendLine("MVP: " + card.mvpName);
            sb.AppendLine("Key Event: " + card.keyEventText);
            sb.AppendLine("Copy: " + card.resultCopy);
            sb.AppendLine("Stats:");
            foreach (var line in card.statLines)
            {
                sb.AppendLine("- " + line);
            }

            sb.AppendLine("Highlights:");
            foreach (var line in card.highlightLines)
            {
                sb.AppendLine("- " + line);
            }

            sb.AppendLine("Topic: " + card.topicTag);
            return sb.ToString();
        }

        public ShareCardData BuildClubProfileCard(
            string clubName,
            string clubRating,
            int trophyCount,
            int playerCount,
            int teamCount,
            int teamLimit,
            int reputation,
            int fans,
            string bestPlayerName,
            ShareAspectRatio aspectRatio,
            ShareThemeType themeType,
            string topicTag)
        {
            var card = BuildStandaloneCard(
                ShareCardType.ClubProfile,
                aspectRatio,
                themeType,
                clubName,
                clubRating,
                trophyCount,
                "俱乐部名片 / " + BuildThemeName(themeType),
                "我的俱乐部 " + SafeClubName(clubName) + " 已达到 " + SafeRating(clubRating) + " 级，正在冲击下一座 Booyah 奖杯。",
                string.IsNullOrEmpty(bestPlayerName) ? "暂无" : bestPlayerName,
                "俱乐部运营档案",
                topicTag);
            card.statLines.Add("俱乐部评级 " + card.clubRating);
            card.statLines.Add("冠军奖杯 " + trophyCount);
            card.statLines.Add("选手数量 " + playerCount);
            card.statLines.Add("队伍容量 " + teamCount + "/" + teamLimit);
            card.statLines.Add("声望 " + reputation);
            card.statLines.Add("粉丝 " + fans);
            card.highlightLines.Add("最强选手：" + card.mvpName);
            card.highlightLines.Add("俱乐部名片可在经营仪表盘直接分享。");
            return card;
        }

        public ShareCardData BuildClubLineupCard(
            string clubName,
            string clubRating,
            int trophyCount,
            string teamName,
            string lineupText,
            string corePlayerName,
            ShareAspectRatio aspectRatio,
            ShareThemeType themeType,
            string topicTag)
        {
            var card = BuildStandaloneCard(
                ShareCardType.ClubLineup,
                aspectRatio,
                themeType,
                clubName,
                clubRating,
                trophyCount,
                "当前阵容卡 / " + BuildThemeName(themeType),
                SafeClubName(clubName) + " 公布主力阵容：" + (string.IsNullOrEmpty(teamName) ? "当前队伍" : teamName) + "。",
                string.IsNullOrEmpty(corePlayerName) ? "全队" : corePlayerName,
                "当前阵容",
                topicTag);
            card.lineupText = string.IsNullOrEmpty(lineupText) ? "暂无满编阵容" : lineupText;
            card.statLines.Add("俱乐部评级 " + card.clubRating);
            card.statLines.Add("冠军奖杯 " + trophyCount);
            card.statLines.Add("队伍 " + (string.IsNullOrEmpty(teamName) ? "未命名队伍" : teamName));
            card.statLines.Add("核心选手 " + card.mvpName);
            card.highlightLines.Add("阵容：" + card.lineupText);
            card.highlightLines.Add("这张卡展示的是当前经营出的主力队伍。");
            return card;
        }

        public ShareCardData BuildTrophyHonorCard(
            string clubName,
            string clubRating,
            int trophyCount,
            int bestRank,
            string latestReportHeadline,
            ShareAspectRatio aspectRatio,
            ShareThemeType themeType,
            string topicTag)
        {
            var normalizedBestRank = bestRank <= 0 ? 16 : bestRank;
            var card = BuildStandaloneCard(
                ShareCardType.TrophyHonor,
                aspectRatio,
                themeType,
                clubName,
                clubRating,
                trophyCount,
                "奖杯荣誉卡 / " + BuildThemeName(themeType),
                SafeClubName(clubName) + " 已收获 " + trophyCount + " 座冠军奖杯，历史最佳排名第 " + normalizedBestRank + "。",
                "俱乐部荣誉墙",
                string.IsNullOrEmpty(latestReportHeadline) ? "暂无代表战报" : latestReportHeadline,
                topicTag);
            card.statLines.Add("俱乐部评级 " + card.clubRating);
            card.statLines.Add("冠军奖杯 " + trophyCount);
            card.statLines.Add("历史最佳排名 " + normalizedBestRank + "/16");
            card.statLines.Add("荣誉来源 大型比赛");
            card.highlightLines.Add("代表战报：" + card.keyEventText);
            card.highlightLines.Add(trophyCount > 0 ? "这是一家已经拿过 Booyah 的俱乐部。" : "第一座 Booyah 奖杯仍在冲击中。");
            return card;
        }

        public ShareCardData BuildStrongestPlayerCard(
            string clubName,
            string clubRating,
            int trophyCount,
            string playerName,
            string rarityLabel,
            string roleLabel,
            int powerScore,
            string traitText,
            ShareAspectRatio aspectRatio,
            ShareThemeType themeType,
            string topicTag)
        {
            var card = BuildStandaloneCard(
                ShareCardType.StrongestPlayer,
                aspectRatio,
                themeType,
                clubName,
                clubRating,
                trophyCount,
                "最强选手卡 / " + BuildThemeName(themeType),
                SafeClubName(clubName) + " 的王牌选手是 " + SafeText(playerName, "暂无") + "。",
                SafeText(playerName, "暂无"),
                "俱乐部王牌选手",
                topicTag);
            card.statLines.Add("俱乐部评级 " + card.clubRating);
            card.statLines.Add("冠军奖杯 " + trophyCount);
            card.statLines.Add("选手品质 " + SafeText(rarityLabel, "未知"));
            card.statLines.Add("当前定位 " + SafeText(roleLabel, "未知"));
            card.statLines.Add("综合评分 " + powerScore);
            card.highlightLines.Add("王牌特质：" + SafeText(traitText, "暂无"));
            card.highlightLines.Add("这张卡展示的是俱乐部当前最强个人战力。");
            return card;
        }

        public ShareCardData BuildTrophyWallCard(
            string clubName,
            string clubRating,
            int trophyCount,
            int bestRank,
            int matchesPlayed,
            string latestReportHeadline,
            ShareAspectRatio aspectRatio,
            ShareThemeType themeType,
            string topicTag)
        {
            var normalizedBestRank = bestRank <= 0 ? 16 : bestRank;
            var card = BuildStandaloneCard(
                ShareCardType.TrophyWall,
                aspectRatio,
                themeType,
                clubName,
                clubRating,
                trophyCount,
                "奖杯墙 / 荣誉墙 / " + BuildThemeName(themeType),
                SafeClubName(clubName) + " 的荣誉墙记录了 " + trophyCount + " 座奖杯和历史第 " + normalizedBestRank + " 名。",
                "荣誉墙",
                string.IsNullOrEmpty(latestReportHeadline) ? "暂无代表战报" : latestReportHeadline,
                topicTag);
            card.statLines.Add("俱乐部评级 " + card.clubRating);
            card.statLines.Add("冠军奖杯 " + trophyCount);
            card.statLines.Add("大型比赛 " + matchesPlayed);
            card.statLines.Add("历史最佳排名 " + normalizedBestRank + "/16");
            card.highlightLines.Add("代表战报：" + card.keyEventText);
            card.highlightLines.Add(trophyCount > 0 ? "荣誉墙已有 Booyah 奖杯。" : "荣誉墙等待第一座 Booyah 奖杯。");
            return card;
        }

        public ShareCardData BuildSeasonSummaryCard(
            string clubName,
            string clubRating,
            int trophyCount,
            int season,
            int matchesPlayed,
            int bestRank,
            int fans,
            int reputation,
            string latestReportHeadline,
            ShareAspectRatio aspectRatio,
            ShareThemeType themeType,
            string topicTag)
        {
            var normalizedBestRank = bestRank <= 0 ? 16 : bestRank;
            var card = BuildStandaloneCard(
                ShareCardType.SeasonSummary,
                aspectRatio,
                themeType,
                clubName,
                clubRating,
                trophyCount,
                "赛季总结卡 / " + BuildThemeName(themeType),
                SafeClubName(clubName) + " 完成赛季杯 S" + season + " 阶段总结，历史最佳第 " + normalizedBestRank + " 名。",
                "赛季杯 S" + season,
                string.IsNullOrEmpty(latestReportHeadline) ? "暂无赛季代表战报" : latestReportHeadline,
                topicTag);
            card.statLines.Add("赛季杯 S" + season);
            card.statLines.Add("大型比赛 " + matchesPlayed);
            card.statLines.Add("历史最佳排名 " + normalizedBestRank + "/16");
            card.statLines.Add("冠军奖杯 " + trophyCount);
            card.statLines.Add("声望 " + reputation);
            card.statLines.Add("粉丝 " + fans);
            card.highlightLines.Add("代表战报：" + card.keyEventText);
            card.highlightLines.Add("这张卡汇总俱乐部当前赛季经营结果。");
            return card;
        }

        public ShareCardData BuildRecruitLuckCard(
            string clubName,
            string clubRating,
            int trophyCount,
            string playerName,
            string rarityLabel,
            string roleLabel,
            int recruitCount,
            int signCost,
            bool hasRecentRecruit,
            ShareAspectRatio aspectRatio,
            ShareThemeType themeType,
            string topicTag)
        {
            var headlinePlayer = SafeText(playerName, "暂无签约选手");
            var resultCopy = hasRecentRecruit
                ? SafeClubName(clubName) + " 签下 " + headlinePlayer + "，这次试训手气很不错。"
                : SafeClubName(clubName) + " 还没有近期新签约，先展示当前最值得晒的招募目标。";
            var card = BuildStandaloneCard(
                ShareCardType.RecruitLuck,
                aspectRatio,
                themeType,
                clubName,
                clubRating,
                trophyCount,
                "招募欧皇结果卡 / " + BuildThemeName(themeType),
                resultCopy,
                headlinePlayer,
                hasRecentRecruit ? "最近签约结果" : "暂无近期签约",
                topicTag);
            card.statLines.Add("俱乐部评级 " + card.clubRating);
            card.statLines.Add("招募次数 " + recruitCount);
            card.statLines.Add("签约选手 " + headlinePlayer);
            card.statLines.Add("选手品质 " + SafeText(rarityLabel, "未知"));
            card.statLines.Add("推荐定位 " + SafeText(roleLabel, "未知"));
            card.statLines.Add("签约成本 " + signCost);
            card.highlightLines.Add(hasRecentRecruit ? "这张卡记录最近一次成功签约。" : "完成一次签约后会展示真实欧皇结果。");
            card.highlightLines.Add("招募档位越高，越有机会遇到明星和超级巨星。");
            return card;
        }

        public ShareTriggerData BuildRankedTrigger(
            RankedState rankedState,
            string previousTier)
        {
            if (rankedState == null)
            {
                return BuildEmptyTrigger();
            }

            if (rankedState.tierName != previousTier)
            {
                return new ShareTriggerData
                {
                    triggerType = ShareTriggerType.RankPromotion,
                    cardType = ShareCardType.RankPromotion,
                    priority = 85,
                    isFirstBooyah = false,
                    promptTitle = "段位晋升！" + rankedState.tierName,
                    promptButtonLabel = "生成排位晋级卡",
                    highlightPlayerName = string.Empty,
                    highlightEventText = "从 " + previousTier + " 晋升到 " + rankedState.tierName
                };
            }

            if (rankedState.tierProgress >= 80)
            {
                return new ShareTriggerData
                {
                    triggerType = ShareTriggerType.TierBreakthrough,
                    cardType = ShareCardType.TierBreakthrough,
                    priority = 70,
                    isFirstBooyah = false,
                    promptTitle = "段位突破！" + rankedState.tierName + " " + rankedState.tierProgress + "%",
                    promptButtonLabel = "生成段位突破卡",
                    highlightPlayerName = string.Empty,
                    highlightEventText = rankedState.tierName + " 进度达到 " + rankedState.tierProgress + "%"
                };
            }

            return BuildEmptyTrigger();
        }

        public ShareCardData BuildRankPromotionCard(
            string clubName,
            string clubRating,
            int trophyCount,
            RankedState rankedState,
            string previousTier,
            ShareAspectRatio aspectRatio,
            ShareThemeType themeType,
            string topicTag)
        {
            if (rankedState == null)
            {
                return null;
            }

            var card = BuildStandaloneCard(
                ShareCardType.RankPromotion,
                aspectRatio,
                themeType,
                clubName,
                clubRating,
                trophyCount,
                "排位晋级卡 / " + BuildThemeName(themeType),
                SafeClubName(clubName) + " 从 " + previousTier + " 晋升到 " + rankedState.tierName + "！",
                rankedState.tierName,
                "排位晋级",
                topicTag);
            card.rankedTier = rankedState.tierName;
            card.rankedScore = rankedState.score;
            card.rankedProgress = rankedState.tierProgress;
            card.statLines.Add("俱乐部评级 " + card.clubRating);
            card.statLines.Add("冠军奖杯 " + trophyCount);
            card.statLines.Add("段位 " + rankedState.tierName);
            card.statLines.Add("排位分 " + rankedState.score);
            card.statLines.Add("段位进度 " + rankedState.tierProgress + "%");
            card.statLines.Add("连胜 " + rankedState.winStreak);
            card.highlightLines.Add("从 " + previousTier + " 晋升到 " + rankedState.tierName);
            card.highlightLines.Add("排位分提升至 " + rankedState.score);
            card.highlightLines.Add("继续冲击更高段位！");
            return card;
        }

        public ShareCardData BuildTierBreakthroughCard(
            string clubName,
            string clubRating,
            int trophyCount,
            RankedState rankedState,
            ShareAspectRatio aspectRatio,
            ShareThemeType themeType,
            string topicTag)
        {
            if (rankedState == null)
            {
                return null;
            }

            var card = BuildStandaloneCard(
                ShareCardType.TierBreakthrough,
                aspectRatio,
                themeType,
                clubName,
                clubRating,
                trophyCount,
                "段位突破卡 / " + BuildThemeName(themeType),
                SafeClubName(clubName) + " 在 " + rankedState.tierName + " 段位进度达到 " + rankedState.tierProgress + "%，即将晋升！",
                rankedState.tierName + " " + rankedState.tierProgress + "%",
                "段位突破",
                topicTag);
            card.rankedTier = rankedState.tierName;
            card.rankedScore = rankedState.score;
            card.rankedProgress = rankedState.tierProgress;
            card.statLines.Add("俱乐部评级 " + card.clubRating);
            card.statLines.Add("冠军奖杯 " + trophyCount);
            card.statLines.Add("段位 " + rankedState.tierName);
            card.statLines.Add("排位分 " + rankedState.score);
            card.statLines.Add("段位进度 " + rankedState.tierProgress + "%");
            card.statLines.Add("总验证次数 " + rankedState.totalTicks);
            card.highlightLines.Add(rankedState.tierName + " 进度达到 " + rankedState.tierProgress + "%");
            card.highlightLines.Add("距离晋升只差一步！");
            card.highlightLines.Add("继续保持连胜冲击更高段位！");
            return card;
        }

        public ShareCardData BuildTenthAnniversaryChampionCard(
            string clubName,
            string clubRating,
            int trophyCount,
            MatchSimulationResult result,
            TeamSetup team,
            ShareAspectRatio aspectRatio,
            string topicTag)
        {
            if (result == null || !result.booyah)
            {
                return null;
            }

            var card = BuildStandaloneCard(
                ShareCardType.TenthAnniversaryChampion,
                aspectRatio,
                ShareThemeType.TenthAnniversary,
                clubName,
                clubRating,
                trophyCount,
                "十周年冠军卡 / Free Fire 10th Anniversary",
                SafeClubName(clubName) + " 在 Free Fire 十周年纪念赛中夺冠！MVP " + SafeText(result.mvp, "全队") + "！",
                result.mvp ?? "全队",
                "十周年冠军",
                topicTag);
            card.statLines.Add("俱乐部评级 " + card.clubRating);
            card.statLines.Add("冠军奖杯 " + (trophyCount + 1));
            card.statLines.Add("排名 " + result.rank + "/16");
            card.statLines.Add("击倒 " + result.kills);
            card.statLines.Add("生存 " + result.survivalTime);
            card.statLines.Add("决赛圈 " + GetFinalCircleGrade(result));
            card.lineupText = BuildLineupText(team);
            card.highlightLines.Add("Free Fire 十周年纪念赛冠军！");
            card.highlightLines.Add("MVP：" + SafeText(result.mvp, "全队"));
            card.highlightLines.Add("决赛圈表现：" + GetFinalCircleGrade(result) + " 级");
            return card;
        }

        private static ShareTriggerData BuildEmptyTrigger()
        {
            return new ShareTriggerData
            {
                triggerType = ShareTriggerType.None,
                cardType = ShareCardType.Mvp,
                promptTitle = "暂无可分享高光",
                promptButtonLabel = "返回战报"
            };
        }

        private static ShareCardData BuildStandaloneCard(
            ShareCardType cardType,
            ShareAspectRatio aspectRatio,
            ShareThemeType themeType,
            string clubName,
            string clubRating,
            int trophyCount,
            string subtitle,
            string resultCopy,
            string highlightName,
            string keyEventText,
            string topicTag)
        {
            var safeClubName = SafeClubName(clubName);
            return new ShareCardData
            {
                cardId = DateTime.UtcNow.ToString("yyyyMMddHHmmss") + "_" + cardType,
                cardType = cardType,
                aspectRatio = aspectRatio,
                themeType = themeType,
                templateId = BuildTemplateId(cardType, aspectRatio, themeType),
                clubName = safeClubName,
                clubRating = SafeRating(clubRating),
                trophyCount = trophyCount,
                title = safeClubName,
                subtitle = subtitle,
                lineupText = "暂无阵容",
                mvpName = highlightName,
                keyEventText = keyEventText,
                resultCopy = resultCopy,
                topicTag = string.IsNullOrEmpty(topicTag) ? "#RoadToBooyah" : topicTag
            };
        }

        private static string SafeClubName(string clubName)
        {
            return string.IsNullOrEmpty(clubName) ? "Booyah Academy" : clubName;
        }

        private static string SafeRating(string clubRating)
        {
            return string.IsNullOrEmpty(clubRating) ? "D" : clubRating;
        }

        private static string BuildThemeName(ShareThemeType themeType)
        {
            return themeType == ShareThemeType.TenthAnniversary ? "Free Fire 10th Anniversary" : "Free Fire Club Manager";
        }

        private static ShareTriggerData BuildTrigger(
            ShareTriggerType triggerType,
            ShareCardType cardType,
            int priority,
            bool isFirstBooyah,
            MatchSimulationResult result,
            MatchReportData report,
            string title,
            string buttonLabel)
        {
            return new ShareTriggerData
            {
                triggerType = triggerType,
                cardType = cardType,
                priority = priority,
                isFirstBooyah = isFirstBooyah,
                promptTitle = title,
                promptButtonLabel = buttonLabel,
                highlightPlayerName = result.mvp,
                highlightEventText = PickFirstUsefulEvent(result, report)
            };
        }

        private static bool IsComeback(MatchSimulationResult result)
        {
            if (result.rank > 2)
            {
                return false;
            }

            foreach (var phase in result.phaseScores)
            {
                if ((phase.phase == MatchPhase.Loot || phase.phase == MatchPhase.Rotation || phase.phase == MatchPhase.Encounter) && phase.score < 60f)
                {
                    return true;
                }
            }

            return result.weaknessTags.Count > 0;
        }

        private static bool IsSpecialLineup(TeamSetup team, MatchSimulationResult result)
        {
            if (team == null || team.players == null || team.players.Count < 4 || result.rank > 3)
            {
                return false;
            }

            var roles = new HashSet<PlayerRole>();
            foreach (var player in team.players)
            {
                roles.Add(PlayerAttributeUtility.GetActiveRole(player));
            }

            return roles.Count < 4;
        }

        private static bool IsEndgameHighlight(MatchSimulationResult result)
        {
            if (result.rank > 3)
            {
                return false;
            }

            foreach (var phase in result.phaseScores)
            {
                if (phase.phase == MatchPhase.FinalCircle && phase.score >= 72f)
                {
                    return true;
                }
            }

            return false;
        }

        private static string BuildTemplateId(ShareCardType cardType, ShareAspectRatio aspectRatio, ShareThemeType themeType)
        {
            return themeType + "_" + cardType + "_" + aspectRatio;
        }

        private static string BuildClubAchievement(ShareTriggerData trigger, MatchSimulationResult result, ShareThemeType themeType)
        {
            var themeSuffix = themeType == ShareThemeType.TenthAnniversary ? " / Free Fire 10th Anniversary" : " / Free Fire Club Manager";
            switch (trigger.cardType)
            {
                case ShareCardType.Champion:
                    return "BOOYAH 冠军俱乐部" + themeSuffix;
                case ShareCardType.Comeback:
                    return "逆风翻盘俱乐部" + themeSuffix;
                case ShareCardType.Lineup:
                    return "特殊阵容俱乐部" + themeSuffix;
                case ShareCardType.Endgame:
                    return "极限决赛圈俱乐部" + themeSuffix;
                case ShareCardType.ClubProfile:
                    return "俱乐部名片" + themeSuffix;
                case ShareCardType.ClubLineup:
                    return "当前阵容卡" + themeSuffix;
                case ShareCardType.TrophyHonor:
                    return "奖杯荣誉卡" + themeSuffix;
                case ShareCardType.StrongestPlayer:
                    return "最强选手卡" + themeSuffix;
                case ShareCardType.TrophyWall:
                    return "奖杯墙 / 荣誉墙" + themeSuffix;
                case ShareCardType.SeasonSummary:
                    return "赛季总结卡" + themeSuffix;
                case ShareCardType.RecruitLuck:
                    return "招募欧皇结果卡" + themeSuffix;
                case ShareCardType.RankPromotion:
                    return "排位晋级卡" + themeSuffix;
                case ShareCardType.TierBreakthrough:
                    return "段位突破卡" + themeSuffix;
                case ShareCardType.TenthAnniversaryChampion:
                    return "十周年冠军卡 / Free Fire 10th Anniversary";
                default:
                    return (string.IsNullOrEmpty(result.mvp) ? "MVP 高光俱乐部" : result.mvp + " MVP 俱乐部") + themeSuffix;
            }
        }

        private static string SafeText(string value, string fallback)
        {
            return string.IsNullOrEmpty(value) ? fallback : value;
        }

        private static string BuildLineupText(TeamSetup team)
        {
            if (team == null || team.players == null || team.players.Count == 0)
            {
                return "未记录阵容";
            }

            var names = new List<string>();
            foreach (var player in team.players)
            {
                names.Add(player.displayName + "/" + PlayerAttributeUtility.GetActiveRole(player));
            }

            return string.Join(" | ", names.ToArray());
        }

        private static string PickKeyEvent(ShareTriggerData trigger, MatchSimulationResult result, MatchReportData report)
        {
            if (!string.IsNullOrEmpty(trigger.highlightEventText))
            {
                return trigger.highlightEventText;
            }

            return PickFirstUsefulEvent(result, report);
        }

        private static string PickFirstUsefulEvent(MatchSimulationResult result, MatchReportData report)
        {
            if (result != null && result.keyEvents != null && result.keyEvents.Count > 0)
            {
                return result.keyEvents[0];
            }

            if (report != null && report.highlights != null && report.highlights.Count > 0)
            {
                return report.highlights[0];
            }

            return "队伍在关键阶段打出了本局高光。";
        }

        private static string BuildResultCopy(ShareCardData card, MatchSimulationResult result, ShareTriggerData trigger)
        {
            switch (trigger.cardType)
            {
                case ShareCardType.Champion:
                    return card.clubName + " 拿下 Booyah！MVP " + card.mvpName + " 在决赛圈打出关键表现。";
                case ShareCardType.Comeback:
                    return card.clubName + " 从前中期劣势中调整节奏，打出俱乐部级翻盘战报。";
                case ShareCardType.Lineup:
                    return card.clubName + " 用非标准阵容打出排名第 " + result.rank + " 的俱乐部高光。";
                case ShareCardType.Endgame:
                    return card.clubName + " 在决赛圈完成极限运营，守住俱乐部荣誉。";
                default:
                    return card.clubName + " 培养出本场 MVP " + card.mvpName + "，带队排名第 " + result.rank + "。";
            }
        }

        private static string GetFinalCircleGrade(MatchSimulationResult result)
        {
            foreach (var phase in result.phaseScores)
            {
                if (phase.phase != MatchPhase.FinalCircle)
                {
                    continue;
                }

                if (phase.score >= 82f) return "S";
                if (phase.score >= 72f) return "A";
                if (phase.score >= 62f) return "B";
                if (phase.score >= 52f) return "C";
                return "D";
            }

            return result.booyah ? "S" : "C";
        }

        private static void AddHighlights(ShareCardData card, MatchReportData report, MatchSimulationResult result)
        {
            if (report != null && report.highlights != null)
            {
                for (var i = 0; i < report.highlights.Count && card.highlightLines.Count < 3; i++)
                {
                    card.highlightLines.Add(report.highlights[i]);
                }
            }

            if (card.highlightLines.Count < 3 && result != null && result.keyEvents != null)
            {
                for (var i = 0; i < result.keyEvents.Count && card.highlightLines.Count < 3; i++)
                {
                    card.highlightLines.Add(result.keyEvents[i]);
                }
            }
        }
    }
}

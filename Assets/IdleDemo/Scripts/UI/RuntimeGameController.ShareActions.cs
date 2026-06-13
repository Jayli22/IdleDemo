using System.IO;
using System.Text;
using IdleDemo.Data;
using IdleDemo.Ranked;
using IdleDemo.Share;
using UnityEngine;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        private void ShareReport()
        {
            if (currentShareSource == ShareModalSource.RankPromotion || currentShareSource == ShareModalSource.TierBreakthrough)
            {
                if (currentShareTrigger != null && currentShareTrigger.triggerType != ShareTriggerType.None)
                {
                    RegenerateShareCard();
                    shareModalOpen = true;
                    AddLog("share_prompt_shown：" + currentShareTrigger.triggerType + " / " + currentShareTrigger.cardType + "。");
                    return;
                }
            }

            if (lastReport == null)
            {
                AddLog("暂无可分享战报。");
                return;
            }
            EnsureShareTrigger();
            if (currentShareTrigger == null || currentShareTrigger.triggerType == ShareTriggerType.None)
            {
                AddLog("最近战报没有达到 Booyah、翻盘或 MVP 分享触发条件。");
                return;
            }
            currentShareSource = ShareModalSource.MatchReport;
            RegenerateShareCard();
            shareModalOpen = true;
            AddLog("share_prompt_shown：" + currentShareTrigger.triggerType + " / " + currentShareTrigger.cardType + "。");
        }

        private void EnsureShareTrigger()
        {
            if (currentShareTrigger != null && currentShareTrigger.triggerType != ShareTriggerType.None)
            {
                return;
            }
            currentShareTrigger = shareCardService.BuildTrigger(lastResult, lastReport, lastShareTeam, false);
        }

        private void EnsureShareCard()
        {
            EnsureShareTrigger();
            if (currentShareCard == null)
            {
                RegenerateShareCard();
            }
        }

        private void RegenerateShareCard()
        {
            switch (currentShareSource)
            {
                case ShareModalSource.ClubProfile:
                    currentShareCard = shareCardService.BuildClubProfileCard(
                        club.clubName,
                        GetClubRating(),
                        club.trophies,
                        players == null ? 0 : players.Count,
                        teams.Count,
                        GetTeamLimit(),
                        club.reputation,
                        club.fans,
                        FindBestPlayer().displayName,
                        selectedShareAspect,
                        selectedShareTheme,
                        selectedShareTheme == ShareThemeType.TenthAnniversary ? "#FreeFire10th" : "#RoadToBooyah");
                    break;
                case ShareModalSource.ClubLineup:
                    var selectedTeam = GetSelectedTeam();
                    currentShareCard = shareCardService.BuildClubLineupCard(
                        club.clubName,
                        GetClubRating(),
                        club.trophies,
                        selectedTeam == null ? "当前阵容" : selectedTeam.teamName,
                        selectedTeam == null ? BuildFallbackLineupText() : BuildShareLineupText(selectedTeam),
                        FindBestPlayer().displayName,
                        selectedShareAspect,
                        selectedShareTheme,
                        selectedShareTheme == ShareThemeType.TenthAnniversary ? "#FreeFire10th" : "#RoadToBooyah");
                    break;
                case ShareModalSource.TrophyHonor:
                    currentShareCard = shareCardService.BuildTrophyHonorCard(
                        club.clubName,
                        GetClubRating(),
                        club.trophies,
                        club.bestRank,
                        lastReport == null ? string.Empty : lastReport.headline,
                        selectedShareAspect,
                        selectedShareTheme,
                        selectedShareTheme == ShareThemeType.TenthAnniversary ? "#FreeFire10th" : "#RoadToBooyah");
                    break;
                case ShareModalSource.StrongestPlayer:
                    var bestPlayer = FindBestPlayer();
                    currentShareCard = shareCardService.BuildStrongestPlayerCard(
                        club.clubName,
                        GetClubRating(),
                        club.trophies,
                        bestPlayer.displayName,
                        GetRarityLabel(bestPlayer.rarity),
                        DescribeRole(PlayerAttributeUtility.GetActiveRole(bestPlayer)),
                        ScorePlayer(bestPlayer),
                        DescribePlayerTrait(bestPlayer),
                        selectedShareAspect,
                        selectedShareTheme,
                        selectedShareTheme == ShareThemeType.TenthAnniversary ? "#FreeFire10th" : "#RoadToBooyah");
                    break;
                case ShareModalSource.TrophyWall:
                    currentShareCard = shareCardService.BuildTrophyWallCard(
                        club.clubName,
                        GetClubRating(),
                        club.trophies,
                        club.bestRank,
                        club.matchesPlayed,
                        lastReport == null ? string.Empty : lastReport.headline,
                        selectedShareAspect,
                        selectedShareTheme,
                        selectedShareTheme == ShareThemeType.TenthAnniversary ? "#FreeFire10th" : "#RoadToBooyah");
                    break;
                case ShareModalSource.SeasonSummary:
                    currentShareCard = shareCardService.BuildSeasonSummaryCard(
                        club.clubName,
                        GetClubRating(),
                        club.trophies,
                        majorTournamentSeason,
                        club.matchesPlayed,
                        club.bestRank,
                        club.fans,
                        club.reputation,
                        lastReport == null ? string.Empty : lastReport.headline,
                        selectedShareAspect,
                        selectedShareTheme,
                        selectedShareTheme == ShareThemeType.TenthAnniversary ? "#FreeFire10th" : "#RoadToBooyah");
                    break;
                case ShareModalSource.RecruitLuck:
                    var recruitPlayer = lastRecruitedPlayer ?? FindBestPlayer();
                    currentShareCard = shareCardService.BuildRecruitLuckCard(
                        club.clubName,
                        GetClubRating(),
                        club.trophies,
                        recruitPlayer == null ? string.Empty : recruitPlayer.displayName,
                        recruitPlayer == null ? string.Empty : GetRarityLabel(recruitPlayer.rarity),
                        recruitPlayer == null ? string.Empty : DescribeRole(recruitPlayer.preferredRole),
                        club.recruitCount,
                        lastRecruitSignCost,
                        lastRecruitedPlayer != null,
                        selectedShareAspect,
                        selectedShareTheme,
                        selectedShareTheme == ShareThemeType.TenthAnniversary ? "#FreeFire10th" : "#RoadToBooyah");
                    break;
                case ShareModalSource.RankPromotion:
                    currentShareCard = shareCardService.BuildRankPromotionCard(
                        club.clubName,
                        GetClubRating(),
                        club.trophies,
                        rankedState,
                        lastRankedPreviousTier,
                        selectedShareAspect,
                        selectedShareTheme,
                        selectedShareTheme == ShareThemeType.TenthAnniversary ? "#FreeFire10th" : "#RankUp");
                    break;
                case ShareModalSource.TierBreakthrough:
                    currentShareCard = shareCardService.BuildTierBreakthroughCard(
                        club.clubName,
                        GetClubRating(),
                        club.trophies,
                        rankedState,
                        selectedShareAspect,
                        selectedShareTheme,
                        selectedShareTheme == ShareThemeType.TenthAnniversary ? "#FreeFire10th" : "#RankUp");
                    break;
                default:
                    EnsureShareTrigger();
                    currentShareCard = shareCardService.BuildCard(
                        lastResult,
                        lastReport,
                        lastShareTeam,
                        currentShareTrigger,
                        selectedShareAspect,
                        selectedShareTheme,
                        club.clubName,
                        GetClubRating(),
                        club.trophies,
                        selectedShareTheme == ShareThemeType.TenthAnniversary ? "#FreeFire10th" : "#RoadToBooyah");
                    break;
            }
        }

        private void ShareClubProfile()
        {
            currentShareSource = ShareModalSource.ClubProfile;
            currentShareTrigger = new ShareTriggerData
            {
                triggerType = ShareTriggerType.ClubProfile,
                cardType = ShareCardType.ClubProfile,
                promptTitle = "俱乐部名片",
                promptButtonLabel = "生成俱乐部名片"
            };
            RegenerateShareCard();
            shareModalOpen = true;
            AddLog("share_prompt_shown：ClubProfile / 俱乐部名片。");
        }

        private void ShareClubLineup()
        {
            currentShareSource = ShareModalSource.ClubLineup;
            currentShareTrigger = new ShareTriggerData
            {
                triggerType = ShareTriggerType.ClubLineup,
                cardType = ShareCardType.ClubLineup,
                promptTitle = "当前阵容卡",
                promptButtonLabel = "生成当前阵容卡"
            };
            RegenerateShareCard();
            shareModalOpen = true;
            AddLog("share_prompt_shown：ClubLineup / 当前阵容卡。");
        }

        private void ShareTrophyHonor()
        {
            currentShareSource = ShareModalSource.TrophyHonor;
            currentShareTrigger = new ShareTriggerData
            {
                triggerType = ShareTriggerType.TrophyHonor,
                cardType = ShareCardType.TrophyHonor,
                promptTitle = "奖杯荣誉卡",
                promptButtonLabel = "生成奖杯荣誉卡"
            };
            RegenerateShareCard();
            shareModalOpen = true;
            AddLog("share_prompt_shown：TrophyHonor / 奖杯荣誉卡。");
        }

        private void ShareStrongestPlayer()
        {
            currentShareSource = ShareModalSource.StrongestPlayer;
            currentShareTrigger = new ShareTriggerData
            {
                triggerType = ShareTriggerType.StrongestPlayer,
                cardType = ShareCardType.StrongestPlayer,
                promptTitle = "最强选手卡",
                promptButtonLabel = "生成最强选手卡"
            };
            RegenerateShareCard();
            shareModalOpen = true;
            AddLog("share_prompt_shown：StrongestPlayer / 最强选手卡。");
        }

        private void ShareTrophyWall()
        {
            currentShareSource = ShareModalSource.TrophyWall;
            currentShareTrigger = new ShareTriggerData
            {
                triggerType = ShareTriggerType.TrophyWall,
                cardType = ShareCardType.TrophyWall,
                promptTitle = "奖杯墙 / 荣誉墙",
                promptButtonLabel = "生成荣誉墙"
            };
            RegenerateShareCard();
            shareModalOpen = true;
            AddLog("share_prompt_shown：TrophyWall / 荣誉墙。");
        }

        private void ShareSeasonSummary()
        {
            currentShareSource = ShareModalSource.SeasonSummary;
            currentShareTrigger = new ShareTriggerData
            {
                triggerType = ShareTriggerType.SeasonSummary,
                cardType = ShareCardType.SeasonSummary,
                promptTitle = "赛季总结卡",
                promptButtonLabel = "生成赛季总结卡"
            };
            RegenerateShareCard();
            shareModalOpen = true;
            AddLog("share_prompt_shown：SeasonSummary / 赛季总结卡。");
        }

        private void ShareRecruitLuck()
        {
            currentShareSource = ShareModalSource.RecruitLuck;
            currentShareTrigger = new ShareTriggerData
            {
                triggerType = ShareTriggerType.RecruitLuck,
                cardType = ShareCardType.RecruitLuck,
                promptTitle = "招募欧皇结果卡",
                promptButtonLabel = "生成招募欧皇卡"
            };
            RegenerateShareCard();
            shareModalOpen = true;
            AddLog("share_prompt_shown：RecruitLuck / 招募欧皇结果卡。");
        }

        private void ToggleShareTheme()
        {
            selectedShareTheme = selectedShareTheme == ShareThemeType.Default ? ShareThemeType.TenthAnniversary : ShareThemeType.Default;
            RegenerateShareCard();
            AddLog("share_card_generated：" + DescribeShareTheme(selectedShareTheme) + " / " + DescribeShareAspect(selectedShareAspect) + "。");
        }

        private void CloseShareModal()
        {
            shareModalOpen = false;
            MarkUguiDirty();
        }

        private void SaveShareCard()
        {
            EnsureShareCard();
            if (currentShareCard == null)
            {
                AddLog("暂无可保存的分享卡。");
                return;
            }
            var directory = Path.Combine(Application.persistentDataPath, "ShareCards");
            Directory.CreateDirectory(directory);
            var safeCardId = currentShareCard.cardId.Replace(":", string.Empty).Replace("/", "_").Replace("\\", "_");
            var imagePath = Path.Combine(directory, safeCardId + ".png");
            var textPath = Path.Combine(directory, safeCardId + ".txt");
            ScreenCapture.CaptureScreenshot(imagePath);
            File.WriteAllText(textPath, shareCardService.BuildPlainTextExport(currentShareCard), Encoding.UTF8);
            clubProgressionService.AddFriendshipPoints(club, 5);
            AddLog("share_card_saved：已保存分享卡截图和摘要，友情点 +5。路径：" + imagePath);
        }

        private void BorrowFriendPlayer()
        {
            clubProgressionService.AddFriendshipPoints(club, 3);
            AddLog("完成好友借选手 Demo 协作，获得 3 点 Demo 友情点。");
        }
    }
}

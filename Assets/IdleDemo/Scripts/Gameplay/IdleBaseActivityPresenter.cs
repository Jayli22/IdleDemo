using System.Collections.Generic;
using IdleDemo.Club;
using IdleDemo.Data;
using IdleDemo.MatchReport;

namespace IdleDemo.Gameplay
{
    public sealed class IdleBaseActivityPresenter
    {
        private static readonly IdleStationType[] StationOrder =
        {
            IdleStationType.AimTraining,
            IdleStationType.TacticReview,
            IdleStationType.StaminaRecovery,
            IdleStationType.MatchPrepare
        };

        private static readonly string[] StationTitles =
        {
            "枪法训练",
            "战术复盘",
            "体能恢复",
            "备赛分析"
        };

        public IdleBaseSnapshot Build(
            List<PlayerData> roster,
            ManagedTeam team,
            MatchReportData lastReport,
            ClubState club,
            bool majorTournamentAvailable)
        {
            var snapshot = new IdleBaseSnapshot();
            var recommendedStations = BuildRecommendedStations(lastReport);

            for (var i = 0; i < StationOrder.Length; i++)
            {
                var player = i < roster.Count ? roster[i] : null;
                var station = BuildStationSnapshot(player, StationOrder[i], StationTitles[i], team, recommendedStations);
                snapshot.stations.Add(station);
            }

            snapshot.reportHint = BuildReportHint(lastReport);
            snapshot.primaryActionLabel = BuildPrimaryActionLabel(roster, majorTournamentAvailable);
            snapshot.primaryActionTitle = BuildPrimaryActionTitle(roster);
            snapshot.isFirstEntry = club != null && club.day <= 1 && lastReport == null;
            snapshot.hasRecommendedStation = recommendedStations.Count > 0;

            return snapshot;
        }

        private IdleBaseActivitySnapshot BuildStationSnapshot(
            PlayerData player,
            IdleStationType stationType,
            string stationTitle,
            ManagedTeam team,
            HashSet<IdleStationType> recommendedStations)
        {
            var snapshot = new IdleBaseActivitySnapshot
            {
                stationType = stationType,
                isRecommendedStation = recommendedStations.Contains(stationType)
            };

            if (player == null)
            {
                snapshot.playerId = string.Empty;
                snapshot.playerName = string.Empty;
                snapshot.behaviorText = "待上阵";
                snapshot.detailText = stationTitle;
                snapshot.reasonText = "工位空缺中";
                snapshot.effectText = "补齐首发选手后可开始训练";
                return snapshot;
            }

            snapshot.playerId = player.playerId;
            snapshot.playerName = player.displayName;
            snapshot.isFatigued = player.state.currentStamina <= 30;
            snapshot.isLowMorale = player.state.morale <= 30;

            var behavior = DescribeBehavior(player, stationType, team);
            snapshot.behaviorText = behavior.text;
            snapshot.detailText = behavior.detail;
            snapshot.reasonText = behavior.reason;
            snapshot.effectText = behavior.effect;

            AddFloatTextCandidates(snapshot, player, stationType);

            return snapshot;
        }

        private BehaviorInfo DescribeBehavior(PlayerData player, IdleStationType station, ManagedTeam team)
        {
            var info = new BehaviorInfo();

            if (team != null && team.actionType == TeamActionType.CommercialMatch)
            {
                info.text = DescribeCommercialBehavior(station);
                info.detail = "商业赛活动中";
                info.reason = "队伍当前执行商业赛任务";
                info.effect = "商业赛带来资金、声望和粉丝增长";
                return info;
            }

            if (player.state.currentStamina <= 30)
            {
                info.text = "恢复中";
                info.detail = "体能不足，正在恢复";
                info.reason = "体能值较低（" + player.state.currentStamina + "/100）";
                info.effect = "体能恢复后训练效率更高";
                return info;
            }

            if (player.state.morale <= 30)
            {
                info.text = "调整状态中";
                info.detail = "士气低落，需要调整";
                info.reason = "士气值较低（" + player.state.morale + "/100）";
                info.effect = "士气恢复后比赛表现更稳定";
                return info;
            }

            switch (station)
            {
                case IdleStationType.AimTraining:
                    info.text = "枪法训练中";
                    info.detail = "当前训练方向：" + DescribeFocus(player.trainingFocus);
                    info.reason = "提升射击精度和首轮接敌输出";
                    info.effect = "枪法成长会提升击倒数和遭遇战胜率";
                    break;
                case IdleStationType.TacticReview:
                    info.text = "战术复盘中";
                    info.detail = player.state.mindset >= 60 ? "专注分析比赛录像" : "整理战术思路";
                    info.reason = "提升战术理解和中期决策能力";
                    info.effect = "战术成长会改善转移路线和决赛圈判断";
                    break;
                case IdleStationType.StaminaRecovery:
                    info.text = player.state.currentStamina <= 70 ? "体能恢复中" : "保持训练节奏";
                    info.detail = "当前体能：" + player.state.currentStamina + "/100";
                    info.reason = "维持体能避免后半段衰减";
                    info.effect = "体能充足时训练效率和比赛发挥更稳定";
                    break;
                case IdleStationType.MatchPrepare:
                    info.text = player.state.morale >= 70 ? "专注备赛中" : "调整心态中";
                    info.detail = "当前士气：" + player.state.morale + "/100";
                    info.reason = "赛前准备影响开局节奏和关键局发挥";
                    info.effect = "准备充分时资源转化和首战表现更好";
                    break;
                default:
                    info.text = "休息中";
                    info.detail = "自由活动";
                    info.reason = "暂无指定任务";
                    info.effect = "休息恢复士气";
                    break;
            }

            return info;
        }

        private static string DescribeCommercialBehavior(IdleStationType station)
        {
            switch (station)
            {
                case IdleStationType.AimTraining:
                    return "粉丝互动中";
                case IdleStationType.TacticReview:
                    return "商务洽谈中";
                case IdleStationType.StaminaRecovery:
                    return "赞助拍摄中";
                case IdleStationType.MatchPrepare:
                    return "品牌活动参与中";
                default:
                    return "商业活动中";
            }
        }

        private static void AddFloatTextCandidates(IdleBaseActivitySnapshot snapshot, PlayerData player, IdleStationType station)
        {
            switch (station)
            {
                case IdleStationType.AimTraining:
                    snapshot.floatTextCandidates.Add("枪法 +1");
                    snapshot.floatTextCandidates.Add("命中率提升");
                    snapshot.floatTextCandidates.Add("射击手感良好");
                    snapshot.floatTextCandidates.Add("武器熟练度 +1");
                    break;
                case IdleStationType.TacticReview:
                    snapshot.floatTextCandidates.Add("战术理解 +1");
                    snapshot.floatTextCandidates.Add("地图认知 +1");
                    snapshot.floatTextCandidates.Add("决策速度提升");
                    snapshot.floatTextCandidates.Add("复盘有新领悟");
                    break;
                case IdleStationType.StaminaRecovery:
                    snapshot.floatTextCandidates.Add("体能恢复中");
                    snapshot.floatTextCandidates.Add("体力 +1");
                    snapshot.floatTextCandidates.Add("状态调整中");
                    snapshot.floatTextCandidates.Add("恢复进展顺利");
                    break;
                case IdleStationType.MatchPrepare:
                    snapshot.floatTextCandidates.Add("士气 +1");
                    snapshot.floatTextCandidates.Add("心态稳定");
                    snapshot.floatTextCandidates.Add("专注度提升");
                    snapshot.floatTextCandidates.Add("赛前准备充分");
                    break;
            }
        }

        private static HashSet<IdleStationType> BuildRecommendedStations(MatchReportData lastReport)
        {
            var result = new HashSet<IdleStationType>();
            if (lastReport == null)
            {
                return result;
            }

            var tags = lastReport.currentWeaknessTags;
            if (tags == null || tags.Count == 0)
            {
                return result;
            }

            foreach (var tag in tags)
            {
                switch (tag)
                {
                    case WeaknessTag.LongRangePressure:
                    case WeaknessTag.LowFirepower:
                        result.Add(IdleStationType.AimTraining);
                        break;
                    case WeaknessTag.RotationRisk:
                    case WeaknessTag.RescueFailed:
                        result.Add(IdleStationType.TacticReview);
                        break;
                    case WeaknessTag.LowStamina:
                        result.Add(IdleStationType.StaminaRecovery);
                        break;
                    case WeaknessTag.LowMorale:
                        result.Add(IdleStationType.MatchPrepare);
                        break;
                }
            }

            return result;
        }

        private static string BuildReportHint(MatchReportData lastReport)
        {
            if (lastReport == null)
            {
                return "暂无战报，先完成一场大型比赛。";
            }

            return lastReport.headline;
        }

        private static string BuildPrimaryActionLabel(List<PlayerData> roster, bool majorTournamentAvailable)
        {
            if (roster == null || roster.Count < 4)
            {
                return roster == null || roster.Count < 4 ? "补齐首发" : "完成编队";
            }

            return majorTournamentAvailable ? "开始第一场新秀赛" : "查看战报";
        }

        private static string BuildPrimaryActionTitle(List<PlayerData> roster)
        {
            if (roster == null || roster.Count < 4)
            {
                return "先补齐首发";
            }

            return "当前主行动";
        }

        public static string DescribeFocus(TrainingFocusType focus)
        {
            switch (focus)
            {
                case TrainingFocusType.Shooting:
                    return "枪法";
                case TrainingFocusType.Weapon:
                    return "武器熟练度";
                case TrainingFocusType.Role:
                    return "角色专精";
                case TrainingFocusType.Map:
                    return "地图熟练度";
                case TrainingFocusType.Tactic:
                    return "战术理解";
                case TrainingFocusType.Teamwork:
                    return "团队默契";
                case TrainingFocusType.Stamina:
                    return "体能";
                case TrainingFocusType.Mental:
                    return "心态";
                case TrainingFocusType.Review:
                    return "比赛复盘";
                default:
                    return "综合训练";
            }
        }

        private sealed class BehaviorInfo
        {
            public string text;
            public string detail;
            public string reason;
            public string effect;
        }
    }
}

using System.Collections.Generic;
using IdleDemo.Data;

namespace IdleDemo.MatchReport
{
    public sealed class MatchReportService
    {
        private readonly PostMatchActionPlanService actionPlanService = new PostMatchActionPlanService();

        public MatchReportData BuildReport(MatchSimulationResult result, bool isFirstMatch = false, List<WeaknessTag> previousWeaknessTags = null)
        {
            var report = new MatchReportData();
            if (result == null)
            {
                report.headline = "战报生成失败";
                report.summary = "比赛结果为空。";
                return report;
            }

            report.isFirstMatch = isFirstMatch;
            report.currentWeaknessTags.AddRange(result.weaknessTags);
            if (previousWeaknessTags != null)
            {
                report.previousWeaknessTags.AddRange(previousWeaknessTags);
            }

            report.headline = result.booyah
                ? "Booyah！队伍成功夺冠。"
                : "本场排名第" + result.rank + "，需要根据短板继续训练。";
            report.summary = BuildSummary(result);
            report.coreStats.Add("排名：" + result.rank + "/16");
            report.coreStats.Add("击倒数：" + result.kills);
            report.coreStats.Add("生存时间：" + result.survivalTime);
            report.coreStats.Add("资源效率：" + result.resourceEfficiency.ToString("0"));
            report.coreStats.Add("枪械适配度：" + result.weaponAdaptation.ToString("0"));
            report.coreStats.Add("团队默契：" + result.teamChemistry.ToString("0"));
            report.highlights.Add("对手风格：" + result.opponentStyleLabel);
            report.highlights.Add("赛中决策：" + result.midMatchDecisionLabel);
            if (!string.IsNullOrEmpty(result.tacticImpactSummary))
            {
                report.highlights.Add(result.tacticImpactSummary);
            }
            report.highlights.Add("本局 MVP：" + result.mvp);
            report.highlights.Add("压力位：" + result.burden);
            report.highlights.Add("关键转折：" + result.turningPoint);
            report.highlights.Add("战场进程：" + result.battlefieldFrames.Count + " 个可视化节点");
            for (var i = 0; i < result.keyEvents.Count && i < 3; i++)
            {
                report.highlights.Add("关键事件：" + result.keyEvents[i]);
            }

            foreach (var phase in result.phaseScores)
            {
                report.phaseReviews.Add(phase.summary + "：" + phase.score.ToString("0"));
            }

            AddBattleInsights(result, report);
            report.keyEvents.AddRange(result.keyEvents);
            report.fullTimeline.AddRange(result.fullTimeline);
            report.playerActions.AddRange(result.playerActions);
            report.battlefieldFrames.AddRange(result.battlefieldFrames);
            report.actionPlan.AddRange(actionPlanService.BuildActionPlan(result));
            AddSuggestions(result, report);
            AddActionPlanToSuggestions(report);
            AddImprovementHints(report);
            AddCauseTags(result, report);
            AddRankedVerificationSummary(result, report);
            return report;
        }

        private static string BuildSummary(MatchSimulationResult result)
        {
            if (result.booyah)
            {
                return "队伍整体发挥稳定，关键阶段处理良好。";
            }

            if (result.weaknessTags.Contains(WeaknessTag.LongRangePressure))
            {
                return "队伍远程压制不足，建议调整搜刮偏好或训练狙击手。";
            }

            if (result.weaknessTags.Contains(WeaknessTag.RotationRisk))
            {
                return "队伍中期转移存在风险，建议提升地图熟练度和指挥能力。";
            }

            return "队伍表现接近晋级线，建议继续提升核心选手训练。";
        }

        private static void AddBattleInsights(MatchSimulationResult result, MatchReportData report)
        {
            report.battleInsights.Add("战场节奏：" + (result.rank <= 4 ? "前中期执行稳定，决赛圈有主动权。" : "中期之后空间被压缩，决赛圈容错不足。"));
            report.battleInsights.Add("资源到交火转化：" + result.resourceEfficiency.ToString("0") + " / " + result.weaponAdaptation.ToString("0") + "，决定首轮交火质量。");
            report.battleInsights.Add("队伍协同：" + result.teamChemistry.ToString("0") + "，影响转移、救援和最后一轮补枪。");
            for (var i = 0; i < result.tacticInsights.Count; i++)
            {
                report.battleInsights.Add(result.tacticInsights[i]);
            }
            if (result.fullTimeline.Count > 0)
            {
                report.battleInsights.Add("主线首段：" + result.fullTimeline[0]);
                report.battleInsights.Add("主线收束：" + result.fullTimeline[result.fullTimeline.Count - 1]);
            }

            if (result.battlefieldFrames.Count > 0)
            {
                var lastFrame = result.battlefieldFrames[result.battlefieldFrames.Count - 1];
                report.battleInsights.Add("最终态势：我方优势 " + lastFrame.squadAdvantage + " / 敌方压力 " + lastFrame.enemyPressure + " / 圈压 " + lastFrame.zonePressure + "。");
            }
        }

        private static void AddSuggestions(MatchSimulationResult result, MatchReportData report)
        {
            if (result.weaknessTags.Count == 0)
            {
                report.suggestions.Add("保持当前训练节奏，准备挑战更高级赛事。");
                return;
            }

            foreach (var tag in result.weaknessTags)
            {
                switch (tag)
                {
                    case WeaknessTag.LongRangePressure:
                        report.suggestions.Add("下场选择“远程武器”搜刮偏好，并训练 Sniper / Marksman 熟练度。");
                        break;
                    case WeaknessTag.RescueFailed:
                        report.suggestions.Add("安排支援位进入定位训练室，并通过团队训练提升默契。");
                        break;
                    case WeaknessTag.RotationRisk:
                        report.suggestions.Add("提升地图熟练度、指挥熟练度和战术理解，降低中期转移风险。");
                        break;
                    case WeaknessTag.LowFirepower:
                        report.suggestions.Add("训练突击手枪法和主武器熟练度，提高遭遇战输出。");
                        break;
                    case WeaknessTag.LowStamina:
                        report.suggestions.Add("安排体能中心恢复，避免连续赛程后期衰减。");
                        break;
                    case WeaknessTag.LowMorale:
                        report.suggestions.Add("安排复盘室或心理辅导室，提升关键局稳定性。");
                        break;
                }
            }
        }

        private static void AddActionPlanToSuggestions(MatchReportData report)
        {
            for (var i = report.actionPlan.Count - 1; i >= 0; i--)
            {
                var line = "行动：" + report.actionPlan[i];
                if (!report.suggestions.Contains(line))
                {
                    report.suggestions.Insert(0, line);
                }
            }
        }

        private static void AddImprovementHints(MatchReportData report)
        {
            if (report.previousWeaknessTags == null || report.previousWeaknessTags.Count == 0)
            {
                return;
            }

            var resolved = new List<WeaknessTag>();
            foreach (var prev in report.previousWeaknessTags)
            {
                if (!report.currentWeaknessTags.Contains(prev))
                {
                    resolved.Add(prev);
                }
            }

            foreach (var tag in resolved)
            {
                switch (tag)
                {
                    case WeaknessTag.LongRangePressure:
                        report.improvementHints.Add("远程压制短板已改善，枪法训练生效。");
                        break;
                    case WeaknessTag.RotationRisk:
                        report.improvementHints.Add("中期转移风险降低，战术训练生效。");
                        break;
                    case WeaknessTag.LowFirepower:
                        report.improvementHints.Add("遭遇战输出提升，火力训练生效。");
                        break;
                    case WeaknessTag.LowStamina:
                        report.improvementHints.Add("体能衰减问题改善，恢复训练生效。");
                        break;
                    case WeaknessTag.LowMorale:
                        report.improvementHints.Add("士气稳定性提升，心态训练生效。");
                        break;
                    case WeaknessTag.RescueFailed:
                        report.improvementHints.Add("救援配合改善，默契训练生效。");
                        break;
                }
            }

            if (resolved.Count > 0 && report.currentWeaknessTags.Count > 0)
            {
                report.improvementHints.Add("仍有短板需要继续训练：" + string.Join("、", report.currentWeaknessTags));
            }
        }

        private static void AddCauseTags(MatchSimulationResult result, MatchReportData report)
        {
            report.causeTags = MatchReportCauseTagService.AnalyzeCauseTags(result);
        }

        private static void AddRankedVerificationSummary(MatchSimulationResult result, MatchReportData report)
        {
            var summary = "排位验证：";
            if (result.rank <= 4)
            {
                summary += "优秀表现，排位分大幅提升。";
            }
            else if (result.rank <= 8)
            {
                summary += "良好表现，排位分稳定增长。";
            }
            else if (result.rank <= 12)
            {
                summary += "一般表现，排位分小幅变化。";
            }
            else
            {
                summary += "表现不佳，排位分可能下降。";
            }

            report.rankedVerificationSummary = summary;
            report.rankedScoreChange = CalculateRankedScoreChange(result.rank);
            report.fansChange = CalculateFansChange(result.rank, result.kills);
            report.fundsChange = CalculateFundsChange(result.rank);
            report.heatChange = CalculateHeatChange(result.rank, result.kills);
        }

        private static int CalculateRankedScoreChange(int rank)
        {
            if (rank == 1) return 50;
            if (rank <= 4) return 30;
            if (rank <= 8) return 15;
            if (rank <= 12) return 5;
            return -10;
        }

        private static int CalculateFansChange(int rank, int kills)
        {
            var baseFans = rank == 1 ? 50 : rank <= 4 ? 30 : rank <= 8 ? 15 : 5;
            return baseFans + kills * 3;
        }

        private static int CalculateFundsChange(int rank)
        {
            if (rank == 1) return 200;
            if (rank <= 4) return 150;
            if (rank <= 8) return 100;
            if (rank <= 12) return 50;
            return 20;
        }

        private static int CalculateHeatChange(int rank, int kills)
        {
            var baseHeat = rank == 1 ? 30 : rank <= 4 ? 20 : rank <= 8 ? 10 : 5;
            return baseHeat + kills * 2;
        }
    }
}

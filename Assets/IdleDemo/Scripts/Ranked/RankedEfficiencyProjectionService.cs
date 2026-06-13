using System;
using System.Collections.Generic;
using IdleDemo.Data;
using IdleDemo.Training;

namespace IdleDemo.Ranked
{
    public sealed class RankedEfficiencyProjectionService
    {
        public RankedProjectionResult CalculateProjection(
            PlayerData player,
            TrainingType trainingType,
            TacticType tactic,
            RankedState rankedState)
        {
            if (player == null)
            {
                return new RankedProjectionResult
                {
                    summary = "无法生成排位预测：选手数据缺失。",
                    efficiencyRange = "0%",
                    trend = "无变化",
                    recommendedEvents = new List<string>()
                };
            }

            var baseEfficiency = CalculateBaseEfficiency(player, trainingType);
            var tacticBonus = CalculateTacticBonus(tactic, trainingType);
            var totalEfficiency = baseEfficiency + tacticBonus;

            var minEfficiency = (int)(totalEfficiency * 0.8f);
            var maxEfficiency = (int)(totalEfficiency * 1.2f);

            var trend = DetermineTrend(totalEfficiency);
            var recommendedEvents = GenerateRecommendations(trainingType, tactic);

            return new RankedProjectionResult
            {
                summary = BuildSummary(player.displayName, trainingType, minEfficiency, maxEfficiency, trend),
                efficiencyRange = minEfficiency + "%-" + maxEfficiency + "%",
                trend = trend,
                recommendedEvents = recommendedEvents
            };
        }

        private float CalculateBaseEfficiency(PlayerData player, TrainingType trainingType)
        {
            switch (trainingType)
            {
                case TrainingType.Shooting:
                    return player.growth.shooting * 0.15f;
                case TrainingType.WeaponMastery:
                    return PlayerAttributeUtility.GetWeaponMastery(player, WeaponType.Smg) * 0.12f;
                case TrainingType.MapMastery:
                    return player.growth.mapMastery * 0.1f;
                case TrainingType.BrMastery:
                    return player.growth.brMastery * 0.1f;
                case TrainingType.TacticUnderstanding:
                    return PlayerAttributeUtility.GetTacticUnderstanding(player, TacticType.Stable) * 0.12f;
                case TrainingType.TeamChemistry:
                    return player.growth.teamChemistry * 0.08f;
                case TrainingType.MatchReview:
                    return player.growth.matchExperience * 0.1f;
                case TrainingType.StaminaRecovery:
                    return player.state.currentStamina * 0.05f;
                case TrainingType.MentalCoaching:
                    return player.state.morale * 0.05f;
                default:
                    return 5f;
            }
        }

        private float CalculateTacticBonus(TacticType tactic, TrainingType trainingType)
        {
            if (tactic == TacticType.Aggressive && trainingType == TrainingType.Shooting)
            {
                return 3f;
            }
            if (tactic == TacticType.Stable && trainingType == TrainingType.TacticUnderstanding)
            {
                return 3f;
            }
            if (tactic == TacticType.Balanced && trainingType == TrainingType.TeamChemistry)
            {
                return 2f;
            }
            return 0f;
        }

        private string DetermineTrend(float efficiency)
        {
            if (efficiency >= 12f)
            {
                return "显著提升";
            }
            if (efficiency >= 8f)
            {
                return "稳步提升";
            }
            if (efficiency >= 4f)
            {
                return "小幅提升";
            }
            return "微弱提升";
        }

        private List<string> GenerateRecommendations(TrainingType trainingType, TacticType tactic)
        {
            var recommendations = new List<string>();

            switch (trainingType)
            {
                case TrainingType.Shooting:
                    recommendations.Add("接下来 3 轮排位观察击倒事件");
                    break;
                case TrainingType.WeaponMastery:
                    recommendations.Add("接下来 3 轮排位观察武器适应事件");
                    break;
                case TrainingType.MapMastery:
                    recommendations.Add("接下来 3 轮排位观察转移事件");
                    break;
                case TrainingType.TacticUnderstanding:
                    recommendations.Add("接下来 3 轮排位观察战术执行事件");
                    break;
                case TrainingType.TeamChemistry:
                    recommendations.Add("接下来 3 轮排位观察团队协作事件");
                    break;
                default:
                    recommendations.Add("接下来 3 轮排位验证训练效果");
                    break;
            }

            return recommendations;
        }

        private string BuildSummary(string playerName, TrainingType trainingType, int minEfficiency, int maxEfficiency, string trend)
        {
            var typeName = GetTrainingTypeName(trainingType);
            return playerName + " 完成" + typeName + "，预计排位效率 +" + minEfficiency + "%-" + maxEfficiency + "%，" + trend + "。";
        }

        private string GetTrainingTypeName(TrainingType trainingType)
        {
            switch (trainingType)
            {
                case TrainingType.Shooting:
                    return "枪法训练";
                case TrainingType.WeaponMastery:
                    return "武器精通";
                case TrainingType.MapMastery:
                    return "地图理解";
                case TrainingType.BrMastery:
                    return "BR精通";
                case TrainingType.TacticUnderstanding:
                    return "战术理解";
                case TrainingType.TeamChemistry:
                    return "团队默契";
                case TrainingType.MatchReview:
                    return "比赛复盘";
                case TrainingType.StaminaRecovery:
                    return "体能恢复";
                case TrainingType.MentalCoaching:
                    return "心理辅导";
                default:
                    return "训练";
            }
        }
    }

    public sealed class RankedProjectionResult
    {
        public string summary;
        public string efficiencyRange;
        public string trend;
        public List<string> recommendedEvents;
    }
}

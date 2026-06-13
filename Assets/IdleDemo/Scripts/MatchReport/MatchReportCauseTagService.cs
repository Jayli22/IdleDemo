using System;
using System.Collections.Generic;
using IdleDemo.Data;

namespace IdleDemo.MatchReport
{
    public enum CauseTag
    {
        TrainingEffect,
        TacticImpact,
        WeaknessExposed,
        PlayerTrait,
        RankedVerification,
        Teamwork,
        HighlightEvent
    }

    public sealed class CauseTagEntry
    {
        public CauseTag tag;
        public string description;
        public string source;
    }

    public static class MatchReportCauseTagService
    {
        public static List<CauseTagEntry> AnalyzeCauseTags(MatchSimulationResult result)
        {
            var tags = new List<CauseTagEntry>();
            if (result == null)
            {
                return tags;
            }

            AddTrainingEffectTags(result, tags);
            AddTacticImpactTags(result, tags);
            AddWeaknessExposedTags(result, tags);
            AddPlayerTraitTags(result, tags);
            AddRankedVerificationTags(result, tags);
            AddTeamworkTags(result, tags);
            AddHighlightEventTags(result, tags);

            return tags;
        }

        private static void AddTrainingEffectTags(MatchSimulationResult result, List<CauseTagEntry> tags)
        {
            if (result.weaponAdaptation >= 70f)
            {
                tags.Add(new CauseTagEntry
                {
                    tag = CauseTag.TrainingEffect,
                    description = "武器适应度高，训练效果显著",
                    source = "武器精通训练"
                });
            }

            if (result.teamChemistry >= 65f)
            {
                tags.Add(new CauseTagEntry
                {
                    tag = CauseTag.TrainingEffect,
                    description = "团队默契良好，团队训练生效",
                    source = "团队训练"
                });
            }
        }

        private static void AddTacticImpactTags(MatchSimulationResult result, List<CauseTagEntry> tags)
        {
            if (!string.IsNullOrEmpty(result.tacticImpactSummary))
            {
                tags.Add(new CauseTagEntry
                {
                    tag = CauseTag.TacticImpact,
                    description = result.tacticImpactSummary,
                    source = "战术配置"
                });
            }

            if (result.tacticInsights != null)
            {
                foreach (var insight in result.tacticInsights)
                {
                    tags.Add(new CauseTagEntry
                    {
                        tag = CauseTag.TacticImpact,
                        description = insight,
                        source = "战术执行"
                    });
                }
            }
        }

        private static void AddWeaknessExposedTags(MatchSimulationResult result, List<CauseTagEntry> tags)
        {
            if (result.weaknessTags == null)
            {
                return;
            }

            foreach (var weakness in result.weaknessTags)
            {
                var description = GetWeaknessDescription(weakness);
                tags.Add(new CauseTagEntry
                {
                    tag = CauseTag.WeaknessExposed,
                    description = description,
                    source = "短板暴露"
                });
            }
        }

        private static void AddPlayerTraitTags(MatchSimulationResult result, List<CauseTagEntry> tags)
        {
            if (!string.IsNullOrEmpty(result.mvp))
            {
                tags.Add(new CauseTagEntry
                {
                    tag = CauseTag.PlayerTrait,
                    description = result.mvp + " 本局表现突出",
                    source = "选手特质"
                });
            }

            if (!string.IsNullOrEmpty(result.burden))
            {
                tags.Add(new CauseTagEntry
                {
                    tag = CauseTag.PlayerTrait,
                    description = result.burden + " 承受较大压力",
                    source = "选手状态"
                });
            }
        }

        private static void AddRankedVerificationTags(MatchSimulationResult result, List<CauseTagEntry> tags)
        {
            if (result.rank <= 4)
            {
                tags.Add(new CauseTagEntry
                {
                    tag = CauseTag.RankedVerification,
                    description = "排名前四，排位验证效果优秀",
                    source = "排位验证"
                });
            }
            else if (result.rank <= 8)
            {
                tags.Add(new CauseTagEntry
                {
                    tag = CauseTag.RankedVerification,
                    description = "排名中上游，排位验证效果良好",
                    source = "排位验证"
                });
            }
        }

        private static void AddTeamworkTags(MatchSimulationResult result, List<CauseTagEntry> tags)
        {
            if (result.teamChemistry >= 60f)
            {
                tags.Add(new CauseTagEntry
                {
                    tag = CauseTag.Teamwork,
                    description = "团队协作良好，配合默契",
                    source = "团队协作"
                });
            }
        }

        private static void AddHighlightEventTags(MatchSimulationResult result, List<CauseTagEntry> tags)
        {
            if (result.booyah)
            {
                tags.Add(new CauseTagEntry
                {
                    tag = CauseTag.HighlightEvent,
                    description = "成功夺冠，高光时刻",
                    source = "比赛结果"
                });
            }

            if (result.kills >= 6)
            {
                tags.Add(new CauseTagEntry
                {
                    tag = CauseTag.HighlightEvent,
                    description = "高击杀数，进攻表现突出",
                    source = "击倒数据"
                });
            }
        }

        private static string GetWeaknessDescription(WeaknessTag weakness)
        {
            switch (weakness)
            {
                case WeaknessTag.LongRangePressure:
                    return "远程压制不足，被对手远距离消耗";
                case WeaknessTag.RotationRisk:
                    return "中期转移风险高，容易被截击";
                case WeaknessTag.RescueFailed:
                    return "救援配合失败，队友倒地无法及时支援";
                case WeaknessTag.LowFirepower:
                    return "火力输出不足，遭遇战处于劣势";
                case WeaknessTag.LowStamina:
                    return "体能衰减严重，后期表现下降";
                case WeaknessTag.LowMorale:
                    return "士气低落，关键局发挥不稳定";
                default:
                    return "存在短板需要改进";
            }
        }

        public static string GetCauseTagName(CauseTag tag)
        {
            switch (tag)
            {
                case CauseTag.TrainingEffect:
                    return "训练生效";
                case CauseTag.TacticImpact:
                    return "战术影响";
                case CauseTag.WeaknessExposed:
                    return "短板暴露";
                case CauseTag.PlayerTrait:
                    return "选手特质";
                case CauseTag.RankedVerification:
                    return "排位验证";
                case CauseTag.Teamwork:
                    return "团队协作";
                case CauseTag.HighlightEvent:
                    return "高光事件";
                default:
                    return "其他";
            }
        }
    }
}

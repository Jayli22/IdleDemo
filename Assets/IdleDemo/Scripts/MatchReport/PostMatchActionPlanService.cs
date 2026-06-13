using System.Collections.Generic;
using IdleDemo.Data;

namespace IdleDemo.MatchReport
{
    public sealed class PostMatchActionPlanService
    {
        public List<string> BuildActionPlan(MatchSimulationResult result)
        {
            var plan = new List<string>();
            if (result == null)
            {
                plan.Add("恢复：先完成一场有效比赛，再分配训练计划。");
                return plan;
            }

            AddWeaknessActions(plan, result);
            AddPhaseAction(plan, result);
            AddNextMatchAction(plan, result);
            AddUnique(plan, result.booyah
                ? "进阶目标：保留当前阵容，提高对手难度，追求连续 Booyah。"
                : "闭环目标：先完成一次定向训练，调整赛前配置，再重打一场验证短板是否改善。");
            return plan;
        }

        private static void AddWeaknessActions(List<string> plan, MatchSimulationResult result)
        {
            foreach (var tag in result.weaknessTags)
            {
                switch (tag)
                {
                    case WeaknessTag.LongRangePressure:
                        AddUnique(plan, "训练：把一名核心选手改为武器或定位训练，补足 Sniper / Marksman 远程覆盖。");
                        AddUnique(plan, "配置：下一场选择远程武器搜刮偏好，验证枪械适配度是否提升。");
                        AddUnique(plan, "招募：考虑引入狙击手角色，提升远程压制能力。");
                        break;
                    case WeaknessTag.RotationRisk:
                        AddUnique(plan, "训练：让指挥位优先做地图或战术训练，降低中期转移失误。");
                        AddUnique(plan, "配置：如果上一场转移崩盘，下一场优先选择卡圈边决策。");
                        AddUnique(plan, "调阵容：确保队伍有指挥位，提升战术执行力。");
                        break;
                    case WeaknessTag.LowFirepower:
                        AddUnique(plan, "训练：让突击核心做枪法训练，提高首轮接敌输出。");
                        AddUnique(plan, "配置：近战火力稳定后，再切换激进进攻战术。");
                        AddUnique(plan, "招募：考虑招募高射击属性的突击手。");
                        break;
                    case WeaknessTag.LowStamina:
                        AddUnique(plan, "训练：下一场大型比赛前先执行团队体能恢复。");
                        AddUnique(plan, "设施升级：提升体能恢复设施等级，加快恢复速度。");
                        break;
                    case WeaknessTag.LowMorale:
                        AddUnique(plan, "训练：安排复盘或心态训练，稳定决赛圈判断。");
                        AddUnique(plan, "设施升级：建设心理辅导室，提升选手心态稳定性。");
                        break;
                    case WeaknessTag.RescueFailed:
                        AddUnique(plan, "训练：让支援位做默契训练，下一场避免被迫分踩承压。");
                        AddUnique(plan, "配置：调整阵容确保有支援位，提升救援配合能力。");
                        AddUnique(plan, "招募：考虑招募高沟通属性的支援手。");
                        break;
                }
            }
        }

        private static void AddPhaseAction(List<string> plan, MatchSimulationResult result)
        {
            var weakest = FindWeakestPhase(result);
            switch (weakest)
            {
                case MatchPhase.Loot:
                    AddUnique(plan, "优先级：先修正前期资源转化，再考虑更换阵容。");
                    break;
                case MatchPhase.Encounter:
                    AddUnique(plan, "优先级：下一场前先测试一次输出向训练循环。");
                    break;
                case MatchPhase.Rotation:
                    AddUnique(plan, "优先级：优先提升路线选择和指挥位地图熟练度。");
                    break;
                case MatchPhase.FinalCircle:
                    AddUnique(plan, "优先级：补体能、士气和决赛圈复盘。");
                    break;
            }
        }

        private static void AddNextMatchAction(List<string> plan, MatchSimulationResult result)
        {
            if (result.rank <= 4)
            {
                AddUnique(plan, "下一场：保留当前阵容，只改一个变量，让提升是否有效更容易读出来。");
            }
            else
            {
                AddUnique(plan, "下一场：先冲前 8，关键短板修正后再追前 4。");
            }
        }

        private static MatchPhase FindWeakestPhase(MatchSimulationResult result)
        {
            if (result.phaseScores == null || result.phaseScores.Count == 0)
            {
                return MatchPhase.Encounter;
            }

            var weakest = result.phaseScores[0];
            for (var i = 1; i < result.phaseScores.Count; i++)
            {
                if (result.phaseScores[i].score < weakest.score)
                {
                    weakest = result.phaseScores[i];
                }
            }

            return weakest.phase;
        }

        private static void AddUnique(List<string> plan, string line)
        {
            if (!string.IsNullOrEmpty(line) && !plan.Contains(line))
            {
                plan.Add(line);
            }
        }
    }
}

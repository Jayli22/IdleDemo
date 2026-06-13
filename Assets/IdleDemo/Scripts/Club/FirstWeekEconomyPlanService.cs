using System;
using System.Collections.Generic;

namespace IdleDemo.Club
{
    public readonly struct FirstWeekEconomyPlan
    {
        public readonly int day;
        public readonly int trainingReserve;
        public readonly int dataReserve;
        public readonly string spendPriority;
        public readonly string rewardTarget;
        public readonly string guardrail;

        public FirstWeekEconomyPlan(
            int day,
            int trainingReserve,
            int dataReserve,
            string spendPriority,
            string rewardTarget,
            string guardrail)
        {
            this.day = day;
            this.trainingReserve = trainingReserve;
            this.dataReserve = dataReserve;
            this.spendPriority = spendPriority;
            this.rewardTarget = rewardTarget;
            this.guardrail = guardrail;
        }

        public List<string> ToDisplayLines(ClubState club)
        {
            var lines = new List<string>();
            var currentTraining = club == null ? 0 : club.trainingPoints;
            var currentData = club == null ? 0 : club.dataPoints;
            lines.Add("第 " + day + " 天预算：保留训练点 " + trainingReserve + " / 数据点 " + dataReserve + "。当前：" + currentTraining + " / " + currentData + "。");
            lines.Add("消耗优先：" + spendPriority);
            lines.Add("收益目标：" + rewardTarget);
            lines.Add("边界：" + guardrail);
            return lines;
        }
    }

    public sealed class FirstWeekEconomyPlanService
    {
        public FirstWeekEconomyPlan BuildPlan(ClubState club, bool hasFullTeam)
        {
            var day = ClampDay(club == null ? 1 : club.day);
            switch (day)
            {
                case 1:
                    return new FirstWeekEconomyPlan(
                        day,
                        12,
                        5,
                        hasFullTeam ? "先保留数据点，等首份战报指出短板。" : "4人队成型前先不要消耗资源。",
                        "首份战报 + 一次训练循环。",
                        "避免没有证据就随机训练。");
                case 2:
                    return new FirstWeekEconomyPlan(
                        day,
                        16,
                        8,
                        "训练点只投给战报里最关键的短板。",
                        "验证一次配置调整是否改善排名或阶段评分。",
                        "为第3天的搜刮测试保留足够数据点。");
                case 3:
                    return new FirstWeekEconomyPlan(
                        day,
                        18,
                        12,
                        "只做一次搜刮或战术实验，然后停止继续改变量。",
                        "对比两份战报，确保只有一个配置差异。",
                        "不要同时追所有弱项标签。");
                case 4:
                    return new FirstWeekEconomyPlan(
                        day,
                        14,
                        10,
                        "为一名补定位短板的试训选手保留资金和试训券。",
                        "签下或收藏一名能修补最弱定位的选手。",
                        "避免用重复定位填满替补席。");
                case 5:
                    return new FirstWeekEconomyPlan(
                        day,
                        20,
                        12,
                        "连续打杯赛前优先投入体能恢复。",
                        "完成两次健康杯赛尝试，避免核心阵容耗尽。",
                        "只有替补能补齐定位时才轮换。");
                case 6:
                    return new FirstWeekEconomyPlan(
                        day,
                        16,
                        14,
                        "把资源投给最可能制造分享高光的阵容。",
                        "把最佳战报转成分享卡证据。",
                        "不要因为单次幸运结果过度投入。");
                default:
                    return new FirstWeekEconomyPlan(
                        day,
                        24,
                        16,
                        "把存下来的资源投给阻挡奖杯的具体短板。",
                        "赢下第一座小杯赛奖杯，或明确阻塞点。",
                        "演示版数值只作节奏信号，不代表最终经济。");
            }
        }

        private static int ClampDay(int day)
        {
            return Math.Max(1, Math.Min(7, day));
        }
    }
}

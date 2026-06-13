using System;
using System.Collections.Generic;

namespace IdleDemo.Club
{
    public sealed class FirstWeekPlanService
    {
        public List<string> BuildPlan(ClubState club, bool hasFullTeam, bool hasMatchReport)
        {
            var plan = new List<string>();
            var day = Math.Max(1, Math.Min(7, club == null ? 1 : club.day));
            plan.Add("第 " + day + " 天：" + BuildDayFocus(day));
            plan.Add("下一步：" + BuildNextAction(club, hasFullTeam, hasMatchReport));
            plan.Add("阶段目标：" + BuildMilestone(day, club));
            return plan;
        }

        private static string BuildDayFocus(int day)
        {
            switch (day)
            {
                case 1:
                    return "熟悉招募、训练、比赛战报循环。";
                case 2:
                    return "验证一次训练选择能改善下一份战报。";
                case 3:
                    return "测试战术和搜刮偏好的影响。";
                case 4:
                    return "刷新招募，补齐阵容短板。";
                case 5:
                    return "在多次杯赛中管理体能。";
                case 6:
                    return "用明确高光生成分享卡。";
                default:
                    return "冲击第一座小杯赛奖杯。";
            }
        }

        private static string BuildNextAction(ClubState club, bool hasFullTeam, bool hasMatchReport)
        {
            if (!hasFullTeam)
            {
                return "先凑齐一支4人队伍，再进入下一场大型比赛。";
            }

            if (club == null || club.matchesPlayed <= 0)
            {
                return "先打一场大型比赛，读完战报后再定向训练。";
            }

            if (!hasMatchReport)
            {
                return "打开最新战报，选一个短板优先修。";
            }

            if (club.recruitCount <= 0 && club.day >= 4)
            {
                return "刷新招募，签下一名能补弱势定位的选手。";
            }

            if (club.bestRank > 8)
            {
                return "围绕战报最弱项训练，先稳定前8。";
            }

            if (club.bestRank > 4)
            {
                return "只调整一个赛前变量，冲击前4。";
            }

            return "保留赢过的阵容，继续验证可复现的夺冠证明。";
        }

        private static string BuildMilestone(int day, ClubState club)
        {
            var bestRank = club == null ? 16 : club.bestRank;
            if (day <= 2)
            {
                return "完成一次由战报驱动的提升循环。";
            }

            if (day <= 4)
            {
                return bestRank <= 8 ? "稳定前8并解锁更深招募。" : "先打进前8，再扩充阵容。";
            }

            if (day <= 6)
            {
                return bestRank <= 4 ? "把最佳战报转成可分享高光。" : "用健康阵容打进前4。";
            }

            return "拿到奖杯，或明确阻挡奖杯的具体短板。";
        }
    }
}

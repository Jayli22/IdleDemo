using System.Collections.Generic;
using IdleDemo.Data;

namespace IdleDemo.Simulation
{
    internal static class RealtimeBattleEndgamePressureSystem
    {
        public static void ApplyLateEliminations(
            List<RealtimeTeamState> teams,
            List<RealtimeMemberState> members,
            RealtimeBattleResult result,
            float time,
            float tickSeconds)
        {
            if (time < 935f || CountAliveTeams(teams) <= 1 || time % 12f >= tickSeconds)
            {
                return;
            }

            RealtimeTeamState weakest = null;
            var weakestScore = float.MaxValue;
            foreach (var team in teams)
            {
                if (team.aliveCount <= 0)
                {
                    continue;
                }

                var score = team.aliveCount * 30f + team.resourceScore + team.armorScore + team.morale - team.fatigue;
                if (score < weakestScore)
                {
                    weakest = team;
                    weakestScore = score;
                }
            }

            if (weakest == null)
            {
                return;
            }

            RealtimeMemberLifeStateSystem.EliminateMemberByPressure(weakest, members, time);
            if (weakest.aliveCount <= 0)
            {
                weakest.intent = RealtimeTeamIntent.Eliminated;
                weakest.eliminatedTime = time;
                RealtimeBattleEventLog.Add(result, time, RealtimeEventType.Elimination, -1, weakest.teamId, weakest.currentZoneId, weakest.isPlayerTeam ? 5 : 3,
                    RealtimeBattleEventLog.TimeLabel(time) + " 决赛圈收束，" + weakest.teamName + " 被多方枪线淘汰。");
            }
        }

        private static int CountAliveTeams(List<RealtimeTeamState> teams)
        {
            var count = 0;
            foreach (var team in teams)
            {
                if (team.aliveCount > 0)
                {
                    count++;
                }
            }

            return count;
        }
    }
}

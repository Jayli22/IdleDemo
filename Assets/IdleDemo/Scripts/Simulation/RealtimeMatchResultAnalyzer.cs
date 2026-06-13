using System;
using IdleDemo.Data;

namespace IdleDemo.Simulation
{
    internal static class RealtimeMatchResultAnalyzer
    {
        public static int CalculateRank(RealtimeBattleResult realtime)
        {
            if (realtime == null || realtime.snapshots == null || realtime.snapshots.Count == 0)
            {
                return 0;
            }

            var finalSnapshot = realtime.snapshots[realtime.snapshots.Count - 1];
            var player = RealtimeBattleQueryUtility.FindTeam(finalSnapshot, 1);
            if (player == null)
            {
                return 0;
            }

            if (realtime.winnerTeamId == 1)
            {
                return 1;
            }

            var playerEnd = player.eliminatedTime >= 0f ? player.eliminatedTime : realtime.duration + 1f;
            var rank = 1;
            foreach (var team in finalSnapshot.teams)
            {
                if (team.teamId == 1)
                {
                    continue;
                }

                var teamEnd = team.eliminatedTime >= 0f ? team.eliminatedTime : realtime.duration + 1f;
                if (teamEnd > playerEnd)
                {
                    rank++;
                }
            }

            return Math.Max(1, Math.Min(16, rank));
        }

        public static int CalculateKills(RealtimeBattleResult realtime)
        {
            if (realtime == null || realtime.eventLog == null)
            {
                return 0;
            }

            var knocks = 0;
            var eliminations = 0;
            foreach (var eventData in realtime.eventLog)
            {
                if (eventData.primaryTeamId != 1 || eventData.secondaryTeamId <= 0)
                {
                    continue;
                }

                if (eventData.eventType == RealtimeEventType.Knock)
                {
                    knocks++;
                }
                else if (eventData.eventType == RealtimeEventType.Elimination)
                {
                    eliminations++;
                }
            }

            return Math.Max(eliminations, knocks / 2);
        }

        public static string FormatSurvivalTime(RealtimeBattleResult realtime)
        {
            if (realtime == null || realtime.snapshots == null || realtime.snapshots.Count == 0)
            {
                return "00:00";
            }

            var finalSnapshot = realtime.snapshots[realtime.snapshots.Count - 1];
            var player = RealtimeBattleQueryUtility.FindTeam(finalSnapshot, 1);
            var time = player == null || player.eliminatedTime < 0f ? realtime.duration : player.eliminatedTime;
            return FormatTime(time);
        }

        private static string FormatTime(float time)
        {
            var minutes = (int)(time / 60f);
            var seconds = (int)(time % 60f);
            return minutes.ToString("00") + ":" + seconds.ToString("00");
        }
    }
}

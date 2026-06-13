using System.Collections.Generic;
using IdleDemo.Data;

namespace IdleDemo.Simulation
{
    internal static class RealtimeTeamStateUtility
    {
        public static int CountTeamMembers(List<RealtimeMemberState> members, int teamId)
        {
            var count = 0;
            for (var i = 0; i < members.Count; i++)
            {
                if (members[i].teamId == teamId)
                {
                    count++;
                }
            }

            return count;
        }

        public static void RecenterTeamOnAliveMembers(RealtimeTeamState team, List<RealtimeMemberState> members)
        {
            var x = 0f;
            var y = 0f;
            var count = 0;
            for (var i = 0; i < members.Count; i++)
            {
                var member = members[i];
                if (member.teamId != team.teamId || !member.alive)
                {
                    continue;
                }

                x += member.x;
                y += member.y;
                count++;
            }

            if (count <= 0)
            {
                return;
            }

            team.x = Clamp01(x / count);
            team.y = Clamp01(y / count);
        }

        public static void SyncTeamCounts(RealtimeTeamState team, List<RealtimeMemberState> members)
        {
            var alive = 0;
            var knocked = 0;
            for (var i = 0; i < members.Count; i++)
            {
                if (members[i].teamId != team.teamId || !members[i].alive)
                {
                    continue;
                }

                alive++;
                if (members[i].knocked)
                {
                    knocked++;
                }
            }

            team.aliveCount = alive;
            team.knockedCount = knocked;
        }

        private static float Clamp01(float value)
        {
            if (value < 0f) return 0f;
            if (value > 1f) return 1f;
            return value;
        }
    }
}

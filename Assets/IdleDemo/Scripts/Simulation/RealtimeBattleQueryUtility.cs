using IdleDemo.Data;

namespace IdleDemo.Simulation
{
    internal static class RealtimeBattleQueryUtility
    {
        public static RealtimeBattleSnapshot FindSnapshotAtOrAfter(RealtimeBattleResult realtime, float time)
        {
            if (realtime == null || realtime.snapshots == null)
            {
                return null;
            }

            RealtimeBattleSnapshot best = null;
            for (var i = 0; i < realtime.snapshots.Count; i++)
            {
                var snapshot = realtime.snapshots[i];
                if (snapshot.time >= time)
                {
                    return snapshot;
                }

                best = snapshot;
            }

            return best;
        }

        public static RealtimeTeamState FindTeam(RealtimeBattleSnapshot snapshot, int teamId)
        {
            if (snapshot == null || snapshot.teams == null)
            {
                return null;
            }

            for (var i = 0; i < snapshot.teams.Count; i++)
            {
                if (snapshot.teams[i].teamId == teamId)
                {
                    return snapshot.teams[i];
                }
            }

            return null;
        }

        public static RealtimeMemberState FindMember(RealtimeBattleSnapshot snapshot, string playerId)
        {
            if (snapshot == null || snapshot.members == null)
            {
                return null;
            }

            for (var i = 0; i < snapshot.members.Count; i++)
            {
                if (snapshot.members[i].playerId == playerId)
                {
                    return snapshot.members[i];
                }
            }

            return null;
        }

        public static RealtimeMemberState FindFinalMember(RealtimeBattleResult realtime, string playerId)
        {
            if (realtime == null || realtime.finalMembers == null)
            {
                return null;
            }

            for (var i = 0; i < realtime.finalMembers.Count; i++)
            {
                if (realtime.finalMembers[i].playerId == playerId)
                {
                    return realtime.finalMembers[i];
                }
            }

            return null;
        }
    }
}

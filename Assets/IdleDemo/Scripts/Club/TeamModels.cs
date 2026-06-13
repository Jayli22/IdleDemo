using System.Collections.Generic;

namespace IdleDemo.Club
{
    public enum TeamActionType
    {
        Training,
        CommercialMatch
    }

    public sealed class ManagedTeam
    {
        public string teamName;
        public readonly List<string> playerIds = new List<string>();
        public TeamActionType actionType = TeamActionType.Training;
        public int completedTicks;
    }
}

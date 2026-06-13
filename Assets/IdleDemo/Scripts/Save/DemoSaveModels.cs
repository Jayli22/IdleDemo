using System;
using System.Collections.Generic;
using IdleDemo.Data;
using IdleDemo.Ranked;

namespace IdleDemo.Save
{
    [Serializable]
    public sealed class DemoSaveData
    {
        public string clubName;
        public int day;
        public int funds;
        public int reputation;
        public int fans;
        public int dataPoints;
        public int trainingPoints;
        public int tryoutTickets;
        public int playerFragments;
        public int friendshipPoints;
        public int trophies;
        public int matchesPlayed;
        public int bestRank;
        public int recruitCount;
        public int selectedTeamIndex;
        public int majorTournamentSeason;
        public bool majorTournamentAvailable;
        public List<string> ownedPlayerIds = new List<string>();
        public List<PlayerSaveData> playerStates = new List<PlayerSaveData>();
        public List<TeamSaveData> teamStates = new List<TeamSaveData>();
        public RankedSaveData ranked;
    }

    [Serializable]
    public sealed class PlayerSaveData
    {
        public string playerId;
        public PlayerRole assignedRole;
        public TrainingFocusType trainingFocus;
    }

    [Serializable]
    public sealed class TeamSaveData
    {
        public string teamName;
        public int actionType;
        public int completedTicks;
        public List<string> playerIds = new List<string>();
    }

    [Serializable]
    public sealed class RankedSaveData
    {
        public int score;
        public string tierName;
        public int tierProgress;
        public int totalTicks;
        public int matchesPlayed;
        public int winStreak;
        public List<RankedEventSummarySaveData> recentEvents = new List<RankedEventSummarySaveData>();
    }

    [Serializable]
    public sealed class RankedEventSummarySaveData
    {
        public string eventType;
        public string description;
        public int scoreChange;
        public int fansChange;
        public int fundsChange;
        public int heatChange;
        public string timestamp;
    }
}

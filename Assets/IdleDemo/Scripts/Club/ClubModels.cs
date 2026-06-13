using System;

namespace IdleDemo.Club
{
    [Serializable]
    public sealed class ClubState
    {
        public string clubName = "Booyah Academy";
        public int day = 1;
        public int clubLevel = 1;
        public int funds = 1200;
        public int reputation = 80;
        public int fans = 120;
        public int dataPoints = 20;
        public int trainingPoints = 40;
        public int tryoutTickets = 3;
        public int playerFragments;
        public int friendshipPoints;
        public int trophies;
        public int matchesPlayed;
        public int bestRank = 16;
        public int recruitCount;
    }
}


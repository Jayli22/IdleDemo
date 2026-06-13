using System;
using System.Collections.Generic;
using IdleDemo.Data;

namespace IdleDemo.MatchReport
{
    [Serializable]
    public sealed class MatchReportData
    {
        public string headline;
        public string summary;
        public bool isFirstMatch;
        public List<string> coreStats = new List<string>();
        public List<string> highlights = new List<string>();
        public List<string> phaseReviews = new List<string>();
        public List<string> battleInsights = new List<string>();
        public List<string> keyEvents = new List<string>();
        public List<string> fullTimeline = new List<string>();
        public List<string> playerActions = new List<string>();
        public List<string> actionPlan = new List<string>();
        public List<string> suggestions = new List<string>();
        public List<string> improvementHints = new List<string>();
        public List<WeaknessTag> previousWeaknessTags = new List<WeaknessTag>();
        public List<WeaknessTag> currentWeaknessTags = new List<WeaknessTag>();
        public List<BattlefieldFrame> battlefieldFrames = new List<BattlefieldFrame>();
        public List<CauseTagEntry> causeTags = new List<CauseTagEntry>();
        public string rankedVerificationSummary;
        public int rankedScoreChange;
        public int fansChange;
        public int fundsChange;
        public int heatChange;
    }
}

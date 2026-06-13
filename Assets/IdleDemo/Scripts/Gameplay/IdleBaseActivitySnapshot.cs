using System.Collections.Generic;

namespace IdleDemo.Gameplay
{
    public enum IdleStationType
    {
        AimTraining,
        TacticReview,
        StaminaRecovery,
        MatchPrepare,
        Rest
    }

    public sealed class IdleBaseActivitySnapshot
    {
        public string playerId;
        public string playerName;
        public IdleStationType stationType;
        public string behaviorText;
        public string detailText;
        public string reasonText;
        public string effectText;
        public readonly List<string> floatTextCandidates = new List<string>();
        public bool isRecommendedStation;
        public bool isRecommendedClick;
        public bool isFatigued;
        public bool isLowMorale;
    }

    public sealed class IdleBaseSnapshot
    {
        public readonly List<IdleBaseActivitySnapshot> stations = new List<IdleBaseActivitySnapshot>();
        public string primaryActionLabel;
        public string primaryActionTitle;
        public string reportHint;
        public bool isFirstEntry;
        public bool hasRecommendedStation;
    }
}

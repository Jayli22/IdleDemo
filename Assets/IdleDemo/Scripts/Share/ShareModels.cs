using System;
using System.Collections.Generic;

namespace IdleDemo.Share
{
    public enum ShareTriggerType
    {
        None,
        FirstBooyah,
        Booyah,
        Comeback,
        Mvp,
        SpecialLineup,
        Endgame,
        ClubProfile,
        ClubLineup,
        TrophyHonor,
        StrongestPlayer,
        TrophyWall,
        SeasonSummary,
        RecruitLuck,
        RankPromotion,
        TierBreakthrough,
        TenthAnniversaryChampion,
        FirstWin,
        TopFour
    }

    public enum ShareCardType
    {
        Champion,
        Mvp,
        Comeback,
        Lineup,
        Endgame,
        ClubProfile,
        ClubLineup,
        TrophyHonor,
        StrongestPlayer,
        TrophyWall,
        SeasonSummary,
        RecruitLuck,
        RankPromotion,
        TierBreakthrough,
        TenthAnniversaryChampion
    }

    public enum ShareAspectRatio
    {
        Vertical9x16,
        Square1x1
    }

    public enum ShareThemeType
    {
        Default,
        TenthAnniversary
    }

    [Serializable]
    public sealed class ShareTriggerData
    {
        public ShareTriggerType triggerType;
        public ShareCardType cardType;
        public int priority;
        public bool isFirstBooyah;
        public string promptTitle;
        public string promptButtonLabel;
        public string highlightPlayerName;
        public string highlightEventText;
    }

    [Serializable]
    public sealed class ShareCardData
    {
        public string cardId;
        public ShareCardType cardType;
        public ShareAspectRatio aspectRatio;
        public ShareThemeType themeType;
        public string templateId;
        public string clubName;
        public string clubRating;
        public int trophyCount;
        public string title;
        public string subtitle;
        public string lineupText;
        public string mvpName;
        public string keyEventText;
        public string resultCopy;
        public string topicTag;
        public List<string> statLines = new List<string>();
        public List<string> highlightLines = new List<string>();
        public string rankedTier;
        public int rankedScore;
        public int rankedProgress;
        public int rankedScoreChange;
    }
}

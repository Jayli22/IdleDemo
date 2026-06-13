using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace IdleDemo.Share
{
    public readonly struct ShareCardVisualStyle
    {
        public readonly string badge;
        public readonly string headline;
        public readonly string motif;
        public readonly Color background;
        public readonly Color topBand;
        public readonly Color heroPanel;
        public readonly Color accent;
        public readonly Color secondary;
        public readonly Color body;
        public readonly Color muted;

        public ShareCardVisualStyle(
            string badge,
            string headline,
            string motif,
            Color background,
            Color topBand,
            Color heroPanel,
            Color accent,
            Color secondary,
            Color body,
            Color muted)
        {
            this.badge = badge;
            this.headline = headline;
            this.motif = motif;
            this.background = background;
            this.topBand = topBand;
            this.heroPanel = heroPanel;
            this.accent = accent;
            this.secondary = secondary;
            this.body = body;
            this.muted = muted;
        }
    }

    public static class ShareCardPresenter
    {
        public static ShareCardVisualStyle GetVisualStyle(ShareCardType cardType, ShareThemeType theme)
        {
            if (theme == ShareThemeType.TenthAnniversary)
            {
                switch (cardType)
                {
                    case ShareCardType.Champion:
                        return BuildStyle("BOOYAH 10TH", "十周年冠军海报", "BOOYAH\n10", 0.20f, 0.07f, 0.06f, 0.46f, 0.14f, 0.08f, 0.36f, 0.17f, 0.09f, 1.00f, 0.77f, 0.26f, 0.28f, 0.86f, 0.70f);
                    case ShareCardType.RecruitLuck:
                        return BuildStyle("LUCKY SIGN", "明星签约庆典", "STAR\nSIGNED", 0.18f, 0.07f, 0.20f, 0.36f, 0.12f, 0.45f, 0.25f, 0.10f, 0.31f, 1.00f, 0.78f, 0.36f, 0.55f, 0.92f, 1.00f);
                    case ShareCardType.TrophyWall:
                    case ShareCardType.TrophyHonor:
                        return BuildStyle("HALL OF FAME", "冠军荣誉展柜", "TROPHY\nWALL", 0.18f, 0.10f, 0.02f, 0.40f, 0.24f, 0.06f, 0.28f, 0.17f, 0.05f, 1.00f, 0.80f, 0.30f, 0.95f, 0.95f, 0.76f);
                    default:
                        return BuildStyle("FREE FIRE 10TH", "十周年俱乐部纪念卡", "FFCM\n10", 0.08f, 0.12f, 0.20f, 0.15f, 0.28f, 0.50f, 0.10f, 0.18f, 0.32f, 1.00f, 0.78f, 0.36f, 0.70f, 0.90f, 1.00f);
                }
            }

            switch (cardType)
            {
                case ShareCardType.Champion:
                    return BuildStyle("BOOYAH CHAMPION", "冠军俱乐部封面", "BOOYAH\nWIN", 0.16f, 0.10f, 0.03f, 0.38f, 0.24f, 0.05f, 0.26f, 0.17f, 0.05f, 1.00f, 0.76f, 0.24f, 0.95f, 0.92f, 0.76f);
                case ShareCardType.Mvp:
                    return BuildStyle("MVP SPOTLIGHT", "王牌选手聚光灯", "MVP\nFOCUS", 0.05f, 0.11f, 0.18f, 0.07f, 0.26f, 0.42f, 0.06f, 0.18f, 0.30f, 0.38f, 0.84f, 1.00f, 0.90f, 0.96f, 1.00f);
                case ShareCardType.Comeback:
                    return BuildStyle("COMEBACK", "逆风翻盘战报", "CLUTCH\nRUN", 0.16f, 0.06f, 0.11f, 0.34f, 0.10f, 0.24f, 0.25f, 0.08f, 0.18f, 1.00f, 0.46f, 0.68f, 1.00f, 0.86f, 0.92f);
                case ShareCardType.Lineup:
                case ShareCardType.ClubLineup:
                    return BuildStyle("LINEUP DROP", "主力阵容发布", "SQUAD\n4", 0.05f, 0.15f, 0.13f, 0.07f, 0.34f, 0.29f, 0.06f, 0.24f, 0.21f, 0.34f, 0.95f, 0.72f, 0.92f, 1.00f, 0.92f);
                case ShareCardType.Endgame:
                    return BuildStyle("FINAL CIRCLE", "决赛圈高光卡", "ZONE\nHOLD", 0.10f, 0.08f, 0.18f, 0.20f, 0.14f, 0.38f, 0.15f, 0.10f, 0.28f, 0.68f, 0.74f, 1.00f, 0.92f, 0.90f, 1.00f);
                case ShareCardType.ClubProfile:
                    return BuildStyle("CLUB ID", "经营仪表盘名片", "CLUB\nCARD", 0.08f, 0.13f, 0.18f, 0.16f, 0.28f, 0.34f, 0.11f, 0.20f, 0.26f, 0.52f, 0.88f, 1.00f, 0.91f, 0.96f, 1.00f);
                case ShareCardType.TrophyHonor:
                case ShareCardType.TrophyWall:
                    return BuildStyle("TROPHY WALL", "荣誉墙陈列卡", "HALL\nOF FAME", 0.17f, 0.12f, 0.03f, 0.35f, 0.25f, 0.07f, 0.24f, 0.18f, 0.05f, 1.00f, 0.82f, 0.28f, 0.96f, 0.93f, 0.78f);
                case ShareCardType.StrongestPlayer:
                    return BuildStyle("ACE PLAYER", "最强选手档案", "ACE\nPOWER", 0.11f, 0.07f, 0.19f, 0.27f, 0.13f, 0.43f, 0.20f, 0.10f, 0.32f, 0.83f, 0.56f, 1.00f, 0.96f, 0.90f, 1.00f);
                case ShareCardType.SeasonSummary:
                    return BuildStyle("SEASON RECAP", "赛季经营总结", "SEASON\nSCORE", 0.06f, 0.14f, 0.12f, 0.10f, 0.29f, 0.23f, 0.08f, 0.21f, 0.18f, 0.60f, 0.94f, 0.68f, 0.92f, 1.00f, 0.90f);
                case ShareCardType.RecruitLuck:
                    return BuildStyle("LUCKY RECRUIT", "招募欧皇结果", "STAR\nPULL", 0.17f, 0.07f, 0.17f, 0.38f, 0.13f, 0.38f, 0.25f, 0.09f, 0.29f, 1.00f, 0.63f, 0.86f, 1.00f, 0.94f, 0.74f);
                default:
                    return BuildStyle("CLUB HIGHLIGHT", "俱乐部高光战报", "FFCM\nHERO", 0.08f, 0.12f, 0.16f, 0.14f, 0.24f, 0.34f, 0.10f, 0.18f, 0.26f, 0.70f, 0.90f, 1.00f, 0.92f, 0.96f, 1.00f);
            }
        }

        public static string BuildPrimaryMetric(ShareCardData card)
        {
            if (card == null)
            {
                return "数据\n暂无";
            }

            switch (card.cardType)
            {
                case ShareCardType.Champion:
                    return "战绩\nBOOYAH";
                case ShareCardType.Mvp:
                case ShareCardType.StrongestPlayer:
                    return "核心\n" + ShortenText(card.mvpName, 12);
                case ShareCardType.Comeback:
                    return "剧情\n翻盘";
                case ShareCardType.Lineup:
                case ShareCardType.ClubLineup:
                    return "阵容\n4人队";
                case ShareCardType.TrophyHonor:
                case ShareCardType.TrophyWall:
                    return "奖杯\n" + card.trophyCount;
                case ShareCardType.SeasonSummary:
                    return "赛季\n总结";
                case ShareCardType.RecruitLuck:
                    return "签约\n" + ShortenText(card.mvpName, 12);
                case ShareCardType.ClubProfile:
                    return "俱乐部\n评级 " + card.clubRating;
                default:
                    return "高光\n战报";
            }
        }

        public static string BuildStatLine(ShareCardData card, int index)
        {
            if (card == null || card.statLines == null || index < 0 || index >= card.statLines.Count)
            {
                return "数据\n暂无";
            }

            return CompactMetric(card.statLines[index]);
        }

        public static string FirstHighlight(ShareCardData card)
        {
            if (card != null && card.highlightLines != null && card.highlightLines.Count > 0)
            {
                return card.highlightLines[0];
            }

            return card == null ? "暂无高光" : card.keyEventText;
        }

        public static string BuildContextLine(ShareCardData card)
        {
            if (card == null)
            {
                return string.Empty;
            }

            switch (card.cardType)
            {
                case ShareCardType.ClubProfile:
                    return "经营档案以俱乐部资产、粉丝和最强选手为重点。";
                case ShareCardType.ClubLineup:
                case ShareCardType.Lineup:
                    return "阵容：" + ShortenText(card.lineupText, 52);
                case ShareCardType.StrongestPlayer:
                    return "个人战力卡突出选手定位、品质和王牌特质。";
                case ShareCardType.TrophyWall:
                case ShareCardType.TrophyHonor:
                    return "荣誉墙强调奖杯、历史排名和代表战报。";
                case ShareCardType.SeasonSummary:
                    return "赛季卡把大型比赛、声望和粉丝增长收束到一张图。";
                case ShareCardType.RecruitLuck:
                    return "招募结果卡只在签到明星或超级巨星时主动弹出。";
                default:
                    return "战报卡把比赛结果、关键事件和俱乐部荣誉合在一起。";
            }
        }

        public static string BuildHighlightTitle(ShareCardType cardType)
        {
            switch (cardType)
            {
                case ShareCardType.ClubProfile:
                    return "运营亮点";
                case ShareCardType.ClubLineup:
                case ShareCardType.Lineup:
                    return "阵容看点";
                case ShareCardType.TrophyHonor:
                case ShareCardType.TrophyWall:
                    return "荣誉记录";
                case ShareCardType.SeasonSummary:
                    return "赛季记忆";
                case ShareCardType.RecruitLuck:
                    return "欧皇瞬间";
                case ShareCardType.StrongestPlayer:
                    return "选手标签";
                default:
                    return "本局高光";
            }
        }

        public static string BuildCompactListText(List<string> items, int maxLines)
        {
            if (items == null || items.Count == 0)
            {
                return "- 暂无";
            }

            var sb = new StringBuilder();
            for (var i = 0; i < items.Count && i < maxLines; i++)
            {
                sb.AppendLine("- " + ShortenText(items[i], 34));
            }

            return sb.ToString();
        }

        public static string ShortenText(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value) || value.Length <= maxLength)
            {
                return string.IsNullOrEmpty(value) ? "暂无" : value;
            }

            return value.Substring(0, Mathf.Max(1, maxLength - 1)) + "...";
        }

        public static string DescribeAspect(ShareAspectRatio aspect)
        {
            return aspect == ShareAspectRatio.Vertical9x16 ? "9:16 竖版" : "1:1 方图";
        }

        public static string DescribeTheme(ShareThemeType theme)
        {
            return theme == ShareThemeType.TenthAnniversary ? "十周年主题" : "普通主题";
        }

        public static string DescribeCardType(ShareCardType cardType)
        {
            switch (cardType)
            {
                case ShareCardType.Champion:
                    return "Booyah 俱乐部冠军卡";
                case ShareCardType.Comeback:
                    return "俱乐部翻盘战报卡";
                case ShareCardType.Lineup:
                    return "俱乐部特殊阵容卡";
                case ShareCardType.Endgame:
                    return "俱乐部决赛圈高光卡";
                case ShareCardType.ClubProfile:
                    return "俱乐部名片";
                case ShareCardType.ClubLineup:
                    return "当前阵容卡";
                case ShareCardType.TrophyHonor:
                    return "奖杯荣誉卡";
                case ShareCardType.StrongestPlayer:
                    return "最强选手卡";
                case ShareCardType.TrophyWall:
                    return "奖杯墙";
                case ShareCardType.SeasonSummary:
                    return "赛季总结卡";
                case ShareCardType.RecruitLuck:
                    return "招募欧皇卡";
                default:
                    return "俱乐部 MVP 高光卡";
            }
        }

        private static string CompactMetric(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return "数据\n暂无";
            }

            var split = value.IndexOf(' ');
            if (split <= 0 || split >= value.Length - 1)
            {
                return ShortenText(value, 18);
            }

            return value.Substring(0, split) + "\n" + ShortenText(value.Substring(split + 1), 16);
        }

        private static ShareCardVisualStyle BuildStyle(
            string badge,
            string headline,
            string motif,
            float br,
            float bg,
            float bb,
            float tr,
            float tg,
            float tb,
            float hr,
            float hg,
            float hb,
            float ar,
            float ag,
            float ab,
            float sr,
            float sg,
            float sb)
        {
            return new ShareCardVisualStyle(
                badge,
                headline,
                motif,
                new Color(br, bg, bb, 1f),
                new Color(tr, tg, tb, 1f),
                new Color(hr, hg, hb, 1f),
                new Color(ar, ag, ab, 1f),
                new Color(sr, sg, sb, 1f),
                new Color(0.92f, 0.96f, 0.98f, 1f),
                new Color(0.78f, 0.86f, 0.90f, 1f));
        }
    }
}

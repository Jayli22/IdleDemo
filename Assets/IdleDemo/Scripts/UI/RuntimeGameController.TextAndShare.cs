using System.Collections.Generic;
using System.Text;
using IdleDemo.Data;
using IdleDemo.Share;
using UnityEngine;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        private static string GetRarityLabel(PlayerRarity rarity)
        {
            switch (rarity)
            {
                case PlayerRarity.SuperStar:
                    return "[超级巨星]";
                case PlayerRarity.Star:
                    return "[明星]";
                case PlayerRarity.Elite:
                    return "[精英]";
                case PlayerRarity.Rare:
                    return "[稀有]";
                default:
                    return "[普通]";
            }
        }

        private static bool IsShareWorthyRecruit(PlayerData player)
        {
            return player != null
                   && (player.rarity == PlayerRarity.Star || player.rarity == PlayerRarity.SuperStar);
        }

        private static string GetRarityRichLabel(PlayerRarity rarity)
        {
            return "<color=#" + GetRarityColorHex(rarity) + ">" + GetRarityLabel(rarity) + "</color>";
        }

        private static string GetRarityColorHex(PlayerRarity rarity)
        {
            switch (rarity)
            {
                case PlayerRarity.SuperStar:
                    return "FF3B30";
                case PlayerRarity.Star:
                    return "FFD34D";
                case PlayerRarity.Elite:
                    return "B45CFF";
                case PlayerRarity.Rare:
                    return "4DA3FF";
                default:
                    return "FFFFFF";
            }
        }

        private static Color GetRarityUiColor(PlayerRarity rarity)
        {
            switch (rarity)
            {
                case PlayerRarity.SuperStar:
                    return new Color(0.86f, 0.12f, 0.13f, 1f);
                case PlayerRarity.Star:
                    return new Color(0.94f, 0.70f, 0.20f, 1f);
                case PlayerRarity.Elite:
                    return new Color(0.55f, 0.25f, 0.84f, 1f);
                case PlayerRarity.Rare:
                    return new Color(0.22f, 0.48f, 0.86f, 1f);
                default:
                    return new Color(0.52f, 0.56f, 0.60f, 1f);
            }
        }

        private static string DescribePlayer(PlayerData player)
        {
            var activeRole = PlayerAttributeUtility.GetActiveRole(player);
            return player.displayName + " " + GetRarityRichLabel(player.rarity) + " / 当前" + DescribeRole(activeRole) + " / 推荐" + DescribeRole(player.preferredRole)
                   + "\n学习 " + player.learningAbility
                   + "  特质 " + DescribePlayerTrait(player)
                   + "  训练方向 " + DescribeFocus(player.trainingFocus)
                   + "  枪法 " + player.growth.shooting
                   + "  BR " + player.growth.brMastery
                   + "  地图 " + player.growth.mapMastery
                   + "  经验 " + player.growth.matchExperience
                   + "\n意识 " + player.natural.awareness
                   + "  反应 " + player.natural.reaction
                   + "  沟通 " + player.natural.communication
                   + "  抗压 " + player.natural.pressureResistance
                   + "\n状态 " + DescribePlayerCondition(player)
                   + "  士气 " + player.state.morale
                   + "  体能 " + player.state.currentStamina
                   + "  默契 " + player.growth.teamChemistry
                   + "\n定位适应度 " + DescribeAptitudes(player);
        }

        private static string DescribeAptitudes(PlayerData player)
        {
            return "突击" + PlayerAttributeUtility.GetRoleAptitude(player, PlayerRole.Assault)
                   + " / 狙击" + PlayerAttributeUtility.GetRoleAptitude(player, PlayerRole.Sniper)
                   + " / 指挥" + PlayerAttributeUtility.GetRoleAptitude(player, PlayerRole.Commander)
                   + " / 支援" + PlayerAttributeUtility.GetRoleAptitude(player, PlayerRole.Support);
        }

        private static string DescribePlayerTrait(PlayerData player)
        {
            return string.IsNullOrEmpty(player.styleTag) ? "待观察" : player.styleTag;
        }

        private static string DescribePlayerCondition(PlayerData player)
        {
            if (player.state.currentStamina <= 35)
            {
                return "疲劳";
            }

            if (player.state.morale >= 82)
            {
                return "火热";
            }

            if (player.state.mindset <= 38)
            {
                return "波动";
            }

            if (player.state.currentStamina >= 80 && player.state.morale >= 70)
            {
                return "饱满";
            }

            return "平稳";
        }

        private static string DescribeRole(PlayerRole role)
        {
            switch (role)
            {
                case PlayerRole.Assault:
                    return "突击";
                case PlayerRole.Sniper:
                    return "狙击";
                case PlayerRole.Commander:
                    return "指挥";
                case PlayerRole.Support:
                    return "支援";
                default:
                    return role.ToString();
            }
        }

        private static string DescribeFocus(TrainingFocusType focus)
        {
            switch (focus)
            {
                case TrainingFocusType.Shooting:
                    return "枪法";
                case TrainingFocusType.Weapon:
                    return "武器";
                case TrainingFocusType.Role:
                    return "定位";
                case TrainingFocusType.Map:
                    return "地图";
                case TrainingFocusType.Tactic:
                    return "战术";
                case TrainingFocusType.Teamwork:
                    return "默契";
                case TrainingFocusType.Stamina:
                    return "体能";
                case TrainingFocusType.Mental:
                    return "心态";
                case TrainingFocusType.Review:
                    return "复盘";
                default:
                    return focus.ToString();
            }
        }

        private static string DescribeTactic(TacticType tactic)
        {
            switch (tactic)
            {
                case TacticType.Aggressive:
                    return "激进进攻";
                case TacticType.Stable:
                    return "稳健运营";
                case TacticType.Balanced:
                    return "均衡推进";
                default:
                    return tactic.ToString();
            }
        }

        private static string DescribeLoot(LootPreferenceType preference)
        {
            switch (preference)
            {
                case LootPreferenceType.CloseRange:
                    return "近战武器";
                case LootPreferenceType.Rifle:
                    return "稳定步枪";
                case LootPreferenceType.LongRange:
                    return "远程武器";
                case LootPreferenceType.Balanced:
                    return "均衡装备";
                default:
                    return preference.ToString();
            }
        }

        private static string DescribeOpponentStyle(OpponentStyleType style)
        {
            switch (style)
            {
                case OpponentStyleType.AggressiveRush:
                    return "激进冲脸队";
                case OpponentStyleType.ZoneControl:
                    return "运营控圈队";
                case OpponentStyleType.SniperNest:
                    return "远点狙击队";
                case OpponentStyleType.VeteranBalanced:
                    return "老牌均衡队";
                default:
                    return style.ToString();
            }
        }

        private static string DescribeMidMatchDecision(MidMatchDecisionType decision)
        {
            switch (decision)
            {
                case MidMatchDecisionType.ChaseAirdrop:
                    return "追空投";
                case MidMatchDecisionType.HoldEdge:
                    return "稳圈边";
                case MidMatchDecisionType.HuntSolo:
                    return "抓独狼";
                case MidMatchDecisionType.ProtectPlacement:
                    return "保排名";
                default:
                    return decision.ToString();
            }
        }

        private string BuildReportText()
        {
            if (lastReport == null)
            {
                return "暂无战报。";
            }

            var sb = new StringBuilder();
            sb.AppendLine(lastReport.headline);
            sb.AppendLine(lastReport.summary);
            sb.AppendLine();
            sb.AppendLine("核心数据：");
            foreach (var item in lastReport.coreStats)
            {
                sb.AppendLine("- " + item);
            }

            sb.AppendLine();
            sb.AppendLine("本局记忆点：");
            foreach (var item in lastReport.highlights)
            {
                sb.AppendLine("- " + item);
            }

            sb.AppendLine();
            sb.AppendLine("阶段复盘：");
            foreach (var item in lastReport.phaseReviews)
            {
                sb.AppendLine("- " + item);
            }

            sb.AppendLine();
            sb.AppendLine("战场洞察：");
            foreach (var item in lastReport.battleInsights)
            {
                sb.AppendLine("- " + item);
            }

            sb.AppendLine();
            sb.AppendLine("整场对局：");
            foreach (var item in lastReport.fullTimeline)
            {
                sb.AppendLine("- " + item);
            }

            sb.AppendLine();
            sb.AppendLine("全员行动：");
            foreach (var item in lastReport.playerActions)
            {
                sb.AppendLine("- " + item);
            }

            sb.AppendLine();
            sb.AppendLine("关键事件：");
            foreach (var item in lastReport.keyEvents)
            {
                sb.AppendLine("- " + item);
            }

            sb.AppendLine();
            sb.AppendLine("改进建议：");
            foreach (var item in lastReport.suggestions)
            {
                sb.AppendLine("- " + item);
            }

            return sb.ToString();
        }

        private string BuildReportHighlightsText()
        {
            if (lastReport == null || lastReport.highlights.Count == 0)
            {
                return string.Empty;
            }

            var sb = new StringBuilder();
            foreach (var item in lastReport.highlights)
            {
                sb.AppendLine("- " + item);
            }

            return sb.ToString();
        }

        private static ShareCardVisualStyle BuildShareCardVisualStyle(ShareCardType cardType, ShareThemeType theme)
        {
            return ShareCardPresenter.GetVisualStyle(cardType, theme);
        }

        private static string BuildPrimaryShareMetric(ShareCardData card)
        {
            return ShareCardPresenter.BuildPrimaryMetric(card);
        }

        private string BuildShareStatLine(int index)
        {
            return ShareCardPresenter.BuildStatLine(currentShareCard, index);
        }

        private string FirstShareHighlight()
        {
            return ShareCardPresenter.FirstHighlight(currentShareCard);
        }

        private static string BuildShareContextLine(ShareCardData card)
        {
            return ShareCardPresenter.BuildContextLine(card);
        }

        private static string BuildHighlightTitle(ShareCardType cardType)
        {
            return ShareCardPresenter.BuildHighlightTitle(cardType);
        }

        private static string BuildCompactListText(List<string> items, int maxLines)
        {
            return ShareCardPresenter.BuildCompactListText(items, maxLines);
        }

        private static string ShortenShareText(string value, int maxLength)
        {
            return ShareCardPresenter.ShortenText(value, maxLength);
        }

        private static string DescribeShareAspect(ShareAspectRatio aspect)
        {
            return ShareCardPresenter.DescribeAspect(aspect);
        }

        private static string DescribeShareTheme(ShareThemeType theme)
        {
            return ShareCardPresenter.DescribeTheme(theme);
        }

        private static string DescribeShareCardType(ShareCardType cardType)
        {
            return ShareCardPresenter.DescribeCardType(cardType);
        }

        private static string BuildListText(List<string> items)
        {
            if (items == null || items.Count == 0)
            {
                return "- 暂无";
            }

            var sb = new StringBuilder();
            foreach (var item in items)
            {
                sb.AppendLine("- " + item);
            }

            return sb.ToString();
        }
    }
}

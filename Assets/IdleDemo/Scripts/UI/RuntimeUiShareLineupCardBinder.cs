using IdleDemo.Share;
using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    internal sealed class RuntimeUiShareLineupCardBinder
    {
        private readonly ShareCardData card;
        private readonly Font font;

        public RuntimeUiShareLineupCardBinder(ShareCardData card, Font font)
        {
            this.card = card;
            this.font = font;
        }

        public void Bind(RuntimeUiShareLineupCardPrefab prefab)
        {
            SetText(prefab.badgeText, "LINEUP DROP");
            SetText(prefab.topicText, card.topicTag);
            SetText(prefab.kickerText, "Design Direction");
            SetText(prefab.titleText, "主力阵容\n发布");
            SetText(prefab.subtitleText, "四个槽位是主体，不再只是一行名单。");
            SetText(prefab.footerText, "姓名和定位用独立小承托，避免压在人物剪影上。");
            BindSlots(prefab);
            BindMetrics(prefab);
        }

        private void BindSlots(RuntimeUiShareLineupCardPrefab prefab)
        {
            var slots = SplitLineup(card.lineupText);
            for (var i = 0; i < 4; i++)
            {
                SplitLineupSlot(slots[i], out var playerName, out var roleText);
                SetText(prefab.slotNameTexts[i], ShareCardPresenter.ShortenText(playerName, 10));
                SetText(prefab.slotRoleTexts[i], ShareCardPresenter.ShortenText(roleText, 12));
            }
        }

        private void BindMetrics(RuntimeUiShareLineupCardPrefab prefab)
        {
            var metrics = new[]
            {
                "4/4\n满编",
                "64\n默契",
                card.clubRating + "\n阵容"
            };

            for (var i = 0; i < metrics.Length; i++)
            {
                SplitMetric(metrics[i], out var value, out var label);
                SetText(prefab.metricValueTexts[i], value);
                SetText(prefab.metricLabelTexts[i], label);
            }
        }

        private void SetText(Text label, string value)
        {
            if (label == null)
            {
                return;
            }

            label.font = font;
            label.text = value;
        }

        private static void SplitMetric(string metric, out string value, out string label)
        {
            value = string.IsNullOrEmpty(metric) ? "数据" : metric;
            label = string.Empty;
            var split = value.IndexOf('\n');
            if (split >= 0)
            {
                label = value.Substring(split + 1);
                value = value.Substring(0, split);
            }
        }

        private static string[] SplitLineup(string lineup)
        {
            var result = new string[4];
            var pieces = string.IsNullOrEmpty(lineup)
                ? new string[0]
                : lineup.IndexOf('|') >= 0
                    ? lineup.Split('|')
                    : lineup.Split(new[] { " / " }, System.StringSplitOptions.RemoveEmptyEntries);
            for (var i = 0; i < result.Length; i++)
            {
                result[i] = i < pieces.Length && !string.IsNullOrWhiteSpace(pieces[i])
                    ? pieces[i].Trim()
                    : "Slot " + (i + 1);
            }

            return result;
        }

        private static void SplitLineupSlot(string slot, out string playerName, out string roleText)
        {
            playerName = string.IsNullOrEmpty(slot) ? "Slot" : slot;
            roleText = "定位";
            var openIndex = playerName.IndexOf('(');
            var closeIndex = playerName.LastIndexOf(')');
            if (openIndex > 0 && closeIndex > openIndex)
            {
                roleText = playerName.Substring(openIndex + 1, closeIndex - openIndex - 1).Trim();
                playerName = playerName.Substring(0, openIndex).Trim();
                return;
            }

            var slashIndex = playerName.IndexOf('/');
            if (slashIndex < 0)
            {
                return;
            }

            roleText = playerName.Substring(slashIndex + 1).Trim();
            playerName = playerName.Substring(0, slashIndex).Trim();
        }
    }
}

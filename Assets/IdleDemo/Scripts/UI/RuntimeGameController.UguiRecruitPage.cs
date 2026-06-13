using IdleDemo.Recruitment;
using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        private void AddUguiRecruitPanel()
        {
            var page = AddUguiPageLayout(Page.Recruit, ArtBackgroundKey.ClubLobby, "SCOUT", "试训招募", "刷新候选、深度试训、签约补强，让阵容短板变成下一场优势。", "候选基础信息先展示，完整特质需要深度试训。");
            ConfigureUguiPageSections(page, "招募资源", "试训券 / 资金 / 数据点", "候选名单", "刷新后保留候选动态卡");

            var resourcePanel = AddUguiRecruitResourcePanelPrefab(page.primaryRoot, "试训券 " + club.tryoutTickets + " / 资金 " + club.funds + " / 数据点 " + club.dataPoints + " / 档位 " + recruitmentService.DescribeReputationTier(club.reputation));
            AddUguiButtonRow(resourcePanel.actionRoot, new ButtonSpec("刷新3名候选", RefreshRecruitOffers));

            if (currentRecruitOffers == null || currentRecruitOffers.Count == 0)
            {
                AddUguiText(page.secondaryRoot, "当前没有候选。点击“刷新3名候选”开始试训。", 16, RuntimeUiTheme.TextSecondary);
                return;
            }

            var candidateRow = AddUguiActionRow(page.secondaryRoot, "RecruitCandidateRow", RuntimeUiTheme.RecruitCardHeight + 8f, 8f).rectTransform;
            for (var i = 0; i < currentRecruitOffers.Count; i++)
            {
                var index = i;
                var offer = currentRecruitOffers[i];
                AddUguiRecruitCandidatePrefab(candidateRow, offer, index);
            }

        }
    }
}

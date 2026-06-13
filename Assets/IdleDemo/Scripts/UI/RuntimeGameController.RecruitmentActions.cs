namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        private void RefreshRecruitOffers()
        {
            var offers = recruitmentService.RefreshOffers(club, players);
            if (offers.Count == 0)
            {
                AddLog("试训券不足。完成赛事可获得 Demo 试训券。");
            }
            else
            {
                currentRecruitOffers = offers;
                AddLog("刷新出 3 名试训候选，可查看属性后选择签约。");
            }
            currentPage = Page.Recruit;
        }

        private void SignRecruitOffer(int index)
        {
            if (index < 0 || index >= currentRecruitOffers.Count)
            {
                AddLog("候选不存在，请先刷新试训名单。");
                return;
            }
            var offer = currentRecruitOffers[index];
            var result = recruitmentService.TrySignOffer(club, players, offer);
            if (result.player != null)
            {
                lastRecruitedPlayer = result.player;
                lastRecruitSignCost = offer.signCost;
            }
            AddLog(result.message);
            currentPage = Page.Recruit;
            if (IsShareWorthyRecruit(result.player))
            {
                ShareRecruitLuck();
            }
        }

        private void DeepScoutRecruitOffer(int index)
        {
            if (index < 0 || index >= currentRecruitOffers.Count)
            {
                AddLog("候选不存在，请先刷新试训名单。");
                return;
            }
            if (!clubProgressionService.TrySpendDataPoints(club, 3))
            {
                AddLog("深度试训失败：数据点不足，需要 3 点。");
                return;
            }
            var offer = currentRecruitOffers[index];
            if (offer.detailedScouted)
            {
                AddLog("该候选已经完成深度试训。");
                return;
            }
            offer.detailedScouted = true;
            AddLog("深度试训完成：" + offer.candidate.displayName + " 的特质和隐藏适应度已揭示。");
            currentPage = Page.Recruit;
        }
    }
}

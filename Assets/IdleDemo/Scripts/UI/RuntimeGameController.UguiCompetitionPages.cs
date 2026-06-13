using IdleDemo.Data;
using IdleDemo.Share;
using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        private void AddUguiMatchConfig()
        {
            if (reportModeOpen && lastReport != null)
            {
                AddUguiReportSurface();
                return;
            }

            var page = AddUguiPageLayout(
                Page.Match,
                ArtBackgroundKey.MatchStage,
                "TOURNAMENT / BERMUDA",
                "大型比赛配置",
                "选择参赛队伍、战术方案和赛中决策。战场会按同一份对局回放生成回放和战报。",
                majorTournamentGenerationActive ? "战斗生成中：对局回放模拟在后台计算，完成后自动打开战报。" : majorTournamentAvailable ? "当前可参赛：确认 4 人阵容后开赛。" : "大赛冷却中：" + GetMajorTournamentRemainingSeconds().ToString("0") + " 秒。");
            ConfigureUguiPageSections(page, "赛前作战台", "对手情报 / 战术方案 / 定位槽", "参赛队伍", "选择队伍后确认参赛");

            var configRow = AddUguiActionRow(page.primaryRoot, "MatchPlanRow", RuntimeUiTheme.MatchConfigPanelHeight, 8f).rectTransform;

            var intelPanel = AddUguiMatchConfigPanel(configRow, "对手情报", RuntimeUiTheme.TonePanel(4), RuntimeUiTheme.MatchConfigPanelHeight);
            var contentBeat = seasonContentService.BuildBeat(club, majorTournamentSeason, lastReport != null);
            AddUguiText(intelPanel.contentRoot, "S" + majorTournamentSeason + " / 16队 / " + DescribeOpponentStyle(selectedOpponentStyle), 16, VisualGold, FontStyle.Bold);
            AddUguiText(intelPanel.contentRoot, ShortenVisualText(contentBeat.opponentBrief, 50), 13, RuntimeUiTheme.TextSecondary);
            AddUguiText(intelPanel.contentRoot, ShortenVisualText(contentBeat.BuildRecommendedSetupLine(), 42), 13, VisualMuted);

            var tacticPanel = AddUguiMatchConfigPanel(configRow, "战术方案", VisualPanelStrong, RuntimeUiTheme.MatchConfigPanelHeight);
            AddUguiIconTile(tacticPanel.contentRoot, ArtIconKey.TacticReview, DescribeTactic(selectedTactic), DescribeLoot(selectedLoot) + " / " + DescribeMidMatchDecision(selectedMidMatchDecision), RuntimeUiTheme.TonePanel(2));
            AddUguiButtonRow(tacticPanel.actionRoot,
                new ButtonSpec("激进+近战", delegate { selectedTactic = TacticType.Aggressive; selectedLoot = LootPreferenceType.CloseRange; AddLog("大型比赛配置：激进进攻 + 近战武器。"); }),
                new ButtonSpec("稳健+远程", delegate { selectedTactic = TacticType.Stable; selectedLoot = LootPreferenceType.LongRange; AddLog("大型比赛配置：稳健运营 + 远程武器。"); }),
                new ButtonSpec("均衡", delegate { selectedTactic = TacticType.Balanced; selectedLoot = LootPreferenceType.Balanced; AddLog("大型比赛配置：均衡推进 + 均衡装备。"); }));
            AddUguiButtonRow(tacticPanel.actionRoot,
                new ButtonSpec("追空投", delegate { selectedMidMatchDecision = MidMatchDecisionType.ChaseAirdrop; AddLog("赛中决策改为：追空投，资源上限更高但交火风险增加。"); }),
                new ButtonSpec("稳圈边", delegate { selectedMidMatchDecision = MidMatchDecisionType.HoldEdge; AddLog("赛中决策改为：稳圈边，提升转移和决赛圈容错。"); }),
                new ButtonSpec("抓独狼", delegate { selectedMidMatchDecision = MidMatchDecisionType.HuntSolo; AddLog("赛中决策改为：抓独狼，争取击倒节奏。"); }),
                new ButtonSpec("保排名", delegate { selectedMidMatchDecision = MidMatchDecisionType.ProtectPlacement; AddLog("赛中决策改为：保排名，牺牲资源换稳定名次。"); }));

            var teamPanel = AddUguiMatchConfigPanel(page.secondaryRoot, "选择参赛队伍", VisualPanel, 236f);
            for (var i = 0; i < teams.Count; i++)
            {
                var index = i;
                var team = teams[i];
                AddUguiButtonRow(teamPanel.actionRoot, new ButtonSpec((index == selectedTeamIndex ? "当前 " : "选择 ") + team.teamName + " / " + GetTeamPlayers(team).Count + "/" + TeamSize, delegate
                {
                    selectedTeamIndex = index;
                    ResetSelectedTeamRolesToRecommended();
                    AddLog("大型比赛参赛队伍改为 " + team.teamName + "，队员定位已恢复为推荐定位。");
                }));
            }

            var selectedTeam = GetSelectedTeam();
            if (selectedTeam != null)
            {
                var rolePanel = AddUguiMatchLineupPanelPrefab(page.primaryRoot, selectedTeam);
                var slotRow = rolePanel.slotRoot;
                foreach (var player in GetTeamPlayers(selectedTeam))
                {
                    AddUguiRoleSlot(slotRow, player);
                }
                AddUguiButtonRow(rolePanel.actionRoot,
                    new ButtonSpec("恢复推荐定位", delegate { ResetSelectedTeamRolesToRecommended(); AddLog(selectedTeam.teamName + " 的参赛定位已恢复为各选手推荐定位。"); }),
                    new ButtonSpec(majorTournamentGenerationActive ? "生成中..." : "确认参赛", PlayMatch));
            }

            AddUguiIconTile(page.secondaryRoot, ArtIconKey.Airdrop, "当前状态", majorTournamentGenerationActive ? "战斗生成中 / 界面保持响应" : majorTournamentAvailable ? "大赛开放中 / 可确认参赛" : "大赛冷却 " + GetMajorTournamentRemainingSeconds().ToString("0") + " 秒", RuntimeUiTheme.TonePanel(2));
            if (lastReport != null)
            {
                AddUguiIconTile(page.secondaryRoot, ArtIconKey.ReplayReview, "最近战报", lastReport.headline, RuntimeUiTheme.TonePanel(0));
                AddUguiButtonRow(page.secondaryRoot, new ButtonSpec("查看战报", OpenLatestReport));
            }
        }

        private void AddUguiReportSurface()
        {
            var page = AddUguiPageLayout(
                Page.Match,
                ArtBackgroundKey.ReportVictory,
                "REPORT",
                "赛后战报",
                lastReport.headline,
                "看结论、战场和下一步调整，不把赛前配置混在同屏。");
            ConfigureUguiPageSections(page, "赛后复盘", "结论 / 战场 / 调整建议", "下一步", "分享或回到赛前配置");

            AddUguiReportPanels(page.primaryRoot);
            AddUguiIconTile(page.secondaryRoot, ArtIconKey.ReplayReview, "战报结论", FirstUsefulLine(BuildReportHighlightsText()), RuntimeUiTheme.TonePanel(0));
            AddUguiButtonRow(page.secondaryRoot,
                new ButtonSpec("分享战报", ShareReport),
                new ButtonSpec("赛前配置", OpenMajorTournamentConfig));
        }

        private void AddUguiReportPanels(RectTransform parent = null)
        {
            var reportPrefab = AddUguiReportPanelPrefab(parent == null ? uguiContentRoot : parent, "赛后高光复盘", 142f);
            var reportPanel = reportPrefab.contentRoot;
            if (lastReport == null)
            {
                AddUguiText(reportPanel, "暂无战报。完成一场大型比赛后，这里会显示高光复盘和分享入口。", 17, RuntimeUiTheme.TextSecondary);
                return;
            }

            AddUguiText(reportPanel, lastReport.headline, 28, VisualGold, FontStyle.Bold);
            AddUguiText(reportPanel, ShortenVisualText(lastReport.summary, 72), 17, RuntimeUiTheme.TextSecondary, FontStyle.Bold);

            if (lastReport.isFirstMatch)
            {
                AddUguiText(reportPanel, "首场新秀赛完成！以下是你的比赛结果：", 15, RuntimeUiTheme.TextSecondary);
                AddUguiListPanel(reportPanel, "核心数据", lastReport.coreStats, RuntimeUiTheme.TonePanel(0), 2);
                if (lastReport.suggestions.Count > 0)
                {
                    AddUguiText(reportPanel, "下一步建议：" + lastReport.suggestions[0], 14, RuntimeUiTheme.AccentGreen, FontStyle.Bold);
                }

                AddUguiButtonRow(reportPanel,
                    new ButtonSpec("返回基地", delegate { reportModeOpen = false; currentPage = Page.Home; MarkUguiDirty(); }),
                    new ButtonSpec("查看完整战报", delegate { lastReport.isFirstMatch = false; MarkUguiDirty(); }));
                return;
            }

            AddUguiButtonRow(reportPrefab.tabRoot,
                new ButtonSpec(selectedReportTab == ReportTab.Overview ? "总览*" : "总览", delegate { selectedReportTab = ReportTab.Overview; }),
                new ButtonSpec(selectedReportTab == ReportTab.Battlefield ? "战场*" : "战场", delegate { selectedReportTab = ReportTab.Battlefield; }),
                new ButtonSpec(selectedReportTab == ReportTab.Realtime ? "对局回放*" : "对局回放", delegate { selectedReportTab = ReportTab.Realtime; }),
                new ButtonSpec(selectedReportTab == ReportTab.Review ? "复盘*" : "复盘", delegate { selectedReportTab = ReportTab.Review; }));

            switch (selectedReportTab)
            {
                case ReportTab.Battlefield:
                    AddUguiBattlefieldPanel(reportPanel);
                    break;
                case ReportTab.Realtime:
                    AddUguiRealtimeBattlePanel(reportPanel);
                    break;
                case ReportTab.Timeline:
                    AddUguiListPanel(reportPanel, "整场对局", lastReport.fullTimeline, RuntimeUiTheme.TonePanel(0), 4);
                    break;
                case ReportTab.Actions:
                    AddUguiListPanel(reportPanel, "全员行动", lastReport.playerActions, RuntimeUiTheme.TonePanel(0), 4);
                    break;
                case ReportTab.Review:
                    AddUguiListPanel(reportPanel, "阶段复盘", lastReport.phaseReviews, RuntimeUiTheme.TonePanel(0), 3);
                    AddUguiListPanel(reportPanel, "赛后建议", lastReport.suggestions, RuntimeUiTheme.TonePanel(2), 3);
                    if (lastReport.improvementHints.Count > 0)
                    {
                        AddUguiListPanel(reportPanel, "训练效果", lastReport.improvementHints, RuntimeUiTheme.TonePanel(1), 3);
                    }
                    break;
                default:
                    AddUguiListPanel(reportPanel, "关键转折", lastReport.keyEvents, RuntimeUiTheme.TonePanel(4), 2);
                    AddUguiListPanel(reportPanel, "核心数据", lastReport.coreStats, RuntimeUiTheme.TonePanel(0), 2);
                    AddUguiListPanel(reportPanel, "战场洞察", lastReport.battleInsights, RuntimeUiTheme.TonePanel(1), 2);
                    AddUguiIconTile(reportPanel, ArtIconKey.Airdrop, "奖励预估", FirstUsefulLine(BuildRewardPreviewText()), RuntimeUiTheme.TonePanel(4));
                    AddSharePromptIfAvailable(reportPanel);
                    AddUguiButtonRow(reportPanel,
                        new ButtonSpec("分享战报", ShareReport),
                        new ButtonSpec("准备下一场", OpenMajorTournamentConfig));
                    break;
            }
        }

        private void AddSharePromptIfAvailable(RectTransform parent)
        {
            EnsureShareTrigger();
            if (currentShareTrigger == null || currentShareTrigger.triggerType == ShareTriggerType.None)
            {
                return;
            }

            var triggerLabel = DescribeShareTriggerType(currentShareTrigger.triggerType);
            AddUguiIconTile(parent, ArtIconKey.Airdrop, "可分享", "本场触发 " + triggerLabel + "，可生成战绩卡分享！", RuntimeUiTheme.TonePanel(3));
        }

        private static string DescribeShareTriggerType(ShareTriggerType triggerType)
        {
            switch (triggerType)
            {
                case ShareTriggerType.Booyah:
                    return "Booyah 夺冠";
                case ShareTriggerType.Mvp:
                    return "MVP 表现";
                case ShareTriggerType.Comeback:
                    return "逆转翻盘";
                case ShareTriggerType.FirstWin:
                    return "首场胜利";
                case ShareTriggerType.TopFour:
                    return "前四晋级";
                case ShareTriggerType.TrophyWall:
                    return "荣誉墙";
                case ShareTriggerType.RecruitLuck:
                    return "招募欧皇";
                default:
                    return triggerType.ToString();
            }
        }

        private string BuildRewardPreviewText()
        {
            if (lastResult == null)
            {
                return "- 暂无";
            }

            var rewards = clubProgressionService.CalculateMajorTournamentReward(lastResult);
            return "- 资金 +" + rewards.fundsGained
                   + "\n- 声望 +" + rewards.reputationGained
                   + "\n- 粉丝 +" + rewards.fansGained
                   + "\n- 训练点 +" + rewards.trainingPointsGained
                   + "\n- 数据点 +" + rewards.dataPointsGained
                   + "\n- 试训券 +" + rewards.tryoutTicketsGained;
        }
    }
}

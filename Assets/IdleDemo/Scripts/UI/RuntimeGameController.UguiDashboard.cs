using IdleDemo.Data;
using IdleDemo.Gameplay;
using IdleDemo.Training;
using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        private void AddUguiHomeDashboard()
        {
            var page = AddUguiPageLayout(
                Page.Home,
                ArtBackgroundKey.ClubLobby,
                "CLUB BASE / " + GetClubRating(),
                club.clubName,
                "首屏先看到俱乐部基地，4 名首发选手正在不同工位做事。",
                "只保留一个明确下一步");
            ConfigureUguiPageSections(page, "基地全景", "4 个工位 / 4 名首发", "下一步", "只保留一个明确主行动");

            AddUguiHomeBaseView(page.primaryRoot);

            var roster = GetHomeBaseLineupPlayers();
            var team = GetSelectedTeam();
            var snapshot = idleBasePresenter.Build(roster, team, lastReport, club, majorTournamentAvailable);
            if (snapshot.isFirstEntry)
            {
                AddUguiIconTile(page.primaryRoot, ArtIconKey.AimTraining, "欢迎来到俱乐部基地", "你的 4 名选手正在不同区域训练，挂机会持续带来成长。", RuntimeUiTheme.TonePanel(3));
            }

            AddUguiIconTile(page.primaryRoot, ArtIconKey.ReplayReview, "最新建议", snapshot.reportHint, RuntimeUiTheme.TonePanel(0));

            var actionPanel = AddUguiHomePrimaryActionPanelPrefab(page.secondaryRoot, GetHomePrimaryActionTitle());
            AddUguiButtonRow(actionPanel.actionRoot, new ButtonSpec(GetHomePrimaryActionLabel(), RunHomePrimaryAction));
            AddUguiIconTile(page.secondaryRoot, ArtIconKey.TacticReview, "今日目标", FirstUsefulLine(BuildObjectiveText()), RuntimeUiTheme.TonePanel(4));

            if (club.tryoutTickets > 0)
            {
                var tryoutTile = AddUguiIconTile(page.secondaryRoot, ArtIconKey.ReplayReview, "试训区", "有 " + club.tryoutTickets + " 张试训券待使用，可考察候选选手。", RuntimeUiTheme.TonePanel(2));
                if (tryoutTile != null)
                {
                    var button = tryoutTile.gameObject.GetComponent<Button>();
                    if (button == null)
                    {
                        button = tryoutTile.gameObject.AddComponent<Button>();
                    }
                    button.onClick.RemoveAllListeners();
                    button.onClick.AddListener(delegate { currentPage = Page.Recruit; MarkUguiDirty(); });
                }
            }
        }


        private string GetHomeNextActionHint()
        {
            if (!HasFullTeam())
            {
                return players.Count < TeamSize ? "下一步：招募或补足 4 人主队。" : "下一步：编成 4 人主队。";
            }

            if (majorTournamentAvailable)
            {
                return "下一步：确认阵容，进入 Bermuda 大型比赛。";
            }

            return lastReport == null ? "下一步：培养核心选手。" : "下一步：按战报建议调整训练。";
        }

        private string GetLatestReportHint()
        {
            if (lastReport == null)
            {
                return "暂无战报，先完成一场大型比赛。";
            }

            return lastReport.headline + " / " + FirstUsefulLine(BuildReportHighlightsText());
        }

        private string GetHomePrimaryActionTitle()
        {
            if (!HasSelectedTeamFull())
            {
                return players.Count < TeamSize ? "先补齐首发" : "先完成编队";
            }

            return majorTournamentAvailable ? "当前主行动" : "当前主行动";
        }

        private string GetHomePrimaryActionLabel()
        {
            if (!HasSelectedTeamFull())
            {
                return players.Count < TeamSize ? "补齐首发" : "完成编队";
            }

            if (IsFirstMatch())
            {
                return "开始第一场新秀赛";
            }

            return majorTournamentAvailable ? "参加大型比赛" : "查看战报";
        }

        private bool IsFirstMatch()
        {
            return club != null && club.matchesPlayed == 0 && majorTournamentAvailable;
        }


        private void RunHomePrimaryAction()
        {
            if (!HasSelectedTeamFull())
            {
                currentPage = players.Count < TeamSize ? Page.Recruit : Page.Teams;
                MarkUguiDirty();
                return;
            }

            if (IsFirstMatch())
            {
                PlayFirstMatchWithDefaults();
                return;
            }

            if (majorTournamentAvailable)
            {
                OpenMajorTournamentConfig();
                return;
            }

            if (lastReport != null)
            {
                OpenLatestReport();
                return;
            }

            currentPage = Page.Players;
            MarkUguiDirty();
        }

        private void PlayFirstMatchWithDefaults()
        {
            selectedTactic = TacticType.Balanced;
            selectedLoot = LootPreferenceType.Balanced;
            selectedMidMatchDecision = MidMatchDecisionType.HoldEdge;
            EnsureTeams();
            ResetSelectedTeamRolesToRecommended();
            selectedOpponentStyle = majorTournamentPlayService.GetSeasonOpponentStyle(majorTournamentSeason, club.matchesPlayed);
            AddLog("首场新秀赛：使用默认阵容和战术，一键开赛。");
            PlayMatch();
        }

        private void AddUguiSelectedPlayerPanel(RectTransform parent = null)
        {
            var selected = GetSelectedPlayer();
            if (selected == null)
            {
                return;
            }

            AddUguiSelectedPlayerPanelPrefab(selected, parent);
        }

        private bool HasSelectedTeamFull()
        {
            var team = GetSelectedTeam();
            if (team == null)
            {
                return false;
            }

            return GetTeamPlayers(team).Count >= TeamSize;
        }

    }
}

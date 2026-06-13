#if IDLEDEMO_LEGACY_ONGUI
using IdleDemo.Club;
using IdleDemo.Data;
using UnityEngine;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        private void OnGUI()
        {
            if (uguiCanvas != null)
            {
                return;
            }

            EnsureStyles();
            GUI.backgroundColor = new Color(0.14f, 0.17f, 0.22f);
            GUILayout.BeginArea(new Rect(18f, 14f, Screen.width - 36f, Screen.height - 28f), panelStyle);
            DrawDebugButton();
            GUILayout.Label("Free Fire 电竞俱乐部挂机 Demo", titleStyle);
            DrawNavigation();
            DrawTimeFlowStatus();

            scrollPosition = GUILayout.BeginScrollView(scrollPosition, GUILayout.ExpandHeight(true));
            DrawPageContent();
            GUILayout.EndScrollView();

            GUILayout.Space(10f);
            DrawActions();
            GUILayout.EndArea();
        }

        private void DrawDebugButton()
        {
            var idleRect = new Rect(Screen.width - 380f, 4f, 150f, 34f);
            if (GUI.Button(idleRect, "Debug 立即挂机", buttonStyle))
            {
                ProcessIdleActionTick();
                idleTickTimer = 0f;
                AddLog("Debug：已立即执行一次队伍挂机结算。");
            }

            var tournamentRect = new Rect(Screen.width - 220f, 4f, 170f, 34f);
            if (GUI.Button(tournamentRect, "Debug 刷新大赛", buttonStyle))
            {
                RefreshMajorTournamentNow();
            }
        }

        private void DrawNavigation()
        {
            GUILayout.BeginHorizontal();
            NavButton("俱乐部", Page.Home);
            NavButton("招募", Page.Recruit);
            NavButton("选手", Page.Players);
            NavButton("队伍", Page.Teams);
            NavButton("训练", Page.Training);
            NavButton("赛事", Page.Match);
            NavButton("展示", Page.Showcase);
            NavButton("待确认", Page.Questions);
            GUILayout.EndHorizontal();
            GUILayout.Space(10f);
        }

        private void NavButton(string label, Page page)
        {
            if (GUILayout.Button(label, buttonStyle, GUILayout.Height(40f)))
            {
                currentPage = page;
                scrollPosition = Vector2.zero;
            }
        }

        private void DrawTimeFlowStatus()
        {
            GUILayout.BeginVertical(GUI.skin.box);
            GUILayout.Label("时间流逝" + GetFlowDots()
                            + "  挂机 Tick " + IdleTickIntervalSeconds.ToString("0") + "秒/次"
                            + "  大型比赛 " + MajorTournamentIntervalSeconds.ToString("0") + "秒刷新", timeStyle);

            var idleProgress = Mathf.Clamp01(idleTickTimer / IdleTickIntervalSeconds);
            DrawProgressBar(
                "下一次队伍挂机结算：" + GetIdleTickRemainingSeconds().ToString("0.0") + "秒",
                idleProgress,
                new Color(0.30f, 0.72f, 0.54f));

            if (majorTournamentAvailable)
            {
                DrawProgressBar(
                    "大型比赛：赛季杯 S" + majorTournamentSeason + " 已开放，可手动选择队伍参赛",
                    1f,
                    new Color(0.95f, 0.72f, 0.28f));
            }
            else
            {
                DrawProgressBar(
                    "大型比赛刷新倒计时：" + GetMajorTournamentRemainingSeconds().ToString("0.0") + "秒",
                    Mathf.Clamp01(majorTournamentTimer / MajorTournamentIntervalSeconds),
                    new Color(0.38f, 0.60f, 0.90f));
            }

            GUILayout.EndVertical();
            GUILayout.Space(8f);
        }

        private void DrawProgressBar(string label, float progress, Color fillColor)
        {
            var rect = GUILayoutUtility.GetRect(1f, 24f, GUILayout.ExpandWidth(true));
            var previousColor = GUI.color;
            GUI.color = new Color(0.09f, 0.10f, 0.13f);
            GUI.DrawTexture(rect, Texture2D.whiteTexture);

            var fillRect = new Rect(rect.x + 2f, rect.y + 2f, Mathf.Max(0f, rect.width - 4f) * Mathf.Clamp01(progress), rect.height - 4f);
            GUI.color = fillColor;
            GUI.DrawTexture(fillRect, Texture2D.whiteTexture);

            GUI.color = Color.white;
            GUI.Label(rect, label, timeStyle);
            GUI.color = previousColor;
        }

        private static string GetFlowDots()
        {
            var count = 1 + ((int)(Time.unscaledTime * 2f) % 3);
            return new string('.', count);
        }

        private void DrawActions()
        {
            GUILayout.BeginHorizontal();
            switch (currentPage)
            {
                case Page.Home:
                    ActionButton("查看队伍", delegate { currentPage = Page.Teams; });
                    ActionButton("参加大型比赛", OpenMajorTournamentConfig);
                    ActionButton("分享俱乐部", ShareClubProfile);
                    ActionButton("保存", SaveGame);
                    ActionButton("重置存档", ResetSave);
                    break;
                case Page.Players:
                    ActionButton("训练所选", TrainSelectedPlayer);
                    ActionButton("分享最强选手", ShareStrongestPlayer);
                    ActionButton("保存配置", SaveGame);
                    ActionButton("团队训练", TrainTeam);
                    ActionButton("恢复体能", RecoverTeam);
                    break;
                case Page.Teams:
                    ActionButton("自动编成", AutoFillSelectedTeam);
                    ActionButton("指派训练", delegate { SetSelectedTeamAction(TeamActionType.Training); });
                    ActionButton("指派商业赛", delegate { SetSelectedTeamAction(TeamActionType.CommercialMatch); });
                    ActionButton("分享阵容", ShareClubLineup);
                    ActionButton("新增队伍", CreateTeam);
                    break;
                case Page.Training:
                    ActionButton("训练所选方向", TrainSelectedPlayer);
                    ActionButton("保存配置", SaveGame);
                    ActionButton("团队默契", TrainTeam);
                    ActionButton("体能恢复", RecoverTeam);
                    break;
                case Page.Match:
                    ActionButton("激进+近战", delegate { selectedTactic = TacticType.Aggressive; selectedLoot = LootPreferenceType.CloseRange; AddLog("切换为激进进攻 + 近战武器。"); });
                    ActionButton("稳健+远程", delegate { selectedTactic = TacticType.Stable; selectedLoot = LootPreferenceType.LongRange; AddLog("切换为稳健运营 + 远程武器。"); });
                    ActionButton("均衡", delegate { selectedTactic = TacticType.Balanced; selectedLoot = LootPreferenceType.Balanced; AddLog("切换为均衡推进 + 均衡装备。"); });
                    ActionButton("确认参赛", PlayMatch);
                    break;
                case Page.Recruit:
                    ActionButton("刷新3名候选", RefreshRecruitOffers);
                    if (currentRecruitOffers.Count > 0)
                    {
                        ActionButton("签约候选1", delegate { SignRecruitOffer(0); });
                        ActionButton("签约候选2", delegate { SignRecruitOffer(1); });
                        ActionButton("签约候选3", delegate { SignRecruitOffer(2); });
                    }
                    ActionButton("去队伍编成", delegate { currentPage = Page.Teams; });
                    break;
                case Page.Showcase:
                    ActionButton("荣誉墙", ShareTrophyWall);
                    ActionButton("赛季总结", ShareSeasonSummary);
                    ActionButton("分享战报", ShareReport);
                    ActionButton("好友借选手", BorrowFriendPlayer);
                    break;
                case Page.Questions:
                    ActionButton("返回俱乐部", delegate { currentPage = Page.Home; });
                    break;
            }
            GUILayout.EndHorizontal();
        }

        private void ActionButton(string label, System.Action action)
        {
            if (GUILayout.Button(label, buttonStyle, GUILayout.Height(44f), GUILayout.MinWidth(120f)))
            {
                action();
            }
        }

        private void DrawRoleButtons(PlayerData player)
        {
            GUILayout.BeginHorizontal();
            RoleButton(player, PlayerRole.Assault);
            RoleButton(player, PlayerRole.Sniper);
            RoleButton(player, PlayerRole.Commander);
            RoleButton(player, PlayerRole.Support);
            GUILayout.EndHorizontal();
        }

        private void RoleButton(PlayerData player, PlayerRole role)
        {
            var label = DescribeRole(role) + " " + PlayerAttributeUtility.GetRoleAptitude(player, role);
            if (GUILayout.Button(label, buttonStyle, GUILayout.Height(36f)))
            {
                player.assignedRole = role;
                AddLog(player.displayName + " 已分配为 " + DescribeRole(role) + "。");
            }
        }

        private void DrawFocusButtons(PlayerData player)
        {
            GUILayout.BeginHorizontal();
            FocusButton(player, TrainingFocusType.Shooting);
            FocusButton(player, TrainingFocusType.Weapon);
            FocusButton(player, TrainingFocusType.Role);
            FocusButton(player, TrainingFocusType.Map);
            FocusButton(player, TrainingFocusType.Tactic);
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            FocusButton(player, TrainingFocusType.Teamwork);
            FocusButton(player, TrainingFocusType.Stamina);
            FocusButton(player, TrainingFocusType.Mental);
            FocusButton(player, TrainingFocusType.Review);
            GUILayout.EndHorizontal();
        }

        private void FocusButton(PlayerData player, TrainingFocusType focus)
        {
            var label = player.trainingFocus == focus ? "已选 " + DescribeFocus(focus) : "设为" + DescribeFocus(focus);
            if (GUILayout.Button(label, buttonStyle, GUILayout.Height(36f)))
            {
                player.trainingFocus = focus;
                AddLog(player.displayName + " 的训练方向改为 " + DescribeFocus(focus) + "。");
            }
        }

        private void DrawPageContent()
        {
            switch (currentPage)
            {
                case Page.Players:
                    DrawPlayerManagementContent(false);
                    break;
                case Page.Teams:
                    DrawTeamsContent();
                    break;
                case Page.Training:
                    DrawPlayerManagementContent(true);
                    break;
                case Page.Match:
                    DrawMatchConfigContent();
                    break;
                default:
                    GUILayout.Label(BuildPageText(), bodyStyle);
                    break;
            }
        }

    }
}
#endif

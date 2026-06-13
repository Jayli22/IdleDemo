#if IDLEDEMO_LEGACY_ONGUI
using IdleDemo.Data;
using UnityEngine;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        private void DrawMatchConfigContent()
        {
            EnsureTeams();
            GUILayout.Label(BuildHeader(), bodyStyle);
            GUILayout.Space(8f);
            GUILayout.Label("大型比赛配置：先选择参赛队伍，再配置战术、搜刮偏好和每名队员的参赛定位。这里允许多个队员担任相同定位。", bodyStyle);
            GUILayout.Space(8f);

            GUILayout.BeginVertical(GUI.skin.box);
            GUILayout.Label("赛事：赛季杯 S" + majorTournamentSeason + " / Bermuda / 16队 / " + (majorTournamentAvailable ? "可参加" : "冷却中 " + GetMajorTournamentRemainingSeconds().ToString("0") + "秒"), bodyStyle);
            GUILayout.Label("当前战术：" + DescribeTactic(selectedTactic) + " / 搜刮偏好：" + DescribeLoot(selectedLoot), bodyStyle);
            DrawTacticConfigButtons();
            GUILayout.EndVertical();

            GUILayout.Space(8f);
            GUILayout.BeginVertical(GUI.skin.box);
            GUILayout.Label("选择参赛队伍", bodyStyle);
            for (var i = 0; i < teams.Count; i++)
            {
                var team = teams[i];
                GUILayout.BeginHorizontal();
                GUILayout.Label(team.teamName + " / " + GetTeamPlayers(team).Count + "/" + TeamSize + " / " + DescribeTeamRoster(team), bodyStyle);
                if (GUILayout.Button(i == selectedTeamIndex ? "当前参赛队伍" : "选择", buttonStyle, GUILayout.Height(32f), GUILayout.Width(140f)))
                {
                    selectedTeamIndex = i;
                    ResetSelectedTeamRolesToRecommended();
                    AddLog("大型比赛参赛队伍改为 " + team.teamName + "，队员定位已恢复为推荐定位。");
                }

                GUILayout.EndHorizontal();
            }

            GUILayout.EndVertical();

            var selectedTeam = GetSelectedTeam();
            if (selectedTeam != null)
            {
                GUILayout.Space(8f);
                GUILayout.BeginVertical(GUI.skin.box);
                GUILayout.Label("队员参赛定位配置：" + selectedTeam.teamName, bodyStyle);
                GUILayout.Label("默认使用选手推荐定位；可手动改成任意定位，允许重复定位组合。", bodyStyle);
                foreach (var player in GetTeamPlayers(selectedTeam))
                {
                    GUILayout.BeginVertical(GUI.skin.box);
                    GUILayout.Label(player.displayName
                                    + " / 推荐" + DescribeRole(player.preferredRole)
                                    + " / 当前参赛" + DescribeRole(PlayerAttributeUtility.GetActiveRole(player))
                                    + " / 适应度 " + DescribeAptitudes(player), bodyStyle);
                    DrawRoleButtons(player);
                    GUILayout.EndVertical();
                }

                GUILayout.BeginHorizontal();
                if (GUILayout.Button("恢复推荐定位", buttonStyle, GUILayout.Height(38f)))
                {
                    ResetSelectedTeamRolesToRecommended();
                    AddLog(selectedTeam.teamName + " 的参赛定位已恢复为各选手推荐定位。");
                }

                if (GUILayout.Button("确认参赛", buttonStyle, GUILayout.Height(38f)))
                {
                    PlayMatch();
                }

                GUILayout.EndHorizontal();
                GUILayout.EndVertical();
            }

            GUILayout.Space(8f);
            GUILayout.Label("最近战报：\n" + BuildReportText(), bodyStyle);
            GUILayout.Space(8f);
            GUILayout.Label("活动记录：\n" + BuildLog(), bodyStyle);
        }

        private void DrawTacticConfigButtons()
        {
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("激进+近战", buttonStyle, GUILayout.Height(36f)))
            {
                selectedTactic = TacticType.Aggressive;
                selectedLoot = LootPreferenceType.CloseRange;
                AddLog("大型比赛配置：激进进攻 + 近战武器。");
            }

            if (GUILayout.Button("稳健+远程", buttonStyle, GUILayout.Height(36f)))
            {
                selectedTactic = TacticType.Stable;
                selectedLoot = LootPreferenceType.LongRange;
                AddLog("大型比赛配置：稳健运营 + 远程武器。");
            }

            if (GUILayout.Button("均衡", buttonStyle, GUILayout.Height(36f)))
            {
                selectedTactic = TacticType.Balanced;
                selectedLoot = LootPreferenceType.Balanced;
                AddLog("大型比赛配置：均衡推进 + 均衡装备。");
            }

            GUILayout.EndHorizontal();
        }
    }
}
#endif

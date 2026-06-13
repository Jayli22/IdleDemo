#if IDLEDEMO_LEGACY_ONGUI
using System.Text;
using IdleDemo.Club;
using IdleDemo.Data;
using UnityEngine;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        private void DrawTeamsContent()
        {
            EnsureTeams();
            GUILayout.Label(BuildHeader(), bodyStyle);
            GUILayout.Space(8f);
            GUILayout.Label("队伍挂机：每支队伍固定 4 人。训练队持续提升选手能力；商业赛队持续产出资金、声望和粉丝。大型比赛定时开放，需要手动选择队伍参赛。", bodyStyle);
            GUILayout.Space(8f);

            for (var i = 0; i < teams.Count; i++)
            {
                var team = teams[i];
                GUI.backgroundColor = i == selectedTeamIndex ? new Color(0.22f, 0.34f, 0.42f) : new Color(0.18f, 0.20f, 0.25f);
                GUILayout.BeginVertical(GUI.skin.box);
                GUILayout.Label(team.teamName + " / " + DescribeTeamAction(team.actionType) + " / " + GetTeamPlayers(team).Count + "/" + TeamSize, bodyStyle);
                GUILayout.Label(DescribeTeamRoster(team), bodyStyle);
                GUILayout.BeginHorizontal();
                if (GUILayout.Button(i == selectedTeamIndex ? "当前队伍" : "选择队伍", buttonStyle, GUILayout.Height(36f)))
                {
                    selectedTeamIndex = i;
                }

                if (GUILayout.Button("训练挂机", buttonStyle, GUILayout.Height(36f)))
                {
                    selectedTeamIndex = i;
                    SetSelectedTeamAction(TeamActionType.Training);
                }

                if (GUILayout.Button("商业赛挂机", buttonStyle, GUILayout.Height(36f)))
                {
                    selectedTeamIndex = i;
                    SetSelectedTeamAction(TeamActionType.CommercialMatch);
                }

                GUILayout.EndHorizontal();
                GUILayout.EndVertical();
                GUILayout.Space(6f);
                GUI.backgroundColor = Color.white;
            }

            var selectedTeam = GetSelectedTeam();
            if (selectedTeam == null)
            {
                return;
            }

            GUILayout.Space(8f);
            GUILayout.BeginVertical(GUI.skin.box);
            GUILayout.Label("编成：" + selectedTeam.teamName + " / " + DescribeTeamAction(selectedTeam.actionType), bodyStyle);
            GUILayout.Label("阵容：" + DescribeTeamRoster(selectedTeam), bodyStyle);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("清空队伍", buttonStyle, GUILayout.Height(36f)))
            {
                selectedTeam.playerIds.Clear();
                AddLog(selectedTeam.teamName + " 已清空，重新选择 4 名选手。");
            }

            if (GUILayout.Button("自动补满4人", buttonStyle, GUILayout.Height(36f)))
            {
                AutoFillSelectedTeam();
            }

            if (GUILayout.Button("参加大型比赛", buttonStyle, GUILayout.Height(36f)))
            {
                OpenMajorTournamentConfig();
            }

            GUILayout.EndHorizontal();
            GUILayout.Space(6f);
            GUILayout.Label("可编入选手", bodyStyle);
            foreach (var player in players)
            {
                GUILayout.BeginHorizontal();
                GUILayout.Label(player.displayName + " / " + DescribeRole(PlayerAttributeUtility.GetActiveRole(player)) + " / " + GetRarityRichLabel(player.rarity), bodyStyle);
                if (GUILayout.Button(selectedTeam.playerIds.Contains(player.playerId) ? "已在队中" : "加入所选队伍", buttonStyle, GUILayout.Height(32f), GUILayout.Width(150f)))
                {
                    AddPlayerToSelectedTeam(player);
                }

                GUILayout.EndHorizontal();
            }

            GUILayout.EndVertical();
            GUILayout.Space(8f);
            GUILayout.Label("活动记录：\n" + BuildLog(), bodyStyle);
        }

        private void DrawPlayerManagementContent(bool showTrainingFacilities)
        {
            GUILayout.Label(BuildHeader(), bodyStyle);
            GUILayout.Space(8f);
            GUILayout.Label(showTrainingFacilities
                ? "训练设施：枪械训练场、地图分析室、团队训练室、复盘室、体能中心、心理辅导室"
                : "选手管理：点击选手卡片后，可分配定位、制定训练方向并执行专项训练。", bodyStyle);
            GUILayout.Space(8f);

            var selected = GetSelectedPlayer();
            if (selected != null)
            {
                DrawSelectedPlayerOperationPanel(selected);
                GUILayout.Space(8f);
            }

            for (var i = 0; i < players.Count; i++)
            {
                var player = players[i];
                var isSelected = i == selectedPlayerIndex;
                GUI.backgroundColor = isSelected ? new Color(0.22f, 0.34f, 0.42f) : new Color(0.18f, 0.20f, 0.25f);
                GUILayout.BeginVertical(GUI.skin.box);
                DrawPlayerCard(player, isSelected);
                GUILayout.BeginHorizontal();
                if (GUILayout.Button(isSelected ? "当前选中" : "选择并管理 " + player.displayName, buttonStyle, GUILayout.Height(36f)))
                {
                    selectedPlayerIndex = i;
                }

                GUILayout.EndHorizontal();
                GUILayout.EndVertical();
                GUILayout.Space(6f);
                GUI.backgroundColor = Color.white;
            }

            if (showTrainingFacilities)
            {
                GUILayout.Space(8f);
                GUILayout.Label("活动记录：\n" + BuildLog(), bodyStyle);
            }
        }

        private void DrawSelectedPlayerOperationPanel(PlayerData selected)
        {
            GUILayout.BeginVertical(GUI.skin.box);
            GUILayout.Label("当前操作：" + selected.displayName + " / " + DescribeRole(PlayerAttributeUtility.GetActiveRole(selected))
                            + " / 当前训练方向：" + DescribeFocus(selected.trainingFocus)
                            + " / 单人训练消耗 " + SingleTrainingCost + " 训练点", bodyStyle);
            GUILayout.Label("定位适应度：" + DescribeAptitudes(selected), bodyStyle);
            GUILayout.Space(4f);
            GUILayout.Label("分配定位", bodyStyle);
            DrawRoleButtons(selected);
            GUILayout.Space(4f);
            GUILayout.Label("制定训练方向", bodyStyle);
            DrawFocusButtons(selected);
            GUILayout.Space(4f);
            if (GUILayout.Button("执行所选训练方向", buttonStyle, GUILayout.Height(40f)))
            {
                TrainSelectedPlayer();
            }

            GUILayout.EndVertical();
        }

        private void DrawPlayerCard(PlayerData player, bool isSelected)
        {
            var activeRole = PlayerAttributeUtility.GetActiveRole(player);
            GUILayout.BeginHorizontal();
            GUILayout.Label(player.displayName + "  " + GetRarityRichLabel(player.rarity), cardTitleStyle, GUILayout.Width(260f));
            GUILayout.Label((isSelected ? "当前选中  " : string.Empty)
                            + "当前定位 " + DescribeRole(activeRole)
                            + " / 推荐 " + DescribeRole(player.preferredRole)
                            + " / 训练 " + DescribeFocus(player.trainingFocus), cardMetaStyle);
            GUILayout.EndHorizontal();

            GUILayout.Space(3f);
            DrawStatLine("核心成长",
                "枪法 " + player.growth.shooting,
                "BR " + player.growth.brMastery,
                "地图 " + player.growth.mapMastery,
                "经验 " + player.growth.matchExperience,
                "默契 " + player.growth.teamChemistry);
            DrawStatLine("天赋底子",
                "意识 " + player.natural.awareness,
                "反应 " + player.natural.reaction,
                "沟通 " + player.natural.communication,
                "抗压 " + player.natural.pressureResistance,
                "学习 " + player.learningAbility);
            DrawStatLine("当前状态",
                "士气 " + player.state.morale,
                "体能 " + player.state.currentStamina,
                "心态 " + player.state.mindset,
                "体能底子 " + player.growth.staminaBase);
            DrawStatLine("定位适应",
                "突击 " + PlayerAttributeUtility.GetRoleAptitude(player, PlayerRole.Assault),
                "狙击 " + PlayerAttributeUtility.GetRoleAptitude(player, PlayerRole.Sniper),
                "指挥 " + PlayerAttributeUtility.GetRoleAptitude(player, PlayerRole.Commander),
                "支援 " + PlayerAttributeUtility.GetRoleAptitude(player, PlayerRole.Support));
        }

        private void DrawStatLine(string label, params string[] values)
        {
            var sb = new StringBuilder();
            sb.Append(label);
            sb.Append("    ");
            for (var i = 0; i < values.Length; i++)
            {
                if (i > 0)
                {
                    sb.Append("    ");
                }

                sb.Append(values[i]);
            }

            GUILayout.Label(sb.ToString(), statStyle);
        }
    }
}
#endif

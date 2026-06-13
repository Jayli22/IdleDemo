using IdleDemo.Club;
using IdleDemo.Data;
using IdleDemo.Training;
using UnityEngine;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        private void AddUguiPlayerCards(RectTransform parent = null)
        {
            var targetParent = parent == null ? uguiContentRoot : parent;
            var gridPrefab = RuntimeUiPrefabCatalog.InstantiateColumn(targetParent);
            var grid = gridPrefab.rectTransform;
            grid.gameObject.name = "PlayerCardGrid";
            gridPrefab.layoutGroup.spacing = 8f;
            gridPrefab.layoutElement.minHeight = Mathf.Max(150f, Mathf.Ceil(players.Count / 2f) * (RuntimeUiTheme.PlayerCardHeight + 6f));
            RectTransform currentRow = null;
            for (var i = 0; i < players.Count; i++)
            {
                var index = i;
                var player = players[i];
                if (i % 2 == 0)
                {
                    currentRow = AddUguiActionRow(grid, "PlayerCardRowGroup", RuntimeUiTheme.PlayerCardHeight, 8f).rectTransform;
                }

                AddUguiPlayerCardPrefab(currentRow, player, index);
            }
        }

        private void AddUguiTrainingFacilityCards(RectTransform parent = null)
        {
            var selected = GetSelectedPlayer();
            var targetParent = parent == null ? uguiContentRoot : parent;
            var panel = AddUguiTrainingFacilityPanelPrefab(targetParent);
            var rowA = panel.facilityRoot;
            var recommended = selected == null ? TrainingFocusType.Shooting : GetRecommendedTrainingFocus(selected);
            AddTrainingFacility(rowA, selected, recommended, "推荐方向", DescribeFocus(recommended));
            AddTrainingFacilityIfDifferent(rowA, selected, recommended, TrainingFocusType.Shooting, "枪法训练", "近中距离交火");
            AddTrainingFacilityIfDifferent(rowA, selected, recommended, TrainingFocusType.Tactic, "战术复盘", "接战选择");
            AddTrainingFacilityIfDifferent(rowA, selected, recommended, TrainingFocusType.Stamina, "体能恢复", "决赛圈容错");
        }

        private void AddTrainingFacility(RectTransform parent, PlayerData selected, TrainingFocusType focus, string title, string detail)
        {
            AddUguiTrainingFacilityCardPrefab(parent, selected, focus, title, detail);
        }

        private void AddTrainingFacilityIfDifferent(RectTransform parent, PlayerData selected, TrainingFocusType recommended, TrainingFocusType focus, string title, string detail)
        {
            if (focus != recommended)
            {
                AddTrainingFacility(parent, selected, focus, title, detail);
            }
        }

        private void AddUguiTeamCards(RectTransform parent = null)
        {
            var targetParent = parent == null ? uguiContentRoot : parent;
            AddUguiIconTile(targetParent, ArtIconKey.Teamwork, "队伍容量", teams.Count + "/" + GetTeamLimit() + "  /  评级 " + GetClubRating() + " 解锁队伍栏位", RuntimeUiTheme.TonePanel(1));
            for (var i = 0; i < teams.Count; i++)
            {
                var index = i;
                var team = teams[i];
                var members = GetTeamPlayers(team);
                AddUguiTeamCardPrefab(targetParent, team, members, index == selectedTeamIndex, DescribeTeamAction(team.actionType), 92f,
                    new ButtonSpec(index == selectedTeamIndex ? "当前队伍" : "选择队伍", delegate { selectedTeamIndex = index; MarkUguiDirty(); }));
            }
        }

        private void AddUguiTeamEditor(RectTransform parent = null)
        {
            var selectedTeam = GetSelectedTeam();
            if (selectedTeam == null)
            {
                return;
            }

            var targetParent = parent == null ? uguiContentRoot : parent;
            var panel = AddUguiTeamEditorPanelPrefab(targetParent, selectedTeam);
            var selectedMembers = GetTeamPlayers(selectedTeam);
            if (selectedMembers.Count == 0)
            {
                AddUguiText(panel.rosterRoot, "当前队伍为空，先自动补满或从下方候选卡加入。", 16, VisualMuted, FontStyle.Bold);
            }

            for (var i = 0; i < selectedMembers.Count; i++)
            {
                AddUguiPortrait(panel.rosterRoot, selectedMembers[i], 46f, 46f);
            }

            AddUguiButtonRow(panel.actionRoot,
                new ButtonSpec("训练挂机", delegate { SetSelectedTeamAction(TeamActionType.Training); }),
                new ButtonSpec("商业赛挂机", delegate { SetSelectedTeamAction(TeamActionType.CommercialMatch); }),
                new ButtonSpec("自动补满4人", AutoFillSelectedTeam),
                new ButtonSpec("参加大型比赛", OpenMajorTournamentConfig));

            RectTransform candidateRow = null;
            for (var i = 0; i < players.Count; i++)
            {
                if (i % 3 == 0)
                {
                    candidateRow = AddUguiActionRow(panel.candidateRoot, "TeamCandidateRow", RuntimeUiTheme.TeamCandidateItemHeight, 6f).rectTransform;
                }

                AddUguiTeamCandidateItemPrefab(candidateRow, selectedTeam, players[i]);
            }

            AddUguiIconTile(panel.activityRoot, ArtIconKey.ReplayReview, "最近动态", FirstUsefulLine(BuildLog()), RuntimeUiTheme.TonePanel(0));
        }

        private void SetTrainingFocus(PlayerData player, TrainingFocusType focus)
        {
            player.trainingFocus = focus;
            AddLog(player.displayName + " 的训练方向改为 " + DescribeFocus(focus) + "。");
        }

        private static TrainingFocusType GetRecommendedTrainingFocus(PlayerData player)
        {
            if (player == null)
            {
                return TrainingFocusType.Shooting;
            }

            if (player.state.currentStamina < 45)
            {
                return TrainingFocusType.Stamina;
            }

            if (player.state.morale < 45)
            {
                return TrainingFocusType.Mental;
            }

            var focus = TrainingFocusType.Shooting;
            var lowest = player.growth.shooting;
            if (player.growth.mapMastery < lowest)
            {
                lowest = player.growth.mapMastery;
                focus = TrainingFocusType.Map;
            }

            if (player.growth.matchExperience < lowest)
            {
                lowest = player.growth.matchExperience;
                focus = TrainingFocusType.Review;
            }

            if (player.growth.teamChemistry < lowest)
            {
                focus = TrainingFocusType.Teamwork;
            }

            return focus;
        }
    }
}

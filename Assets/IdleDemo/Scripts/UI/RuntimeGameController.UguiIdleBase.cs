using System.Collections.Generic;
using IdleDemo.Data;
using IdleDemo.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        private readonly struct IdleStationSpec
        {
            public readonly ArtIconKey icon;
            public readonly string title;
            public readonly string fallbackDetail;
            public readonly Color color;

            public IdleStationSpec(ArtIconKey icon, string title, string fallbackDetail, Color color)
            {
                this.icon = icon;
                this.title = title;
                this.fallbackDetail = fallbackDetail;
                this.color = color;
            }
        }

        private sealed class StationFloatState
        {
            public float timer;
            public int index;
            public Text label;
        }

        private readonly List<StationFloatState> stationFloatStates = new List<StationFloatState>();
        private const float StationFloatIntervalMin = 3f;
        private const float StationFloatIntervalMax = 5f;
        private const float HomeStationCardHeight = 196f;

        private RuntimeUiIdleBaseScenePrefab idleBaseScenePrefab;

        private void AddUguiHomeBaseView(RectTransform parent)
        {
            idleBaseScenePrefab = new RuntimeUiIdleBaseScenePrefab(parent, ExecuteStationTraining, ShowStationDetailPanel);
            UpdateIdleBaseScene();
            AddUguiResourceCapsules(parent);
            var teamPanel = AddUguiHomeTeamStatusPanelPrefab(parent);
            AddUguiTeamStatusStrip(teamPanel.teamRoot);
        }

        private void UpdateIdleBaseScene()
        {
            if (idleBaseScenePrefab == null) return;

            var roster = GetHomeBaseLineupPlayers();
            var team = GetSelectedTeam();
            var snapshot = idleBasePresenter.Build(roster, team, lastReport, club, majorTournamentAvailable);
            idleBaseScenePrefab.UpdateView(snapshot);
        }

        private void AddUguiHomeStationRow(RectTransform parent)
        {
            var roster = GetHomeBaseLineupPlayers();
            var team = GetSelectedTeam();
            var snapshot = idleBasePresenter.Build(roster, team, lastReport, club, majorTournamentAvailable);
            var specs = BuildHomeStationSpecs();
            var row = AddUguiActionRow(parent, "HomeStationRow", HomeStationCardHeight, 8f).rectTransform;

            for (var i = 0; i < specs.Count; i++)
            {
                var stationSnap = i < snapshot.stations.Count ? snapshot.stations[i] : null;
                AddUguiHomeStationCard(row, specs[i], stationSnap, i);
            }

            while (stationFloatStates.Count > specs.Count)
            {
                stationFloatStates.RemoveAt(stationFloatStates.Count - 1);
            }
        }

        private List<PlayerData> GetHomeBaseLineupPlayers()
        {
            var team = GetSelectedTeam();
            if (team != null)
            {
                var roster = GetTeamPlayers(team);
                if (roster.Count >= TeamSize)
                {
                    return roster;
                }
            }

            return GetLineup();
        }

        private void AddUguiHomeStationCard(RectTransform parent, IdleStationSpec spec, IdleBaseActivitySnapshot stationSnap, int stationIndex)
        {
            var card = RuntimeUiPrefabCatalog.InstantiatePanel(parent);
            card.gameObject.name = "HomeStation_" + SafeObjectName(spec.title);
            card.layoutGroup.spacing = 6f;
            card.layoutElement.minWidth = 0f;
            card.layoutElement.flexibleWidth = 1f;
            card.layoutElement.minHeight = HomeStationCardHeight;
            card.layoutElement.preferredHeight = HomeStationCardHeight;
            card.layoutElement.flexibleHeight = 0f;

            var bgColor = stationSnap != null && stationSnap.isRecommendedStation
                ? RuntimeUiTheme.Panelize(RuntimeUiTheme.AccentGold)
                : RuntimeUiTheme.Panelize(spec.color);

            if (stationSnap != null && (stationSnap.isFatigued || stationSnap.isLowMorale))
            {
                bgColor = RuntimeUiTheme.WithAlpha(bgColor, 0.7f);
            }

            card.background.color = bgColor;
            card.background.raycastTarget = true;

            AddUguiSmallIcon(card.rectTransform, spec.icon, 44f);
            SetBoundText(AddUguiText(card.rectTransform, spec.title, 15, RuntimeUiTheme.TextPrimary, FontStyle.Bold), spec.title, 15, RuntimeUiTheme.TextPrimary, FontStyle.Bold, TextAnchor.MiddleCenter);

            var playerName = stationSnap != null ? stationSnap.playerName : string.Empty;
            AddUguiPortrait(card.rectTransform, stationSnap != null ? FindPlayerById(stationSnap.playerId) : null, 54f, 54f);

            var behaviorText = stationSnap != null ? stationSnap.behaviorText : "待上阵";
            SetBoundText(AddUguiText(card.rectTransform, behaviorText, 12, RuntimeUiTheme.TextSecondary, FontStyle.Normal), behaviorText, 12, RuntimeUiTheme.TextSecondary, FontStyle.Normal, TextAnchor.MiddleCenter);

            var detailText = stationSnap != null ? stationSnap.detailText : spec.fallbackDetail;
            SetBoundText(AddUguiText(card.rectTransform, detailText, 11, RuntimeUiTheme.TextMuted, FontStyle.Normal), detailText, 11, RuntimeUiTheme.TextMuted, FontStyle.Normal, TextAnchor.MiddleCenter);

            if (stationSnap != null && stationSnap.isFatigued)
            {
                AddUguiText(card.rectTransform, "疲劳", 10, RuntimeUiTheme.AccentRed, FontStyle.Bold);
            }
            else if (stationSnap != null && stationSnap.isLowMorale)
            {
                AddUguiText(card.rectTransform, "低落", 10, RuntimeUiTheme.AccentRed, FontStyle.Bold);
            }
            else if (stationSnap != null && stationSnap.isRecommendedStation)
            {
                AddUguiText(card.rectTransform, "推荐", 10, RuntimeUiTheme.AccentGold, FontStyle.Bold);
            }

            var floatLabel = AddUguiText(card.rectTransform, string.Empty, 11, RuntimeUiTheme.AccentGreen, FontStyle.Bold);
            floatLabel.alignment = TextAnchor.MiddleCenter;

            if (stationIndex < stationFloatStates.Count)
            {
                stationFloatStates[stationIndex].label = floatLabel;
            }
            else
            {
                stationFloatStates.Add(new StationFloatState
                {
                    timer = Random.Range(0f, StationFloatIntervalMin),
                    index = 0,
                    label = floatLabel
                });
            }

            if (stationSnap != null && !string.IsNullOrEmpty(stationSnap.playerId))
            {
                var button = card.gameObject.GetComponent<Button>();
                if (button == null)
                {
                    button = card.gameObject.AddComponent<Button>();
                }

                button.onClick.RemoveAllListeners();
                var capturedSnap = stationSnap;
                if (capturedSnap.isRecommendedStation)
                {
                    button.onClick.AddListener(() => ExecuteStationTraining(capturedSnap));
                }
                else
                {
                    button.onClick.AddListener(() => ShowStationDetailPanel(capturedSnap));
                }
            }
        }

        private void UpdateStationFloats()
        {
            if (idleBaseScenePrefab != null)
            {
                idleBaseScenePrefab.UpdateFloats();
                return;
            }

            for (var i = 0; i < stationFloatStates.Count; i++)
            {
                var state = stationFloatStates[i];
                if (state.label == null)
                {
                    continue;
                }

                state.timer -= Time.unscaledDeltaTime;
                if (state.timer <= 0f)
                {
                    state.timer = Random.Range(StationFloatIntervalMin, StationFloatIntervalMax);
                    var candidates = GetFloatCandidates(i);
                    if (candidates.Count > 0)
                    {
                        state.index = (state.index + 1) % candidates.Count;
                        state.label.text = candidates[state.index];
                    }
                }
            }
        }

        private List<string> GetFloatCandidates(int stationIndex)
        {
            var roster = GetHomeBaseLineupPlayers();
            var team = GetSelectedTeam();
            var snapshot = idleBasePresenter.Build(roster, team, lastReport, club, majorTournamentAvailable);
            if (stationIndex < snapshot.stations.Count)
            {
                return snapshot.stations[stationIndex].floatTextCandidates;
            }

            return new List<string>();
        }

        private void ShowStationDetailPanel(IdleBaseActivitySnapshot snap)
        {
            if (snap == null || string.IsNullOrEmpty(snap.playerId))
            {
                return;
            }

            ClearModalRoot();
            var panel = RuntimeUiPrefabCatalog.InstantiatePanel(uguiModalRoot);
            panel.gameObject.name = "StationDetailPanel";
            panel.layoutElement.minWidth = 400f;
            panel.layoutElement.preferredWidth = 400f;
            panel.layoutElement.minHeight = 280f;
            panel.layoutElement.preferredHeight = 280f;
            panel.background.color = RuntimeUiTheme.Panelize(RuntimeUiTheme.TonePanel(3));

            AddUguiText(panel.rectTransform, snap.playerName + " - " + snap.behaviorText, 18, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            AddUguiText(panel.rectTransform, snap.detailText, 14, RuntimeUiTheme.TextSecondary);
            AddUguiText(panel.rectTransform, "原因：" + snap.reasonText, 13, RuntimeUiTheme.TextMuted);
            AddUguiText(panel.rectTransform, "效果：" + snap.effectText, 13, RuntimeUiTheme.TextMuted);

            AddUguiButtonRow(panel.rectTransform, new ButtonSpec("关闭", CloseModalRoot));
        }

        private void ExecuteStationTraining(IdleBaseActivitySnapshot snap)
        {
            if (snap == null || string.IsNullOrEmpty(snap.playerId))
            {
                return;
            }

            var player = FindPlayerById(snap.playerId);
            if (player == null)
            {
                return;
            }

            TrainingActionResult result;
            switch (snap.stationType)
            {
                case IdleStationType.AimTraining:
                    result = trainingActionService.TrainAssault(club, player);
                    break;
                case IdleStationType.TacticReview:
                    result = trainingActionService.TrainFocusedPlayer(club, player, selectedTactic, "战术复盘");
                    break;
                case IdleStationType.StaminaRecovery:
                    result = trainingActionService.RecoverTeam(club, new List<PlayerData> { player });
                    break;
                case IdleStationType.MatchPrepare:
                    result = trainingActionService.TrainFocusedPlayer(club, player, selectedTactic, "赛前准备");
                    break;
                default:
                    result = trainingActionService.TrainFocusedPlayer(club, player, selectedTactic, "自由训练");
                    break;
            }

            foreach (var message in result.messages)
            {
                AddLog(message);
                ShowToast(message);
            }

            if (result.success)
            {
                MarkUguiDirty();
            }
        }

        private void ClearModalRoot()
        {
            if (uguiModalRoot != null)
            {
                ClearChildren(uguiModalRoot);
            }
        }

        private void CloseModalRoot()
        {
            ClearModalRoot();
            MarkUguiDirty();
        }

        private List<IdleStationSpec> BuildHomeStationSpecs()
        {
            return new List<IdleStationSpec>
            {
                new IdleStationSpec(ArtIconKey.AimTraining, "枪法训练", "先看主队是否满编", RuntimeUiTheme.TonePanel(0)),
                new IdleStationSpec(ArtIconKey.TacticReview, "战术复盘", "用阵容补齐空位", RuntimeUiTheme.TonePanel(2)),
                new IdleStationSpec(ArtIconKey.StaminaRecovery, "体能恢复", "选手状态稳定后再推进比赛", RuntimeUiTheme.TonePanel(1)),
                new IdleStationSpec(ArtIconKey.ReplayReview, "备赛分析", "当前下一步由阵容和状态决定", RuntimeUiTheme.TonePanel(4))
            };
        }

        private static string DescribeIdleStationStatus(PlayerData player, string stationTitle)
        {
            if (player == null)
            {
                return "待上阵";
            }

            if (stationTitle.Contains("恢复"))
            {
                return player.state.currentStamina <= 45 ? "恢复中" : "待命中";
            }

            if (stationTitle.Contains("备赛"))
            {
                return player.state.morale >= 70 ? "专注分析中" : "调整状态中";
            }

            if (stationTitle.Contains("战术"))
            {
                return player.state.mindset >= 60 ? "复盘中" : "整理思路中";
            }

            return DescribePlayerCondition(player);
        }
    }
}

using System.Collections.Generic;
using IdleDemo.Club;
using IdleDemo.Data;
using IdleDemo.Recruitment;
using IdleDemo.Training;
using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        private RectTransform AddUguiPlayerCardPrefab(RectTransform parent, PlayerData player, int index)
        {
            var card = RuntimeUiPrefabCatalog.InstantiatePlayerCard(parent);
            card.gameObject.name = "PlayerCard_" + SafeObjectName(player.displayName);
            card.background.color = index == selectedPlayerIndex ? RuntimeUiTheme.SurfaceSelected : RuntimeUiTheme.Panelize(VisualPanel);
            card.layoutElement.minHeight = RuntimeUiTheme.PlayerCardHeight;
            card.layoutElement.flexibleWidth = 1f;
            var selectButton = RuntimeUiPrefabGuard.Require(card.selectButton, "UI_PlayerCard", "selectButton");
            selectButton.targetGraphic = card.background;
            selectButton.onClick.RemoveAllListeners();
            selectButton.onClick.AddListener(delegate
            {
                selectedPlayerIndex = index;
                MarkUguiDirty();
            });

            ClearChildren(card.portraitRoot);
            ClearChildren(card.roleIconRoot);
            ClearChildren(card.statRoot);
            ClearChildren(card.actionRoot);

            AddUguiPortrait(card.portraitRoot, player, 78f, 78f);
            AddUguiSmallIcon(card.roleIconRoot, artAssets.GetRoleIcon(PlayerAttributeUtility.GetActiveRole(player)), 32f);
            SetBoundText(card.titleText, player.displayName + "  " + GetRarityRichLabel(player.rarity) + (index == selectedPlayerIndex ? "  <color=#91E8D0>[选中]</color>" : string.Empty), 16, RuntimeUiTheme.TextPrimary, FontStyle.Bold, TextAnchor.MiddleLeft);
            SetBoundText(card.subtitleText, DescribeRole(PlayerAttributeUtility.GetActiveRole(player)) + " / " + DescribeFocus(player.trainingFocus) + " / " + DescribePlayerCondition(player), 12, VisualMuted, FontStyle.Normal, TextAnchor.MiddleLeft);
            AddUguiStatBar(card.statRoot, "枪法", player.growth.shooting, new Color(0.36f, 0.68f, 0.92f));
            AddUguiStatBar(card.statRoot, "地图", player.growth.mapMastery, new Color(0.30f, 0.78f, 0.62f));
            AddUguiStatBar(card.statRoot, "经验", player.growth.matchExperience, new Color(0.92f, 0.70f, 0.30f));
            card.actionRoot.gameObject.SetActive(false);
            return card.rectTransform;
        }

        private RectTransform AddUguiSelectedPlayerPanelPrefab(PlayerData selected, RectTransform parent = null)
        {
            var panel = RuntimeUiPrefabCatalog.InstantiateSelectedPlayerPanel(parent == null ? uguiContentRoot : parent);
            panel.gameObject.name = "SelectedPlayerPanel_" + SafeObjectName(selected.displayName);
            panel.background.color = RuntimeUiTheme.PanelizeStrong(VisualPanelStrong);
            panel.layoutElement.minHeight = RuntimeUiTheme.SelectedPlayerPanelHeight;
            panel.layoutElement.flexibleWidth = 1f;

            ClearChildren(panel.portraitRoot);
            ClearChildren(panel.roleActionRoot);
            ClearChildren(panel.trainingActionRoot);
            ClearChildren(panel.executeActionRoot);

            AddUguiPortrait(panel.portraitRoot, selected, 86f, 86f);
            SetBoundText(panel.titleText, selected.displayName + "  " + GetRarityRichLabel(selected.rarity), 18, RuntimeUiTheme.TextPrimary, FontStyle.Bold, TextAnchor.MiddleLeft);
            SetBoundText(panel.subtitleText, DescribeRole(PlayerAttributeUtility.GetActiveRole(selected)) + " / " + DescribeFocus(selected.trainingFocus) + " / " + DescribePlayerCondition(selected), 13, VisualMuted, FontStyle.Normal, TextAnchor.MiddleLeft);
            SetBoundText(panel.traitText, "建议：" + DescribePlayerTrait(selected), 13, VisualGold, FontStyle.Bold, TextAnchor.MiddleLeft);
            AddUguiButtonRow(panel.roleActionRoot, 76f, 13,
                new ButtonSpec("设为突击", delegate { selected.assignedRole = PlayerRole.Assault; AddLog(selected.displayName + " 已分配为突击。"); }),
                new ButtonSpec("设为狙击", delegate { selected.assignedRole = PlayerRole.Sniper; AddLog(selected.displayName + " 已分配为狙击。"); }));
            AddUguiButtonRow(panel.trainingActionRoot, 82f, 13,
                new ButtonSpec("推荐训练", delegate { SetTrainingFocus(selected, GetRecommendedTrainingFocus(selected)); }),
                new ButtonSpec("枪法", delegate { SetTrainingFocus(selected, TrainingFocusType.Shooting); }),
                new ButtonSpec("战术", delegate { SetTrainingFocus(selected, TrainingFocusType.Tactic); }));
            AddUguiButtonRow(panel.executeActionRoot, 82f, 13,
                new ButtonSpec("恢复体能", delegate { SetTrainingFocus(selected, TrainingFocusType.Stamina); }),
                new ButtonSpec("执行训练", TrainSelectedPlayer));
            return panel.rectTransform;
        }

        private RectTransform AddUguiTeamCardPrefab(RectTransform parent, ManagedTeam team, List<PlayerData> members, bool selected, string status, float minHeight, params ButtonSpec[] specs)
        {
            var card = RuntimeUiPrefabCatalog.InstantiateTeamCard(parent);
            card.gameObject.name = "TeamCard_" + SafeObjectName(team.teamName);
            card.background.color = selected ? RuntimeUiTheme.SurfaceSelected : RuntimeUiTheme.Panelize(VisualPanel);
            card.layoutElement.minHeight = minHeight;
            card.layoutElement.flexibleWidth = 1f;
            SetBoundText(card.titleText, team.teamName + "  " + members.Count + "/" + TeamSize, 15, RuntimeUiTheme.TextPrimary, FontStyle.Bold, TextAnchor.MiddleLeft);
            SetBoundText(card.statusText, status, 12, RuntimeUiTheme.TextSecondary, FontStyle.Bold, TextAnchor.MiddleLeft);

            ClearChildren(card.portraitRoot);
            ClearChildren(card.actionRoot);
            if (members.Count == 0)
            {
                AddUguiText(card.portraitRoot, "待编入选手", 16, VisualMuted, FontStyle.Bold);
            }

            for (var i = 0; i < members.Count; i++)
            {
                var portraitSize = minHeight > 90f ? 52f : 42f;
                AddUguiPortrait(card.portraitRoot, members[i], portraitSize, portraitSize);
            }

            if (specs != null && specs.Length > 0)
            {
                AddUguiButtonRow(card.actionRoot, specs);
            }

            card.actionRoot.gameObject.SetActive(specs != null && specs.Length > 0);
            return card.rectTransform;
        }

        private RectTransform AddUguiRecruitCandidatePrefab(RectTransform parent, RecruitmentOffer offer, int index)
        {
            var candidate = offer.candidate;
            var card = RuntimeUiPrefabCatalog.InstantiateRecruitCandidateCard(parent);
            card.gameObject.name = "RecruitCandidate_" + SafeObjectName(candidate.displayName);
            card.background.color = offer.resolved ? RuntimeUiTheme.WithAlpha(RuntimeUiTheme.SurfaceInset, 0.84f) : RuntimeUiTheme.Panelize(VisualPanel);
            card.rarityStripe.color = GetRarityUiColor(candidate.rarity);
            card.layoutElement.minHeight = RuntimeUiTheme.RecruitCardHeight;
            card.layoutElement.flexibleWidth = 1f;

            ClearChildren(card.portraitRoot);
            ClearChildren(card.actionRoot);
            AddUguiPortrait(card.portraitRoot, candidate, 82f, 82f);
            SetBoundText(card.nameText, candidate.displayName + " " + GetRarityRichLabel(candidate.rarity) + (offer.resolved ? " / 已处理" : string.Empty), 16, RuntimeUiTheme.TextPrimary, FontStyle.Bold, TextAnchor.MiddleCenter);
            SetBoundText(card.metaText, "签约 " + offer.signCost + " / " + DescribeRole(candidate.preferredRole) + " / 学习 " + candidate.learningAbility, 12, RuntimeUiTheme.TextSecondary, FontStyle.Bold, TextAnchor.MiddleCenter);
            SetBoundText(card.traitText, offer.detailedScouted ? "特质：" + DescribePlayerTrait(candidate) : "隐藏：特质 / 完整适应度", 12, offer.detailedScouted ? VisualGold : VisualMuted, FontStyle.Normal, TextAnchor.MiddleCenter);
            AddUguiButtonRow(card.actionRoot,
                new ButtonSpec("深度试训", delegate { DeepScoutRecruitOffer(index); }),
                new ButtonSpec("签约", delegate { SignRecruitOffer(index); }));
            return card.rectTransform;
        }

        private RuntimeUiTrainingFacilityPanelPrefab AddUguiTrainingFacilityPanelPrefab(RectTransform parent)
        {
            var panel = RuntimeUiPrefabCatalog.InstantiateTrainingFacilityPanel(parent);
            panel.gameObject.name = "TrainingFacilityPanel";
            panel.background.color = RuntimeUiTheme.PanelizeStrong(VisualPanelStrong);
            panel.layoutElement.minHeight = RuntimeUiTheme.TrainingFacilityPanelHeight;
            panel.layoutElement.flexibleWidth = 1f;
            SetBoundText(panel.titleText, "推荐训练", 18, RuntimeUiTheme.TextPrimary, FontStyle.Bold, TextAnchor.MiddleLeft);
            ClearChildren(panel.facilityRoot);
            return panel;
        }

        private RectTransform AddUguiTrainingFacilityCardPrefab(RectTransform parent, PlayerData selected, TrainingFocusType focus, string title, string detail)
        {
            var isSelected = selected != null && selected.trainingFocus == focus;
            var card = RuntimeUiPrefabCatalog.InstantiateTrainingFacilityCard(parent);
            card.gameObject.name = "TrainingFacility_" + SafeObjectName(title);
            card.background.color = isSelected ? RuntimeUiTheme.SurfaceSelected : RuntimeUiTheme.Panelize(RuntimeUiTheme.TonePanel((int)focus));
            card.layoutElement.minHeight = RuntimeUiTheme.TrainingFacilityCardHeight;
            card.layoutElement.flexibleWidth = 1f;
            ClearChildren(card.iconRoot);
            AddUguiSmallIcon(card.iconRoot, artAssets.GetTrainingIcon(focus), 48f);
            SetBoundText(card.titleText, isSelected ? title + " *" : title, 15, RuntimeUiTheme.TextPrimary, FontStyle.Bold, TextAnchor.MiddleLeft);
            SetBoundText(card.detailText, detail, 12, RuntimeUiTheme.TextSecondary, FontStyle.Bold, TextAnchor.UpperLeft);
            ConfigureBoundActionButton(card.actionButton, card.actionBackground, card.actionLabel, "设为方向", true, delegate
            {
                if (selected != null)
                {
                    SetTrainingFocus(selected, focus);
                }
            });
            return card.rectTransform;
        }

        private RuntimeUiTeamEditorPanelPrefab AddUguiTeamEditorPanelPrefab(RectTransform parent, ManagedTeam selectedTeam)
        {
            var panel = RuntimeUiPrefabCatalog.InstantiateTeamEditorPanel(parent);
            panel.gameObject.name = "TeamEditorPanel_" + SafeObjectName(selectedTeam.teamName);
            panel.background.color = RuntimeUiTheme.PanelizeStrong(VisualPanelStrong);
            panel.layoutElement.minHeight = RuntimeUiTheme.TeamEditorPanelHeight;
            panel.layoutElement.flexibleWidth = 1f;
            SetBoundText(panel.titleText, "编成：" + selectedTeam.teamName + " / " + DescribeTeamAction(selectedTeam.actionType), 20, RuntimeUiTheme.TextPrimary, FontStyle.Bold, TextAnchor.MiddleLeft);
            SetBoundText(panel.candidateTitleText, "可编入选手", 18, RuntimeUiTheme.TextPrimary, FontStyle.Bold, TextAnchor.MiddleLeft);
            ClearChildren(panel.rosterRoot);
            ClearChildren(panel.actionRoot);
            ClearChildren(panel.candidateRoot);
            ClearChildren(panel.activityRoot);
            return panel;
        }

        private RectTransform AddUguiTeamCandidateItemPrefab(RectTransform parent, ManagedTeam selectedTeam, PlayerData player)
        {
            var alreadyInTeam = selectedTeam.playerIds.Contains(player.playerId);
            var item = RuntimeUiPrefabCatalog.InstantiateTeamCandidateItem(parent);
            item.gameObject.name = "TeamCandidate_" + SafeObjectName(player.displayName);
            item.background.color = alreadyInTeam ? RuntimeUiTheme.SurfaceSelected : RuntimeUiTheme.Panelize(VisualPanel);
            item.layoutElement.minHeight = RuntimeUiTheme.TeamCandidateItemHeight;
            item.layoutElement.flexibleWidth = 1f;
            ClearChildren(item.portraitRoot);
            AddUguiPortrait(item.portraitRoot, player, 42f, 42f);
            SetBoundText(item.nameText, player.displayName, 14, RuntimeUiTheme.TextPrimary, FontStyle.Bold, TextAnchor.MiddleLeft);
            SetBoundText(item.metaText, DescribeRole(PlayerAttributeUtility.GetActiveRole(player)) + " / " + GetRarityLabel(player.rarity), 12, VisualMuted, FontStyle.Bold, TextAnchor.MiddleLeft);
            ConfigureBoundActionButton(item.actionButton, item.actionBackground, item.actionLabel, alreadyInTeam ? "已在队中" : "加入", !alreadyInTeam, delegate
            {
                AddPlayerToSelectedTeam(player);
            });
            return item.rectTransform;
        }

        private void ConfigureBoundActionButton(Button button, Image background, Text label, string text, bool interactable, System.Action action)
        {
            RuntimeUiPrefabGuard.Require(button, "UI_DynamicItem", "actionButton");
            RuntimeUiPrefabGuard.Require(background, "UI_DynamicItem", "actionBackground");
            RuntimeUiPrefabGuard.Require(label, "UI_DynamicItem", "actionLabel");
            button.targetGraphic = background;
            button.interactable = interactable;
            button.onClick.RemoveAllListeners();
            if (interactable)
            {
                button.onClick.AddListener(delegate
                {
                    action();
                    MarkUguiDirty();
                });
            }

            background.color = RuntimeUiTheme.ButtonBackground(text);
            var outline = background.GetComponent<Outline>();
            if (outline != null)
            {
                outline.effectColor = RuntimeUiTheme.ButtonStroke(text);
            }

            SetBoundText(label, text, 13, RuntimeUiTheme.TextPrimary, FontStyle.Bold, TextAnchor.MiddleCenter);
        }

        private void SetBoundText(Text label, string text, int fontSize, Color color, FontStyle style, TextAnchor alignment)
        {
            label.font = uguiFont;
            label.text = text;
            label.fontSize = fontSize;
            label.fontStyle = style;
            label.color = color;
            label.alignment = alignment;
            label.supportRichText = true;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Overflow;
        }
    }
}

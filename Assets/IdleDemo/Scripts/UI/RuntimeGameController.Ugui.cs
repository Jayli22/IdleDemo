using System.Collections.Generic;
using IdleDemo.Club;
using IdleDemo.Data;
using IdleDemo.MatchReport;
using IdleDemo.Simulation;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        private void BuildUgui()
        {
            TryBuildUguiFromPrefab();
        }

        private void BuildUguiDebugMenu(RectTransform root)
        {
            var debugPanel = AddUguiDebugMenuPrefab(root);
            uguiDebugMenu = debugPanel.rectTransform;
            ConfigureUguiAnchoredRect(uguiDebugMenu, "DebugMenu", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-598f, -362f), new Vector2(-366f, -54f));
            uguiDebugMenu.gameObject.SetActive(debugMenuOpen);

            AddUguiButtonRow(debugPanel.actionRoot,
                new ButtonSpec("立即挂机", DebugRunIdleTick),
                new ButtonSpec("刷新大赛", RefreshMajorTournamentNow));
            AddUguiButtonRow(debugPanel.actionRoot,
                new ButtonSpec("资金 +10000", delegate { AddDebugResource("资金", 10000, delegate { club.funds += 10000; }); }),
                new ButtonSpec("声望 +100", delegate { AddDebugResource("声望", 100, delegate { club.reputation += 100; }); }));
            AddUguiButtonRow(debugPanel.actionRoot,
                new ButtonSpec("粉丝 +1000", delegate { AddDebugResource("粉丝", 1000, delegate { club.fans += 1000; }); }),
                new ButtonSpec("训练点 +10", delegate { AddDebugResource("训练点", 10, delegate { club.trainingPoints += 10; }); }));
            AddUguiButtonRow(debugPanel.actionRoot,
                new ButtonSpec("数据点 +10", delegate { AddDebugResource("数据点", 10, delegate { club.dataPoints += 10; }); }),
                new ButtonSpec("试训券 +10", delegate { AddDebugResource("试训券", 10, delegate { club.tryoutTickets += 10; }); }));
            AddUguiButtonRow(debugPanel.actionRoot,
                new ButtonSpec("友情点 +10", delegate { AddDebugResource("友情点", 10, delegate { club.friendshipPoints += 10; }); }),
                new ButtonSpec("关闭菜单", ToggleDebugMenu));
        }

        private void ToggleDebugMenu()
        {
            debugMenuOpen = !debugMenuOpen;
            if (uguiDebugMenu != null)
            {
                uguiDebugMenu.gameObject.SetActive(debugMenuOpen);
                uguiDebugMenu.SetAsLastSibling();
            }
        }

        private void DebugRunIdleTick()
        {
            ProcessIdleActionTick();
            idleTickTimer = 0f;
            AddLog("Debug：已立即执行一次队伍挂机结算。");
        }

        private void AddDebugResource(string label, int amount, System.Action apply)
        {
            apply();
            AddLog("Debug：" + label + " +" + amount + "。");
        }

        private void RefreshUguiTimeFlow()
        {
            if (uguiCanvas == null || uguiTimeTitle == null)
            {
                return;
            }

            uguiTimeTitle.text = "时间流逝" + GetFlowDots() + "  Tick " + IdleTickIntervalSeconds.ToString("0") + "秒/次";
            if (uguiTopClubText != null)
            {
                uguiTopClubText.text = club.clubName + "  Lv." + club.clubLevel + "  评级 " + GetClubRating();
            }

            if (uguiTopResourceText != null)
            {
                uguiTopResourceText.text = "资金 " + club.funds + "  声望 " + club.reputation + "  粉丝 " + club.fans
                                           + "\n训练 " + club.trainingPoints + "  数据 " + club.dataPoints + "  试训券 " + club.tryoutTickets;
            }
            uguiIdleText.text = "下次挂机结算 " + GetIdleTickRemainingSeconds().ToString("0.0") + "秒";
            uguiIdleFill.fillAmount = Mathf.Clamp01(idleTickTimer / IdleTickIntervalSeconds);
            uguiTournamentText.text = majorTournamentAvailable
                ? "大型比赛 S" + majorTournamentSeason + " 已开放"
                : "大赛刷新 " + GetMajorTournamentRemainingSeconds().ToString("0.0") + "秒";
            uguiTournamentFill.fillAmount = majorTournamentAvailable ? 1f : Mathf.Clamp01(majorTournamentTimer / MajorTournamentIntervalSeconds);
            uguiTournamentFill.color = majorTournamentAvailable ? RuntimeUiTheme.AccentGold : RuntimeUiTheme.AccentCyan;
        }

#if !IDLEDEMO_LEGACY_ONGUI
        private static string GetFlowDots()
        {
            var count = 1 + ((int)(Time.unscaledTime * 2f) % 3);
            return new string('.', count);
        }
#endif

        private void RebuildUguiPage()
        {
            if (uguiCanvas == null)
            {
                return;
            }

            realtimeBattleDynamicRoot = null;
            ClearChildren(uguiContentRoot);
            ClearChildren(uguiActionRoot);
            ClearChildren(uguiModalRoot);
            if (uguiActionRoot != null)
            {
                uguiActionRoot.gameObject.SetActive(false);
            }

            RefreshNavButtonStyles();
            BuildUguiContent();
            UpdateIdleBaseScene();
            BuildShareModal();
            uguiDirty = false;
        }

    }
}

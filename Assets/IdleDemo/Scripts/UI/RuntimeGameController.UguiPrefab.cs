using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        private bool TryBuildUguiFromPrefab()
        {
            uguiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            EnsureUguiEventSystem();

            var shell = RuntimeUiPrefabCatalog.InstantiateShell();
            if (shell == null || shell.root == null || shell.contentRoot == null || shell.actionRoot == null || shell.modalRoot == null)
            {
                throw new System.InvalidOperationException("UI_AppShell prefab binding is incomplete.");
            }

            uguiCanvas = shell.GetComponent<Canvas>();
            uguiTopClubText = shell.clubText;
            uguiTopResourceText = shell.resourceText;
            uguiTimeTitle = shell.timeTitle;
            uguiIdleText = shell.idleText;
            uguiTournamentText = shell.tournamentText;
            uguiDebugButton = shell.debugButton;
            uguiHomeButton = shell.homeButton;
            uguiRecruitButton = shell.recruitButton;
            uguiPlayersButton = shell.playersButton;
            uguiTeamsButton = shell.teamsButton;
            uguiTrainingButton = shell.trainingButton;
            uguiMatchButton = shell.matchButton;
            uguiShowcaseButton = shell.showcaseButton;
            uguiQuestionsButton = shell.questionsButton;
            uguiIdleFill = shell.idleFill;
            uguiTournamentFill = shell.tournamentFill;
            uguiContentRoot = shell.contentRoot;
            uguiActionRoot = shell.actionRoot;
            uguiActionRoot.gameObject.SetActive(false);
            uguiModalRoot = shell.modalRoot;
            uguiToastRoot = shell.toastRoot;

            ConfigurePlayerModeShell(shell);

            if (IsDeveloperUiEnabled())
            {
                BindButton(shell.debugButton, ToggleDebugMenu, true);
            }

            BindNavButton(shell.homeButton, Page.Home);
            BindNavButton(shell.recruitButton, Page.Recruit);
            BindNavButton(shell.playersButton, Page.Players);
            BindNavButton(shell.teamsButton, Page.Teams);
            BindNavButton(shell.trainingButton, Page.Training);
            BindNavButton(shell.matchButton, Page.Match);
            BindNavButton(shell.showcaseButton, Page.Showcase);

            RefreshNavButtonStyles();
            if (IsDeveloperUiEnabled())
            {
                BuildUguiDebugMenu(shell.root);
            }

            uguiDirty = true;
            return true;
        }

        private void ConfigurePlayerModeShell(RuntimeUiShellPrefab shell)
        {
            RenameShellButton(shell.homeButton, "首页");
            RenameShellButton(shell.recruitButton, "招募");
            RenameShellButton(shell.playersButton, "选手培养");
            RenameShellButton(shell.teamsButton, "队伍编成");
            RenameShellButton(shell.trainingButton, "训练");
            RenameShellButton(shell.matchButton, "赛事战报");
            RenameShellButton(shell.showcaseButton, "分享");
            RenameShellButton(shell.questionsButton, "待确认");

            var developerUiEnabled = IsDeveloperUiEnabled();
            SetShellButtonVisible(shell.debugButton, developerUiEnabled);
            SetShellButtonVisible(shell.recruitButton, false);
            SetShellButtonVisible(shell.trainingButton, developerUiEnabled);
            SetShellButtonVisible(shell.showcaseButton, true);
            SetShellButtonVisible(shell.questionsButton, false);
        }

        private static void RenameShellButton(Button button, string label)
        {
            if (button == null)
            {
                return;
            }

            var text = button.GetComponentInChildren<Text>(true);
            if (text != null)
            {
                text.text = label;
            }
        }

        private static void SetShellButtonVisible(Button button, bool visible)
        {
            if (button != null)
            {
                button.gameObject.SetActive(visible);
            }
        }

        private bool IsDeveloperUiEnabled()
        {
            if (ShowDeveloperUiByDefault)
            {
                return true;
            }

            var commandLine = System.Environment.CommandLine;
            return !string.IsNullOrEmpty(commandLine) && commandLine.Contains("-devUi");
        }

        private void EnsureUguiEventSystem()
        {
            if (EventSystem.current != null)
            {
                return;
            }

            RuntimeUiPrefabCatalog.InstantiateEventSystem();
        }

        private void BindNavButton(Button button, Page page)
        {
            BindButton(button, delegate
            {
                currentPage = page;
                if (page == Page.Match && reportModeOpen && lastReport == null)
                {
                    reportModeOpen = false;
                }

                scrollPosition = Vector2.zero;
            }, true);
        }

        private void BindButton(Button button, System.Action action, bool markDirty)
        {
            if (button == null || action == null || !button.gameObject.activeSelf)
            {
                return;
            }

            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(delegate
            {
                action();
                if (markDirty)
                {
                    MarkUguiDirty();
                }
            });
        }

        private void RefreshNavButtonStyles()
        {
            StyleNavButton(uguiHomeButton, Page.Home);
            StyleNavButton(uguiRecruitButton, Page.Recruit);
            StyleNavButton(uguiPlayersButton, Page.Players);
            StyleNavButton(uguiTeamsButton, Page.Teams);
            StyleNavButton(uguiTrainingButton, Page.Training);
            StyleNavButton(uguiMatchButton, Page.Match);
            StyleNavButton(uguiShowcaseButton, Page.Showcase);
            StyleNavButton(uguiQuestionsButton, Page.Questions);
        }

        private void StyleNavButton(Button button, Page page)
        {
            if (button == null || !button.gameObject.activeSelf)
            {
                return;
            }

            var image = button.targetGraphic as Image;
            if (image != null)
            {
                image.color = currentPage == page ? RuntimeUiTheme.ButtonPrimary : RuntimeUiTheme.ButtonSurface;
                var outline = image.GetComponent<Outline>();
                if (outline != null)
                {
                    outline.effectColor = currentPage == page ? RuntimeUiTheme.GoldStroke : RuntimeUiTheme.Stroke;
                }
            }
        }
    }
}

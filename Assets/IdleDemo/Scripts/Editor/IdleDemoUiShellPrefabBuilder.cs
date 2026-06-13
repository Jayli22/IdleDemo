using IdleDemo.UI;
using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.EditorTools
{
    public static partial class IdleDemoUiPrefabBuilder
    {
        private static GameObject CreateAppShellPrefab()
        {
            var root = CreateRect("UI_AppShell");
            var canvas = root.gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = root.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            root.gameObject.AddComponent<GraphicRaycaster>();
            AddImage(root, RuntimeUiTheme.AppBackground);

            var top = CreateRect("TopBar", root, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(18f, -116f), new Vector2(-18f, -8f));
            var topImage = AddImage(top, RuntimeUiTheme.ShellSurface);
            ApplyGraphicTreatment(topImage, RuntimeUiTheme.Stroke);

            var clubText = AddText(top, "ClubText", string.Empty, 23, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            clubText.rectTransform.anchorMin = new Vector2(0f, 1f);
            clubText.rectTransform.anchorMax = new Vector2(0f, 1f);
            clubText.rectTransform.pivot = new Vector2(0f, 1f);
            clubText.rectTransform.anchoredPosition = new Vector2(14f, -7f);
            clubText.rectTransform.sizeDelta = new Vector2(500f, 28f);

            var resourceText = AddText(top, "ResourceText", string.Empty, 14, RuntimeUiTheme.TextSecondary, FontStyle.Bold);
            resourceText.alignment = TextAnchor.UpperRight;
            resourceText.rectTransform.anchorMin = new Vector2(1f, 1f);
            resourceText.rectTransform.anchorMax = new Vector2(1f, 1f);
            resourceText.rectTransform.pivot = new Vector2(1f, 1f);
            resourceText.rectTransform.anchoredPosition = new Vector2(-500f, -8f);
            resourceText.rectTransform.sizeDelta = new Vector2(390f, 42f);

            var debugButton = CreateShellButton(top, "Debug 菜单", 14);
            ConfigureAbsoluteButton(debugButton, new Vector2(-348f, -8f), new Vector2(145f, 30f));

            var nav = CreateHorizontalGroup("Navigation", top, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(12f, -62f), new Vector2(-12f, -34f), 6f);
            var homeButton = CreateShellButton(nav, "俱乐部", 15);
            var recruitButton = CreateShellButton(nav, "招募", 15);
            var playersButton = CreateShellButton(nav, "选手", 15);
            var teamsButton = CreateShellButton(nav, "队伍", 15);
            var trainingButton = CreateShellButton(nav, "训练", 15);
            var matchButton = CreateShellButton(nav, "赛事", 15);
            var showcaseButton = CreateShellButton(nav, "分享", 15);
            var questionsButton = CreateShellButton(nav, "待确认", 15);

            var timePanel = CreateRect("TimeFlow", top, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(12f, 6f), new Vector2(-12f, 31f));
            var timeImage = AddImage(timePanel, RuntimeUiTheme.SurfaceInset);
            ApplyGraphicTreatment(timeImage, RuntimeUiTheme.WithAlpha(RuntimeUiTheme.AccentCyan, 0.28f));
            var timeTitle = AddText(timePanel, "TimeTitle", string.Empty, 14, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            timeTitle.alignment = TextAnchor.MiddleLeft;
            timeTitle.rectTransform.anchorMin = new Vector2(0f, 0f);
            timeTitle.rectTransform.anchorMax = new Vector2(0.26f, 1f);
            timeTitle.rectTransform.offsetMin = new Vector2(10f, 0f);
            timeTitle.rectTransform.offsetMax = new Vector2(-8f, 0f);
            CreateProgress(timePanel, 0.28f, 0.62f, out var idleText, out var idleFill);
            CreateProgress(timePanel, 0.64f, 0.99f, out var tournamentText, out var tournamentFill);

            var scroll = CreateRect("ContentScroll", root, Vector2.zero, Vector2.one, new Vector2(18f, 18f), new Vector2(-18f, -130f));
            var scrollRect = scroll.gameObject.AddComponent<ScrollRect>();
            scrollRect.horizontal = false;
            var scrollImage = AddImage(scroll, RuntimeUiTheme.WithAlpha(RuntimeUiTheme.AppBackground, 0.74f));
            ApplyGraphicTreatment(scrollImage, RuntimeUiTheme.WithAlpha(RuntimeUiTheme.Stroke, 0.32f));

            var viewport = CreateRect("Viewport", scroll, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            AddImage(viewport, new Color(0f, 0f, 0f, 0.05f));
            viewport.gameObject.AddComponent<Mask>().showMaskGraphic = false;
            scrollRect.viewport = viewport;

            var content = CreateVerticalGroup("Content", viewport, Vector2.up, Vector2.one, new Vector2(10f, 0f), new Vector2(-10f, 0f), RuntimeUiTheme.PageSpacing);
            content.pivot = new Vector2(0.5f, 1f);
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            scrollRect.content = content;

            var actions = CreateRect("Actions", root, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);
            actions.gameObject.SetActive(false);

            var modalRoot = CreateRect("ModalRoot", root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var toastRoot = CreateRect("ToastRoot", root, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-330f, -300f), new Vector2(330f, -140f));
            var toastGroup = toastRoot.gameObject.AddComponent<CanvasGroup>();
            toastGroup.interactable = false;
            toastGroup.blocksRaycasts = false;
            toastRoot.SetAsLastSibling();
            modalRoot.SetAsLastSibling();

            var binding = root.gameObject.AddComponent<RuntimeUiShellPrefab>();
            binding.root = root;
            binding.clubText = clubText;
            binding.resourceText = resourceText;
            binding.debugButton = debugButton;
            binding.homeButton = homeButton;
            binding.recruitButton = recruitButton;
            binding.playersButton = playersButton;
            binding.teamsButton = teamsButton;
            binding.trainingButton = trainingButton;
            binding.matchButton = matchButton;
            binding.showcaseButton = showcaseButton;
            binding.questionsButton = questionsButton;
            binding.timeTitle = timeTitle;
            binding.idleText = idleText;
            binding.tournamentText = tournamentText;
            binding.idleFill = idleFill;
            binding.tournamentFill = tournamentFill;
            binding.contentRoot = content;
            binding.actionRoot = actions;
            binding.modalRoot = modalRoot;
            binding.toastRoot = toastRoot;
            return root.gameObject;
        }
    }
}

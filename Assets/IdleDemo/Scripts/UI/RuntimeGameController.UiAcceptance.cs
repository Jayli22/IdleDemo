using System.Collections.Generic;
using IdleDemo.Data;
using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        internal readonly struct UiAcceptanceResult
        {
            public readonly string pageName;
            public readonly int contentChildren;
            public readonly int heroCount;
            public readonly int textCount;
            public readonly int buttonCount;
            public readonly int imageCount;
            public readonly int flatBlockCount;
            public readonly List<string> issues;

            public UiAcceptanceResult(
                string pageName,
                int contentChildren,
                int heroCount,
                int textCount,
                int buttonCount,
                int imageCount,
                int flatBlockCount,
                List<string> issues)
            {
                this.pageName = pageName;
                this.contentChildren = contentChildren;
                this.heroCount = heroCount;
                this.textCount = textCount;
                this.buttonCount = buttonCount;
                this.imageCount = imageCount;
                this.flatBlockCount = flatBlockCount;
                this.issues = issues;
            }

            public bool passed
            {
                get { return issues == null || issues.Count == 0; }
            }
        }

        internal IReadOnlyList<string> GetUiAcceptancePageNames()
        {
            return new[]
            {
                "Home",
                "Recruit",
                "Players",
                "Training",
                "Teams",
                "MatchConfig",
                "Showcase",
                "ReportOverview",
                "ReportRealtime",
                "ReportBattlefield"
            };
        }

        internal void PrepareUiAcceptanceScenario()
        {
            EnsureTeams();
            AutoFillSelectedTeam();
            club.tryoutTickets = Mathf.Max(club.tryoutTickets, 3);
            club.dataPoints = Mathf.Max(club.dataPoints, 6);
            club.funds = Mathf.Max(club.funds, 1200);
            RefreshRecruitOffers();
            RefreshMajorTournamentNow();
            selectedTactic = TacticType.Balanced;
            selectedLoot = LootPreferenceType.Balanced;
            selectedMidMatchDecision = MidMatchDecisionType.HoldEdge;
            ResetSelectedTeamRolesToRecommended();
            PlayMatchSynchronouslyForAutomation();
            currentPage = Page.Home;
            selectedReportTab = ReportTab.Overview;
            MarkUguiDirty();
        }

        internal List<string> RunUiAcceptanceNavigationChecks()
        {
            var issues = new List<string>();
            CheckUiAcceptanceNavButton("首页", uguiHomeButton, Page.Home, issues);
            if (uguiRecruitButton != null && uguiRecruitButton.gameObject.activeSelf)
            {
                CheckUiAcceptanceNavButton("招募", uguiRecruitButton, Page.Recruit, issues);
            }
            CheckUiAcceptanceNavButton("选手培养", uguiPlayersButton, Page.Players, issues);
            CheckUiAcceptanceNavButton("队伍编成", uguiTeamsButton, Page.Teams, issues);
            CheckUiAcceptanceNavButton("训练", uguiTrainingButton, Page.Training, issues);
            CheckUiAcceptanceNavButton("赛事战报", uguiMatchButton, Page.Match, issues);
            CheckUiAcceptanceNavButton("分享", uguiShowcaseButton, Page.Showcase, issues);

            if (uguiQuestionsButton != null && uguiQuestionsButton.gameObject.activeSelf)
            {
                issues.Add("待确认入口 should stay hidden from the visible development nav.");
            }

            if (IsDeveloperUiEnabled())
            {
                if (uguiDebugButton == null || !uguiDebugButton.gameObject.activeSelf)
                {
                    issues.Add("Debug button is not visible while developer UI is enabled.");
                }
                else
                {
                    debugMenuOpen = false;
                    if (uguiDebugMenu != null)
                    {
                        uguiDebugMenu.gameObject.SetActive(false);
                    }

                    uguiDebugButton.onClick.Invoke();
                    if (!debugMenuOpen || uguiDebugMenu == null || !uguiDebugMenu.gameObject.activeSelf)
                    {
                        issues.Add("Debug button did not open the debug menu.");
                    }

                    uguiDebugButton.onClick.Invoke();
                }
            }

            currentPage = Page.Home;
            reportModeOpen = false;
            MarkUguiDirty();
            return issues;
        }

        internal UiAcceptanceResult OpenAndInspectUiAcceptancePage(string pageName)
        {
            ClearUiAcceptanceTransientOverlays();
            switch (pageName)
            {
                case "Recruit":
                    currentPage = Page.Recruit;
                    break;
                case "Players":
                    currentPage = Page.Players;
                    break;
                case "Teams":
                    currentPage = Page.Teams;
                    break;
                case "Training":
                    currentPage = Page.Training;
                    break;
                case "MatchConfig":
                    currentPage = Page.Match;
                    reportModeOpen = false;
                    selectedReportTab = ReportTab.Overview;
                    break;
                case "MatchOverview":
                case "ReportOverview":
                    currentPage = Page.Match;
                    reportModeOpen = true;
                    selectedReportTab = ReportTab.Overview;
                    break;
                case "MatchRealtime":
                case "ReportRealtime":
                    currentPage = Page.Match;
                    reportModeOpen = true;
                    selectedReportTab = ReportTab.Realtime;
                    realtimeBattleActive = false;
                    realtimeBattlePlaybackTime = 0f;
                    realtimeBattleSnapshotIndex = 0;
                    break;
                case "MatchBattlefield":
                case "ReportBattlefield":
                    currentPage = Page.Match;
                    reportModeOpen = true;
                    selectedReportTab = ReportTab.Battlefield;
                    break;
                case "Showcase":
                    currentPage = Page.Showcase;
                    break;
                case "Questions":
                    currentPage = Page.Questions;
                    break;
                default:
                    currentPage = Page.Home;
                    break;
            }

            RebuildUguiPage();
            RefreshUguiTimeFlow();
            Canvas.ForceUpdateCanvases();
            if (uguiContentRoot != null)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(uguiContentRoot);
            }

            if (uguiActionRoot != null)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(uguiActionRoot);
            }

            return InspectUiAcceptancePage(pageName);
        }

        private void CheckUiAcceptanceNavButton(string label, Button button, Page expectedPage, List<string> issues)
        {
            if (button == null)
            {
                issues.Add(label + " nav button is missing.");
                return;
            }

            if (!button.gameObject.activeSelf)
            {
                issues.Add(label + " nav button is hidden.");
                return;
            }

            button.onClick.Invoke();
            if (currentPage != expectedPage)
            {
                issues.Add(label + " nav button did not route to " + expectedPage + ".");
            }
        }

        private static Transform FindUiAcceptanceChild(Transform root, string childName)
        {
            if (root == null)
            {
                return null;
            }

            var children = root.GetComponentsInChildren<Transform>(true);
            for (var i = 0; i < children.Length; i++)
            {
                if (children[i].name == childName)
                {
                    return children[i];
                }
            }

            return null;
        }

        internal void ClearUiAcceptanceTransientOverlays()
        {
            for (var i = toastItems.Count - 1; i >= 0; i--)
            {
                if (toastItems[i].rect != null)
                {
                    Destroy(toastItems[i].rect.gameObject);
                }
            }

            toastItems.Clear();
            if (uguiToastRoot != null)
            {
                ClearChildren(uguiToastRoot);
            }
        }

        private UiAcceptanceResult InspectUiAcceptancePage(string pageName)
        {
            var issues = new List<string>();
            if (uguiCanvas == null)
            {
                issues.Add("UGUI canvas is missing.");
            }

            if (uguiContentRoot == null)
            {
                issues.Add("Content root is missing.");
                return new UiAcceptanceResult(pageName, 0, 0, 0, 0, 0, 0, issues);
            }

            if (uguiActionRoot == null)
            {
                issues.Add("Action root is missing.");
            }

            var contentChildren = CountActiveDirectChildren(uguiContentRoot);
            var heroCount = CountActiveComponents<RuntimeUiArtHeroPrefab>(uguiContentRoot) + CountActiveComponents<RuntimeUiPagePrefab>(uguiContentRoot);
            var textCount = CountNonEmptyTexts(uguiContentRoot) + CountNonEmptyTexts(uguiActionRoot);
            var buttonCount = CountActiveComponents<Button>(uguiContentRoot) + CountActiveComponents<Button>(uguiActionRoot);
            var imageCount = CountActiveComponents<Image>(uguiContentRoot);
            var flatBlockCount = CountLargeFlatBlocks(uguiContentRoot);

            if (contentChildren <= 0)
            {
                issues.Add("Page has no content children.");
            }

            if (heroCount <= 0)
            {
                issues.Add("Page is missing the art hero first-viewport signal.");
            }

            if (textCount < 4)
            {
                issues.Add("Page has too little readable UI text.");
            }

            if (buttonCount <= 0)
            {
                issues.Add("Page has no actionable buttons.");
            }

            if (imageCount < 4)
            {
                issues.Add("Page has too few visual/image elements.");
            }

            if (flatBlockCount > 3)
            {
                issues.Add("Page still contains too many large flat color blocks: " + flatBlockCount);
            }

            var textLimit = GetUiAcceptanceTextLimit(pageName);
            if (textCount > textLimit)
            {
                issues.Add("Page has too much default text: " + textCount + "/" + textLimit);
            }

            var buttonLimit = GetUiAcceptanceButtonLimit(pageName);
            if (buttonCount > buttonLimit)
            {
                issues.Add("Page has too many default buttons: " + buttonCount + "/" + buttonLimit);
            }

            ValidateButtons(uguiContentRoot, issues);
            ValidateButtons(uguiActionRoot, issues);
            ValidateHeroSize(uguiContentRoot, issues);
            ValidatePagePrefabUsage(pageName, uguiContentRoot, issues);
            ValidateDynamicItemPrefabUsage(pageName, uguiContentRoot, issues);
            if (pageName == "Home")
            {
                ValidateHomeIdleBaseStructure(uguiContentRoot, issues);
            }

            return new UiAcceptanceResult(pageName, contentChildren, heroCount, textCount, buttonCount, imageCount, flatBlockCount, issues);
        }

        private static int GetUiAcceptanceTextLimit(string pageName)
        {
            switch (pageName)
            {
                case "Home":
                    return 85;
                case "Recruit":
                    return 56;
                case "Players":
                    return 82;
                case "Teams":
                    return 82;
                case "MatchConfig":
                    return 96;
                case "ReportOverview":
                    return 118;
                case "ReportRealtime":
                    return 180;
                case "ReportBattlefield":
                    return 180;
                default:
                    return 120;
            }
        }

        private static int GetUiAcceptanceButtonLimit(string pageName)
        {
            switch (pageName)
            {
                case "Home":
                    return 12;
                case "Recruit":
                    return 8;
                case "Players":
                    return 18;
                case "Teams":
                    return 18;
                case "MatchConfig":
                    return 20;
                case "ReportOverview":
                    return 10;
                case "ReportRealtime":
                    return 12;
                case "ReportBattlefield":
                    return 12;
                default:
                    return 16;
            }
        }

        private static int CountActiveDirectChildren(Transform parent)
        {
            if (parent == null)
            {
                return 0;
            }

            var count = 0;
            for (var i = 0; i < parent.childCount; i++)
            {
                if (parent.GetChild(i).gameObject.activeInHierarchy)
                {
                    count++;
                }
            }

            return count;
        }

        private static int CountNonEmptyTexts(Transform parent)
        {
            if (parent == null)
            {
                return 0;
            }

            var count = 0;
            var labels = parent.GetComponentsInChildren<Text>(true);
            for (var i = 0; i < labels.Length; i++)
            {
                if (labels[i].gameObject.activeInHierarchy
                    && !IsMapMarkerText(labels[i])
                    && !string.IsNullOrWhiteSpace(labels[i].text))
                {
                    count++;
                }
            }

            return count;
        }

        private static bool IsMapMarkerText(Text label)
        {
            return label.GetComponentInParent<RuntimeUiMapMarkerPrefab>() != null
                   || label.GetComponentInParent<RuntimeUiRealtimeMemberMarkerPrefab>() != null;
        }

        private static int CountActiveComponents<T>(Transform parent) where T : Component
        {
            if (parent == null)
            {
                return 0;
            }

            var count = 0;
            var components = parent.GetComponentsInChildren<T>(true);
            for (var i = 0; i < components.Length; i++)
            {
                if (components[i].gameObject.activeInHierarchy)
                {
                    count++;
                }
            }

            return count;
        }

        private static void ValidatePagePrefabUsage(string pageName, RectTransform root, List<string> issues)
        {
            var expectedPrefabName = GetExpectedPagePrefabName(pageName);
            if (string.IsNullOrEmpty(expectedPrefabName))
            {
                return;
            }

            var expectedRoot = FindUiAcceptanceChild(root, expectedPrefabName);
            if (expectedRoot == null || expectedRoot.GetComponent<RuntimeUiPagePrefab>() == null)
            {
                issues.Add(pageName + " must use " + expectedPrefabName + " instead of runtime-built page shell.");
            }

        }

        private static string GetExpectedPagePrefabName(string pageName)
        {
            switch (pageName)
            {
                case "Home":
                    return "UI_Page_Home";
                case "Recruit":
                    return "UI_Page_Recruit";
                case "Players":
                    return "UI_Page_Players";
                case "Teams":
                    return "UI_Page_Teams";
                case "Training":
                    return "UI_Page_Training";
                case "MatchConfig":
                case "ReportOverview":
                case "ReportRealtime":
                case "ReportBattlefield":
                    return "UI_Page_Match";
                case "Showcase":
                    return "UI_Page_Showcase";
                default:
                    return null;
            }
        }

        private void ValidateDynamicItemPrefabUsage(string pageName, RectTransform root, List<string> issues)
        {
            if (pageName == "Home" && CountActiveComponents<RuntimeUiHomeTeamStatusPanelPrefab>(root) <= 0)
            {
                issues.Add("Home must use UI_HomeTeamStatusPanel for main team section.");
            }

            if (pageName == "Home" && CountActiveComponents<RuntimeUiHomePrimaryActionPanelPrefab>(root) <= 0)
            {
                issues.Add("Home must use UI_HomePrimaryActionPanel for primary action section.");
            }

            if (pageName == "Recruit" && CountActiveComponents<RuntimeUiRecruitResourcePanelPrefab>(root) <= 0)
            {
                issues.Add("Recruit must use UI_RecruitResourcePanel for resource section.");
            }

            if (pageName == "Training" && CountActiveComponents<RuntimeUiTrainingFacilityPanelPrefab>(root) <= 0)
            {
                issues.Add("Training must use UI_TrainingFacilityPanel for facility section.");
            }

            if (pageName == "Training" && CountActiveComponents<RuntimeUiTrainingFacilityCardPrefab>(root) <= 0)
            {
                issues.Add("Training must use UI_TrainingFacilityCard for facility items.");
            }

            if (pageName == "Teams" && CountActiveComponents<RuntimeUiTeamEditorPanelPrefab>(root) <= 0)
            {
                issues.Add("Teams must use UI_TeamEditorPanel for editor section.");
            }

            if (pageName == "Teams" && CountActiveComponents<RuntimeUiTeamCandidateItemPrefab>(root) <= 0)
            {
                issues.Add("Teams must use UI_TeamCandidateItem for candidate rows.");
            }

            if (pageName == "MatchConfig" && CountActiveComponents<RuntimeUiMatchLineupPanelPrefab>(root) <= 0)
            {
                issues.Add("MatchConfig must use UI_MatchLineupPanel for lineup section.");
            }

            if (pageName == "Showcase" && CountActiveComponents<RuntimeUiShareActionPanelPrefab>(root) <= 0)
            {
                issues.Add("Showcase must use UI_ShareActionPanel for share actions.");
            }

            if ((pageName == "ReportRealtime" || pageName == "ReportBattlefield") && CountActiveComponents<RuntimeUiReportPlaybackControlsPrefab>(root) <= 0)
            {
                issues.Add(pageName + " must use UI_ReportPlaybackControls for playback buttons.");
            }

            if (pageName == "ReportRealtime" && CountActiveObjectsContaining(root, "RealtimeTile_") < 1)
            {
                issues.Add("ReportRealtime must render the 64x64 realtime tile terrain texture layer.");
            }

            if (pageName == "ReportRealtime" && CountActiveObjectsContaining(root, "RealtimeTeamMarker_") < 16)
            {
                issues.Add("ReportRealtime must show all 16 squads at the opening realtime state.");
            }

            if (pageName == "ReportRealtime")
            {
                ValidateRealtimeBattleCachedRefresh(root, issues);
            }
        }

        private static void ValidateHomeIdleBaseStructure(RectTransform root, List<string> issues)
        {
            var sceneObj = FindUiAcceptanceChild(root, "IdleBaseScene");
            if (sceneObj == null)
            {
                issues.Add("Home must contain IdleBaseScene root.");
                return;
            }

            var bgObj = FindUiAcceptanceChild(sceneObj, "Background");
            if (bgObj == null)
            {
                issues.Add("IdleBaseScene must contain Background.");
            }
            else
            {
                var bgImage = bgObj.GetComponent<Image>();
                if (bgImage == null || bgImage.sprite == null)
                {
                    issues.Add("IdleBaseScene Background must have a non-null sprite.");
                }
            }

            var stationTypes = new[] { "AimTraining", "TacticReview", "StaminaRecovery", "MatchPrepare" };
            for (int i = 0; i < stationTypes.Length; i++)
            {
                var stationObj = FindUiAcceptanceChild(sceneObj, "Station_" + stationTypes[i]);
                if (stationObj == null)
                {
                    issues.Add("IdleBaseScene missing Station_" + stationTypes[i] + ".");
                    continue;
                }

                var stationImg = FindUiAcceptanceChild(stationObj, "StationImage");
                if (stationImg == null || stationImg.GetComponent<Image>() == null || stationImg.GetComponent<Image>().sprite == null)
                {
                    issues.Add("Station_" + stationTypes[i] + " StationImage must have a non-null sprite.");
                }

                var actorObj = FindUiAcceptanceChild(stationObj, "Actor");
                if (actorObj == null || FindUiAcceptanceChild(actorObj, "ActorImage") == null)
                {
                    issues.Add("Station_" + stationTypes[i] + " must contain Actor/ActorImage.");
                }

                var highlightObj = FindUiAcceptanceChild(stationObj, "RecommendHighlight");
                if (highlightObj == null)
                {
                    issues.Add("Station_" + stationTypes[i] + " must contain RecommendHighlight.");
                }

                var bubbleObj = FindUiAcceptanceChild(stationObj, "FloatBubble");
                if (bubbleObj == null)
                {
                    issues.Add("Station_" + stationTypes[i] + " must contain FloatBubble.");
                }
            }

            var resourceCapsuleCount = CountActiveComponents<RuntimeUiMetricChipPrefab>(root);
            if (resourceCapsuleCount <= 0)
            {
                issues.Add("Home must show resource capsules for the idle base overview.");
            }
        }

        private void ValidateRealtimeBattleCachedRefresh(RectTransform root, List<string> issues)
        {
            if (lastRealtimeBattle == null || lastRealtimeBattle.snapshots.Count < 2)
            {
                return;
            }

            var firstTile = FindUiAcceptanceChildContaining(root, "RealtimeTile_");
            if (firstTile == null)
            {
                return;
            }

            var originalIndex = realtimeBattleSnapshotIndex;
            realtimeBattleSnapshotIndex = Mathf.Min(lastRealtimeBattle.snapshots.Count - 1, originalIndex + 1);
            RefreshRealtimeBattleDynamicPanel();
            Canvas.ForceUpdateCanvases();
            var refreshedTile = FindUiAcceptanceChildContaining(root, "RealtimeTile_");
            if (!ReferenceEquals(firstTile, refreshedTile))
            {
                issues.Add("ReportRealtime should reuse tile terrain objects during playback refresh.");
            }

            realtimeBattleSnapshotIndex = originalIndex;
            RefreshRealtimeBattleDynamicPanel();
        }

        private static int CountActiveObjectsContaining(RectTransform root, string token)
        {
            var count = 0;
            var transforms = root.GetComponentsInChildren<Transform>(true);
            for (var i = 0; i < transforms.Length; i++)
            {
                if (transforms[i].gameObject.activeInHierarchy && transforms[i].gameObject.name.Contains(token))
                {
                    count++;
                }
            }

            return count;
        }

        private static Transform FindUiAcceptanceChildContaining(RectTransform root, string token)
        {
            if (root == null)
            {
                return null;
            }

            var transforms = root.GetComponentsInChildren<Transform>(true);
            for (var i = 0; i < transforms.Length; i++)
            {
                if (transforms[i].gameObject.activeInHierarchy && transforms[i].gameObject.name.Contains(token))
                {
                    return transforms[i];
                }
            }

            return null;
        }

        private static int CountActiveChildObjectsContaining(RectTransform root, string parentToken, string childToken)
        {
            if (root == null)
            {
                return 0;
            }

            var parent = FindUiAcceptanceChildContaining(root, parentToken);
            if (parent == null)
            {
                return 0;
            }

            var count = 0;
            var transforms = parent.GetComponentsInChildren<Transform>(true);
            for (var i = 0; i < transforms.Length; i++)
            {
                if (transforms[i].gameObject.activeInHierarchy && transforms[i].gameObject.name.Contains(childToken))
                {
                    count++;
                }
            }

            return count;
        }

        private static int CountLargeFlatBlocks(RectTransform root)
        {
            var count = 0;
            var images = root.GetComponentsInChildren<Image>(true);
            for (var i = 0; i < images.Length; i++)
            {
                var image = images[i];
                if (!image.gameObject.activeInHierarchy || image.sprite != null || image.GetComponent<Outline>() != null)
                {
                    continue;
                }

                if (IsAcceptedMapOverlay(image.gameObject.name))
                {
                    continue;
                }

                var rect = image.rectTransform.rect;
                if (rect.width * rect.height > 32000f && image.color.a > 0.74f)
                {
                    count++;
                }
            }

            return count;
        }

        private static bool IsAcceptedMapOverlay(string name)
        {
            return name.Contains("Realtime")
                   || name.Contains("Map")
                   || name.Contains("Island")
                   || name.Contains("Circle")
                   || name.Contains("Grid")
                   || name.Contains("Road")
                   || name.Contains("Bridge")
                   || name.Contains("Tile")
                   || name.Contains("Coast")
                   || name.Contains("Water")
                   || name.Contains("Flight")
                   || name.Contains("Route")
                   || name.Contains("BattlefieldUnit")
                   || name.Contains("Fill")
                   || name.Contains("Frame")
                   || name.Contains("ShareBackdropShade");
        }

        private static void ValidateButtons(Transform root, List<string> issues)
        {
            if (root == null)
            {
                return;
            }

            var buttons = root.GetComponentsInChildren<Button>(true);
            for (var i = 0; i < buttons.Length; i++)
            {
                var button = buttons[i];
                if (!button.gameObject.activeInHierarchy)
                {
                    continue;
                }

                var layout = button.GetComponent<LayoutElement>();
                if (layout != null && layout.minHeight + 0.5f < RuntimeUiTheme.ButtonHeight)
                {
                    issues.Add(button.gameObject.name + " button height is below theme minimum.");
                }

                var image = button.targetGraphic as Image;
                if (image != null && image.GetComponent<Outline>() == null)
                {
                    issues.Add(button.gameObject.name + " button has no outline treatment.");
                }
            }
        }

        private static void ValidateHeroSize(RectTransform root, List<string> issues)
        {
            var heroes = root.GetComponentsInChildren<RuntimeUiArtHeroPrefab>(true);
            for (var i = 0; i < heroes.Length; i++)
            {
                var hero = heroes[i];
                if (!hero.gameObject.activeInHierarchy || hero.rootLayout == null)
                {
                    continue;
                }

                if (hero.rootLayout.minHeight + 0.5f < RuntimeUiTheme.HeroHeight)
                {
                    issues.Add(hero.gameObject.name + " hero height is below theme minimum.");
                }
            }

            var pageHeroes = root.GetComponentsInChildren<RuntimeUiPagePrefab>(true);
            for (var i = 0; i < pageHeroes.Length; i++)
            {
                var hero = pageHeroes[i];
                if (!hero.gameObject.activeInHierarchy || hero.heroLayoutElement == null)
                {
                    continue;
                }

                if (hero.heroLayoutElement.minHeight + 0.5f < RuntimeUiTheme.HeroHeight)
                {
                    issues.Add(hero.gameObject.name + " page hero height is below theme minimum.");
                }
            }
        }
    }
}

using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        private RuntimeUiPagePrefab AddUguiPageLayout(Page page, ArtBackgroundKey background, string eyebrow, string title, string body, string callout)
        {
            RuntimeUiPagePrefab layout;
            switch (page)
            {
                case Page.Home:
                    layout = RuntimeUiPrefabCatalog.InstantiateHomePage(uguiContentRoot);
                    break;
                case Page.Recruit:
                    layout = RuntimeUiPrefabCatalog.InstantiateRecruitPage(uguiContentRoot);
                    break;
                case Page.Players:
                    layout = RuntimeUiPrefabCatalog.InstantiatePlayersPage(uguiContentRoot);
                    break;
                case Page.Teams:
                    layout = RuntimeUiPrefabCatalog.InstantiateTeamsPage(uguiContentRoot);
                    break;
                case Page.Training:
                    layout = RuntimeUiPrefabCatalog.InstantiateTrainingPage(uguiContentRoot);
                    break;
                case Page.Match:
                    layout = RuntimeUiPrefabCatalog.InstantiateMatchPage(uguiContentRoot);
                    break;
                case Page.Showcase:
                    layout = RuntimeUiPrefabCatalog.InstantiateShowcasePage(uguiContentRoot);
                    break;
                default:
                    throw new System.InvalidOperationException("No page prefab registered for " + page + ".");
            }

            BindUguiPageHero(layout, GetUguiPagePrefabName(page), background, eyebrow, title, body, callout);
            return layout;
        }

        private static string GetUguiPagePrefabName(Page page)
        {
            switch (page)
            {
                case Page.Home:
                    return "UI_Page_Home";
                case Page.Recruit:
                    return "UI_Page_Recruit";
                case Page.Players:
                    return "UI_Page_Players";
                case Page.Teams:
                    return "UI_Page_Teams";
                case Page.Training:
                    return "UI_Page_Training";
                case Page.Match:
                    return "UI_Page_Match";
                case Page.Showcase:
                    return "UI_Page_Showcase";
                default:
                    return "UI_Page_" + page;
            }
        }

        private void BindUguiPageHero(RuntimeUiPagePrefab layout, string prefabName, ArtBackgroundKey background, string eyebrow, string title, string body, string callout)
        {
            RuntimeUiPrefabGuard.Require(layout.rectTransform, prefabName, "rectTransform");
            RuntimeUiPrefabGuard.Require(layout.background, prefabName, "background");
            RuntimeUiPrefabGuard.Require(layout.layoutElement, prefabName, "layoutElement");
            var heroBackground = RuntimeUiPrefabGuard.Require(layout.heroBackgroundImage, prefabName, "heroBackgroundImage");
            var heroShade = RuntimeUiPrefabGuard.Require(layout.heroShadeImage, prefabName, "heroShadeImage");
            RuntimeUiPrefabGuard.Require(layout.heroLayoutElement, prefabName, "heroLayoutElement");

            var sprite = artAssets.GetBackgroundSprite(background);
            heroBackground.sprite = sprite;
            heroBackground.color = sprite == null ? RuntimeUiTheme.SurfaceStrong : Color.white;
            heroBackground.preserveAspect = false;
            heroBackground.raycastTarget = false;
            heroShade.color = RuntimeUiTheme.WithAlpha(RuntimeUiTheme.AppBackground, sprite == null ? 0.18f : 0.42f);
            heroShade.raycastTarget = false;

            SetBoundText(RuntimeUiPrefabGuard.Require(layout.heroEyebrowText, prefabName, "heroEyebrowText"), eyebrow, 13, RuntimeUiTheme.AccentCyan, FontStyle.Bold, TextAnchor.MiddleLeft);
            SetBoundText(RuntimeUiPrefabGuard.Require(layout.heroTitleText, prefabName, "heroTitleText"), title, 24, RuntimeUiTheme.TextPrimary, FontStyle.Bold, TextAnchor.MiddleLeft);
            SetBoundText(RuntimeUiPrefabGuard.Require(layout.heroBodyText, prefabName, "heroBodyText"), ShortenVisualText(body, 86), 14, RuntimeUiTheme.TextSecondary, FontStyle.Bold, TextAnchor.UpperLeft);
            SetBoundText(RuntimeUiPrefabGuard.Require(layout.heroCalloutText, prefabName, "heroCalloutText"), ShortenVisualText(callout, 42), 14, RuntimeUiTheme.AccentGold, FontStyle.Bold, TextAnchor.UpperRight);
        }

        private void ConfigureUguiPageSections(
            RuntimeUiPagePrefab layout,
            string primaryTitle,
            string primarySubtitle,
            string secondaryTitle,
            string secondarySubtitle,
            string tertiaryTitle = null,
            string tertiarySubtitle = null)
        {
            BindUguiPageSection(layout.primarySectionRoot, layout.primaryTitleText, layout.primarySubtitleText, layout.primaryRoot, primaryTitle, primarySubtitle, true, "primary");
            BindUguiPageSection(layout.secondarySectionRoot, layout.secondaryTitleText, layout.secondarySubtitleText, layout.secondaryRoot, secondaryTitle, secondarySubtitle, true, "secondary");
            BindUguiPageSection(layout.tertiarySectionRoot, layout.tertiaryTitleText, layout.tertiarySubtitleText, layout.tertiaryRoot, tertiaryTitle, tertiarySubtitle, !string.IsNullOrEmpty(tertiaryTitle), "tertiary");
        }

        private void BindUguiPageSection(RectTransform sectionRoot, Text titleText, Text subtitleText, RectTransform contentRoot, string title, string subtitle, bool visible, string sectionName)
        {
            var section = RuntimeUiPrefabGuard.Require(sectionRoot, "UI_Page", sectionName + "SectionRoot");
            var content = RuntimeUiPrefabGuard.Require(contentRoot, "UI_Page", sectionName + "Root");
            section.gameObject.SetActive(visible);
            ClearChildren(content);
            if (!visible)
            {
                return;
            }

            SetBoundText(RuntimeUiPrefabGuard.Require(titleText, "UI_Page", sectionName + "TitleText"), title, 20, RuntimeUiTheme.TextPrimary, FontStyle.Bold, TextAnchor.MiddleLeft);
            var subtitleLabel = RuntimeUiPrefabGuard.Require(subtitleText, "UI_Page", sectionName + "SubtitleText");
            subtitleLabel.gameObject.SetActive(!string.IsNullOrEmpty(subtitle));
            if (!string.IsNullOrEmpty(subtitle))
            {
                SetBoundText(subtitleLabel, subtitle, 13, RuntimeUiTheme.TextSecondary, FontStyle.Bold, TextAnchor.MiddleRight);
            }
        }
    }
}

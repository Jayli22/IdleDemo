using IdleDemo.Share;
using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        private void BuildShareModal()
        {
            if (!shareModalOpen)
            {
                return;
            }

            uguiModalRoot.SetAsLastSibling();
            EnsureShareCard();
            var modal = RuntimeUiPrefabCatalog.InstantiateShareModal(uguiModalRoot);
            modal.gameObject.name = "ShareModalOverlay";
            var modalSize = GetShareModalSize();
            modal.modalRoot.sizeDelta = modalSize;
            ConfigureShareModalLayout(modal);
            modal.overlay.color = new Color(0f, 0f, 0f, 0.58f);
            modal.modalBackground.color = RuntimeUiTheme.SurfaceStrong;
            SetBoundText(modal.titleText, currentShareCard == null ? "分享卡预览" : DescribeShareCardType(currentShareCard.cardType) + "预览", 20, RuntimeUiTheme.TextPrimary, FontStyle.Bold, TextAnchor.MiddleLeft);
            ClearChildren(modal.themeActionRoot);
            ClearChildren(modal.previewRoot);
            ClearChildren(modal.footerActionRoot);
            if (currentShareCard == null)
            {
                modal.metaRoot.gameObject.SetActive(true);
                SetBoundText(modal.metaText, "暂无可分享高光。先完成一场大型比赛，系统会根据 Booyah、翻盘、MVP 等结果生成分享卡。", 14, RuntimeUiTheme.TextSecondary, FontStyle.Normal, TextAnchor.MiddleLeft);
                AddUguiButtonRow(modal.footerActionRoot, new ButtonSpec("关闭", CloseShareModal));
                return;
            }

            modal.metaRoot.gameObject.SetActive(true);
            SetBoundText(modal.metaText,
                currentShareTrigger.promptTitle
                + "\n规格：" + DescribeShareAspect(selectedShareAspect)
                + " / 主题：" + DescribeShareTheme(selectedShareTheme)
                + "\n模板：" + currentShareCard.templateId,
                13,
                RuntimeUiTheme.TextSecondary,
                FontStyle.Normal,
                TextAnchor.MiddleLeft);
            AddUguiButtonRow(modal.themeActionRoot,
                new ButtonSpec(selectedShareAspect == ShareAspectRatio.Vertical9x16 ? "9:16*" : "9:16", delegate { selectedShareAspect = ShareAspectRatio.Vertical9x16; RegenerateShareCard(); }),
                new ButtonSpec(selectedShareAspect == ShareAspectRatio.Square1x1 ? "1:1*" : "1:1", delegate { selectedShareAspect = ShareAspectRatio.Square1x1; RegenerateShareCard(); }),
                new ButtonSpec(selectedShareTheme == ShareThemeType.Default ? "普通主题*" : "普通主题", delegate { selectedShareTheme = ShareThemeType.Default; RegenerateShareCard(); }),
                new ButtonSpec(selectedShareTheme == ShareThemeType.TenthAnniversary ? "十周年*" : "十周年", delegate { selectedShareTheme = ShareThemeType.TenthAnniversary; RegenerateShareCard(); }));

            AddShareCardPreview(modal.previewRoot, modalSize);
            AddUguiButtonRow(modal.footerActionRoot,
                new ButtonSpec("保存截图", SaveShareCard),
                new ButtonSpec("关闭", CloseShareModal));
        }

        private void AddShareCardPreview(RectTransform parent, Vector2 modalSize)
        {
            var style = BuildShareCardVisualStyle(currentShareCard.cardType, selectedShareTheme);
            var usesLineupTemplate = UsesLineupTemplatePrefab(currentShareCard.cardType, selectedShareAspect);
            CalculateSharePreviewSize(modalSize, usesLineupTemplate, selectedShareAspect, out var width, out var height);
            ConfigureSharePreviewRoot(parent, height);
            var frame = AddSharePreviewFrame(parent, style, width, height, out var contentWidth, out var contentHeight);
            if (usesLineupTemplate)
            {
                AddShareLineupTemplatePreview(frame, contentWidth, contentHeight);
                return;
            }

            var sharePrefab = RuntimeUiPrefabCatalog.InstantiateSharePosterTemplate(frame.contentRoot);
            RuntimeUiPrefabGuard.Require(sharePrefab.rectTransform, "UI_ShareCard_Poster_V3", "rectTransform");
            RuntimeUiPrefabGuard.Require(sharePrefab.background, "UI_ShareCard_Poster_V3", "background");
            RuntimeUiPrefabGuard.Require(sharePrefab.rootLayout, "UI_ShareCard_Poster_V3", "rootLayout");
            RuntimeUiPrefabGuard.Require(sharePrefab.contentRoot, "UI_ShareCard_Poster_V3", "contentRoot");

            var card = sharePrefab.rectTransform;
            card.gameObject.name = "ShareCardArtwork";
            ConfigureShareArtworkSize(card, sharePrefab.rootLayout, contentWidth, contentHeight);
            ConfigureShareCardFrame(card, style);
            ConfigureSharePosterTemplate(sharePrefab, style);
            var usesGeneratedBackdrop = UsesGeneratedShareBackdrop(currentShareCard.cardType);
            var background = usesGeneratedBackdrop ? null : artAssets.GetShareBackgroundSprite(GetShareBackgroundKey(currentShareCard.cardType));
            sharePrefab.background.sprite = background;
            sharePrefab.background.color = usesGeneratedBackdrop || background == null ? style.background : GetShareBackgroundTint(currentShareCard.cardType, selectedShareTheme);
            sharePrefab.background.preserveAspect = false;
            sharePrefab.background.raycastTarget = false;

            if (sharePrefab.shade != null)
            {
                var shadeImage = RuntimeUiPrefabGuard.Require(sharePrefab.shade.GetComponent<Image>(), "UI_ShareCard_Poster_V3", "shade.Image");
                shadeImage.color = new Color(0f, 0f, 0f, GetShareBackdropAlpha(currentShareCard.cardType));
                shadeImage.raycastTarget = false;
                sharePrefab.shade.SetAsFirstSibling();
            }

            new RuntimeUiSharePosterViewBinder(currentShareCard, selectedShareAspect, uguiFont).Build(sharePrefab.contentRoot, style);
        }

        private RuntimeUiSharePreviewFramePrefab AddSharePreviewFrame(RectTransform parent, ShareCardVisualStyle style, float width, float height, out float contentWidth, out float contentHeight)
        {
            var frame = RuntimeUiPrefabCatalog.InstantiateSharePreviewFrame(parent);
            RuntimeUiPrefabGuard.Require(frame.rectTransform, "UI_SharePreviewFrame", "rectTransform");
            RuntimeUiPrefabGuard.Require(frame.background, "UI_SharePreviewFrame", "background");
            RuntimeUiPrefabGuard.Require(frame.safeArea, "UI_SharePreviewFrame", "safeArea");
            RuntimeUiPrefabGuard.Require(frame.contentRoot, "UI_SharePreviewFrame", "contentRoot");
            RuntimeUiPrefabGuard.Require(frame.layoutElement, "UI_SharePreviewFrame", "layoutElement");
            frame.gameObject.name = "ShareCardPreview";
            ConfigureShareCardPreviewSize(frame.rectTransform, frame.layoutElement, width, height);
            ConfigureShareCardFrame(frame.rectTransform, style);
            frame.background.color = ShareLayer(style.background, 0.92f);
            frame.background.raycastTarget = false;
            frame.safeArea.color = ShareLayer(style.accent, 0.10f);
            frame.safeArea.raycastTarget = false;
            contentWidth = Mathf.Max(1f, width - 16f);
            contentHeight = Mathf.Max(1f, height - 16f);
            frame.contentRoot.anchorMin = new Vector2(0.5f, 0.5f);
            frame.contentRoot.anchorMax = new Vector2(0.5f, 0.5f);
            frame.contentRoot.pivot = new Vector2(0.5f, 0.5f);
            frame.contentRoot.anchoredPosition = Vector2.zero;
            frame.contentRoot.sizeDelta = new Vector2(contentWidth, contentHeight);
            ClearChildren(frame.contentRoot);
            return frame;
        }

        private static Vector2 GetShareModalSize()
        {
            var width = Mathf.Clamp(Screen.width - 96f, 720f, 880f);
            var height = Mathf.Clamp(Screen.height - 48f, 560f, 700f);
            return new Vector2(width, height);
        }

        private static void CalculateSharePreviewSize(Vector2 modalSize, bool usesLineupTemplate, ShareAspectRatio aspect, out float width, out float height)
        {
            var targetWidth = usesLineupTemplate ? 360f : aspect == ShareAspectRatio.Vertical9x16 ? 286f : 380f;
            var targetHeight = usesLineupTemplate ? 480f : aspect == ShareAspectRatio.Vertical9x16 ? 508f : 380f;
            var maxWidth = Mathf.Max(260f, modalSize.x - 80f);
            var maxHeight = Mathf.Max(300f, modalSize.y - 222f);
            var scale = Mathf.Min(1f, maxWidth / targetWidth, maxHeight / targetHeight);
            width = Mathf.Round(targetWidth * scale);
            height = Mathf.Round(targetHeight * scale);
        }

        private static void ConfigureShareModalLayout(RuntimeUiShareModalPrefab modal)
        {
            ConfigureShareVerticalGroup(modal.modalRoot, TextAnchor.UpperCenter);
            ConfigureShareVerticalGroup(modal.metaRoot, TextAnchor.UpperLeft);
            ConfigureShareVerticalGroup(modal.themeActionRoot, TextAnchor.UpperCenter);
            ConfigureShareVerticalGroup(modal.previewRoot, TextAnchor.MiddleCenter);
            ConfigureShareVerticalGroup(modal.footerActionRoot, TextAnchor.LowerCenter);

            ConfigureFixedLayout(modal.titleText.rectTransform, 30f);
            ConfigureFixedLayout(modal.metaRoot, 98f);
            ConfigureFixedLayout(modal.themeActionRoot, RuntimeUiTheme.ButtonHeight);
            ConfigureFixedLayout(modal.footerActionRoot, RuntimeUiTheme.ButtonHeight);
        }

        private static void ConfigureShareVerticalGroup(RectTransform root, TextAnchor alignment)
        {
            var group = root.GetComponent<VerticalLayoutGroup>();
            if (group == null)
            {
                return;
            }

            group.childAlignment = alignment;
            group.childControlWidth = true;
            group.childControlHeight = true;
            group.childForceExpandWidth = true;
            group.childForceExpandHeight = false;
        }

        private static void ConfigureFixedLayout(RectTransform rect, float height)
        {
            var layout = rect.GetComponent<LayoutElement>();
            if (layout == null)
            {
                layout = rect.gameObject.AddComponent<LayoutElement>();
            }

            layout.minHeight = height;
            layout.preferredHeight = height;
            layout.flexibleHeight = 0f;
        }

        private void AddShareLineupTemplatePreview(RuntimeUiSharePreviewFramePrefab frame, float width, float height)
        {
            var prefab = RuntimeUiPrefabCatalog.InstantiateShareLineupCardV3(frame.contentRoot);
            RuntimeUiPrefabGuard.Require(prefab.rectTransform, "UI_ShareCard_Lineup_V3", "rectTransform");
            RuntimeUiPrefabGuard.Require(prefab.background, "UI_ShareCard_Lineup_V3", "background");
            RuntimeUiPrefabGuard.Require(prefab.layoutElement, "UI_ShareCard_Lineup_V3", "layoutElement");
            var card = prefab.rectTransform;
            card.gameObject.name = "ShareCardArtwork";
            card.anchorMin = new Vector2(0.5f, 0.5f);
            card.anchorMax = new Vector2(0.5f, 0.5f);
            card.pivot = new Vector2(0.5f, 0.5f);
            card.anchoredPosition = Vector2.zero;
            card.sizeDelta = new Vector2(720f, 960f);
            var scale = Mathf.Min(width / 720f, height / 960f);
            card.localScale = new Vector3(scale, scale, 1f);
            new RuntimeUiShareLineupCardBinder(currentShareCard, uguiFont).Bind(prefab);
        }

        private static void ConfigureSharePreviewRoot(RectTransform parent, float height)
        {
            var layout = parent.GetComponent<VerticalLayoutGroup>();
            if (layout != null)
            {
                layout.childAlignment = TextAnchor.MiddleCenter;
                layout.childControlWidth = false;
                layout.childForceExpandWidth = false;
                layout.childControlHeight = true;
            }

            var layoutElement = parent.GetComponent<LayoutElement>();
            if (layoutElement != null)
            {
                layoutElement.minHeight = height;
                layoutElement.preferredHeight = height;
                layoutElement.flexibleHeight = 0f;
            }
        }

        private static void ConfigureShareCardPreviewSize(RectTransform card, LayoutElement layout, float width, float height)
        {
            layout.minWidth = width;
            layout.preferredWidth = width;
            layout.flexibleWidth = 0f;
            layout.minHeight = height;
            layout.preferredHeight = height;
            layout.flexibleHeight = 0f;
            card.sizeDelta = new Vector2(width, height);
        }

        private static void ConfigureShareArtworkSize(RectTransform card, LayoutElement layout, float width, float height)
        {
            card.anchorMin = new Vector2(0.5f, 0.5f);
            card.anchorMax = new Vector2(0.5f, 0.5f);
            card.pivot = new Vector2(0.5f, 0.5f);
            card.anchoredPosition = Vector2.zero;
            ConfigureShareCardPreviewSize(card, layout, width, height);
        }

        private static void ConfigureShareCardFrame(RectTransform card, ShareCardVisualStyle style)
        {
            var outlines = card.GetComponents<Outline>();
            for (var i = 0; i < outlines.Length; i++)
            {
                outlines[i].effectColor = ShareLayer(style.accent, 0.92f);
                outlines[i].effectDistance = new Vector2(1f, -1f);
            }

            var shadows = card.GetComponents<Shadow>();
            for (var i = 0; i < shadows.Length; i++)
            {
                shadows[i].effectColor = ShareLayer(style.accent, 0.18f);
                shadows[i].effectDistance = new Vector2(1.5f, -1.5f);
            }
        }

        private static void ConfigureSharePosterTemplate(RuntimeUiSharePosterTemplatePrefab template, ShareCardVisualStyle style)
        {
            if (template.accentDecorations != null)
            {
                for (var i = 0; i < template.accentDecorations.Length; i++)
                {
                    if (template.accentDecorations[i] != null)
                    {
                        template.accentDecorations[i].color = ShareLayer(style.accent, i == 4 ? 0.14f : 0.72f);
                        template.accentDecorations[i].raycastTarget = false;
                    }
                }
            }

            if (template.secondaryDecorations == null)
            {
                return;
            }

            for (var i = 0; i < template.secondaryDecorations.Length; i++)
            {
                if (template.secondaryDecorations[i] != null)
                {
                    template.secondaryDecorations[i].color = ShareLayer(style.secondary, 0.12f);
                    template.secondaryDecorations[i].raycastTarget = false;
                }
            }
        }

        private static Color ShareLayer(Color color, float alpha)
        {
            return new Color(color.r, color.g, color.b, alpha);
        }

        private static float GetShareBackdropAlpha(ShareCardType cardType)
        {
            switch (cardType)
            {
                case ShareCardType.Champion:
                case ShareCardType.TrophyHonor:
                case ShareCardType.TrophyWall:
                    return 0.58f;
                case ShareCardType.Comeback:
                case ShareCardType.RecruitLuck:
                    return 0.64f;
                case ShareCardType.ClubProfile:
                case ShareCardType.SeasonSummary:
                    return 0.68f;
                case ShareCardType.Lineup:
                case ShareCardType.ClubLineup:
                    return 0.18f;
                default:
                    return 0.62f;
            }
        }

        private static bool UsesGeneratedShareBackdrop(ShareCardType cardType)
        {
            switch (cardType)
            {
                case ShareCardType.Lineup:
                case ShareCardType.ClubLineup:
                    return true;
                default:
                    return false;
            }
        }

        private static bool UsesLineupTemplatePrefab(ShareCardType cardType, ShareAspectRatio aspect)
        {
            if (aspect != ShareAspectRatio.Vertical9x16)
            {
                return false;
            }

            switch (cardType)
            {
                case ShareCardType.Lineup:
                case ShareCardType.ClubLineup:
                    return true;
                default:
                    return false;
            }
        }

        private static Color GetShareBackgroundTint(ShareCardType cardType, ShareThemeType theme)
        {
            if (theme == ShareThemeType.TenthAnniversary)
            {
                return new Color(1.00f, 0.88f, 0.56f, 1f);
            }

            switch (cardType)
            {
                case ShareCardType.Champion:
                    return new Color(0.72f, 0.58f, 0.24f, 1f);
                case ShareCardType.Comeback:
                    return new Color(0.54f, 0.22f, 0.42f, 1f);
                case ShareCardType.Endgame:
                    return new Color(0.26f, 0.34f, 0.58f, 1f);
                case ShareCardType.Lineup:
                case ShareCardType.ClubLineup:
                    return new Color(0.18f, 0.50f, 0.34f, 1f);
                case ShareCardType.ClubProfile:
                    return new Color(0.18f, 0.46f, 0.58f, 1f);
                case ShareCardType.SeasonSummary:
                    return new Color(0.22f, 0.52f, 0.32f, 1f);
                case ShareCardType.Mvp:
                    return new Color(0.28f, 0.46f, 0.62f, 1f);
                case ShareCardType.StrongestPlayer:
                    return new Color(0.42f, 0.30f, 0.62f, 1f);
                case ShareCardType.RecruitLuck:
                    return new Color(0.62f, 0.28f, 0.54f, 1f);
                case ShareCardType.TrophyHonor:
                case ShareCardType.TrophyWall:
                    return new Color(0.62f, 0.48f, 0.22f, 1f);
                default:
                    return Color.white;
            }
        }

        private static ArtShareBackgroundKey GetShareBackgroundKey(ShareCardType cardType)
        {
            switch (cardType)
            {
                case ShareCardType.ClubProfile:
                case ShareCardType.SeasonSummary:
                    return ArtShareBackgroundKey.ClubProfile;
                case ShareCardType.ClubLineup:
                case ShareCardType.Lineup:
                    return ArtShareBackgroundKey.Lineup;
                case ShareCardType.StrongestPlayer:
                case ShareCardType.Mvp:
                    return ArtShareBackgroundKey.PlayerSpotlight;
                case ShareCardType.RecruitLuck:
                    return ArtShareBackgroundKey.RecruitLuck;
                case ShareCardType.TrophyHonor:
                case ShareCardType.TrophyWall:
                    return ArtShareBackgroundKey.TrophyWall;
                default:
                    return ArtShareBackgroundKey.ResultPoster;
            }
        }
    }
}

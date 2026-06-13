using IdleDemo.Data;
using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    internal sealed class RuntimeUiArtViewBinder
    {
        private readonly ArtAssetCatalog artAssets;
        private readonly Font font;

        public RuntimeUiArtViewBinder(ArtAssetCatalog artAssets, Font font)
        {
            this.artAssets = artAssets;
            this.font = font;
        }

        public RectTransform AddArtHero(RectTransform parent, ArtBackgroundKey background, string eyebrow, string title, string body, string callout)
        {
            var heroPrefab = RuntimeUiPrefabCatalog.InstantiateArtHero(parent);
            RuntimeUiPrefabGuard.Require(heroPrefab.rectTransform, "UI_ArtHero", "rectTransform");
            RuntimeUiPrefabGuard.Require(heroPrefab.backgroundImage, "UI_ArtHero", "backgroundImage");
            RuntimeUiPrefabGuard.Require(heroPrefab.stripImage, "UI_ArtHero", "stripImage");
            RuntimeUiPrefabGuard.Require(heroPrefab.headerText, "UI_ArtHero", "headerText");
            RuntimeUiPrefabGuard.Require(heroPrefab.detailText, "UI_ArtHero", "detailText");
            RuntimeUiPrefabGuard.Require(heroPrefab.rootLayout, "UI_ArtHero", "rootLayout");
            RuntimeUiPrefabGuard.Require(heroPrefab.stripLayout, "UI_ArtHero", "stripLayout");
            RuntimeUiPrefabGuard.Require(heroPrefab.textLayout, "UI_ArtHero", "textLayout");

            var heroRect = heroPrefab.rectTransform;
            heroRect.gameObject.name = "ArtHero_" + background;
            heroPrefab.rootLayout.minHeight = RuntimeUiTheme.HeroHeight;
            heroPrefab.rootLayout.preferredHeight = RuntimeUiTheme.HeroHeight;
            heroPrefab.rootLayout.flexibleHeight = 0f;

            var layoutGroup = heroRect.GetComponent<HorizontalLayoutGroup>();
            if (layoutGroup != null)
            {
                layoutGroup.padding = new RectOffset(10, 10, 8, 8);
            }

            var sprite = artAssets.GetBackgroundSprite(background);
            heroPrefab.backgroundImage.sprite = sprite;
            heroPrefab.backgroundImage.color = sprite == null ? RuntimeUiTheme.SurfaceStrong : Color.white;
            heroPrefab.backgroundImage.preserveAspect = false;
            heroPrefab.backgroundImage.raycastTarget = false;
            heroPrefab.stripImage.sprite = sprite;
            heroPrefab.stripImage.color = sprite == null ? RuntimeUiTheme.WithAlpha(RuntimeUiTheme.AccentCyan, 0.30f) : Color.white;
            heroPrefab.stripImage.preserveAspect = false;
            heroPrefab.stripImage.raycastTarget = false;

            heroPrefab.stripLayout.minWidth = RuntimeUiTheme.HeroStripWidth;
            heroPrefab.stripLayout.preferredWidth = RuntimeUiTheme.HeroStripWidth;
            heroPrefab.stripLayout.minHeight = RuntimeUiTheme.HeroStripHeight;
            heroPrefab.stripLayout.preferredHeight = RuntimeUiTheme.HeroStripHeight;
            heroPrefab.stripLayout.flexibleWidth = 0f;
            heroPrefab.stripLayout.flexibleHeight = 0f;

            heroPrefab.textLayout.minHeight = RuntimeUiTheme.HeroStripHeight;
            heroPrefab.textLayout.preferredHeight = RuntimeUiTheme.HeroStripHeight;
            heroPrefab.textLayout.flexibleHeight = 0f;

            heroPrefab.headerText.font = font;
            heroPrefab.headerText.text = eyebrow + "  /  " + title;
            heroPrefab.headerText.fontSize = 20;
            heroPrefab.headerText.color = RuntimeUiTheme.TextPrimary;
            heroPrefab.headerText.fontStyle = FontStyle.Bold;
            heroPrefab.detailText.font = font;
            heroPrefab.detailText.text = ShortenVisualText(body + (string.IsNullOrEmpty(callout) ? string.Empty : "  " + callout), 86);
            heroPrefab.detailText.fontSize = 13;
            heroPrefab.detailText.color = RuntimeUiTheme.TextSecondary;
            heroPrefab.detailText.fontStyle = FontStyle.Bold;
            return heroRect;
        }

        public RectTransform AddPortrait(RectTransform parent, PlayerData player, float width, float height, bool showLabel)
        {
            var portraitPrefab = RuntimeUiPrefabCatalog.InstantiatePortrait(parent);
            RuntimeUiPrefabGuard.Require(portraitPrefab.rectTransform, "UI_Portrait", "rectTransform");
            RuntimeUiPrefabGuard.Require(portraitPrefab.portraitImage, "UI_Portrait", "portraitImage");
            RuntimeUiPrefabGuard.Require(portraitPrefab.rootLayout, "UI_Portrait", "rootLayout");
            RuntimeUiPrefabGuard.Require(portraitPrefab.imageLayout, "UI_Portrait", "imageLayout");

            var portrait = portraitPrefab.rectTransform;
            portrait.gameObject.name = "Portrait_" + SafeObjectName(player == null ? "Unknown" : player.displayName);
            portrait.anchorMin = new Vector2(0.5f, 0.5f);
            portrait.anchorMax = new Vector2(0.5f, 0.5f);
            portrait.pivot = new Vector2(0.5f, 0.5f);
            portrait.sizeDelta = new Vector2(width, height);
            portrait.anchoredPosition = Vector2.zero;

            var group = portrait.GetComponent<VerticalLayoutGroup>();
            if (group != null)
            {
                group.padding = new RectOffset(0, 0, 0, 0);
                group.spacing = showLabel ? 2f : 0f;
                group.childAlignment = TextAnchor.MiddleCenter;
                group.childForceExpandHeight = false;
            }

            portraitPrefab.rootLayout.minWidth = width;
            portraitPrefab.rootLayout.preferredWidth = width;
            portraitPrefab.rootLayout.minHeight = height;
            portraitPrefab.rootLayout.preferredHeight = height;
            portraitPrefab.rootLayout.flexibleWidth = 0f;
            portraitPrefab.rootLayout.flexibleHeight = 0f;

            if (portraitPrefab.frameImage != null)
            {
                portraitPrefab.frameImage.color = RuntimeUiTheme.SurfaceInset;
            }

            var showNameLabel = showLabel && width >= 96f;
            var imageHeight = showNameLabel ? Mathf.Max(52f, height - 24f) : height;
            portraitPrefab.imageLayout.minWidth = width;
            portraitPrefab.imageLayout.preferredWidth = width;
            portraitPrefab.imageLayout.minHeight = imageHeight;
            portraitPrefab.imageLayout.preferredHeight = imageHeight;
            portraitPrefab.imageLayout.flexibleWidth = 0f;
            portraitPrefab.imageLayout.flexibleHeight = 0f;

            portraitPrefab.portraitImage.color = Color.white;
            portraitPrefab.portraitImage.sprite = artAssets.GetPlayerPortraitSprite(player);
            portraitPrefab.portraitImage.preserveAspect = true;
            portraitPrefab.portraitImage.raycastTarget = false;

            if (portraitPrefab.nameText != null)
            {
                portraitPrefab.nameText.gameObject.SetActive(showNameLabel);
                if (showNameLabel)
                {
                    portraitPrefab.nameText.font = font;
                    portraitPrefab.nameText.text = player == null ? "空位" : player.displayName;
                    portraitPrefab.nameText.fontSize = 14;
                    portraitPrefab.nameText.color = RuntimeUiTheme.TextPrimary;
                    portraitPrefab.nameText.fontStyle = FontStyle.Bold;
                    portraitPrefab.nameText.alignment = TextAnchor.LowerCenter;
                }
            }

            if (portraitPrefab.nameLayout != null)
            {
                portraitPrefab.nameLayout.minHeight = showNameLabel ? 20f : 0f;
                portraitPrefab.nameLayout.preferredHeight = showNameLabel ? 20f : 0f;
            }

            return portrait;
        }

        public RectTransform AddIconTile(RectTransform parent, ArtIconKey icon, string title, string detail, Color color)
        {
            var tilePrefab = RuntimeUiPrefabCatalog.InstantiateIconTile(parent);
            RuntimeUiPrefabGuard.Require(tilePrefab.rectTransform, "UI_IconTile", "rectTransform");
            RuntimeUiPrefabGuard.Require(tilePrefab.background, "UI_IconTile", "background");
            RuntimeUiPrefabGuard.Require(tilePrefab.iconImage, "UI_IconTile", "iconImage");
            RuntimeUiPrefabGuard.Require(tilePrefab.titleText, "UI_IconTile", "titleText");
            RuntimeUiPrefabGuard.Require(tilePrefab.detailText, "UI_IconTile", "detailText");
            RuntimeUiPrefabGuard.Require(tilePrefab.rootLayout, "UI_IconTile", "rootLayout");
            RuntimeUiPrefabGuard.Require(tilePrefab.iconLayout, "UI_IconTile", "iconLayout");

            var tile = tilePrefab.rectTransform;
            tile.gameObject.name = "IconTile";
            tilePrefab.background.color = RuntimeUiTheme.Panelize(color);
            tilePrefab.rootLayout.minHeight = RuntimeUiTheme.IconTileHeight;
            tilePrefab.rootLayout.flexibleWidth = 1f;

            tilePrefab.iconLayout.minWidth = RuntimeUiTheme.IconSize;
            tilePrefab.iconLayout.preferredWidth = RuntimeUiTheme.IconSize;
            tilePrefab.iconLayout.minHeight = RuntimeUiTheme.IconSize;
            tilePrefab.iconLayout.preferredHeight = RuntimeUiTheme.IconSize;
            tilePrefab.iconLayout.flexibleWidth = 0f;
            tilePrefab.iconLayout.flexibleHeight = 0f;

            tilePrefab.iconImage.sprite = artAssets.GetIconSprite(icon);
            tilePrefab.iconImage.color = Color.white;
            tilePrefab.iconImage.preserveAspect = true;
            tilePrefab.iconImage.raycastTarget = false;
            tilePrefab.titleText.font = font;
            tilePrefab.titleText.text = title;
            tilePrefab.titleText.fontSize = 15;
            tilePrefab.titleText.color = RuntimeUiTheme.TextPrimary;
            tilePrefab.titleText.fontStyle = FontStyle.Bold;
            tilePrefab.detailText.font = font;
            tilePrefab.detailText.text = ShortenVisualText(detail, 50);
            tilePrefab.detailText.fontSize = 12;
            tilePrefab.detailText.color = RuntimeUiTheme.TextSecondary;
            tilePrefab.detailText.fontStyle = FontStyle.Normal;
            return tile;
        }

        public RectTransform AddSmallIcon(RectTransform parent, ArtIconKey icon, float minWidth)
        {
            var iconPrefab = RuntimeUiPrefabCatalog.InstantiateSmallIcon(parent);
            RuntimeUiPrefabGuard.Require(iconPrefab.rectTransform, "UI_SmallIcon", "rectTransform");
            RuntimeUiPrefabGuard.Require(iconPrefab.iconImage, "UI_SmallIcon", "iconImage");
            RuntimeUiPrefabGuard.Require(iconPrefab.layoutElement, "UI_SmallIcon", "layoutElement");

            var rect = iconPrefab.rectTransform;
            rect.gameObject.name = "SmallIcon_" + icon;
            iconPrefab.layoutElement.minWidth = minWidth;
            iconPrefab.layoutElement.preferredWidth = minWidth;
            iconPrefab.layoutElement.minHeight = minWidth;
            iconPrefab.layoutElement.preferredHeight = minWidth;
            iconPrefab.layoutElement.flexibleWidth = 0f;
            iconPrefab.layoutElement.flexibleHeight = 0f;
            iconPrefab.iconImage.sprite = artAssets.GetIconSprite(icon);
            iconPrefab.iconImage.color = Color.white;
            iconPrefab.iconImage.preserveAspect = true;
            iconPrefab.iconImage.raycastTarget = false;
            return rect;
        }

        private static string ShortenVisualText(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value) || value.Length <= maxLength)
            {
                return value;
            }

            return value.Substring(0, Mathf.Max(1, maxLength - 1)) + "...";
        }

        private static string SafeObjectName(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return "Empty";
            }

            var chars = value.ToCharArray();
            for (var i = 0; i < chars.Length; i++)
            {
                if (!char.IsLetterOrDigit(chars[i]))
                {
                    chars[i] = '_';
                }
            }

            return new string(chars);
        }
    }
}

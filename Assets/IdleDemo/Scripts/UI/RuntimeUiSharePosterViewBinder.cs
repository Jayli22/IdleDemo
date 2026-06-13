using IdleDemo.Share;
using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    internal sealed class RuntimeUiSharePosterViewBinder
    {
        private readonly ShareCardData card;
        private readonly ShareAspectRatio aspect;
        private readonly Font font;

        public RuntimeUiSharePosterViewBinder(ShareCardData card, ShareAspectRatio aspect, Font font)
        {
            this.card = card;
            this.aspect = aspect;
            this.font = font;
        }

        public void Build(RectTransform root, ShareCardVisualStyle style)
        {
            var layoutGroup = root.GetComponent<VerticalLayoutGroup>();
            if (layoutGroup != null)
            {
                layoutGroup.enabled = false;
            }

            if (IsLineupCard())
            {
                AddLineupPosterTemplate(root, style);
                return;
            }

            AddHeader(root, style);
            AddTitlePlate(root, style, GetTitle(), GetSubtitle());

            switch (card.cardType)
            {
                case ShareCardType.Champion:
                    AddChampionPoster(root, style);
                    break;
                case ShareCardType.Comeback:
                    AddComebackPoster(root, style);
                    break;
                case ShareCardType.Endgame:
                    AddEndgamePoster(root, style);
                    break;
                case ShareCardType.ClubProfile:
                    AddClubProfilePoster(root, style);
                    break;
                case ShareCardType.ClubLineup:
                case ShareCardType.Lineup:
                    AddLineupPoster(root, style);
                    break;
                case ShareCardType.Mvp:
                case ShareCardType.StrongestPlayer:
                    AddPlayerPoster(root, style);
                    break;
                case ShareCardType.TrophyHonor:
                case ShareCardType.TrophyWall:
                    AddTrophyPoster(root, style);
                    break;
                case ShareCardType.SeasonSummary:
                    AddSeasonPoster(root, style);
                    break;
                case ShareCardType.RecruitLuck:
                    AddRecruitPoster(root, style);
                    break;
                default:
                    AddDefaultPoster(root, style);
                    break;
            }

            AddMetricRow(root, style);
            AddFooter(root, style);
        }

        private void AddHeader(RectTransform parent, ShareCardVisualStyle style)
        {
            var badgeWidth = aspect == ShareAspectRatio.Vertical9x16 ? 0.36f : 0.44f;
            var tag = AddPlate(parent, "SharePosterBadge", new Vector2(0.04f, 0.88f), new Vector2(badgeWidth, 0.97f), style, 0.34f, 0.34f);
            AddText(tag, "Badge", style.badge, new Vector2(0.06f, 0.10f), new Vector2(0.94f, 0.90f), ShareFont(14, 11), style.accent, FontStyle.Bold, TextAnchor.MiddleLeft);
            AddText(parent, "SharePosterTopic", card.topicTag, new Vector2(0.62f, 0.89f), new Vector2(0.96f, 0.96f), ShareFont(13, 10), RuntimeUiTheme.TextPrimary, FontStyle.Bold, TextAnchor.MiddleRight);
        }

        private void AddTitlePlate(RectTransform parent, ShareCardVisualStyle style, string title, string subtitle)
        {
            var width = aspect == ShareAspectRatio.Vertical9x16 ? 0.56f : 0.64f;
            var plate = AddPlate(parent, "SharePosterTitle", new Vector2(0.04f, 0.59f), new Vector2(width, 0.84f), style, 0.44f, 0.16f);
            AddText(plate, "Kicker", "Design Direction", new Vector2(0.06f, 0.71f), new Vector2(0.94f, 0.95f), ShareFont(11, 9), style.accent, FontStyle.Bold, TextAnchor.MiddleLeft);
            AddText(plate, "Title", title, new Vector2(0.06f, 0.31f), new Vector2(0.94f, 0.76f), ShareFont(24, 18), RuntimeUiTheme.TextPrimary, FontStyle.Bold, TextAnchor.MiddleLeft);
            AddText(plate, "Subtitle", Shorten(subtitle, aspect == ShareAspectRatio.Vertical9x16 ? 32 : 24), new Vector2(0.06f, 0.06f), new Vector2(0.94f, 0.32f), ShareFont(11, 9), style.body, FontStyle.Bold, TextAnchor.MiddleLeft);
        }

        private void AddChampionPoster(RectTransform parent, ShareCardVisualStyle style)
        {
            AddText(parent, "BooyahWord", "BOOYAH", new Vector2(0.07f, 0.40f), new Vector2(0.70f, 0.58f), ShareFont(38, 28), style.accent, FontStyle.Bold, TextAnchor.MiddleLeft);
            AddText(parent, "ChampionRank", "#1", new Vector2(0.66f, 0.41f), new Vector2(0.92f, 0.60f), ShareFont(42, 31), style.accent, FontStyle.Bold, TextAnchor.MiddleRight);
            AddCalloutPlate(parent, style, new Vector2(0.06f, 0.34f), new Vector2(0.42f, 0.43f), Shorten(FirstHighlight(), 28));
        }

        private void AddComebackPoster(RectTransform parent, ShareCardVisualStyle style)
        {
            AddTimelinePlate(parent, style, 0.47f, "早期", "落点保守，资源不足");
            AddTimelinePlate(parent, style, 0.37f, "中期", "换线绕圈，稳住节奏");
            AddTimelinePlate(parent, style, 0.27f, "后期", "高点架枪完成反超");
        }

        private void AddEndgamePoster(RectTransform parent, ShareCardVisualStyle style)
        {
            AddText(parent, "FinalZone", "FINAL\nZONE", new Vector2(0.60f, 0.37f), new Vector2(0.92f, 0.58f), ShareFont(28, 21), style.accent, FontStyle.Bold, TextAnchor.MiddleCenter);
            AddCalloutPlate(parent, style, new Vector2(0.06f, 0.34f), new Vector2(0.44f, 0.51f), Shorten(card.keyEventText, 36));
        }

        private void AddClubProfilePoster(RectTransform parent, ShareCardVisualStyle style)
        {
            AddText(parent, "ClubGrade", card.clubRating, new Vector2(0.08f, 0.29f), new Vector2(0.34f, 0.52f), ShareFont(48, 36), style.accent, FontStyle.Bold, TextAnchor.MiddleCenter);
            var dossier = AddPlate(parent, "ClubDossier", new Vector2(0.46f, 0.33f), new Vector2(0.86f, 0.50f), style, 0.30f, 0.16f);
            AddText(dossier, "DossierA", BuildStatLine(1), new Vector2(0.08f, 0.58f), new Vector2(0.92f, 0.92f), ShareFont(11, 9), style.body, FontStyle.Bold, TextAnchor.MiddleLeft);
            AddText(dossier, "DossierB", BuildStatLine(3), new Vector2(0.08f, 0.26f), new Vector2(0.92f, 0.60f), ShareFont(11, 9), style.body, FontStyle.Bold, TextAnchor.MiddleLeft);
            AddText(dossier, "DossierC", BuildStatLine(4), new Vector2(0.08f, 0.02f), new Vector2(0.92f, 0.34f), ShareFont(10, 8), style.body, FontStyle.Bold, TextAnchor.MiddleLeft);
        }

        private void AddLineupPosterTemplate(RectTransform parent, ShareCardVisualStyle style)
        {
            AddLineupBackdrop(parent, style);
            AddLineupHeader(parent, style);
            AddLineupTitlePlate(parent, style);
            AddLineupPoster(parent, style);
            AddLineupMetricRow(parent, style);
            AddLineupFooter(parent, style);
        }

        private void AddLineupBackdrop(RectTransform parent, ShareCardVisualStyle style)
        {
            AddOverlayRect(parent, "LineupOuterTop", new Vector2(0.03f, 0.965f), new Vector2(0.97f, 0.972f), ShareLayer(style.accent, 0.95f), 0f);
            AddOverlayRect(parent, "LineupOuterBottom", new Vector2(0.03f, 0.045f), new Vector2(0.97f, 0.052f), ShareLayer(style.accent, 0.85f), 0f);
            AddOverlayRect(parent, "LineupOuterLeft", new Vector2(0.03f, 0.045f), new Vector2(0.038f, 0.972f), ShareLayer(style.accent, 0.85f), 0f);
            AddOverlayRect(parent, "LineupOuterRight", new Vector2(0.962f, 0.045f), new Vector2(0.97f, 0.972f), ShareLayer(style.accent, 0.85f), 0f);
            AddOverlayRect(parent, "LineupInnerTop", new Vector2(0.06f, 0.875f), new Vector2(0.94f, 0.880f), ShareLayer(style.accent, 0.58f), 0f);
            AddOverlayRect(parent, "LineupHeaderRule", new Vector2(0.05f, 0.865f), new Vector2(0.30f, 0.872f), ShareLayer(style.accent, 0.90f), 0f);
            AddOverlayRect(parent, "LineupMidBand", new Vector2(0.03f, 0.305f), new Vector2(0.97f, 0.555f), ShareLayer(style.accent, 0.05f), 0f);

            for (var i = 0; i < 7; i++)
            {
                var y = 0.28f + i * 0.085f;
                AddOverlayRect(parent, "LineupPerspectiveGrid" + i, new Vector2(-0.10f, y), new Vector2(1.10f, y + 0.003f), ShareLayer(style.accent, 0.10f), 11f);
            }

            for (var i = 0; i < 5; i++)
            {
                var x = 0.20f + i * 0.17f;
                AddOverlayRect(parent, "LineupVerticalGrid" + i, new Vector2(x, 0.22f), new Vector2(x + 0.004f, 0.88f), ShareLayer(style.accent, 0.06f), -11f);
            }
        }

        private void AddLineupHeader(RectTransform parent, ShareCardVisualStyle style)
        {
            var tag = AddPlate(parent, "SharePosterBadge", new Vector2(0.06f, 0.91f), new Vector2(0.30f, 0.965f), style, 0.30f, 0.68f);
            AddText(tag, "Badge", style.badge, new Vector2(0.08f, 0.12f), new Vector2(0.92f, 0.88f), ShareFont(14, 11), style.accent, FontStyle.Bold, TextAnchor.MiddleLeft);
            AddText(parent, "SharePosterTopic", card.topicTag, new Vector2(0.62f, 0.91f), new Vector2(0.95f, 0.965f), ShareFont(13, 10), RuntimeUiTheme.TextPrimary, FontStyle.Bold, TextAnchor.MiddleRight);
        }

        private void AddLineupTitlePlate(RectTransform parent, ShareCardVisualStyle style)
        {
            var plate = AddPlate(parent, "SharePosterTitle", new Vector2(0.05f, 0.57f), new Vector2(0.78f, 0.87f), style, 0.76f, 0.32f);
            AddText(plate, "Kicker", "Design Direction", new Vector2(0.05f, 0.73f), new Vector2(0.95f, 0.94f), ShareFont(13, 10), style.accent, FontStyle.Bold, TextAnchor.MiddleLeft);
            AddText(plate, "Title", "主力阵容\n发布", new Vector2(0.05f, 0.28f), new Vector2(0.95f, 0.76f), ShareFont(32, 22), RuntimeUiTheme.TextPrimary, FontStyle.Bold, TextAnchor.MiddleLeft);
            AddText(plate, "Subtitle", "四个槽位是主体，不再只是一行名单。", new Vector2(0.05f, 0.06f), new Vector2(0.95f, 0.28f), ShareFont(12, 9), style.body, FontStyle.Bold, TextAnchor.MiddleLeft);
        }

        private void AddLineupPoster(RectTransform parent, ShareCardVisualStyle style)
        {
            var slots = SplitLineup(card.lineupText);
            for (var i = 0; i < slots.Length; i++)
            {
                SplitLineupSlot(slots[i], out var playerName, out var roleText);
                var left = 0.07f + i * 0.215f;
                var slot = AddPlate(parent, "LineupSlot" + i, new Vector2(left, 0.32f), new Vector2(left + 0.17f, 0.575f), style, 0.08f, 0.72f);
                AddText(slot, "LineupHead" + i, "○", new Vector2(0.20f, 0.56f), new Vector2(0.80f, 0.92f), ShareFont(38, 26), style.accent, FontStyle.Normal, TextAnchor.MiddleCenter);
                AddOverlayRect(slot, "LineupBodyLeft" + i, new Vector2(0.30f, 0.14f), new Vector2(0.34f, 0.58f), ShareLayer(style.accent, 0.78f), -5f);
                AddOverlayRect(slot, "LineupBodyRight" + i, new Vector2(0.66f, 0.14f), new Vector2(0.70f, 0.58f), ShareLayer(style.accent, 0.78f), 5f);
                AddOverlayRect(slot, "LineupBodyBase" + i, new Vector2(0.25f, 0.13f), new Vector2(0.75f, 0.16f), ShareLayer(style.accent, 0.78f), 0f);

                var namePlate = AddPlate(parent, "LineupNamePlate" + i, new Vector2(left, 0.235f), new Vector2(left + 0.17f, 0.305f), style, 0.56f, 0.54f);
                AddText(namePlate, "Name", Shorten(playerName, 10), new Vector2(0.07f, 0.45f), new Vector2(0.93f, 0.94f), ShareFont(13, 9), style.accent, FontStyle.Bold, TextAnchor.MiddleLeft);
                AddText(namePlate, "Role", Shorten(roleText, 12), new Vector2(0.07f, 0.04f), new Vector2(0.93f, 0.49f), ShareFont(9, 7), RuntimeUiTheme.TextPrimary, FontStyle.Bold, TextAnchor.MiddleLeft);
            }
        }

        private void AddLineupMetricRow(RectTransform parent, ShareCardVisualStyle style)
        {
            var metrics = GetMetrics();
            var lefts = new[] { 0.05f, 0.36f, 0.66f };
            var rights = new[] { 0.34f, 0.64f, 0.95f };
            for (var i = 0; i < metrics.Length; i++)
            {
                var metric = AddPlate(parent, "PosterMetric" + i, new Vector2(lefts[i], 0.12f), new Vector2(rights[i], 0.225f), style, 0.56f, 0.44f);
                SplitMetric(metrics[i], out var value, out var label);
                AddText(metric, "Value", Shorten(value, 10), new Vector2(0.08f, 0.34f), new Vector2(0.92f, 0.94f), ShareFont(31, 22), style.accent, FontStyle.Bold, TextAnchor.MiddleLeft);
                AddText(metric, "Label", Shorten(label, 10), new Vector2(0.08f, 0.07f), new Vector2(0.92f, 0.36f), ShareFont(11, 8), RuntimeUiTheme.TextPrimary, FontStyle.Bold, TextAnchor.MiddleLeft);
            }
        }

        private void AddLineupFooter(RectTransform parent, ShareCardVisualStyle style)
        {
            var footer = AddPlate(parent, "SharePosterFooter", new Vector2(0.05f, 0.035f), new Vector2(0.95f, 0.10f), style, 0.54f, 0.28f);
            AddText(footer, "FooterText", GetFooterText(), new Vector2(0.04f, 0.08f), new Vector2(0.96f, 0.92f), ShareFont(12, 9), style.body, FontStyle.Bold, TextAnchor.MiddleLeft);
        }

        private void AddPlayerPoster(RectTransform parent, ShareCardVisualStyle style)
        {
            var silhouette = AddPlate(parent, "PlayerSilhouette", new Vector2(0.08f, 0.28f), new Vector2(0.34f, 0.54f), style, 0.18f, 0.18f);
            AddText(silhouette, "Ace", "ACE", new Vector2(0.05f, 0.34f), new Vector2(0.95f, 0.82f), ShareFont(27, 20), style.accent, FontStyle.Bold, TextAnchor.MiddleCenter);
            AddText(silhouette, "Player", "PLAYER", new Vector2(0.05f, 0.16f), new Vector2(0.95f, 0.40f), ShareFont(10, 8), RuntimeUiTheme.TextPrimary, FontStyle.Bold, TextAnchor.MiddleCenter);

            var identity = AddPlate(parent, "PlayerIdentity", new Vector2(0.47f, 0.37f), new Vector2(0.84f, 0.50f), style, 0.34f, 0.18f);
            AddText(identity, "Name", Shorten(card.mvpName, 13), new Vector2(0.08f, 0.38f), new Vector2(0.92f, 0.92f), ShareFont(23, 17), style.accent, FontStyle.Bold, TextAnchor.MiddleLeft);
            AddText(identity, "Role", Shorten(card.resultCopy, 30), new Vector2(0.08f, 0.04f), new Vector2(0.92f, 0.42f), ShareFont(9, 8), style.body, FontStyle.Bold, TextAnchor.MiddleLeft);
        }

        private void AddTrophyPoster(RectTransform parent, ShareCardVisualStyle style)
        {
            AddCalloutPlate(parent, style, new Vector2(0.07f, 0.38f), new Vector2(0.86f, 0.50f), Shorten(card.keyEventText, 42));
            AddText(parent, "TrophyCount", card.trophyCount.ToString(), new Vector2(0.08f, 0.25f), new Vector2(0.25f, 0.42f), ShareFont(38, 28), style.accent, FontStyle.Bold, TextAnchor.MiddleCenter);
            AddText(parent, "TrophyBest", "#1", new Vector2(0.39f, 0.25f), new Vector2(0.56f, 0.42f), ShareFont(35, 26), style.accent, FontStyle.Bold, TextAnchor.MiddleCenter);
            AddText(parent, "TrophySeason", "18", new Vector2(0.70f, 0.25f), new Vector2(0.87f, 0.42f), ShareFont(35, 26), style.accent, FontStyle.Bold, TextAnchor.MiddleCenter);
        }

        private void AddSeasonPoster(RectTransform parent, ShareCardVisualStyle style)
        {
            var chart = AddPlate(parent, "SeasonChart", new Vector2(0.12f, 0.30f), new Vector2(0.82f, 0.54f), style, 0.24f, 0.18f);
            AddText(chart, "ChartLabel", "SEASON CURVE", new Vector2(0.06f, 0.72f), new Vector2(0.94f, 0.95f), ShareFont(11, 9), style.accent, FontStyle.Bold, TextAnchor.MiddleLeft);
            AddText(chart, "ChartLine", "_  /\\  _/\\_", new Vector2(0.06f, 0.20f), new Vector2(0.94f, 0.72f), ShareFont(25, 18), style.accent, FontStyle.Bold, TextAnchor.MiddleCenter);
            AddText(chart, "ChartData", BuildStatLine(3) + "   " + BuildStatLine(4), new Vector2(0.06f, 0.02f), new Vector2(0.94f, 0.22f), ShareFont(9, 8), style.body, FontStyle.Bold, TextAnchor.MiddleCenter);
        }

        private void AddRecruitPoster(RectTransform parent, ShareCardVisualStyle style)
        {
            AddText(parent, "SignedWord", "SIGNED", new Vector2(0.08f, 0.33f), new Vector2(0.74f, 0.55f), ShareFont(39, 28), style.accent, FontStyle.Bold, TextAnchor.MiddleLeft);
            AddCalloutPlate(parent, style, new Vector2(0.08f, 0.28f), new Vector2(0.76f, 0.38f), Shorten(card.mvpName + " / " + card.resultCopy, 42));
        }

        private void AddDefaultPoster(RectTransform parent, ShareCardVisualStyle style)
        {
            AddText(parent, "DefaultMotif", style.motif.Replace("\n", " "), new Vector2(0.07f, 0.37f), new Vector2(0.78f, 0.55f), ShareFont(32, 24), style.accent, FontStyle.Bold, TextAnchor.MiddleLeft);
            AddCalloutPlate(parent, style, new Vector2(0.08f, 0.29f), new Vector2(0.84f, 0.40f), Shorten(card.resultCopy, 42));
        }

        private void AddMetricRow(RectTransform parent, ShareCardVisualStyle style)
        {
            var metrics = GetMetrics();
            for (var i = 0; i < metrics.Length; i++)
            {
                var left = 0.05f + i * 0.31f;
                var metric = RuntimeUiPrefabCatalog.InstantiateSharePosterMetric(parent);
                RuntimeUiPrefabGuard.Require(metric.rectTransform, "UI_SharePosterMetric", "rectTransform");
                RuntimeUiPrefabGuard.Require(metric.background, "UI_SharePosterMetric", "background");
                RuntimeUiPrefabGuard.Require(metric.outline, "UI_SharePosterMetric", "outline");
                RuntimeUiPrefabGuard.Require(metric.valueText, "UI_SharePosterMetric", "valueText");
                RuntimeUiPrefabGuard.Require(metric.labelText, "UI_SharePosterMetric", "labelText");
                ConfigureRect(metric.rectTransform, "PosterMetric" + i, new Vector2(left, 0.12f), new Vector2(left + 0.27f, 0.23f));
                ConfigurePlate(metric.background, metric.outline, style, 0.30f, 0.20f);
                SplitMetric(metrics[i], out var value, out var label);
                SetText(metric.valueText, Shorten(value, 10), ShareFont(20, 15), i == 0 ? style.accent : style.secondary, FontStyle.Bold, TextAnchor.MiddleLeft);
                SetText(metric.labelText, Shorten(label, 10), ShareFont(9, 8), RuntimeUiTheme.TextPrimary, FontStyle.Bold, TextAnchor.MiddleLeft);
                ConfigureBoundText(metric.valueText, ShareFont(20, 15));
                ConfigureBoundText(metric.labelText, ShareFont(9, 8));
            }
        }

        private void AddFooter(RectTransform parent, ShareCardVisualStyle style)
        {
            var footer = AddPlate(parent, "SharePosterFooter", new Vector2(0.04f, 0.03f), new Vector2(0.96f, 0.10f), style, 0.36f, 0.12f);
            AddText(footer, "FooterText", GetFooterText(), new Vector2(0.03f, 0.08f), new Vector2(0.97f, 0.92f), ShareFont(11, 9), style.body, FontStyle.Bold, TextAnchor.MiddleLeft);
        }

        private void AddTimelinePlate(RectTransform parent, ShareCardVisualStyle style, float y, string phase, string copy)
        {
            var row = RuntimeUiPrefabCatalog.InstantiateSharePosterTimeline(parent);
            RuntimeUiPrefabGuard.Require(row.rectTransform, "UI_SharePosterTimeline", "rectTransform");
            RuntimeUiPrefabGuard.Require(row.background, "UI_SharePosterTimeline", "background");
            RuntimeUiPrefabGuard.Require(row.outline, "UI_SharePosterTimeline", "outline");
            RuntimeUiPrefabGuard.Require(row.phaseText, "UI_SharePosterTimeline", "phaseText");
            RuntimeUiPrefabGuard.Require(row.copyText, "UI_SharePosterTimeline", "copyText");
            ConfigureRect(row.rectTransform, "Timeline" + phase, new Vector2(0.10f, y), new Vector2(0.72f, y + 0.075f));
            ConfigurePlate(row.background, row.outline, style, 0.30f, 0.16f);
            SetText(row.phaseText, phase, ShareFont(11, 9), style.accent, FontStyle.Bold, TextAnchor.MiddleCenter);
            SetText(row.copyText, copy, ShareFont(11, 9), RuntimeUiTheme.TextPrimary, FontStyle.Bold, TextAnchor.MiddleLeft);
        }

        private void AddCalloutPlate(RectTransform parent, ShareCardVisualStyle style, Vector2 anchorMin, Vector2 anchorMax, string text)
        {
            var callout = RuntimeUiPrefabCatalog.InstantiateSharePosterCallout(parent);
            RuntimeUiPrefabGuard.Require(callout.rectTransform, "UI_SharePosterCallout", "rectTransform");
            RuntimeUiPrefabGuard.Require(callout.background, "UI_SharePosterCallout", "background");
            RuntimeUiPrefabGuard.Require(callout.outline, "UI_SharePosterCallout", "outline");
            RuntimeUiPrefabGuard.Require(callout.bodyText, "UI_SharePosterCallout", "bodyText");
            ConfigureRect(callout.rectTransform, "PosterCallout", anchorMin, anchorMax);
            ConfigurePlate(callout.background, callout.outline, style, 0.34f, 0.16f);
            SetText(callout.bodyText, text, ShareFont(11, 9), RuntimeUiTheme.TextPrimary, FontStyle.Bold, TextAnchor.MiddleLeft);
        }

        private RectTransform AddPlate(RectTransform parent, string name, Vector2 anchorMin, Vector2 anchorMax, ShareCardVisualStyle style, float fillAlpha, float strokeAlpha)
        {
            var plate = RuntimeUiPrefabCatalog.InstantiateSharePosterPlate(parent);
            RuntimeUiPrefabGuard.Require(plate.rectTransform, "UI_SharePosterPlate", "rectTransform");
            RuntimeUiPrefabGuard.Require(plate.background, "UI_SharePosterPlate", "background");
            RuntimeUiPrefabGuard.Require(plate.outline, "UI_SharePosterPlate", "outline");
            ConfigureRect(plate.rectTransform, name, anchorMin, anchorMax);
            ConfigurePlate(plate.background, plate.outline, style, fillAlpha, strokeAlpha);
            return plate.rectTransform;
        }

        private RectTransform AddOverlayRect(RectTransform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Color color, float rotation)
        {
            var overlay = RuntimeUiPrefabCatalog.InstantiateMapOverlay(parent);
            RuntimeUiPrefabGuard.Require(overlay.rectTransform, "UI_MapOverlay", "rectTransform");
            RuntimeUiPrefabGuard.Require(overlay.background, "UI_MapOverlay", "background");
            ConfigureRect(overlay.rectTransform, name, anchorMin, anchorMax);
            overlay.rectTransform.localRotation = Quaternion.Euler(0f, 0f, rotation);
            overlay.background.color = color;
            overlay.background.raycastTarget = false;
            return overlay.rectTransform;
        }

        private Text AddText(RectTransform parent, string name, string text, Vector2 anchorMin, Vector2 anchorMax, int fontSize, Color color, FontStyle fontStyle, TextAnchor alignment)
        {
            var textPrefab = RuntimeUiPrefabCatalog.InstantiateSharePosterText(parent);
            RuntimeUiPrefabGuard.Require(textPrefab.rectTransform, "UI_SharePosterText", "rectTransform");
            RuntimeUiPrefabGuard.Require(textPrefab.labelText, "UI_SharePosterText", "labelText");
            RuntimeUiPrefabGuard.Require(textPrefab.layoutElement, "UI_SharePosterText", "layoutElement");
            RuntimeUiPrefabGuard.Require(textPrefab.shadow, "UI_SharePosterText", "shadow");
            ConfigureRect(textPrefab.rectTransform, name, anchorMin, anchorMax);
            var label = textPrefab.labelText;
            SetText(label, text, fontSize, color, fontStyle, alignment);
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Truncate;
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = Mathf.Max(7, fontSize - 5);
            label.resizeTextMaxSize = fontSize;
            textPrefab.layoutElement.ignoreLayout = true;
            textPrefab.shadow.enabled = fontStyle == FontStyle.Bold;
            return label;
        }

        private static void ConfigureRect(RectTransform rect, string name, Vector2 anchorMin, Vector2 anchorMax)
        {
            rect.gameObject.name = name;
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            var layout = rect.GetComponent<LayoutElement>();
            if (layout != null)
            {
                layout.ignoreLayout = true;
            }
        }

        private static void ConfigurePlate(Image background, Outline outline, ShareCardVisualStyle style, float fillAlpha, float strokeAlpha)
        {
            background.color = new Color(0.02f, 0.05f, 0.08f, fillAlpha);
            background.raycastTarget = false;
            outline.effectColor = ShareLayer(style.accent, strokeAlpha);
            outline.effectDistance = new Vector2(1f, -1f);
        }

        private void SetText(Text label, string text, int fontSize, Color color, FontStyle fontStyle, TextAnchor alignment)
        {
            label.font = font;
            label.text = text;
            label.fontSize = fontSize;
            label.fontStyle = fontStyle;
            label.color = color;
            label.alignment = alignment;
            label.supportRichText = true;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Overflow;
        }

        private static void ConfigureBoundText(Text label, int fontSize)
        {
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = Mathf.Max(7, fontSize - 5);
            label.resizeTextMaxSize = fontSize;
            label.verticalOverflow = VerticalWrapMode.Truncate;
            var shadow = label.gameObject.GetComponent<Shadow>();
            if (shadow != null)
            {
                shadow.effectColor = new Color(0f, 0f, 0f, 0.55f);
                shadow.effectDistance = new Vector2(1f, -1f);
            }
        }

        private string[] GetMetrics()
        {
            switch (card.cardType)
            {
                case ShareCardType.Champion:
                    return new[] { BuildStatLine(0), BuildStatLine(2), BuildStatLine(3) };
                case ShareCardType.Comeback:
                    return new[] { "早期\n抗压", "中期\n调整", "后期\n翻盘" };
                case ShareCardType.Endgame:
                    return new[] { BuildStatLine(0), BuildStatLine(4), BuildStatLine(5) };
                case ShareCardType.ClubProfile:
                    return new[] { BuildStatLine(0), BuildStatLine(1), BuildStatLine(3) };
                case ShareCardType.ClubLineup:
                case ShareCardType.Lineup:
                    return new[] { "4/4\n满编", "64\n默契", card.clubRating + "\n阵容" };
                case ShareCardType.Mvp:
                case ShareCardType.StrongestPlayer:
                    return new[] { BuildStatLine(0), BuildStatLine(2), BuildStatLine(4) };
                case ShareCardType.TrophyHonor:
                case ShareCardType.TrophyWall:
                    return new[] { BuildStatLine(0), BuildStatLine(3), BuildStatLine(2) };
                case ShareCardType.SeasonSummary:
                    return new[] { BuildStatLine(0), BuildStatLine(2), BuildStatLine(5) };
                case ShareCardType.RecruitLuck:
                    return new[] { BuildStatLine(1), BuildStatLine(3), BuildStatLine(5) };
                default:
                    return new[] { ShareCardPresenter.BuildPrimaryMetric(card), BuildStatLine(2), BuildStatLine(3) };
            }
        }

        private string GetFooterText()
        {
            switch (card.cardType)
            {
                case ShareCardType.Champion:
                    return "关键胜利信息集中展示，底板只保护短句和数据。";
                case ShareCardType.Comeback:
                    return Shorten(FirstHighlight(), 34);
                case ShareCardType.Endgame:
                    return "地图视觉保留，文本只在复杂区域使用半透明底。";
                case ShareCardType.ClubProfile:
                    return "资料集中在局部小面板，主视觉区域保持干净。";
                case ShareCardType.ClubLineup:
                case ShareCardType.Lineup:
                    return "姓名和定位用独立小承托，避免压在人物剪影上。";
                case ShareCardType.Mvp:
                case ShareCardType.StrongestPlayer:
                    return Shorten(FirstHighlight(), 34);
                case ShareCardType.TrophyHonor:
                case ShareCardType.TrophyWall:
                    return "荣誉数字放大展示，每个数字有独立阅读边界。";
                case ShareCardType.SeasonSummary:
                    return "图表区域使用低透明底，避免线条和背景混在一起。";
                case ShareCardType.RecruitLuck:
                    return "高亮词裸露展示，说明文字用小底板保护可读性。";
                default:
                    return Shorten(card.keyEventText, 34);
            }
        }

        private string GetTitle()
        {
            switch (card.cardType)
            {
                case ShareCardType.Champion:
                    return "冠军俱乐部\n封面";
                case ShareCardType.Comeback:
                    return "逆风翻盘\n战报";
                case ShareCardType.Endgame:
                    return "稳圈边\n守住排名";
                case ShareCardType.ClubProfile:
                    return "经营仪表盘\n名片";
                case ShareCardType.ClubLineup:
                case ShareCardType.Lineup:
                    return "主力阵容\n发布";
                case ShareCardType.Mvp:
                case ShareCardType.StrongestPlayer:
                    return "王牌选手\n聚光灯";
                case ShareCardType.TrophyHonor:
                case ShareCardType.TrophyWall:
                    return "奖杯荣誉\n陈列卡";
                case ShareCardType.SeasonSummary:
                    return "赛季经营\n总结";
                case ShareCardType.RecruitLuck:
                    return "明星签约\n庆祝卡";
                default:
                    return card.title;
            }
        }

        private string GetSubtitle()
        {
            switch (card.cardType)
            {
                case ShareCardType.Champion:
                    return "把胜利、MVP 和排名集中到一张强仪式感海报。";
                case ShareCardType.Comeback:
                    return "用斜切动势和时间线突出从劣势到反超的故事。";
                case ShareCardType.Endgame:
                    return "用圈层和地图小面板表达最后一圈的正确决策。";
                case ShareCardType.ClubProfile:
                    return "展示俱乐部资产、评级、粉丝和成长档案。";
                case ShareCardType.ClubLineup:
                case ShareCardType.Lineup:
                    return "四个槽位是主体，不再只是一行名单。";
                case ShareCardType.Mvp:
                case ShareCardType.StrongestPlayer:
                    return "主视觉是人，数据只服务于角色价值。";
                case ShareCardType.TrophyHonor:
                case ShareCardType.TrophyWall:
                    return "突出收集与历史，比普通战报更正式。";
                case ShareCardType.SeasonSummary:
                    return "把成长、粉丝、声望压缩成阶段成绩单。";
                case ShareCardType.RecruitLuck:
                    return "像抽到好东西的结果页，强调惊喜和稀有度。";
                default:
                    return card.resultCopy;
            }
        }

        private string BuildStatLine(int index)
        {
            return ShareCardPresenter.BuildStatLine(card, index);
        }

        private string FirstHighlight()
        {
            return ShareCardPresenter.FirstHighlight(card);
        }

        private bool IsLineupCard()
        {
            return card.cardType == ShareCardType.Lineup || card.cardType == ShareCardType.ClubLineup;
        }

        private string Shorten(string value, int maxLength)
        {
            return ShareCardPresenter.ShortenText(value, maxLength);
        }

        private int ShareFont(int vertical, int square)
        {
            return aspect == ShareAspectRatio.Vertical9x16 ? vertical : square;
        }

        private static Color ShareLayer(Color color, float alpha)
        {
            return new Color(color.r, color.g, color.b, alpha);
        }

        private static void SplitMetric(string metric, out string value, out string label)
        {
            value = string.IsNullOrEmpty(metric) ? "数据" : metric;
            label = string.Empty;
            var split = value.IndexOf('\n');
            if (split >= 0)
            {
                label = value.Substring(split + 1);
                value = value.Substring(0, split);
            }
        }

        private static string[] SplitLineup(string lineup)
        {
            var result = new string[4];
            var pieces = string.IsNullOrEmpty(lineup)
                ? new string[0]
                : lineup.IndexOf('|') >= 0
                    ? lineup.Split('|')
                    : lineup.Split(new[] { " / " }, System.StringSplitOptions.RemoveEmptyEntries);
            for (var i = 0; i < result.Length; i++)
            {
                result[i] = i < pieces.Length && !string.IsNullOrWhiteSpace(pieces[i])
                    ? pieces[i].Trim()
                    : "Slot " + (i + 1);
            }

            return result;
        }

        private static void SplitLineupSlot(string slot, out string playerName, out string roleText)
        {
            playerName = string.IsNullOrEmpty(slot) ? "Slot" : slot;
            roleText = "定位";
            var openIndex = playerName.IndexOf('(');
            var closeIndex = playerName.LastIndexOf(')');
            if (openIndex > 0 && closeIndex > openIndex)
            {
                roleText = playerName.Substring(openIndex + 1, closeIndex - openIndex - 1).Trim();
                playerName = playerName.Substring(0, openIndex).Trim();
                return;
            }

            var slashIndex = playerName.IndexOf('/');
            if (slashIndex < 0)
            {
                return;
            }

            roleText = playerName.Substring(slashIndex + 1).Trim();
            playerName = playerName.Substring(0, slashIndex).Trim();
        }
    }
}

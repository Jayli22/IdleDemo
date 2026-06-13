using System.Collections.Generic;
using IdleDemo.Share;
using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        internal List<string> RunUiAcceptanceSharePosterChecks()
        {
            var issues = new List<string>();
            if (uguiModalRoot == null)
            {
                issues.Add("Share modal root is missing.");
                return issues;
            }

            OpenUiAcceptanceShareLineupModal();

            if (currentShareCard == null || currentShareCard.cardType != ShareCardType.ClubLineup)
            {
                issues.Add("Share lineup action did not generate a ClubLineup card.");
            }

            var cardRect = FindUiAcceptanceChild(uguiModalRoot, "ShareCardPreview") as RectTransform;
            if (cardRect == null)
            {
                issues.Add("Share card preview is missing.");
            }
            else
            {
                var width = cardRect.rect.width;
                var height = cardRect.rect.height;
                if (width <= 0f || height <= 0f)
                {
                    issues.Add("Share card preview has invalid size.");
                }
                else
                {
                    var ratio = width / height;
                    if (height <= width)
                    {
                        issues.Add("Share card preview is landscape; expected a vertical poster.");
                    }

                    if (ratio < 0.73f || ratio > 0.77f)
                    {
                        issues.Add("Share card preview aspect ratio is " + ratio.ToString("0.00") + "; expected close to the v3 vertical mockup.");
                    }
                }
            }

            if (CountActiveComponents<RuntimeUiSharePreviewFramePrefab>(uguiModalRoot) <= 0)
            {
                issues.Add("Share preview must use UI_SharePreviewFrame instead of a generic rect wrapper.");
            }

            var artwork = FindUiAcceptanceChild(uguiModalRoot, "ShareCardArtwork");
            if (artwork == null || artwork.GetComponent<RuntimeUiShareLineupCardPrefab>() == null)
            {
                issues.Add("Lineup share card must use UI_ShareCard_Lineup_V3 prefab instead of runtime-built poster layout.");
            }

            ValidateSharePreviewNotClipped(issues, "ClubLineup/Vertical9x16/Default");

            for (var i = 0; i < 4; i++)
            {
                if (FindUiAcceptanceChild(uguiModalRoot, "LineupNamePlate" + i) == null)
                {
                    issues.Add("Lineup share card is missing player name plate " + i + ".");
                }
            }

            CloseShareModal();
            ClearChildren(uguiModalRoot);
            OpenUiAcceptanceShareProfileModal();
            if (currentShareCard == null || currentShareCard.cardType != ShareCardType.ClubProfile)
            {
                issues.Add("Share profile action did not generate a ClubProfile card.");
            }

            if (CountActiveComponents<RuntimeUiSharePosterTemplatePrefab>(uguiModalRoot) <= 0)
            {
                issues.Add("Non-lineup share cards must use UI_ShareCard_Poster_V3 prefab template.");
            }

            ValidateSharePreviewNotClipped(issues, "ClubProfile/Vertical9x16/Default");
            CloseShareModal();
            ClearChildren(uguiModalRoot);
            ValidateAllShareModalPreviewBounds(issues);
            return issues;
        }

        internal void OpenUiAcceptanceShareLineupModalForScreenshot()
        {
            OpenUiAcceptanceShareLineupModal();
        }

        internal void CloseUiAcceptanceShareModalForScreenshot()
        {
            CloseShareModal();
            if (uguiModalRoot != null)
            {
                ClearChildren(uguiModalRoot);
            }
        }

        private void OpenUiAcceptanceShareLineupModal()
        {
            OpenUiAcceptanceShareModal(ShareModalSource.ClubLineup, ShareAspectRatio.Vertical9x16, ShareThemeType.Default);
        }

        private void OpenUiAcceptanceShareProfileModal()
        {
            OpenUiAcceptanceShareModal(ShareModalSource.ClubProfile, ShareAspectRatio.Vertical9x16, ShareThemeType.Default);
        }

        private void OpenUiAcceptanceShareModal(ShareModalSource source, ShareAspectRatio aspect, ShareThemeType theme)
        {
            selectedShareAspect = aspect;
            selectedShareTheme = theme;
            ClearChildren(uguiModalRoot);
            switch (source)
            {
                case ShareModalSource.ClubProfile:
                    ShareClubProfile();
                    break;
                case ShareModalSource.ClubLineup:
                    ShareClubLineup();
                    break;
                case ShareModalSource.TrophyHonor:
                    ShareTrophyHonor();
                    break;
                case ShareModalSource.StrongestPlayer:
                    ShareStrongestPlayer();
                    break;
                case ShareModalSource.TrophyWall:
                    ShareTrophyWall();
                    break;
                case ShareModalSource.SeasonSummary:
                    ShareSeasonSummary();
                    break;
                case ShareModalSource.RecruitLuck:
                    ShareRecruitLuck();
                    break;
                default:
                    ShareReport();
                    break;
            }

            BuildShareModal();
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(uguiModalRoot);
        }

        private void ValidateAllShareModalPreviewBounds(List<string> issues)
        {
            var sources = new[]
            {
                ShareModalSource.ClubProfile,
                ShareModalSource.ClubLineup,
                ShareModalSource.TrophyHonor,
                ShareModalSource.StrongestPlayer,
                ShareModalSource.TrophyWall,
                ShareModalSource.SeasonSummary,
                ShareModalSource.RecruitLuck
            };

            for (var i = 0; i < sources.Length; i++)
            {
                ValidateShareModalPreviewBounds(issues, sources[i], ShareAspectRatio.Vertical9x16, ShareThemeType.Default);
                ValidateShareModalPreviewBounds(issues, sources[i], ShareAspectRatio.Square1x1, ShareThemeType.TenthAnniversary);
            }
        }

        private void ValidateShareModalPreviewBounds(List<string> issues, ShareModalSource source, ShareAspectRatio aspect, ShareThemeType theme)
        {
            var label = source + "/" + aspect + "/" + theme;
            OpenUiAcceptanceShareModal(source, aspect, theme);
            if (currentShareCard == null)
            {
                issues.Add(label + " did not generate a share card.");
            }

            ValidateSharePreviewNotClipped(issues, label);
            CloseShareModal();
            ClearChildren(uguiModalRoot);
        }

        private void ValidateSharePreviewNotClipped(List<string> issues, string label)
        {
            var preview = FindUiAcceptanceChild(uguiModalRoot, "ShareCardPreview") as RectTransform;
            var artwork = FindUiAcceptanceChild(uguiModalRoot, "ShareCardArtwork") as RectTransform;
            if (preview == null || artwork == null)
            {
                issues.Add(label + " share preview or artwork is missing.");
                return;
            }

            if (!IsUiRectInside(preview, artwork, 2f))
            {
                issues.Add(label + " artwork exceeds the preview frame and will be clipped.");
            }

            var modal = uguiModalRoot.GetComponentInChildren<RuntimeUiShareModalPrefab>(true);
            if (modal != null && !IsUiRectInside(modal.modalRoot, preview, 2f))
            {
                issues.Add(label + " preview frame exceeds the modal bounds.");
            }
        }

        private static bool IsUiRectInside(RectTransform outer, RectTransform inner, float tolerance)
        {
            var outerCorners = new Vector3[4];
            var innerCorners = new Vector3[4];
            outer.GetWorldCorners(outerCorners);
            inner.GetWorldCorners(innerCorners);
            GetBounds(outerCorners, out var outerMinX, out var outerMaxX, out var outerMinY, out var outerMaxY);
            GetBounds(innerCorners, out var innerMinX, out var innerMaxX, out var innerMinY, out var innerMaxY);
            return innerMinX >= outerMinX - tolerance
                   && innerMaxX <= outerMaxX + tolerance
                   && innerMinY >= outerMinY - tolerance
                   && innerMaxY <= outerMaxY + tolerance;
        }

        private static void GetBounds(Vector3[] corners, out float minX, out float maxX, out float minY, out float maxY)
        {
            minX = corners[0].x;
            maxX = corners[0].x;
            minY = corners[0].y;
            maxY = corners[0].y;
            for (var i = 1; i < corners.Length; i++)
            {
                minX = Mathf.Min(minX, corners[i].x);
                maxX = Mathf.Max(maxX, corners[i].x);
                minY = Mathf.Min(minY, corners[i].y);
                maxY = Mathf.Max(maxY, corners[i].y);
            }
        }
    }
}

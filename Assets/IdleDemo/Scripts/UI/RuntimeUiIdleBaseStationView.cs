using System;
using System.Collections.Generic;
using IdleDemo.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed class RuntimeUiIdleBaseStationView
    {
        private readonly IdleBaseVisualStyleResolver visualResolver;
        private readonly IdleStationType stationType;
        private readonly RectTransform root;
        private readonly Action<IdleBaseActivitySnapshot> onRecommendedClick;
        private readonly Action<IdleBaseActivitySnapshot> onDetailClick;

        private Image stationImage;
        private Image highlightImage;
        private Image statusIconImage;
        private Text titleLabel;
        private Text playerNameLabel;
        private Text statusLabel;
        private Image bubbleImage;
        private Text floatLabel;
        private RuntimeUiIdleBaseActorView actorView;

        private float floatTimer;
        private int floatIndex;
        private List<string> floatCandidates;
        private IdleBaseActivitySnapshot currentSnapshot;

        public RuntimeUiIdleBaseStationView(
            RectTransform parent,
            IdleBaseVisualStyleResolver resolver,
            IdleStationType type,
            Action<IdleBaseActivitySnapshot> recommendedClick,
            Action<IdleBaseActivitySnapshot> detailClick)
        {
            visualResolver = resolver;
            stationType = type;
            root = parent;
            onRecommendedClick = recommendedClick;
            onDetailClick = detailClick;
            CreateView();
        }

        public void UpdateView(IdleBaseActivitySnapshot snapshot, int playerIndex)
        {
            if (snapshot == null) return;
            currentSnapshot = snapshot;

            UpdateStationVisual();
            UpdateHighlight(snapshot.isRecommendedStation);
            UpdateActor(snapshot, playerIndex);
            UpdatePlayerName(snapshot.playerName);
            UpdateStatus(snapshot);
            UpdateStatusIcon(snapshot);
            floatCandidates = snapshot.floatTextCandidates;
            UpdateClickArea(snapshot);
        }

        public void UpdateFloat()
        {
            if (floatLabel == null || floatCandidates == null || floatCandidates.Count == 0) return;

            floatTimer -= Time.unscaledDeltaTime;
            if (floatTimer <= 0f)
            {
                floatTimer = UnityEngine.Random.Range(3f, 5f);
                floatIndex = (floatIndex + 1) % floatCandidates.Count;
                floatLabel.text = floatCandidates[floatIndex];
                if (bubbleImage != null)
                {
                    bubbleImage.enabled = !string.IsNullOrEmpty(floatLabel.text);
                }
            }
        }

        public void UpdateActorBob()
        {
            if (actorView != null)
            {
                actorView.UpdateBob();
            }
        }

        private void CreateView()
        {
            CreateStationImage();
            CreateHighlight();
            CreateActorView();
            CreateTitleLabel();
            CreatePlayerNameLabel();
            CreateStatusLabel();
            CreateStatusIcon();
            CreateBubbleWithFloatLabel();
            CreateClickArea();
        }

        private void CreateStationImage()
        {
            var go = new GameObject("StationImage");
            go.transform.SetParent(root, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            stationImage = go.AddComponent<Image>();
            var sprite = visualResolver.LoadStation(stationType);
            if (sprite != null)
            {
                stationImage.sprite = sprite;
                stationImage.type = Image.Type.Simple;
                stationImage.preserveAspect = true;
            }
            else
            {
                stationImage.color = visualResolver.GetStationTint(stationType) * 0.5f;
            }
        }

        private void CreateHighlight()
        {
            var go = new GameObject("RecommendHighlight");
            go.transform.SetParent(root, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(-10f, -10f);
            rect.offsetMax = new Vector2(10f, 10f);

            highlightImage = go.AddComponent<Image>();
            var sprite = visualResolver.LoadHighlight();
            if (sprite != null)
            {
                highlightImage.sprite = sprite;
                highlightImage.type = Image.Type.Sliced;
            }
            highlightImage.color = new Color(0.95f, 0.80f, 0.20f, 0.7f);
            highlightImage.enabled = false;
        }

        private void CreateActorView()
        {
            var go = new GameObject("Actor");
            go.transform.SetParent(root, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.15f, 0.1f);
            rect.anchorMax = new Vector2(0.55f, 0.65f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            actorView = new RuntimeUiIdleBaseActorView(rect, visualResolver, stationType);
        }

        private void CreateTitleLabel()
        {
            var go = new GameObject("Title");
            go.transform.SetParent(root, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.85f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.offsetMin = new Vector2(2f, 0f);
            rect.offsetMax = new Vector2(-4f, -2f);

            titleLabel = go.AddComponent<Text>();
            titleLabel.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            titleLabel.fontSize = 14;
            titleLabel.fontStyle = FontStyle.Bold;
            titleLabel.alignment = TextAnchor.MiddleCenter;
            titleLabel.color = RuntimeUiTheme.TextPrimary;
            titleLabel.text = visualResolver.GetStationTitle(stationType);
        }

        private void CreatePlayerNameLabel()
        {
            var go = new GameObject("PlayerName");
            go.transform.SetParent(root, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.7f);
            rect.anchorMax = new Vector2(1f, 0.85f);
            rect.offsetMin = new Vector2(2f, 0f);
            rect.offsetMax = new Vector2(-4f, 0f);

            playerNameLabel = go.AddComponent<Text>();
            playerNameLabel.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            playerNameLabel.fontSize = 12;
            playerNameLabel.fontStyle = FontStyle.Normal;
            playerNameLabel.alignment = TextAnchor.MiddleCenter;
            playerNameLabel.color = RuntimeUiTheme.TextSecondary;
        }

        private void CreateStatusLabel()
        {
            var go = new GameObject("Status");
            go.transform.SetParent(root, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.55f, 0.55f);
            rect.anchorMax = new Vector2(1f, 0.7f);
            rect.offsetMin = new Vector2(2f, 0f);
            rect.offsetMax = new Vector2(-4f, 0f);

            statusLabel = go.AddComponent<Text>();
            statusLabel.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            statusLabel.fontSize = 11;
            statusLabel.alignment = TextAnchor.MiddleCenter;
            statusLabel.color = RuntimeUiTheme.TextSecondary;
        }

        private void CreateStatusIcon()
        {
            var go = new GameObject("StatusIcon");
            go.transform.SetParent(root, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 0.55f);
            rect.anchorMax = new Vector2(0.15f, 0.75f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            statusIconImage = go.AddComponent<Image>();
            statusIconImage.preserveAspect = true;
            statusIconImage.enabled = false;
        }

        private void CreateBubbleWithFloatLabel()
        {
            var bubbleGo = new GameObject("FloatBubble");
            bubbleGo.transform.SetParent(root, false);
            var bubbleRect = bubbleGo.AddComponent<RectTransform>();
            bubbleRect.anchorMin = new Vector2(0.05f, 0.0f);
            bubbleRect.anchorMax = new Vector2(0.95f, 0.15f);
            bubbleRect.offsetMin = Vector2.zero;
            bubbleRect.offsetMax = Vector2.zero;

            bubbleImage = bubbleGo.AddComponent<Image>();
            var bubbleSprite = visualResolver.LoadBubble();
            if (bubbleSprite != null)
            {
                bubbleImage.sprite = bubbleSprite;
                bubbleImage.type = Image.Type.Sliced;
                bubbleImage.color = Color.white;
            }
            else
            {
                bubbleImage.color = new Color(0.1f, 0.12f, 0.18f, 0.85f);
            }
            bubbleImage.enabled = false;

            var textGo = new GameObject("FloatText");
            textGo.transform.SetParent(bubbleGo.transform, false);
            var textRect = textGo.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(8f, 2f);
            textRect.offsetMax = new Vector2(-8f, -2f);

            floatLabel = textGo.AddComponent<Text>();
            floatLabel.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            floatLabel.fontSize = 11;
            floatLabel.fontStyle = FontStyle.Bold;
            floatLabel.alignment = TextAnchor.MiddleCenter;
            floatLabel.color = RuntimeUiTheme.AccentGreen;
            floatTimer = UnityEngine.Random.Range(0f, 3f);
        }

        private void CreateClickArea()
        {
            var go = new GameObject("ClickArea");
            go.transform.SetParent(root, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var clickImage = go.AddComponent<Image>();
            clickImage.color = Color.clear;
            clickImage.raycastTarget = true;

            var button = go.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.onClick.AddListener(OnStationClicked);
        }

        private void OnStationClicked()
        {
            if (currentSnapshot == null || string.IsNullOrEmpty(currentSnapshot.playerId))
            {
                return;
            }

            if (currentSnapshot.isRecommendedStation && onRecommendedClick != null)
            {
                onRecommendedClick(currentSnapshot);
            }
            else if (onDetailClick != null)
            {
                onDetailClick(currentSnapshot);
            }
        }

        private void UpdateStationVisual()
        {
            var sprite = visualResolver.LoadStation(stationType);
            if (sprite != null && stationImage != null)
            {
                stationImage.sprite = sprite;
            }
        }

        private void UpdateHighlight(bool isRecommended)
        {
            if (highlightImage != null)
            {
                highlightImage.enabled = isRecommended;
            }
        }

        private void UpdateActor(IdleBaseActivitySnapshot snapshot, int playerIndex)
        {
            if (actorView == null) return;

            var sprite = visualResolver.LoadActor(stationType, snapshot.isFatigued, snapshot.isLowMorale);
            actorView.SetSprite(sprite);
            actorView.SetPlayerColorIndex(playerIndex);
        }

        private void UpdatePlayerName(string playerName)
        {
            if (playerNameLabel != null)
            {
                playerNameLabel.text = playerName ?? string.Empty;
            }
        }

        private void UpdateStatus(IdleBaseActivitySnapshot snapshot)
        {
            if (statusLabel == null) return;

            if (snapshot.isFatigued)
            {
                statusLabel.text = "\u75b2\u52b3";
                statusLabel.color = RuntimeUiTheme.AccentRed;
            }
            else if (snapshot.isLowMorale)
            {
                statusLabel.text = "\u4f4e\u843d";
                statusLabel.color = RuntimeUiTheme.AccentRed;
            }
            else if (snapshot.isRecommendedStation)
            {
                statusLabel.text = "\u63a8\u8350";
                statusLabel.color = RuntimeUiTheme.AccentGold;
            }
            else
            {
                statusLabel.text = snapshot.behaviorText;
                statusLabel.color = RuntimeUiTheme.TextSecondary;
            }
        }

        private void UpdateStatusIcon(IdleBaseActivitySnapshot snapshot)
        {
            if (statusIconImage == null) return;

            var iconSprite = visualResolver.LoadStatusIcon(snapshot.isFatigued, snapshot.isLowMorale, snapshot.isRecommendedStation);
            if (iconSprite != null)
            {
                statusIconImage.sprite = iconSprite;
                statusIconImage.enabled = true;
            }
            else
            {
                statusIconImage.enabled = false;
            }
        }

        private void UpdateClickArea(IdleBaseActivitySnapshot snapshot)
        {
            if (root == null) return;
            var clickArea = root.Find("ClickArea");
            if (clickArea == null) return;

            clickArea.gameObject.SetActive(!string.IsNullOrEmpty(snapshot.playerId));
        }
    }
}

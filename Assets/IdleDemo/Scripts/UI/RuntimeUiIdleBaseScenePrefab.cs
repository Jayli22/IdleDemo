using System;
using IdleDemo.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed class RuntimeUiIdleBaseScenePrefab
    {
        private readonly IdleBaseVisualStyleResolver visualResolver = new IdleBaseVisualStyleResolver();
        private readonly RectTransform root;
        private Image backgroundImage;
        private readonly RuntimeUiIdleBaseStationView[] stationViews = new RuntimeUiIdleBaseStationView[4];

        private static readonly Vector2[] StationAnchors =
        {
            new Vector2(0.22f, 0.62f),
            new Vector2(0.70f, 0.62f),
            new Vector2(0.22f, 0.27f),
            new Vector2(0.70f, 0.27f)
        };

        private static readonly IdleStationType[] StationOrder =
        {
            IdleStationType.AimTraining,
            IdleStationType.TacticReview,
            IdleStationType.StaminaRecovery,
            IdleStationType.MatchPrepare
        };

        private Action<IdleBaseActivitySnapshot> onRecommendedClick;
        private Action<IdleBaseActivitySnapshot> onDetailClick;

        public RuntimeUiIdleBaseScenePrefab(RectTransform parent, Action<IdleBaseActivitySnapshot> recommendedClick = null, Action<IdleBaseActivitySnapshot> detailClick = null)
        {
            onRecommendedClick = recommendedClick;
            onDetailClick = detailClick;
            root = CreateRoot(parent);
            CreateBackground();
            CreateStations();
        }

        public void UpdateView(IdleBaseSnapshot snapshot)
        {
            if (snapshot == null) return;

            for (int i = 0; i < stationViews.Length && i < snapshot.stations.Count; i++)
            {
                if (stationViews[i] != null && snapshot.stations[i] != null)
                {
                    stationViews[i].UpdateView(snapshot.stations[i], i);
                }
            }
        }

        public void UpdateFloats()
        {
            for (int i = 0; i < stationViews.Length; i++)
            {
                if (stationViews[i] != null)
                {
                    stationViews[i].UpdateFloat();
                    stationViews[i].UpdateActorBob();
                }
            }
        }

        public void SetActive(bool active)
        {
            if (root != null)
            {
                root.gameObject.SetActive(active);
            }
        }

        private RectTransform CreateRoot(RectTransform parent)
        {
            var go = new GameObject("IdleBaseScene");
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return rect;
        }

        private void CreateBackground()
        {
            var go = new GameObject("Background");
            go.transform.SetParent(root, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            backgroundImage = go.AddComponent<Image>();
            var bgSprite = visualResolver.LoadBackground();
            if (bgSprite != null)
            {
                backgroundImage.sprite = bgSprite;
                backgroundImage.type = Image.Type.Simple;
                backgroundImage.preserveAspect = true;
            }
            else
            {
                backgroundImage.color = new Color(0.12f, 0.14f, 0.18f, 1f);
            }
        }

        private void CreateStations()
        {
            for (int i = 0; i < 4; i++)
            {
                var stationGo = new GameObject("Station_" + StationOrder[i]);
                stationGo.transform.SetParent(root, false);
                var rect = stationGo.AddComponent<RectTransform>();
                rect.anchorMin = StationAnchors[i] - new Vector2(0.12f, 0.15f);
                rect.anchorMax = StationAnchors[i] + new Vector2(0.12f, 0.15f);
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;

                stationViews[i] = new RuntimeUiIdleBaseStationView(rect, visualResolver, StationOrder[i], onRecommendedClick, onDetailClick);
            }
        }
    }
}

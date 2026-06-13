using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed class RuntimeUiIdleBaseActorView
    {
        private readonly IdleBaseVisualStyleResolver visualResolver;
        private readonly IdleDemo.Gameplay.IdleStationType stationType;
        private Image actorImage;
        private float bobTimer;
        private Vector2 basePosition;

        public RuntimeUiIdleBaseActorView(RectTransform parent, IdleBaseVisualStyleResolver resolver, IdleDemo.Gameplay.IdleStationType type)
        {
            visualResolver = resolver;
            stationType = type;
            CreateView(parent);
        }

        public void SetSprite(Sprite sprite)
        {
            if (actorImage != null)
            {
                actorImage.sprite = sprite;
                actorImage.enabled = sprite != null;
            }
        }

        public void SetTint(Color color)
        {
            if (actorImage != null)
            {
                actorImage.color = color;
            }
        }

        public void SetPlayerColorIndex(int playerIndex)
        {
            if (actorImage == null) return;

            actorImage.color = Color.white;
        }

        private void CreateView(RectTransform parent)
        {
            var go = new GameObject("ActorImage");
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            actorImage = go.AddComponent<Image>();
            actorImage.preserveAspect = true;
            actorImage.type = Image.Type.Simple;

            var sprite = visualResolver.LoadActor(stationType, false, false);
            if (sprite != null)
            {
                actorImage.sprite = sprite;
            }

            actorImage.color = Color.white;
            basePosition = rect.anchoredPosition;
            bobTimer = Random.Range(0f, Mathf.PI * 2f);
        }

        public void UpdateBob()
        {
            if (actorImage == null) return;

            bobTimer += Time.unscaledDeltaTime * 1.5f;
            var offset = Mathf.Sin(bobTimer) * 3f;
            var rect = actorImage.rectTransform;
            rect.anchoredPosition = basePosition + new Vector2(0f, offset);
        }
    }
}

using System.IO;
using IdleDemo.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.EditorTools
{
    public static partial class IdleDemoUiPrefabBuilder
    {
        private static void SavePrefab(GameObject root, string name)
        {
            PrefabUtility.SaveAsPrefabAsset(root, Path.Combine(PrefabFolder, name + ".prefab").Replace("\\", "/"));
            Object.DestroyImmediate(root);
        }

        private static RectTransform CreateRect(string name, Transform parent = null)
        {
            return CreateRect(name, parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        }

        private static RectTransform CreateRect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            var obj = new GameObject(name, typeof(RectTransform));
            if (parent != null)
            {
                obj.transform.SetParent(parent, false);
            }

            var rect = obj.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
            return rect;
        }

        private static RectTransform CreateVerticalGroup(string name, Transform parent = null)
        {
            return CreateVerticalGroup(name, parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, 5f);
        }

        private static RectTransform CreateVerticalGroup(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax, float spacing)
        {
            var rect = CreateRect(name, parent, anchorMin, anchorMax, offsetMin, offsetMax);
            var group = rect.gameObject.AddComponent<VerticalLayoutGroup>();
            group.padding = new RectOffset((int)RuntimeUiTheme.CompactPanelPadding, (int)RuntimeUiTheme.CompactPanelPadding, (int)RuntimeUiTheme.CompactPanelPadding, (int)RuntimeUiTheme.CompactPanelPadding);
            group.spacing = spacing;
            group.childControlWidth = true;
            group.childControlHeight = true;
            group.childForceExpandWidth = true;
            group.childForceExpandHeight = false;
            return rect;
        }

        private static RectTransform CreateHorizontalGroup(string name, Transform parent = null)
        {
            return CreateHorizontalGroup(name, parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, 8f);
        }

        private static RectTransform CreateHorizontalGroup(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax, float spacing)
        {
            var rect = CreateRect(name, parent, anchorMin, anchorMax, offsetMin, offsetMax);
            var group = rect.gameObject.AddComponent<HorizontalLayoutGroup>();
            group.padding = new RectOffset((int)RuntimeUiTheme.CompactPanelPadding, (int)RuntimeUiTheme.CompactPanelPadding, 5, 5);
            group.spacing = spacing;
            group.childControlWidth = true;
            group.childControlHeight = true;
            group.childForceExpandWidth = true;
            group.childForceExpandHeight = true;
            return rect;
        }

        private static Button CreateShellButton(Transform parent, string label, int fontSize)
        {
            var rect = CreateRect("Button_" + label, parent);
            var image = AddImage(rect, RuntimeUiTheme.ButtonSurface);
            ApplyGraphicTreatment(image, RuntimeUiTheme.Stroke);
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            var layout = rect.gameObject.AddComponent<LayoutElement>();
            layout.minHeight = RuntimeUiTheme.ButtonHeight;
            layout.minWidth = RuntimeUiTheme.ButtonMinWidth;
            layout.flexibleWidth = 1f;
            var text = AddText(rect, "Label", label, fontSize, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            text.alignment = TextAnchor.MiddleCenter;
            text.rectTransform.offsetMin = new Vector2(10f, 0f);
            text.rectTransform.offsetMax = new Vector2(-10f, 0f);
            return button;
        }

        private static void ConfigureAbsoluteButton(Button button, Vector2 anchoredPosition, Vector2 size)
        {
            var rect = button.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(1f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(1f, 1f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;
            Object.DestroyImmediate(button.GetComponent<LayoutElement>());
        }

        private static void CreateProgress(Transform parent, float minX, float maxX, out Text text, out Image fill)
        {
            var frame = CreateRect("Progress", parent, new Vector2(minX, 0.18f), new Vector2(maxX, 0.82f), Vector2.zero, Vector2.zero);
            var frameImage = AddImage(frame, RuntimeUiTheme.SurfaceInset);
            ApplyGraphicTreatment(frameImage, RuntimeUiTheme.WithAlpha(RuntimeUiTheme.AccentCyan, 0.20f));
            var fillRect = CreateRect("Fill", frame, Vector2.zero, Vector2.one, new Vector2(2f, 2f), new Vector2(-2f, -2f));
            fill = AddImage(fillRect, RuntimeUiTheme.AccentGreen);
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            text = AddText(frame, "ProgressText", string.Empty, 13, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            text.alignment = TextAnchor.MiddleCenter;
        }

        private static Text AddText(Transform parent, string name, string text, int fontSize, Color color, FontStyle style)
        {
            var rect = CreateRect(name, parent);
            var label = rect.gameObject.AddComponent<Text>();
            ConfigureText(label, text, fontSize, color, style);
            return label;
        }

        private static void ConfigureText(Text label, string text, int fontSize, Color color, FontStyle style)
        {
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.text = text;
            label.fontSize = fontSize;
            label.fontStyle = style;
            label.color = color;
            label.supportRichText = true;
            label.raycastTarget = false;
        }

        private static Image AddImage(RectTransform rect, Color color)
        {
            var image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            return image;
        }

        private static void ApplyGraphicTreatment(Graphic graphic, Color stroke)
        {
            var shadow = graphic.gameObject.AddComponent<Shadow>();
            shadow.effectColor = RuntimeUiTheme.Shadow;
            shadow.effectDistance = new Vector2(2f, -2f);
            shadow.useGraphicAlpha = true;

            var outline = graphic.gameObject.AddComponent<Outline>();
            outline.effectColor = stroke;
            outline.effectDistance = new Vector2(1f, -1f);
            outline.useGraphicAlpha = true;
        }
    }
}

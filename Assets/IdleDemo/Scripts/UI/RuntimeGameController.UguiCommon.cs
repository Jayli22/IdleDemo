using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        private RectTransform AddUguiPanel(Color color)
        {
            return AddUguiPanel(uguiContentRoot, color);
        }

        private RectTransform AddUguiPanel(RectTransform parent, Color color)
        {
            var panelPrefab = RuntimeUiPrefabCatalog.InstantiatePanel(parent);
            var panel = RuntimeUiPrefabGuard.Require(panelPrefab.rectTransform, "UI_Panel", "rectTransform");
            RuntimeUiPrefabGuard.Require(panelPrefab.background, "UI_Panel", "background");
            var layout = RuntimeUiPrefabGuard.Require(panelPrefab.layoutElement, "UI_Panel", "layoutElement");
            panel.gameObject.name = "Panel";
            panelPrefab.background.color = RuntimeUiTheme.Panelize(color);

            layout.minHeight = 44f;
            layout.flexibleWidth = 1f;
            return panel;
        }

        private Text AddUguiText(string text, int fontSize, Color color, FontStyle style = FontStyle.Normal)
        {
            return AddUguiText(uguiContentRoot, text, fontSize, color, style);
        }

        private Text AddUguiText(RectTransform parent, string text, int fontSize, Color color, FontStyle style = FontStyle.Normal)
        {
            var label = CreateText(parent, text, fontSize, color, style);
            label.alignment = TextAnchor.MiddleLeft;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            var fitter = RuntimeUiPrefabGuard.Require(label.gameObject.GetComponent<ContentSizeFitter>(), "UI_Text", "ContentSizeFitter");
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var layout = RuntimeUiPrefabGuard.Require(label.gameObject.GetComponent<LayoutElement>(), "UI_Text", "LayoutElement");
            layout.flexibleWidth = 1f;
            layout.minHeight = Mathf.Max(20f, fontSize + 5f);
            return label;
        }

        private void AddUguiButtonRow(RectTransform parent, params ButtonSpec[] specs)
        {
            AddUguiButtonRow(parent, RuntimeUiTheme.ButtonMinWidth, 14, specs);
        }

        private void AddUguiButtonRow(RectTransform parent, float minButtonWidth, int fontSize, params ButtonSpec[] specs)
        {
            var row = AddUguiActionRow(parent, "ButtonRow", RuntimeUiTheme.ButtonHeight, 6f).rectTransform;
            foreach (var spec in specs)
            {
                CreateUguiButton(row, spec.label, spec.action, fontSize, minButtonWidth);
            }
        }

        private RuntimeUiActionRowPrefab AddUguiActionRow(RectTransform parent, string name, float minHeight, float spacing)
        {
            var row = RuntimeUiPrefabCatalog.InstantiateActionRow(parent);
            row.gameObject.name = name;
            row.rectTransform.anchorMin = Vector2.zero;
            row.rectTransform.anchorMax = Vector2.one;
            row.rectTransform.offsetMin = Vector2.zero;
            row.rectTransform.offsetMax = Vector2.zero;
            row.layoutElement.minHeight = minHeight;
            row.layoutElement.flexibleWidth = 1f;
            row.layoutGroup.spacing = spacing;
            return row;
        }

        private void MarkUguiDirty()
        {
            uguiDirty = true;
        }

        private static bool IsPrimaryPointerHeld()
        {
            if (Input.GetMouseButton(0))
            {
                return true;
            }

            for (var i = 0; i < Input.touchCount; i++)
            {
                var phase = Input.GetTouch(i).phase;
                if (phase == TouchPhase.Began || phase == TouchPhase.Moved || phase == TouchPhase.Stationary)
                {
                    return true;
                }
            }

            return false;
        }

        private void ShowToast(string message)
        {
            if (uguiToastRoot == null || string.IsNullOrEmpty(message))
            {
                return;
            }

            while (toastItems.Count >= 4)
            {
                var oldest = toastItems[0];
                toastItems.RemoveAt(0);
                if (oldest.rect != null)
                {
                    Destroy(oldest.rect.gameObject);
                }
            }

            RectTransform rect;
            CanvasGroup group;
            var toast = RuntimeUiPrefabCatalog.InstantiateToast(uguiToastRoot);
            toast.gameObject.name = "Toast";
            rect = toast.rectTransform;
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.sizeDelta = new Vector2(640f, 38f);
            toast.background.color = IsWarningToast(message) ? RuntimeUiTheme.WithAlpha(RuntimeUiTheme.AccentRed, 0.88f) : RuntimeUiTheme.WithAlpha(RuntimeUiTheme.AccentGreen, 0.86f);
            toast.background.raycastTarget = false;
            group = toast.canvasGroup;
            group.interactable = false;
            group.blocksRaycasts = false;
            toast.label.text = message;
            toast.label.font = uguiFont;
            toast.label.fontSize = 16;
            toast.label.color = RuntimeUiTheme.TextPrimary;
            toast.label.fontStyle = FontStyle.Bold;
            toast.label.alignment = TextAnchor.MiddleCenter;
            toast.label.horizontalOverflow = HorizontalWrapMode.Wrap;
            toast.label.verticalOverflow = VerticalWrapMode.Truncate;
            toast.label.rectTransform.offsetMin = new Vector2(14f, 2f);
            toast.label.rectTransform.offsetMax = new Vector2(-14f, -2f);

            toastItems.Add(new ToastItem
            {
                rect = rect,
                group = group,
                duration = 2.6f
            });

            uguiToastRoot.SetAsLastSibling();
            UpdateToastLayout();
        }

        private void UpdateUguiToasts()
        {
            if (toastItems.Count == 0)
            {
                return;
            }

            for (var i = toastItems.Count - 1; i >= 0; i--)
            {
                var item = toastItems[i];
                item.age += Time.unscaledDeltaTime;
                if (item.group != null)
                {
                    var fadeStart = item.duration * 0.62f;
                    item.group.alpha = item.age <= fadeStart ? 1f : Mathf.Clamp01(1f - (item.age - fadeStart) / (item.duration - fadeStart));
                }

                if (item.age >= item.duration)
                {
                    toastItems.RemoveAt(i);
                    if (item.rect != null)
                    {
                        Destroy(item.rect.gameObject);
                    }
                }
            }

            UpdateToastLayout();
        }

        private void UpdateToastLayout()
        {
            for (var i = 0; i < toastItems.Count; i++)
            {
                var item = toastItems[i];
                if (item.rect == null)
                {
                    continue;
                }

                var rise = Mathf.Min(18f, item.age * 12f);
                item.rect.anchoredPosition = new Vector2(0f, -i * 44f + rise);
            }
        }

        private static bool IsWarningToast(string message)
        {
            return message.Contains("失败")
                   || message.Contains("不足")
                   || message.Contains("尚未")
                   || message.Contains("暂无")
                   || message.Contains("不存在")
                   || message.Contains("无法")
                   || message.Contains("已满")
                   || message.Contains("需要");
        }

        private Text CreateText(Transform parent, string text, int fontSize, Color color, FontStyle style = FontStyle.Normal)
        {
            var label = RuntimeUiPrefabCatalog.InstantiateText(parent);
            label.gameObject.name = "Text";
            label.font = uguiFont;
            label.text = text;
            label.fontSize = fontSize;
            label.fontStyle = style;
            label.color = color;
            label.supportRichText = true;
            label.raycastTarget = false;
            var rect = label.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return label;
        }

        private Button CreateUguiButton(Transform parent, string label, System.Action action, int fontSize)
        {
            return CreateUguiButton(parent, label, action, fontSize, RuntimeUiTheme.ButtonMinWidth);
        }

        private Button CreateUguiButton(Transform parent, string label, System.Action action, int fontSize, float minWidth)
        {
            var prefab = RuntimeUiPrefabCatalog.InstantiateButton(parent);
            RuntimeUiPrefabGuard.Require(prefab.background, "UI_Button", "background");
            RuntimeUiPrefabGuard.Require(prefab.button, "UI_Button", "button");
            RuntimeUiPrefabGuard.Require(prefab.label, "UI_Button", "label");
            RuntimeUiPrefabGuard.Require(prefab.layoutElement, "UI_Button", "layoutElement");
            prefab.gameObject.name = "Button_" + label;
            prefab.background.color = RuntimeUiTheme.ButtonBackground(label);
            var outline = prefab.background.GetComponent<Outline>();
            if (outline != null)
            {
                outline.effectColor = RuntimeUiTheme.ButtonStroke(label);
            }

            prefab.button.onClick.RemoveAllListeners();
            prefab.button.onClick.AddListener(delegate
            {
                action();
                MarkUguiDirty();
            });

            prefab.layoutElement.minHeight = RuntimeUiTheme.ButtonHeight;
            prefab.layoutElement.minWidth = minWidth;
            prefab.layoutElement.flexibleWidth = 1f;

            prefab.label.text = label;
            prefab.label.font = uguiFont;
            prefab.label.fontSize = fontSize;
            prefab.label.color = RuntimeUiTheme.TextPrimary;
            prefab.label.fontStyle = FontStyle.Bold;
            prefab.label.alignment = TextAnchor.MiddleCenter;
            var horizontalPadding = minWidth < RuntimeUiTheme.ButtonMinWidth ? 6f : 10f;
            prefab.label.rectTransform.offsetMin = new Vector2(horizontalPadding, 0f);
            prefab.label.rectTransform.offsetMax = new Vector2(-horizontalPadding, 0f);
            return prefab.button;
        }

        private void ClearChildren(Transform parent)
        {
            for (var i = parent.childCount - 1; i >= 0; i--)
            {
                var child = parent.GetChild(i).gameObject;
                child.SetActive(false);
                Destroy(child);
            }
        }
    }
}

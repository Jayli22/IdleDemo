using UnityEngine;

namespace IdleDemo.UI
{
    public static class RuntimeUiTheme
    {
        public const float PageSpacing = 8f;
        public const float CompactSpacing = 6f;
        public const float PanelPadding = 10f;
        public const float CompactPanelPadding = 8f;
        public const float ButtonHeight = 34f;
        public const float ButtonMinWidth = 92f;
        public const float HeroHeight = 96f;
        public const float HeroStripWidth = 176f;
        public const float HeroStripHeight = 76f;
        public const float IconTileHeight = 72f;
        public const float IconSize = 48f;
        public const float SmallIconSize = 36f;
        public const float PlayerCardHeight = 124f;
        public const float TeamCardHeight = 88f;
        public const float RecruitCardHeight = 182f;
        public const float TrainingFacilityCardHeight = 132f;
        public const float TeamCandidateItemHeight = 72f;
        public const float TrainingFacilityPanelHeight = 180f;
        public const float TeamEditorPanelHeight = 414f;
        public const float ShareActionPanelHeight = 86f;
        public const float HomeTeamStatusPanelHeight = 116f;
        public const float HomePrimaryActionPanelHeight = 104f;
        public const float RecruitResourcePanelHeight = 72f;
        public const float MatchLineupPanelHeight = 146f;
        public const float ReportPlaybackControlsHeight = 42f;
        public const float SelectedPlayerPanelHeight = 216f;
        public const float MatchConfigPanelHeight = 174f;
        public const float RoleSlotHeight = 116f;

        public static readonly Color AppBackground = new Color(0.02f, 0.03f, 0.045f, 1f);
        public static readonly Color ShellSurface = new Color(0.035f, 0.052f, 0.070f, 0.96f);
        public static readonly Color Surface = new Color(0.055f, 0.078f, 0.105f, 0.88f);
        public static readonly Color SurfaceStrong = new Color(0.075f, 0.105f, 0.140f, 0.92f);
        public static readonly Color SurfaceSoft = new Color(0.040f, 0.058f, 0.078f, 0.72f);
        public static readonly Color SurfaceInset = new Color(0.018f, 0.027f, 0.038f, 0.60f);
        public static readonly Color SurfaceSelected = new Color(0.055f, 0.155f, 0.180f, 0.94f);
        public static readonly Color ButtonSurface = new Color(0.070f, 0.100f, 0.130f, 0.94f);
        public static readonly Color ButtonPrimary = new Color(0.72f, 0.46f, 0.10f, 0.96f);
        public static readonly Color ButtonSecondary = new Color(0.055f, 0.130f, 0.165f, 0.92f);
        public static readonly Color ButtonDanger = new Color(0.38f, 0.11f, 0.10f, 0.94f);
        public static readonly Color TextPrimary = new Color(0.96f, 0.98f, 1f, 1f);
        public static readonly Color TextSecondary = new Color(0.74f, 0.82f, 0.88f, 1f);
        public static readonly Color TextMuted = new Color(0.55f, 0.64f, 0.70f, 1f);
        public static readonly Color AccentGold = new Color(0.97f, 0.72f, 0.20f, 1f);
        public static readonly Color AccentCyan = new Color(0.10f, 0.80f, 1f, 1f);
        public static readonly Color AccentGreen = new Color(0.18f, 0.82f, 0.50f, 1f);
        public static readonly Color AccentRed = new Color(0.92f, 0.30f, 0.27f, 1f);
        public static readonly Color Stroke = new Color(0.18f, 0.32f, 0.40f, 0.68f);
        public static readonly Color GoldStroke = new Color(0.95f, 0.70f, 0.22f, 0.72f);
        public static readonly Color Shadow = new Color(0f, 0f, 0f, 0.42f);

        public static Color Panelize(Color source)
        {
            var color = Color.Lerp(Surface, source, 0.34f);
            color.a = Mathf.Clamp(source.a, 0.78f, 0.92f);
            return color;
        }

        public static Color PanelizeStrong(Color source)
        {
            var color = Color.Lerp(SurfaceStrong, source, 0.42f);
            color.a = Mathf.Clamp(source.a, 0.84f, 0.95f);
            return color;
        }

        public static Color WithAlpha(Color color, float alpha)
        {
            color.a = alpha;
            return color;
        }

        public static Color ButtonBackground(string label)
        {
            if (ContainsAny(label, "重置", "清空", "关闭", "失败"))
            {
                return ButtonDanger;
            }

            if (ContainsAny(label, "确认参赛", "执行训练", "签约", "刷新3名候选", "领取", "分享", "保存"))
            {
                return ButtonPrimary;
            }

            if (ContainsAny(label, "当前", "已在队中", "*"))
            {
                return SurfaceSelected;
            }

            if (ContainsAny(label, "突击", "狙击", "指挥", "支援", "稳圈边", "追空投", "均衡", "激进", "稳健"))
            {
                return ButtonSecondary;
            }

            return ButtonSurface;
        }

        public static Color ButtonStroke(string label)
        {
            if (ContainsAny(label, "确认参赛", "执行训练", "签约", "刷新3名候选", "领取", "分享", "保存"))
            {
                return GoldStroke;
            }

            if (ContainsAny(label, "重置", "清空", "关闭"))
            {
                return WithAlpha(AccentRed, 0.58f);
            }

            return Stroke;
        }

        public static Color TonePanel(int index)
        {
            switch (Mathf.Abs(index) % 5)
            {
                case 0: return new Color(0.070f, 0.105f, 0.135f, 0.88f);
                case 1: return new Color(0.080f, 0.110f, 0.090f, 0.88f);
                case 2: return new Color(0.070f, 0.095f, 0.150f, 0.88f);
                case 3: return new Color(0.095f, 0.075f, 0.125f, 0.88f);
                default: return new Color(0.100f, 0.085f, 0.060f, 0.88f);
            }
        }

        private static bool ContainsAny(string value, params string[] fragments)
        {
            if (string.IsNullOrEmpty(value))
            {
                return false;
            }

            for (var i = 0; i < fragments.Length; i++)
            {
                if (value.Contains(fragments[i]))
                {
                    return true;
                }
            }

            return false;
        }
    }
}

using IdleDemo.Gameplay;

namespace IdleDemo.UI
{
    public enum IdleBaseActorPose
    {
        Idle,
        Aim,
        Tactic,
        Recovery,
        Prepare,
        Tired
    }

    public enum IdleBaseStatusIcon
    {
        Recommend,
        Tired,
        LowMorale
    }

    public sealed class IdleBaseStationVisualSpec
    {
        public IdleStationType stationType;
        public string stationTitle;
        public ArtIconKey fallbackIcon;
        public UnityEngine.Color stationTint;
    }
}

using IdleDemo.Gameplay;
using UnityEngine;

namespace IdleDemo.UI
{
    public static class IdleBaseArtCatalog
    {
        private const string Root = "IdleDemo/Art/IdleBase/";

        public static Sprite GetBackground()
        {
            return Load(Root + "Backgrounds/idle_base_bg_training_room");
        }

        public static Sprite GetStation(IdleStationType type)
        {
            switch (type)
            {
                case IdleStationType.AimTraining:
                    return Load(Root + "Stations/idle_base_station_aim");
                case IdleStationType.TacticReview:
                    return Load(Root + "Stations/idle_base_station_tactic");
                case IdleStationType.StaminaRecovery:
                    return Load(Root + "Stations/idle_base_station_recovery");
                case IdleStationType.MatchPrepare:
                    return Load(Root + "Stations/idle_base_station_prepare");
                default:
                    return null;
            }
        }

        public static Sprite GetActor(IdleBaseActorPose pose)
        {
            switch (pose)
            {
                case IdleBaseActorPose.Idle:
                    return Load(Root + "Actors/idle_base_actor_body_01_idle");
                case IdleBaseActorPose.Aim:
                    return Load(Root + "Actors/idle_base_actor_body_01_aim");
                case IdleBaseActorPose.Tactic:
                    return Load(Root + "Actors/idle_base_actor_body_01_tactic");
                case IdleBaseActorPose.Recovery:
                    return Load(Root + "Actors/idle_base_actor_body_01_recovery");
                case IdleBaseActorPose.Prepare:
                    return Load(Root + "Actors/idle_base_actor_body_01_prepare");
                case IdleBaseActorPose.Tired:
                    return Load(Root + "Actors/idle_base_actor_body_01_tired");
                default:
                    return null;
            }
        }

        public static Sprite GetStatusIcon(IdleBaseStatusIcon type)
        {
            switch (type)
            {
                case IdleBaseStatusIcon.Recommend:
                    return Load(Root + "UI/idle_base_ui_status_recommend");
                case IdleBaseStatusIcon.Tired:
                    return Load(Root + "UI/idle_base_ui_status_tired");
                case IdleBaseStatusIcon.LowMorale:
                    return Load(Root + "UI/idle_base_ui_status_low_morale");
                default:
                    return null;
            }
        }

        public static Sprite GetRecommendHighlight()
        {
            return Load(Root + "Effects/idle_base_fx_recommend_highlight");
        }

        public static Sprite GetFloatBubble()
        {
            return Load(Root + "Effects/idle_base_fx_float_bubble");
        }

        private static Sprite Load(string path)
        {
            return Resources.Load<Sprite>(path);
        }
    }
}

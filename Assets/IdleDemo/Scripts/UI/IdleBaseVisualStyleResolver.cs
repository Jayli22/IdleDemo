using IdleDemo.Gameplay;
using UnityEngine;

namespace IdleDemo.UI
{
    public sealed class IdleBaseVisualStyleResolver
    {
        private static readonly IdleBaseStationVisualSpec[] StationSpecs =
        {
            new IdleBaseStationVisualSpec
            {
                stationType = IdleStationType.AimTraining,
                stationTitle = "\u67aa\u6cd5\u8bad\u7ec3",
                fallbackIcon = ArtIconKey.AimTraining,
                stationTint = new Color(0.8f, 0.2f, 0.2f, 1f)
            },
            new IdleBaseStationVisualSpec
            {
                stationType = IdleStationType.TacticReview,
                stationTitle = "\u6218\u672f\u590d\u76d8",
                fallbackIcon = ArtIconKey.TacticReview,
                stationTint = new Color(0.2f, 0.5f, 0.8f, 1f)
            },
            new IdleBaseStationVisualSpec
            {
                stationType = IdleStationType.StaminaRecovery,
                stationTitle = "\u4f53\u80fd\u6062\u590d",
                fallbackIcon = ArtIconKey.StaminaRecovery,
                stationTint = new Color(0.2f, 0.7f, 0.3f, 1f)
            },
            new IdleBaseStationVisualSpec
            {
                stationType = IdleStationType.MatchPrepare,
                stationTitle = "\u5907\u8d5b\u5206\u6790",
                fallbackIcon = ArtIconKey.ReplayReview,
                stationTint = new Color(0.7f, 0.5f, 0.2f, 1f)
            }
        };

        public IdleBaseStationVisualSpec GetStationSpec(IdleStationType stationType)
        {
            for (int i = 0; i < StationSpecs.Length; i++)
            {
                if (StationSpecs[i].stationType == stationType)
                {
                    return StationSpecs[i];
                }
            }

            return null;
        }

        public IdleBaseActorPose ResolveActorPose(IdleStationType stationType, bool isFatigued, bool isLowMorale)
        {
            if (isFatigued)
            {
                return IdleBaseActorPose.Tired;
            }

            if (isLowMorale)
            {
                return IdleBaseActorPose.Idle;
            }

            switch (stationType)
            {
                case IdleStationType.AimTraining:
                    return IdleBaseActorPose.Aim;
                case IdleStationType.TacticReview:
                    return IdleBaseActorPose.Tactic;
                case IdleStationType.StaminaRecovery:
                    return IdleBaseActorPose.Recovery;
                case IdleStationType.MatchPrepare:
                    return IdleBaseActorPose.Prepare;
                default:
                    return IdleBaseActorPose.Idle;
            }
        }

        public Sprite LoadBackground()
        {
            return IdleBaseArtCatalog.GetBackground();
        }

        public Sprite LoadStation(IdleStationType stationType)
        {
            return IdleBaseArtCatalog.GetStation(stationType);
        }

        public Sprite LoadActor(IdleStationType stationType, bool isFatigued, bool isLowMorale)
        {
            var pose = ResolveActorPose(stationType, isFatigued, isLowMorale);
            return IdleBaseArtCatalog.GetActor(pose);
        }

        public Sprite LoadHighlight()
        {
            return IdleBaseArtCatalog.GetRecommendHighlight();
        }

        public Sprite LoadStatusIcon(bool isFatigued, bool isLowMorale, bool isRecommended)
        {
            if (isFatigued)
            {
                return IdleBaseArtCatalog.GetStatusIcon(IdleBaseStatusIcon.Tired);
            }

            if (isLowMorale)
            {
                return IdleBaseArtCatalog.GetStatusIcon(IdleBaseStatusIcon.LowMorale);
            }

            if (isRecommended)
            {
                return IdleBaseArtCatalog.GetStatusIcon(IdleBaseStatusIcon.Recommend);
            }

            return null;
        }

        public Sprite LoadBubble()
        {
            return IdleBaseArtCatalog.GetFloatBubble();
        }

        public string GetStationTitle(IdleStationType stationType)
        {
            var spec = GetStationSpec(stationType);
            return spec != null ? spec.stationTitle : "\u672a\u77e5\u5de5\u4f4d";
        }

        public Color GetStationTint(IdleStationType stationType)
        {
            var spec = GetStationSpec(stationType);
            return spec != null ? spec.stationTint : Color.white;
        }
    }
}

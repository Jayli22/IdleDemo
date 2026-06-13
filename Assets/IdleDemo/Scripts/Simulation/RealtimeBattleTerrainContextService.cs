using System;
using IdleDemo.Data;

namespace IdleDemo.Simulation
{
    internal sealed class RealtimeBattleTerrainContext
    {
        public RealtimeBattleTile actorTile;
        public RealtimeBattleTile targetTile;
        public float coverModifier;
        public float sightModifier;
        public float exposureModifier;
        public float elevationModifier;
        public float soundModifier;
        public float bridgeRisk;
        public string reason;
    }

    internal static class RealtimeBattleTerrainContextService
    {
        public static RealtimeBattleTerrainContext Build(RealtimeBattleTileMap map, RealtimeMemberState actor, RealtimeMemberState target)
        {
            var actorTile = actor == null ? null : RealtimeBattleTileQueryService.GetTile(map, actor.currentTileId);
            var targetTile = target == null ? null : RealtimeBattleTileQueryService.GetTile(map, target.currentTileId);
            if (actorTile == null && actor != null)
            {
                actorTile = RealtimeBattleTileQueryService.WorldToTile(map, actor.x, actor.y);
            }

            if (targetTile == null && target != null)
            {
                targetTile = RealtimeBattleTileQueryService.WorldToTile(map, target.x, target.y);
            }

            var context = new RealtimeBattleTerrainContext
            {
                actorTile = actorTile,
                targetTile = targetTile,
                coverModifier = 1f,
                sightModifier = 1f,
                exposureModifier = 1f,
                elevationModifier = 1f,
                soundModifier = 1f,
                bridgeRisk = 0f,
                reason = "常规地形"
            };

            if (actorTile == null || targetTile == null)
            {
                return context;
            }

            var elevationDelta = actorTile.elevation - targetTile.elevation;
            context.coverModifier = 1f - Math.Min(0.34f, targetTile.coverScore / 260f + targetTile.indoorRatio * 0.15f);
            context.sightModifier = 1f + actorTile.sightBonus - targetTile.sightBlock * 0.35f + Math.Max(0f, elevationDelta) * 0.28f;
            context.exposureModifier = 1f + targetTile.openFieldRisk * 0.30f + targetTile.bridgeRisk * 0.24f;
            context.elevationModifier = 1f + elevationDelta * 0.32f;
            context.soundModifier = 1f + Math.Max(actorTile.soundPropagation, targetTile.soundPropagation) * 0.16f;
            context.bridgeRisk = Math.Max(actorTile.bridgeRisk, targetTile.bridgeRisk);
            context.reason = Describe(actorTile, targetTile, elevationDelta);
            return context;
        }

        public static RealtimeBattleTile ResolveMemberTile(RealtimeBattleTileMap map, RealtimeMemberState member)
        {
            if (map == null || member == null)
            {
                return null;
            }

            var tile = RealtimeBattleTileQueryService.GetTile(map, member.currentTileId);
            return tile ?? RealtimeBattleTileQueryService.WorldToTile(map, member.x, member.y);
        }

        private static string Describe(RealtimeBattleTile actorTile, RealtimeBattleTile targetTile, float elevationDelta)
        {
            if (targetTile.terrainType == RealtimeBattleTileTerrainType.Bridge)
            {
                return "桥点暴露";
            }

            if (targetTile.openFieldRisk >= 0.75f)
            {
                return "开阔地暴露";
            }

            if (targetTile.coverScore >= 65f || targetTile.indoorRatio >= 0.60f)
            {
                return "房区掩体";
            }

            if (elevationDelta >= 0.25f)
            {
                return "高地压制";
            }

            if (actorTile.terrainType == RealtimeBattleTileTerrainType.HighGround)
            {
                return "高点视野";
            }

            return "常规地形";
        }
    }
}

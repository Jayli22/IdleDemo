using System;
using System.Collections.Generic;
using IdleDemo.Data;

namespace IdleDemo.Simulation
{
    internal static class RealtimeBattleTileMapBuilder
    {
        public const int MapSize = 64;

        private sealed class TilePatch
        {
            public readonly string id;
            public readonly RealtimeBattleTileTerrainType terrain;
            public readonly int minX;
            public readonly int minY;
            public readonly int maxX;
            public readonly int maxY;
            public readonly string poiId;
            public readonly string subZoneId;
            public readonly float cover;
            public readonly float elevation;
            public readonly float loot;
            public readonly float hotdrop;
            public readonly RealtimeBattleTileTag tags;

            public TilePatch(string id, RealtimeBattleTileTerrainType terrain, int minX, int minY, int maxX, int maxY, string poiId, string subZoneId, float cover, float elevation, float loot, float hotdrop, RealtimeBattleTileTag tags)
            {
                this.id = id;
                this.terrain = terrain;
                this.minX = minX;
                this.minY = minY;
                this.maxX = maxX;
                this.maxY = maxY;
                this.poiId = poiId;
                this.subZoneId = subZoneId;
                this.cover = cover;
                this.elevation = elevation;
                this.loot = loot;
                this.hotdrop = hotdrop;
                this.tags = tags;
            }
        }

        public static RealtimeBattleTileMap BuildBermuda(List<BermudaZoneData> zones, List<BermudaSubZoneData> subZones)
        {
            var map = CreateBaseMap();
            PaintIslandMasks(map);
            PaintTerrainPatches(map, zones, subZones);
            PaintRoutes(map);
            PaintLandmarks(map, zones);
            PaintSightLanes(map);
            return map;
        }

        private static RealtimeBattleTileMap CreateBaseMap()
        {
            var map = new RealtimeBattleTileMap();
            map.tiles.Clear();
            for (var y = 0; y < MapSize; y++)
            {
                for (var x = 0; x < MapSize; x++)
                {
                    var tile = new RealtimeBattleTile
                    {
                        tileId = ToTileId(x, y),
                        x = x,
                        y = y,
                        centerX = (x + 0.5f) / MapSize,
                        centerY = (y + 0.5f) / MapSize,
                        terrainType = RealtimeBattleTileTerrainType.Water,
                        walkable = false,
                        moveCost = 8f,
                        coverScore = 4f,
                        elevation = 0f,
                        lootDensity = 0f,
                        hotdropWeight = 0f,
                        sightBlock = 0f,
                        sightBonus = 0.05f,
                        indoorRatio = 0f,
                        openFieldRisk = 0.85f,
                        waterPenalty = 1f,
                        soundPropagation = 0.72f,
                        tags = RealtimeBattleTileTag.Water
                    };
                    map.tiles.Add(tile);
                }
            }

            return map;
        }

        private static void PaintIslandMasks(RealtimeBattleTileMap map)
        {
            for (var y = 6; y <= 58; y++)
            {
                for (var x = 5; x <= 57; x++)
                {
                    var nx = (x - 31f) / 28f;
                    var ny = (y - 33f) / 27f;
                    if (nx * nx + ny * ny <= 1.05f)
                    {
                        SetTerrain(Get(map, x, y), RealtimeBattleTileTerrainType.OpenField, RealtimeBattleTileTag.MainIsland | RealtimeBattleTileTag.OpenField, true, 1.18f, 18f, 0.16f, 0.12f);
                    }
                }
            }

            for (var y = 2; y <= 15; y++)
            {
                for (var x = 39; x <= 51; x++)
                {
                    var nx = (x - 45f) / 7.2f;
                    var ny = (y - 8f) / 6.0f;
                    if (nx * nx + ny * ny <= 1.0f)
                    {
                        SetTerrain(Get(map, x, y), RealtimeBattleTileTerrainType.OpenField, RealtimeBattleTileTag.Sentosa | RealtimeBattleTileTag.OpenField, true, 1.22f, 14f, 0.12f, 0.08f);
                    }
                }
            }

            PaintCoast(map);
        }

        private static void PaintCoast(RealtimeBattleTileMap map)
        {
            for (var i = 0; i < map.tiles.Count; i++)
            {
                var tile = map.tiles[i];
                if (!tile.walkable)
                {
                    continue;
                }

                if (HasNeighborTerrain(map, tile, RealtimeBattleTileTerrainType.Water))
                {
                    SetTerrain(tile, RealtimeBattleTileTerrainType.Coast, tile.tags | RealtimeBattleTileTag.Coast, true, 1.45f, 22f, Math.Max(tile.lootDensity, 0.12f), 0.10f);
                    tile.waterPenalty = 0.25f;
                    tile.openFieldRisk = 0.70f;
                }
            }
        }

        private static void PaintTerrainPatches(RealtimeBattleTileMap map, List<BermudaZoneData> zones, List<BermudaSubZoneData> subZones)
        {
            var patches = CreateTilePatches(zones, subZones);
            for (var i = 0; i < patches.Count; i++)
            {
                ApplyPatch(map, patches[i]);
            }
        }

        private static List<TilePatch> CreateTilePatches(List<BermudaZoneData> zones, List<BermudaSubZoneData> subZones)
        {
            var patches = new List<TilePatch>
            {
                Patch("peak_core", RealtimeBattleTileTerrainType.Compound, "peak", "peak_core", 28, 29, 34, 35, 70f, 0.78f, 0.92f, 0.95f, RealtimeBattleTileTag.Compound | RealtimeBattleTileTag.Urban | RealtimeBattleTileTag.HighGround),
                Patch("peak_slope", RealtimeBattleTileTerrainType.Slope, "peak", "peak_high", 25, 27, 37, 38, 48f, 0.68f, 0.64f, 0.78f, RealtimeBattleTileTag.Slope | RealtimeBattleTileTag.HighGround),
                Patch("bimasakti_strip", RealtimeBattleTileTerrainType.Urban, "bimasakti", "bimasakti_core", 30, 22, 38, 27, 68f, 0.38f, 0.88f, 0.86f, RealtimeBattleTileTag.Urban | RealtimeBattleTileTag.Compound),
                Patch("clocktower_block", RealtimeBattleTileTerrainType.Urban, "clocktower", "clocktower_core", 18, 17, 25, 24, 72f, 0.36f, 0.90f, 0.88f, RealtimeBattleTileTag.Urban | RealtimeBattleTileTag.Compound),
                Patch("factory_yard", RealtimeBattleTileTerrainType.Industrial, "factory", "factory_core", 26, 8, 33, 14, 58f, 0.30f, 0.94f, 0.92f, RealtimeBattleTileTag.Industrial | RealtimeBattleTileTag.Compound),
                Patch("pochinok_town", RealtimeBattleTileTerrainType.Urban, "pochinok", "pochinok_core", 15, 13, 21, 19, 70f, 0.32f, 0.78f, 0.62f, RealtimeBattleTileTag.Urban | RealtimeBattleTileTag.Compound),
                Patch("mars_industry", RealtimeBattleTileTerrainType.Industrial, "mars", "mars_core", 32, 4, 39, 10, 54f, 0.32f, 0.82f, 0.58f, RealtimeBattleTileTag.Industrial | RealtimeBattleTileTag.OpenField),
                Patch("capetown_coast", RealtimeBattleTileTerrainType.Urban, "capetown", "capetown_core", 46, 10, 54, 18, 62f, 0.26f, 0.66f, 0.44f, RealtimeBattleTileTag.Urban | RealtimeBattleTileTag.Coast),
                Patch("kotatua_oldtown", RealtimeBattleTileTerrainType.Urban, "kotatua", "kotatua_core", 51, 20, 57, 27, 55f, 0.24f, 0.58f, 0.34f, RealtimeBattleTileTag.Urban),
                Patch("mill_high", RealtimeBattleTileTerrainType.HighGround, "mill", "mill_high", 43, 47, 50, 54, 48f, 0.90f, 0.78f, 0.72f, RealtimeBattleTileTag.HighGround | RealtimeBattleTileTag.Compound),
                Patch("riverside_bank", RealtimeBattleTileTerrainType.Coast, "riverside", "riverside_core", 38, 31, 45, 38, 46f, 0.34f, 0.62f, 0.46f, RealtimeBattleTileTag.Coast | RealtimeBattleTileTag.Connector),
                Patch("plantation_field", RealtimeBattleTileTerrainType.OpenField, "plantation", "plantation_core", 25, 45, 34, 53, 28f, 0.34f, 0.66f, 0.42f, RealtimeBattleTileTag.OpenField | RealtimeBattleTileTag.Vegetation),
                Patch("shipyard_industry", RealtimeBattleTileTerrainType.Industrial, "shipyard", "shipyard_core", 17, 51, 26, 58, 52f, 0.32f, 0.74f, 0.52f, RealtimeBattleTileTag.Industrial | RealtimeBattleTileTag.Coast),
                Patch("hangar_open", RealtimeBattleTileTerrainType.OpenField, "hangar", "hangar_core", 8, 35, 17, 44, 34f, 0.48f, 0.72f, 0.58f, RealtimeBattleTileTag.OpenField),
                Patch("graveyard_cover", RealtimeBattleTileTerrainType.Vegetation, "graveyard", "graveyard_core", 10, 47, 17, 54, 50f, 0.46f, 0.60f, 0.40f, RealtimeBattleTileTag.Vegetation),
                Patch("observatory_high", RealtimeBattleTileTerrainType.HighGround, "observatory", "observatory_high", 8, 26, 16, 34, 44f, 0.88f, 0.70f, 0.64f, RealtimeBattleTileTag.HighGround),
                Patch("sentosa_town", RealtimeBattleTileTerrainType.Urban, "sentosa", "sentosa_core", 40, 4, 49, 12, 56f, 0.26f, 0.64f, 0.38f, RealtimeBattleTileTag.Urban | RealtimeBattleTileTag.Sentosa | RealtimeBattleTileTag.Coast)
            };

            return patches;
        }

        private static TilePatch Patch(string id, RealtimeBattleTileTerrainType terrain, string poiId, string subZoneId, int minX, int minY, int maxX, int maxY, float cover, float elevation, float loot, float hotdrop, RealtimeBattleTileTag tags)
        {
            return new TilePatch(id, terrain, minX, minY, maxX, maxY, poiId, subZoneId, cover, elevation, loot, hotdrop, tags | RealtimeBattleTileTag.Landmark);
        }

        private static void ApplyPatch(RealtimeBattleTileMap map, TilePatch patch)
        {
            for (var y = patch.minY; y <= patch.maxY; y++)
            {
                for (var x = patch.minX; x <= patch.maxX; x++)
                {
                    var tile = Get(map, x, y);
                    if (tile == null)
                    {
                        continue;
                    }

                    SetTerrain(tile, patch.terrain, tile.tags | patch.tags, true, MoveCostForTerrain(patch.terrain), patch.cover, patch.loot, patch.hotdrop);
                    tile.poiId = patch.poiId;
                    tile.subZoneId = patch.subZoneId;
                    tile.landmarkId = patch.poiId;
                    tile.elevation = Math.Max(tile.elevation, patch.elevation);
                    tile.sightBonus = Math.Max(tile.sightBonus, patch.terrain == RealtimeBattleTileTerrainType.HighGround ? 0.45f : patch.elevation * 0.35f);
                    tile.sightBlock = Math.Max(tile.sightBlock, SightBlockForTerrain(patch.terrain));
                    tile.indoorRatio = Math.Max(tile.indoorRatio, IndoorRatioForTerrain(patch.terrain));
                    tile.openFieldRisk = patch.terrain == RealtimeBattleTileTerrainType.OpenField ? 0.82f : Math.Max(0.18f, tile.openFieldRisk * 0.70f);
                    tile.soundPropagation = SoundPropagationForTerrain(patch.terrain);
                }
            }
        }

        private static void PaintRoutes(RealtimeBattleTileMap map)
        {
            PaintRoute(map, "road_peak_bimasakti", "Peak - Bimasakti", RealtimeBattleTileTerrainType.Road, new[] { Pt(31, 32), Pt(33, 29), Pt(34, 25), Pt(34, 23) });
            PaintRoute(map, "road_peak_riverside", "Peak - Riverside", RealtimeBattleTileTerrainType.Road, new[] { Pt(33, 33), Pt(38, 35), Pt(42, 35) });
            PaintRoute(map, "road_clock_pochinok", "Clock Tower - Pochinok", RealtimeBattleTileTerrainType.Road, new[] { Pt(22, 21), Pt(19, 18), Pt(17, 16) });
            PaintRoute(map, "road_factory_mars", "Factory - Mars Electric", RealtimeBattleTileTerrainType.Road, new[] { Pt(30, 11), Pt(34, 8), Pt(37, 7) });
            PaintRoute(map, "bridge_capetown_sentosa", "Cape Town - Sentosa Bridge", RealtimeBattleTileTerrainType.Bridge, new[] { Pt(48, 14), Pt(47, 12), Pt(46, 10), Pt(45, 8) });
            PaintRoute(map, "road_mill_riverside", "Mill - Riverside", RealtimeBattleTileTerrainType.Road, new[] { Pt(47, 50), Pt(44, 44), Pt(42, 36) });
            PaintRoute(map, "road_shipyard_plantation", "Shipyard - Plantation", RealtimeBattleTileTerrainType.Road, new[] { Pt(22, 55), Pt(26, 51), Pt(30, 49) });
            PaintRoute(map, "road_hangar_observatory", "Hangar - Observatory", RealtimeBattleTileTerrainType.Road, new[] { Pt(13, 40), Pt(12, 35), Pt(12, 30) });
            PaintRoute(map, "road_bimasakti_clock", "Bimasakti - Clock Tower", RealtimeBattleTileTerrainType.Road, new[] { Pt(33, 24), Pt(29, 22), Pt(24, 21) });
            PaintRoute(map, "road_peak_plantation", "Peak - Plantation", RealtimeBattleTileTerrainType.Road, new[] { Pt(31, 35), Pt(30, 42), Pt(30, 49) });
        }

        private static void PaintRoute(RealtimeBattleTileMap map, string id, string displayName, RealtimeBattleTileTerrainType terrain, int[] points)
        {
            var route = new RealtimeBattleTileRoute { routeId = id, displayName = displayName, routeType = terrain };
            for (var i = 0; i < points.Length - 1; i++)
            {
                var x0 = points[i] % 1000;
                var y0 = points[i] / 1000;
                var x1 = points[i + 1] % 1000;
                var y1 = points[i + 1] / 1000;
                PaintLine(map, route, terrain, x0, y0, x1, y1);
            }

            map.routes.Add(route);
        }

        private static int Pt(int x, int y)
        {
            return y * 1000 + x;
        }

        private static void PaintLine(RealtimeBattleTileMap map, RealtimeBattleTileRoute route, RealtimeBattleTileTerrainType terrain, int x0, int y0, int x1, int y1)
        {
            var dx = Math.Abs(x1 - x0);
            var dy = Math.Abs(y1 - y0);
            var steps = Math.Max(dx, dy);
            for (var i = 0; i <= steps; i++)
            {
                var t = steps == 0 ? 0f : i / (float)steps;
                var x = (int)Math.Round(x0 + (x1 - x0) * t);
                var y = (int)Math.Round(y0 + (y1 - y0) * t);
                PaintRouteTile(map, route, terrain, x, y);
                if (terrain == RealtimeBattleTileTerrainType.Road)
                {
                    if (dx >= dy)
                    {
                        PaintRouteTile(map, route, terrain, x, y + 1);
                    }
                    else
                    {
                        PaintRouteTile(map, route, terrain, x + 1, y);
                    }
                }
            }
        }

        private static void PaintRouteTile(RealtimeBattleTileMap map, RealtimeBattleTileRoute route, RealtimeBattleTileTerrainType terrain, int x, int y)
        {
            var tile = Get(map, x, y);
            if (tile == null)
            {
                return;
            }

            var tags = terrain == RealtimeBattleTileTerrainType.Bridge
                ? RealtimeBattleTileTag.Bridge | RealtimeBattleTileTag.Connector
                : RealtimeBattleTileTag.Road | RealtimeBattleTileTag.Connector;
            SetTerrain(tile, terrain, tile.tags | tags, true, terrain == RealtimeBattleTileTerrainType.Bridge ? 1.28f : 0.82f, terrain == RealtimeBattleTileTerrainType.Bridge ? 14f : 10f, Math.Max(tile.lootDensity, 0.05f), tile.hotdropWeight);
            tile.bridgeRisk = terrain == RealtimeBattleTileTerrainType.Bridge ? 0.88f : Math.Max(tile.bridgeRisk, 0.18f);
            tile.openFieldRisk = terrain == RealtimeBattleTileTerrainType.Bridge ? 0.82f : Math.Max(tile.openFieldRisk, 0.66f);
            tile.sightBlock = Math.Min(tile.sightBlock, 0.12f);
            if (!route.tileIds.Contains(tile.tileId))
            {
                route.tileIds.Add(tile.tileId);
            }
        }

        private static void PaintLandmarks(RealtimeBattleTileMap map, List<BermudaZoneData> zones)
        {
            foreach (var zone in zones)
            {
                var tile = RealtimeBattleTileQueryService.FindNearestWalkableTile(map, zone.x, zone.y);
                if (tile == null)
                {
                    continue;
                }

                tile.landmarkId = zone.zoneId;
                tile.poiId = zone.zoneId;
                tile.tags |= RealtimeBattleTileTag.Landmark;
                map.landmarks.Add(new RealtimeBattleTileLandmark
                {
                    landmarkId = zone.zoneId,
                    displayName = zone.displayName,
                    poiId = zone.zoneId,
                    tileId = tile.tileId,
                    x = tile.centerX,
                    y = tile.centerY
                });
            }
        }

        private static void PaintSightLanes(RealtimeBattleTileMap map)
        {
            AddSightLane(map, "mill_riverside_sight", "Mill 高点压制 Riverside", "mill", "riverside", 0.25f);
            AddSightLane(map, "observatory_hangar_sight", "Observatory 观察 Hangar", "observatory", "hangar", 0.22f);
            AddSightLane(map, "peak_bimasakti_sight", "Peak 俯视 Bimasakti", "peak", "bimasakti", 0.18f);
        }

        private static void AddSightLane(RealtimeBattleTileMap map, string id, string label, string fromPoi, string toPoi, float bonus)
        {
            var from = map.landmarks.Find(x => x.poiId == fromPoi);
            var to = map.landmarks.Find(x => x.poiId == toPoi);
            if (from == null || to == null)
            {
                return;
            }

            map.sightLanes.Add(new RealtimeBattleSightLane
            {
                laneId = id,
                displayName = label,
                fromTileId = from.tileId,
                toTileId = to.tileId,
                rangeBonus = bonus
            });
        }

        private static void SetTerrain(RealtimeBattleTile tile, RealtimeBattleTileTerrainType terrain, RealtimeBattleTileTag tags, bool walkable, float moveCost, float cover, float loot, float hotdrop)
        {
            if (tile == null)
            {
                return;
            }

            tile.terrainType = terrain;
            tile.tags = tags;
            tile.walkable = walkable;
            tile.moveCost = moveCost;
            tile.coverScore = Math.Max(tile.coverScore, cover);
            tile.lootDensity = Math.Max(tile.lootDensity, loot);
            tile.hotdropWeight = Math.Max(tile.hotdropWeight, hotdrop);
            tile.waterPenalty = terrain == RealtimeBattleTileTerrainType.Water ? 1f : 0f;
            if (terrain == RealtimeBattleTileTerrainType.Water || terrain == RealtimeBattleTileTerrainType.Blocked)
            {
                tile.walkable = false;
            }
        }

        private static bool HasNeighborTerrain(RealtimeBattleTileMap map, RealtimeBattleTile tile, RealtimeBattleTileTerrainType terrain)
        {
            var offsets = new[,] { { 0, 1 }, { 1, 0 }, { 0, -1 }, { -1, 0 } };
            for (var i = 0; i < 4; i++)
            {
                var neighbor = Get(map, tile.x + offsets[i, 0], tile.y + offsets[i, 1]);
                if (neighbor != null && neighbor.terrainType == terrain)
                {
                    return true;
                }
            }

            return false;
        }

        private static int ToTileId(int x, int y)
        {
            return y * MapSize + x;
        }

        private static RealtimeBattleTile Get(RealtimeBattleTileMap map, int x, int y)
        {
            if (x < 0 || y < 0 || x >= map.width || y >= map.height)
            {
                return null;
            }

            return map.tiles[y * map.width + x];
        }

        private static float MoveCostForTerrain(RealtimeBattleTileTerrainType terrain)
        {
            switch (terrain)
            {
                case RealtimeBattleTileTerrainType.Road: return 0.82f;
                case RealtimeBattleTileTerrainType.Bridge: return 1.28f;
                case RealtimeBattleTileTerrainType.HighGround: return 1.35f;
                case RealtimeBattleTileTerrainType.Slope: return 1.48f;
                case RealtimeBattleTileTerrainType.Urban: return 1.15f;
                case RealtimeBattleTileTerrainType.Industrial: return 1.12f;
                case RealtimeBattleTileTerrainType.Coast: return 1.42f;
                case RealtimeBattleTileTerrainType.Vegetation: return 1.38f;
                default: return 1.18f;
            }
        }

        private static float SightBlockForTerrain(RealtimeBattleTileTerrainType terrain)
        {
            switch (terrain)
            {
                case RealtimeBattleTileTerrainType.Urban:
                case RealtimeBattleTileTerrainType.Compound:
                    return 0.48f;
                case RealtimeBattleTileTerrainType.Industrial:
                    return 0.36f;
                case RealtimeBattleTileTerrainType.Vegetation:
                    return 0.42f;
                case RealtimeBattleTileTerrainType.HighGround:
                    return 0.12f;
                default:
                    return 0.08f;
            }
        }

        private static float IndoorRatioForTerrain(RealtimeBattleTileTerrainType terrain)
        {
            if (terrain == RealtimeBattleTileTerrainType.Urban || terrain == RealtimeBattleTileTerrainType.Compound) return 0.72f;
            if (terrain == RealtimeBattleTileTerrainType.Industrial) return 0.48f;
            return 0.08f;
        }

        private static float SoundPropagationForTerrain(RealtimeBattleTileTerrainType terrain)
        {
            if (terrain == RealtimeBattleTileTerrainType.OpenField || terrain == RealtimeBattleTileTerrainType.Road || terrain == RealtimeBattleTileTerrainType.Bridge) return 0.82f;
            if (terrain == RealtimeBattleTileTerrainType.Urban || terrain == RealtimeBattleTileTerrainType.Compound) return 0.48f;
            if (terrain == RealtimeBattleTileTerrainType.Vegetation) return 0.38f;
            return 0.58f;
        }
    }
}

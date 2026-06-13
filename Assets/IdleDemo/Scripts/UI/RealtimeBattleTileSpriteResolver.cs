using IdleDemo.Data;

namespace IdleDemo.UI
{
    internal enum RealtimeBattleTileVisualFamily
    {
        Terrain,
        Road,
        Bridge,
        Coast,
        WaterEdge
    }

    internal readonly struct RealtimeBattleTileSpriteResolution
    {
        public readonly string spriteKey;
        public readonly int mask;
        public readonly RealtimeBattleTileVisualFamily visualFamily;

        public RealtimeBattleTileSpriteResolution(string spriteKey, int mask, RealtimeBattleTileVisualFamily visualFamily)
        {
            this.spriteKey = spriteKey;
            this.mask = mask;
            this.visualFamily = visualFamily;
        }
    }

    internal static class RealtimeBattleTileSpriteResolver
    {
        private const int Up = 1;
        private const int Right = 2;
        private const int Down = 4;
        private const int Left = 8;

        public static RealtimeBattleTileSpriteResolution Resolve(RealtimeBattleTileMap map, RealtimeBattleTile tile)
        {
            if (map == null || tile == null)
            {
                return new RealtimeBattleTileSpriteResolution("tile_missing", 0, RealtimeBattleTileVisualFamily.Terrain);
            }

            if (tile.terrainType == RealtimeBattleTileTerrainType.Bridge)
            {
                var mask = BuildMask(map, tile, RealtimeBattleTileTerrainType.Bridge);
                return new RealtimeBattleTileSpriteResolution("bridge_" + ResolveShape(mask), mask, RealtimeBattleTileVisualFamily.Bridge);
            }

            if (tile.terrainType == RealtimeBattleTileTerrainType.Road)
            {
                var mask = BuildMask(map, tile, RealtimeBattleTileTerrainType.Road);
                return new RealtimeBattleTileSpriteResolution("road_" + ResolveShape(mask), mask, RealtimeBattleTileVisualFamily.Road);
            }

            if (tile.terrainType == RealtimeBattleTileTerrainType.Coast)
            {
                var mask = BuildWaterMask(map, tile);
                return new RealtimeBattleTileSpriteResolution("coast_" + ResolveShape(mask), mask, RealtimeBattleTileVisualFamily.Coast);
            }

            return new RealtimeBattleTileSpriteResolution("terrain_" + tile.terrainType.ToString().ToLowerInvariant(), 0, RealtimeBattleTileVisualFamily.Terrain);
        }

        public static int BuildMask(RealtimeBattleTileMap map, RealtimeBattleTile tile, RealtimeBattleTileTerrainType terrain)
        {
            var mask = 0;
            if (Connects(map, tile.x, tile.y + 1, terrain)) mask |= Up;
            if (Connects(map, tile.x + 1, tile.y, terrain)) mask |= Right;
            if (Connects(map, tile.x, tile.y - 1, terrain)) mask |= Down;
            if (Connects(map, tile.x - 1, tile.y, terrain)) mask |= Left;
            return mask;
        }

        private static int BuildWaterMask(RealtimeBattleTileMap map, RealtimeBattleTile tile)
        {
            var mask = 0;
            if (IsWater(map, tile.x, tile.y + 1)) mask |= Up;
            if (IsWater(map, tile.x + 1, tile.y)) mask |= Right;
            if (IsWater(map, tile.x, tile.y - 1)) mask |= Down;
            if (IsWater(map, tile.x - 1, tile.y)) mask |= Left;
            return mask;
        }

        private static bool Connects(RealtimeBattleTileMap map, int x, int y, RealtimeBattleTileTerrainType terrain)
        {
            if (map == null || x < 0 || y < 0 || x >= map.width || y >= map.height)
            {
                return false;
            }

            var tile = map.tiles[y * map.width + x];
            return tile.walkable && tile.terrainType == terrain;
        }

        private static bool IsWater(RealtimeBattleTileMap map, int x, int y)
        {
            if (map == null || x < 0 || y < 0 || x >= map.width || y >= map.height)
            {
                return true;
            }

            return map.tiles[y * map.width + x].terrainType == RealtimeBattleTileTerrainType.Water;
        }

        private static string ResolveShape(int mask)
        {
            switch (mask)
            {
                case Up | Down: return "vertical";
                case Left | Right: return "horizontal";
                case Up | Right: return "corner_ne";
                case Right | Down: return "corner_se";
                case Down | Left: return "corner_sw";
                case Left | Up: return "corner_nw";
                case Left | Up | Right: return "t_north";
                case Up | Right | Down: return "t_east";
                case Right | Down | Left: return "t_south";
                case Down | Left | Up: return "t_west";
                case Up | Right | Down | Left: return "cross";
                case Up: return "end_north";
                case Right: return "end_east";
                case Down: return "end_south";
                case Left: return "end_west";
                default: return "isolated";
            }
        }
    }
}

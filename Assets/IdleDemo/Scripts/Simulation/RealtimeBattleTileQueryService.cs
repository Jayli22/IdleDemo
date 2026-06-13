using System;
using System.Collections.Generic;
using IdleDemo.Data;

namespace IdleDemo.Simulation
{
    internal static class RealtimeBattleTileQueryService
    {
        private static readonly int[,] FourWayOffsets = { { 0, 1 }, { 1, 0 }, { 0, -1 }, { -1, 0 } };
        private static readonly int[,] EightWayOffsets = { { 0, 1 }, { 1, 1 }, { 1, 0 }, { 1, -1 }, { 0, -1 }, { -1, -1 }, { -1, 0 }, { -1, 1 } };

        public static RealtimeBattleTile GetTile(RealtimeBattleTileMap map, int x, int y)
        {
            if (map == null || x < 0 || y < 0 || x >= map.width || y >= map.height)
            {
                return null;
            }

            return map.tiles[y * map.width + x];
        }

        public static RealtimeBattleTile GetTile(RealtimeBattleTileMap map, int tileId)
        {
            if (map == null || tileId < 0 || tileId >= map.tiles.Count)
            {
                return null;
            }

            return map.tiles[tileId];
        }

        public static int WorldToTileId(RealtimeBattleTileMap map, float x, float y)
        {
            if (map == null)
            {
                return -1;
            }

            var tileX = Clamp((int)Math.Floor(Clamp01(x) * map.width), 0, map.width - 1);
            var tileY = Clamp((int)Math.Floor(Clamp01(y) * map.height), 0, map.height - 1);
            return tileY * map.width + tileX;
        }

        public static RealtimeBattleTile WorldToTile(RealtimeBattleTileMap map, float x, float y)
        {
            return GetTile(map, WorldToTileId(map, x, y));
        }

        public static List<RealtimeBattleTile> GetNeighbors(RealtimeBattleTileMap map, RealtimeBattleTile tile, bool includeDiagonal)
        {
            var result = new List<RealtimeBattleTile>();
            if (map == null || tile == null)
            {
                return result;
            }

            var offsets = includeDiagonal ? EightWayOffsets : FourWayOffsets;
            var count = includeDiagonal ? 8 : 4;
            for (var i = 0; i < count; i++)
            {
                var neighbor = GetTile(map, tile.x + offsets[i, 0], tile.y + offsets[i, 1]);
                if (neighbor != null)
                {
                    result.Add(neighbor);
                }
            }

            return result;
        }

        public static RealtimeBattleTile FindNearestWalkableTile(RealtimeBattleTileMap map, float x, float y)
        {
            if (map == null)
            {
                return null;
            }

            var startId = WorldToTileId(map, x, y);
            var start = GetTile(map, startId);
            if (start != null && start.walkable)
            {
                return start;
            }

            RealtimeBattleTile best = null;
            var bestDistance = float.MaxValue;
            for (var i = 0; i < map.tiles.Count; i++)
            {
                var tile = map.tiles[i];
                if (!tile.walkable)
                {
                    continue;
                }

                var dx = tile.centerX - x;
                var dy = tile.centerY - y;
                var distance = dx * dx + dy * dy;
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = tile;
                }
            }

            return best;
        }

        public static RealtimeBattleTile FindNearestWalkableTileInPoi(RealtimeBattleTileMap map, string poiId, float x, float y)
        {
            RealtimeBattleTile best = null;
            var bestDistance = float.MaxValue;
            if (map == null)
            {
                return null;
            }

            for (var i = 0; i < map.tiles.Count; i++)
            {
                var tile = map.tiles[i];
                if (!tile.walkable || tile.poiId != poiId)
                {
                    continue;
                }

                var dx = tile.centerX - x;
                var dy = tile.centerY - y;
                var distance = dx * dx + dy * dy;
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = tile;
                }
            }

            return best ?? FindNearestWalkableTile(map, x, y);
        }

        public static List<RealtimeBattleTile> FindTilesByPoi(RealtimeBattleTileMap map, string poiId)
        {
            var result = new List<RealtimeBattleTile>();
            if (map == null || string.IsNullOrEmpty(poiId))
            {
                return result;
            }

            for (var i = 0; i < map.tiles.Count; i++)
            {
                var tile = map.tiles[i];
                if (tile.poiId == poiId && tile.walkable)
                {
                    result.Add(tile);
                }
            }

            return result;
        }

        public static bool HasLineOfSightSampled(RealtimeBattleTileMap map, int fromTileId, int toTileId, float maxBlock)
        {
            var from = GetTile(map, fromTileId);
            var to = GetTile(map, toTileId);
            if (from == null || to == null)
            {
                return false;
            }

            var dx = to.x - from.x;
            var dy = to.y - from.y;
            var steps = Math.Max(Math.Abs(dx), Math.Abs(dy));
            if (steps <= 0)
            {
                return true;
            }

            var block = 0f;
            for (var i = 1; i < steps; i++)
            {
                var t = i / (float)steps;
                var x = (int)Math.Round(from.x + dx * t);
                var y = (int)Math.Round(from.y + dy * t);
                var tile = GetTile(map, x, y);
                if (tile != null)
                {
                    block += tile.sightBlock;
                }
            }

            return block <= maxBlock;
        }

        public static bool IsInsideCircle(RealtimeBattleTile tile, RealtimeCircleState circle)
        {
            if (tile == null || circle == null)
            {
                return false;
            }

            var dx = tile.centerX - circle.centerX;
            var dy = tile.centerY - circle.centerY;
            return Math.Sqrt(dx * dx + dy * dy) <= circle.radius;
        }

        public static float DistanceTiles(RealtimeBattleTileMap map, int aTileId, int bTileId)
        {
            var a = GetTile(map, aTileId);
            var b = GetTile(map, bTileId);
            if (a == null || b == null)
            {
                return float.MaxValue;
            }

            var dx = a.centerX - b.centerX;
            var dy = a.centerY - b.centerY;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        private static float Clamp01(float value)
        {
            if (value < 0f) return 0f;
            if (value > 1f) return 1f;
            return value;
        }

        private static int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}

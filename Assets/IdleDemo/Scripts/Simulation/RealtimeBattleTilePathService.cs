using System;
using System.Collections.Generic;
using IdleDemo.Data;

namespace IdleDemo.Simulation
{
    internal static class RealtimeBattleTilePathService
    {
        public static List<int> FindPath(RealtimeBattleTileMap map, int startTileId, int targetTileId, RealtimeCircleState circle, bool avoidDamagingCircle)
        {
            var result = new List<int>();
            var start = RealtimeBattleTileQueryService.GetTile(map, startTileId);
            var target = RealtimeBattleTileQueryService.GetTile(map, targetTileId);
            if (map == null || start == null || target == null || !start.walkable || !target.walkable)
            {
                return result;
            }

            var open = new List<int> { start.tileId };
            var cameFrom = new Dictionary<int, int>();
            var gScore = new Dictionary<int, float> { [start.tileId] = 0f };
            var fScore = new Dictionary<int, float> { [start.tileId] = Heuristic(start, target) };
            var closed = new HashSet<int>();

            while (open.Count > 0)
            {
                var currentId = PopLowest(open, fScore);
                if (currentId == target.tileId)
                {
                    return Reconstruct(cameFrom, currentId);
                }

                closed.Add(currentId);
                var current = RealtimeBattleTileQueryService.GetTile(map, currentId);
                var neighbors = RealtimeBattleTileQueryService.GetNeighbors(map, current, true);
                for (var i = 0; i < neighbors.Count; i++)
                {
                    var neighbor = neighbors[i];
                    if (!neighbor.walkable || closed.Contains(neighbor.tileId))
                    {
                        continue;
                    }

                    var tentative = gScore[currentId] + Cost(current, neighbor, circle, avoidDamagingCircle);
                    float old;
                    if (gScore.TryGetValue(neighbor.tileId, out old) && tentative >= old)
                    {
                        continue;
                    }

                    cameFrom[neighbor.tileId] = currentId;
                    gScore[neighbor.tileId] = tentative;
                    fScore[neighbor.tileId] = tentative + Heuristic(neighbor, target);
                    if (!open.Contains(neighbor.tileId))
                    {
                        open.Add(neighbor.tileId);
                    }
                }
            }

            result.Add(start.tileId);
            return result;
        }

        public static RealtimeBattleTile FindBestCircleTile(RealtimeBattleTileMap map, RealtimeTeamState team, RealtimeCircleState circle)
        {
            if (map == null || circle == null)
            {
                return null;
            }

            RealtimeBattleTile best = null;
            var bestScore = float.MaxValue;
            for (var i = 0; i < map.tiles.Count; i++)
            {
                var tile = map.tiles[i];
                if (!tile.walkable || !RealtimeBattleTileQueryService.IsInsideCircle(tile, circle))
                {
                    continue;
                }

                var dx = tile.centerX - team.x;
                var dy = tile.centerY - team.y;
                var centerDistance = Distance(tile.centerX, tile.centerY, circle.centerX, circle.centerY);
                var score = (float)Math.Sqrt(dx * dx + dy * dy) + tile.moveCost * 0.04f + tile.openFieldRisk * 0.035f - tile.coverScore * 0.0008f;
                if (centerDistance > circle.radius * 0.82f)
                {
                    score += 0.08f;
                }

                if (score < bestScore)
                {
                    bestScore = score;
                    best = tile;
                }
            }

            return best;
        }

        private static float Cost(RealtimeBattleTile current, RealtimeBattleTile neighbor, RealtimeCircleState circle, bool avoidDamagingCircle)
        {
            var cost = neighbor.moveCost + neighbor.openFieldRisk * 0.45f + neighbor.bridgeRisk * 0.55f - neighbor.coverScore * 0.003f;
            if (neighbor.terrainType == RealtimeBattleTileTerrainType.Road)
            {
                cost -= 0.24f;
            }

            if (avoidDamagingCircle && circle != null && circle.damageLevel > 0 && !RealtimeBattleTileQueryService.IsInsideCircle(neighbor, circle))
            {
                cost += 5f + circle.damageLevel * 2.5f;
            }

            if (Math.Abs(current.x - neighbor.x) + Math.Abs(current.y - neighbor.y) == 2)
            {
                cost *= 1.18f;
            }

            return Math.Max(0.08f, cost);
        }

        private static float Heuristic(RealtimeBattleTile a, RealtimeBattleTile b)
        {
            return Math.Abs(a.x - b.x) + Math.Abs(a.y - b.y);
        }

        private static int PopLowest(List<int> open, Dictionary<int, float> score)
        {
            var bestIndex = 0;
            var best = float.MaxValue;
            for (var i = 0; i < open.Count; i++)
            {
                float value;
                if (!score.TryGetValue(open[i], out value))
                {
                    value = float.MaxValue;
                }

                if (value < best)
                {
                    best = value;
                    bestIndex = i;
                }
            }

            var result = open[bestIndex];
            open.RemoveAt(bestIndex);
            return result;
        }

        private static List<int> Reconstruct(Dictionary<int, int> cameFrom, int current)
        {
            var result = new List<int> { current };
            while (cameFrom.ContainsKey(current))
            {
                current = cameFrom[current];
                result.Insert(0, current);
            }

            return result;
        }

        private static float Distance(float ax, float ay, float bx, float by)
        {
            var dx = ax - bx;
            var dy = ay - by;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }
    }
}

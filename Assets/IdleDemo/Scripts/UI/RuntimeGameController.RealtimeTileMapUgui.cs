using System.Collections.Generic;
using IdleDemo.Data;
using IdleDemo.Simulation;
using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        private readonly Dictionary<string, Texture2D> realtimeTileMapTextures = new Dictionary<string, Texture2D>();

        private void AddRealtimeTileMapTerrain(RuntimeUiRealtimeBattleMapPrefab mapPrefab, RealtimeBattleTileMap tileMap)
        {
            if (tileMap == null || tileMap.tiles.Count == 0)
            {
                AddRealtimeMapBackdrop(mapPrefab);
                return;
            }

            var layer = new GameObject("RealtimeTile_TerrainLayer", typeof(RectTransform)).GetComponent<RectTransform>();
            layer.SetParent(mapPrefab.rectTransform, false);
            ConfigureUguiAnchoredRect(layer, "RealtimeTile_TerrainLayer", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var image = layer.gameObject.AddComponent<RawImage>();
            image.texture = GetRealtimeTileMapTexture(tileMap);
            image.color = Color.white;
            image.raycastTarget = false;

            AddRealtimeTileLandmarks(layer, tileMap);
            layer.SetAsFirstSibling();
            mapPrefab.overlayRoot.SetAsLastSibling();
        }

        private Texture2D GetRealtimeTileMapTexture(RealtimeBattleTileMap tileMap)
        {
            var cacheKey = BuildRealtimeTileMapTextureKey(tileMap);
            Texture2D texture;
            if (realtimeTileMapTextures.TryGetValue(cacheKey, out texture) && texture != null)
            {
                return texture;
            }

            texture = new Texture2D(tileMap.width, tileMap.height, TextureFormat.RGBA32, false);
            texture.name = "RealtimeTile_TerrainTexture_" + tileMap.mapId + "_" + tileMap.version;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Point;
            texture.hideFlags = HideFlags.DontSave;
            for (var i = 0; i < tileMap.tiles.Count; i++)
            {
                var tile = tileMap.tiles[i];
                if (tile == null || tile.x < 0 || tile.x >= tileMap.width || tile.y < 0 || tile.y >= tileMap.height)
                {
                    continue;
                }

                var resolution = RealtimeBattleTileSpriteResolver.Resolve(tileMap, tile);
                texture.SetPixel(tile.x, tile.y, GetRealtimeTileColor(tile, resolution));
            }

            texture.Apply(false, true);
            realtimeTileMapTextures[cacheKey] = texture;
            return texture;
        }

        private static string BuildRealtimeTileMapTextureKey(RealtimeBattleTileMap tileMap)
        {
            return tileMap.mapId + "#" + tileMap.version + "#" + tileMap.width + "x" + tileMap.height;
        }

        private void OnDestroy()
        {
            foreach (var texture in realtimeTileMapTextures.Values)
            {
                if (texture != null)
                {
                    Destroy(texture);
                }
            }

            realtimeTileMapTextures.Clear();
        }

        private void AddRealtimeTileLandmarks(RectTransform layer, RealtimeBattleTileMap tileMap)
        {
            for (var i = 0; i < tileMap.landmarks.Count; i++)
            {
                var landmark = tileMap.landmarks[i];
                var tile = RealtimeBattleTileQueryService.GetTile(tileMap, landmark.tileId);
                if (tile == null)
                {
                    continue;
                }

                var color = new Color(0.06f, 0.08f, 0.10f, 0.58f);
                var textColor = tile.terrainType == RealtimeBattleTileTerrainType.HighGround
                    ? new Color(0.92f, 1f, 0.72f, 0.96f)
                    : new Color(0.92f, 0.96f, 1f, 0.92f);
                var marker = AddUguiMapMarker(
                    layer,
                    "RealtimeTilePoi_" + landmark.poiId,
                    new Vector2(landmark.x, landmark.y),
                    new Vector2(landmark.x, landmark.y),
                    new Vector2(-34f, -8f),
                    new Vector2(34f, 8f),
                    color,
                    landmark.displayName,
                    7,
                    textColor);
                marker.labelText.horizontalOverflow = HorizontalWrapMode.Wrap;
                marker.labelText.verticalOverflow = VerticalWrapMode.Truncate;
            }
        }

        private static Color GetRealtimeTileColor(RealtimeBattleTile tile, RealtimeBattleTileSpriteResolution resolution)
        {
            var color = BaseRealtimeTileColor(tile);
            var elevationBoost = Mathf.Clamp01(tile.elevation) * 0.07f;
            var coverBoost = Mathf.Clamp01(tile.coverScore / 100f) * 0.045f;
            color.r = Mathf.Clamp01(color.r + elevationBoost - tile.openFieldRisk * 0.018f);
            color.g = Mathf.Clamp01(color.g + coverBoost + elevationBoost * 0.5f);
            color.b = Mathf.Clamp01(color.b + coverBoost);

            if (resolution.visualFamily == RealtimeBattleTileVisualFamily.Road)
            {
                color.a = resolution.mask == 0 ? 0.70f : 0.84f;
            }
            else if (resolution.visualFamily == RealtimeBattleTileVisualFamily.Bridge)
            {
                color.a = 0.92f;
            }
            else if (resolution.visualFamily == RealtimeBattleTileVisualFamily.Coast)
            {
                color.a = 0.86f;
            }
            else
            {
                color.a = tile.walkable ? 0.88f : 0.96f;
            }

            return color;
        }

        private static Color BaseRealtimeTileColor(RealtimeBattleTile tile)
        {
            switch (tile.terrainType)
            {
                case RealtimeBattleTileTerrainType.Water:
                    return new Color(0.055f, 0.14f, 0.20f, 0.96f);
                case RealtimeBattleTileTerrainType.Coast:
                    return new Color(0.26f, 0.43f, 0.42f, 0.86f);
                case RealtimeBattleTileTerrainType.Road:
                    return new Color(0.46f, 0.48f, 0.43f, 0.84f);
                case RealtimeBattleTileTerrainType.Bridge:
                    return new Color(0.62f, 0.56f, 0.42f, 0.92f);
                case RealtimeBattleTileTerrainType.Urban:
                    return new Color(0.24f, 0.28f, 0.32f, 0.88f);
                case RealtimeBattleTileTerrainType.Compound:
                    return new Color(0.31f, 0.31f, 0.36f, 0.90f);
                case RealtimeBattleTileTerrainType.Industrial:
                    return new Color(0.30f, 0.28f, 0.34f, 0.88f);
                case RealtimeBattleTileTerrainType.HighGround:
                    return new Color(0.30f, 0.45f, 0.34f, 0.88f);
                case RealtimeBattleTileTerrainType.Slope:
                    return new Color(0.34f, 0.43f, 0.32f, 0.88f);
                case RealtimeBattleTileTerrainType.Vegetation:
                    return new Color(0.18f, 0.40f, 0.28f, 0.88f);
                case RealtimeBattleTileTerrainType.Blocked:
                    return new Color(0.08f, 0.08f, 0.08f, 0.96f);
                default:
                    return new Color(0.25f, 0.38f, 0.27f, 0.88f);
            }
        }
    }
}

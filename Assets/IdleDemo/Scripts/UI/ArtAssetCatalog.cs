using System.Collections.Generic;
using IdleDemo.Data;
using UnityEngine;

namespace IdleDemo.UI
{
    public enum ArtBackgroundKey
    {
        ClubLobby,
        TrainingFacility,
        MatchStage,
        TacticalMap,
        ReportVictory
    }

    public enum ArtShareBackgroundKey
    {
        ResultPoster,
        ClubProfile,
        Lineup,
        PlayerSpotlight,
        TrophyWall,
        RecruitLuck
    }

    public enum ArtIconKey
    {
        Assault,
        Sniper,
        Commander,
        Support,
        AimTraining,
        WeaponTraining,
        RoleTraining,
        MapTraining,
        TacticReview,
        Teamwork,
        StaminaRecovery,
        MentalFocus,
        ReplayReview,
        Airdrop,
        SafeZone,
        Knockout
    }

    public sealed class ArtAssetCatalog
    {
        private const string ArtRoot = "IdleDemo/Art/";
        private const string PlayerPortraitSheetPath = ArtRoot + "sheet_player_portraits";
        private const string IconSheetPath = ArtRoot + "sheet_ui_icons";
        private const string RealtimeTileSheetPath = ArtRoot + "sheet_realtime_tiles";
        private const int PortraitColumns = 4;
        private const int PortraitRows = 3;
        private const int IconColumns = 4;
        private const int IconRows = 4;
        private const int RealtimeTileColumns = 8;
        private const int RealtimeTileRows = 8;

        private readonly Dictionary<string, Sprite> fullSprites = new Dictionary<string, Sprite>();
        private readonly Dictionary<string, Texture2D> textures = new Dictionary<string, Texture2D>();
        private readonly Dictionary<string, Sprite> sheetSprites = new Dictionary<string, Sprite>();
        private static readonly Dictionary<string, int> RealtimeTileSpriteIndices = BuildRealtimeTileSpriteIndices();

        public Sprite GetBackgroundSprite(ArtBackgroundKey key)
        {
            return LoadFullSprite(BackgroundPath(key));
        }

        public Sprite GetShareBackgroundSprite(ArtShareBackgroundKey key)
        {
            return LoadFullSprite(ShareBackgroundPath(key));
        }

        public Sprite GetPlayerPortraitSprite(PlayerData player)
        {
            var index = StableIndex(player == null ? string.Empty : player.playerId, PortraitColumns * PortraitRows);
            return LoadSheetSprite(PlayerPortraitSheetPath, index, PortraitColumns, PortraitRows);
        }

        public Sprite GetIconSprite(ArtIconKey key)
        {
            return LoadSheetSprite(IconSheetPath, (int)key, IconColumns, IconRows);
        }

        public Sprite GetRealtimeTileSprite(string spriteKey)
        {
            int index;
            if (string.IsNullOrEmpty(spriteKey) || !RealtimeTileSpriteIndices.TryGetValue(spriteKey, out index))
            {
                index = RealtimeTileSpriteIndices["tile_missing"];
            }

            return LoadSheetSprite(RealtimeTileSheetPath, index, RealtimeTileColumns, RealtimeTileRows);
        }

        public ArtIconKey GetRoleIcon(PlayerRole role)
        {
            switch (role)
            {
                case PlayerRole.Sniper:
                    return ArtIconKey.Sniper;
                case PlayerRole.Commander:
                    return ArtIconKey.Commander;
                case PlayerRole.Support:
                    return ArtIconKey.Support;
                default:
                    return ArtIconKey.Assault;
            }
        }

        public ArtIconKey GetTrainingIcon(TrainingFocusType focus)
        {
            switch (focus)
            {
                case TrainingFocusType.Weapon:
                    return ArtIconKey.WeaponTraining;
                case TrainingFocusType.Role:
                    return ArtIconKey.RoleTraining;
                case TrainingFocusType.Map:
                    return ArtIconKey.MapTraining;
                case TrainingFocusType.Tactic:
                    return ArtIconKey.TacticReview;
                case TrainingFocusType.Teamwork:
                    return ArtIconKey.Teamwork;
                case TrainingFocusType.Stamina:
                    return ArtIconKey.StaminaRecovery;
                case TrainingFocusType.Mental:
                    return ArtIconKey.MentalFocus;
                case TrainingFocusType.Review:
                    return ArtIconKey.ReplayReview;
                default:
                    return ArtIconKey.AimTraining;
            }
        }

        private static string BackgroundPath(ArtBackgroundKey key)
        {
            switch (key)
            {
                case ArtBackgroundKey.TrainingFacility:
                    return ArtRoot + "bg_training_facility";
                case ArtBackgroundKey.MatchStage:
                    return ArtRoot + "bg_match_stage";
                case ArtBackgroundKey.TacticalMap:
                    return ArtRoot + "bg_tactical_map";
                case ArtBackgroundKey.ReportVictory:
                    return ArtRoot + "bg_report_victory";
                default:
                    return ArtRoot + "bg_club_lobby";
            }
        }

        private static string ShareBackgroundPath(ArtShareBackgroundKey key)
        {
            switch (key)
            {
                case ArtShareBackgroundKey.ClubProfile:
                    return ArtRoot + "share_bg_club_profile";
                case ArtShareBackgroundKey.Lineup:
                    return ArtRoot + "share_bg_lineup";
                case ArtShareBackgroundKey.PlayerSpotlight:
                    return ArtRoot + "share_bg_player_spotlight";
                case ArtShareBackgroundKey.TrophyWall:
                    return ArtRoot + "share_bg_trophy_wall";
                case ArtShareBackgroundKey.RecruitLuck:
                    return ArtRoot + "share_bg_recruit_luck";
                default:
                    return ArtRoot + "share_bg_result_poster";
            }
        }

        private static Dictionary<string, int> BuildRealtimeTileSpriteIndices()
        {
            var map = new Dictionary<string, int>
            {
                { "terrain_water", 0 },
                { "terrain_openfield", 1 },
                { "terrain_vegetation", 2 },
                { "terrain_urban", 3 },
                { "terrain_industrial", 4 },
                { "terrain_highground", 5 },
                { "terrain_slope", 6 },
                { "terrain_compound", 7 },
                { "terrain_blocked", 8 },
                { "tile_missing", 9 }
            };

            AddRealtimeTileShapeIndices(map, "road_", 10);
            AddRealtimeTileShapeIndices(map, "bridge_", 26);
            AddRealtimeTileShapeIndices(map, "coast_", 42);
            return map;
        }

        private static void AddRealtimeTileShapeIndices(Dictionary<string, int> map, string prefix, int startIndex)
        {
            map[prefix + "isolated"] = startIndex;
            map[prefix + "end_north"] = startIndex + 1;
            map[prefix + "end_east"] = startIndex + 2;
            map[prefix + "end_south"] = startIndex + 3;
            map[prefix + "end_west"] = startIndex + 4;
            map[prefix + "vertical"] = startIndex + 5;
            map[prefix + "horizontal"] = startIndex + 6;
            map[prefix + "corner_ne"] = startIndex + 7;
            map[prefix + "corner_se"] = startIndex + 8;
            map[prefix + "corner_sw"] = startIndex + 9;
            map[prefix + "corner_nw"] = startIndex + 10;
            map[prefix + "t_north"] = startIndex + 11;
            map[prefix + "t_east"] = startIndex + 12;
            map[prefix + "t_south"] = startIndex + 13;
            map[prefix + "t_west"] = startIndex + 14;
            map[prefix + "cross"] = startIndex + 15;
        }

        private Sprite LoadFullSprite(string path)
        {
            Sprite sprite;
            if (fullSprites.TryGetValue(path, out sprite))
            {
                return sprite;
            }

            var texture = LoadTexture(path);
            if (texture == null)
            {
                fullSprites[path] = null;
                return null;
            }

            sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f);
            fullSprites[path] = sprite;
            return sprite;
        }

        private Sprite LoadSheetSprite(string path, int index, int columns, int rows)
        {
            var cacheKey = path + "#" + index + "#" + columns + "x" + rows;
            Sprite sprite;
            if (sheetSprites.TryGetValue(cacheKey, out sprite))
            {
                return sprite;
            }

            var texture = LoadTexture(path);
            if (texture == null)
            {
                sheetSprites[cacheKey] = null;
                return null;
            }

            var cellWidth = texture.width / columns;
            var cellHeight = texture.height / rows;
            var clampedIndex = Mathf.Clamp(index, 0, columns * rows - 1);
            var col = clampedIndex % columns;
            var row = clampedIndex / columns;
            var rect = new Rect(col * cellWidth, texture.height - (row + 1) * cellHeight, cellWidth, cellHeight);
            sprite = Sprite.Create(texture, rect, new Vector2(0.5f, 0.5f), 100f);
            sheetSprites[cacheKey] = sprite;
            return sprite;
        }

        private Texture2D LoadTexture(string path)
        {
            Texture2D texture;
            if (textures.TryGetValue(path, out texture))
            {
                return texture;
            }

            texture = Resources.Load<Texture2D>(path);
            if (texture != null)
            {
                texture.wrapMode = TextureWrapMode.Clamp;
                texture.filterMode = FilterMode.Bilinear;
            }

            textures[path] = texture;
            return texture;
        }

        private static int StableIndex(string value, int count)
        {
            if (count <= 1)
            {
                return 0;
            }

            unchecked
            {
                var hash = 23;
                if (!string.IsNullOrEmpty(value))
                {
                    for (var i = 0; i < value.Length; i++)
                    {
                        hash = hash * 31 + value[i];
                    }
                }

                return (hash & 0x7fffffff) % count;
            }
        }
    }
}

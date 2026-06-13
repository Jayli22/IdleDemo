using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace IdleDemo.EditorTools
{
    public static class IdleBaseArtImporter
    {
        private const string ArtRoot = "Assets/IdleDemo/Resources/IdleDemo/Art/IdleBase/";

        private static readonly string[] SpritePaths =
        {
            "Backgrounds/idle_base_bg_training_room.png",
            "Stations/idle_base_station_aim.png",
            "Stations/idle_base_station_tactic.png",
            "Stations/idle_base_station_recovery.png",
            "Stations/idle_base_station_prepare.png",
            "Actors/idle_base_actor_body_01_idle.png",
            "Actors/idle_base_actor_body_01_aim.png",
            "Actors/idle_base_actor_body_01_tactic.png",
            "Actors/idle_base_actor_body_01_recovery.png",
            "Actors/idle_base_actor_body_01_prepare.png",
            "Actors/idle_base_actor_body_01_tired.png",
            "Effects/idle_base_fx_recommend_highlight.png",
            "Effects/idle_base_fx_float_bubble.png",
            "UI/idle_base_ui_status_recommend.png",
            "UI/idle_base_ui_status_tired.png",
            "UI/idle_base_ui_status_low_morale.png"
        };

        private static readonly HashSet<string> AlphaPaths = new HashSet<string>
        {
            "Actors/idle_base_actor_body_01_idle.png",
            "Actors/idle_base_actor_body_01_aim.png",
            "Actors/idle_base_actor_body_01_tactic.png",
            "Actors/idle_base_actor_body_01_recovery.png",
            "Actors/idle_base_actor_body_01_prepare.png",
            "Actors/idle_base_actor_body_01_tired.png",
            "Effects/idle_base_fx_recommend_highlight.png",
            "Effects/idle_base_fx_float_bubble.png",
            "UI/idle_base_ui_status_recommend.png",
            "UI/idle_base_ui_status_tired.png",
            "UI/idle_base_ui_status_low_morale.png"
        };

        [MenuItem("IdleDemo/Import IdleBase Art as Sprite")]
        public static void ImportAll()
        {
            var imported = 0;
            foreach (var relative in SpritePaths)
            {
                var fullPath = ArtRoot + relative;
                var importer = AssetImporter.GetAtPath(fullPath) as TextureImporter;
                if (importer == null)
                {
                    Debug.LogWarning("[IdleBase Art Importer] Not found: " + fullPath);
                    continue;
                }

                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsToUnits = 100;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = AlphaPaths.Contains(relative);
                importer.SaveAndReimport();
                imported++;
            }

            Debug.Log("[IdleBase Art Importer] Imported " + imported + "/" + SpritePaths.Length + " sprites.");
        }
    }
}

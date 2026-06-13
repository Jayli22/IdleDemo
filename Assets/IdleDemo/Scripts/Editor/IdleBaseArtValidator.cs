using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace IdleDemo.EditorTools
{
    public static class IdleBaseArtValidator
    {
        private const string ArtRoot = "IdleDemo/Art/IdleBase/";

        private static readonly string[] RequiredResources =
        {
            "Backgrounds/idle_base_bg_training_room",
            "Stations/idle_base_station_aim",
            "Stations/idle_base_station_tactic",
            "Stations/idle_base_station_recovery",
            "Stations/idle_base_station_prepare",
            "Actors/idle_base_actor_body_01_idle",
            "Actors/idle_base_actor_body_01_aim",
            "Actors/idle_base_actor_body_01_tactic",
            "Actors/idle_base_actor_body_01_recovery",
            "Actors/idle_base_actor_body_01_prepare",
            "Actors/idle_base_actor_body_01_tired",
            "Effects/idle_base_fx_recommend_highlight",
            "Effects/idle_base_fx_float_bubble",
            "UI/idle_base_ui_status_recommend",
            "UI/idle_base_ui_status_tired",
            "UI/idle_base_ui_status_low_morale"
        };

        [MenuItem("IdleDemo/Validate IdleBase Art Resources")]
        public static void Validate()
        {
            var missing = new List<string>();

            foreach (var resource in RequiredResources)
            {
                var path = ArtRoot + resource;
                var sprite = Resources.Load<Sprite>(path);
                if (sprite == null)
                {
                    missing.Add(path);
                }
            }

            if (missing.Count == 0)
            {
                Debug.Log("[IdleBase Art Validator] All " + RequiredResources.Length + " manifest resources loaded successfully.");
            }
            else
            {
                Debug.LogError("[IdleBase Art Validator] Missing " + missing.Count + " resource(s):");
                foreach (var path in missing)
                {
                    Debug.LogError("  MISSING: Resources/" + path + ".png");
                }

                if (Application.isBatchMode)
                {
                    EditorApplication.Exit(1);
                }
            }
        }
    }
}

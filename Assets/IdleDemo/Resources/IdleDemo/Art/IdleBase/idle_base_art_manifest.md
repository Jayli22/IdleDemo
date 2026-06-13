# Idle Base Art Manifest

Generated with Babylon `banana2` (`gemini-3.1-flash-image-preview`) for the idle base Kairo-style visual upgrade.

## Style

- 2D chibi esports club management art.
- Kairo-style readable management scene direction, without copying any specific game.
- Crisp outlines, bright but restrained colors, sprite-like cel shading.
- No baked UI text, logos, or watermarks.

## Runtime Priority

Use these assets first for runtime scene binding:

| Purpose | Resource path under `Resources/IdleDemo/Art/IdleBase` |
|---|---|
| Base background | `Backgrounds/idle_base_bg_training_room` |
| Aim station | `Stations/idle_base_station_aim` |
| Tactic station | `Stations/idle_base_station_tactic` |
| Recovery station | `Stations/idle_base_station_recovery` |
| Match prepare station | `Stations/idle_base_station_prepare` |
| Actor idle | `Actors/idle_base_actor_body_01_idle` |
| Actor aim | `Actors/idle_base_actor_body_01_aim` |
| Actor tactic | `Actors/idle_base_actor_body_01_tactic` |
| Actor recovery | `Actors/idle_base_actor_body_01_recovery` |
| Actor prepare | `Actors/idle_base_actor_body_01_prepare` |
| Actor tired | `Actors/idle_base_actor_body_01_tired` |
| Recommend status | `UI/idle_base_ui_status_recommend` |
| Tired status | `UI/idle_base_ui_status_tired` |
| Low morale status | `UI/idle_base_ui_status_low_morale` |
| Recommend highlight | `Effects/idle_base_fx_recommend_highlight` |
| Float bubble | `Effects/idle_base_fx_float_bubble` |

## Compatibility Placeholder Names

These placeholder filenames have been overwritten with generated art so existing placeholder references do not keep showing block-out art:

- `Backgrounds/idle_base_bg_training_room_placeholder`
- `Stations/idle_base_station_aim_placeholder`
- `Stations/idle_base_station_tactic_placeholder`
- `Stations/idle_base_station_recovery_placeholder`
- `Stations/idle_base_station_prepare_placeholder`
- `Actors/idle_base_actor_body_01_idle`
- `Actors/idle_base_actor_body_01_aim`
- `Actors/idle_base_actor_body_01_tactic`
- `Actors/idle_base_actor_body_01_recovery`
- `Actors/idle_base_actor_body_01_prepare`
- `Actors/idle_base_actor_body_01_tired`

## Reference Sheets

These files are style/reference sheets. Do not bind them directly as runtime action sprites unless a future importer slices them:

- `Actors/idle_base_actor_blue_sheet`
- `Actors/idle_base_actor_red_sheet`
- `Actors/idle_base_actor_green_sheet`
- `Actors/idle_base_actor_yellow_sheet`

## Notes

- Foreground assets in `Actors`, `Stations`, and `UI` were edge-background processed after generation and now include alpha.
- `Backgrounds/idle_base_bg_training_room` is intentionally opaque.
- `idle_base_generated_contact_sheet.png` is only for review and should not be loaded at runtime.

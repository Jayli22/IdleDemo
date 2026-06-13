# 64x64 Bermuda Tile 战场地图开发计划

- 计划版本：v0.1
- 创建日期：2026-05-23
- 输入文档：`Docs/module_designs/19_bermuda_tile_battlefield_map_module.md`
- 目标版本：实时战场 Tile 化 P1+
- 状态：待执行

## 1. 开发目标

把实时战场从“背景图 + 归一化坐标移动”升级为“64x64 Bermuda Tile 真相层 + Tile 驱动移动/表现/战斗解释”。

本轮开发必须达成：

- 地图真相层有 4096 个 tile。
- Bermuda 主 POI、主岛、Sentosa、水域、道路、桥、高地、房区、工业区、开阔地可计算。
- 道路和桥支持上下左右邻接 mask 的自适应 sprite。
- 成员出生、目标、路径、快照都能追溯到 tile。
- 实时战场 UI 不再依赖单张 `TacticalMap` 作为地图主体。
- 战报和关键节点继续消费同一份实时快照，不产生第二套战场结果。

## 2. 总体拆分

```text
P0 Tile 地图真相层
-> P1 Tile 查询、sprite resolver、验证
-> P2 实时地图 UI 渲染
-> P3 成员移动接入 tile path
-> P4 搜刮、感知、战斗接入地形上下文
-> P5 战报/回放解释接入 tile
```

每个阶段都必须保持 Unity 可编译、自动化测试可运行；不能等到最后一次性修。

## 3. 代码 owner

| Owner | 文件 | 责任 |
|---|---|---|
| Tile 数据模型 | `Assets/IdleDemo/Scripts/Data/RealtimeBattleTileModels.cs` | terrain enum、tile、landmark、route、sight lane、sprite key |
| Tile 地图构建 | `Assets/IdleDemo/Scripts/Simulation/RealtimeBattleTileMapBuilder.cs` | 64x64 地图、主岛/Sentosa、水域、POI、道路、桥、高地、房区 patch |
| Tile 查询 | `Assets/IdleDemo/Scripts/Simulation/RealtimeBattleTileQueryService.cs` | 坐标转 tile、邻居、最近可行走 tile、POI 查询、line sampling |
| Tile 路径 | `Assets/IdleDemo/Scripts/Simulation/RealtimeBattleTilePathService.cs` | A*、moveCost、圈压、桥点风险、缓存 |
| 地形上下文 | `Assets/IdleDemo/Scripts/Simulation/RealtimeBattleTerrainContextService.cs` | cover、elevation、sight、sound、open field、bridge risk |
| Sprite 解析 | `Assets/IdleDemo/Scripts/UI/RealtimeBattleTileSpriteResolver.cs` | 4-bit mask、road/bridge/coast fallback、sprite key |
| Tile UI | `Assets/IdleDemo/Scripts/UI/RuntimeGameController.RealtimeTileMapUgui.cs` | 静态 tile 层、POI、道路桥、水域、高地、动态 overlay |
| 自动化测试 | `Assets/IdleDemo/Scripts/Tests/IdleDemoAutomationSuite.cs` | tile map、sprite resolver、路径、快照、战报统一验证 |

依赖方向固定为：UI -> Snapshot/Presenter -> Simulation Services -> TileMap/Data。UI 不拥有 gameplay 规则。

## 4. 阶段计划

### P0：Tile 数据模型和静态 Bermuda 地图

目标：先把 64x64 Bermuda 地图真相层建出来，不接 UI 和移动。

任务：

- 新增 `RealtimeBattleTileTerrainType`、`RealtimeBattleTileTag`、`RealtimeBattleTile`、`RealtimeBattleTileMap`。
- 新增 `RealtimeBattleTileMapBuilder.BuildBermuda()`.
- 从现有 `RealtimeBattleMapData.CreateZones()` 继承 16 个 POI 坐标和权重。
- 生成主岛/Sentosa 的 walkable mask、水域、岸线、桥、主路、基础 POI patch。
- 写入 `lootDensity`、`coverScore`、`elevation`、`openFieldRisk`、`bridgeRisk`。

验收：

- `bermuda_tile_map_has_4096_tiles`
- `bermuda_tile_map_pois_are_walkable`
- `bermuda_tile_map_sentosa_requires_bridge_or_valid_route`
- `realtime_tile_seed_is_stable`

### P1：Tile 查询和自适应 sprite resolver

目标：把 tile 地图变成可用 API，并把道路/桥 sprite mask 固定下来。

任务：

- 实现 `GetTile(x,y)`、`WorldToTileId(x,y)`、`TileIdToWorld(tileId)`。
- 实现 4 向/8 向邻接查询。
- 实现 `FindNearestWalkableTile`、`FindTilesByPoi`、`HasLineOfSightSampled`。
- 实现 `RealtimeBattleTileSpriteResolver`。
- 道路和桥使用上下左右 4-bit mask：竖路、横路、弯路、T 字、十字、端点、孤立段。
- sprite 缺失时 fallback 到色块/线段。

验收：

- `realtime_tile_sprite_resolver_matches_road_masks`
- `realtime_tile_sprite_resolver_falls_back_when_sprite_missing`
- 路径和 sprite resolver 都不依赖 UGUI 实例。

### P2：实时地图 UI 渲染

目标：玩家能看到 64x64 Tile Bermuda 地图，而不是单张背景图。

任务：

- 新增 `RuntimeGameController.RealtimeTileMapUgui.cs`。
- 在实时战场页替换 `TacticalMap` 主背景为 tile 地形层。
- 渲染层级：地形、水域/岸线、道路桥、POI 标签、圈、队员、事件。
- 静态 tile 层只构建一次，snapshot 切换只刷新动态 overlay。
- 暂不接正式 sprite atlas 时，先用 resolver 输出的 key + fallback color 表现。

验收：

- `ReportRealtime` 页面可见 64x64 地形差异。
- 道路按 mask 显示方向关系。
- 成员、圈、事件 overlay 不被地形层遮挡。
- UI 代码只读 tile map 和 snapshot，不写模拟结果。

### P3：成员出生、目标和移动接入 Tile Path

目标：人物移动和 tile 产生真实关系。

任务：

- 给 `RealtimeMemberState` 增加 `currentTileId`、`targetTileId`、`pathTileIds` 或等价轻量字段。
- 给 `RealtimeTeamState` 增加 `targetTileId`，保留 `x/y` 作为显示兼容。
- 跳点、搜刮目标、集合点、进圈目标从 POI/SubZone 映射到 tile。
- `RealtimeBattleMovementSystem` 接入 `RealtimeBattleTilePathService`。
- 成员沿 path 推进，`x/y` 由 tile center 或路径插值更新。
- 圈外路线优先找安全区内可行走 tile。

验收：

- `realtime_members_spawn_on_walkable_tiles`
- `realtime_member_paths_do_not_cross_blocked_or_water_tiles`
- Sentosa 到主岛不能穿水直达。
- Peak / Factory / Clock Tower 内部成员能分散到不同 tile 搜刮。
- 现有 `realtime_seed_is_stable`、`realtime_snapshots_are_detached` 继续通过。

### P4：搜刮、感知、战斗读取地形上下文

目标：地形不只是显示，开始影响战局。

任务：

- `RealtimeBattleLootSystem` 读取 tile `lootDensity` 和 POI 搜刮衰减。
- `RealtimeBattlePerceptionSystem` 读取 `sightBlock`、`sightBonus`、`elevation`、`soundPropagation`。
- `RealtimeBattleCombatSystem` 读取 cover、indoor、openField、bridgeRisk。
- `RealtimeBattleTerrainContextService` 统一输出战斗上下文，避免各系统重复计算。
- 事件日志补充 tile/POI/地形原因字段或可读文本。

验收：

- 高地能提高远点发现/压制。
- 房区降低瞬间团灭概率，增加拉扯和救援机会。
- 桥和开阔地更容易触发压制、卡点或第三方。
- 现有真实感测试不退化：成员分散、撤退/救援、圈目标安全、事件流完整。

### P5：战报、关键节点和回放统一

目标：战报能解释 tile 地形原因，但不生成第二套结果。

任务：

- `RealtimeBattleSnapshot` 输出成员 tile、队伍 tile、关键事件 tile。
- `BattlefieldFrame.snapshotTime` 继续追溯实时快照。
- 战报关键节点显示 POI、路线、桥点、高地、房区等解释。
- `RealtimeTimelineBuilder` 保留完整事件顺序，并能引用 tile 语义。

验收：

- `report_uses_realtime_tile_snapshots`
- `report_uses_realtime_frames` 继续通过。
- 时间线事件仍是 factual ordered stream。
- 战报能解释“过桥被卡”“高地压制”“房区救援成功”等原因。

## 5. 执行顺序和提交粒度

建议按 6 个小批次推进：

| 批次 | 内容 | 可独立验证 |
|---|---|---|
| Batch 1 | Tile models + map builder + map tests | 是 |
| Batch 2 | Query service + sprite resolver + resolver tests | 是 |
| Batch 3 | Tile UI 静态渲染 + realtime 页面接入 | 是 |
| Batch 4 | 成员 tile 字段 + spawn/target/path 接入 | 是 |
| Batch 5 | loot/perception/combat terrain context | 是 |
| Batch 6 | report/timeline tile 解释 + full validation/build/smoke | 是 |

每个 batch 完成后都跑自动化测试；Batch 3、6 必须额外跑 UI prefab validation / player smoke。

## 6. 验证路径

### 每批最小验证

- `IdleDemo.Tests.IdleDemoAutomationSuite.RunOrThrow`
- `IdleDemo.EditorTools.DemoSceneAndBuildTools.RunBasicValidation`

### UI 或 prefab 相关批次

- `IdleDemo.EditorTools.IdleDemoUiPrefabBuilder.RunPrefabValidation`
- 打开实时战场页验收 tile 地形、道路 mask、overlay 层级。

### 最终交付验证

- Unity batch validation 通过。
- Windows build 成功。
- Player smoke 日志包含明确通过标记。
- 检查 `Logs/player-smoke.log`，不能只看进程 exit code。

## 7. 风险控制

| 风险 | 控制 |
|---|---|
| 一次性改动过大 | 按 Batch 1-6 分段，先真相层，再 UI，再移动，再战斗 |
| UI 渲染 4096 tile 过重 | 静态层缓存；必要时 64 row prefab 或 mesh 合批 |
| Tile 规则散落 | 地形查询全部走 `RealtimeBattleTerrainContextService` |
| 旧 `x/y` 消费方断裂 | 改造期保留 `x/y`，tile 为真相，坐标为显示兼容 |
| 路径规划影响性能 | 只在目标变化时寻路，缓存 POI 常用路径，远端 AI 低频更新 |
| 战报和实时回放分叉 | 所有战报节点继续从 `RealtimeBattleSnapshot` / `snapshotTime` 取数据 |
| 第一轮 Unity 导入误报 | 首次失败如果只有导入/编译未稳定，等待后重跑验证 |

## 8. Definition of Done

- 新增 Tile 模型、地图构建、查询、路径、sprite resolver、UI 渲染 owner。
- 64x64 Bermuda 地图能表现主岛、Sentosa、水域、桥、道路、高地、房区、工业区、开阔地。
- 道路和桥按邻接自动选择 sprite key。
- 成员出生、移动、搜刮、战斗至少部分读取 tile。
- 实时地图不再依赖单张背景图作为主体。
- 战报和关键节点继续复用实时快照。
- 自动化测试、Unity validation、build、player smoke 都通过。

## 9. 第一批任务清单

第一批只做真相层，不接 UI：

1. 新增 `RealtimeBattleTileModels.cs`。
2. 新增 `RealtimeBattleTileMapBuilder.cs`。
3. 新增 `RealtimeBattleTileQueryService.cs` 的基础查询。
4. 在 `RealtimeBattleMapData` 保持现有 POI 数据不变，新增 tile 构建入口。
5. 给 `IdleDemoAutomationSuite` 加 4 个地图测试：
   - `bermuda_tile_map_has_4096_tiles`
   - `bermuda_tile_map_pois_are_walkable`
   - `bermuda_tile_map_sentosa_requires_bridge_or_valid_route`
   - `realtime_tile_seed_is_stable`
6. 跑 `RunOrThrow` 和 `RunBasicValidation`。

第一批完成后再进入 sprite resolver 和 UI 渲染，避免一开始把模拟、UI、战斗同时搅在一起。

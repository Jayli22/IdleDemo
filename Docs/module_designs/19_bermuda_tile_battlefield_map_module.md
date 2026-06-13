# 64x64 Bermuda Tile 战场地图模块设计案

- 模块优先级：P1+
- 当前状态：设计完成，待实现
- 关联模块：04 比赛模拟、05 战报系统、10 战斗演出系统、16 BR 战场进程可视化、17 实时 BR 战场模拟模式、18 真实 BR 战场模拟升级
- 模块目标：用 64x64 Tile 地图替代单张背景图，让 Free Fire Bermuda 的地形、道路、桥点、高地、房区、开阔地、水域和 POI 语义成为实时战场模拟的底层规则。

## 2026-06-05 排位反馈版同步

- Bermuda Tile 地图既服务大型杯赛实时战场，也服务排位事件的地点语义。
- 排位事件应能引用地图区域、跳点、圈边、空投、转移路线和决赛圈位置。
- 十周年纪念赛、Bermuda 杯和其他主题赛事通过赛事配置选择地图、跳点和对手风格。
- 首局只需要关键节点地图表达，完整 Tile 细节用于复盘和后续可视化增强。

## 1. 设计结论

实时战场地图必须从“背景表现层”升级为“可计算地形层”。

```text
RealtimeBattleMapData
-> RealtimeBattleTileMapBuilder
-> 64 x 64 RealtimeBattleTileMap
-> Drop / Loot / Path / Perception / Combat / Circle
-> RealtimeBattleSnapshot
-> RealtimeBattleTileMapView
-> MatchReport / BattlefieldFrame / Timeline
```

核心改变：

- 不再用一张 `TacticalMap` 图片代表整个战场。
- 64x64 Tile 是地图真相层，共 4096 个格子。
- 人物、队伍、空投、交火、圈压、路线和战报节点都要能追溯到 tile。
- UI 只渲染 tile 和动态 overlay，不决定地形、移动或战斗结果。
- Bermuda 复刻目标是“地形和玩法语义复刻”，不是直接复制 Free Fire 客户端图片或素材。

## 2. 体验目标

玩家在实时战场里应该能直观看到：

- Peak、Clock Tower、Factory、Bimasakti Strip 等热区具有房区密度、资源密度和早战风险。
- Mill、Observatory 等高点具备视野和远点压制优势。
- Sentosa、Cape Town、Riverside 周边体现水域、桥点、岸线和进圈风险。
- Hangar、Plantation、Mars Electric 等区域体现开阔地暴露风险。
- 队员不再穿越水域、山体或不可通行区域直线移动。
- 队伍会沿道路、桥头、坡路、建筑簇边缘移动，并在窄口产生卡点和遭遇。
- 交火判断受到 tile 的掩体、高低差、视线遮挡、室内比例和开阔度影响。
- 战报、时间线和实时播放看到的是同一份 tile 驱动结果。

## 3. 设计边界

### 3.1 必做

- 64x64 Bermuda Tile 地图。
- Tile 地形类型、通行、移动成本、掩体、海拔、资源、视野、风险字段。
- Bermuda 主 POI、道路、桥点、水域、岸线、高地、房区、工业区、开阔地的首版复刻。
- 成员 `currentTileId`、`targetTileId`、路径节点和显示坐标的映射。
- 队伍落点、搜刮点、转移目标、进圈目标都基于 tile 查询。
- 移动系统接入 tile pathfinding，不再只按归一化坐标直线推进。
- 感知和战斗系统读取 tile 地形上下文。
- UI 渲染 tile map，移除实时地图对单张背景图的强依赖。
- 自动化验证 tile 数量、连通性、合法出生点、路径可达、快照一致性。

### 3.2 暂缓

- 像素级 1:1 还原 Free Fire 客户端地图。
- 真实建筑内部多楼层寻路。
- 逐发弹道、真实物理碰撞。
- 真实海拔网格或客户端 NavMesh。
- 直接使用 Free Fire 原始贴图、模型或未授权资源。

## 4. 为什么改成 64x64

| 方案 | 结果 | 结论 |
|---|---|---|
| 32x32 | 1024 格，能表达 POI，但桥点、房区边缘、岸线和小高点太粗 | 不采用 |
| 64x64 | 4096 格，能表达主路、桥头、建筑簇、坡地、岸线和战术分区 | 首版采用 |
| 128x128 | 16384 格，地形更细，但当前 UI 和模拟复杂度会明显上升 | 后续扩展 |

64x64 的设计目标不是把每栋建筑都拆出来，而是让每个关键战术区域至少有 3-8 个可区分格子。这样 Peak 可以拆出核心房区、高坡、外圈房和坡路；Sentosa 可以拆出岛内房区、桥头、岸边路线和水域；Mill 可以拆出高点、下坡和东侧路口。

## 5. Bermuda 地形复刻原则

### 5.1 复刻层级

| 层级 | 复刻内容 | 模拟用途 |
|---|---|---|
| 岛屿轮廓 | 主岛、Sentosa 岛、水域、岸线 | 禁止穿水、桥点进圈、岸线绕行 |
| POI 位置 | Bermuda 主要地标和热区 | 跳点、搜刮、事件地点、战报标签 |
| 地形大类 | 房区、工业区、高地、坡地、道路、桥、开阔地、植被、水域 | 移动、掩体、视野、战斗风险 |
| 战术节点 | 桥头、路口、高点、建筑簇、空旷转移带 | 卡点、第三方、远点压制、撤退路线 |
| 表现层 | Tile 色块、纹理感、边界线、POI 标签 | 玩家理解战局 |

### 5.2 POI 复刻目标

| POI | Tile 复刻重点 | 玩法语义 |
|---|---|---|
| Peak | 中央高地、核心房区、外圈坡路、通向 Bimasakti 和 Riverside 的转移边 | 中央热区、高资源、高第三方 |
| Bimasakti Strip | 长街、两侧房区、中心路口、通向 Peak 和 Clock Tower 的道路 | 房区拉扯、路口第三方 |
| Clock Tower | 主楼、外圈房、仓库、南侧路口 | 近中距离落地战 |
| Factory | 主厂房、平台、外部仓库、南侧道路 | 高资源、早战、转移暴露 |
| Pochinok | 密集房区、低坡、连接 Clock Tower 的路线 | 稳定搜刮和中期遭遇 |
| Mars Electric | 工业区、开阔道路、南部边线 | 资源不错但转移暴露 |
| Cape Town | 东南房区、岸线、Sentosa 过桥口 | 桥点和岸边进圈压力 |
| Kota Tua | 东侧旧城区、低密房区、转移边线 | 边缘发育、低热度遭遇 |
| Mill | 高点、下坡、东侧路口、向 Riverside 的视线 | 远点枪线和卡点 |
| Riverside | 河岸、桥接风险、通向 Peak 和 Mill 的路线 | 圈边转移和水域风险 |
| Plantation | 开阔田地、少量掩体、北侧转移带 | 暴露路线、低掩体作战 |
| Shipyard | 北西工业区、集装箱、岸线、车辆点 | 中资源、工业掩体、边缘转移 |
| Hangar | 开阔机库区、长视线、连接 Observatory | 开阔地风险和中远距离交火 |
| Graveyard | 墓园掩体、北西边线、低热度资源 | 稳定发育和绕圈路线 |
| Observatory | 西侧高地、视野点、下坡路线 | 高地视野和远点消耗 |
| Sentosa | 岛内房区、桥头、岸线、水域、载具点 | 低早战、高进圈压力 |

## 6. Tile 数据模型

### 6.1 RealtimeBattleTileMap

| 字段 | 说明 |
|---|---|
| `mapId` | 固定为 `bermuda` |
| `width` | 64 |
| `height` | 64 |
| `tiles` | 4096 个 `RealtimeBattleTile` |
| `landmarks` | POI、桥点、高地、路口、空投热点等命名区域 |
| `routes` | 主路、桥、山路、海岸线、开放转移线 |
| `sightLanes` | 高地到低地、长街、开阔地等远点枪线 |
| `version` | 地图数据版本，用于快照和回放一致性 |

### 6.2 RealtimeBattleTile

| 字段 | 说明 |
|---|---|
| `tileId` | `y * 64 + x` |
| `x` / `y` | 0-63 的 tile 坐标 |
| `centerX` / `centerY` | UI 和旧系统兼容的 0-1 坐标 |
| `terrainType` | 地形类型 |
| `poiId` | 所属 POI，可为空 |
| `subZoneId` | 所属 SubZone，可为空 |
| `landmarkId` | 关键战术点，可为空 |
| `walkable` | 是否可通行 |
| `moveCost` | 移动成本 |
| `coverScore` | 掩体质量 |
| `elevation` | 高低差，0-1 |
| `lootDensity` | 搜刮收益 |
| `hotdropWeight` | 热区权重 |
| `sightBlock` | 视线遮挡 |
| `sightBonus` | 高点或长视线加成 |
| `indoorRatio` | 室内/房区程度 |
| `openFieldRisk` | 开阔地暴露风险 |
| `bridgeRisk` | 桥点和窄口风险 |
| `waterPenalty` | 水域或岸线惩罚 |
| `soundPropagation` | 枪声和脚步传播程度 |
| `tags` | `Road`、`Bridge`、`Coast`、`HighGround`、`Urban`、`Industrial` 等 |

### 6.3 TerrainType

| 类型 | 通行 | 移动 | 掩体 | 视野 | 战斗语义 |
|---|---|---|---|---|---|
| `Water` | 不通行或极高成本 | 极慢 | 低 | 开阔 | 默认不允许普通移动穿越 |
| `Coast` | 可通行 | 慢 | 中低 | 开阔 | 岸线绕行和暴露风险 |
| `Road` | 可通行 | 快 | 低 | 开阔 | 快速转移但更容易暴露 |
| `Bridge` | 可通行 | 中 | 低 | 开阔 | 窄口卡点和进圈风险 |
| `Urban` | 可通行 | 中 | 高 | 短中距离 | 房区拉扯、落地战、救援 |
| `Industrial` | 可通行 | 中 | 中高 | 中距离 | Factory、Shipyard、Mars Electric |
| `HighGround` | 可通行 | 中慢 | 中 | 高 | 远点压制和信息优势 |
| `Slope` | 可通行 | 慢 | 中 | 中 | 上下坡转移和高低差交火 |
| `OpenField` | 可通行 | 快 | 低 | 高 | 暴露转移、容易被第三方发现 |
| `Vegetation` | 可通行 | 中慢 | 中 | 中低 | 潜行、撤退、低强度掩护 |
| `Compound` | 可通行 | 中 | 高 | 中低 | 建筑簇搜刮和防守 |
| `Blocked` | 不通行 | 不可达 | 不适用 | 阻挡 | 山体、不可走边界、纯装饰 |

## 7. 模块 owner 和依赖方向

### 7.1 新增 owner

| Owner | 建议文件 | 职责 |
|---|---|---|
| Tile 数据模型 | `Assets/IdleDemo/Scripts/Data/RealtimeBattleTileModels.cs` | 定义 tile、terrain、landmark、route、sight lane |
| Tile 地图构建 | `Assets/IdleDemo/Scripts/Simulation/RealtimeBattleTileMapBuilder.cs` | 从 Bermuda POI 和手工标注 patch 生成 64x64 地图 |
| Tile 查询 | `Assets/IdleDemo/Scripts/Simulation/RealtimeBattleTileQueryService.cs` | 坐标转 tile、邻居、最近可行走点、POI 查询 |
| 路径规划 | `Assets/IdleDemo/Scripts/Simulation/RealtimeBattleTilePathService.cs` | A* 路径、移动成本、圈压路线、桥点绕行 |
| 地形战斗上下文 | `Assets/IdleDemo/Scripts/Simulation/RealtimeBattleTerrainContextService.cs` | 掩体、视野、高低差、开阔风险、声音传播 |
| Tile 快照构建 | `Assets/IdleDemo/Scripts/Simulation/RealtimeBattleTileSnapshotBuilder.cs` | 输出 UI 需要的静态 tile 视图和动态事件 overlay |
| Tile Sprite 解析 | `Assets/IdleDemo/Scripts/UI/RealtimeBattleTileSpriteResolver.cs` | 根据地形族、上下左右邻接和视觉规则选择 sprite |
| Tile UI 渲染 | `Assets/IdleDemo/Scripts/UI/RuntimeGameController.RealtimeTileMapUgui.cs` | 只读 tile map 和 snapshot，渲染地形、队员、圈、事件 |

### 7.2 依赖方向

```text
UI
-> Presenter / TileSnapshot
-> RealtimeBattleResult / RealtimeBattleSnapshot
-> TileQuery / Path / TerrainContext
-> TileMap / MapData
```

禁止方向：

- UI 不得直接决定 tile 地形效果。
- UI 不得重算战斗、搜刮、移动路线。
- 战报不得重新生成地图结果。
- 模拟系统不得依赖 UGUI prefab 或颜色配置。

## 8. 地图生成方案

### 8.1 生成输入

首版不需要外部地图编辑器，采用代码/配置混合：

- 继续使用 `RealtimeBattleMapData.CreateZones()` 作为 POI 坐标和基础权重来源。
- 新增 `CreateTilePatches()` 描述 POI footprint、地形块、水域、岸线、桥、道路、高地和开阔带。
- 新增 `CreateTileRoutes()` 描述道路和桥接线。
- 新增 `CreateSightLanes()` 描述高地视线和长街火线。

### 8.2 生成顺序

```text
初始化 64x64 全图为 Water/Blocked
-> 绘制主岛和 Sentosa 岛 walkable mask
-> 绘制水域、岸线、桥和道路
-> 投射 POI footprint 和 SubZone
-> 叠加高地、坡地、工业区、房区、开阔地、植被
-> 根据 POI 权重写入 loot/hotdrop/cover/elevation
-> 建立 4 向 + 可选 8 向邻接
-> 标记不可通行 tile
-> 生成 landmark / route / sightLane 索引
-> 运行地图验证
```

### 8.3 Tile 与旧坐标兼容

旧系统使用 `x/y` 归一化坐标。改造期保留兼容字段：

- `tileId -> centerX/centerY` 用于 UI anchor。
- `x/y -> tileId` 用于旧数据迁移。
- 角色真实逻辑以 tile 为准，`x/y` 只是插值显示坐标。
- 新快照同时输出 `currentTileId` 和 `x/y`，直到所有消费方迁移完成。

## 9. 对实时模拟的影响

### 9.1 跳伞和落点

- 队伍先选 POI，再选 POI 内可落地 tile。
- 热区队优先选择高 loot、高 hotdrop 的房区或工业 tile。
- 边缘队优先选择低 hotdrop、路线可控、靠近岸线或边缘的 tile。
- 同 POI 多队落地时，成员会分散到不同 `Compound`、`Urban`、`Industrial` tile。

### 9.2 搜刮

- 搜刮收益来自成员所在 tile 和周边半径。
- `Urban`、`Industrial`、`Compound` 的 loot 高，但遭遇概率也高。
- `OpenField` 和 `Road` 基本不给资源，只作为转移路径。
- 已被队伍搜刮过的 tile 降低后续收益，避免同格无限刷资源。

### 9.3 移动和路线

- 队伍目标从 `targetX/targetY` 升级为 `targetTileId`。
- 成员持有自己的路径队列，不再全部直线贴近队伍中心。
- 路线成本由 `moveCost + danger + circle + tacticalPreference` 构成。
- 圈外或高毒圈阶段，路径服务优先选择最近安全可行走 tile。
- Sentosa 到主岛必须经过桥、岸边路线或载具节点，不允许穿水直达。

### 9.4 感知和枪声

- 视线通过 tile line sampling 检查遮挡。
- 高地对低地有 `sightBonus`，但房区和植被会降低视线。
- 枪声传播受 `soundPropagation` 和地形影响。
- 第三方系统根据枪声 tile 和路线可达性决定是否劝架。

### 9.5 战斗

- 命中、压制、击倒、补枪和救援读取双方 tile context。
- 掩体高的 `Urban/Compound/Industrial` 降低命中和补枪成功率。
- `OpenField/Road/Bridge` 提高被发现和被压制概率。
- `HighGround` 提高远点压制，但近点被贴脸时优势下降。
- 桥点和窄口允许小队卡线，弱势队可能撤退或绕行。

## 10. UI 表现方案

### 10.1 渲染层级

```text
TileTerrainLayer
-> POILabelLayer
-> RouteAndBridgeLayer
-> CircleLayer
-> TeamPathLayer
-> MemberMarkerLayer
-> CombatEventLayer
-> Tooltip / FocusLayer
```

### 10.2 不再依赖单张背景图

实时战场页的地图主体由 tile 生成：

- 每个 tile 用地形色块或轻纹理表达。
- POI 标签放在 landmark 中心。
- 道路、桥、水域、岸线、高地和房区要有可读差异。
- 原 `TacticalMap` 只能作为开发期参考图，不作为运行时地图真相。

### 10.3 自适应 Tile Sprite

Tile 表现层需要支持 autotile。规则由 `RealtimeBattleTileSpriteResolver` 负责，输入是 tile map 和当前 tile，输出是 sprite key / atlas rect / fallback color。模拟层只读取 `terrainType`、`tags` 和数值字段，不读取 sprite。

邻接 mask 使用上下左右 4 位：

| 方向 | Bit |
|---|---|
| 上 | 1 |
| 右 | 2 |
| 下 | 4 |
| 左 | 8 |

道路、桥、岸线、水域边缘、建筑簇边缘、高地边缘都可以按视觉族计算 mask。首版必须先做道路和桥。

| Mask 形态 | 表现 |
|---|---|
| 上下 | 竖路 |
| 左右 | 横路 |
| 上右 / 右下 / 下左 / 左上 | 弯路 |
| 三方向 | T 字路口 |
| 四方向 | 十字路 |
| 单方向 | 端点 |
| 无同族邻接 | 独立小段或点状装饰 |

道路 sprite key 建议：

| Sprite Key | Mask |
|---|---|
| `road_vertical` | 上 + 下 |
| `road_horizontal` | 左 + 右 |
| `road_corner_ne` | 上 + 右 |
| `road_corner_se` | 右 + 下 |
| `road_corner_sw` | 下 + 左 |
| `road_corner_nw` | 左 + 上 |
| `road_t_north` | 左 + 上 + 右 |
| `road_t_east` | 上 + 右 + 下 |
| `road_t_south` | 右 + 下 + 左 |
| `road_t_west` | 下 + 左 + 上 |
| `road_cross` | 上 + 右 + 下 + 左 |
| `road_end_north` / `road_end_east` / `road_end_south` / `road_end_west` | 单方向 |
| `road_isolated` | 无同族邻接 |

桥 tile 使用同一套 mask，但 sprite key 独立为 `bridge_*`，避免桥和普通道路视觉混在一起。岸线和水域边界后续使用 `coast_*` / `water_edge_*` 做边缘过渡。

邻接判断规则：

- 只和同一视觉族相连，例如 `Road` 只连 `Road`，`Bridge` 只连 `Bridge`，除非规则显式允许 `RoadBridgeConnector`。
- 不可通行 tile 不参与道路 mask。
- 同一 tile 可以有模拟地形和视觉 overlay，例如 `Bridge` 既是可通行路线，也可叠加水域底色。
- 缺失 sprite 时必须 fallback 到色块和简单线段，不能让地图空白。

### 10.4 性能策略

- 4096 个 tile 不能每帧整页重建。
- 静态 TileTerrainLayer 在打开页面时构建一次。
- 动态成员、圈、事件 overlay 按 snapshot 刷新。
- 自适应 sprite mask 在 tile map 构建后缓存，不在每帧重新计算。
- 如果 UGUI 4096 Image 过重，优先合批为行级 mesh 或 64 个 row prefab，而不是退回单张背景图。

## 11. 数据和配置建议

首版可以继续代码内生成，后续建议转配置：

| 数据 | 首版 | 后续 |
|---|---|---|
| POI 坐标和权重 | 继续在 `RealtimeBattleMapData` | CSV 或 ScriptableObject |
| Tile patch | 代码内 rectangle / polygon patch | CSV/JSON 标注表 |
| 主路和桥 | 代码内 route segment | CSV 路径点 |
| SightLane | 代码内 landmark pair | CSV |
| Tile sprite 规则 | 代码内 resolver + atlas key | Sprite atlas 配置表 |
| 地形颜色 | `RuntimeUiTheme` / presenter | UI 配置 |

建议后续配置表：

```text
BermudaTilePatch.csv
- patch_id
- terrain_type
- x_min, y_min, x_max, y_max
- poi_id
- sub_zone_id
- cover_delta
- elevation_delta
- loot_delta
- tags
```

```text
BermudaRouteSegment.csv
- route_id
- from_x, from_y
- to_x, to_y
- route_type
- width
- move_cost
- bridge_risk
```

```text
BermudaTileSpriteRule.csv
- visual_family
- mask
- sprite_key
- fallback_color
- layer_order
```

## 12. 实施阶段

### 阶段 1：设计和静态地图

目标：让实时战场有 64x64 Bermuda tile 真相层。

- 新增 tile 数据模型。
- 新增 tile map builder。
- 实现主岛、Sentosa、水域、主 POI、主路、桥和基础地形。
- 将 `RealtimeBattleResult` 挂载静态 tile map 或 tile map reference。

验收：

- tile 数量为 4096。
- 至少 16 个现有 POI 都映射到合法 walkable tile。
- Sentosa 和主岛之间存在桥点路线，不能直接穿水。
- 地图 seed 下稳定生成。
- 道路和桥 tile 的 sprite mask 能稳定解析，缺失 sprite 时有 fallback。

### 阶段 2：UI Tile 渲染

目标：移除实时战场对单张背景图的强依赖。

- 新增 tile map UI 渲染 owner。
- 地形层、POI 标签、道路桥点、圈、成员 marker 分层。
- `ReportRealtime` 不再把 `TacticalMap` 作为地图主体。

验收：

- 实时地图可见 64x64 地形差异。
- 水域、道路、桥、高地、房区、开阔地可读。
- 道路能按上下左右邻接显示竖路、横路、弯路、T 字路口、十字路和端点。
- 成员、圈、事件 overlay 不被地形遮挡。

### 阶段 3：移动接入 Tile Path

目标：人物移动和 tile 有真实关系。

- 成员状态增加 tile 字段。
- 跳点和搜刮目标改为 tile。
- `RealtimeBattleMovementSystem` 接入 path service。
- 保留 `x/y` 插值显示。

验收：

- 成员不会穿越不可通行 tile。
- Sentosa 进圈体现桥点或岸线路线。
- Peak、Factory、Clock Tower 内部成员有分散搜刮路线。
- seed 稳定测试通过。

### 阶段 4：感知、搜刮和战斗接入地形

目标：地形影响战斗结果。

- 搜刮读取 tile loot。
- 感知读取 sightBlock、elevation、soundPropagation。
- 战斗读取 cover、openFieldRisk、bridgeRisk、indoorRatio。
- 第三方读取枪声 tile 和 path 可达性。

验收：

- 高地队能形成远点压力。
- 桥点和开阔地更容易产生压制和卡点。
- 房区降低瞬间团灭概率，增加拉扯、救援和补枪过程。

### 阶段 5：战报和回放统一

目标：实时播放、关键节点、战报都消费同一份 tile 结果。

- `BattlefieldFrame.snapshotTime` 继续追溯实时快照。
- 战报节点显示关键 tile/POI/路线原因。
- 时间线事件记录 `tileId`、`poiId` 和地形原因。

验收：

- 关键节点能定位到对应 tile。
- 战报解释能说明“为什么这里被卡桥”、“为什么高地队压制成功”。
- 回放和实时结果一致。

## 13. 验证标准

### 13.1 自动化测试

- `bermuda_tile_map_has_4096_tiles`
- `bermuda_tile_map_pois_are_walkable`
- `bermuda_tile_map_sentosa_requires_bridge_or_valid_route`
- `realtime_members_spawn_on_walkable_tiles`
- `realtime_member_paths_do_not_cross_blocked_or_water_tiles`
- `realtime_tile_seed_is_stable`
- `realtime_snapshots_preserve_tile_ids`
- `realtime_tile_sprite_resolver_matches_road_masks`
- `realtime_tile_sprite_resolver_falls_back_when_sprite_missing`
- `report_uses_realtime_tile_snapshots`

### 13.2 Unity 验证

- `IdleDemo.EditorTools.DemoSceneAndBuildTools.RunBasicValidation`
- `IdleDemo.Tests.IdleDemoAutomationSuite.RunOrThrow`
- Windows build 成功。
- Player smoke 日志包含明确通过标记。

### 13.3 人工验收场景

| 场景 | 验收点 |
|---|---|
| Peak 多队热跳 | 多队分散到 Peak 内不同房区/高坡 tile，早战来自 tile 重叠和视野 |
| Sentosa 远点发育 | 队伍搜刮后通过桥点或岸线进圈，不穿水直达 |
| Mill 高点卡线 | 高地 tile 提供视野和远点压制 |
| Factory 工业早战 | 工业 tile 提供高 loot 和中等掩体，产生落地抢枪 |
| Plantation 开阔转移 | 开阔 tile 暴露风险高，容易被第三方发现 |
| 决赛圈房区收束 | 掩体、高低差和资源影响最终清队，不是纯随机 |

## 14. 风险和处理

| 风险 | 处理 |
|---|---|
| 64x64 UGUI 渲染过重 | 静态层只构建一次；必要时行级合批或 mesh 化 |
| 地形复刻不够像 Bermuda | 先锁定 POI、岛形、水域、道路、桥和高地，再逐步细化 patch |
| 过度追求 1:1 还原拖慢实现 | 首版只追求玩法语义复刻，像素级复刻暂缓 |
| Tile 规则和现有 Zone/SubZone 重复 | Zone/SubZone 保留为语义层，Tile 作为实际计算层 |
| 路径规划导致模拟变慢 | 只在目标变化时算路径，缓存常用 POI 路径，远端 AI 可低频更新 |
| 地形规则分散到各系统 | 统一通过 `RealtimeBattleTerrainContextService` 查询 |
| 授权和素材风险 | 不直接复制 Free Fire 客户端贴图、模型或文件；只做自研抽象地形表达 |

## 15. 不变规则

- 实时模拟仍是唯一真相。
- 战报、关键节点、时间线只消费实时快照和事件日志。
- UI 不拥有 gameplay 规则。
- 同一 seed 必须稳定复现。
- Tile 化不能削弱当前的 16 队、64 人、圈、空投、救援、撤退、淘汰闭环。

## 16. 成功标准

模块完成后，战场体验应该从“点在背景图上移动”升级为“队伍在 Bermuda 地形上行动”：

- 地图看起来不是单张背景，而是由水域、道路、桥、房区、高地、工业区、开阔地组成。
- 队伍移动路线能解释：为什么绕路、为什么过桥、为什么被卡点、为什么高地占优。
- 人物战斗逻辑和所在 tile 有关系。
- 战报能把结果解释到 POI、路线和地形，而不是只说“遭遇敌队”。
- 后续新增人物 AI、建筑内搜刮、载具路线、空投争夺和决赛圈收束，都能复用同一个 tile 地图模块。


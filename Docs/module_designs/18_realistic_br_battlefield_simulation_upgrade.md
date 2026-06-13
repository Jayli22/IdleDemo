# 真实 BR 战场模拟升级设计与开发计划

- 模块优先级：P1+
- 当前状态：执行中，首版模拟真相层已落地
- 关联模块：04 比赛模拟、05 战报系统、16 BR 战场进程可视化、17 实时 BR 战场模拟模式
- 目标：把当前“点位移动 + 距离遭遇 + 简化结算”的战场模拟升级为更接近 Free Fire BR 的完整战局推演。模拟必须由真实行动逻辑驱动，而不是按时间硬切交战强度。

## 2026-06-05 排位反馈版同步

- 真实感升级优先保障玩家能识别 FF BR 语义：跳点、搜刮、毒圈、空投、转移、决赛圈、Booyah。
- 排位事件和杯赛事件都要复用同一套 BR 事件语义，避免排位变成抽象挂机收益。
- 真实感升级不得拖慢首局 5 分钟金线；复杂表现放在第二轮或复盘展开。
- 战报因果标签必须能追溯到真实感事件来源。

## 1. 核心结论

新的战场模拟必须围绕 BR 的真实因果链运作：

```text
航线与圈型预判
-> 队伍选择 POI 跳伞
-> 成员在 POI 内部分散落地和搜刮
-> 视野/枪声/脚步发现敌人
-> 根据人数、资源、武器、圈压和队伍风格选择接战、消耗或撤退
-> 搜刮完成后根据物资和圈型转移
-> 经过道路、桥点、高地、房区、空旷地时产生遭遇、卡点和第三方
-> 空投、枪声和缩圈改变战场重心
-> 决赛圈按掩体、枪线、资源和心理属性收束
```

不再使用“前几分钟降低交战概率”这种时间门控。早期是否开战由落点是否重叠、武器是否成型、是否互相发现、队伍是否选择硬接决定。落地同 POI 可以马上打；偏远单跳队伍则自然不会早战。

## 2. 设计原则

- 行动先于结果：先模拟队伍要做什么，再由遭遇和战术产生战斗。
- 成员独立于队伍：队伍只保存目标和策略，角色位置、视野、武器、血量、倒地、淘汰都由成员状态承担。
- 地图规则驱动：POI、建筑簇、道路、桥、开阔地、高地、掩体和水域都要影响路线与战斗。
- 信息不全：队伍不是全知的，只能根据视野、枪声、历史交火和圈型判断。
- 生存与击杀同时存在：每队目标是活得更久、拿更多击杀，但在不同状态下会选择避战、劝架、卡点或强推。
- 实时与时间线完全统一：实时模拟是唯一真相；关键节点、战报、总览、战场页只消费同一份快照和事件日志。

## 3. 系统拆分

```text
BermudaMapModel
-> FlightPathAndDropPlanner
-> PoiInteriorSystem
-> LootAndInventorySystem
-> PerceptionSystem
-> TeamDecisionSystem
-> MemberTacticSystem
-> PathfindingAndTerrainRiskSystem
-> CombatStateMachine
-> ThirdPartyDirector
-> MobilityObjectSystem
-> CircleAndAirdropSystem
-> RealtimeBattleSimulationService
-> RealtimeEventLog
-> TimelineBuilder / BattlefieldNodeBuilder / ReportBuilder
```

## 4. Bermuda 地图与 POI 内部细分

### 4.1 地图层级

| 层级 | 用途 |
|---|---|
| Region | 大区域，如 Peak、Clock Tower、Factory、Mill、Sentosa |
| POI | 可跳伞和搜刮的兴趣点 |
| SubZone | POI 内部建筑簇、街区、高点、仓库、桥头、山坡 |
| CoverNode | 掩体点、房屋、围墙、岩石、树、箱体 |
| RouteEdge | 道路、山路、桥、水域、开阔地连接 |
| SightLane | 高地视野线、远点枪线、房区短线 |
| MobilityNode | 载具点、滑索/跳板/快速转移点 |

### 4.2 首批 POI 细分要求

| POI | 细分方向 | 玩法语义 |
|---|---|---|
| Peak | 中央房区、高坡、外圈房、南北坡路 | 高资源、高第三方、转移选择多 |
| Clock Tower | 主楼、外圈房、仓库、南侧路口 | 近中距离落地战 |
| Factory | 主厂房、平台、外部仓库、南侧路 | 高资源、落地抢枪、转移暴露 |
| Bimasakti Strip | 长街、两侧房区、中心路口 | 房区拉扯和第三方 |
| Mill | 高点、下坡、东侧路口 | 远点枪线和卡点 |
| Sentosa | 岛内房区、桥头、岸边路线 | 低早战、高进圈风险 |

其他 POI 可先保持 2-3 个 SubZone，后续补完整。

### 4.3 数据建议

```text
BermudaSubZone
- id
- poi_id
- display_name
- x, y
- radius
- loot_density
- cover_density
- vertical_advantage
- indoor_ratio
- route_risk
- sight_value
- mobility_access
```

## 5. 跳伞与落地逻辑

### 5.1 队伍跳点选择

队伍根据以下因素选择 POI：

- 航线距离。
- POI 资源密度。
- POI 热度。
- 初始圈型预判。
- 队伍风格：激进队偏热门点，控圈队偏中心或圈边强点，边缘队偏低热度远点。
- 玩家战术与搜刮偏好。

热门 POI 不应强制唯一落队。多个队伍选择同一 POI 是合理结果，并且会自然产生落地战。

### 5.2 队员落地分布

同队 4 名角色不再落在同一个坐标：

- 默认按 2+2 或 1+1+2 落在同 POI 的不同 SubZone。
- 激进队更集中，方便抢枪强推。
- 边缘发育队更分散，提高搜刮效率。
- 指挥/支援更倾向落近队友，突击/狙击可落在更高价值子区。

### 5.3 落地战触发

落地战不看时间，必须满足：

- 至少两个敌队成员进入同一 SubZone 或相邻 SubZone。
- 一方或双方通过视野/脚步/枪声发现敌人。
- 至少一方拥有可用武器或近战抢枪行为。
- 队伍决策选择接战、试探、抢点或撤退。

## 6. 搜刮与资源系统

### 6.1 资源不再是单一 resourceScore

新增简化背包：

| 字段 | 影响 |
|---|---|
| weapon_primary | 主武器类型和品质 |
| weapon_secondary | 副武器类型 |
| ammo_score | 持续作战能力 |
| armor_level | 护甲等级 |
| helmet_level | 爆头抗性 |
| medkit_count | 治疗续航 |
| repair_score | 护甲修复 |
| throwable_score | 投掷物能力 |
| gloo_wall_count | 掩体和救援能力 |

当前 UI 可以继续汇总为 resourceScore，但模拟层需要保留结构化资源。

### 6.2 搜刮行为

角色在 SubZone 内执行搜刮：

- 优先抢主武器。
- 再补护甲、药包、弹药、投掷物。
- 角色根据定位偏好武器。
- 搜刮时长由 POI 资源、角色 BR 熟练度、路线风险和队伍是否被敌人干扰决定。

### 6.3 搜刮结束条件

队伍离开 POI 的原因：

- 队伍资源达到可接受阈值。
- 当前圈或下一圈压力过高。
- 附近枪声过多，风险超过收益。
- 队友倒地/减员需要撤退。
- 空投或高价值目标出现。
- 队伍风格要求主动找架。

## 7. 信息视野系统

### 7.1 信息来源

| 信息 | 来源 | 用途 |
|---|---|---|
| 视野发现 | 距离、朝向、高低差、掩体、室内外 | 触发瞄准和开火 |
| 脚步声 | 近距离、室内/房区加权 | 触发警戒或预瞄 |
| 枪声 | 大范围传播，受武器和地形影响 | 吸引第三方和劝架 |
| 击倒广播 | 高重要事件 | 影响附近队伍是否压上 |
| 圈型信息 | 全队可见 | 影响进圈路线和卡点 |
| 空投信息 | 全队可见或延迟可见 | 影响争夺行为 |

### 7.2 可见性判断

```text
发现概率 =
 awareness
+ vertical_advantage
+ enemy_noise
+ weapon_scope_bonus
- cover_density
- indoor_penalty
- movement_stealth
- suppression
```

只有被发现的敌人才能成为精确交火目标；未被发现的敌人最多形成“可疑压力”或路线风险。

## 8. 队伍行动决策

### 8.1 队伍意图

| 意图 | 触发 |
|---|---|
| Drop | 跳伞落地中 |
| Loot | POI 内搜刮 |
| Scout | 探点和听信息 |
| Rally | 搜完集合 |
| Rotate | 进圈或转移 |
| HoldChoke | 卡点 |
| TakeHighGround | 抢高点 |
| FightProbe | 试探交火 |
| FightCommit | 全队接战 |
| Disengage | 脱战撤退 |
| Rescue | 救援倒地队友 |
| ThirdParty | 劝架 |
| ChaseAirdrop | 争夺空投 |
| FinalHold | 决赛圈守点 |
| Eliminated | 淘汰 |

### 8.2 决策评分

每个 tick 或决策窗口评估：

```text
survival_value = 圈内位置 + 掩体 + 存活人数 + 治疗资源
kill_value = 敌人倒地/残编 + 我方枪线优势 + 第三方机会
loot_value = 当前资源缺口 + POI 剩余资源
rotation_urgency = 圈外风险 + 路线长度 + 卡点风险
combat_risk = 敌人数 + 资源差 + 被第三方概率 + 圈压
```

队伍目标是最大化：

```text
expected_value = placement_value + kill_value + loot_value - combat_risk - zone_risk
```

## 9. 角色战术分工

### 9.1 角色职责

| 角色 | 行为 |
|---|---|
| Assault | 抢枪、探点、近距离推进、补枪 |
| Sniper | 占高点、远点观察、压制转移目标 |
| Commander | 选择路线、集合、进圈、撤退/接战决策 |
| Support | 跟随核心、救援、补烟/冰墙、维持资源 |

### 9.2 队内阵型

| 阵型 | 使用场景 |
|---|---|
| DropSpread | 落地分散抢资源 |
| LootPairs | 2+2 搜刮 |
| TravelColumn | 转移队形 |
| CombatLine | 拉枪线 |
| RescueCluster | 救援聚集 |
| SplitPressure | 双人侧翼压迫 |
| FinalTight | 决赛圈收束 |

## 10. 路径与地形风险

### 10.1 路线类型

| 路线 | 风险 |
|---|---|
| Road | 快，但容易被看见 |
| CoverRoute | 慢，但安全 |
| Ridge | 高地视野好，也容易暴露 |
| Bridge | 窄口，高卡点风险 |
| OpenField | 最危险，受远点压制 |
| Water/Coast | 慢，转移受限 |

### 10.2 路径选择

转移时不是直线移动，而是在 RouteEdge 图上选路：

```text
route_score =
 distance_cost
+ zone_damage_cost
+ choke_risk
+ known_enemy_risk
+ open_field_risk
- cover_bonus
- mobility_bonus
```

## 11. 战斗状态机

### 11.1 战斗流程

```text
Contact
-> Spotting
-> ProbeFire
-> Suppression
-> Knock
-> Confirm / Rescue / Disengage
-> TeamEliminated / Reset
```

### 11.2 状态说明

| 状态 | 行为 |
|---|---|
| Contact | 听到或看到敌人，但未必开火 |
| Spotting | 确认敌方人数、方向、武器 |
| ProbeFire | 试探开火、压制、逼退 |
| Suppression | 枪线互压，移动速度下降 |
| Knock | 角色倒地 |
| Confirm | 近点或有枪线时补掉 |
| Rescue | 支援救人，消耗药/冰墙 |
| Disengage | 弱势或圈压时撤退 |
| ThirdPartyJoin | 第三方加入 |
| Reset | 双方脱离，战斗结束 |

### 11.3 开火半径

开火范围由武器决定，不用固定队伍半径：

| 武器 | 典型用途 |
|---|---|
| Shotgun | 房区近距离 |
| SMG | 近中距离 |
| AR | 中距离通用 |
| LMG | 压制 |
| Marksman | 中远距离点射 |
| Sniper | 远点架枪 |

武器范围还要受高低差、视野、掩体、压制和角色熟练度影响。

## 12. 第三方和劝架

枪声、击倒、空投和圈边交火会产生热点。附近队伍根据以下因素决定是否劝架：

- 距离热点的路线成本。
- 当前队伍资源是否足够。
- 敌方是否倒地或残编。
- 圈是否允许绕过去。
- 自己是否会被第四方夹击。
- 队伍风格是否激进。

劝架不是必然强推，可以是远点偷人、卡撤退路线、抢空投后撤。

## 13. 载具、滑索、跳板和快速转移

### 13.1 首版简化

用 MobilityNode 表示快速转移工具：

```text
MobilityNode
- id
- type: Vehicle / Zipline / LaunchPad
- position
- connected_route_ids
- speed_multiplier
- noise_radius
- availability
```

### 13.2 影响

- 快速转移降低路线时间。
- 噪音提高被发现概率。
- 载具适合远距离进圈，但容易被卡点队发现。
- 滑索/跳板适合跨地形，但落点风险高。

## 14. 缩圈与空投

### 14.1 缩圈

缩圈继续由统一 CircleSchedule 驱动，但决策不能只看当前圈，还要看下一圈：

- 圈外队伍优先进圈。
- 下一圈外但当前圈内的队伍开始规划路线。
- 控圈队优先卡下一圈边缘或高点。
- 资源差队可能贴圈边避战。
- 决赛圈队伍围绕掩体和高低差移动。

### 14.2 空投

空投产生高价值资源和枪声热点：

- 资源差但仍有战力的队伍更可能追空投。
- 激进队会用空投找架。
- 控圈队可能卡空投路线，而不是直接舔包。
- 空投区域会吸引第三方。

## 15. 事件与时间线统一

### 15.1 eventLog 保留机器日志

eventLog 记录完整机器事件：

- DropSelected
- Landed
- LootFound
- EnemySpotted
- GunfireHeard
- CombatStarted
- ProbeFire
- Knock
- ConfirmKill
- RescueStarted
- RescueSuccess
- Disengage
- RotationStarted
- ChokeHeld
- ThirdPartyJoined
- ZoneDamage
- TeamEliminated
- CircleChanged
- AirdropSpawned
- Booyah

### 15.2 TimelineBuilder 分层输出

TimelineBuilder 必须先输出完整事实时间线：按实时 eventLog 顺序保留每条事件，并穿插真实 snapshot 里程碑，用于玩家复盘和验证战报因果。

在完整事实时间线之外，TimelineBuilder 再根据重要性输出关键事件摘要：

- 队伍淘汰。
- 我方相关事件。
- 缩圈和空投。
- 决策转折。
- 多队交战。
- 击倒和救援结果。

### 15.3 BattlefieldNodeBuilder

战场页节点来自实时模拟快照：

- 开局航线。
- 主要 POI 落地战。
- 搜刮完成/开始转移。
- 缩圈刷新/收缩。
- 空投争夺。
- 我方接战/撤退/救援。
- 队伍淘汰。
- 决赛圈。
- Booyah/最终排名。

## 16. UI 表现要求

- 总览、战场、时间线、战报必须读取同一局实时模拟结果。
- 战场界面是“手动推进关键节点的实时战场”，每个节点是实时模拟关键事件快照。
- 实时模式是连续播放同一份快照序列。
- 不同队伍用稳定唯一颜色。
- 每个选手是独立标识，不和队伍锚点绑定。
- 被击倒先半透明灰色短暂停留，被补掉或淘汰后从地图移除。
- 存活队伍数、存活人数、击杀数、排名随快照更新。
- UI 刷新只更新战场动态层，不能整页重建。

## 17. 开发计划

### 阶段 1：数据模型重构

目标：补齐真实模拟所需数据，不大改 UI。

- 新增 BermudaSubZone、RouteEdge、CoverNode、SightLane、MobilityNode。
- 扩展 RealtimeMemberState：背包、局部意图、视野、掩体、噪音、当前 SubZone。
- 扩展 RealtimeTeamState：队伍意图、阵型、已知敌情、路线、交战策略。
- 保留现有字段兼容 UI。

验收：

- 16 队 64 人都能绑定 POI/SubZone。
- 队伍锚点只做汇总，不再驱动成员视觉位置。
- 旧战报和 UI 不崩。

### 阶段 2：POI 内部搜刮和跳伞

目标：让落地、搜刮、早期战斗自然发生。

- 实现航线和跳点选择。
- 热门 POI 允许多队重叠。
- 队员落到同 POI 不同 SubZone。
- 搜刮按 SubZone 资源和角色属性进行。
- 搜刮结束由资源、圈压、敌情决定。

验收：

- 多队落同 POI 时会出现落地接触。
- 偏远单跳队伍不会无故早战。
- 搜刮时间随 POI、角色、风险变化。

### 阶段 3：视野、枪声和信息系统

目标：战斗由“真实发现”触发。

- 实现视野判定。
- 实现脚步和枪声热点。
- 记录已知敌情和可疑压力。
- 枪声吸引附近队伍。

验收：

- 队伍相遇但隔掩体/未发现时不会立刻精准开火。
- 开火后附近队伍能感知热点。
- 时间线能解释“听到枪声后转移/劝架”。

### 阶段 4：队伍决策和角色分工

目标：队伍像真实玩家一样行动。

- 实现队伍决策评分：生存、击杀、搜刮、进圈、风险。
- 实现 Assault/Sniper/Commander/Support 的局部行为。
- 实现阵型：分散搜刮、集合转移、拉枪线、救援聚集。
- 实现撤退和重置。

验收：

- 队伍不再永久抱团。
- 队员会根据角色做不同事。
- 劣势队会撤，优势队会压，圈外队优先进圈。

### 阶段 5：地形路线和快速转移

目标：让中期转移符合 Bermuda 地图。

- 实现 RouteEdge 路径选择。
- 加入道路、桥点、开阔地、高地、掩体路线风险。
- 加入 MobilityNode：载具、滑索、跳板的简化模型。
- 转移路线产生卡点和遭遇。

验收：

- Sentosa 等区域进圈会体现桥点/路线风险。
- 高地队能形成远点压力。
- 载具/滑索能改变转移速度，但增加暴露风险。

### 阶段 6：战斗状态机

目标：让战斗不是一次随机结算。

- 实现 Contact、Spotting、ProbeFire、Suppression、Knock、Confirm、Rescue、Disengage、Reset。
- 开火范围由武器、视野、掩体和熟练度共同决定。
- 补枪和救援由距离、枪线、资源、冰墙/掩体、队友角色决定。

验收：

- 战斗有试探、压制、击倒、救援/补枪过程。
- 倒地不会长期黄色停留。
- 队伍淘汰、击杀、存活人数和计分同步正确。

### 阶段 7：第三方、空投和决赛圈

目标：补齐 BR 中后期核心节奏。

- 枪声和击倒生成可劝架热点。
- 第三方可选择偷人、卡撤退、强推或放弃。
- 空投生成资源和争夺热点。
- 决赛圈围绕掩体、高低差、资源、压力收束。

验收：

- 中后期交战数量自然增加，不依赖时间门控。
- 空投附近会形成争夺或卡点。
- 决赛圈能产生最终清队和 Booyah。

### 阶段 8：统一输出和 UI 接入

目标：所有界面完全统一。

- eventLog 保留完整机器日志。
- TimelineBuilder 输出可读时间线。
- BattlefieldNodeBuilder 输出手动推进节点。
- 总览、战场、时间线、战报都消费同一份 RealtimeBattleResult。
- 战场动态层独立刷新。

验收：

- 实时播放和手动节点结果完全一致。
- 关键节点能对应实时快照。
- UI 不再整页重建导致点击失效。
- 计分板随战局更新。

## 18. 风险与处理

| 风险 | 处理 |
|---|---|
| 系统复杂度过高 | 分阶段落地，每阶段保持可运行和可验证 |
| UI 表现跟不上模拟粒度 | 先用简化图标和节点，逐步补层级 |
| 事件过多污染时间线 | eventLog 和完整时间线全保留；关键事件、总览、复盘建议另做摘要 |
| 模拟过慢 | 远离我方的 AI 降低感知频率，但结果仍写入统一快照 |
| 战斗过早或过晚 | 不用时间门控，用 POI 重叠、信息、资源、圈压调参 |
| 随机结果难解释 | 每个关键事件记录触发原因 |

## 19. 最小验收场景

### 场景 A：多队 Peak 热门落点

- 3 队落 Peak。
- 成员分散到不同 SubZone。
- 抢枪后发生落地战。
- 弱势队可撤，优势队可补枪。
- 第三方可能听枪靠近。

### 场景 B：Sentosa 远点发育

- 队伍安全搜刮较久。
- 第一圈/第二圈迫使进圈。
- 桥点或岸边路线产生卡点风险。
- 如果资源好可绕路，资源差可能吃毒或被卡。

### 场景 C：Mill 高点狙击

- 狙击队占高点。
- 远点发现转移队。
- 枪声吸引第三方。
- 被压制队选择烟/冰墙、绕路或强冲。

### 场景 D：空投争夺

- 空投落在圈边或中心。
- 资源差队追空投。
- 控圈队卡空投路线。
- 激进队选择劝架。

### 场景 E：决赛圈

- 3-5 队进入小圈。
- 掩体、枪线、药量、人数决定最终交火。
- 队伍淘汰、击杀、排名、Booyah 同步到 UI 和战报。

## 20. 建议执行顺序

按阶段 1-8 顺序执行，不建议一次性大重写 UI。先把模拟真相做对，再让 UI 消费统一输出。

最小可提交批次：

1. 地图/POI/资源数据结构。
2. 跳伞与 POI 搜刮。
3. 视野/枪声遭遇。
4. 队伍决策和战斗状态机。
5. 路径/第三方/空投/决赛圈。
6. UI 统一接入和验证。


# Free Fire 电竞俱乐部挂机 Demo 交付说明

- 交付日期：2026-05-14
- 美术接入版更新：2026-05-20
- UI prefab 化更新：2026-05-21
- 交付类型：本地 Windows 可运行 Demo
- Unity 版本：2022.3.47f1
- 构建产物：`Builds/IdleDemo/IdleDemo.exe`
- 主场景：`Assets/IdleDemo/Scenes/MainScene.unity`

## 1. 已实现功能

- 俱乐部首页。
- 核心挂机循环：招募选手 -> 编成 4 人队伍 -> 指派队伍训练挂机或商业赛挂机 -> 定时手动参加大型比赛。
- 选手查看与管理：每名选手独立卡片，可点击选中后操作；选手卡片按标题、核心成长、天赋底子、当前状态、定位适应分区展示。
- 品质颜色展示：普通为白色，稀有为蓝色，精英为紫色，明星为金色，新增超级巨星品质并以红色展示。
- 队伍系统：支持创建队伍、自动编成、手动加入选手，每支队伍固定 4 人；自动编成不再强制四定位各一名。
- 队伍挂机行动：训练挂机持续提升选手能力并产出训练点；商业赛挂机持续产出资金、声望和粉丝。
- 时间流逝可视化：全局顶部显示下一次挂机 Tick 倒计时、大型比赛开放/刷新进度条。
- Debug 菜单：界面右上角提供 `Debug 菜单` 浮窗入口，整合立即挂机、刷新大赛，以及立即添加资金、声望、粉丝、训练点、数据点、试训券、友情点的调试功能。
- 选手定位配置：玩家可为每名选手分配突击、狙击、指挥、支援定位；每名选手展示不同定位适应度。
- 挂机训练入口：可对所选选手制定训练方向并执行专项训练，支持枪法、武器、定位、地图、战术、默契、体能、心态、复盘方向。
- 训练资源校验：单人训练消耗 4 训练点，团队训练消耗 5 训练点，体能恢复消耗 2 训练点；训练点不足时不会结算成长。
- 招募系统 Demo：消耗 1 张试训券刷新 3 名候选，俱乐部声望越高候选品质池越高，展示候选属性，花资金签约其中若干名选手，重复选手转碎片。
- 试训券产出：参与大型比赛保底 +1，排名前 8 额外 +1，排名前 4 再额外 +1。
- 大型比赛系统：大型比赛定时开放，点击参加后进入赛前配置，不会直接开赛；确认参赛后才开始模拟。
- 赛前配置：大型比赛前可选择参赛队伍、激进/稳健/均衡战术与对应搜刮偏好，并可逐个队员手动指定参赛定位；默认使用选手推荐定位，允许多个队员担任同一定位。
- 自动 BR 比赛模拟：搜刮、遭遇战、中期转移、决赛圈。
- 战报系统：一句话结论、核心数据、阶段复盘、整场对局时间线、全员行动记录、关键事件、改进建议。
- 展示系统 Demo：阵容、最强选手、奖杯、最佳战报、战报分享、好友借选手。
- 本地存档：保存/重置 Demo 存档。
- 本地存档扩展：保存选手当前分配定位、训练方向、队伍编成、队伍挂机行动和大型比赛状态。
- 待确认页：列出软测/上线前需要人工确认的问题。
- UI 重做：运行时界面已从 OnGUI/IMGUI 迁移为 UGUI。
- UI prefab 化：主界面 Shell、EventSystem、基础 Rect/Text、垂直/水平布局、面板、按钮、ArtHero、头像、图标卡、分享卡和 Toast 已沉淀为 `Assets/IdleDemo/Resources/IdleDemo/Prefabs/UI/` 下的正式 prefab；运行时正常路径通过 `RuntimeUiPrefabCatalog` 实例化。
- UGUI 依赖：`com.unity.ugui` 已作为工程内 embedded package 引入，去掉官方包自带 Tests，避免无 Test Framework 时 batchmode 编译失败。
- 可玩性增强：新增俱乐部 D/C/B/A/S 评级、首页经营仪表盘、今日目标与奖励领取，强化玩家短期目标。
- 选手养成增强：选手展示特质和状态标签，训练会影响体能/士气，并可能触发额外训练事件；连续低体能训练会进入疲劳状态。
- 招募增强：招募页改为候选卡片，基础信息先展示，花费 3 数据点可深度试训，揭示特质、完整定位适应度和状态信息后再签约。
- 大型比赛增强：赛前新增对手风格情报与赛中手动决策，支持追空投、稳圈边、抓独狼、保排名，并实际影响阶段评分和最终排名。
- 战报增强：战报新增本局记忆点，包含对手风格、赛中决策、MVP、压力位和关键转折；赛事页按核心数据、整场对局、全员行动、赛后复盘分区展示。
- 点击反馈增强：新增全局 UGUI Toast 飘字层，所有活动日志会同步在界面上方浮现；队伍已满后自动编成、无队伍/选手、训练点不足、候选不存在等操作会给出更清晰的即时反馈。
- UI 视觉升级：主页改为资源胶囊 + 三栏经营看板；选手卡增加头像占位、稀有度色块和紧凑主属性区；招募页改为三候选横排卡片；大型比赛改为对手情报/战术方案/参赛队伍三栏配置；战报增加总览、时间线、全员行动、复盘 Tab。
- UI 二次升级：顶部 HUD 改为动态俱乐部状态与资源条；首页增加队伍状态条；选手卡改为头像区 + 属性进度条；大赛队员配置改为独立槽位；战报总览增加奖励预览，降低文本堆叠感。
- IMAGE2 美术接入版：新增原创 P0 美术包，包含俱乐部大厅、训练设施、赛事舞台、战术地图、胜利复盘、选手头像表和 UI 图标表；运行时通过 `ArtAssetCatalog` 统一加载。
- 美术风格落地：核心页面按“Free Fire 式热带电竞战术风”重做首屏表达，首页、训练、招募、赛前、战场、战报和分享卡默认使用背景、头像、图标和短句，减少表格化文字堆叠。
- 视觉问题修复：头像改为保比例显示；页面 hero 降高，首屏不再只有大块空白背景；分享卡新增 6 张 IMAGE2 专用背景并改为半透明信息层。
- 队伍上限：新增基于俱乐部评级的队伍数量上限，D/C/B/A/S 分别最多 1/2/3/4/5 支队伍；达到上限后新增队伍会给出明确提示，提升评级后解锁更多队伍栏位。
- 实时战场拆分：Bermuda 地图、路线和移动节点数据已从实时模拟服务中拆到独立模块。
- Demo 配置外置：初始赛事和 4 名初始选手配置读取 `Assets/IdleDemo/Resources/IdleDemo/Configs/DemoScenarioConfig.json`，缺失时使用代码 fallback。
- 自动化测试：`IdleDemoAutomationSuite` 覆盖配置、固定 seed、战报、训练、招募和分享卡核心字段，并接入 Editor 验证与 Player smoke。
- UI prefab 自动化：新增 `ui_prefabs_load_from_resources`，防止 UI prefab 缺失或绑定组件丢失。

## 2. 如何运行

直接运行：

```powershell
F:\IdleDemo\IdleDemo\Builds\IdleDemo\IdleDemo.exe
```

或者在 Unity 中打开：

```text
F:\IdleDemo\IdleDemo\Assets\IdleDemo\Scenes\MainScene.unity
```

## 3. 已执行验证

Unity 编译与基础验证：

```powershell
& 'F:\Unity2022.3.47f1\Data\Unity.exe' -batchmode -nographics -quit `
  -projectPath 'F:\IdleDemo\IdleDemo' `
  -logFile 'F:\IdleDemo\IdleDemo\Logs\unity-validate.log' `
  -executeMethod IdleDemo.EditorTools.DemoSceneAndBuildTools.RunBasicValidation
```

Windows 构建：

```powershell
& 'F:\Unity2022.3.47f1\Data\Unity.exe' -batchmode -quit `
  -projectPath 'F:\IdleDemo\IdleDemo' `
  -logFile 'F:\IdleDemo\IdleDemo\Logs\unity-build.log' `
  -executeMethod IdleDemo.EditorTools.DemoSceneAndBuildTools.BuildWindowsDemo
```

Player smoke test：

```powershell
& 'F:\IdleDemo\IdleDemo\Builds\IdleDemo\IdleDemo.exe' `
  -batchmode -nographics -smokeTest `
  -logFile 'F:\IdleDemo\IdleDemo\Logs\player-smoke.log'
```

验证结果：

- `Tundra build success`
- `IdleDemo basic validation passed.`
- `Build succeeded: F:\IdleDemo\IdleDemo\Builds/IdleDemo/IdleDemo.exe`
- `IdleDemo test passed: external_config_loads`
- `IdleDemo test passed: realtime_seed_is_stable`
- `IdleDemo test passed: report_uses_realtime_frames`
- `IdleDemo test passed: training_formula_is_bounded`
- `IdleDemo test passed: recruitment_costs_and_pool`
- `IdleDemo test passed: share_card_core_fields`
- `IdleDemo runtime smoke test passed.`
- UGUI 启动短测：正式场景启动后未发现 `Exception`、`NullReferenceException`、`MissingMethodException`；`-nographics` 下出现的 UI Shader/GPU 提示为 NullGfxDevice 环境预期提示。
- 基础验证已覆盖新增玩法字段：对手风格、赛中决策、MVP、战报记忆点。
- 美术接入版验证补充：
  - `Logs/unity-share-art-validate-2.log`：`IdleDemo basic validation passed.`
  - `Logs/unity-share-art-build-2.log`：`Build Finished, Result: Success.`
  - `Logs/player-share-art-smoke-2.log`：`IdleDemo runtime smoke test passed.`
  - 自动化新增 `art_catalog_loads_generated_assets`，覆盖 IMAGE2 主背景、头像表、图标表和分享卡背景加载。
- UI prefab 化验证补充：
  - `Logs/unity-prefab-refactor-validate-builder-entry-marker-1.log`：`IdleDemo basic validation passed.`
  - `Logs/unity-prefab-refactor-clean-build.log`：`Build Finished, Result: Success.`
  - `Logs/runtime-smoke-result.txt`：`PASS`
  - 自动化新增 `ui_prefabs_load_from_resources`，覆盖 14 个 UI prefab 和核心绑定组件加载。

## 4. 仍需后续确认

- 是否升级为内部软测或正式上线版本。
- 配置若进入正式调参，是否从当前 Resources JSON 迁移到 ScriptableObject、CSV 或远程配置。
- 是否接服务端、真实账号、真实好友关系。
- 正式奖励、资源、招募概率、风控规则。
- 招募正式价格和刷新规则。
- 移动端横竖屏、正式授权美术资源、本地化规范。

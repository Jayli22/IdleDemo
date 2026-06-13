# 33 美术接入版交付记录

- 文件名：33_art_integration_delivery_report.md
- 版本：v0.4
- 创建日期：2026-05-20
- 状态：Passed for local visual Demo

## 1. 本轮目标

项目总目标不变，当前版本目标升级为：美术资源接入版可展示 Demo。

视觉方向按 `32_art_style_guideline.md` 执行：Free Fire 式热带电竞战术风。所有新增 P0 美术资源均使用 IMAGE2 生成原创素材，不直接使用或改造官方 Logo、角色、Booyah 图标、地图或联动素材。

## 2. M0-M6 执行结果

| 阶段 | 目标 | 结果 |
|---|---|---|
| M0 | 视觉目标定稿 | 完成。四张参考图已写入 `32_art_style_guideline.md` |
| M1 | 美术资源接入框架 | 完成。新增 `ArtAssetCatalog`，统一读取 Resources 资源 |
| M2 | 首页与导航重做 | 完成。首页接入俱乐部大厅背景、资源胶囊、今日主线和队伍视觉条 |
| M3 | 选手、训练、招募视觉化 | 完成。选手头像、定位图标、训练设施卡和招募候选卡已接入 |
| M4 | 比赛与战场视觉升级 | 完成。赛前页接入赛事舞台背景，战场页接入战术地图底图和事件视觉层 |
| M5 | 战报与分享卡降噪 | 完成。战报默认展示高光复盘、关键转折、核心数据摘要；分享卡接入胜利背景 |
| M6 | 验证与收尾 | 完成。Editor validation、Windows build、Player smoke 均通过 |

## 3. 新增 IMAGE2 美术资源

| 资源 | 路径 | 用途 |
|---|---|---|
| 俱乐部大厅背景 | `Assets/IdleDemo/Resources/IdleDemo/Art/bg_club_lobby.png` | 首页、选手、招募、队伍背景 |
| 训练设施背景 | `Assets/IdleDemo/Resources/IdleDemo/Art/bg_training_facility.png` | 训练页首屏 |
| 赛事舞台背景 | `Assets/IdleDemo/Resources/IdleDemo/Art/bg_match_stage.png` | 大型比赛配置页 |
| 战术地图底图 | `Assets/IdleDemo/Resources/IdleDemo/Art/bg_tactical_map.png` | 实时战场、关键节点战场 |
| 胜利复盘背景 | `Assets/IdleDemo/Resources/IdleDemo/Art/bg_report_victory.png` | 战报、分享卡 |
| 选手头像表 | `Assets/IdleDemo/Resources/IdleDemo/Art/sheet_player_portraits.png` | 选手卡、队伍槽位、招募候选 |
| UI 图标表 | `Assets/IdleDemo/Resources/IdleDemo/Art/sheet_ui_icons.png` | 定位、训练、战场事件图标 |
| 分享卡-赛果海报 | `Assets/IdleDemo/Resources/IdleDemo/Art/share_bg_result_poster.png` | 冠军、翻盘、结算战报 |
| 分享卡-俱乐部名片 | `Assets/IdleDemo/Resources/IdleDemo/Art/share_bg_club_profile.png` | 俱乐部名片、赛季总结 |
| 分享卡-阵容卡 | `Assets/IdleDemo/Resources/IdleDemo/Art/share_bg_lineup.png` | 首发阵容、队伍分享 |
| 分享卡-选手高光 | `Assets/IdleDemo/Resources/IdleDemo/Art/share_bg_player_spotlight.png` | MVP、最强选手 |
| 分享卡-荣誉墙 | `Assets/IdleDemo/Resources/IdleDemo/Art/share_bg_trophy_wall.png` | 奖杯、荣誉墙 |
| 分享卡-招募欧皇 | `Assets/IdleDemo/Resources/IdleDemo/Art/share_bg_recruit_luck.png` | 招募结果 |

## 4. 工程改动摘要

- 新增 `Assets/IdleDemo/Scripts/UI/ArtAssetCatalog.cs`：集中管理背景、头像表、图标表和 fallback。
- 新增 `Assets/IdleDemo/Scripts/UI/RuntimeGameController.ArtUgui.cs`：封装视觉 hero、头像、图标卡、资源胶囊等 UI 组件。
- 更新首页、选手、训练、队伍、招募、赛前、战场、战报、分享卡 UI：降低文本密度，优先使用背景图、头像、图标和短句。
- 更新 `IdleDemoAutomationSuite`：新增 `art_catalog_loads_generated_assets`，防止资源缺失后仍误判通过。

## 5. 验证记录

Editor 基础验证：

- 日志：`Logs/unity-art-validate-2.log`
- 结果：`IdleDemo basic validation passed.`
- 覆盖：脚本编译、自动化测试、IMAGE2 美术资源加载测试。

Windows 构建：

- 日志：`Logs/unity-art-build.log`
- 结果：`Build Finished, Result: Success.`
- 构建产物：`Builds/IdleDemo/IdleDemo.exe`

Player smoke：

- 日志：`Logs/player-art-smoke.log`
- 结果：`IdleDemo runtime smoke test passed.`
- 说明：`-nographics` 下出现的 Sprite shader 报错为 NullGfx 环境提示，未阻塞 smoke。

## 6. 当前结论

当前版本已达到“美术接入版可展示 Demo”的本地验收目标：

- 首屏不再是表格化仪表盘，而是俱乐部大厅主视觉。
- 选手、训练、招募已从文字列表改为头像、图标和设施卡表达。
- 赛前配置和战场页已接入赛事舞台与战术地图视觉。
- 战报和分享卡默认突出高光复盘，不再默认展示完整日志堆叠。
- 美术资源通过统一 catalog 加载，玩法规则、模拟、训练、招募、战报服务未被 UI 资源逻辑污染。

## 7. 保留风险

- 本轮资源为 IMAGE2 原创准正式资源，不代表官方授权素材。
- 仍未做真实移动端横竖屏和低端机视觉性能验收。
- UI 架构已完成正式 prefab 化：运行时正常路径通过 `Resources/IdleDemo/Prefabs/UI` 实例化 Shell、容器、文本、按钮、面板、头像、图标、分享卡和 Toast；动态创建仅保留为 prefab 缺失时的降级保护。

## 8. 2026-05-20 问题修复轮

用户反馈：

- 选手头像比例不对。
- 各页面首屏有大块空白。
- 分享页仍像大量色块占位，没有美术素材。

修复结果：

- 头像改为独立 `PortraitImage` 子节点，启用 `preserveAspect`，不再把头像 sheet 强行拉伸到任意矩形。
- 通用 art hero 高度从 245 调整为 158，首页、招募、选手、队伍、训练、赛事、展示、待确认首屏都会露出后续内容。
- 分享卡新增 6 张 IMAGE2 专用背景，并按卡类型由 `ArtAssetCatalog` 分发。
- 分享卡内部大色块改为半透明信息层，让背景美术成为主视觉。
- 展示页、待确认页从长文本改为 art hero + 图标卡。
- 队伍页从长文本阵容和候选列表改为头像阵容条、候选卡和最近动态卡。

自我 review 结论：

- 首页：主视觉、资源胶囊、今日主线、队伍状态和最新战报均为视觉卡表达，达标。
- 招募：候选以头像卡、稀有度、签约成本和短句表达，达标。
- 选手：头像比例修复，默认只展示定位、状态和三条核心成长，达标。
- 队伍：第二轮补修后不再依赖长阵容文本，达标。
- 训练：设施图标卡 + 选手卡，达标。
- 赛事/战场：赛前 hero、战术配置、战术地图和战报复盘均已接入美术，达标。
- 展示/待确认：已从文本页改为视觉卡，达标。
- 分享弹窗：6 类分享背景接入，色块降为半透明信息层，达标。

最新验证：

- `Logs/unity-share-art-validate-2.log`：`IdleDemo basic validation passed.`
- `Logs/unity-share-art-build-2.log`：`Build Finished, Result: Success.`
- `Logs/player-share-art-smoke-2.log`：`IdleDemo runtime smoke test passed.`

## 9. 2026-05-21 UI prefab 化重构

目标：彻底去掉当前版本“运行时临时拼 UI”的主路径，把 UI 资源和代码职责拆开，形成可维护、可复用、可校验的正式 Unity UI prefab 架构。

落地结果：

- 新增 `Assets/IdleDemo/Resources/IdleDemo/Prefabs/UI/`，生成 14 个正式 UI prefab：`UI_AppShell`、`UI_EventSystem`、`UI_Rect`、`UI_Text`、`UI_VerticalGroup`、`UI_HorizontalGroup`、`UI_Panel`、`UI_Button`、`UI_ArtHero`、`UI_Portrait`、`UI_IconTile`、`UI_SmallIcon`、`UI_ShareCard`、`UI_Toast`。
- 新增 `RuntimeUiPrefabCatalog` 作为唯一 prefab 加载入口；运行时 UI helper 优先实例化 prefab。
- 新增同名绑定组件脚本，保证 prefab 内序列化引用稳定，不再依赖查找散落节点。
- `BuildUgui` 正常路径改为实例化 `UI_AppShell`；动态 Canvas/ScrollView/导航构建只作为缺失 prefab 的降级保护。
- 头像、图标卡、分享卡、按钮、通用面板、Toast、布局容器和文本均切到 prefab-backed 生成。
- Editor 构建流程新增 `IdleDemoUiPrefabBuilder`，validation/build 会确保 prefab 资源存在。
- 自动化新增 `ui_prefabs_load_from_resources`，防止 prefab 丢失或绑定组件丢失后误判通过。

Prefab 修改列表：

| Prefab | 路径 | 用途 |
|---|---|---|
| `UI_AppShell.prefab` | `Assets/IdleDemo/Resources/IdleDemo/Prefabs/UI/UI_AppShell.prefab` | 主 Canvas、顶部 HUD、导航、内容滚动区、操作区、Modal/Toast 根节点 |
| `UI_EventSystem.prefab` | `Assets/IdleDemo/Resources/IdleDemo/Prefabs/UI/UI_EventSystem.prefab` | 运行时输入事件系统 |
| `UI_Rect.prefab` | `Assets/IdleDemo/Resources/IdleDemo/Prefabs/UI/UI_Rect.prefab` | 基础 RectTransform 容器 |
| `UI_Text.prefab` | `Assets/IdleDemo/Resources/IdleDemo/Prefabs/UI/UI_Text.prefab` | 通用文本节点 |
| `UI_VerticalGroup.prefab` | `Assets/IdleDemo/Resources/IdleDemo/Prefabs/UI/UI_VerticalGroup.prefab` | 通用纵向布局容器 |
| `UI_HorizontalGroup.prefab` | `Assets/IdleDemo/Resources/IdleDemo/Prefabs/UI/UI_HorizontalGroup.prefab` | 通用横向布局容器 |
| `UI_Panel.prefab` | `Assets/IdleDemo/Resources/IdleDemo/Prefabs/UI/UI_Panel.prefab` | 通用信息面板 |
| `UI_Button.prefab` | `Assets/IdleDemo/Resources/IdleDemo/Prefabs/UI/UI_Button.prefab` | 导航、底部操作、弹窗操作按钮 |
| `UI_ArtHero.prefab` | `Assets/IdleDemo/Resources/IdleDemo/Prefabs/UI/UI_ArtHero.prefab` | 页面首屏美术标题条 |
| `UI_Portrait.prefab` | `Assets/IdleDemo/Resources/IdleDemo/Prefabs/UI/UI_Portrait.prefab` | 选手头像和队伍槽位 |
| `UI_IconTile.prefab` | `Assets/IdleDemo/Resources/IdleDemo/Prefabs/UI/UI_IconTile.prefab` | 图标信息卡、训练设施卡、状态摘要卡 |
| `UI_SmallIcon.prefab` | `Assets/IdleDemo/Resources/IdleDemo/Prefabs/UI/UI_SmallIcon.prefab` | 小型定位/训练/事件图标 |
| `UI_ShareCard.prefab` | `Assets/IdleDemo/Resources/IdleDemo/Prefabs/UI/UI_ShareCard.prefab` | 分享卡预览根节点和背景层 |
| `UI_Toast.prefab` | `Assets/IdleDemo/Resources/IdleDemo/Prefabs/UI/UI_Toast.prefab` | 全局操作反馈 Toast |

最新验证：

- `Logs/unity-prefab-refactor-validate-builder-entry-marker-1.log`：`IdleDemo basic validation passed.`
- `Logs/unity-prefab-refactor-clean-build.log`：`Build Finished, Result: Success.`
- `Logs/runtime-smoke-result.txt`：`PASS`

## 10. 2026-05-21 UI 全面 prefab 化收敛

目标：把 UI 从“组件 prefab + 页面代码拼装”进一步收敛到“Shell / 原子组件 / 业务卡片 / 弹窗”分层 prefab 架构，并取消主运行路径的动态 UI 兜底。

落地结果：

- `RuntimeUiPrefabCatalog` 改为严格 prefab 加载：缺失 prefab 或绑定组件缺失时直接抛错，不再静默退回临时动态 UI。
- `BuildUgui` 取消动态 Canvas/ScrollView/导航构建分支，主入口只实例化 `UI_AppShell`。
- 选手卡、队伍卡、招募候选卡、选中选手管理面板、分享弹窗升级为业务 prefab。
- 选手页、首页队伍状态、队伍页、招募页、训练选手管理、分享弹窗已接入业务 prefab。
- 自动化测试 `ui_prefabs_load_from_resources` 扩展到业务 prefab，防止资源漏包或绑定组件缺失。

Prefab 修改列表：

| Prefab | 路径 | 变更 |
|---|---|---|
| `UI_AppShell.prefab` | `Assets/IdleDemo/Resources/IdleDemo/Prefabs/UI/UI_AppShell.prefab` | 重新生成，继续作为唯一运行时 Shell |
| `UI_PlayerCard.prefab` | `Assets/IdleDemo/Resources/IdleDemo/Prefabs/UI/UI_PlayerCard.prefab` | 新增，承载选手头像、定位图标、成长条和管理按钮区 |
| `UI_TeamCard.prefab` | `Assets/IdleDemo/Resources/IdleDemo/Prefabs/UI/UI_TeamCard.prefab` | 新增，承载队伍标题、头像阵列、状态和队伍操作区 |
| `UI_RecruitCandidateCard.prefab` | `Assets/IdleDemo/Resources/IdleDemo/Prefabs/UI/UI_RecruitCandidateCard.prefab` | 新增，承载招募候选头像、稀有度条、签约信息和操作区 |
| `UI_SelectedPlayerPanel.prefab` | `Assets/IdleDemo/Resources/IdleDemo/Prefabs/UI/UI_SelectedPlayerPanel.prefab` | 新增，承载选中选手详情、定位按钮、训练方向和执行训练 |
| `UI_ShareModal.prefab` | `Assets/IdleDemo/Resources/IdleDemo/Prefabs/UI/UI_ShareModal.prefab` | 新增，承载分享弹窗遮罩、主题切换、预览根和底部操作 |
| `UI_Rect.prefab` / `UI_Text.prefab` / `UI_VerticalGroup.prefab` / `UI_HorizontalGroup.prefab` / `UI_Panel.prefab` / `UI_Button.prefab` / `UI_ArtHero.prefab` / `UI_Portrait.prefab` / `UI_IconTile.prefab` / `UI_SmallIcon.prefab` / `UI_ShareCard.prefab` / `UI_Toast.prefab` / `UI_EventSystem.prefab` | `Assets/IdleDemo/Resources/IdleDemo/Prefabs/UI/` | 重新生成，作为业务 prefab 的基础层 |

最新验证：

- `Logs/unity-full-prefab-validate-2.log`：脚本编译通过并生成 19 个 UI prefab。
- `Builds/IdleDemo/IdleDemo.exe` 与 `Builds/IdleDemo/IdleDemo_Data/Managed/Assembly-CSharp.dll`：本轮已更新。
- `Logs/runtime-smoke-result.txt`：`PASS`，包含 `ui_prefabs_load_from_resources`。
- `Logs/player-full-prefab-smoke.log`：player smoke 完成；`Sprites/Default` 报错为 `-nographics` NullGfx 环境提示。

## 11. 2026-05-21 UI 架构二次审阅优化

目标：按 UI 架构 review 的 5 个问题继续收敛，把“可用 prefab 化”推进到“页面路由、操作区、页面级组件、绑定校验、构建器职责”均可维护的正式架构。

问题与修复：

- `RuntimeGameController` 当时继续承担页面路由和 action bar 拼装：已拆出 `RuntimeUiPageRouter`、`RuntimeUiActionBarPresenter`、`RuntimeUiActionSpec`；第 15 节已按新版设计废弃全局底部 action bar。
- Legacy OnGUI 仍在默认编译路径：已用 `IDLEDEMO_LEGACY_ONGUI` 宏隔离，默认版本不再编译旧 OnGUI 路径。
- prefab 测试只检查组件存在：新增 `RuntimeUiPrefabBindingValidator`，深度检查 required prefab、绑定组件和关键序列化字段。
- 赛事配置、定位槽、实时地图、战报面板、分享卡正文仍由页面代码拼结构：新增 5 个页面级 prefab 并接入运行时。
- `IdleDemoUiPrefabBuilder` 继续膨胀：新增 `IdleDemoUiPagePrefabBuilder` partial，页面级 prefab 生成逻辑独立归档。

Prefab 修改列表：

| Prefab | 路径 | 变更 |
|---|---|---|
| `UI_MatchConfigPanel.prefab` | `Assets/IdleDemo/Resources/IdleDemo/Prefabs/UI/UI_MatchConfigPanel.prefab` | 新增，承载赛前配置栏目、内容根节点和操作区 |
| `UI_RoleSlot.prefab` | `Assets/IdleDemo/Resources/IdleDemo/Prefabs/UI/UI_RoleSlot.prefab` | 新增，承载队伍布阵定位槽、头像根节点和操作区 |
| `UI_RealtimeBattleMap.prefab` | `Assets/IdleDemo/Resources/IdleDemo/Prefabs/UI/UI_RealtimeBattleMap.prefab` | 新增，承载实时战术地图底板和 overlayRoot |
| `UI_ReportPanel.prefab` | `Assets/IdleDemo/Resources/IdleDemo/Prefabs/UI/UI_ReportPanel.prefab` | 新增，承载战报标题、页签根节点和内容根节点 |
| `UI_ShareCardBody.prefab` | `Assets/IdleDemo/Resources/IdleDemo/Prefabs/UI/UI_ShareCardBody.prefab` | 新增，承载分享卡顶部身份条和正文内容根节点 |
| 既有 19 个 UI prefab | `Assets/IdleDemo/Resources/IdleDemo/Prefabs/UI/` | 重新生成并通过深度绑定校验，当前 UI prefab 总数为 24 |

最新验证：

- `Logs/unity-ui-architecture-validate-5.log`：`IdleDemo basic validation passed.`
- `Logs/unity-ui-architecture-build.log`：`Build Finished, Result: Success.`
- `Logs/runtime-smoke-result.txt`：`PASS`，包含 `ui_prefabs_load_from_resources`。
- `Logs/player-ui-architecture-smoke.log`：player smoke 完成；`Sprites/Default` 报错为 `-nographics` NullGfx 环境提示。

## 12. 2026-05-21 商业 UI 视觉统一重构

目标：解决用户反馈的“大色块、prefab 尺寸不协调、程序员临时 UI 感”，把当前 UI 从“可用 prefab 化”推进到“统一商业移动游戏 UI 规范”。

审计结论：

- 大色块根因：按钮、面板、hero、分享弹窗多处直接写纯色高 alpha `Image.color`，缺少描边、阴影和层级克制。
- 尺寸不协调根因：`IdleDemoUiPrefabBuilder` 与运行时页面分别手写 hero、按钮、头像、卡片、训练设施、招募卡高度。
- 架构风险：视觉规则散落在页面代码，后续每加页面都会继续偏离统一风格。

落地结果：

- 新增 `RuntimeUiTheme`，集中管理深色电竞底、金色/电光青强调色、面板透明度、按钮状态色、hero/卡片/头像/按钮尺寸。
- `IdleDemoUiPrefabBuilder` 与 `IdleDemoUiPagePrefabBuilder` 改为使用统一 Theme，并给面板、按钮、hero、分享卡等 prefab 增加描边和阴影处理。
- 运行时 `AddUguiPanel`、`CreateUguiButton`、hero、icon tile、选手卡、队伍卡、招募卡、赛前配置、战报、分享弹窗切到统一 Theme。
- 导航按钮增加当前页视觉状态，普通操作不再全部大面积金色，金色只保留给确认、签约、保存、分享等关键动作。
- `RuntimeUiPrefabBindingValidator` 增加商业 UI 尺寸和描边校验，防止后续 prefab 又退回扁平大色块。

最新验证：

- `Logs/unity-commercial-ui-prefab-rebuild.log`：`Rebuilt IdleDemo UI prefabs in Assets/IdleDemo/Resources/IdleDemo/Prefabs/UI`。
- `Logs/unity-commercial-ui-validate-3.log`：`IdleDemo basic validation passed.`。
- `Logs/unity-commercial-ui-build.log`：`Build Finished, Result: Success.`。
- `Logs/player-commercial-ui-smoke.log`：Player smoke 输出 `PASS`；`Sprites/Default` 报错仍为 `-nographics` NullGfx 环境提示。

## 13. 2026-05-21 UI 验收执行记录

目标：补齐“能运行”之外的 UI 视觉验收，证明核心页面不是黑图、不是纯色块堆叠，并且 prefab 尺寸/按钮/hero 规则在运行时页面中成立。

新增验收入口：

- `RuntimeGameController.UiAcceptance.cs`：准备演示数据、逐页打开 Home / Recruit / Players / Teams / Training / MatchOverview / MatchRealtime / MatchBattlefield / Showcase / Questions，并检查 hero、文本、按钮、图片、大色块数量和按钮/hero 尺寸。
- `RuntimeUiAcceptanceRunner.cs`：新增 player 参数 `-uiAcceptance`，输出 `Logs/ui-acceptance-report.txt`，在真实图形窗口下输出 `Logs/ui-acceptance-screens/*.png`。

验收结果：

- `Logs/unity-ui-acceptance-clean-toast-validate.log`：`IdleDemo basic validation passed.`。
- `Logs/unity-ui-acceptance-clean-toast-build.log`：`Build Finished, Result: Success.`。
- `Logs/player-ui-acceptance-clean-toast-smoke.log`：原有 runtime smoke 输出 `PASS`。
- `Logs/player-ui-acceptance-clean-toast-window.log`：`IdleDemo UI acceptance passed.`。
- `Logs/ui-acceptance-report.txt`：10 个核心页面全部 `PASS`，每页 `flatBlocks=0`。
- `Logs/ui-acceptance-screens/`：10 张 1280x720 页面截图均非黑图；像素抽样 `uniqueSamples` 范围 22-37，截图文件 272KB-366KB。

人工抽查：

- 首次 batchmode 截图为黑图，已判定不能作为视觉验收依据。
- 改为真实窗口运行后，Home / Players / MatchRealtime 截图可读，导航、hero、资源条、卡片、按钮和美术背景均正常显示。
- 验收截图中已清理准备数据阶段产生的 Toast，避免临时反馈遮挡主视觉。

## 12. 2026-05-21 选手头像与卡片尺寸修复

用户反馈：

- 选手头像颜色不对。
- 选手头像大小没有和背景框对齐。
- 整体选手卡偏大。

修复结果：

- 头像图片不再按稀有度直接染色，保留 IMAGE2 原始头像色彩。
- `UI_Portrait` 运行时固定尺寸居中，不再在普通 `RectTransform` 父节点下拉伸成整块黑底。
- 队伍头像横排关闭强制横向扩展，头像框不再被撑成大槽位。
- 选手卡、选中选手面板、招募卡和定位槽整体高度下调，头像改为更稳定的近正方形呈现。
- 选手卡内图标、标题、属性条行高同步压缩，减少单卡占屏面积。

修改的 .cs：

- `Assets/IdleDemo/Scripts/UI/RuntimeGameController.ArtUgui.cs`
- `Assets/IdleDemo/Scripts/UI/RuntimeGameController.UguiBusinessPrefabs.cs`
- `Assets/IdleDemo/Scripts/UI/RuntimeGameController.UguiRosterPages.cs`
- `Assets/IdleDemo/Scripts/UI/RuntimeGameController.UguiPageComponents.cs`
- `Assets/IdleDemo/Scripts/UI/RuntimeGameController.UguiPagePrefabs.cs`
- `Assets/IdleDemo/Scripts/Editor/IdleDemoUiPrefabBuilder.cs`
- `Assets/IdleDemo/Scripts/Editor/IdleDemoUiPagePrefabBuilder.cs`

修改的 prefab：

目录：`Assets/IdleDemo/Resources/IdleDemo/Prefabs/UI/`

- `UI_Portrait.prefab`
- `UI_PlayerCard.prefab`
- `UI_TeamCard.prefab`
- `UI_RecruitCandidateCard.prefab`
- `UI_RoleSlot.prefab`

最新验证：

- `Logs/unity-portrait-fix-prefab-rebuild.log`：`Rebuilt IdleDemo UI prefabs in Assets/IdleDemo/Resources/IdleDemo/Prefabs/UI`
- `Logs/unity-portrait-fix-validate-2.log`：`IdleDemo basic validation passed.`
- `Logs/unity-portrait-fix-build-2.log`：`Build Finished, Result: Success.`
- `Logs/runtime-smoke-result.txt`：`PASS`，包含 `ui_prefabs_load_from_resources`。
- `Logs/player-portrait-fix-smoke-2.log`：player smoke 完成；`Sprites/Default` 报错为 `-nographics` NullGfx 环境提示。

## 13. 2026-05-21 全项目紧凑 UI 重构

目标：不是单独修选手卡，而是把全项目 UI 从“偏大卡片 + 大块留白”收敛为更紧凑、简洁、首屏信息密度更高的正式 prefab UI。

修复结果：

- 全局控件 padding、横纵布局间距、按钮高度下调。
- 顶部 HUD、导航区、内容滚动区和页面内操作区收紧，释放主内容空间。
- Hero、图标信息卡、指标条、时间线行、列表行统一压缩高度和字号。
- 选手卡改为整卡点击选择，取消卡内独立按钮行，减少无效操作区。
- 首页、招募、选手、队伍、训练、赛事、战报、实时地图、分享弹窗均压缩大块面板高度。
- 招募卡、队伍卡、选中选手面板、赛事定位槽继续保持 prefab-backed，但头像和文本占位更紧凑。
- 实时地图和战报地图保留主视觉，但降低默认高度，避免首屏被单个大图吞掉。

修改的 .cs：

- `Assets/IdleDemo/Scripts/UI/RuntimeUiPlayerCardPrefab.cs`
- `Assets/IdleDemo/Scripts/UI/RuntimeUiPrefabBindingValidator.cs`
- `Assets/IdleDemo/Scripts/UI/RuntimeGameController.ArtUgui.cs`
- `Assets/IdleDemo/Scripts/UI/RuntimeGameController.Ugui.cs`
- `Assets/IdleDemo/Scripts/UI/RuntimeGameController.UguiCommon.cs`
- `Assets/IdleDemo/Scripts/UI/RuntimeGameController.UguiBusinessPrefabs.cs`
- `Assets/IdleDemo/Scripts/UI/RuntimeGameController.UguiRosterPages.cs`
- `Assets/IdleDemo/Scripts/UI/RuntimeGameController.UguiPageComponents.cs`
- `Assets/IdleDemo/Scripts/UI/RuntimeGameController.UguiPagePrefabs.cs`
- `Assets/IdleDemo/Scripts/UI/RuntimeGameController.UguiRecruitPage.cs`
- `Assets/IdleDemo/Scripts/UI/RuntimeGameController.UguiDashboard.cs`
- `Assets/IdleDemo/Scripts/UI/RuntimeGameController.UguiCompetitionPages.cs`
- `Assets/IdleDemo/Scripts/UI/RuntimeGameController.RealtimeBattleUgui.cs`
- `Assets/IdleDemo/Scripts/UI/RuntimeGameController.BattlefieldReportUgui.cs`
- `Assets/IdleDemo/Scripts/UI/RuntimeGameController.SharePreview.cs`
- `Assets/IdleDemo/Scripts/Editor/IdleDemoUiPrefabBuilder.cs`
- `Assets/IdleDemo/Scripts/Editor/IdleDemoUiPagePrefabBuilder.cs`

修改的 prefab：

目录：`Assets/IdleDemo/Resources/IdleDemo/Prefabs/UI/`

- `UI_AppShell.prefab`
- `UI_Button.prefab`
- `UI_Panel.prefab`
- `UI_ArtHero.prefab`
- `UI_IconTile.prefab`
- `UI_PlayerCard.prefab`
- `UI_TeamCard.prefab`
- `UI_RecruitCandidateCard.prefab`
- `UI_SelectedPlayerPanel.prefab`
- `UI_RoleSlot.prefab`
- `UI_MatchConfigPanel.prefab`
- `UI_RealtimeBattleMap.prefab`
- `UI_ReportPanel.prefab`
- `UI_ShareModal.prefab`
- `UI_ShareCard.prefab`
- `UI_ShareCardBody.prefab`

最新验证：

- `Logs/unity-compact-ui-prefab-rebuild.log`：`Rebuilt IdleDemo UI prefabs in Assets/IdleDemo/Resources/IdleDemo/Prefabs/UI`
- `Logs/unity-compact-ui-validate-2.log`：`IdleDemo basic validation passed.`
- `Logs/unity-compact-ui-build.log`：`Build Finished, Result: Success.`
- `Logs/runtime-smoke-result.txt`：`PASS`，包含 `ui_prefabs_load_from_resources`。
- `Logs/player-compact-ui-smoke.log`：player smoke 完成；`Sprites/Default` 报错为 `-nographics` NullGfx 环境提示。

## 14. 2026-05-21 整体 UI 布局级重构

用户追问：上一轮主要是样式优化，整体 UI 布局没有明显变化。

修复结果：

- 首页从线性信息流改为俱乐部指挥台：左侧放资源、主队和战报，右侧放今日决策。
- 选手页改为选手管理工作台：左侧当前选手与培养判断，右侧选手卡库。
- 训练页改为训练对象 + 设施矩阵双栏布局，并修正选中选手 prefab 在窄列中的按钮宽度和真实高度。
- 队伍页改为队伍槽位 + 编成工作台双栏布局，避免队伍状态和候选池混在同一条长列表里。
- 赛事页改为赛前作战台 + 参赛队伍布局，情报、战术、定位槽和确认参赛分区更清楚。
- 新增通用 workbench / column / section title 布局组件，后续页面不再只能堆纵向大卡片。

修改的 .cs：

- `Assets/IdleDemo/Scripts/UI/RuntimeGameController.UguiPageComponents.cs`
- `Assets/IdleDemo/Scripts/UI/RuntimeGameController.UguiDashboard.cs`
- `Assets/IdleDemo/Scripts/UI/RuntimeGameController.UguiPages.cs`
- `Assets/IdleDemo/Scripts/UI/RuntimeGameController.UguiRosterPages.cs`
- `Assets/IdleDemo/Scripts/UI/RuntimeGameController.UguiCompetitionPages.cs`
- `Assets/IdleDemo/Scripts/UI/RuntimeGameController.UguiBusinessPrefabs.cs`
- `Assets/IdleDemo/Scripts/UI/RuntimeGameController.UguiCommon.cs`
- `Assets/IdleDemo/Scripts/UI/RuntimeUiTheme.cs`

最新验证：

- `Logs/unity-ui-layout-refactor-validate-2.log`：`IdleDemo basic validation passed.`
- `Logs/unity-ui-layout-refactor-build-2.log`：`Build Finished, Result: Success.`
- `Logs/runtime-smoke-result.txt`：`PASS`，包含 `ui_prefabs_load_from_resources`。
- `Logs/player-ui-layout-refactor-smoke-2.log`：player smoke 完成。
- `Logs/player-ui-layout-refactor-acceptance-window-2.log`：`IdleDemo UI acceptance passed.`
- `Logs/ui-acceptance-report.txt`：10 个核心页面全部 `PASS`，每页 `flatBlocks=0`。
- `Logs/ui-acceptance-screens/`：重新生成 10 张 1280x720 验收截图；已人工复核 Home / Players / Training / Teams / MatchRealtime。

## 15. 2026-05-21 根据最新设计稿移除全局底部操作栏

目标：按最新 UI 设计稿推进 Unity 实装，解决“底部一排操作按钮仍在、各页面操作不该统一堆到底部”的核心问题。

修复结果：

- 废弃运行时全局 action bar：删除 `RuntimeUiActionBarPresenter` / `RuntimeUiActionSpec`，页面路由只负责构建页面内容。
- `UI_AppShell` 的 `Actions` 根节点改为隐藏零尺寸节点，内容滚动区下沿从 64 收到 18，释放原底部操作栏空间。
- 旧 prefab 兼容：运行时加载 shell 后强制隐藏 `uguiActionRoot`，避免未重建 prefab 时底部操作栏回流。
- 首页新增“今日操作”业务区，领奖、查看队伍、参赛、分享俱乐部放入“今日决策”栏内。
- 展示中心新增“分享操作”业务区；待确认页新增页面内“返回俱乐部”按钮。
- 招募、选手、队伍、训练、赛事和战报页继续使用各自 prefab / 面板内操作区，不再依赖全局底部按钮。

修改的 .cs：

- `Assets/IdleDemo/Scripts/UI/RuntimeGameController.cs`
- `Assets/IdleDemo/Scripts/UI/RuntimeGameController.Ugui.cs`
- `Assets/IdleDemo/Scripts/UI/RuntimeGameController.UguiPrefab.cs`
- `Assets/IdleDemo/Scripts/UI/RuntimeGameController.UguiCommon.cs`
- `Assets/IdleDemo/Scripts/UI/RuntimeGameController.UguiDashboard.cs`
- `Assets/IdleDemo/Scripts/UI/RuntimeGameController.UguiPages.cs`
- `Assets/IdleDemo/Scripts/Editor/IdleDemoUiPrefabBuilder.cs`
- 删除 `Assets/IdleDemo/Scripts/UI/RuntimeUiActionBarPresenter.cs`
- 删除 `Assets/IdleDemo/Scripts/UI/RuntimeUiActionSpec.cs`

最新验证：

- `Logs/unity-ui-v3-context-actions-prefab-rebuild.log`：`Rebuilt IdleDemo UI prefabs in Assets/IdleDemo/Resources/IdleDemo/Prefabs/UI`
- `Logs/unity-validate.log`：`IdleDemo basic validation passed.`
- `Logs/unity-build.log`：`Build Finished, Result: Success.`
- `Logs/runtime-smoke-result.txt`：`PASS`，包含 `ui_prefabs_load_from_resources`。
- `Logs/player-smoke.log`：player smoke 完成；`Sprites/Default` 报错为 `-nographics` NullGfx 环境提示。
- `Logs/player-ui-v3-context-actions-acceptance-window.log`：`IdleDemo UI acceptance passed.`
- `Logs/ui-acceptance-report.txt`：10 个核心页面全部 `PASS`，每页 `flatBlocks=0`。
- `Logs/ui-acceptance-screens/Home.png` / `Showcase.png` / `Questions.png`：已人工复核，底部不再出现全局横向操作按钮栏；首页操作区已上移到“今日决策”顶部，操作进入页面业务区。

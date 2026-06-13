# 31 模块设计自检记录

## 1. 原始目标锚点

来源：`E:/Downloads/Free_Fire_电竞俱乐部挂机完整设计案_v0.2.docx` 与当前 `Docs/project_development_plan.md`。

- 30 秒内理解“我在经营一支 Free Fire 职业战队”。
- 3 分钟内完成训练、比赛、战报、调整闭环。
- 战报是核心反馈，必须说明发生了什么、为什么赢输、下一步该练什么。
- 保留 BR 识别度：跳点、搜刮、枪械、毒圈、决赛圈、Booyah。
- 首版优先验证挂机训练到战报复盘，不扩展实时 PVP、公会战和重商业化。

## 2. 第一轮 Review 与修正

| 模块 | 结论 | 本轮处理 |
| --- | --- | --- |
| 训练 / 比赛 / 战报闭环 | 已符合核心目标 | 保持现有流程 |
| 战报行动建议 | 有偏差：行动计划混用英文标签，不利于中文 Demo 快速理解 | 改为中文 `训练` / `配置` / `行动` 结构 |
| 大型比赛流程 | 有架构风险：UI 直接串联赛前配置、实时模拟、比赛结算、战报、奖励、成长和分享触发 | 新增 `MajorTournamentPlayService` 作为流程 owner |
| 构建工具 | 有交付风险：构建方法每次重建场景，批处理可能停在资产刷新 | 改为场景缺失时才创建，已有场景直接验证和构建 |
| 分享卡 | 符合分享模块设计，继续读取真实战报、阵容和比赛数据 | 保持现有实现 |

## 3. 第二轮自检

- `RuntimeGameController` 不再直接拥有大型比赛完整业务链路，只负责输入和展示。
- 战报建议已能用中文明确指向训练或配置调整。
- 检索确认旧英文行动标签 `Train:` / `Configure:` / `Action:` 已从脚本中移除。
- Unity `RunBasicValidation` 已通过。
- Windows build 已生成最新 `Assembly-CSharp.dll`，Player smoke 已通过。

## 4. 当前模块状态

## 4. 第三轮 Review 与修正

| 模块 | 结论 | 本轮处理 |
| --- | --- | --- |
| 训练流程 | 有架构风险：UI 仍直接串联训练点消耗、训练公式、疲劳/手感、专项成长和团队恢复 | 新增 `TrainingActionService` 作为训练动作 owner |
| 训练 UI | 符合展示目标，但不应持有成长规则 | `RuntimeGameController` 改为只负责选人、切页和显示 service 返回日志 |
| 自动化覆盖 | 缺少训练流程边界测试 | 新增 `training_action_service_coordinates_training`，覆盖单人训练、失败资源提示和团队训练 |

## 5. 第三轮自检

- `RuntimeGameController` 不再直接调用 `TrainingService.Calculate` 或训练点消耗规则。
- 训练点成本常量统一从 `TrainingActionService` 暴露，UI 只读取展示值。
- 单人训练、专项加成、训练后状态、团队训练和恢复已收口到同一个 gameplay owner。
- 第三轮后遗留的挂机训练 Tick 风险，已在第四轮继续处理。

## 6. 第四轮 Review 与修正

| 模块 | 结论 | 本轮处理 |
| --- | --- | --- |
| 挂机队伍 Tick | 有架构风险：UI 仍直接结算训练挂机、商业赛挂机、资源增长和选手经验 | 新增 `IdleTeamActionService` 作为挂机队伍动作 owner |
| UI 计时器 | 符合职责：只负责时间推进和日志展示 | `RuntimeGameController` 保留 Tick 触发，消费 service 返回的消息与商业赛计数 |
| 自动化覆盖 | 缺少挂机 Tick 边界测试 | 新增 `idle_team_action_service_processes_tick`，覆盖训练 Tick 与商业赛 Tick |

## 7. 第四轮自检

- `RuntimeGameController` 不再直接调用 `ApplyIdleTrainingFocus` / `ApplyCommercialMatchPlayerTick`。
- 挂机训练、训练点 +1、商业赛收益、商业赛目标进度已由 `IdleTeamActionService` 统一产出。
- UI 层剩余职责主要是输入、倒计时、页面切换、日志和 UGUI/OnGUI 展示。

## 8. 第五轮 Review 与修正

| 模块 | 结论 | 本轮处理 |
| --- | --- | --- |
| 分享卡预览 | 有架构风险：UI partial 仍持有卡片样式、指标裁剪、上下文文案和卡片类型中文名 | 新增 `ShareCardPresenter` 作为分享卡展示规则 owner |
| 分享 UI | 符合职责：负责布局、按钮和预览控件 | `RuntimeGameController` 只保留布局调用和薄适配 |
| 自动化覆盖 | 缺少分享卡 presenter 边界测试 | 新增 `share_card_presenter_formats_preview`，覆盖主题差异、指标压缩、文案截断和中文类型名 |

## 9. 第五轮自检

- 分享卡样式选择、主指标、统计行压缩、首条高光、上下文文案、卡片类型中文名已从 UI 移到 `ShareCardPresenter`。
- `RuntimeGameController.TextAndShare` 中保留的方法只做 UI 兼容适配，不再持有分享卡展示规则。
- 当前剩余大文件风险主要是 UGUI/OnGUI 具体布局代码体量，不再阻塞原始核心玩法目标。

## 10. 第六轮 Review 与修正

| 模块 | 结论 | 本轮处理 |
| --- | --- | --- |
| 分享卡预览布局 | 有架构风险：主控制器仍内嵌分享弹窗、卡片预览、指标条和 callout 的纯 UGUI 布局代码 | 新增 `RuntimeGameController.SharePreview` partial 作为分享预览布局 owner |
| 分享卡规则 | 已符合职责边界：规则和文案仍由 `ShareCardPresenter` 负责 | 本轮未改卡片生成、指标压缩、主题或保存逻辑 |
| 主控制器体量 | 仍偏大，但本轮移除了一个独立 UI 面板族 | 下一步若继续投入，应拆 legacy OnGUI / 通用 UGUI 页面 builder |

## 11. 第六轮自检

- 分享弹窗与卡片预览布局已从 `RuntimeGameController.cs` 移到 `RuntimeGameController.SharePreview.cs`。
- `RuntimeGameController.cs` 不再持有 `AddShareCardPreview` / `AddShareResultPosterPreview` / `AddShareText` 等分享预览布局方法。
- 第六轮为无行为拆分，保留现有分享触发、卡片生成、主题切换、保存截图和文本导出路径。

## 12. 第七轮 Review 与修正

| 模块 | 结论 | 本轮处理 |
| --- | --- | --- |
| Legacy OnGUI | 有架构风险：旧 IMGUI fallback 与主控制器、UGUI builder 混在同一大文件 | 新增 `RuntimeGameController.LegacyOnGui` partial，承接旧 IMGUI 绘制与旧文本 fallback |
| 共享动作入口 | 需要保持中立：UGUI 和旧 OnGUI 都会调用参赛、领奖、招募、训练等动作 | `OpenMajorTournamentConfig` / `ClaimCompletedObjectives` 等共享动作仍留在主控制器 |
| 死代码 | 有轻微债务：存在未引用的分享证明文本方法 | 删除未引用的 `BuildShareProofText` |

## 13. 第七轮自检

- `RuntimeGameController.cs` 不再持有 `OnGUI` / `DrawPageContent` / `DrawTeamsContent` / `DrawMatchConfigContent` 等旧 IMGUI 视图方法。
- `RuntimeGameController.LegacyOnGui.cs` 只负责旧视图绘制与 fallback 文本，不新增玩法规则。
- 主控制器体量从约 176KB 降到约 143KB；剩余最大债务转为通用 UGUI builder 仍在主控制器内。

## 14. 第八轮 Review 与修正

| 模块 | 结论 | 本轮处理 |
| --- | --- | --- |
| 通用 UGUI builder | 有架构风险：`BuildUgui`、页面构建、toast、地图绘制、按钮/文本控件仍挤在主控制器 | 新增 `RuntimeGameController.Ugui` partial，承接 UGUI 生命周期之外的视图构建代码 |
| 主控制器 | 职责应回到生命周期、状态推进、共享动作、存档和数据编排 | `RuntimeGameController.cs` 保留 `Awake` / `Update` 与共享动作入口，移出约 1655 行 UGUI 代码 |
| 文件体量 | 主控制器已从约 143KB 降到约 53KB | 剩余债务转为 `RuntimeGameController.Ugui` 内部仍可继续按面板族拆分 |

## 15. 第八轮自检

- `RuntimeGameController.cs` 不再持有 `BuildUgui` / `BuildUguiContent` / `AddUgui*` / `ClearChildren` 等 UGUI builder 方法。
- `RuntimeGameController.Ugui.cs` 是纯视图 partial，不改变训练、比赛、招募、分享、存档的业务 owner。
- 主控制器当前主要负责启动、帧推进、共享动作和持久化，已不再是所有 UI 代码的唯一落点。

## 16. 第九轮 Review 与修正

| 模块 | 结论 | 本轮处理 |
| --- | --- | --- |
| 战报战场视图 | 有架构风险：战场回放、实时地图、圈/航线/队员标签绘制与通用 UGUI 页面混在一起 | 新增 `RuntimeGameController.BattlefieldUgui` partial，承接战场回放和实时地图 UI |
| 播放状态推进 | 与战场视图强绑定：match playback / realtime playback 只服务战报页动态视图 | 将 `AdvanceMatchPlayback` / `AdvanceRealtimeBattlePlayback` / 相关跳转与倍速控制一并归入战场 UI owner |
| UGUI partial 体量 | 仍偏大，但已移出最大地图视图族 | 下一步拆通用控件、toast 和 UGUI 基础 helper |

## 17. 第九轮自检

- `RuntimeGameController.Ugui.cs` 不再持有 `AddUguiBattlefieldPanel` / `AddUguiRealtimeBattlePanel` / `AddUguiRealtimeBattleMap` 等战场大视图方法。
- `RuntimeGameController.BattlefieldUgui.cs` 只依赖已有模拟结果和 presenter，不生成比赛结果、不改战报数据。
- UGUI 代码从“所有页面 + 战场地图 + 通用控件”缩小为页面 builder 与基础控件两类债务。

## 18. 第十轮 Review 与修正

| 模块 | 结论 | 本轮处理 |
| --- | --- | --- |
| 通用 UGUI 控件 | 有架构风险：panel、text、button、progress、toast helper 与页面 builder 混在同一文件 | 新增 `RuntimeGameController.UguiCommon` partial，承接通用控件、toast、pointer 和清理逻辑 |
| 页面 builder | 需要继续保留独立 owner：页面内容和通用控件不应互相混杂 | `RuntimeGameController.Ugui` 不再直接持有 `AddUguiPanel` / `CreateText` / `ShowToast` 等基础 helper |

## 19. 第十轮自检

- `RuntimeGameController.UguiCommon.cs` 只负责 UGUI 基础控件、toast 和交互 helper。
- 页面 builder 仍调用共享 helper，但不再直接承载控件创建细节。
- 这轮未改按钮行为、toast 时序、分享弹窗或战场绘制。

## 20. 第十一轮 Review 与修正

| 模块 | 结论 | 本轮处理 |
| --- | --- | --- |
| UGUI 页面 builder | 有架构风险：主页、选手、队伍、训练、比赛、招募、展示、问答页面仍集中在通用 UGUI 文件 | 新增 `RuntimeGameController.UguiPages` partial，承接页面级 builder 和页面内动作绑定 |
| UGUI 生命周期 | 应保持轻量：只负责 Canvas/EventSystem 初始化、刷新和顶栏更新 | `RuntimeGameController.Ugui` 收缩为 UGUI 生命周期 owner |

## 21. 第十一轮自检

- `RuntimeGameController.Ugui.cs` 不再持有 `BuildUguiContent` 和各页面构建方法。
- `RuntimeGameController.UguiPages.cs` 只组织页面布局和按钮入口，不生成比赛结果、不写存档。
- UGUI 责任已分为生命周期、页面、战场、分享预览、通用控件五类。

## 22. 第十二轮 Review 与修正

| 模块 | 结论 | 本轮处理 |
| --- | --- | --- |
| 主控制器动作入口 | 有架构风险：训练、招募、分享、存档、队伍管理仍混在主控制器 | 新增 `TrainingActions` / `RecruitmentActions` / `ShareActions` / `Persistence` / `TeamManagement` partial |
| 主控制器体量 | 已从约 53KB 降到约 23KB | 主文件回到状态字段、生命周期、比赛推进和少量共享文本 helper |
| 机械拆分格式 | 自检发现单块 partial 多插空行 | 已归一化新 partial 格式，保留原方法体行为 |

## 23. 第十二轮自检

- `RuntimeGameController.cs` 不再持有 `TrainAssault` / `RefreshRecruitOffers` / `ShareReport` / `SaveGame` / `EnsureTeams` 等动作族。
- 队伍挂机 tick 与队伍 roster helper 统一归入 `RuntimeGameController.TeamManagement.cs`。
- 分享动作与分享预览布局分离：`ShareActions` 负责触发/生成/保存，`SharePreview` 负责 UI 展示。

## 24. 第十三轮 Review 与修正

| 模块 | 结论 | 本轮处理 |
| --- | --- | --- |
| UGUI 页面族 | 有剩余结构债：`UguiPages` 仍集中承载主页、选手、队伍、比赛、招募、战报等页面实现 | 拆为 `UguiDashboard` / `UguiPageComponents` / `UguiRosterPages` / `UguiCompetitionPages` / `UguiRecruitPage` |
| UGUI 路由层 | 应保留轻量：只做页面切换和动作栏绑定 | `RuntimeGameController.UguiPages` 收缩为 `BuildUguiContent` / `BuildUguiActions` / `AddUguiHeader` |
| 拆分后编译边界 | 新 partial 需要声明自身依赖 | 补齐战场页、比赛页和仪表盘页的数据/训练 namespace |

## 25. 第十三轮自检

- `RuntimeGameController.UguiPages.cs` 从约 37KB 降到约 6KB，只保留路由和动作栏。
- 页面实现已按 dashboard、page components、roster、competition、recruit 分 owner。
- 新增页面 partial 没有生成比赛结果、没有写存档、没有改分享规则，只移动视图代码。

## 26. 第十四轮 Review 与修正

| 模块 | 结论 | 本轮处理 |
| --- | --- | --- |
| Legacy OnGUI fallback | 有剩余结构债：legacy 文件仍混合基础导航、fallback 文本、队伍/选手绘制和比赛配置绘制 | 拆为 `LegacyOnGuiText` / `LegacyOnGuiRoster` / `LegacyOnGuiMatch` |
| Legacy 主文件 | 应只保留旧 UI 框架、导航、动作按钮和通用角色/训练方向按钮 | `RuntimeGameController.LegacyOnGui` 从约 30KB 降到约 11KB |
| namespace 依赖 | 拆分后需避免无效 using 与缺失 using | 移除 legacy 主文件未用 `System.Text`，补齐 roster 文本构建所需 `System.Text` |

## 27. 第十四轮自检

- `LegacyOnGui` 不再承载大段 fallback 文本和页面族绘制。
- `LegacyOnGuiText` 只负责旧文本 fallback；`LegacyOnGuiRoster` 只负责旧选手/队伍绘制；`LegacyOnGuiMatch` 只负责旧比赛配置绘制。
- 这轮仍是纯 UI fallback 拆分，不改 UGUI 主路径和玩法逻辑。

## 28. 第十五轮 Review 与修正

| 模块 | 结论 | 本轮处理 |
| --- | --- | --- |
| 战场 UI | 有剩余结构债：普通战场回放 UI、实时战场 UI 与播放状态推进混在一个文件 | 拆为 `BattlefieldReportUgui` / `RealtimeBattleUgui` / `BattlefieldUgui` |
| 播放状态 owner | 应保持轻量：只推进 replay index、开始/暂停/倍速/跳转 | `RuntimeGameController.BattlefieldUgui` 从约 29KB 降到约 6KB |
| 战场绘制 owner | 普通战报地图和实时地图分别独立 | `BattlefieldReportUgui` 负责战报关键帧，`RealtimeBattleUgui` 负责实时地图层与队员卡 |

## 29. 第十五轮自检

- `BattlefieldUgui` 不再承载地图绘制细节，只保留播放控制。
- `BattlefieldReportUgui` 与 `RealtimeBattleUgui` 只读已有战报/实时快照数据，不改模拟结果。
- 这轮未改战斗模拟、战报生成、实时快照生成或分享卡规则。

## 30. 第十六轮 Review 与修正

| 模块 | 结论 | 本轮处理 |
| --- | --- | --- |
| 主控制器 | 有最后一层结构债：赛事动作、状态文本、活动日志和 legacy 样式仍留在主文件 | 拆为 `TournamentActions` / `StatusText` / `ActivityLog` / `LegacyOnGuiStyle` |
| 主文件职责 | 应只保留状态字段、生命周期和帧推进 | `RuntimeGameController.cs` 从约 23KB 降到约 9KB |
| 引用边界 | 拆出赛事动作后需显式声明 club/share/data/Unity 依赖 | 补齐 `TournamentActions` namespace，移除主文件未用 `System.Text` |

## 31. 第十六轮自检

- `RuntimeGameController.cs` 只保留常量、枚举、字段、`Awake` 和 `Update`。
- 赛事参赛与目标奖励归入 `TournamentActions`，状态/招募/日志文本归入 `StatusText`，活动日志与 legacy 样式各自独立。
- 这轮仍未改任何玩法数值、奖励、模拟或 UI 行为，只调整 owner。

## 32. 当前模块状态

| 模块 | 是否符合原始目标 | 保留风险 |
| --- | --- | --- |
| 选手与属性 | 符合 | 数据模型仍为 Demo 公开字段，正式配置期需继续收口写入边界 |
| 训练系统 | 符合 | 设施升级与离线时长仍是 Demo 颗粒度 |
| 招募系统 | 符合本地 Demo | 正式概率、保底和价格仍需人工确认 |
| 俱乐部经营 | 符合本地 Demo | 经济曲线未作为正式数值验收 |
| BR 模拟 | 符合当前实时战场设计目标 | 真实 FF 数据校准仍未接入 |
| 战报系统 | 符合 | 后续可继续做文案模板化和多语言 key |
| 分享系统 | 符合 | 正式平台 SDK 和权限路径未接入；Demo 预览规则已有 presenter |
| UI 流程 | 符合可玩目标 | 代码 owner 已拆分；剩余主要是正式美术资源、正式 SDK 和产品化适配 |
| 主控制器结构 | 符合当前 Demo 架构目标 | 仍可在正式产品阶段把页面 partial 升级为 MonoBehaviour/Presenter 组合，但当前已无阻塞型 god-script 债务 |

## 33. 结论

当前版本已重新对齐原始策划目标：核心闭环成立，战报可读性更清晰，大型比赛、训练动作、挂机队伍 Tick、分享卡展示规则、分享预览布局、旧 OnGUI fallback 文本/roster/match/style、UGUI 生命周期、页面路由、页面族、战场播放控制、普通战场 UI、实时战场 UI、通用控件、赛事动作、状态文本、活动日志、存档、招募和队伍管理均已有独立 owner。当前可直接从代码结构处理的阻塞型技术债已完成，剩余风险主要是正式产品化依赖：真实数值校准、正式美术/SDK、多语言 key 和正式配置写入边界。

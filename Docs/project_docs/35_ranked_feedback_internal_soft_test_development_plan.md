# 35 线上排位反馈内部软测版详细开发计划

- 文件名：35_ranked_feedback_internal_soft_test_development_plan.md
- 版本：v0.1
- 创建日期：2026-06-05
- 状态：Draft
- 目标版本：Unity 本地包内部软测版
- 需求来源：
  - `Docs/ff_esports_club_manager_ranked_feedback_plan.md`
  - `Docs/project_docs/02_prd_or_gdd.md`
  - `Docs/module_designs/00_module_index.md`

## 1. 总目标

把当前本地 Demo 从“训练 -> 大型比赛 -> 战报”的单一反馈结构，升级为可内部软测的“双赛事反馈结构”：

```text
训练 / 调阵容 / 换战术
-> 属性变化和排位效率预测
-> 线上排位 Tick 验证成长
-> 段位、粉丝、资金、热度和杯赛资格变化
-> 大型 BR 杯赛关键节点
-> 因果战报
-> 可点击下一步行动或分享卡
```

软测版不接真实账号、SDK、活动任务、真实主游戏数据、平台一键分享或 WebGL。所有新增系统必须可本地存档、可固定 seed 验证、可被 `IdleDemoAutomationSuite` 覆盖。

## 2. 当前工程基线

### 2.1 已有能力

- 选手、训练、战术、搜刮、比赛模拟、实时战场、战报、招募、分享卡、本地存档和基础自动化验证已存在。
- 主要运行入口在 `Assets/IdleDemo/Scripts/UI/RuntimeGameController*.cs`。
- 核心服务已按 plain C# 分散在 `Gameplay`、`Simulation`、`Training`、`MatchReport`、`Share`、`Save`、`Club`。
- 自动化验证入口是 `IdleDemo.EditorTools.DemoSceneAndBuildTools.RunBasicValidation`，内部会调用 `IdleDemo.Tests.IdleDemoAutomationSuite.RunOrThrow()`。

### 2.2 主要缺口

- 没有排位状态、段位、排位 Tick、小局结算、小战报。
- 训练结果没有排位效率预测。
- 首页仍偏首周目标 / 商业赛挂机，不是“下一步行动中心”。
- 战报缺少统一因果标签和可点击建议目标。
- 分享系统缺少排位晋级、段位突破、十周年冠军卡。
- 存档没有排位状态和排位事件历史。

## 3. 架构边界

- `Ranked` 新增为独立领域模块，拥有排位分、段位、Tick 规则、小局结算和排位小战报。
- `Training` 只负责训练收益计算；训练后的排位预测由 `RankedEfficiencyProjectionService` 负责。
- `MatchReport` 负责把比赛、排位和训练结果转成可读因果复盘；不直接修改俱乐部状态。
- `Share` 只从真实比赛 / 排位 / 战报数据生成卡片，不自行编造结果。
- `Save` 负责持久化和老存档兼容，不拥有业务规则。
- `RuntimeGameController` 只能做流程编排、输入响应和 UI 绑定，不允许写排位公式、训练预测公式或战报因果规则。
- 不继续向超大类堆核心规则：`MatchSimulationService`、`ShareCardService`、`IdleDemoAutomationSuite` 和 `RuntimeGameController` 可接入新能力，但新增规则优先放小服务。

## 4. Milestone 计划

### M1-RF-01 排位数据模型与默认状态

**Goal**
- 首版本地排位状态可初始化、可计算段位进度、可存档和读取。

**Scope**
- 新增 `Assets/IdleDemo/Scripts/Ranked/RankedModels.cs`。
- 新增 `RankedProgressionService`。
- 扩展 `ClubState` 和 `DemoSaveData`。
- 扩展 `DemoSaveService.Save/TryLoad` 和 `RuntimeGameController.Persistence`。

**Required Changes**
1. 新增 `RankedState`：当前排位分、段位名、段位内进度、累计排位 Tick、小局次数、连胜、最近排位摘要。
2. 新增 `RankedTierConfig`：通用段位配置，不使用正式 FF 官方段位名作为硬依赖。
3. 默认初始排位分为 1000，默认段位为 Bronze III 或等价通用表达。
4. 老存档缺少排位字段时，读取后自动初始化默认排位状态。
5. 保存文件中持久化排位分、段位、进度、Tick 计数、最近 10 条事件摘要。

**Acceptance Criteria**
- 新存档保存后再次读取，排位分和段位不丢失。
- 老存档没有排位字段时能正常进入游戏并生成默认排位状态。
- 段位进度在 0-100 范围内。

### M1-RF-02 排位 Tick 与小局结算

**Goal**
- 玩家不打大型杯赛时，也能通过线上排位 Tick 看到成长验证。

**Scope**
- 新增 `RankedSimulationService`。
- 新增 `RankedEventTextService`。
- 接入 `RuntimeGameController` 的主行动或训练后流程。

**Required Changes**
1. 实现排位分变化公式：

```text
排位分变化 =
排名分
+ 击倒/助攻分
+ 生存时间分
+ 团队协作分
+ 高光事件分
+ 战术匹配加成
+ 选手特质加成
- 风险惩罚
- 状态/体能惩罚
```

2. 首版 Tick 以本地模拟为准，每次玩家完成训练、调整战术或点击排位验证时推进 1-3 个事件。
3. 每个 `RankedTickEvent` 必须包含 BR 语义：跳点、搜刮、击倒、转移、毒圈、空投、决赛圈、晋级中的至少一种。
4. 小局结算输出排位分变化、粉丝变化、资金变化、热度变化和段位进度。
5. 同一输入和 random seed 下，排位 Tick 结果可复现。

**Acceptance Criteria**
- 训练后 2 分钟内的软测流程能看到排位分变化。
- 排位事件不允许只显示“+18”，必须解释来源。
- 排位 Tick 不进入完整实时战场，只进入首页事件流和小战报。

### M1-RF-03 训练预测与反馈文本

**Goal**
- 玩家每次训练后能立刻理解“这次训练如何影响排位”。

**Scope**
- 扩展 `TrainingActionResult`。
- 新增 `RankedEfficiencyProjectionService`。
- 更新训练页面和日志显示。

**Required Changes**
1. `TrainingActionResult` 增加预测摘要、预测区间、推荐验证事件类型。
2. 预测文本使用“区间 + 趋势 + 事件解释”，例如：

```text
地图理解 +3，预计排位效率 +5%-8%，中期转移失误率下降。
推荐验证：接下来 3 轮排位观察转移事件。
```

3. 训练服务不得直接计算排位分；它只返回成长结果。
4. 预测服务读取选手、训练类型、当前战术、当前排位状态，输出展示模型。

**Acceptance Criteria**
- 单人训练、团队训练、体能恢复至少各有一条排位反馈。
- 训练点不足时不生成正向排位预测。
- UI / 日志能同时看到训练收益和排位预测。

### M1-RF-04 首页下一步行动中心

**Goal**
- 首页从“资源入口”升级为软测主引导页。

**Scope**
- 扩展 `ClubHomeObjectivePresenter` 或新增 `ClubHomeDashboardPresenter`。
- 接入 `RuntimeGameController.UguiDashboard` 和 Legacy OnGUI 文本。
- 接入 2D 基地首屏。

**Required Changes**
1. 首页展示：俱乐部评级、当前段位、排位分、粉丝、资金、热度、当前短板、推荐行动、预计收益、排位事件流。
2. 推荐行动来源必须来自训练预测、战报短板、排位摘要或阵容状态。
3. 旧商业赛挂机目标降级为次要经营任务，不再作为首屏主行动。
4. 事件流展示最近 5 条排位事件。

**Acceptance Criteria**
- 首屏能看到“当前段位 / 排位分 / 推荐行动 / 预计收益 / 正在发生”。
- 无战报的新存档也能给出首局推荐行动。
- 有战报后，首页推荐行动能引用战报短板。

### M1-RF-05 杯赛首局收敛与因果战报

**Goal**
- 大型 BR 杯赛成为阶段仪式，不再承担全部短期反馈。

**Scope**
- `MajorTournamentPlayService`。
- `MatchReportModels`、`MatchReportService`、`PostMatchActionPlanService`。
- 必要时新增 `MatchReportCauseTagService`。

**Required Changes**
1. 首局杯赛只暴露 3 个策略：稳健转移、激进抢点、均衡打法。
2. 战报核心数据新增排位验证摘要、排位分变化、粉丝/资金/热度变化。
3. 新增因果标签模型：训练生效、战术影响、短板暴露、选手特质、排位验证、团队协作、高光事件。
4. 每条战报建议必须包含目标动作类型：训练、换战术、调阵容、招募、设施升级、分享。
5. 战报页至少展示一句话结论、核心数据、关键时间线、因果复盘、下一步按钮。

**Acceptance Criteria**
- 战报至少出现 3 类因果标签。
- 至少 1 条建议可回到训练，至少 1 条建议可回到战术或阵容。
- 跳过实时战场后，战报和结果仍一致。

### M1-RF-06 分享卡扩展

**Goal**
- 分享高光覆盖排位晋级、段位突破和十周年主题。

**Scope**
- `ShareModels`、`ShareCardService`、`ShareCardPresenter`。
- `RuntimeGameController.ShareActions` 和分享预览 UI。

**Required Changes**
1. 新增 `ShareTriggerType`：RankPromotion、TierBreakthrough、TenthAnniversaryChampion。
2. 新增 `ShareCardType`：RankPromotion、TierBreakthrough、TenthAnniversaryChampion。
3. 分享卡数据必须读取真实排位分、段位、队伍、MVP、战报高光和主题包。
4. 排位晋级卡只在段位变化或晋级进度跨关键阈值时触发。
5. 十周年主题继续使用 `ShareThemeType.TenthAnniversary`，不写死为唯一模板。

**Acceptance Criteria**
- 排位晋级后能生成排位晋级卡。
- 普通主题和十周年主题都能预览。
- 分享卡标题仍以俱乐部名为主视觉，不变成官方通用海报。

### M1-RF-07 内部软测验收闭环

**Goal**
- 形成可反复验证的本地包软测流程。

**Scope**
- `IdleDemoAutomationSuite`。
- `DemoSceneAndBuildTools.RunBasicValidation`。
- `Docs/project_docs/11_testing_and_acceptance.md`。

**Required Changes**
1. 自动化测试新增：
   - ranked_state_defaults
   - ranked_tick_changes_score
   - ranked_tick_seed_is_stable
   - ranked_progress_clamps_to_0_100
   - training_result_includes_ranked_projection
   - report_contains_cause_tags
   - old_save_initializes_ranked_state
   - rank_promotion_share_card_core_fields
2. Basic Validation 必须覆盖一条最小软测闭环：

```text
创建初始场景
-> 完成一次训练
-> 生成排位预测
-> 推进排位 Tick
-> 打一场大型杯赛
-> 生成因果战报
-> 生成分享卡
```

3. 文档记录软测验收手工路径和自动化命令。

**Acceptance Criteria**
- `RunBasicValidation` 通过。
- 自动化失败时能指出具体子项。
- 文档中明确未覆盖：真实账号、SDK、一键分享、WebGL、移动端性能。

## 5. 软测体验验收标准

- 30 秒内：玩家能理解自己是 FF 电竞俱乐部经理。
- 60 秒内：玩家能完成一次训练，并看到属性变化和排位效率预测。
- 120 秒内：玩家能看到线上排位分变化和 BR 语义事件。
- 300 秒内：玩家能完成训练、排位验证、杯赛、战报、下一步建议或分享卡。
- 首页能持续显示短板、推荐行动和排位事件流。
- 战报能解释训练、战术、选手特质和短板如何影响结果。
- 分享卡读取真实阵容、排位、战报和比赛数据。

## 6. Validation Requirements

每个任务完成后至少运行：

```powershell
& 'F:\Unity2022.3.47f1\Data\Unity.exe' -batchmode -nographics -quit `
  -projectPath 'F:\IdleDemo\IdleDemo' `
  -logFile 'F:\IdleDemo\IdleDemo\Logs\unity-validate.log' `
  -executeMethod IdleDemo.EditorTools.DemoSceneAndBuildTools.RunBasicValidation
```

UI 改动完成后增加一次手工 Play Mode 检查：

```text
首页 -> 训练 -> 排位事件 -> 杯赛 -> 战报 -> 分享预览 -> 保存截图意图
```

完整 build、player smoke、WebGL、SDK、账号链路不在默认验证范围内，除非另行要求。

## 7. 非目标

- 不接真实 Free Fire 账号。
- 不接真实匹配服或主游戏数据。
- 不接活动任务、奖励发放、平台 SDK、一键分享。
- 不做 WebGL、移动端适配或客户端内嵌。
- 不重写实时 BR 战场系统。
- 不把排位公式、战报因果或训练预测写进 UI 类。

## 8. Report Back Format

每个实现 agent 完成任务后按以下格式回报：

```markdown
**Task ID**
- 完成的任务编号。

**Modified Files**
- 修改 / 新增文件列表。

**Key Changes**
- 关键代码与数据改动。

**Validation**
- 运行的命令。
- 通过 / 失败结果。
- 如失败，第一条真实错误。

**Acceptance Evidence**
- 对照本任务验收标准逐条说明。

**Remaining Risk**
- 未覆盖验证、需要产品确认或后续任务处理的问题。
```

## 9. 推荐执行顺序

1. M1-RF-01 排位数据模型与默认状态。
2. M1-RF-02 排位 Tick 与小局结算。
3. M1-RF-03 训练预测与反馈文本。
4. M1-RF-04 首页下一步行动中心。
5. M1-RF-05 杯赛首局收敛与因果战报。
6. M1-RF-06 分享卡扩展。
7. M1-RF-07 内部软测验收闭环。

## 10. 关键风险与修复策略

| 风险 | 修复策略 |
|---|---|
| 排位变成纯数字挂机 | 每个事件必须绑定 BR 语义和来源解释 |
| UI 承载业务规则 | 新建 Ranked/Report/Projection 服务，UI 只消费 ViewModel |
| 大型杯赛存在感变弱 | 排位给成长和资格，杯赛给奖杯、Booyah、完整战报和分享卡 |
| 大文件继续膨胀 | 核心规则放新小服务，现有大类只接入 |
| 老存档读取失败 | 排位字段缺失时默认初始化 |
| 自动化只测编译不测闭环 | Basic Validation 增加训练、排位、杯赛、战报、分享最小路径 |

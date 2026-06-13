# Free Fire 电竞俱乐部经营 - 模块设计案索引

- 版本：v0.1
- 创建日期：2026-05-12
- 来源文档：`E:/Downloads/Free_Fire_电竞俱乐部挂机完整设计案_v0.2.docx`
- 用途：将完整设计案拆分为可并行设计、实现、测试的模块设计文档

## 2026-06-05 排位反馈版同步

- 模块总定位从“电竞俱乐部挂机”更新为“FF 电竞俱乐部经营 + 线上排位分反馈 + 大型 BR 杯赛仪式”。
- 新版核心闭环：训练 / 调阵容 / 换战术 -> 属性与排位效率预测 -> 线上排位 Tick -> 段位与评级成长 -> 大型 BR 杯赛 -> 因果战报 -> 分享卡 / 下一步行动。
- 新增 P0 能力：线上排位分、段位、排位 Tick、小局结算、小战报、首页事件流、战报因果标签、可点击建议、首局 5 分钟金线。
- 十周年改为可配置主题包，不再作为唯一玩法定位。
- 同步来源：`Docs/ff_esports_club_manager_ranked_feedback_plan.md`。

## 1. 模块拆分原则

本次拆分遵循以下原则：

- 保留新版核心闭环：招募选手 -> 编成 4 人队伍 -> 训练 / 调阵容 / 换战术 -> 线上排位 Tick 验证成长 -> 达到排位或评级门槛 -> 参加大型 BR 杯赛 -> 因果战报 -> 分享卡或下一步行动。
- P0 模块优先独立成文，P1 模块按首版可玩性拆分，P2/P3 仅保留扩展入口。
- 每份模块设计案包含：模块目标、功能范围、核心流程、规则、数据需求、验收标准、待确认问题。
- 不自行编造关键数值、奖励产出、商业化规则、服务端接口、上线阈值。

## 2. 模块文件清单

| 文件 | 模块 | 优先级 | 来源章节 |
|---|---|---|---|
| `01_player_and_attribute_module.md` | 选手与属性系统 | P0 | 6-10 |
| `02_training_module.md` | 挂机训练系统 | P0 | 16 |
| `03_tactic_and_loot_module.md` | 战术与搜刮系统 | P0 | 11-12 |
| `04_match_simulation_module.md` | 比赛模拟系统 | P0 | 13 |
| `05_match_report_module.md` | 战报系统 | P0 | 15 |
| `06_tournament_module.md` | 赛事系统 | P0 | 19 |
| `07_recruitment_module.md` | 招募系统 | P1 | 18 |
| `08_club_management_and_economy_module.md` | 俱乐部经营与资源系统 | P1 | 17 |
| `09_social_and_showcase_module.md` | 展示与轻社交系统 | P1 | 20 |
| `10_battle_presentation_module.md` | 战斗演出系统 | P1 | 14 |
| `11_onboarding_and_first_week_module.md` | 首日与首周体验 | P0 | 21 |
| `12_config_and_data_module.md` | 配置与数据表结构 | P0 | 23 |
| `13_ui_flow_module.md` | UI 页面与用户流程 | P0 | 3, 21, 22 |
| `14_module_risk_and_open_questions.md` | 模块风险与待确认问题 | P0 | 25 + 流程规则 |
| `15_share_card_and_viral_module.md` | 分享卡与传播系统 | P0 | `executive_proposal.md` 6, 7, 11-15 |
| `16_br_battlefield_timeline_visualization.md` | BR 战场进程可视化 | P1 | 战场功能优化评审 |
| `17_realtime_battlefield_simulation_mode.md` | 实时 BR 战场模拟模式 | P1+ | 战场功能优化评审 |
| `18_realistic_br_battlefield_simulation_upgrade.md` | 真实 BR 战场模拟升级 | P1+ | 战场真实感升级评审 |
| `19_bermuda_tile_battlefield_map_module.md` | 64x64 Bermuda Tile 战场地图 | P1+ | 战场地形复刻与 Tile 化重构 |
| `20_2d_idle_base_visualization_module.md` | 2D 可视化挂机基地 | P0 | 首屏上手门槛优化评审 |

## 3. 开发顺序建议

1. 先做 `04_match_simulation_module.md`、`12_config_and_data_module.md`、`02_training_module.md`、`13_ui_flow_module.md`，验证线上排位分、段位、排位 Tick、训练预测和首页事件流。
2. 再做 `01_player_and_attribute_module.md`、`03_tactic_and_loot_module.md`、`05_match_report_module.md`，让选手、战术、杯赛和战报都能解释排位变化。
3. 接着做 `20_2d_idle_base_visualization_module.md` 和 `11_onboarding_and_first_week_module.md`，把首页做成下一步行动中心并跑通首局 5 分钟金线。
4. 再做 `06_tournament_module.md`，把排位分、俱乐部评级和大型 BR 杯赛门槛接起来。
5. 再补 `15_share_card_and_viral_module.md`，把战报高光转成 Booyah 冠军卡、MVP 卡和翻盘卡。
6. 然后补 `07_recruitment_module.md`、`08_club_management_and_economy_module.md`、`09_social_and_showcase_module.md`。
7. `10_battle_presentation_module.md` 只作为氛围增强，不应阻塞核心玩法验证。
8. `16_br_battlefield_timeline_visualization.md` 先评审路径语义，再改战场可视化实现。
9. `17_realtime_battlefield_simulation_mode.md` 作为新增实时模式设计，不替代关键节点回放模式。
10. `18_realistic_br_battlefield_simulation_upgrade.md` 作为战场真实感升级总方案，执行前先按阶段拆分实现，避免一次性重写造成不可验证。
11. `19_bermuda_tile_battlefield_map_module.md` 作为实时战场 Tile 化和 Bermuda 地形复刻的实现合同，优先落地 64x64 地图真相层，再接移动、感知、战斗和 UI。

## 4. 编码前最小模块闭环

正式进入原型编码前，至少要确认以下模块之间的接口：

```text
PlayerData
-> RecruitmentOffer
-> ManagedTeam(4人队伍)
-> TrainingResult + RankedEfficiencyPrediction
-> RankedTickEvent
-> RankedMatchSummary
-> IdleBaseActivitySnapshot
-> MajorTournamentMatchResult
-> MatchReportCauseTag
-> ClickableTrainingSuggestion
```

最小闭环只需要：

- 4名初始选手
- 1张地图
- 3种战术
- 4种搜刮偏好
- 6类枪械
- 训练后属性变化和排位效率预测
- 线上排位 Tick、小事件、小局结算和段位进度
- 1 个 2D 基地首屏，能显示 4 名选手当前行为、短板、推荐行动、排位事件流和下一步主行动
- 1 场大型 BR 杯赛关键节点模拟
- 1 份带因果标签和可点击建议的战报
- 1 张可预览的 Booyah / MVP / 排位晋级分享卡
- 训练室、战术室、直播间最小设施入口





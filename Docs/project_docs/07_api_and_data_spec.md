# 07 接口与数据结构文档

- 文件名：07_api_and_data_spec.md
- 版本：v0.1
- 创建日期：2026-05-14
- 最后更新：2026-05-14
- 状态：Draft

## 1. 是否存在 API

当前服务端 API：[条件待确认，确认触发后可能阻塞]

本地原型阶段暂定无服务端 API。

## 2. 是否存在数据结构

存在。首版至少需要以下数据结构：

- PlayerData。
- PlayerGrowth。
- PlayerState。
- TeamSetup。
- TacticData。
- LootPreferenceData。
- WeaponTypeData。
- TrainingSession。
- MatchSetup。
- MatchSimulationResult。
- MatchReport。
- TournamentProgress。
- SaveData。

## 3. API 列表

本地原型阶段不定义远程 API。若接服务端，必须补充请求方法、路径、参数、返回结构、错误码和前端处理规则。

## 4. 数据读写规则

- 配置数据只读。
- 存档数据可写。
- 比赛结果生成后进入战报记录。
- 训练领取后更新选手成长和状态。
- 招募后更新选手池和资源。

## 5. 示例本地服务接口

这些是本地代码服务，不是网络 API：

| 服务 | 输入 | 输出 |
|---|---|---|
| TrainingService | TrainingSession、当前时间 | TrainingResult |
| MatchSimulationService | MatchSetup | MatchSimulationResult |
| MatchReportService | MatchSimulationResult | MatchReport |
| SaveService | SaveData | 本地存档文件 |

## 6. 错误码

本地原型使用本地错误枚举，详见 `24_error_handling_spec.md`。

## 7. 验收标准

- 本地数据结构能支撑最小闭环。
- 无服务端 API 时，文档明确标记不适用。
- 若后续接服务端，本文件必须升级为完整 API 文档。

## 8. 待确认问题

- 是否接服务端。
- 本地存档格式。
- 数据结构是否需要兼容未来服务端。


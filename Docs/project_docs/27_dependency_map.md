# 27 依赖关系图

- 文件名：27_dependency_map.md
- 版本：v0.1
- 创建日期：2026-05-14
- 最后更新：2026-05-14
- 状态：Draft

## 1. 系统依赖

- Unity 2022.3.47f1。
- 当前无第三方包依赖。
- 当前无服务端依赖。

## 2. 模块依赖

```text
Config/Data
-> Player
-> Training
-> Tactic/Loot
-> MatchSimulation
-> MatchReport
-> UI
```

## 3. 接口依赖

本地原型无远程接口。若接服务端，需重新定义 API 依赖。

## 4. 数据依赖

- 选手依赖 PlayerBase、PlayerGrowth、PlayerState。
- 训练依赖 TrainingFacility 和 PlayerData。
- 比赛模拟依赖 TeamSetup、Tactic、LootPreference、Tournament。
- 战报依赖 MatchSimulationResult、MatchReportEvent、Suggestion。

## 5. 配置依赖

配置格式未确认，是 M1 实现前阻塞项。

## 6. 客户端依赖

- Unity Scene。
- UI Prefab。
- 本地存档。
- 配置加载。

## 7. 服务端依赖

[条件待确认，确认触发后可能阻塞]

## 8. 上线前置条件

若只做本地 Demo，不触发上线依赖。若软测或上线，需要：

- 发布与回滚文档。
- 监控指标文档。
- 安全审查。
- 隐私合规。
- 风控设计。

## 9. 可替代方案

- 无服务端：使用本地存档和本地假好友。
- 无热更：使用本地配置资产。
- 无真实美术：使用占位 UI 和文本。

## 10. 验收标准

- 核心模块依赖关系清晰。
- 服务端、上线、配置依赖未确认但已标注。


# 06 技术方案

- 文件名：06_technical_design.md
- 版本：v0.1
- 创建日期：2026-05-14
- 最后更新：2026-05-14
- 状态：Draft

## 1. 技术目标

在 Unity 2022.3.47f1 中建立一个可运行的本地原型工程，优先验证训练、比赛模拟、战报反馈和再次训练的核心闭环。

## 2. 系统架构

```text
Config/Data
-> Domain Model
-> Training Service
-> Match Simulation Service
-> Match Report Service
-> Save Service
-> UI Controller
```

## 3. 客户端设计

建议目录：

```text
Assets/IdleDemo/
  Scripts/
    Core/
    Data/
    Simulation/
    Training/
    MatchReport/
    Recruitment/
    Club/
    UI/
    Save/
    Tests/
  Configs/
  Prefabs/
  Scenes/
  Art/
  Localization/
```

## 4. 服务端设计

当前状态：[条件待确认，确认触发后可能阻塞]

本地原型默认无服务端。若用户确认软测或上线，需要补充：

- API 设计。
- 数据库设计。
- 鉴权和权限。
- 安全审查。
- 监控和回滚。

## 5. 数据库设计概述

本地原型阶段不设计数据库。存档和配置先在本地处理。若接服务端，需要新建 `21_data_migration_plan.md` 和 `23_security_review.md`。

## 6. 配置读取方案

当前配置格式未确认。M0 阶段只创建配置目录。M1 实现前需确认 ScriptableObject、JSON、CSV 或混合方案。

## 7. 错误处理方案

详见 `24_error_handling_spec.md`。

## 8. 权限校验方案

本地原型暂无账号权限。若接服务端，所有奖励、招募、借选手、资源变更必须服务端校验。

## 9. 技术依赖

- Unity 2022.3.47f1。
- 当前 `Packages/manifest.json` 为空。
- 暂不引入第三方依赖，除非后续确认。

## 10. 不允许修改的技术边界

- 不改 Unity ProjectSettings 中与渲染、平台、包管理无关的全局设置，除非有明确任务。
- 不引入第三方库。
- 不接服务端、不写数据库、不写真实支付或商业化逻辑。

## 11. 兼容性要求

目标平台待确认。原案写 Android/iOS 首发，后续 PC。

## 12. 验收标准

- 工程目录结构清晰。
- 核心逻辑可脱离 UI 进行测试。
- 不依赖未确认的服务端或第三方库。

## 13. 待确认问题

- 目标平台。
- 配置格式。
- 存档方案。
- 是否允许引入第三方库。


# 08 代码库上下文文档

- 文件名：08_codebase_context.md
- 版本：v0.2
- 创建日期：2026-05-14
- 最后更新：2026-05-16
- 状态：Draft

## 1. 项目目录结构

当前项目为 Unity 工程：

```text
F:/IdleDemo/IdleDemo/
  Assets/
  Docs/
  Library/
  Logs/
  Packages/
  ProjectSettings/
  UserSettings/
```

## 2. 关键目录说明

| 目录 | 说明 |
|---|---|
| Assets | Unity 资源和代码 |
| Docs | 项目文档 |
| Packages | Unity 包配置 |
| ProjectSettings | Unity 项目设置 |
| Library | Unity 生成缓存，不应手动编辑 |
| Logs | Unity 日志 |
| UserSettings | 本机用户设置 |

## 3. 目标代码目录

```text
Assets/IdleDemo/
  Scripts/
  Resources/IdleDemo/Configs/
  Configs/
  Prefabs/
  Scenes/
  Art/
  Localization/
```

## 4. 现有系统依赖

- Unity 2022.3.47f1。
- `Packages/manifest.json` 使用工程内 embedded `com.unity.ugui`。

## 5. 编码规范

- 业务逻辑优先放在纯 C# 服务和模型中。
- UI Controller 只负责展示和事件转发。
- 配置和存档读写与业务计算分离。
- 关键公式不要硬编码到 UI 层。

## 6. 命名规范

- C# 类型：PascalCase。
- 字段：camelCase 或 Unity 序列化私有字段 `_fieldName`，具体实现前统一。
- 配置 ID：稳定字符串或枚举，格式待确认。

## 7. 构建命令

```powershell
& 'F:\Unity2022.3.47f1\Data\Unity.exe' -batchmode -quit `
  -projectPath 'F:\IdleDemo\IdleDemo' `
  -logFile 'F:\IdleDemo\IdleDemo\Logs\unity-build.log' `
  -executeMethod IdleDemo.EditorTools.DemoSceneAndBuildTools.BuildWindowsDemo
```

## 8. 测试命令

```powershell
& 'F:\Unity2022.3.47f1\Data\Unity.exe' -batchmode -nographics -quit `
  -projectPath 'F:\IdleDemo\IdleDemo' `
  -logFile 'F:\IdleDemo\IdleDemo\Logs\unity-validate.log' `
  -executeMethod IdleDemo.EditorTools.DemoSceneAndBuildTools.RunBasicValidation
```

## 9. Lint 命令

当前未配置独立 Lint；以 Unity 编译和自动化验证作为本地 Demo 的基础质量门。

## 10. 禁止修改文件

- `Library/**`
- `Logs/**`
- `UserSettings/**`
- 未经确认不修改 `ProjectSettings/**`

## 11. 高风险文件

- `Packages/manifest.json`
- `ProjectSettings/ProjectVersion.txt`
- `ProjectSettings/ProjectSettings.asset`

## 12. 验收标准

- 工程上下文清楚。
- 禁止修改和高风险路径明确。
- 构建、测试命令已明确；Lint 暂不进入本地 Demo 范围。

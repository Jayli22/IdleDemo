# game_demo_pitch.pptx 说明

## 1. PPT 文件路径

- `F:\IdleDemo\IdleDemo\game_demo_pitch.pptx`

## 2. 每页内容摘要

1. 封面：Demo 名称、副标题、一句话卖点。
2. 背景与机会：目标用户、品类机会、为什么做。
3. 核心概念：这个 Demo 是 FF 电竞俱乐部经营 + BR 模拟 + 战报分享。
4. 核心玩法循环：30 秒理解身份、3 分钟跑完闭环、30 分钟产生复玩。
5. 关键创新点：战报驱动成长、实时 BR 可信复盘、高光分享卡。
6. 玩家体验路径：新手首次进入 Demo 的完整行为路径。
7. 系统结构：选手/队伍、训练/挂机、赛前配置、实时 BR、战报、分享卡之间的关系。
8. 验证指标：体验理解、闭环完成、因果感、复玩意愿、BR 可信度、传播意愿。
9. 风险与应对：设计、研发、运营、产品化风险及解决方案。
10. 下一步计划：M1-M5 里程碑，以及希望评审给出的决策。

## 3. 如何替换素材和修改文案

- 图片素材位于 `F:\IdleDemo\IdleDemo\Docs\pitch_assets\`。
- 如需替换封面、核心循环、BR 战场、Demo 能力、分享卡或路线图视觉，可以用同名 PNG 覆盖：
  - `cover.png`
  - `loop.png`
  - `br_future.png`
  - `demo_current.png`
  - `share.png`
  - `roadmap.png`
- PPT 内关键文字均为可编辑文本，可直接在 PowerPoint 中修改。
- 如需批量调整版式或重生成 PPT，可修改 `F:\IdleDemo\IdleDemo\Tools\build_game_demo_pitch.py` 后重新运行：

```powershell
& 'C:\Users\jay.li\.cache\codex-runtimes\codex-primary-runtime\dependencies\python\python.exe' `
  'F:\IdleDemo\IdleDemo\Tools\build_game_demo_pitch.py'
```

## 4. 注意

- 生成图只作为未来项目样子和氛围辅助，正式汇报前可替换为真实 UI 截图或正式美术。
- 当前 PPT 不包含真实 Free Fire Logo，避免误用品牌资产；如品牌方确认后可替换封面与主题包视觉。

# 16 埋点与数据分析文档

- 文件名：16_analytics_event_tracking.md
- 版本：v0.2
- 创建日期：2026-05-14
- 最后更新：2026-05-16
- 状态：Draft

## 2026-06-05 排位反馈版同步

- 新增埋点建议：首次训练点击率、训练后排位分查看率、首页推荐行动点击率、排位 Tick 查看率、排位晋级完成率、杯赛参与率、战报建议点击率、分享卡生成/保存率。
- 关键漏斗：训练 -> 排位验证 -> 杯赛 -> 战报建议 -> 下一轮行动 / 分享。

## 1. 触发状态

触发。项目是游戏功能，且需要验证训练、比赛、战报、再训练的核心漏斗。

## 2. 核心漏斗事件

| 事件名 | 触发时机 | 数据用途 |
|---|---|---|
| club_created | 创建俱乐部 | 新手启动 |
| first_team_received | 获得初始4人小队 | 队伍建立 |
| tactic_selected | 选择战术 | 赛前配置 |
| match_started | 开始比赛 | 赛事参与 |
| match_finished | 比赛结束 | 结果分析 |
| report_viewed | 查看战报 | 核心反馈 |
| suggestion_clicked | 点击战报建议 | 战报有效性 |
| share_prompt_shown | 高光结果后展示分享入口 | 分享意愿 |
| share_card_generated | 生成分享卡预览 | 分享卡转化 |
| share_card_saved | 保存分享卡截图 | 保存意图 |
| share_button_clicked | 点击分享按钮 | 平台分享意图 |
| training_started | 开始训练 | 成长行为 |
| training_claimed | 领取训练收益 | 挂机转化 |
| second_match_finished | 完成第二场比赛 | 改善验证 |

## 3. 待补参数

本地 Demo 不接埋点上报，暂不阻塞逻辑原型。

正式软测/上线前需要确认埋点平台、事件命名规范、上报端、必传参数和校验方式。

分享相关参数建议：

| 事件名 | 建议参数 |
|---|---|
| share_prompt_shown | trigger_type, card_type, rank, is_first_booyah |
| share_card_generated | template_id, aspect_ratio, theme_id |
| share_card_saved | card_type, aspect_ratio |
| share_button_clicked | channel, card_type |

## 4. 验收标准

- 核心漏斗事件已列出。
- 未确认的上报实现不进入代码。


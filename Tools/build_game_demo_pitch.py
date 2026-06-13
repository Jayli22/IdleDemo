import os
import shutil
import sys
import zipfile
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[1] / ".codex_ppt_deps"))

from pptx import Presentation
from pptx.dml.color import RGBColor
from pptx.enum.shapes import MSO_AUTO_SHAPE_TYPE, MSO_CONNECTOR
from pptx.enum.text import PP_ALIGN, MSO_ANCHOR
from pptx.util import Inches, Pt


ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / "game_demo_pitch.pptx"
README = ROOT / "README.md"
ASSET_DIR = ROOT / "Docs" / "pitch_assets"
GEN_DIR = Path(r"C:\Users\jay.li\.codex\generated_images\019e2b54-f1ff-7430-a4eb-00f940a75943")

W = Inches(13.333333)
H = Inches(7.5)

COLORS = {
    "bg": RGBColor(10, 16, 26),
    "bg2": RGBColor(15, 25, 40),
    "panel": RGBColor(22, 35, 52),
    "panel2": RGBColor(30, 48, 70),
    "orange": RGBColor(255, 121, 38),
    "amber": RGBColor(255, 181, 73),
    "cyan": RGBColor(0, 194, 255),
    "blue": RGBColor(35, 94, 255),
    "green": RGBColor(66, 220, 150),
    "red": RGBColor(255, 84, 84),
    "white": RGBColor(248, 250, 252),
    "muted": RGBColor(178, 195, 213),
    "dim": RGBColor(110, 130, 150),
}

FONT = "Microsoft YaHei"


def ensure_assets():
    ASSET_DIR.mkdir(parents=True, exist_ok=True)
    names = ["cover", "loop", "br_future", "demo_current", "share", "roadmap"]
    srcs = sorted(GEN_DIR.glob("*.png"), key=lambda p: p.stat().st_mtime) if GEN_DIR.exists() else []
    copied = {}
    for name, src in zip(names, srcs):
        dst = ASSET_DIR / f"{name}.png"
        if not dst.exists() or src.stat().st_mtime > dst.stat().st_mtime:
            shutil.copy2(src, dst)
        copied[name] = dst
    return copied


def blank_slide(prs):
    slide = prs.slides.add_slide(prs.slide_layouts[6])
    bg = slide.background.fill
    bg.solid()
    bg.fore_color.rgb = COLORS["bg"]
    return slide


def add_rect(slide, x, y, w, h, color, transparency=0, radius=True, line=None):
    shape_type = MSO_AUTO_SHAPE_TYPE.ROUNDED_RECTANGLE if radius else MSO_AUTO_SHAPE_TYPE.RECTANGLE
    s = slide.shapes.add_shape(shape_type, x, y, w, h)
    s.fill.solid()
    s.fill.fore_color.rgb = color
    s.fill.transparency = transparency
    if line is None:
        s.line.fill.background()
    else:
        s.line.color.rgb = line
        s.line.width = Pt(1)
    return s


def add_text(slide, text, x, y, w, h, size=24, color=None, bold=False, align="left", valign="top"):
    box = slide.shapes.add_textbox(x, y, w, h)
    tf = box.text_frame
    tf.clear()
    tf.word_wrap = True
    tf.margin_left = Inches(0.02)
    tf.margin_right = Inches(0.02)
    tf.margin_top = Inches(0.01)
    tf.margin_bottom = Inches(0.01)
    tf.vertical_anchor = {
        "top": MSO_ANCHOR.TOP,
        "middle": MSO_ANCHOR.MIDDLE,
        "bottom": MSO_ANCHOR.BOTTOM,
    }[valign]
    p = tf.paragraphs[0]
    p.alignment = {"left": PP_ALIGN.LEFT, "center": PP_ALIGN.CENTER, "right": PP_ALIGN.RIGHT}[align]
    run = p.add_run()
    run.text = text
    run.font.name = FONT
    run.font.size = Pt(size)
    run.font.bold = bold
    run.font.color.rgb = color or COLORS["white"]
    return box


def add_bullets(slide, items, x, y, w, h, size=20, color=None, bullet_color=None, gap=0.36):
    yy = y
    for item in items:
        add_text(slide, "•", x, yy, Inches(0.25), Inches(0.25), size=size + 2, color=bullet_color or COLORS["orange"], bold=True)
        add_text(slide, item, x + Inches(0.28), yy - Inches(0.01), w - Inches(0.3), Inches(gap), size=size, color=color or COLORS["white"])
        yy += Inches(gap)


def add_title(slide, title, subtitle=None):
    add_text(slide, title, Inches(0.55), Inches(0.36), Inches(8.8), Inches(0.55), size=29, bold=True)
    if subtitle:
        add_text(slide, subtitle, Inches(0.57), Inches(0.92), Inches(8.7), Inches(0.32), size=13, color=COLORS["muted"])
    add_rect(slide, Inches(0.55), Inches(1.22), Inches(1.0), Inches(0.045), COLORS["orange"], radius=False)


def add_memory(slide, text):
    add_rect(slide, Inches(0.55), Inches(6.92), Inches(12.25), Inches(0.36), COLORS["panel"], transparency=8, radius=True, line=COLORS["cyan"])
    add_text(slide, "评审记住：" + text, Inches(0.78), Inches(6.995), Inches(11.7), Inches(0.2), size=12, color=COLORS["muted"])


def add_picture_cover(slide, path, alpha_rect=True):
    if path and Path(path).exists():
        slide.shapes.add_picture(str(path), 0, 0, width=W, height=H)
        if alpha_rect:
            add_rect(slide, 0, 0, W, H, RGBColor(0, 0, 0), transparency=28, radius=False)


def add_tag(slide, text, x, y, color=COLORS["orange"]):
    add_rect(slide, x, y, Inches(1.45), Inches(0.34), color, transparency=0, radius=True)
    add_text(slide, text, x, y + Inches(0.065), Inches(1.45), Inches(0.16), size=11, color=COLORS["bg"], bold=True, align="center")


def add_flow_node(slide, text, x, y, w=1.45, color=None):
    add_rect(slide, Inches(x), Inches(y), Inches(w), Inches(0.58), color or COLORS["panel2"], transparency=0, radius=True, line=COLORS["cyan"])
    add_text(slide, text, Inches(x + 0.08), Inches(y + 0.16), Inches(w - 0.16), Inches(0.18), size=13, bold=True, align="center")


def add_arrow(slide, x1, y1, x2, y2, color=COLORS["cyan"]):
    c = slide.shapes.add_connector(MSO_CONNECTOR.STRAIGHT, Inches(x1), Inches(y1), Inches(x2), Inches(y2))
    c.line.color.rgb = color
    c.line.width = Pt(2.0)
    try:
        c.line.end_arrowhead = True
    except Exception:
        pass
    return c


def add_kicker(slide, text, x, y):
    add_text(slide, text, Inches(x), Inches(y), Inches(4.2), Inches(0.22), size=11, color=COLORS["orange"], bold=True)


def slide_cover(prs, assets):
    s = blank_slide(prs)
    add_picture_cover(s, assets.get("cover"))
    add_rect(s, Inches(0.6), Inches(0.65), Inches(6.5), Inches(0.36), COLORS["orange"], transparency=0, radius=True)
    add_text(s, "内部立项 / Demo 评审", Inches(0.82), Inches(0.725), Inches(3.8), Inches(0.14), size=11, color=COLORS["bg"], bold=True)
    add_text(s, "Free Fire\n电竞俱乐部\n轻量小游戏", Inches(0.58), Inches(1.35), Inches(6.6), Inches(2.25), size=43, bold=True)
    add_text(s, "以俱乐部经营为外壳，以 BR 模拟和战报复盘为核心，以高光分享卡承接传播。", Inches(0.62), Inches(3.78), Inches(6.2), Inches(0.56), size=19, color=COLORS["white"])
    add_tag(s, "经营战队", Inches(0.62), Inches(4.65), COLORS["cyan"])
    add_tag(s, "BR复盘", Inches(2.22), Inches(4.65), COLORS["orange"])
    add_tag(s, "高光分享", Inches(3.82), Inches(4.65), COLORS["green"])
    add_text(s, "game_demo_pitch.pptx", Inches(0.62), Inches(6.8), Inches(3.2), Inches(0.18), size=10, color=COLORS["dim"])


def slide_background(prs, assets):
    s = blank_slide(prs)
    add_title(s, "背景与机会", "目标不是投资路演，而是判断这个 Demo 是否值得继续投入")
    add_text(s, "机会来自三个交叉点", Inches(0.75), Inches(1.65), Inches(4.8), Inches(0.42), size=27, bold=True)
    labels = [
        ("现有/流失 FF 玩家", "熟悉 Booyah、毒圈、枪械和赛事记忆"),
        ("轻量经营品类", "低压力、碎片化、可复玩"),
        ("IP 活动传播", "战报和冠军卡比公告更容易被晒出"),
    ]
    y = 2.32
    for i, (head, body) in enumerate(labels):
        add_rect(s, Inches(0.78), Inches(y), Inches(5.0), Inches(0.78), COLORS["panel"], transparency=0, radius=True, line=COLORS["cyan" if i == 0 else "orange"])
        add_text(s, head, Inches(1.05), Inches(y + 0.13), Inches(4.4), Inches(0.2), size=17, bold=True)
        add_text(s, body, Inches(1.05), Inches(y + 0.43), Inches(4.3), Inches(0.18), size=11.5, color=COLORS["muted"])
        y += 1.02
    if assets.get("demo_current"):
        s.shapes.add_picture(str(assets["demo_current"]), Inches(6.55), Inches(1.42), width=Inches(5.95), height=Inches(3.35))
        add_rect(s, Inches(6.55), Inches(4.9), Inches(5.95), Inches(0.9), COLORS["panel"], transparency=0, radius=True)
        add_text(s, "为什么现在做", Inches(6.85), Inches(5.05), Inches(2.5), Inches(0.22), size=17, bold=True, color=COLORS["orange"])
        add_text(s, "已有可运行 Demo，下一步应验证玩家是否真的愿意“训练→再战→分享”。", Inches(6.85), Inches(5.36), Inches(5.2), Inches(0.26), size=13.5, color=COLORS["white"])
    add_memory(s, "这不是一次性活动页，而是可以用十周年首发的轻量 FF 玩法。")


def slide_concept(prs, assets):
    s = blank_slide(prs)
    add_title(s, "核心概念", "一句话说明这个 Demo 是什么")
    add_text(s, "玩家经营一支 FF 电竞俱乐部，\n通过训练、战术和 BR 复盘，\n带队打出 Booyah。", Inches(0.8), Inches(1.5), Inches(6.2), Inches(1.45), size=32, bold=True)
    add_bullets(s, [
        "不是实时 PVP，也不是单纯战报生成器",
        "玩家的选择进入比赛模拟，战报再反向指导成长",
        "高光结果可沉淀为冠军卡、MVP 卡和翻盘卡",
    ], Inches(0.9), Inches(3.35), Inches(5.7), Inches(1.35), size=15)
    if assets.get("br_future"):
        s.shapes.add_picture(str(assets["br_future"]), Inches(7.25), Inches(1.28), width=Inches(5.1), height=Inches(3.05))
    add_rect(s, Inches(7.25), Inches(4.65), Inches(5.1), Inches(1.28), COLORS["panel"], transparency=0, radius=True, line=COLORS["orange"])
    add_text(s, "核心判断", Inches(7.55), Inches(4.86), Inches(1.4), Inches(0.2), size=15, color=COLORS["orange"], bold=True)
    add_text(s, "如果玩家相信“我调了阵容/训练，所以下一场变好了”，这个 Demo 就有继续投入价值。", Inches(7.55), Inches(5.23), Inches(4.55), Inches(0.3), size=13.5, color=COLORS["white"])
    add_memory(s, "玩法成立点是“决策 → 比赛 → 战报 → 再调整”的因果感。")


def slide_loop(prs, assets):
    s = blank_slide(prs)
    add_title(s, "核心玩法循环", "用 30 秒、3 分钟、30 分钟拆清玩家体验")
    add_text(s, "30秒：理解身份", Inches(0.8), Inches(1.48), Inches(2.7), Inches(0.25), size=18, bold=True, color=COLORS["cyan"])
    add_flow_node(s, "俱乐部首页", 0.75, 1.95, 1.5)
    add_arrow(s, 2.32, 2.24, 2.8, 2.24)
    add_flow_node(s, "队伍状态", 2.85, 1.95, 1.5)
    add_arrow(s, 4.42, 2.24, 4.9, 2.24)
    add_flow_node(s, "今日目标", 4.95, 1.95, 1.5)

    add_text(s, "3分钟：跑完闭环", Inches(0.8), Inches(3.03), Inches(2.7), Inches(0.25), size=18, bold=True, color=COLORS["orange"])
    nodes = [("训练", 0.75), ("赛前配置", 2.45), ("BR比赛", 4.15), ("战报复盘", 5.85)]
    for idx, (t, x) in enumerate(nodes):
        add_flow_node(s, t, x, 3.5, 1.35, COLORS["panel2"])
        if idx < len(nodes) - 1:
            add_arrow(s, x + 1.4, 3.79, x + 1.65, 3.79, COLORS["orange"])

    add_text(s, "30分钟：产生复玩", Inches(0.8), Inches(4.58), Inches(2.8), Inches(0.25), size=18, bold=True, color=COLORS["green"])
    nodes2 = [("补强选手", 0.75), ("提升评级", 2.45), ("解锁队伍", 4.15), ("生成分享卡", 5.85)]
    for idx, (t, x) in enumerate(nodes2):
        add_flow_node(s, t, x, 5.05, 1.35, COLORS["panel"])
        if idx < len(nodes2) - 1:
            add_arrow(s, x + 1.4, 5.34, x + 1.65, 5.34, COLORS["green"])

    if assets.get("loop"):
        s.shapes.add_picture(str(assets["loop"]), Inches(8.0), Inches(1.45), width=Inches(4.35), height=Inches(3.0))
    add_rect(s, Inches(8.0), Inches(4.72), Inches(4.35), Inches(1.15), COLORS["panel"], radius=True, line=COLORS["cyan"])
    add_text(s, "循环核心", Inches(8.28), Inches(4.96), Inches(1.5), Inches(0.2), size=15, color=COLORS["cyan"], bold=True)
    add_text(s, "挂机提供积累，比赛提供情绪，战报提供下一步。", Inches(8.28), Inches(5.32), Inches(3.7), Inches(0.24), size=13.5)
    add_memory(s, "评审要看的是闭环是否让玩家愿意再打一场。")


def slide_innovations(prs, assets):
    s = blank_slide(prs)
    add_title(s, "关键创新点", "只讲最值得验证的 3 个差异化机制")
    items = [
        ("01", "战报驱动成长", "不是看排名结束，而是明确告诉玩家下一步该训练、调阵容还是改战术。"),
        ("02", "实时 BR 可信复盘", "航线、落点、搜刮、毒圈、空投和决赛圈来自同一场模拟，不重新随机。"),
        ("03", "高光分享卡", "Booyah、MVP、翻盘等结果读取真实战报与阵容，转成可传播素材。"),
    ]
    x = 0.85
    for num, title, body in items:
        add_rect(s, Inches(x), Inches(1.55), Inches(3.75), Inches(4.55), COLORS["panel"], transparency=0, radius=True, line=COLORS["orange" if num == "01" else "cyan"])
        add_text(s, num, Inches(x + 0.25), Inches(1.85), Inches(0.8), Inches(0.35), size=24, color=COLORS["orange"], bold=True)
        add_text(s, title, Inches(x + 0.25), Inches(2.45), Inches(3.05), Inches(0.45), size=22, bold=True)
        add_text(s, body, Inches(x + 0.25), Inches(3.3), Inches(3.1), Inches(1.2), size=15, color=COLORS["muted"])
        x += 4.05
    add_memory(s, "Demo 的差异化不是系统多，而是“结果可解释、可复盘、可分享”。")


def slide_first_session(prs, assets):
    s = blank_slide(prs)
    add_title(s, "玩家体验路径", "新手第一次进入 Demo 的完整行为路径")
    steps = [
        ("进入首页", "理解自己是俱乐部经理"),
        ("自动编队", "看到 4 名选手差异"),
        ("选择训练", "对短板做第一次干预"),
        ("赛前配置", "选战术 / 搜刮 / 定位"),
        ("观看战场", "看到 BR 过程和关键节点"),
        ("读战报", "知道为什么赢输"),
        ("再调整", "训练或补强再打一场"),
        ("生成卡", "保存 Booyah / MVP / 翻盘"),
    ]
    start_x, y = 0.65, 1.55
    for i, (head, body) in enumerate(steps):
        row = i // 4
        col = i % 4
        x = start_x + col * 3.08
        yy = y + row * 2.0
        add_rect(s, Inches(x), Inches(yy), Inches(2.65), Inches(1.2), COLORS["panel"], radius=True, line=COLORS["cyan" if i < 4 else "orange"])
        add_text(s, f"{i+1}", Inches(x + 0.16), Inches(yy + 0.13), Inches(0.42), Inches(0.22), size=14, color=COLORS["orange"], bold=True)
        add_text(s, head, Inches(x + 0.62), Inches(yy + 0.18), Inches(1.8), Inches(0.22), size=16, bold=True)
        add_text(s, body, Inches(x + 0.25), Inches(yy + 0.62), Inches(2.15), Inches(0.3), size=11.5, color=COLORS["muted"])
        if col < 3:
            add_arrow(s, x + 2.66, yy + 0.6, x + 2.98, yy + 0.6, COLORS["dim"])
    add_memory(s, "第一次体验必须让玩家完成“我做选择 → 比赛变化 → 我知道下一步”的闭环。")


def slide_system(prs, assets):
    s = blank_slide(prs)
    add_title(s, "系统结构", "核心系统模块图：当前 Demo 应继续围绕这些 owner 收敛")
    center_x, center_y = 5.15, 2.95
    add_rect(s, Inches(center_x), Inches(center_y), Inches(2.9), Inches(1.05), COLORS["orange"], radius=True)
    add_text(s, "大型比赛流程\nMajorTournament", Inches(center_x + 0.22), Inches(center_y + 0.18), Inches(2.45), Inches(0.35), size=16, color=COLORS["bg"], bold=True, align="center")
    modules = [
        ("选手/队伍", "属性、定位、评级上限", 0.72, 1.35, COLORS["cyan"]),
        ("训练/挂机", "成长、体能、商业收益", 0.72, 4.35, COLORS["green"]),
        ("赛前配置", "战术、搜刮、决策", 4.6, 0.95, COLORS["orange"]),
        ("实时 BR 模拟", "Bermuda、圈、空投、事件", 8.55, 1.35, COLORS["cyan"]),
        ("战报复盘", "时间线、关键事件、建议", 8.55, 4.35, COLORS["orange"]),
        ("分享卡", "冠军、MVP、翻盘", 4.6, 5.1, COLORS["green"]),
    ]
    for title, body, x, y, color in modules:
        add_rect(s, Inches(x), Inches(y), Inches(3.0), Inches(1.0), COLORS["panel"], radius=True, line=color)
        add_text(s, title, Inches(x + 0.25), Inches(y + 0.18), Inches(2.5), Inches(0.2), size=15, bold=True, color=color)
        add_text(s, body, Inches(x + 0.25), Inches(y + 0.55), Inches(2.45), Inches(0.18), size=10.5, color=COLORS["muted"])
        add_arrow(s, x + 1.5, y + 0.5, center_x + 1.45, center_y + 0.52, color)
    add_memory(s, "系统不是堆功能：所有模块都服务“比赛结果可解释、可调整、可分享”。")


def slide_metrics(prs, assets):
    s = blank_slide(prs)
    add_title(s, "验证指标", "Demo 阶段验证“值不值得继续做”，不是验证商业化收入")
    rows = [
        ("体验理解", "30秒内理解俱乐部身份", "新手访谈 / 首屏停留"),
        ("闭环完成", "3-5分钟完成训练→比赛→战报", "首局完成率 / 流失点"),
        ("因果感", "玩家能说出为什么赢/输", "战报理解访谈"),
        ("复玩意愿", "战报后愿意训练或再打一场", "二局进入率"),
        ("BR可信度", "战场、时间线、战报不矛盾", "QA + 玩家反馈"),
        ("传播意愿", "愿意生成/保存分享卡", "生成率 / 保存率"),
    ]
    x0, y0 = 0.72, 1.55
    colw = [2.2, 4.8, 4.6]
    headers = ["验证维度", "关键问题", "观察方式"]
    x = x0
    for h, w in zip(headers, colw):
        add_rect(s, Inches(x), Inches(y0), Inches(w), Inches(0.48), COLORS["orange"], radius=False)
        add_text(s, h, Inches(x + 0.12), Inches(y0 + 0.13), Inches(w - 0.24), Inches(0.16), size=12, color=COLORS["bg"], bold=True, align="center")
        x += w
    y = y0 + 0.5
    for i, row in enumerate(rows):
        x = x0
        fill = COLORS["panel"] if i % 2 == 0 else COLORS["bg2"]
        for txt, w in zip(row, colw):
            add_rect(s, Inches(x), Inches(y), Inches(w), Inches(0.58), fill, radius=False, line=COLORS["bg"])
            add_text(s, txt, Inches(x + 0.14), Inches(y + 0.18), Inches(w - 0.28), Inches(0.16), size=11.5, color=COLORS["white" if x == x0 else "muted"], bold=(x == x0))
            x += w
        y += 0.58
    add_memory(s, "继续投入的前提：玩家理解因果、愿意再打一场、愿意晒结果。")


def slide_risk(prs, assets):
    s = blank_slide(prs)
    add_title(s, "风险与应对", "把风险拆成设计、研发、运营三类")
    risks = [
        ("设计风险", "只像挂机收菜，缺少 FF 战斗味", "首局强制展示 BR 关键节点；战报必须解释跳点/毒圈/空投/决赛圈"),
        ("研发风险", "实时战场过重，拖慢轻量体验", "默认关键节点回放；实时模式可跳过；远端 AI 降频但结果保留"),
        ("运营风险", "分享像普通活动海报，缺少个人结果", "分享卡读取真实阵容、MVP、排名、关键事件；主题模板可替换"),
        ("产品化风险", "Demo 数值和美术不能直接上线", "正式软测前单独评审经济、配置、美术、SDK、本地化和权限路径"),
    ]
    y = 1.5
    for label, risk, solution in risks:
        add_rect(s, Inches(0.8), Inches(y), Inches(2.0), Inches(0.85), COLORS["panel2"], radius=True, line=COLORS["red" if "风险" in label else "orange"])
        add_text(s, label, Inches(1.05), Inches(y + 0.28), Inches(1.5), Inches(0.18), size=14, bold=True, color=COLORS["orange"], align="center")
        add_rect(s, Inches(3.0), Inches(y), Inches(3.4), Inches(0.85), COLORS["panel"], radius=True)
        add_text(s, risk, Inches(3.22), Inches(y + 0.2), Inches(2.9), Inches(0.32), size=12.5, color=COLORS["white"], bold=True)
        add_rect(s, Inches(6.65), Inches(y), Inches(5.8), Inches(0.85), COLORS["bg2"], radius=True, line=COLORS["green"])
        add_text(s, solution, Inches(6.9), Inches(y + 0.17), Inches(5.25), Inches(0.35), size=11.5, color=COLORS["muted"])
        add_arrow(s, 6.42, y + 0.42, 6.62, y + 0.42, COLORS["green"])
        y += 1.15
    add_memory(s, "最大风险不是做不出来，而是没有收敛成一个好懂、好玩、好晒的体验。")


def slide_plan(prs, assets):
    s = blank_slide(prs)
    add_title(s, "下一步计划与评审决策", "从功能扩展转向体验收敛和对外表达")
    stages = [
        ("M1", "体验压缩", "首局流程、战报入口、演示路径"),
        ("M2", "BR味道", "Bermuda、毒圈、空投、决赛圈"),
        ("M3", "分享链路", "冠军卡、MVP卡、翻盘卡"),
        ("M4", "产品化", "美术、配置、SDK、本地化"),
        ("M5", "可选扩展", "赛事联动、战队活动、轻社交"),
    ]
    x = 0.7
    for i, (m, title, body) in enumerate(stages):
        color = [COLORS["cyan"], COLORS["orange"], COLORS["green"], COLORS["amber"], COLORS["blue"]][i]
        add_rect(s, Inches(x), Inches(1.55), Inches(2.25), Inches(2.55), COLORS["panel"], radius=True, line=color)
        add_text(s, m, Inches(x + 0.22), Inches(1.82), Inches(0.8), Inches(0.32), size=22, bold=True, color=color)
        add_text(s, title, Inches(x + 0.22), Inches(2.42), Inches(1.65), Inches(0.24), size=17, bold=True)
        add_text(s, body, Inches(x + 0.22), Inches(2.95), Inches(1.65), Inches(0.55), size=11.5, color=COLORS["muted"])
        if i < len(stages) - 1:
            add_arrow(s, x + 2.28, 2.82, x + 2.55, 2.82, color)
        x += 2.45
    add_rect(s, Inches(0.85), Inches(4.65), Inches(5.5), Inches(1.32), COLORS["panel"], radius=True, line=COLORS["orange"])
    add_text(s, "希望评审给出的决策", Inches(1.15), Inches(4.9), Inches(2.7), Inches(0.24), size=17, bold=True, color=COLORS["orange"])
    add_bullets(s, [
        "是否进入内部软测/活动化验证",
        "是否允许使用真实 FF 资产与十周年主题",
        "上线形态：H5 / WebGL / 客户端内嵌",
    ], Inches(1.13), Inches(5.28), Inches(4.8), Inches(0.75), size=11.5, gap=0.26)
    if assets.get("roadmap"):
        s.shapes.add_picture(str(assets["roadmap"]), Inches(7.25), Inches(4.45), width=Inches(4.95), height=Inches(1.78))
    add_memory(s, "下一阶段不是继续堆系统，而是证明：好懂、好玩、好复盘、好分享。")


def add_notes(slide, summary):
    notes = slide.notes_slide.notes_text_frame
    notes.clear()
    notes.text = summary


def build():
    assets = ensure_assets()
    prs = Presentation()
    prs.slide_width = W
    prs.slide_height = H
    slides = [
        (slide_cover, "封面：Demo 名称、副标题、一句话卖点。"),
        (slide_background, "背景与机会：目标用户、品类机会、为什么做。"),
        (slide_concept, "核心概念：说明这个 Demo 是什么，以及核心判断。"),
        (slide_loop, "核心玩法循环：玩家 30 秒、3 分钟、30 分钟体验循环。"),
        (slide_innovations, "关键创新点：战报驱动成长、实时 BR 可信复盘、高光分享卡。"),
        (slide_first_session, "玩家体验路径：新手第一次进入 Demo 的完整行为路径。"),
        (slide_system, "系统结构：核心系统模块图与 owner 收敛方向。"),
        (slide_metrics, "验证指标：Demo 阶段需要验证的关键指标。"),
        (slide_risk, "风险与应对：设计、研发、运营、产品化风险。"),
        (slide_plan, "下一步计划：里程碑、资源和评审决策。"),
    ]
    for fn, note in slides:
        before = len(prs.slides)
        fn(prs, assets)
        slide = prs.slides[before]
        add_notes(slide, note)
    prs.save(OUT)
    write_readme()
    validate()


def write_readme():
    summary = """# game_demo_pitch.pptx 说明

## 1. PPT 文件路径

- `F:\\IdleDemo\\IdleDemo\\game_demo_pitch.pptx`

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

- 图片素材位于 `F:\\IdleDemo\\IdleDemo\\Docs\\pitch_assets\\`。
- 如需替换封面、核心循环、BR 战场、Demo 能力、分享卡或路线图视觉，可以用同名 PNG 覆盖：
  - `cover.png`
  - `loop.png`
  - `br_future.png`
  - `demo_current.png`
  - `share.png`
  - `roadmap.png`
- PPT 内关键文字均为可编辑文本，可直接在 PowerPoint 中修改。
- 如需批量调整版式或重生成 PPT，可修改 `F:\\IdleDemo\\IdleDemo\\Tools\\build_game_demo_pitch.py` 后重新运行：

```powershell
& 'C:\\Users\\jay.li\\.cache\\codex-runtimes\\codex-primary-runtime\\dependencies\\python\\python.exe' `
  'F:\\IdleDemo\\IdleDemo\\Tools\\build_game_demo_pitch.py'
```

## 4. 注意

- 生成图只作为未来项目样子和氛围辅助，正式汇报前可替换为真实 UI 截图或正式美术。
- 当前 PPT 不包含真实 Free Fire Logo，避免误用品牌资产；如品牌方确认后可替换封面与主题包视觉。
"""
    README.write_text(summary, encoding="utf-8")


def validate():
    if not OUT.exists():
        raise RuntimeError("PPTX was not created.")
    prs = Presentation(str(OUT))
    if len(prs.slides) != 10:
        raise RuntimeError(f"Expected 10 slides, found {len(prs.slides)}")
    with zipfile.ZipFile(OUT, "r") as zf:
        slide_xml = [n for n in zf.namelist() if n.startswith("ppt/slides/slide") and n.endswith(".xml")]
        media = [n for n in zf.namelist() if n.startswith("ppt/media/")]
        if len(slide_xml) != 10:
            raise RuntimeError(f"PPTX package has {len(slide_xml)} slide xml files.")
        if len(media) < 4:
            raise RuntimeError("Expected embedded image media.")
    print(f"created={OUT}")
    print(f"slides={len(prs.slides)}")
    print(f"assets={ASSET_DIR}")
    print(f"readme={README}")


if __name__ == "__main__":
    build()

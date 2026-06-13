# -*- coding: utf-8 -*-
from __future__ import annotations

import math
import random
from pathlib import Path

from PIL import Image, ImageDraw, ImageFilter, ImageFont


ROOT = Path(__file__).resolve().parent
OUT_DIR = ROOT / "share_cards_v3"
W, H = 720, 960
CONTACT_GAP = 34


def find_font(names: list[str], size: int) -> ImageFont.FreeTypeFont:
    for name in names:
        path = Path(name)
        if path.exists():
            return ImageFont.truetype(str(path), size)
    return ImageFont.load_default()


FONT_REG_PATHS = [
    "C:/Windows/Fonts/NotoSansSC-Regular.otf",
    "C:/Windows/Fonts/NotoSansCJKsc-Regular.otf",
    "C:/Windows/Fonts/msyh.ttc",
    "C:/Windows/Fonts/simhei.ttf",
]
FONT_BOLD_PATHS = [
    "C:/Windows/Fonts/NotoSansSC-Bold.otf",
    "C:/Windows/Fonts/NotoSansCJKsc-Bold.otf",
    "C:/Windows/Fonts/msyhbd.ttc",
    "C:/Windows/Fonts/simhei.ttf",
]


def font(size: int, bold: bool = False) -> ImageFont.FreeTypeFont:
    return find_font(FONT_BOLD_PATHS if bold else FONT_REG_PATHS, size)


FONTS = {
    "sheet_title": font(46, True),
    "sheet_body": font(22, False),
    "card_caption": font(22, True),
    "eyebrow": font(20, True),
    "hashtag": font(18, True),
    "title": font(56, True),
    "title_small": font(48, True),
    "subtitle": font(23, True),
    "body": font(24, True),
    "body_small": font(21, True),
    "stat": font(50, True),
    "stat_small": font(40, True),
    "label": font(18, True),
    "micro": font(16, True),
    "huge": font(92, True),
}


def rgba(hex_color: str, alpha: int = 255) -> tuple[int, int, int, int]:
    h = hex_color.lstrip("#")
    return (int(h[0:2], 16), int(h[2:4], 16), int(h[4:6], 16), alpha)


def lerp(a: int, b: int, t: float) -> int:
    return int(a + (b - a) * t)


def color_lerp(c1, c2, t: float):
    return tuple(lerp(c1[i], c2[i], t) for i in range(4))


def gradient(size: tuple[int, int], top, bottom, diagonal: bool = False) -> Image.Image:
    w, h = size
    img = Image.new("RGBA", size)
    px = img.load()
    for y in range(h):
        for x in range(w):
            t = (y / max(1, h - 1))
            if diagonal:
                t = (x / max(1, w - 1) * 0.38) + (y / max(1, h - 1) * 0.62)
            px[x, y] = color_lerp(top, bottom, min(1, max(0, t)))
    return img


def add_noise(img: Image.Image, amount: int = 18, seed: int = 1) -> None:
    rnd = random.Random(seed)
    layer = Image.new("RGBA", img.size, (0, 0, 0, 0))
    p = layer.load()
    for y in range(0, img.height, 2):
        for x in range(0, img.width, 2):
            v = rnd.randint(0, amount)
            p[x, y] = (255, 255, 255, v)
    img.alpha_composite(layer)


def rect_layer(size=(W, H)) -> tuple[Image.Image, ImageDraw.ImageDraw]:
    layer = Image.new("RGBA", size, (0, 0, 0, 0))
    return layer, ImageDraw.Draw(layer)


def draw_round(img: Image.Image, box, fill, outline=None, width: int = 1, radius: int = 18, blur: int = 0):
    layer, d = rect_layer(img.size)
    d.rounded_rectangle(box, radius=radius, fill=fill, outline=outline, width=width)
    if blur:
        layer = layer.filter(ImageFilter.GaussianBlur(blur))
    img.alpha_composite(layer)


def draw_line(img: Image.Image, xy, fill, width=2):
    d = ImageDraw.Draw(img)
    d.line(xy, fill=fill, width=width)


def text_bbox(text: str, fnt: ImageFont.ImageFont) -> tuple[int, int]:
    box = ImageDraw.Draw(Image.new("RGBA", (1, 1))).textbbox((0, 0), text, font=fnt)
    return box[2] - box[0], box[3] - box[1]


def wrap_text(text: str, fnt: ImageFont.ImageFont, max_width: int, max_lines: int = 4) -> list[str]:
    chunks: list[str] = []
    for raw in text.split("\n"):
        if not raw:
            chunks.append("")
            continue
        current = ""
        for ch in raw:
            test = current + ch
            if text_bbox(test, fnt)[0] <= max_width or not current:
                current = test
            else:
                chunks.append(current)
                current = ch
        if current:
            chunks.append(current)
    if len(chunks) > max_lines:
        chunks = chunks[:max_lines]
        while chunks[-1] and text_bbox(chunks[-1] + "...", fnt)[0] > max_width:
            chunks[-1] = chunks[-1][:-1]
        chunks[-1] += "..."
    cleaned: list[str] = []
    for line in chunks:
        if cleaned and line in "。，、；：！？":
            cleaned[-1] += line
        else:
            cleaned.append(line)
    chunks = cleaned
    return chunks


def draw_text(
    img: Image.Image,
    xy,
    text: str,
    fnt: ImageFont.ImageFont,
    fill=(255, 255, 255, 255),
    shadow=True,
    anchor=None,
):
    d = ImageDraw.Draw(img)
    x, y = xy
    if shadow:
        for dx, dy, alpha in [(0, 3, 150), (0, 1, 210)]:
            d.text((x + dx, y + dy), text, font=fnt, fill=(0, 0, 0, alpha), anchor=anchor)
    d.text((x, y), text, font=fnt, fill=fill, anchor=anchor)


def draw_wrapped_text(img: Image.Image, box, text: str, fnt, fill, line_gap=8, max_lines=3, shadow=True):
    x1, y1, x2, _ = box
    lines = wrap_text(text, fnt, x2 - x1, max_lines=max_lines)
    y = y1
    for line in lines:
        draw_text(img, (x1, y), line, fnt, fill=fill, shadow=shadow)
        y += text_bbox(line or "A", fnt)[1] + line_gap
    return y


def draw_soft_wash(img: Image.Image, box, color, edge="right", blur=22):
    x1, y1, x2, y2 = map(int, box)
    layer = Image.new("RGBA", img.size, (0, 0, 0, 0))
    w, h = x2 - x1, y2 - y1
    patch = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    px = patch.load()
    for y in range(h):
        for x in range(w):
            tx = x / max(1, w - 1)
            ty = y / max(1, h - 1)
            if edge == "right":
                a = int(color[3] * (1 - tx) * (0.84 + 0.16 * math.sin(ty * math.pi)))
            elif edge == "left":
                a = int(color[3] * tx * (0.84 + 0.16 * math.sin(ty * math.pi)))
            else:
                a = int(color[3] * (1 - abs(tx - 0.5) * 1.5) * (1 - abs(ty - 0.5) * 0.55))
            px[x, y] = (color[0], color[1], color[2], max(0, min(255, a)))
    layer.alpha_composite(patch.filter(ImageFilter.GaussianBlur(blur)), (x1, y1))
    img.alpha_composite(layer)


def draw_readability_plate(img: Image.Image, box, accent, mode="dark", compact=False):
    x1, y1, x2, y2 = box
    base_alpha = 118 if mode == "dark" else 145
    line_alpha = 150 if compact else 115
    draw_round(img, box, (2, 8, 13, base_alpha), outline=(*accent[:3], line_alpha), width=1, radius=14)
    draw_soft_wash(img, (x1 + 4, y1 + 4, x2 - 4, y2 - 4), (*accent[:3], 38), edge="right", blur=16)


def draw_header(img, style):
    accent = style["accent"]
    tag = style["tag"]
    d = ImageDraw.Draw(img)
    tw, _ = text_bbox(tag, FONTS["eyebrow"])
    draw_round(img, (44, 42, 78 + tw, 82), (0, 0, 0, 132), outline=accent, width=1, radius=9)
    draw_text(img, (60, 51), tag, FONTS["eyebrow"], fill=accent, shadow=False)
    draw_text(img, (W - 48, 52), "#RoadToBooyah", FONTS["hashtag"], fill=(235, 244, 255, 220), anchor="ra")
    draw_line(img, [(44, 98), (220, 98)], fill=accent, width=3)
    draw_line(img, [(244, 98), (W - 48, 98)], fill=(*accent[:3], 90), width=1)


def draw_title_area(img, style, title, subtitle, y=124, width=445, large=True):
    accent = style["accent"]
    width = max(width, 500)
    title_lines = title.split("\n")
    title_font = FONTS["title"] if large else FONTS["title_small"]
    title_line_h = 70 if large else 60
    plate_h = 112 + len(title_lines) * title_line_h + 62
    draw_soft_wash(img, (34, y - 18, width + 82, y + plate_h), (0, 0, 0, 185), edge="right", blur=18)
    draw_round(img, (46, y, width + 54, y + plate_h - 22), (3, 9, 15, 94), outline=(*accent[:3], 86), width=1, radius=18)
    draw_text(img, (68, y + 22), "Design Direction", FONTS["body_small"], fill=accent)
    title_y = y + 62
    for i, line in enumerate(title_lines):
        draw_text(img, (68, title_y + i * title_line_h), line, title_font, fill=(255, 255, 255, 255))
    sub_y = title_y + len(title_lines) * title_line_h + 10
    draw_wrapped_text(img, (70, sub_y, width + 24, sub_y + 70), subtitle, FONTS["body_small"], (250, 252, 255, 235), max_lines=2)


def draw_stat_slot(img, box, value, label, accent, scale=1.0):
    x1, y1, x2, y2 = box
    draw_readability_plate(img, box, accent, compact=True)
    stat_font = FONTS["stat"] if scale >= 0.95 else FONTS["stat_small"]
    draw_text(img, (x1 + 18, y1 + 12), value, stat_font, fill=accent)
    draw_text(img, (x1 + 20, y2 - 30), label, FONTS["label"], fill=(235, 242, 250, 225))


def draw_stat_grid(img, stats, accent, y=724):
    gap = 14
    slot_w = (W - 88 - gap * 2) // 3
    x = 44
    for value, label in stats:
        draw_stat_slot(img, (x, y, x + slot_w, y + 92), value, label, accent, scale=0.9 if len(value) > 4 else 1)
        x += slot_w + gap


def draw_footer(img, text, accent):
    y = 842
    draw_soft_wash(img, (34, y - 10, W - 34, y + 78), (0, 0, 0, 170), edge="center", blur=16)
    draw_round(img, (44, y, W - 44, y + 70), (5, 9, 13, 92), outline=(*accent[:3], 72), width=1, radius=14)
    draw_wrapped_text(img, (66, y + 18, W - 66, y + 58), text, FONTS["body"], (255, 255, 255, 235), line_gap=4, max_lines=2)


def draw_card_frame(img, style):
    accent = style["accent"]
    d = ImageDraw.Draw(img)
    d.rectangle((22, 22, W - 22, H - 22), outline=(*accent[:3], 230), width=2)
    d.rectangle((42, 42, W - 42, H - 42), outline=(*accent[:3], 85), width=1)
    for x, y, sx, sy in [(22, 22, 1, 1), (W - 22, 22, -1, 1), (22, H - 22, 1, -1), (W - 22, H - 22, -1, -1)]:
        d.line([(x, y), (x + sx * 70, y)], fill=accent, width=4)
        d.line([(x, y), (x, y + sy * 70)], fill=accent, width=4)


def base_card(style, seed=1) -> Image.Image:
    img = gradient((W, H), style["bg_top"], style["bg_bottom"], diagonal=True)
    add_noise(img, 18, seed)
    d = ImageDraw.Draw(img)
    accent = style["accent"]
    # Background must carry theme, but text zones get a darker local wash later.
    for i in range(8):
        y = 150 + i * 86
        d.line([(20, y), (W - 20, y - 110)], fill=(*accent[:3], 28), width=1)
    for i in range(18):
        x = 40 + i * 38
        a = 18 if i % 3 else 34
        d.line([(x, 105), (x + 120, 40)], fill=(*accent[:3], a), width=1)
    draw_soft_wash(img, (0, 0, W, 260), (0, 0, 0, 130), edge="right", blur=10)
    draw_soft_wash(img, (0, 660, W, H), (0, 0, 0, 165), edge="center", blur=16)
    return img


def champion():
    style = styles["champion"]
    img = base_card(style, 11)
    d = ImageDraw.Draw(img)
    a = style["accent"]
    # Trophy burst is behind the readable hero title.
    cx, cy = W - 178, 245
    for i in range(18):
        ang = i * math.pi / 9
        d.line([(cx, cy), (cx + math.cos(ang) * 210, cy + math.sin(ang) * 150)], fill=(*a[:3], 56), width=2)
    d.polygon([(cx, 128), (cx + 72, 230), (cx + 24, 348), (cx - 24, 348), (cx - 72, 230)], outline=a, fill=(*a[:3], 48))
    draw_header(img, style)
    draw_title_area(img, style, "冠军俱乐部\n封面", "把胜利、MVP 和排名集中到一张强仪式感海报。", width=452)
    draw_text(img, (70, 430), "BOOYAH", FONTS["huge"], fill=(255, 213, 83, 255))
    draw_text(img, (430, 418), "#1", font(150, True), fill=(255, 213, 83, 255))
    draw_readability_plate(img, (62, 528, 444, 588), a, compact=True)
    draw_text(img, (82, 546), "Ryan 决赛圈关键击倒", FONTS["body"], fill=(255, 255, 255, 245))
    draw_stat_grid(img, [("1/16", "最终排名"), ("8", "本场击倒"), ("+420", "粉丝增长")], a)
    draw_footer(img, "局部底板只服务关键文字，不再把整张卡做成数据面板。", a)
    draw_card_frame(img, style)
    return img


def comeback():
    style = styles["comeback"]
    img = base_card(style, 22)
    d = ImageDraw.Draw(img)
    a = style["accent"]
    for x in [150, 390, 620]:
        d.polygon([(x, 120), (x + 86, 120), (x - 22, 650), (x - 108, 650)], fill=(*a[:3], 62))
    draw_header(img, style)
    draw_title_area(img, style, "逆风翻盘\n战报", "用斜切动势和时间线突出从劣势到反超的故事。", width=458)
    timeline = [("早期", "落点保守，资源不足"), ("中期", "Mina 指挥换线绕圈"), ("后期", "Luca 高点架枪反超")]
    y = 438
    for i, (t, desc) in enumerate(timeline):
        yy = y + i * 82
        draw_readability_plate(img, (70, yy - 14, W - 74, yy + 50), a, compact=True)
        draw_text(img, (92, yy), t, FONTS["body"], fill=a)
        draw_text(img, (190, yy), desc, FONTS["body"], fill=(255, 255, 255, 238))
        d.line([(88, yy + 56), (W - 94, yy + 56)], fill=(*a[:3], 110), width=2)
    draw_stat_grid(img, [("早期", "抗压"), ("中期", "调整"), ("后期", "翻盘")], a)
    draw_footer(img, "每段说明都有轻量承托，保证粉色高对比背景上仍可读。", a)
    draw_card_frame(img, style)
    return img


def endgame():
    style = styles["endgame"]
    img = base_card(style, 33)
    d = ImageDraw.Draw(img)
    a = style["accent"]
    draw_header(img, style)
    draw_title_area(img, style, "稳圈边\n守住排名", "用圈层和地图小面板表达最后一圈的正确决策。", width=418)
    cx, cy = 492, 470
    for r in [162, 122, 82, 42]:
        d.ellipse((cx - r, cy - r, cx + r, cy + r), outline=(*a[:3], 128), width=2)
    d.ellipse((cx - 20, cy - 20, cx + 20, cy + 20), fill=styles["champion"]["accent"])
    draw_readability_plate(img, (64, 468, 370, 596), a)
    draw_text(img, (86, 490), "Decision", FONTS["body"], fill=(255, 255, 255, 245))
    draw_wrapped_text(img, (86, 536, 342, 582), "放弃空投，卡南侧山脊，保留4人完整编制。", FONTS["body_small"], (255, 255, 255, 238), max_lines=2)
    draw_stat_grid(img, [("42s", "下一圈"), ("4/4", "队员存活"), ("#3", "当前排名")], a)
    draw_footer(img, "地图视觉保留，文本只在复杂区域上使用半透明底。", a)
    draw_card_frame(img, style)
    return img


def club():
    style = styles["club"]
    img = base_card(style, 44)
    d = ImageDraw.Draw(img)
    a = style["accent"]
    for i in range(5):
        d.rectangle((34 + i * 128, 122, 90 + i * 128, 760), outline=(*a[:3], 42), width=1)
    draw_header(img, style)
    draw_title_area(img, style, "经营仪表盘\n名片", "展示俱乐部资产、评级、粉丝和成长档案。", width=470)
    center = (180, 565)
    for r in [140, 100, 64]:
        d.ellipse((center[0] - r, center[1] - r, center[0] + r, center[1] + r), outline=(*a[:3], 98), width=2)
    draw_text(img, (center[0], center[1] - 36), "A", font(128, True), fill=a, anchor="ma")
    draw_readability_plate(img, (360, 436, 646, 604), a)
    for i, line in enumerate(["选手 12 / 队伍 2", "声望 620 / 粉丝 18.4k", "最强选手 Ryan"]):
        draw_text(img, (386, 462 + i * 46), line, FONTS["body_small"], fill=(245, 252, 255, 238))
    draw_stat_grid(img, [("A", "评级"), ("12", "选手"), ("18.4k", "粉丝")], a)
    draw_footer(img, "资料信息集中在右侧小面板，主视觉区域保持干净。", a)
    draw_card_frame(img, style)
    return img


def lineup():
    style = styles["lineup"]
    img = base_card(style, 55)
    d = ImageDraw.Draw(img)
    a = style["accent"]
    draw_header(img, style)
    draw_title_area(img, style, "主力阵容\n发布", "四个槽位是主体，不再只是一行名单。", width=428)
    names = [("Ryan", "突击 / 枪法82"), ("Luca", "狙击 / 稳定76"), ("Mina", "指挥 / 沟通84"), ("Diego", "支援 / 默契72")]
    x0 = 70
    for i, (name, role) in enumerate(names):
        x = x0 + i * 145
        draw_round(img, (x, 402, x + 116, 650), (2, 12, 11, 86), outline=(*a[:3], 135), width=1, radius=16)
        d.ellipse((x + 28, 440, x + 88, 500), fill=(0, 0, 0, 210), outline=a, width=2)
        d.polygon([(x + 16, 638), (x + 100, 638), (x + 88, 512), (x + 28, 512)], fill=(0, 0, 0, 196), outline=(*a[:3], 120))
        draw_readability_plate(img, (x - 8, 660, x + 124, 724), a, compact=True)
        draw_text(img, (x + 8, 670), name, FONTS["body_small"], fill=a)
        draw_text(img, (x + 8, 698), role, FONTS["micro"], fill=(255, 255, 255, 224))
    draw_stat_grid(img, [("4/4", "满编"), ("64", "默契"), ("A", "阵容")], a, y=756)
    draw_footer(img, "姓名和定位用独立小承托，避免压在人物剪影上。", a)
    draw_card_frame(img, style)
    return img


def ace():
    style = styles["ace"]
    img = base_card(style, 66)
    d = ImageDraw.Draw(img)
    a = style["accent"]
    draw_header(img, style)
    draw_title_area(img, style, "王牌选手\n聚光灯", "主视觉是人，数据只服务于角色价值。", width=430)
    # Keep silhouette away from title zone.
    d.polygon([(110, 444), (350, 444), (392, 612), (392, 720), (92, 720), (92, 612)], fill=(24, 14, 43, 225), outline=(*a[:3], 180))
    d.ellipse((170, 352, 306, 488), fill=(16, 9, 28, 230), outline=(*a[:3], 160), width=2)
    draw_readability_plate(img, (388, 500, 646, 632), a)
    draw_text(img, (414, 524), "Ryan", font(72, True), fill=a)
    draw_text(img, (418, 590), "Elite Assault", FONTS["body_small"], fill=(255, 255, 255, 232))
    draw_stat_grid(img, [("86", "综合评分"), ("82", "突击"), ("91%", "体能")], a, y=738)
    draw_footer(img, "角色名和职业放在右侧局部底板，人物轮廓不压文字。", a)
    draw_card_frame(img, style)
    return img


def trophy():
    style = styles["trophy"]
    img = base_card(style, 77)
    d = ImageDraw.Draw(img)
    a = style["accent"]
    for shelf_y in [314, 514, 702]:
        d.line([(58, shelf_y), (W - 58, shelf_y)], fill=(*a[:3], 96), width=3)
        for x in [120, 360, 596]:
            d.ellipse((x - 44, shelf_y - 102, x + 44, shelf_y - 16), outline=(*a[:3], 96), width=2)
            d.rectangle((x - 22, shelf_y - 18, x + 22, shelf_y + 18), fill=(*a[:3], 46), outline=(*a[:3], 120))
    draw_header(img, style)
    draw_title_area(img, style, "奖杯荣誉\n陈列卡", "突出收集与历史，比普通战报更正式。", width=410)
    draw_stat_grid(img, [("3", "冠军奖杯"), ("#1", "历史最佳"), ("18", "赛季")], a, y=558)
    draw_readability_plate(img, (70, 412, 638, 490), a)
    draw_wrapped_text(img, (94, 435, 610, 472), "本季新增2座奖杯，俱乐部荣誉墙已解锁金色陈列。", FONTS["body"], (255, 255, 255, 240), max_lines=2)
    draw_footer(img, "荣誉数字可以更大，但每个数字都有自己的阅读边界。", a)
    draw_card_frame(img, style)
    return img


def season():
    style = styles["season"]
    img = base_card(style, 88)
    d = ImageDraw.Draw(img)
    a = style["accent"]
    draw_header(img, style)
    draw_title_area(img, style, "赛季经营\n总结", "把成长、粉丝、声望压缩成阶段成绩单。", width=430)
    chart_box = (88, 390, 630, 642)
    draw_readability_plate(img, chart_box, a)
    pts = [(112, 594), (220, 520), (330, 548), (440, 470), (568, 512)]
    d.line(pts, fill=a, width=4)
    for p in pts:
        d.ellipse((p[0] - 10, p[1] - 10, p[0] + 10, p[1] + 10), fill=a)
    for y in [430, 500, 570]:
        d.line([(110, y), (604, y)], fill=(255, 255, 255, 38), width=1)
    draw_text(img, (112, 652), "粉丝 +18.4k   声望 +620   最佳 #3", FONTS["body_small"], fill=(255, 255, 255, 230))
    draw_stat_grid(img, [("S1", "赛季"), ("12", "比赛"), ("A", "评级")], a, y=738)
    draw_footer(img, "图表区域使用低透明底板，避免绿色线条和背景混在一起。", a)
    draw_card_frame(img, style)
    return img


def recruit():
    style = styles["recruit"]
    img = base_card(style, 99)
    d = ImageDraw.Draw(img)
    a = style["accent"]
    for i in range(9):
        d.line([(30 + i * 70, 150), (-120 + i * 70, 780)], fill=(*a[:3], 38), width=3)
    draw_header(img, style)
    draw_title_area(img, style, "明星签约\n庆祝卡", "像抽到好东西的结果页，强调惊喜和稀有度。", width=432)
    draw_text(img, (84, 520), "SIGNED", FONTS["huge"], fill=a)
    draw_readability_plate(img, (74, 610, 594, 690), a)
    draw_text(img, (98, 630), "Nova / Star Commander", FONTS["body"], fill=(255, 255, 255, 245))
    draw_text(img, (98, 662), "试训第4次签下明星指挥，补齐中期短板。", FONTS["body_small"], fill=(255, 255, 255, 230))
    draw_stat_grid(img, [("Star", "品质"), ("520", "成本"), ("4", "次数")], a, y=740)
    draw_footer(img, "高亮词裸露展示，说明文字用小底板保护可读性。", a)
    draw_card_frame(img, style)
    return img


styles = {
    "champion": {
        "tag": "BOOYAH CHAMPION",
        "accent": rgba("#ffd45a"),
        "bg_top": rgba("#112025"),
        "bg_bottom": rgba("#3b2b0b"),
    },
    "comeback": {
        "tag": "COMEBACK RUN",
        "accent": rgba("#ff68cd"),
        "bg_top": rgba("#1e1328"),
        "bg_bottom": rgba("#4b2342"),
    },
    "endgame": {
        "tag": "FINAL CIRCLE",
        "accent": rgba("#91a8ff"),
        "bg_top": rgba("#111a2b"),
        "bg_bottom": rgba("#1d2843"),
    },
    "club": {
        "tag": "CLUB ID",
        "accent": rgba("#42dbff"),
        "bg_top": rgba("#0d2431"),
        "bg_bottom": rgba("#11323f"),
    },
    "lineup": {
        "tag": "LINEUP DROP",
        "accent": rgba("#58ffad"),
        "bg_top": rgba("#0b2520"),
        "bg_bottom": rgba("#113a2b"),
    },
    "ace": {
        "tag": "ACE PLAYER",
        "accent": rgba("#be8bff"),
        "bg_top": rgba("#18152a"),
        "bg_bottom": rgba("#3b244b"),
    },
    "trophy": {
        "tag": "TROPHY WALL",
        "accent": rgba("#ffd45a"),
        "bg_top": rgba("#18160f"),
        "bg_bottom": rgba("#352306"),
    },
    "season": {
        "tag": "SEASON RECAP",
        "accent": rgba("#80f6a3"),
        "bg_top": rgba("#10231d"),
        "bg_bottom": rgba("#163a31"),
    },
    "recruit": {
        "tag": "LUCKY RECRUIT",
        "accent": rgba("#ff86df"),
        "bg_top": rgba("#1a1430"),
        "bg_bottom": rgba("#43263f"),
    },
}


CARDS = [
    ("01 冠军战报卡", champion),
    ("02 翻盘战报卡", comeback),
    ("03 决赛圈高光卡", endgame),
    ("04 俱乐部名片", club),
    ("05 阵容发布卡", lineup),
    ("06 MVP / 最强选手卡", ace),
    ("07 荣誉墙 / 奖杯卡", trophy),
    ("08 赛季总结卡", season),
    ("09 招募欧皇卡", recruit),
]


def make_contact_sheet(cards: list[tuple[str, Image.Image]]) -> Image.Image:
    margin_x, margin_y = 46, 40
    cell_w, cell_h = W // 2, H // 2
    sheet_w = margin_x * 2 + 3 * cell_w + 2 * CONTACT_GAP
    sheet_h = 242 + 3 * (cell_h + 70) + 2 * CONTACT_GAP
    sheet = gradient((sheet_w, sheet_h), rgba("#07131a"), rgba("#0b0e13"), diagonal=True)
    add_noise(sheet, 8, 123)
    d = ImageDraw.Draw(sheet)
    draw_text(sheet, (margin_x, 36), "分享卡 UI 设计稿 v3 / 选择性承托版", FONTS["sheet_title"], fill=(255, 255, 255, 255), shadow=False)
    draw_text(sheet, (margin_x, 94), "调整重点：不是完全取消底板，而是只在标题、关键数据、长说明和复杂背景上使用小面积半透明承托。", FONTS["sheet_body"], fill=(210, 222, 234, 235), shadow=False)
    legend = [
        ("选择性底板", "只保护可读区域"),
        ("字号重排", "标题/数据/说明分层"),
        ("背景适配", "亮区压暗，复杂区加罩"),
    ]
    lx = margin_x
    for i, (k, v) in enumerate(legend):
        x = lx + i * 210
        draw_round(sheet, (x, 128, x + 178, 202), (8, 25, 36, 190), outline=(116, 209, 255, 180), radius=0)
        draw_text(sheet, (x + 18, 142), k, FONTS["body_small"], fill=(255, 213, 83, 255), shadow=False)
        draw_text(sheet, (x + 18, 172), v, FONTS["micro"], fill=(232, 242, 250, 230), shadow=False)

    start_y = 222
    for idx, (caption, img) in enumerate(cards):
        col = idx % 3
        row = idx // 3
        x = margin_x + col * (cell_w + CONTACT_GAP)
        y = start_y + row * (cell_h + 70 + CONTACT_GAP)
        draw_text(sheet, (x, y), caption, FONTS["card_caption"], fill=(255, 255, 255, 255), shadow=False)
        thumb = img.resize((cell_w, cell_h), Image.Resampling.LANCZOS)
        sheet.alpha_composite(thumb, (x, y + 34))
        d.rectangle((x, y + 34, x + cell_w, y + 34 + cell_h), outline=(112, 209, 255, 210), width=1)
    return sheet


def main():
    OUT_DIR.mkdir(parents=True, exist_ok=True)
    rendered = []
    for idx, (caption, fn) in enumerate(CARDS, 1):
        img = fn()
        rendered.append((caption, img))
        safe = caption.split(" ", 1)[0]
        names = [
            "champion",
            "comeback",
            "endgame",
            "club",
            "lineup",
            "ace",
            "trophy",
            "season",
            "recruit",
        ]
        img.save(OUT_DIR / f"{safe}_{names[idx - 1]}_card_v3.png")
    sheet = make_contact_sheet(rendered)
    sheet.save(OUT_DIR / "00_share_card_contact_sheet_v3.png")
    print(str(OUT_DIR / "00_share_card_contact_sheet_v3.png"))


if __name__ == "__main__":
    main()

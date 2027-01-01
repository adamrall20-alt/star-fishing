#!/usr/bin/env python3
"""
Generate M4 Soft Cloudy UI sprites & icons for Star Fishing!
Matches VISUAL_STYLE_GUIDE.md palette:
  Cloud Cream:     #FFF9E6
  Mint Pill:       #52D1B8
  Berry Pink:      #FF6EB4
  Starbit Gold:    #FFD447
  Lavender Mist:   #B892FF
  Storybook Brown: #4A352E
  Deep Indigo:     #2C3266
  Electric Cyan:   #4CE6FF
"""

import math
import os
from PIL import Image, ImageDraw, ImageFilter

OUT_DIR = os.path.abspath(
    os.path.join(os.path.dirname(__file__), "..", "..", "Assets", "_Project", "Art", "UI")
)

INK = (74, 53, 46, 255)          # #4A352E
CREAM = (255, 249, 230, 255)     # #FFF9E6
CREAM_HI = (255, 253, 245, 255)
CREAM_SH = (242, 230, 204, 255)
MINT = (82, 209, 184, 255)       # #52D1B8
MINT_HI = (140, 235, 215, 255)
PINK = (255, 110, 180, 255)      # #FF6EB4
PINK_HI = (255, 165, 210, 255)
GOLD = (255, 212, 71, 255)       # #FFD447
GOLD_HI = (255, 236, 155, 255)
LAVENDER = (184, 146, 255, 255)  # #B892FF
LAV_HI = (218, 196, 255, 255)
INDIGO = (44, 50, 102, 255)      # #2C3266
VIOLET = (123, 74, 226, 255)     # #7B4AE2
CYAN = (76, 230, 255, 255)       # #4CE6FF
PEACH = (255, 191, 211, 255)     # #FFBFD3
WHITE = (255, 255, 255, 255)
COCOA = (125, 86, 66, 255)       # #7D5642


def save_aa(img: Image.Image, filename: str, scale: int = 2) -> None:
    os.makedirs(OUT_DIR, exist_ok=True)
    w, h = img.size
    out = img.resize((w // scale, h // scale), Image.Resampling.LANCZOS)
    path = os.path.join(OUT_DIR, filename)
    out.save(path, "PNG")
    print(f"Generated {path} ({out.size[0]}x{out.size[1]})")


def draw_four_pt_star(draw: ImageDraw.ImageDraw, cx: float, cy: float, r: float, fill, outline=None, width: int = 0):
    pts = []
    inner = r * 0.34
    for i in range(8):
        ang = i * math.pi / 4.0 - math.pi / 2.0
        rad = r if i % 2 == 0 else inner
        pts.append((cx + math.cos(ang) * rad, cy + math.sin(ang) * rad))
    draw.polygon(pts, fill=fill)
    if outline and width > 0:
        draw.line(pts + [pts[0]], fill=outline, width=width, joint="curve")


def draw_five_pt_star(draw: ImageDraw.ImageDraw, cx: float, cy: float, r: float, fill, outline=None, width: int = 0):
    pts = []
    inner = r * 0.44
    for i in range(10):
        ang = i * math.pi / 5.0 - math.pi / 2.0
        rad = r if i % 2 == 0 else inner
        pts.append((cx + math.cos(ang) * rad, cy + math.sin(ang) * rad))
    draw.polygon(pts, fill=fill)
    if outline and width > 0:
        draw.line(pts + [pts[0]], fill=outline, width=width, joint="curve")


def make_rounded_panel(w: int, h: int, radius: int, fill, hi_fill, outline, outline_w: int, filename: str):
    s = 2
    img = Image.new("RGBA", (w * s, h * s), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    pad = outline_w * s + 6
    box = [pad, pad, w * s - pad, h * s - pad]
    # Soft drop shadow
    sh_box = [box[0], box[1] + 8, box[2], box[3] + 8]
    d.rounded_rectangle(sh_box, radius=radius * s, fill=(44, 50, 102, 48))
    # Main body
    d.rounded_rectangle(box, radius=radius * s, fill=fill, outline=outline, width=outline_w * s)
    # Subtle top inner highlight
    hi_box = [box[0] + outline_w * s + 6, box[1] + outline_w * s + 4, box[2] - outline_w * s - 6, box[1] + int((h * s) * 0.28)]
    if hi_box[3] > hi_box[1] + 10:
        d.rounded_rectangle(hi_box, radius=max(8, radius * s - 12), fill=(hi_fill[0], hi_fill[1], hi_fill[2], 95))
    save_aa(img, filename, s)


def make_pill(fill, hi_fill, filename: str):
    make_rounded_panel(256, 96, 44, fill, hi_fill, INK, 4, filename)


def make_cloud_wipe_puff():
    s = 2
    w, h = 512 * s, 320 * s
    img = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    puffs = [
        (170, 190, 95), (260, 145, 115), (360, 185, 95),
        (115, 220, 72), (410, 218, 72), (256, 220, 105),
    ]
    for cx, cy, r in puffs:
        d.ellipse([cx * s - r * s, cy * s - r * s, cx * s + r * s, cy * s + r * s], fill=WHITE)
    save_aa(img, "ui_cloud_wipe_puff.png", s)


def make_logo():
    s = 2
    w, h = 1024 * s, 384 * s
    img = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)

    # Outer dreamy cloud-ribbon backing
    d.rounded_rectangle([90, 110, w - 90, h - 75], radius=140, fill=(44, 50, 102, 165), outline=PINK, width=10)
    d.rounded_rectangle([115, 130, w - 115, h - 95], radius=120, fill=CREAM, outline=INK, width=12)
    # Inner gold accent trim
    d.rounded_rectangle([142, 156, w - 142, h - 122], radius=98, fill=CREAM_HI, outline=GOLD, width=6)

    # Decorative crescent & stars
    draw_four_pt_star(d, 235, 155, 58, GOLD, INK, 6)
    draw_four_pt_star(d, w - 235, 155, 52, PINK, INK, 6)
    draw_four_pt_star(d, 310, h - 115, 34, CYAN, INK, 4)
    draw_four_pt_star(d, w - 310, h - 115, 34, LAVENDER, INK, 4)

    # Stylized chunky star emblem at top center
    d.ellipse([w // 2 - 74, 34, w // 2 + 74, 182], fill=INDIGO, outline=GOLD, width=8)
    draw_five_pt_star(d, w // 2, 108, 52, GOLD, INK, 6)

    save_aa(img, "ui_logo_star_fishing.png", s)


def make_icon_base():
    s = 2
    img = Image.new("RGBA", (128 * s, 128 * s), (0, 0, 0, 0))
    return img, ImageDraw.Draw(img), s


def make_icons():
    # 1. Starbits
    img, d, s = make_icon_base()
    d.ellipse([26, 26, 230, 230], fill=GOLD, outline=INK, width=10)
    d.ellipse([44, 44, 212, 212], fill=GOLD_HI, outline=GOLD, width=6)
    draw_four_pt_star(d, 128, 128, 56, WHITE, INK, 6)
    save_aa(img, "ui_icon_starbits.png", s)

    # 2. Bag (Satchel)
    img, d, s = make_icon_base()
    d.arc([72, 28, 184, 120], 180, 360, fill=INK, width=14)
    d.rounded_rectangle([40, 74, 216, 214], radius=34, fill=COCOA, outline=INK, width=10)
    d.rounded_rectangle([40, 74, 216, 146], radius=28, fill=(168, 114, 82, 255), outline=INK, width=10)
    d.rounded_rectangle([108, 126, 148, 166], radius=12, fill=GOLD, outline=INK, width=7)
    save_aa(img, "ui_icon_bag.png", s)

    # 3. Atlas (Open Starry Book)
    img, d, s = make_icon_base()
    d.rounded_rectangle([32, 54, 128, 206], radius=18, fill=CREAM, outline=INK, width=9)
    d.rounded_rectangle([128, 54, 224, 206], radius=18, fill=CREAM_SH, outline=INK, width=9)
    d.line([128, 58, 128, 202], fill=INK, width=8)
    draw_four_pt_star(d, 80, 126, 28, LAVENDER, INK, 4)
    d.line([150, 96, 202, 96], fill=INK, width=7)
    d.line([150, 126, 202, 126], fill=INK, width=7)
    d.line([150, 156, 192, 156], fill=INK, width=7)
    save_aa(img, "ui_icon_atlas.png", s)

    # 4. Quests (Scroll with Pink Seal)
    img, d, s = make_icon_base()
    d.rounded_rectangle([46, 38, 210, 218], radius=22, fill=CREAM, outline=INK, width=9)
    d.line([76, 86, 180, 86], fill=INK, width=8)
    d.line([76, 120, 180, 120], fill=INK, width=8)
    d.line([76, 154, 140, 154], fill=INK, width=8)
    d.ellipse([142, 144, 194, 196], fill=PINK, outline=INK, width=6)
    save_aa(img, "ui_icon_quests.png", s)

    # 5. Map (Folded Island Map)
    img, d, s = make_icon_base()
    d.polygon([(34, 58), (96, 42), (96, 198), (34, 214)], fill=CREAM, outline=INK, width=8)
    d.polygon([(96, 42), (160, 62), (160, 218), (96, 198)], fill=CREAM_SH, outline=INK, width=8)
    d.polygon([(160, 62), (222, 46), (222, 202), (160, 218)], fill=CREAM, outline=INK, width=8)
    draw_four_pt_star(d, 128, 126, 28, MINT, INK, 4)
    save_aa(img, "ui_icon_map.png", s)

    # 6. Pause
    img, d, s = make_icon_base()
    d.rounded_rectangle([62, 52, 108, 204], radius=18, fill=CREAM, outline=INK, width=9)
    d.rounded_rectangle([148, 52, 194, 204], radius=18, fill=CREAM, outline=INK, width=9)
    save_aa(img, "ui_icon_pause.png", s)

    # 7. Settings (Gear)
    img, d, s = make_icon_base()
    cx, cy = 128, 128
    for i in range(8):
        ang = i * math.pi / 4.0
        tx = cx + math.cos(ang) * 70
        ty = cy + math.sin(ang) * 70
        d.ellipse([tx - 20, ty - 20, tx + 20, ty + 20], fill=CREAM, outline=INK, width=7)
    d.ellipse([64, 64, 192, 192], fill=CREAM, outline=INK, width=9)
    d.ellipse([98, 98, 158, 158], fill=LAVENDER, outline=INK, width=7)
    save_aa(img, "ui_icon_settings.png", s)

    # 8. Favorite Star
    img, d, s = make_icon_base()
    draw_five_pt_star(d, 128, 128, 86, PINK, INK, 9)
    draw_five_pt_star(d, 128, 128, 50, GOLD_HI)
    save_aa(img, "ui_icon_star_fav.png", s)


def make_weather_icons():
    # 1. Cotton-Candy Twilight
    img, d, s = make_icon_base()
    d.ellipse([108, 36, 206, 134], fill=GOLD, outline=INK, width=7)
    d.ellipse([136, 26, 224, 114], fill=(0, 0, 0, 0))
    for cx, cy, r in [(74, 152, 42), (124, 132, 52), (176, 154, 40), (124, 166, 44)]:
        d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=PEACH, outline=INK, width=7)
    d.ellipse([70, 120, 180, 188], fill=PEACH)
    save_aa(img, "ui_weather_twilight.png", s)

    # 2. Neon Aurora
    img, d, s = make_icon_base()
    d.arc([24, 52, 232, 180], 190, 350, fill=CYAN, width=26)
    d.arc([34, 86, 222, 208], 190, 350, fill=PINK, width=22)
    draw_four_pt_star(d, 72, 68, 22, WHITE, INK, 3)
    draw_four_pt_star(d, 186, 86, 20, GOLD, INK, 3)
    save_aa(img, "ui_weather_aurora.png", s)

    # 3. Magenta Meteor Shower
    img, d, s = make_icon_base()
    d.line([42, 198, 162, 78], fill=PINK, width=26)
    d.line([54, 186, 162, 78], fill=GOLD, width=12)
    draw_five_pt_star(d, 174, 72, 48, GOLD, INK, 7)
    save_aa(img, "ui_weather_meteor.png", s)

    # 4. Velvet Eclipse
    img, d, s = make_icon_base()
    d.ellipse([48, 48, 208, 208], fill=PINK)
    d.ellipse([60, 60, 196, 196], fill=INDIGO, outline=INK, width=7)
    d.arc([22, 98, 234, 158], 350, 190, fill=GOLD, width=12)
    save_aa(img, "ui_weather_eclipse.png", s)


def main():
    make_rounded_panel(512, 512, 48, CREAM, CREAM_HI, INK, 5, "ui_panel_cloud_large.png")
    make_rounded_panel(384, 384, 40, CREAM, CREAM_HI, INK, 5, "ui_panel_cloud_card.png")
    make_rounded_panel(512, 256, 44, CREAM, CREAM_HI, INK, 5, "ui_bubble_dialogue.png")
    make_pill(GOLD, GOLD_HI, "ui_pill_gold.png")
    make_pill(MINT, MINT_HI, "ui_pill_mint.png")
    make_pill(PINK, PINK_HI, "ui_pill_pink.png")
    make_pill(LAVENDER, LAV_HI, "ui_pill_lavender.png")
    make_cloud_wipe_puff()
    make_logo()
    make_icons()
    make_weather_icons()


if __name__ == "__main__":
    main()

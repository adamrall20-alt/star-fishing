#!/usr/bin/env python3
"""
Clean edge-flood cutout, tight-crop, and LANCZOS resize for generated cosmic & cloudy UI art.
Performs 4-connected BFS flood-fill from all 4 edges so only exterior background becomes transparent.
"""

import os
from collections import deque
from PIL import Image

BRAIN_DIR = "/Users/adam/.gemini/antigravity/brain/9b7187aa-cc97-4c76-95d5-c02f9726293b"
OUT_DIR = os.path.abspath(
    os.path.join(os.path.dirname(__file__), "..", "..", "Assets", "_Project", "Art", "UI")
)

ASSETS = [
    ("star_fishing_title_logo_1798762779255.jpg", "ui_logo_star_fishing.png", (1024, 384), 48),
    ("cozy_cream_cloud_ui_frame_1798762777689.jpg", "ui_panel_cloud_large.png", (512, 512), 45),
    ("cozy_cream_cloud_card_frame_1798762781710.jpg", "ui_panel_cloud_card.png", (384, 384), 45),
    ("speech_bubble_ui_1798762783040.jpg", "ui_bubble_dialogue.png", (512, 256), 45),
    ("cozy_twilight_cloud_cluster_1798762777569.jpg", "ui_cloud_wipe_puff.png", (512, 320), 48),
    ("starbit_gold_pill_button_1798762795694.jpg", "ui_pill_gold.png", (512, 192), 45),
    ("mint_teal_pill_button_1798762791968.jpg", "ui_pill_mint.png", (512, 192), 45),
    ("berry_pink_pill_button_1798762790104.jpg", "ui_pill_pink.png", (512, 192), 45),
    ("pastel_lavender_pill_button_1798762787472.jpg", "ui_pill_lavender.png", (512, 192), 45),
    ("starbit_pouch_icon_1798762798059.jpg", "ui_icon_starbits.png", (128, 128), 45),
    ("cozy_adventurer_satchel_icon_1798762797763.jpg", "ui_icon_bag.png", (128, 128), 45),
    ("request_parchment_icon_1798762799821.jpg", "ui_icon_quests.png", (128, 128), 45),
    ("chibi_lavender_brass_gear_icon_1798762803322.jpg", "ui_icon_settings.png", (128, 128), 45),
    ("chibi_favorite_star_icon_1798762805111.jpg", "ui_icon_star_fav.png", (128, 128), 45),
]


def color_dist(c1, c2):
    return abs(c1[0] - c2[0]) + abs(c1[1] - c2[1]) + abs(c1[2] - c2[2])


def flood_cutout(img: Image.Image, threshold: int) -> Image.Image:
    rgba = img.convert("RGBA")
    w, h = rgba.size
    px = rgba.load()

    # Average 4 corners for background color
    corners = [px[0, 0][:3], px[w - 1, 0][:3], px[0, h - 1][:3], px[w - 1, h - 1][:3]]
    bg = (
        sum(c[0] for c in corners) // 4,
        sum(c[1] for c in corners) // 4,
        sum(c[2] for c in corners) // 4,
    )

    visited = bytearray(w * h)
    q = deque()

    for x in range(w):
        q.append((x, 0))
        q.append((x, h - 1))
    for y in range(1, h - 1):
        q.append((0, y))
        q.append((w - 1, y))

    while q:
        x, y = q.popleft()
        idx = y * w + x
        if visited[idx]:
            continue
        visited[idx] = 1
        r, g, b, a = px[x, y]
        if color_dist((r, g, b), bg) <= threshold:
            px[x, y] = (r, g, b, 0)
            if x > 0:
                q.append((x - 1, y))
            if x + 1 < w:
                q.append((x + 1, y))
            if y > 0:
                q.append((x, y - 1))
            if y + 1 < h:
                q.append((x, y + 1))

    return rgba


def fit_and_save(rgba: Image.Image, out_name: str, target_size: tuple):
    bbox = rgba.getbbox()
    if bbox:
        rgba = rgba.crop(bbox)

    tw, th = target_size
    pad = max(4, int(min(tw, th) * 0.03))
    avail_w = tw - pad * 2
    avail_h = th - pad * 2

    scale = min(avail_w / rgba.width, avail_h / rgba.height)
    nw = max(1, int(round(rgba.width * scale)))
    nh = max(1, int(round(rgba.height * scale)))
    resized = rgba.resize((nw, nh), Image.Resampling.LANCZOS)

    canvas = Image.new("RGBA", (tw, th), (0, 0, 0, 0))
    ox = (tw - nw) // 2
    oy = (th - nh) // 2
    canvas.paste(resized, (ox, oy), resized)

    os.makedirs(OUT_DIR, exist_ok=True)
    out_path = os.path.join(OUT_DIR, out_name)
    canvas.save(out_path, "PNG")
    print(f"Saved {out_path} ({tw}x{th})")


def main():
    for src_name, out_name, size, thresh in ASSETS:
        src_path = os.path.join(BRAIN_DIR, src_name)
        if not os.path.exists(src_path):
            print(f"SKIP missing: {src_path}")
            continue
        img = Image.open(src_path)
        cut = flood_cutout(img, thresh)
        fit_and_save(cut, out_name, size)


if __name__ == "__main__":
    main()

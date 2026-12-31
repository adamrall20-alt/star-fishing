#!/usr/bin/env python3
"""
generate_cozy_textures.py
Generates cohesive, 512x512 seamless storybook-painterly PBR textures
(Albedo + soft tangent-space Normal maps) for Star Fishing!

Aesthetic: Animal Crossing / Cozy Chibi Diorama
- Soft, warm painterly value variation (zero harsh digital pixel noise)
- Unified gentle #4A352E warm-brown crevice tint
- 100% seamlessly tileable across U and V
- Deterministic output (fixed seed)
"""

import os
import math
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

SIZE = 1024
OUT_DIR = os.path.normpath(
    os.path.join(os.path.dirname(__file__), "..", "..", "Assets", "_Project", "Art", "Textures")
)

# Unified warm-brown storybook ink / crevice tint (#4A352E)
CREVICE_BROWN = np.array([74.0, 53.0, 46.0], dtype=np.float32) / 255.0


def hex_rgb(h: str) -> np.ndarray:
    h = h.lstrip("#")
    return np.array([int(h[0:2], 16), int(h[2:4], 16), int(h[4:6], 16)], dtype=np.float32) / 255.0


def smoothstep(edge0, edge1, x):
    if edge0 > edge1:
        return 1.0 - smoothstep(edge1, edge0, x)
    t = np.clip((x - edge0) / max(edge1 - edge0, 1e-6), 0.0, 1.0)
    return t * t * (3.0 - 2.0 * t)


def lerp(a, b, t):
    return a + (b - a) * t


def periodic_gaussian_blur(arr: np.ndarray, sigma: float) -> np.ndarray:
    """Fast, exact periodic Gaussian blur using 2D FFT (100% seamless)."""
    if sigma <= 0.0:
        return arr.copy()
    h, w = arr.shape[:2]
    fy = np.fft.fftfreq(h)
    fx = np.fft.fftfreq(w)
    FX, FY = np.meshgrid(fx, fy)
    kernel = np.exp(-2.0 * (np.pi ** 2) * (sigma ** 2) * (FX ** 2 + FY ** 2)).astype(np.float32)
    if arr.ndim == 2:
        return np.fft.ifft2(np.fft.fft2(arr) * kernel).real.astype(np.float32)
    out = np.empty_like(arr, dtype=np.float32)
    for c in range(arr.shape[2]):
        out[..., c] = np.fft.ifft2(np.fft.fft2(arr[..., c]) * kernel).real.astype(np.float32)
    return out


def tileable_value_noise(size: int, grid_x: int, grid_y: int, rng: np.random.Generator) -> np.ndarray:
    """Smooth bicubic/cosine-interpolated periodic value noise."""
    grid = rng.random((grid_y, grid_x)).astype(np.float32)
    y = np.linspace(0, grid_y, size, endpoint=False, dtype=np.float32)
    x = np.linspace(0, grid_x, size, endpoint=False, dtype=np.float32)
    X, Y = np.meshgrid(x, y)

    x0 = np.floor(X).astype(np.int32) % grid_x
    y0 = np.floor(Y).astype(np.int32) % grid_y
    x1 = (x0 + 1) % grid_x
    y1 = (y0 + 1) % grid_y

    tx = X - np.floor(X)
    ty = Y - np.floor(Y)
    # Quintic smoothstep for zero grid artifacts
    sx = tx * tx * tx * (tx * (tx * 6.0 - 15.0) + 10.0)
    sy = ty * ty * ty * (ty * (ty * 6.0 - 15.0) + 10.0)

    c00 = grid[y0, x0]
    c10 = grid[y0, x1]
    c01 = grid[y1, x0]
    c11 = grid[y1, x1]

    nx0 = c00 + (c10 - c00) * sx
    nx1 = c01 + (c11 - c01) * sx
    return (nx0 + (nx1 - nx0) * sy).astype(np.float32)


def tileable_fbm(
    size: int,
    base_freq_x: int,
    base_freq_y: int,
    octaves: int,
    persistence: float,
    rng: np.random.Generator,
) -> np.ndarray:
    """Seamless multi-octave fractal Brownian motion in [0, 1]."""
    acc = np.zeros((size, size), dtype=np.float32)
    amp = 1.0
    norm = 0.0
    fx, fy = base_freq_x, base_freq_y
    for _ in range(octaves):
        acc += tileable_value_noise(size, fx, fy, rng) * amp
        norm += amp
        amp *= persistence
        fx = min(fx * 2, size // 2)
        fy = min(fy * 2, size // 2)
    return (acc / norm).astype(np.float32)


def apply_crevice_tint(rgb: np.ndarray, crevice_mask: np.ndarray, strength: float) -> np.ndarray:
    """Blend unified #4A352E warm-brown crevice tint softly into grooves/valleys."""
    m = np.clip(crevice_mask, 0.0, 1.0)[..., None] * strength
    return rgb * (1.0 - m) + CREVICE_BROWN[None, None, :] * m


def height_to_normal(height: np.ndarray, strength: float = 2.5, pre_blur: float = 1.0) -> np.ndarray:
    """Convert seamless heightfield [0, 1] into soft OpenGL tangent-space normal map [0, 1]."""
    h = periodic_gaussian_blur(height.astype(np.float32), pre_blur) if pre_blur > 0 else height.astype(np.float32)
    # Periodic Sobel filter for smooth, artifact-free gradients
    tl = np.roll(np.roll(h, 1, axis=0), 1, axis=1)
    tc = np.roll(h, 1, axis=0)
    tr = np.roll(np.roll(h, 1, axis=0), -1, axis=1)
    ml = np.roll(h, 1, axis=1)
    mr = np.roll(h, -1, axis=1)
    bl = np.roll(np.roll(h, -1, axis=0), 1, axis=1)
    bc = np.roll(h, -1, axis=0)
    br = np.roll(np.roll(h, -1, axis=0), -1, axis=1)

    dx = ((tr + 2.0 * mr + br) - (tl + 2.0 * ml + bl)) * 0.25 * strength
    dy = ((bl + 2.0 * bc + br) - (tl + 2.0 * tc + tr)) * 0.25 * strength

    nx = -dx
    ny = dy  # OpenGL / Unity tangent-space +Y up
    nz = np.ones_like(h, dtype=np.float32)
    inv_len = 1.0 / np.sqrt(nx * nx + ny * ny + nz * nz + 1e-8)

    normal = np.stack([nx * inv_len, ny * inv_len, nz * inv_len], axis=-1)
    return np.clip(normal * 0.5 + 0.5, 0.0, 1.0)


def save_rgb(arr: np.ndarray, filename: str):
    path = os.path.join(OUT_DIR, filename)
    img = Image.fromarray(np.clip(arr * 255.0 + 0.5, 0, 255).astype(np.uint8), mode="RGB")
    img.save(path, format="PNG", optimize=True)


def stamp_toroidal_ellipses(
    size: int,
    count: int,
    rx_range: tuple,
    ry_range: tuple,
    angle_range: tuple,
    val_range: tuple,
    rng: np.random.Generator,
    base_val: float = 0.5,
    alpha: float = 0.45,
) -> tuple[np.ndarray, np.ndarray]:
    """
    Stamp soft, painterly rotated ellipses seamlessly across a toroidal canvas.
    Returns (color_var_map, height_map) both in [0, 1].
    """
    canvas_c = Image.new("F", (size, size), float(base_val))
    canvas_h = Image.new("F", (size, size), 0.35)
    # Use a 2x tiled temp or wrap offsets across 3x3 neighborhood when near edges
    y_idx, x_idx = np.mgrid[0:size, 0:size].astype(np.float32)
    color_acc = np.full((size, size), base_val, dtype=np.float32)
    height_acc = np.full((size, size), 0.32, dtype=np.float32)

    for i in range(count):
        cx = rng.uniform(0, size)
        cy = rng.uniform(0, size)
        rx = rng.uniform(*rx_range)
        ry = rng.uniform(*ry_range)
        ang = rng.uniform(*angle_range)
        val = rng.uniform(*val_range)
        h_val = 0.45 + 0.50 * (i / max(count - 1, 1))

        # Toroidal delta
        dx = x_idx - cx
        dx -= np.round(dx / size) * size
        dy = y_idx - cy
        dy -= np.round(dy / size) * size

        ca, sa = math.cos(ang), math.sin(ang)
        u = (dx * ca + dy * sa) / rx
        v = (-dx * sa + dy * ca) / ry
        r2 = u * u + v * v

        # Soft painterly dab profile
        mask = np.clip(1.0 - r2, 0.0, 1.0)
        soft_mask = mask * mask * (3.0 - 2.0 * mask)
        w = soft_mask * alpha

        color_acc = color_acc * (1.0 - w) + val * w
        # Pillowy dome height
        dome = np.sqrt(np.clip(1.0 - r2, 0.0, 1.0))
        height_acc = np.maximum(height_acc, height_acc * (1.0 - soft_mask * 0.6) + (h_val * (0.55 + 0.45 * dome)) * (soft_mask * 0.6))

    return np.clip(color_acc, 0.0, 1.0), np.clip(height_acc, 0.0, 1.0)


# =============================================================================
# 1. GRASS MEADOW — soft painterly mossy grass with gentle clover/blade strokes
# =============================================================================
def gen_grass_meadow(rng: np.random.Generator):
    broad = tileable_fbm(SIZE, 4, 4, 4, 0.55, rng)
    med = tileable_fbm(SIZE, 10, 10, 3, 0.50, rng)

    # Cozy warm meadow moss palette
    c_deep = hex_rgb("#658C48")
    c_mid = hex_rgb("#82AC5A")
    c_sun = hex_rgb("#9EC46B")

    t = np.clip(broad * 0.65 + med * 0.35, 0.0, 1.0)
    rgb = lerp(c_deep, c_mid, smoothstep(0.15, 0.60, t)[..., None])
    rgb = lerp(rgb, c_sun, smoothstep(0.55, 0.90, t)[..., None])

    # Gentle painterly grass blade strokes & tiny soft clover dabs
    blade_val, blade_h = stamp_toroidal_ellipses(
        SIZE, count=260, rx_range=(4.5, 9.5), ry_range=(16.0, 30.0),
        angle_range=(-0.55, 0.55), val_range=(0.25, 0.95), rng=rng, base_val=0.5, alpha=0.32
    )
    clover_val, clover_h = stamp_toroidal_ellipses(
        SIZE, count=90, rx_range=(7.0, 13.0), ry_range=(7.0, 12.0),
        angle_range=(0.0, math.pi), val_range=(0.55, 0.98), rng=rng, base_val=0.5, alpha=0.22
    )

    blade_tint = lerp(c_deep * 0.94, c_sun * 1.04, blade_val[..., None])
    rgb = lerp(rgb, blade_tint, 0.42)
    rgb = lerp(rgb, c_sun * 1.06, np.clip((clover_val - 0.52) * 1.4, 0.0, 0.32)[..., None])

    height = np.clip(broad * 0.42 + blade_h * 0.40 + clover_h * 0.18, 0.0, 1.0)
    crevice = smoothstep(0.52, 0.18, height)
    rgb = apply_crevice_tint(rgb, crevice, 0.22)
    rgb = periodic_gaussian_blur(rgb, 0.9)

    normal = height_to_normal(height, strength=2.6, pre_blur=1.6)
    save_rgb(rgb, "tex_grass_meadow_albedo.png")
    save_rgb(normal, "tex_grass_meadow_normal.png")


# =============================================================================
# 2. FOLIAGE LEAVES — soft rounded dappled painterly leaf clusters (high-key tintable)
# =============================================================================
def gen_foliage_leaves(rng: np.random.Generator):
    # High-key warm ivory/cream neutral so pine greens and blossom pinks tint vividly
    base_fbm = tileable_fbm(SIZE, 4, 4, 3, 0.55, rng)

    # Low-frequency plush rounded leaf clusters (2 layered scales)
    big_val, big_h = stamp_toroidal_ellipses(
        SIZE, count=95, rx_range=(28.0, 52.0), ry_range=(22.0, 42.0),
        angle_range=(0.0, math.pi), val_range=(0.78, 0.98), rng=rng, base_val=0.84, alpha=0.55
    )
    med_val, med_h = stamp_toroidal_ellipses(
        SIZE, count=140, rx_range=(16.0, 30.0), ry_range=(13.0, 24.0),
        angle_range=(0.0, math.pi), val_range=(0.82, 1.00), rng=rng, base_val=0.86, alpha=0.45
    )

    val = np.clip(base_fbm * 0.16 + big_val * 0.44 + med_val * 0.40, 0.74, 0.99)
    val = periodic_gaussian_blur(val, 2.2)

    # Slight warm ivory tone so both greens and blossom pinks look storybook-warm
    c_lo = hex_rgb("#DFD5C8")
    c_hi = hex_rgb("#FFFDF7")
    rgb = lerp(c_lo, c_hi, smoothstep(0.74, 0.97, val)[..., None])

    height = np.clip(base_fbm * 0.25 + big_h * 0.45 + med_h * 0.30, 0.0, 1.0)
    height = periodic_gaussian_blur(height, 2.8)

    crevice = smoothstep(0.55, 0.22, height)
    rgb = apply_crevice_tint(rgb, crevice, 0.11)

    normal = height_to_normal(height, strength=3.0, pre_blur=2.2)
    save_rgb(rgb, "tex_foliage_leaves_albedo.png")
    save_rgb(normal, "tex_foliage_leaves_normal.png")


# =============================================================================
# 3. WOOD PLANKS — clean warm painterly wood grain along U (NO fake plank seams!)
# =============================================================================
def gen_wood_planks(rng: np.random.Generator):
    y = np.linspace(0, 1, SIZE, endpoint=False, dtype=np.float32)
    x = np.linspace(0, 1, SIZE, endpoint=False, dtype=np.float32)
    X, Y = np.meshgrid(x, y)

    # Smooth domain warp so grain waves gently along U (X axis)
    warp = tileable_fbm(SIZE, 2, 6, 3, 0.50, rng)
    fine_warp = tileable_fbm(SIZE, 4, 16, 3, 0.50, rng)
    broad_tone = tileable_fbm(SIZE, 2, 4, 3, 0.55, rng)

    # Flowing grain rings along U (varying mostly in V, gently warped)
    phase = Y * 18.0 + warp * 2.4 + fine_warp * 0.55
    rings = 0.5 + 0.5 * np.sin(phase * 2.0 * np.pi)
    rings = smoothstep(0.08, 0.92, rings)

    # Subtle elongated painter's brush streaks along U
    streaks = tileable_fbm(SIZE, 3, 36, 3, 0.52, rng)

    # Add 3 gentle organic wood knots (toroidal)
    knot_mask = np.zeros((SIZE, SIZE), dtype=np.float32)
    for _ in range(3):
        kx = rng.uniform(0.1, 0.9)
        ky = rng.uniform(0.1, 0.9)
        dx = X - kx
        dx -= np.round(dx)
        dy = Y - ky
        dy -= np.round(dy)
        dist = np.sqrt((dx / 0.14) ** 2 + (dy / 0.045) ** 2)
        knot = np.exp(-dist * dist * 2.2) * (0.5 + 0.5 * np.cos(dist * 10.0))
        knot_mask = np.maximum(knot_mask, knot)

    grain = np.clip(rings * 0.45 + streaks * 0.35 + broad_tone * 0.20 - knot_mask * 0.28, 0.0, 1.0)

    c_dark = hex_rgb("#9B6B46")
    c_mid = hex_rgb("#BA875B")
    c_light = hex_rgb("#D2A476")

    rgb = lerp(c_dark, c_mid, smoothstep(0.15, 0.55, grain)[..., None])
    rgb = lerp(rgb, c_light, smoothstep(0.55, 0.90, grain)[..., None])

    crevice = np.clip(smoothstep(0.42, 0.10, grain) + knot_mask * 0.45, 0.0, 1.0)
    rgb = apply_crevice_tint(rgb, crevice, 0.28)
    rgb = periodic_gaussian_blur(rgb, 0.8)

    height = np.clip(grain * 0.78 + broad_tone * 0.22, 0.0, 1.0)
    normal = height_to_normal(height, strength=2.2, pre_blur=1.5)
    save_rgb(rgb, "tex_wood_planks_albedo.png")
    save_rgb(normal, "tex_wood_planks_normal.png")


# =============================================================================
# 4. WOOD BARK — warm storybook rounded vertical bark grain
# =============================================================================
def gen_wood_bark(rng: np.random.Generator):
    y = np.linspace(0, 1, SIZE, endpoint=False, dtype=np.float32)
    x = np.linspace(0, 1, SIZE, endpoint=False, dtype=np.float32)
    X, Y = np.meshgrid(x, y)

    # Vertical ridges along V (varying along X, gently meandering)
    warp = tileable_fbm(SIZE, 4, 3, 3, 0.55, rng)
    ridge_noise = tileable_fbm(SIZE, 14, 4, 3, 0.52, rng)
    broad = tileable_fbm(SIZE, 4, 4, 3, 0.50, rng)

    phase = X * 10.0 + warp * 1.65
    # Rounded pillowy bark ribs using abs(sin) shaped softly
    ribs = np.abs(np.sin(phase * np.pi))
    ribs = np.power(ribs, 0.65)  # plump rounded tops, soft grooves

    height = np.clip(ribs * 0.62 + ridge_noise * 0.28 + broad * 0.10, 0.0, 1.0)
    height = periodic_gaussian_blur(height, 1.6)

    # Medium-bright warm cinnamon-taupe so CocoaWood * tex_wood_bark stays rich warm cocoa
    c_groove = hex_rgb("#937159")
    c_mid = hex_rgb("#B69277")
    c_ridge = hex_rgb("#CFAF95")

    rgb = lerp(c_groove, c_mid, smoothstep(0.18, 0.55, height)[..., None])
    rgb = lerp(rgb, c_ridge, smoothstep(0.55, 0.88, height)[..., None])

    crevice = smoothstep(0.42, 0.12, height)
    rgb = apply_crevice_tint(rgb, crevice, 0.34)
    rgb = periodic_gaussian_blur(rgb, 0.8)

    normal = height_to_normal(height, strength=3.4, pre_blur=1.6)
    save_rgb(rgb, "tex_wood_bark_albedo.png")
    save_rgb(normal, "tex_wood_bark_normal.png")


# =============================================================================
# 5. KNIT WOOL — cozy ribbed cable-knit wool with soft rounded yarn ribs
# =============================================================================
def gen_knit_wool(rng: np.random.Generator):
    y = np.linspace(0, 1, SIZE, endpoint=False, dtype=np.float32)
    x = np.linspace(0, 1, SIZE, endpoint=False, dtype=np.float32)
    X, Y = np.meshgrid(x, y)

    # 16 cozy vertical knit columns, 24 soft stitch rows
    cols = 16.0
    rows = 24.0
    u = X * cols
    v = Y * rows

    col_idx = np.floor(u)
    u_local = u - col_idx  # [0, 1) within each knit rib column

    # Subtle hand-knitted organic wobble
    wobble = (tileable_fbm(SIZE, 4, 4, 3, 0.50, rng) - 0.5) * 0.16
    v_wob = v + wobble * 2.0

    # Classic V-shaped knit stitch (\ /) inside each column
    # Left half slants down-right, right half slants down-left
    chevron = np.abs(u_local - 0.5) * 2.0  # 0 at center, 1 at edges
    stitch_phase = (v_wob + chevron * 0.55) * 2.0 * np.pi
    stitch_bump = 0.5 + 0.5 * np.cos(stitch_phase)

    # Soft rounded vertical rib envelope (deep valley between columns, slight dip in center of V)
    rib_env = np.sin(u_local * np.pi) ** 0.72
    center_groove = 1.0 - 0.18 * np.exp(-((u_local - 0.5) / 0.11) ** 2)

    # Alternate rib depth slightly (1x1 cozy fisherman rib feel)
    alt_rib = np.where((col_idx.astype(np.int32) % 2) == 0, 1.0, 0.86).astype(np.float32)

    # Soft wool fuzziness (low-frequency painterly warmth, zero harsh noise)
    fuzz = tileable_fbm(SIZE, 12, 12, 3, 0.50, rng)

    height = rib_env * center_groove * alt_rib * (0.62 + 0.38 * stitch_bump)
    height = np.clip(height * 0.88 + fuzz * 0.12, 0.0, 1.0)
    height = periodic_gaussian_blur(height, 1.6)

    # High-key warm wool cream so cream, caramel coat, denim, and rope all tint richly
    c_val = hex_rgb("#DDD2C4")
    c_top = hex_rgb("#FAF6EE")
    rgb = lerp(c_val, c_top, smoothstep(0.18, 0.88, height)[..., None])

    crevice = smoothstep(0.42, 0.10, height)
    rgb = apply_crevice_tint(rgb, crevice, 0.24)
    rgb = periodic_gaussian_blur(rgb, 0.7)

    normal = height_to_normal(height, strength=3.6, pre_blur=1.5)
    save_rgb(rgb, "tex_knit_wool_albedo.png")
    save_rgb(normal, "tex_knit_wool_normal.png")


# =============================================================================
# 6. LEATHER (NEW!) — supple matte hand-painted leather for boots & satchel
# =============================================================================
def gen_leather(rng: np.random.Generator):
    # Broad painterly burnishing (warm highlights + supple darker areas)
    broad = tileable_fbm(SIZE, 3, 3, 4, 0.55, rng)
    med = tileable_fbm(SIZE, 8, 8, 3, 0.50, rng)

    # Very soft fine organic leather grain via periodic Voronoi cells
    gx, gy = 38, 38
    pts_x = (np.arange(gx)[None, :] + rng.uniform(0.18, 0.82, (gy, gx))) / gx
    pts_y = (np.arange(gy)[:, None] + rng.uniform(0.18, 0.82, (gy, gx))) / gy

    y = np.linspace(0, 1, SIZE, endpoint=False, dtype=np.float32)
    x = np.linspace(0, 1, SIZE, endpoint=False, dtype=np.float32)
    X, Y = np.meshgrid(x, y)

    # Fast grid-local periodic Voronoi (only check 3x3 neighbor cells)
    cx_idx = np.floor(X * gx).astype(np.int32) % gx
    cy_idx = np.floor(Y * gy).astype(np.int32) % gy
    d1 = np.full((SIZE, SIZE), 1e9, dtype=np.float32)
    d2 = np.full((SIZE, SIZE), 1e9, dtype=np.float32)

    for oy in (-1, 0, 1):
        ny = (cy_idx + oy) % gy
        for ox in (-1, 0, 1):
            nx = (cx_idx + ox) % gx
            px = pts_x[ny, nx]
            py = pts_y[ny, nx]
            dx = X - px
            dx -= np.round(dx)
            dy = Y - py
            dy -= np.round(dy)
            dist = np.sqrt(dx * dx + dy * dy)
            closer = dist < d1
            d2 = np.where(closer, d1, np.minimum(d2, dist))
            d1 = np.where(closer, dist, d1)

    # Subtle supple leather grain (very gentle, matte, hand-painted feel)
    pebble = smoothstep(0.0, 0.008, d2 - d1)
    pebble = periodic_gaussian_blur(pebble, 1.4)

    # Subtle supple leather creases
    crease_fbm = tileable_fbm(SIZE, 4, 6, 3, 0.50, rng)
    crease = 1.0 - smoothstep(0.42, 0.58, np.abs(crease_fbm - 0.5) * 2.0)

    height = np.clip(broad * 0.52 + med * 0.28 + pebble * 0.20 - crease * 0.10, 0.0, 1.0)
    height = periodic_gaussian_blur(height, 1.4)

    # Rich warm saddle-tan hand-painted leather
    c_deep = hex_rgb("#8C5C3D")
    c_mid = hex_rgb("#AE7A53")
    c_burnish = hex_rgb("#C6946B")

    t = np.clip(broad * 0.66 + med * 0.26 + pebble * 0.08, 0.0, 1.0)
    rgb = lerp(c_deep, c_mid, smoothstep(0.15, 0.58, t)[..., None])
    rgb = lerp(rgb, c_burnish, smoothstep(0.58, 0.90, t)[..., None])

    crevice = np.clip(smoothstep(0.50, 0.10, pebble) * 0.16 + crease * 0.35, 0.0, 1.0)
    rgb = apply_crevice_tint(rgb, crevice, 0.24)
    rgb = periodic_gaussian_blur(rgb, 0.9)

    normal = height_to_normal(height, strength=1.6, pre_blur=1.6)
    save_rgb(rgb, "tex_leather_albedo.png")
    save_rgb(normal, "tex_leather_normal.png")


# =============================================================================
# 7. STUCCO PLASTER — soft warm painted cottage stucco (high-key tintable)
# =============================================================================
def gen_stucco_plaster(rng: np.random.Generator):
    broad = tileable_fbm(SIZE, 3, 3, 4, 0.55, rng)
    med = tileable_fbm(SIZE, 8, 8, 3, 0.50, rng)

    # Wide soft painterly plaster trowel strokes
    stroke_val, stroke_h = stamp_toroidal_ellipses(
        SIZE, count=110, rx_range=(28.0, 64.0), ry_range=(16.0, 34.0),
        angle_range=(-0.7, 0.7), val_range=(0.86, 0.99), rng=rng, base_val=0.92, alpha=0.35
    )

    val = np.clip(broad * 0.22 + med * 0.14 + stroke_val * 0.64, 0.82, 0.99)
    val = periodic_gaussian_blur(val, 2.0)

    c_lo = hex_rgb("#EAE0D3")
    c_hi = hex_rgb("#FCF8F0")
    rgb = lerp(c_lo, c_hi, smoothstep(0.82, 0.98, val)[..., None])

    height = np.clip(broad * 0.35 + med * 0.20 + stroke_h * 0.45, 0.0, 1.0)
    height = periodic_gaussian_blur(height, 2.4)

    crevice = smoothstep(0.45, 0.18, height)
    rgb = apply_crevice_tint(rgb, crevice, 0.08)

    normal = height_to_normal(height, strength=1.8, pre_blur=2.0)
    save_rgb(rgb, "tex_stucco_plaster_albedo.png")
    save_rgb(normal, "tex_stucco_plaster_normal.png")


# =============================================================================
# 8. COBBLESTONE — cozy rounded warm taupe-lavender stones + warm-brown mortar
# =============================================================================
def gen_cobblestone(rng: np.random.Generator):
    # Staggered brick-like jittered grid -> evenly sized cozy rounded stones (no harsh slivers)
    gx, gy = 6, 6
    pts_x = np.zeros((gy, gx), dtype=np.float32)
    pts_y = np.zeros((gy, gx), dtype=np.float32)
    for j in range(gy):
        row_shift = 0.5 if (j % 2 == 1) else 0.0
        for i in range(gx):
            pts_x[j, i] = ((i + row_shift + rng.uniform(0.24, 0.76)) / gx) % 1.0
            pts_y[j, i] = ((j + rng.uniform(0.26, 0.74)) / gy) % 1.0

    # Warm taupe-lavender storybook stone palette (much warmer than cold purple-white!)
    stone_palette = [
        hex_rgb("#CBBBA9"),  # warm oatmeal taupe
        hex_rgb("#C2B1B4"),  # dusty warm rose-taupe
        hex_rgb("#D2C3B0"),  # warm cream sandstone
        hex_rgb("#B9AAB4"),  # soft muted heather-taupe
        hex_rgb("#C5B4A2"),  # cozy biscuit stone
    ]
    cell_colors = np.zeros((gy, gx, 3), dtype=np.float32)
    for j in range(gy):
        for i in range(gx):
            base = stone_palette[rng.integers(0, len(stone_palette))]
            jitter = rng.uniform(0.95, 1.05)
            cell_colors[j, i] = np.clip(base * jitter, 0.0, 1.0)

    y = np.linspace(0, 1, SIZE, endpoint=False, dtype=np.float32)
    x = np.linspace(0, 1, SIZE, endpoint=False, dtype=np.float32)
    X, Y = np.meshgrid(x, y)

    # Slight painterly organic wobble on stone edges
    wob_x = (tileable_fbm(SIZE, 6, 6, 3, 0.5, rng) - 0.5) * 0.022
    wob_y = (tileable_fbm(SIZE, 6, 6, 3, 0.5, rng) - 0.5) * 0.022
    Xw = (X + wob_x) % 1.0
    Yw = (Y + wob_y) % 1.0

    d1 = np.full((SIZE, SIZE), 1e9, dtype=np.float32)
    d2 = np.full((SIZE, SIZE), 1e9, dtype=np.float32)
    best_color = np.zeros((SIZE, SIZE, 3), dtype=np.float32)

    for j in range(gy):
        for i in range(gx):
            dx = Xw - pts_x[j, i]
            dx -= np.round(dx)
            dy = Yw - pts_y[j, i]
            dy -= np.round(dy)
            dist = np.sqrt(dx * dx + dy * dy)
            closer = dist < d1
            d2 = np.where(closer, d1, np.minimum(d2, dist))
            d1 = np.where(closer, dist, d1)
            best_color = np.where(closer[..., None], cell_colors[j, i], best_color)

    edge_dist = d2 - d1
    # Soft rounded stone mask & chunky pillow dome height
    stone_mask = smoothstep(0.012, 0.040, edge_dist)
    dome = np.power(smoothstep(0.010, 0.095, edge_dist), 0.55)

    # Gentle painterly surface modulation on stones
    brush = tileable_fbm(SIZE, 8, 8, 3, 0.52, rng)
    stone_rgb = best_color * (0.90 + 0.16 * brush[..., None]) * (0.86 + 0.16 * dome[..., None])

    # Warm-brown mortar (#4A352E blended softly with warm earth #6A5248)
    mortar_rgb = lerp(CREVICE_BROWN, hex_rgb("#6D5549"), (0.4 + 0.4 * brush)[..., None])

    rgb = lerp(mortar_rgb, stone_rgb, stone_mask[..., None])
    # Extra soft crevice warmth right around stone bevels
    bevel_crevice = smoothstep(0.048, 0.010, edge_dist)
    rgb = apply_crevice_tint(rgb, bevel_crevice, 0.25)
    rgb = periodic_gaussian_blur(rgb, 0.9)

    height = np.clip(dome * stone_mask * 0.85 + brush * 0.15 * stone_mask, 0.0, 1.0)
    height = periodic_gaussian_blur(height, 1.8)
    normal = height_to_normal(height, strength=4.2, pre_blur=1.8)

    save_rgb(rgb, "tex_cobblestone_albedo.png")
    save_rgb(normal, "tex_cobblestone_normal.png")


# =============================================================================
# 9. CLIFF SOIL — warm layered earthy cliff soil
# =============================================================================
def gen_cliff_soil(rng: np.random.Generator):
    y = np.linspace(0, 1, SIZE, endpoint=False, dtype=np.float32)
    x = np.linspace(0, 1, SIZE, endpoint=False, dtype=np.float32)
    X, Y = np.meshgrid(x, y)

    # Undulating horizontal earthy strata
    warp = tileable_fbm(SIZE, 3, 3, 3, 0.55, rng)
    strata_phase = Y * 5.0 + warp * 0.95
    strata = 0.5 + 0.5 * np.sin(strata_phase * 2.0 * np.pi)
    strata_detail = 0.5 + 0.5 * np.sin((strata_phase * 2.0 + 0.7) * 2.0 * np.pi)

    broad = tileable_fbm(SIZE, 5, 5, 4, 0.55, rng)
    clods_val, clods_h = stamp_toroidal_ellipses(
        SIZE, count=140, rx_range=(18.0, 44.0), ry_range=(10.0, 22.0),
        angle_range=(-0.25, 0.25), val_range=(0.25, 0.88), rng=rng, base_val=0.5, alpha=0.35
    )

    t = np.clip(strata * 0.42 + strata_detail * 0.16 + broad * 0.24 + clods_val * 0.18, 0.0, 1.0)

    c_deep = hex_rgb("#7D5842")
    c_mid = hex_rgb("#A17658")
    c_warm = hex_rgb("#BE936F")

    rgb = lerp(c_deep, c_mid, smoothstep(0.18, 0.58, t)[..., None])
    rgb = lerp(rgb, c_warm, smoothstep(0.58, 0.90, t)[..., None])

    height = np.clip(strata * 0.38 + broad * 0.26 + clods_h * 0.36, 0.0, 1.0)
    height = periodic_gaussian_blur(height, 1.8)

    crevice = smoothstep(0.45, 0.15, height)
    rgb = apply_crevice_tint(rgb, crevice, 0.32)
    rgb = periodic_gaussian_blur(rgb, 0.8)

    normal = height_to_normal(height, strength=3.2, pre_blur=1.8)
    save_rgb(rgb, "tex_cliff_soil_albedo.png")
    save_rgb(normal, "tex_cliff_soil_normal.png")


def gen_scarf_plaid(rng: np.random.Generator):
    """Warm woven tartan plaid matching the Star-Angler reference sheet."""
    y = np.linspace(0, 1, SIZE, endpoint=False, dtype=np.float32)
    x = np.linspace(0, 1, SIZE, endpoint=False, dtype=np.float32)
    X, Y = np.meshgrid(x, y)

    # 4 repeats per tile
    u = (X * 4.0) % 1.0
    v = (Y * 4.0) % 1.0

    c_red = hex_rgb("#C94A38")
    c_cream = hex_rgb("#F2D2B4")
    c_gold = hex_rgb("#E69F52")
    c_berry = hex_rgb("#6E2420")

    def band(coord, center, width):
        d = np.abs(coord - center)
        d = np.minimum(d, 1.0 - d)
        return smoothstep(width * 0.65, width * 0.35, d)

    cream_u = band(u, 0.50, 0.14)
    cream_v = band(v, 0.50, 0.14)
    gold_u = band(u, 0.22, 0.06) + band(u, 0.78, 0.06)
    gold_v = band(v, 0.22, 0.06) + band(v, 0.78, 0.06)
    berry_u = band(u, 0.00, 0.10)
    berry_v = band(v, 0.00, 0.10)

    rgb = np.broadcast_to(c_red, (SIZE, SIZE, 3)).copy()
    # Subtle woven twill modulation
    twill = 0.5 + 0.5 * np.sin((X + Y) * 180.0 * 2.0 * np.pi)
    rgb = lerp(rgb, c_berry, np.clip((berry_u + berry_v) * 0.45, 0.0, 0.75)[..., None])
    rgb = lerp(rgb, c_gold, np.clip((gold_u + gold_v) * 0.50, 0.0, 0.80)[..., None])
    rgb = lerp(rgb, c_cream, np.clip((cream_u + cream_v) * 0.55, 0.0, 0.85)[..., None])

    weave_h = 0.5 + 0.25 * np.sin(X * 140.0 * 2.0 * np.pi) + 0.25 * np.sin(Y * 140.0 * 2.0 * np.pi)
    rgb = rgb * (0.94 + 0.08 * twill)[..., None]
    rgb = periodic_gaussian_blur(rgb, 0.7)

    normal = height_to_normal(weave_h, strength=1.8, pre_blur=0.8)
    save_rgb(rgb, "tex_scarf_plaid_albedo.png")
    save_rgb(normal, "tex_scarf_plaid_normal.png")


def gen_chibi_eye(rng: np.random.Generator):
    """512x512 anime iris gradient (dark espresso upper iris, honey-amber lower crescent)."""
    eye_size = 512
    y = np.linspace(0, 1, eye_size, endpoint=False, dtype=np.float32)
    x = np.linspace(0, 1, eye_size, endpoint=False, dtype=np.float32)
    X, Y = np.meshgrid(x, y)

    # Note: Y=0 is top in image array, Y=1 is bottom
    c_top = hex_rgb("#331C16")
    c_mid = hex_rgb("#7A3E1E")
    c_amber = hex_rgb("#C97828")
    c_gold = hex_rgb("#F4BA54")

    # Vertical gradient: dark espresso top -> warm chestnut -> glowing honey-amber bottom
    rgb = lerp(c_top, c_mid, smoothstep(0.28, 0.52, Y)[..., None])
    rgb = lerp(rgb, c_amber, smoothstep(0.48, 0.72, Y)[..., None])
    rgb = lerp(rgb, c_gold, smoothstep(0.68, 0.88, Y)[..., None])

    # Subtle dark pupil center
    dx = (X - 0.5) * 1.15
    dy = (Y - 0.45) * 0.95
    dist = np.sqrt(dx * dx + dy * dy)
    pupil = smoothstep(0.22, 0.14, dist)
    rgb = lerp(rgb, c_top, pupil[..., None] * 0.85)

    # Crisp dark ink outer ring
    ring = smoothstep(0.42, 0.48, dist)
    rgb = lerp(rgb, c_top, ring[..., None])

    save_rgb(rgb, "tex_chibi_eye_albedo.png")


def main():
    os.makedirs(OUT_DIR, exist_ok=True)
    rng = np.random.default_rng(20260420)

    generators = [
        ("grass_meadow", gen_grass_meadow),
        ("foliage_leaves", gen_foliage_leaves),
        ("wood_planks", gen_wood_planks),
        ("wood_bark", gen_wood_bark),
        ("knit_wool", gen_knit_wool),
        ("leather", gen_leather),
        ("stucco_plaster", gen_stucco_plaster),
        ("cobblestone", gen_cobblestone),
        ("cliff_soil", gen_cliff_soil),
        ("scarf_plaid", gen_scarf_plaid),
    ]

    print(f"Generating {len(generators) * 2 + 1} cohesive cozy PBR textures in: {OUT_DIR}")
    for name, fn in generators:
        fn(rng)
        print(f"  [OK] tex_{name}_albedo.png & tex_{name}_normal.png")
    gen_chibi_eye(rng)
    print("  [OK] tex_chibi_eye_albedo.png")
    print("All cozy storybook textures generated successfully!")


if __name__ == "__main__":
    main()

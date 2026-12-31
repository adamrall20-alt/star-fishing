"""
build_environment_and_props.py — Unified Cozy Chibi Diorama Environment, Trees, Pier & Props Builder
Runs inside Blender 5.1.0 headless:
  /Applications/Blender.app/Contents/MacOS/Blender --background --python Tools/Blender/build_environment_and_props.py

Rebuilds and exports:
  1. Assets/_Project/Art/Models/Prop_BlossomTree.fbx
  2. Assets/_Project/Art/Models/Prop_PineTree.fbx
  3. Assets/_Project/Art/Models/Env_WoodenPier.fbx
  4. Assets/_Project/Art/Models/Env_StarlightIsland.fbx
  5. Assets/_Project/Art/Models/Prop_WoodBench.fbx
  6. Assets/_Project/Art/Models/Prop_MossyStump.fbx
  7. Assets/_Project/Art/Models/Prop_DaisyCluster.fbx
  8. Assets/_Project/Art/Models/Prop_GrassTuft.fbx
  9. Assets/_Project/Art/Models/Prop_FluffyCloud.fbx

Coordinate convention (verified against M1SceneBuilder.cs & export_fbx axis_forward='-Z', axis_up='Y'):
  Blender (x, y, z) -> Unity (x, z, y)
    - Blender X == Unity X
    - Blender Y == Unity Z
    - Blender Z == Unity Y (up)
"""
import math
import os
import sys
import random
import bpy
import bmesh
from mathutils import Vector, Matrix, Euler

SCRIPT_DIR = os.path.dirname(os.path.abspath(__file__))
if SCRIPT_DIR not in sys.path:
    sys.path.insert(0, SCRIPT_DIR)

from lib_cozy_mesh import (
    clear_scene,
    assign_mat,
    smooth_shade,
    apply_all_modifiers,
    add_bevel,
    add_subsurf,
    join_objects,
    make_uv_sphere,
    make_cylinder,
    make_box,
    make_lathe,
    make_tube_curve,
    make_metaball_cloud,
    u2b,
    export_fbx,
)

PROJECT_ROOT = os.path.abspath(os.path.join(SCRIPT_DIR, "..", ".."))
MODELS_DIR = os.path.join(PROJECT_ROOT, "Assets", "_Project", "Art", "Models")


def _out(filename: str) -> str:
    return os.path.join(MODELS_DIR, filename)


# =============================================================================
# 1. Prop_BlossomTree.fbx
# =============================================================================
def build_blossom_tree():
    clear_scene()
    parts = []

    # Organically curving storybook trunk (Z = -0.08 .. 2.38)
    trunk_pts = [
        (0.00,  0.00, -0.08, 0.44),
        (0.03, -0.02,  0.30, 0.31),
        (0.08, -0.03,  0.85, 0.25),
        (0.04,  0.03,  1.45, 0.22),
        (-0.02, 0.04,  1.95, 0.20),
        (-0.03, 0.02,  2.38, 0.16),
    ]
    parts.append(make_tube_curve("Trunk_Main", trunk_pts, bevel_resolution=8, resolution_u=16, mat_name="Mat_CocoaWood"))

    # 4 gracefully flared root buttresses flowing seamlessly out of trunk base
    root_specs = [
        (0.0,   0.56, -0.06),
        (1.62,  0.52, -0.06),
        (3.15,  0.55, -0.06),
        (4.78,  0.53, -0.06),
    ]
    for idx, (ang, reach, z_end) in enumerate(root_specs):
        ca, sa = math.cos(ang), math.sin(ang)
        r_pts = [
            (ca * 0.02, sa * 0.02,  0.62, 0.22),
            (ca * 0.16, sa * 0.16,  0.28, 0.19),
            (ca * 0.36, sa * 0.36,  0.05, 0.14),
            (ca * reach, sa * reach, z_end, 0.08),
        ]
        parts.append(make_tube_curve(f"Root_{idx}", r_pts, bevel_resolution=6, resolution_u=12, mat_name="Mat_CocoaWood"))

    # 3 short forked upper boughs tucked cleanly inside the blossom canopy
    bough_specs = [
        [(-0.01, 0.03, 1.82, 0.15), (0.30, 0.12, 2.25, 0.115), (0.62, 0.22, 2.66, 0.085)],
        [(-0.02, 0.04, 1.88, 0.145), (-0.34, 0.18, 2.30, 0.11), (-0.60, 0.30, 2.64, 0.08)],
        [(0.01,  0.00, 1.78, 0.14), (0.04, -0.32, 2.20, 0.105), (0.06, -0.58, 2.58, 0.075)],
    ]
    for idx, b_pts in enumerate(bough_specs):
        parts.append(make_tube_curve(f"Bough_{idx}", b_pts, bevel_resolution=6, resolution_u=12, mat_name="Mat_CocoaWood"))

    # Seamlessly fused billowing sakura blossom canopy (ZERO sphere-intersection seams!)
    canopy_balls = [
        # Core volume
        (0.00,  0.00, 2.86, 1.12, 1.06, 0.86),
        # Lower billowing skirt lobes
        (0.86,  0.22, 2.68, 0.80, 0.76, 0.64),
        (-0.84, 0.28, 2.66, 0.78, 0.74, 0.62),
        (0.12, -0.82, 2.62, 0.82, 0.76, 0.62),
        (-0.18, 0.82, 2.70, 0.80, 0.74, 0.64),
        (0.72, -0.58, 2.60, 0.70, 0.66, 0.56),
        (-0.74, -0.54, 2.58, 0.72, 0.68, 0.56),
        (0.62,  0.72, 2.74, 0.68, 0.66, 0.58),
        (-0.62, 0.70, 2.72, 0.66, 0.64, 0.56),
        # Upper crown puffs
        (0.42,  0.18, 3.28, 0.72, 0.68, 0.58),
        (-0.44, 0.14, 3.24, 0.70, 0.66, 0.56),
        (0.02, -0.36, 3.22, 0.68, 0.64, 0.54),
        (0.04,  0.34, 3.30, 0.68, 0.66, 0.56),
        (0.00,  0.02, 3.46, 0.66, 0.64, 0.54),
    ]
    canopy_main = make_metaball_cloud(
        "Blossom_CanopyMain",
        canopy_balls,
        resolution=0.09,
        threshold=0.58,
        smooth_iters=5,
        mat_name="Mat_BlossomPink",
    )
    parts.append(canopy_main)

    # Soft sunlit upper highlight tuft nestled cleanly on top of the main canopy
    highlight_balls = [
        (0.28,  0.18, 3.64, 0.62, 0.56, 0.42),
        (-0.28, 0.14, 3.60, 0.56, 0.52, 0.38),
        (0.04, -0.24, 3.56, 0.52, 0.50, 0.36),
        (0.06,  0.06, 3.76, 0.54, 0.50, 0.38),
    ]
    canopy_hi = make_metaball_cloud(
        "Blossom_CanopyHighlight",
        highlight_balls,
        resolution=0.09,
        threshold=0.58,
        smooth_iters=5,
        mat_name="Mat_BlossomLight",
    )
    parts.append(canopy_hi)

    join_objects(parts, "Prop_BlossomTree", pivot_world=(0, 0, 0))
    export_fbx(_out("Prop_BlossomTree.fbx"))


# =============================================================================
# 2. Prop_PineTree.fbx
# =============================================================================
def _make_scalloped_pine_tier(name, z_bot, z_top, r_skirt, r_top, num_lobes,
                              phase, lobe_amp, dip_amp, mat_name, is_apex=False):
    """
    Build a plush, softly sculpted scalloped evergreen bough tier (Animal Crossing /
    storybook style like reference 6ca84ec2 — zero sharp blocky cone facets!).
    """
    segs = 64
    # Vertical normalized profile t from 0 (bottom inner tuck) -> 1 (top)
    # 0.00..0.18: smooth rounded underside curling outward to skirt rim
    # 0.18..1.00: plump convex-bell curve rising to top tuck or soft apex
    rings_t = [0.00, 0.06, 0.13, 0.20, 0.28, 0.38, 0.50, 0.62, 0.74, 0.85, 0.94, 1.00]
    h = z_top - z_bot

    bm = bmesh.new()
    rings = []

    for ri, t in enumerate(rings_t):
        ring = []
        if t < 0.20:
            # Smooth rounded underside tucking from trunk radius out to skirt rim
            u = t / 0.20  # 0..1
            # Smooth quarter-ellipse underside
            r_base = r_skirt * (0.28 + 0.72 * math.sin(u * math.pi * 0.5))
            z_base = z_bot + h * (0.06 - 0.06 * math.cos(u * math.pi * 0.5))
            scallop_weight = u * u
        else:
            u = (t - 0.20) / 0.80  # 0..1 from skirt rim to top
            if is_apex:
                # Plump rounded pine tip (no needle-sharp spike)
                r_base = r_skirt * math.pow(max(0.0, 1.0 - math.pow(u, 1.18)), 0.82)
                if t >= 0.999:
                    r_base = 0.035
                z_base = z_bot + h * (0.06 + 0.94 * u)
            else:
                # Gently convex plump bough tier tapering into upper tier
                curve = math.pow(1.0 - u, 0.86)
                r_base = r_top + (r_skirt - r_top) * curve
                z_base = z_bot + h * (0.06 + 0.94 * u)
            # Scallop amplitude strongest near the overhanging skirt, tapering smoothly upward
            scallop_weight = math.pow(1.0 - u, 1.35)

        for i in range(segs):
            ang = 2.0 * math.pi * i / segs
            # Soft rounded harmonic scallop lobes (cosine^2-like fullness)
            wave = math.cos(num_lobes * ang + phase)
            # Slight secondary organic asymmetry so it feels handcrafted
            asym = 0.035 * math.sin(2.0 * ang + phase * 0.7) + 0.02 * math.cos(3.0 * ang - phase)
            r = r_base * (1.0 + asym + lobe_amp * scallop_weight * (0.55 * wave + 0.45 * (wave * abs(wave))))
            z = z_base - dip_amp * scallop_weight * (0.5 + 0.5 * wave)
            v = bm.verts.new((r * math.cos(ang), r * math.sin(ang), z))
            ring.append(v)
        rings.append(ring)

    # Connect rings
    for j in range(len(rings) - 1):
        r0, r1 = rings[j], rings[j + 1]
        for i in range(segs):
            ni = (i + 1) % segs
            bm.faces.new((r0[i], r0[ni], r1[ni], r1[i]))

    # Cap bottom
    c_bot = bm.verts.new((0.0, 0.0, z_bot + h * 0.05))
    for i in range(segs):
        ni = (i + 1) % segs
        bm.faces.new((c_bot, rings[0][ni], rings[0][i]))

    # Cap top (soft rounded dome tip if apex)
    c_top = bm.verts.new((0.0, 0.0, z_top + (0.04 if is_apex else 0.0)))
    for i in range(segs):
        ni = (i + 1) % segs
        bm.faces.new((c_top, rings[-1][i], rings[-1][ni]))

    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    mesh = bpy.data.meshes.new(name)
    bm.to_mesh(mesh)
    bm.free()

    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)

    # Gentle smoothing pass for ultra-plush normal flow
    mod = obj.modifiers.new(name="Smooth", type="SMOOTH")
    mod.factor = 0.45
    mod.iterations = 2
    apply_all_modifiers(obj)
    smooth_shade(obj)
    assign_mat(obj, mat_name)
    return obj


def build_pine_tree():
    clear_scene()
    parts = []

    # Warm tapered trunk with gentle root flare
    trunk_profile = [
        (0.30, -0.06),
        (0.25,  0.10),
        (0.21,  0.45),
        (0.18,  0.95),
        (0.14,  1.65),
        (0.09,  2.40),
    ]
    parts.append(make_lathe("Pine_Trunk", trunk_profile, segments=24, mat_name="Mat_CocoaWood"))

    # 4 plump scalloped evergreen bough tiers (Mat_DeepLeaf lower 2, Mat_PineMoss upper 2)
    tier_specs = [
        ("Pine_Tier1", 0.56, 1.92, 1.32, 0.42, 10, 0.00, 0.105, 0.11, "Mat_DeepLeaf", False),
        ("Pine_Tier2", 1.38, 2.68, 1.08, 0.34,  9, 0.38, 0.105, 0.10, "Mat_DeepLeaf", False),
        ("Pine_Tier3", 2.16, 3.34, 0.82, 0.25,  8, 0.78, 0.100, 0.085, "Mat_PineMoss", False),
        ("Pine_Tier4", 2.86, 4.02, 0.54, 0.04,  8, 1.15, 0.085, 0.065, "Mat_PineMoss", True),
    ]
    for args in tier_specs:
        parts.append(_make_scalloped_pine_tier(*args))

    join_objects(parts, "Prop_PineTree", pivot_world=(0, 0, 0))
    export_fbx(_out("Prop_PineTree.fbx"))


# =============================================================================
# 3. Env_WoodenPier.fbx
# =============================================================================
def _make_rope_coil(name, cx, cy, z_bot, r_piling, num_turns=4, rope_r=0.025, mat_name="Mat_Rope"):
    """Helical coiled rope wrap hugging a pier piling cleanly."""
    pts = []
    steps_per_turn = 10
    total_steps = num_turns * steps_per_turn
    pitch = rope_r * 1.92
    r_coil = r_piling + rope_r * 0.82
    for i in range(total_steps + 1):
        t = i / steps_per_turn
        ang = t * 2.0 * math.pi
        z = z_bot + t * pitch
        pts.append((cx + r_coil * math.cos(ang), cy + r_coil * math.sin(ang), z, rope_r))
    return make_tube_curve(name, pts, bevel_resolution=4, resolution_u=3, mat_name=mat_name)


def _make_catenary_rope(name, p0, p1, sag=0.22, rope_r=0.026, mat_name="Mat_Rope"):
    """Smooth draped catenary rope between two pilings."""
    v0, v1 = Vector(p0), Vector(p1)
    pts = []
    n = 11
    for i in range(n):
        t = i / (n - 1)
        p = v0.lerp(v1, t)
        # Parabolic catenary approximation
        p.z -= sag * 4.0 * t * (1.0 - t)
        pts.append((p.x, p.y, p.z, rope_r))
    return make_tube_curve(name, pts, bevel_resolution=5, resolution_u=12, mat_name=mat_name)


def build_wooden_pier():
    clear_scene()
    rng = random.Random(42)
    parts = []

    # Exact Unity alignment via u2b(ux, uy_up, uz):
    #   Unity X in [+1.55, +10.85] (East), Unity Z in [-1.98, +1.98], Deck top Y = 0.65
    #   Lantern glow center at Unity (5.80, 3.12, +1.16) (North side of pier)

    # 1. Sturdy beveled under-deck side stringers & center beam (Mat_DarkTimber)
    for idx, uz in enumerate((-1.72, 0.0, 1.72)):
        beam_w = 0.19 if abs(uz) > 0.1 else 0.16
        parts.append(make_box(
            f"Stringer_{idx}",
            size=(9.30, beam_w, 0.22),
            loc=u2b(6.18, 0.45, uz),
            bevel_w=0.018,
            mat_name="Mat_DarkTimber",
        ))

    # Cross-joists tying each piling pair underneath
    piling_uxs = [2.00, 4.10, 6.20, 8.30, 10.45]
    for idx, ux in enumerate(piling_uxs):
        parts.append(make_box(
            f"CrossJoist_{idx}",
            size=(0.18, 3.88, 0.18),
            loc=u2b(ux, 0.34, 0.0),
            bevel_w=0.016,
            mat_name="Mat_DarkTimber",
        ))

    # 2. Individual beveled timber deck planks (Mat_PierPlank)
    #    Running along Unity Z, spaced along Unity X from 1.55 to 10.85, top at Y ~ 0.65
    x_cursor = 1.55
    plank_idx = 0
    while x_cursor < 10.68:
        pw = rng.uniform(0.31, 0.355)
        gap = rng.uniform(0.024, 0.036)
        if x_cursor + pw > 10.85:
            pw = 10.85 - x_cursor
        cux = x_cursor + pw * 0.5
        plen = 3.96 + rng.uniform(-0.04, 0.05)
        cuz = rng.uniform(-0.025, 0.025)
        pth = 0.092 + rng.uniform(-0.004, 0.005)
        cuy = 0.65 - pth * 0.5 + rng.uniform(-0.005, 0.005)
        rx = math.radians(rng.uniform(-0.35, 0.35))
        ry = math.radians(rng.uniform(-0.35, 0.35))
        rz = math.radians(rng.uniform(-0.35, 0.35))
        parts.append(make_box(
            f"Plank_{plank_idx:02d}",
            size=(pw, plen, pth),
            loc=u2b(cux, cuy, cuz),
            rot=(rx, ry, rz),
            bevel_w=0.016,
            mat_name="Mat_PierPlank",
        ))
        x_cursor += pw + gap
        plank_idx += 1

    # 3. Rounded vertical pilings (Mat_CocoaWood) + neat coiled rope wraps (Mat_Rope)
    piling_anchors = {+1: [], -1: []}
    for pi, ux in enumerate(piling_uxs):
        for side in (-1, +1):
            uz = side * 1.98
            bx, by, _ = u2b(ux, 0.0, uz)
            is_tip = (pi == len(piling_uxs) - 1)
            y_top = (1.36 if is_tip else 1.28) + rng.uniform(-0.03, 0.03)
            r_base = 0.175
            r_top = 0.155
            piling_profile = [
                (r_base, -1.45),
                (r_base * 0.97, 0.00),
                (r_top * 1.03, 0.65),
                (r_top, y_top - 0.06),
                (r_top * 0.92, y_top - 0.02),
                (r_top * 0.72, y_top),
            ]
            parts.append(make_lathe(
                f"Piling_{pi}_{side}",
                piling_profile,
                segments=22,
                loc=(bx, by, 0.0),
                mat_name="Mat_CocoaWood",
            ))

            # Coiled rope wrap snugly around upper piling
            coil_y = y_top - 0.28
            parts.append(_make_rope_coil(
                f"RopeCoil_{pi}_{side}",
                bx, by, coil_y, r_piling=r_top,
                num_turns=4 if is_tip else 3,
                rope_r=0.025,
                mat_name="Mat_Rope",
            ))
            piling_anchors[side].append((bx, by, coil_y + 0.06))

    # 4. Smooth catenary draped ropes between consecutive pilings on both sides
    for side in (-1, +1):
        anchors = piling_anchors[side]
        for i in range(len(anchors) - 1):
            parts.append(_make_catenary_rope(
                f"RopeDrape_{side}_{i}",
                anchors[i], anchors[i + 1],
                sag=0.22,
                rope_r=0.026,
                mat_name="Mat_Rope",
            ))

    # 5. Charming Wooden Pier Lantern Post with Curved Brace & Hanging Brass Lantern
    #    Post stands on Unity North edge (X=5.80, Z=+1.92), arm extends inward to Z=+1.16
    #    Hanging lantern glow core centered at EXACT Unity (5.80, 3.12, +1.16)
    lux, luz_post, luz_lantern = 5.80, 1.92, 1.16
    lbx_post, lby_post, _ = u2b(lux, 0.0, luz_post)
    lbx_lant, lby_lant, _ = u2b(lux, 0.0, luz_lantern)

    # Sturdy tapered lantern post anchored into pier edge & stringer
    post_profile = [
        (0.115, 0.35),
        (0.115, 0.72),
        (0.095, 0.78),
        (0.088, 3.74),
        (0.072, 3.80),
    ]
    parts.append(make_lathe("LanternPost_Shaft", post_profile, segments=20, loc=(lbx_post, lby_post, 0.0), mat_name="Mat_CocoaWood"))

    # Decorative wooden base collar sitting flush on deck at Y = 0.65
    parts.append(make_box("LanternPost_Collar", size=(0.28, 0.28, 0.14), loc=u2b(lux, 0.70, luz_post), bevel_w=0.02, mat_name="Mat_DarkTimber"))

    # Brass finial cap on top of post
    finial_profile = [
        (0.095, 3.76),
        (0.105, 3.81),
        (0.065, 3.86),
        (0.052, 3.92),
        (0.015, 3.97),
    ]
    parts.append(make_lathe("LanternPost_Finial", finial_profile, segments=18, loc=(lbx_post, lby_post, 0.0), mat_name="Mat_Brass"))

    # Horizontal cross-arm extending from Z=+2.06 inward to Z=+1.04 at Y=3.68
    parts.append(make_box(
        "LanternPost_Arm",
        size=(0.12, 1.04, 0.11),
        loc=u2b(lux, 3.68, 1.55),
        bevel_w=0.018,
        mat_name="Mat_CocoaWood",
    ))

    # Charming curved wooden diagonal brace supporting the arm
    brace_pts = [
        u2b(lux, 2.92, luz_post - 0.04) + (0.046,),
        u2b(lux, 3.24, luz_post - 0.18) + (0.042,),
        u2b(lux, 3.49, luz_post - 0.42) + (0.040,),
        u2b(lux, 3.65, luz_post - 0.64) + (0.044,),
    ]
    parts.append(make_tube_curve("LanternPost_Brace", brace_pts, bevel_resolution=6, resolution_u=14, mat_name="Mat_CocoaWood"))

    # Brass hanging hook & short chain
    parts.append(make_cylinder("Lantern_HookStem", radius=0.022, depth=0.14, loc=(lbx_lant, lby_lant, 3.57), vertices=14, bevel_w=0.005, mat_name="Mat_Brass"))
    for ci, cy in enumerate((3.50, 3.44)):
        parts.append(make_uv_sphere(f"Lantern_Ring_{ci}", radius=0.036, loc=(lbx_lant, lby_lant, cy), scale=(1.0, 0.55, 1.1), segments=14, rings=10, mat_name="Mat_Brass"))

    # Sculpted cozy hexagonal brass lantern centered at Unity (5.80, 3.12, +1.16)
    roof_profile = [
        (0.21, 3.27),
        (0.22, 3.29),
        (0.17, 3.35),
        (0.10, 3.40),
        (0.05, 3.44),
        (0.02, 3.46),
    ]
    parts.append(make_lathe("Lantern_Roof", roof_profile, segments=6, loc=(lbx_lant, lby_lant, 0.0), mat_name="Mat_Brass"))

    glow_profile = [
        (0.125, 2.97),
        (0.145, 3.04),
        (0.158, 3.13),
        (0.152, 3.22),
        (0.138, 3.28),
    ]
    parts.append(make_lathe("Lantern_GlowCore", glow_profile, segments=6, loc=(lbx_lant, lby_lant, 0.0), mat_name="Mat_LanternGlow"))

    for si in range(6):
        ang = si * (math.pi / 3.0)
        sx = lbx_lant + 0.168 * math.cos(ang)
        sy = lby_lant + 0.168 * math.sin(ang)
        parts.append(make_cylinder(f"Lantern_Strut_{si}", radius=0.014, depth=0.33, loc=(sx, sy, 3.12), vertices=10, mat_name="Mat_Brass"))

    base_profile = [
        (0.018, 2.84),
        (0.055, 2.88),
        (0.135, 2.93),
        (0.185, 2.97),
        (0.175, 2.99),
    ]
    parts.append(make_lathe("Lantern_Base", base_profile, segments=6, loc=(lbx_lant, lby_lant, 0.0), mat_name="Mat_Brass"))

    join_objects(parts, "Env_WoodenPier", pivot_world=(0, 0, 0))
    export_fbx(_out("Env_WoodenPier.fbx"))


# =============================================================================
# 4. Env_StarlightIsland.fbx (5x Bigger Animal Crossing Multi-Tier Island)
# =============================================================================
ISLAND_CENTER_UX = -15.5
ISLAND_CENTER_UZ = 0.0


def _angle_diff(a: float, b: float) -> float:
    d = (a - b + math.pi) % (2.0 * math.pi) - math.pi
    return d


def _smoothstep(edge0: float, edge1: float, x: float) -> float:
    t = max(0.0, min(1.0, (x - edge0) / (edge1 - edge0))) if abs(edge1 - edge0) > 1e-6 else 0.0
    return t * t * (3.0 - 2.0 * t)


def _dist_to_segment_2d(px: float, pz: float, ax: float, az: float, bx: float, bz: float):
    vx, vz = bx - ax, bz - az
    wx, wz = px - ax, pz - az
    len2 = vx * vx + vz * vz
    if len2 < 1e-6:
        return math.hypot(wx, wz), 0.0
    t = max(0.0, min(1.0, (wx * vx + wz * vz) / len2))
    projx = ax + t * vx
    projz = az + t * vz
    return math.hypot(px - projx, pz - projz), t


def _hill_with_ramp(ux: float, uz: float, cx: float, cz: float, r_flat: float, r_outer: float, height: float,
                    rx0: float, rz0: float, rx1: float, rz1: float, ramp_half_w: float) -> float:
    d = math.hypot(ux - cx, uz - cz)
    hill_t = 1.0 - _smoothstep(r_flat, r_outer, d)
    d_seg, seg_t = _dist_to_segment_2d(ux, uz, rx0, rz0, rx1, rz1)
    ramp_mask = 1.0 - _smoothstep(ramp_half_w * 0.55, ramp_half_w, d_seg)
    ramp_h = _smoothstep(0.0, 1.0, seg_t) * height
    return max(hill_t * height, ramp_mask * ramp_h)


def terrain_height_unity(ux: float, uz: float) -> float:
    """Analytical Animal Crossing multi-tier heightfield (mirrored in M1SceneBuilder.cs)."""
    h = 0.58

    # Hill 1: NW Lighthouse Bluff (+1.47 -> Y=2.05) with SE ramp
    h1 = _hill_with_ramp(ux, uz, -22.5, 9.5, 5.2, 7.8, 1.47, -17.8, 4.8, -19.8, 6.8, 1.9)
    # Hill 2: NE Blossom Hill (+1.27 -> Y=1.85) with South ramp
    h2 = _hill_with_ramp(ux, uz, -9.5, 11.8, 4.2, 6.6, 1.27, -9.5, 5.8, -9.5, 8.4, 1.8)
    # Hill 3: West Observatory Ridge (+0.87 -> Y=1.45) with East ramp
    h3 = _hill_with_ramp(ux, uz, -26.5, -3.2, 4.8, 7.4, 0.87, -19.8, -3.2, -22.4, -3.2, 1.9)

    h += max(h1, max(h2, h3))

    # Inland Fishable Starlight Pond at (-14.2, -8.2), rx=4.9, rz=3.9
    pdx = (ux - (-14.2)) / 4.9
    pdz = (uz - (-8.2)) / 3.9
    pd = math.hypot(pdx, pdz)
    if pd < 1.08:
        pond_t = 1.0 - _smoothstep(0.80, 1.08, pd)
        h -= pond_t * 1.23  # drops from 0.58 down to -0.65

    # Gentle meadow undulation away from plaza/pond/hills
    dist_plaza = math.hypot(ux - (-4.8), uz)
    flat_mask = _smoothstep(3.0, 5.5, dist_plaza) * _smoothstep(1.05, 1.35, pd)
    if h1 < 0.05 and h2 < 0.05 and h3 < 0.05:
        h += 0.032 * math.sin(ux * 0.25 + 0.5) * math.cos(uz * 0.22) * flat_mask

    return h


def _island_radius_unity(theta: float) -> tuple:
    """
    Shared Unity-space organic shoreline radius (rx, rz) centered at Unity (-15.5, 0.0).
    East Pier Landing stays cleanly at X ~ +2.15, Z ~ 0.
    """
    wobble = (
        1.0
        + 0.045 * math.cos(2.0 * theta - 0.35)
        + 0.035 * math.sin(3.0 * theta + 0.4)
        + 0.020 * math.cos(5.0 * theta - 0.6)
    )
    nw_bump = 1.0 + 0.10 * math.exp(-(_angle_diff(theta, 2.30) ** 2) / 0.42)
    east_factor = 1.0 - 0.195 * math.exp(-(_angle_diff(theta, 0.0) ** 2) / 0.28)
    rx = 20.5 * wobble * nw_bump * east_factor
    rz = 18.8 * wobble * nw_bump
    return rx, rz


def _build_island_cliff_and_turf():
    """Build 5x bigger polar-grid Animal Crossing terrain + layered cliff skirt."""
    cx, cz = ISLAND_CENTER_UX, ISLAND_CENTER_UZ
    segs = 112
    radial_rings = 28

    # 1. Walkable multi-tier terrain surface (polar grid from r=0.04..1.00)
    bm = bmesh.new()
    rings = []
    for ri in range(radial_rings):
        sc = 0.04 + 0.96 * (ri / (radial_rings - 1))
        ring = []
        for i in range(segs):
            ang = 2.0 * math.pi * i / segs
            rx, rz = _island_radius_unity(ang)
            ux = cx + rx * sc * math.cos(ang)
            uz = cz + rz * sc * math.sin(ang)
            uy = terrain_height_unity(ux, uz)
            if sc > 0.94:
                edge_drop = _smoothstep(0.94, 1.00, sc)
                uy = uy * (1.0 - edge_drop * 0.35) + 0.36 * (edge_drop * 0.35)
            ring.append(bm.verts.new(u2b(ux, uy, uz)))
        rings.append(ring)

    c_mid = bm.verts.new(u2b(cx, terrain_height_unity(cx, cz), cz))
    for i in range(segs):
        ni = (i + 1) % segs
        bm.faces.new((c_mid, rings[0][i], rings[0][ni]))

    for j in range(len(rings) - 1):
        r0, r1 = rings[j], rings[j + 1]
        for i in range(segs):
            ni = (i + 1) % segs
            bm.faces.new((r0[i], r1[i], r1[ni], r0[ni]))

    # 2. Outer cliff skirt descending from shoreline (sc=1.00) down to Y=-1.90 (sc=1.10)
    skirt_specs = [
        (1.015, 0.22),
        (1.035, -0.25),
        (1.065, -0.95),
        (1.100, -1.90),
    ]
    skirt_rings = [rings[-1]]
    for sc, uy in skirt_specs:
        sring = []
        for i in range(segs):
            ang = 2.0 * math.pi * i / segs
            rx, rz = _island_radius_unity(ang)
            ux = cx + rx * sc * math.cos(ang)
            uz = cz + rz * sc * math.sin(ang)
            sring.append(bm.verts.new(u2b(ux, uy, uz)))
        skirt_rings.append(sring)

    for j in range(len(skirt_rings) - 1):
        r0, r1 = skirt_rings[j], skirt_rings[j + 1]
        for i in range(segs):
            ni = (i + 1) % segs
            bm.faces.new((r0[i], r1[i], r1[ni], r0[ni]))

    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    mesh = bpy.data.meshes.new("Island_Terrain")
    bm.to_mesh(mesh)
    bm.free()

    obj = bpy.data.objects.new("Island_Terrain", mesh)
    bpy.context.collection.objects.link(obj)
    smooth_shade(obj)

    # Assign Mat_MeadowMoss (slot 0) and Mat_CliffSoil (slot 1) by slope & height
    assign_mat(obj, "Mat_MeadowMoss")
    mat_cliff = bpy.data.materials.get("Mat_CliffSoil") or bpy.data.materials.new("Mat_CliffSoil")
    obj.data.materials.append(mat_cliff)
    for poly in obj.data.polygons:
        # In Blender Z is up; steeper cliff/pond-bank faces or low underwater faces get Mat_CliffSoil
        if poly.normal.z < 0.78 or poly.center.z < 0.42:
            poly.material_index = 1
        else:
            poly.material_index = 0

    return [obj]


def _build_lighthouse_bluff():
    """
    2nd-Tier Animal Crossing Cliff Bluff at Unity (-7.0, 1.32, +4.4)
    with flat plateau (r=2.05m), earthy cliff wall, overhanging turf cap,
    and 3 stepped cobblestone stairs on the SE face.
    """
    bux, buz = -7.0, 4.4
    segs = 48
    parts = []

    # 1. Cliff wall (Mat_CliffSoil) from Y=0.52 (r=2.90) up to Y=1.22 (r=2.05)
    cliff_rings = [
        (2.90, 0.50, 0.05),
        (2.58, 0.78, 0.04),
        (2.26, 1.04, 0.03),
        (2.02, 1.24, 0.015),
    ]
    bm = bmesh.new()
    rings = []
    for ri, (r_base, uy, amp) in enumerate(cliff_rings):
        ring = []
        for i in range(segs):
            ang = 2.0 * math.pi * i / segs
            strata = 1.0 + amp * math.sin(6.0 * ang + ri * 0.8)
            ux = bux + r_base * strata * math.cos(ang)
            uz = buz + r_base * strata * math.sin(ang)
            ring.append(bm.verts.new(u2b(ux, uy, uz)))
        rings.append(ring)

    for j in range(len(rings) - 1):
        r0, r1 = rings[j], rings[j + 1]
        for i in range(segs):
            ni = (i + 1) % segs
            bm.faces.new((r0[i], r0[ni], r1[ni], r1[i]))

    c_bot = bm.verts.new(u2b(bux, 0.50, buz))
    c_top = bm.verts.new(u2b(bux, 1.24, buz))
    for i in range(segs):
        ni = (i + 1) % segs
        bm.faces.new((c_bot, rings[0][ni], rings[0][i]))
        bm.faces.new((c_top, rings[-1][i], rings[-1][ni]))

    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    m_cliff = bpy.data.meshes.new("Bluff_CliffSoil")
    bm.to_mesh(m_cliff)
    bm.free()
    o_cliff = bpy.data.objects.new("Bluff_CliffSoil", m_cliff)
    bpy.context.collection.objects.link(o_cliff)
    smooth_shade(o_cliff)
    assign_mat(o_cliff, "Mat_CliffSoil")
    parts.append(o_cliff)

    # 2. Flat plateau & rolled overhanging mossy turf cap (Mat_MeadowMoss)
    turf_rings = [
        (0.55, 1.32),
        (1.35, 1.32),
        (1.98, 1.31),
        (2.18, 1.23),
        (2.20, 1.12),
        (2.05, 1.06),
    ]
    bm2 = bmesh.new()
    trings = []
    for r_base, uy in turf_rings:
        ring = []
        for i in range(segs):
            ang = 2.0 * math.pi * i / segs
            ux = bux + r_base * math.cos(ang)
            uz = buz + r_base * math.sin(ang)
            ring.append(bm2.verts.new(u2b(ux, uy, uz)))
        trings.append(ring)

    c_mid = bm2.verts.new(u2b(bux, 1.32, buz))
    for i in range(segs):
        ni = (i + 1) % segs
        bm2.faces.new((c_mid, trings[0][i], trings[0][ni]))

    for j in range(len(trings) - 1):
        r0, r1 = trings[j], trings[j + 1]
        for i in range(segs):
            ni = (i + 1) % segs
            bm2.faces.new((r0[i], r1[i], r1[ni], r0[ni]))

    c_under = bm2.verts.new(u2b(bux, 1.06, buz))
    for i in range(segs):
        ni = (i + 1) % segs
        bm2.faces.new((c_under, trings[-1][ni], trings[-1][i]))

    bmesh.ops.recalc_face_normals(bm2, faces=bm2.faces)
    m_turf = bpy.data.meshes.new("Bluff_MeadowMoss")
    bm2.to_mesh(m_turf)
    bm2.free()
    o_turf = bpy.data.objects.new("Bluff_MeadowMoss", m_turf)
    bpy.context.collection.objects.link(o_turf)
    smooth_shade(o_turf)
    assign_mat(o_turf, "Mat_MeadowMoss")
    parts.append(o_turf)

    # 3. 3 cozy stepped cobblestone stairs on SE face (facing toward plaza)
    #    From (-5.45, +2.85) up to (-6.05, +3.45)
    for si in range(3):
        t = si / 2.0
        sux = -5.45 + (-6.05 - (-5.45)) * t
        suz = 2.85 + (3.45 - 2.85) * t
        suy = 0.72 + 0.24 * si
        step = make_box(
            f"BluffStep_{si}",
            size=(1.15, 0.56, 0.22),
            loc=u2b(sux, suy, suz),
            rot=(0.0, 0.0, math.radians(-45.0)),
            bevel_w=0.035,
            mat_name="Mat_Cobblestone",
        )
        parts.append(step)

    return parts


def _make_cobble_stone(name, ux, uz, sx, sz, rot_y_rad, uy_top=0.625, thickness=0.075):
    """Beveled rounded flagstone slab seated solidly into turf in Unity coords (ZERO z-fighting!)."""
    obj = make_cylinder(
        name,
        radius=0.5,
        depth=thickness,
        loc=u2b(ux, uy_top - thickness * 0.5, uz),
        rot=(0.0, 0.0, rot_y_rad),
        vertices=10,
        bevel_w=0.022,
        mat_name="Mat_Cobblestone",
    )
    obj.scale = Vector((sx, sz, 1.0))
    bpy.context.view_layer.objects.active = obj
    obj.select_set(True)
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    obj.select_set(False)
    smooth_shade(obj)
    return obj


def _make_boulder(name, loc_unity, scale, seed):
    """Organic smooth-faceted warm shoreline boulder seated into the cliff base."""
    rng = random.Random(seed)
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=3, radius=1.0, location=(0, 0, 0))
    obj = bpy.context.active_object
    obj.name = name

    p1 = rng.uniform(0, 6.28)
    p2 = rng.uniform(0, 6.28)
    p3 = rng.uniform(0, 6.28)
    for v in obj.data.vertices:
        d = v.co.normalized()
        n = (
            1.0
            + 0.14 * math.sin(d.x * 2.6 + p1) * math.cos(d.y * 2.4 + p2)
            + 0.09 * math.cos(d.z * 3.2 + p3)
            + 0.05 * math.sin((d.x + d.y + d.z) * 4.5)
        )
        v.co *= n
        if v.co.z < -0.35:
            v.co.z = -0.35 + (v.co.z + 0.35) * 0.45

    obj.scale = Vector(scale)
    obj.location = Vector(u2b(*loc_unity))
    obj.rotation_euler = Euler((rng.uniform(-0.15, 0.15), rng.uniform(-0.15, 0.15), rng.uniform(0, 6.28)), "XYZ")
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
    smooth_shade(obj)
    assign_mat(obj, "Mat_Boulder")
    return obj


def build_starlight_island():
    clear_scene()
    rng = random.Random(108)
    parts = []

    # 1. 5x Bigger Multi-Tier Animal Crossing Terrain + Cliff Skirt
    parts.extend(_build_island_cliff_and_turf())

    # 2. Cohesive Cobblestone Plaza at Town Square (-4.8, 0.0) & Winding Stepping-Stone Paths
    plaza_ux, plaza_uz = -4.8, 0.0
    parts.append(_make_cobble_stone("Cobble_Center", plaza_ux, plaza_uz, 1.35, 1.15, 0.25, uy_top=terrain_height_unity(plaza_ux, plaza_uz) + 0.045))

    for ring_idx, (count, r_base) in enumerate([(8, 1.35), (14, 2.55), (18, 3.65)]):
        for i in range(count):
            ang = 2.0 * math.pi * i / count + ring_idx * 0.14
            r = r_base + rng.uniform(-0.08, 0.08)
            ux = plaza_ux + r * math.cos(ang)
            uz = plaza_uz + r * math.sin(ang)
            sx = rng.uniform(0.76, 0.96)
            sz = rng.uniform(0.62, 0.80)
            parts.append(_make_cobble_stone(
                f"Cobble_Plaza_{ring_idx}_{i}",
                ux, uz, sx, sz, ang + rng.uniform(-0.2, 0.2),
                uy_top=terrain_height_unity(ux, uz) + 0.042,
            ))

    # Winding stepping-stone paths connecting Plaza -> Pier, Shops, Ramps, and Pond
    path_chains = [
        # East -> Pier Entrance
        [(-0.9, 0.15), (-0.1, -0.15), (0.75, 0.05), (1.45, 0.28), (1.45, -0.28)],
        # North -> Momo's Lantern Shop & NE Blossom Hill Ramp
        [(-5.0, 4.4), (-5.3, 5.2), (-6.8, 5.0), (-8.2, 5.3), (-9.5, 5.8), (-9.5, 7.1), (-9.5, 8.4)],
        # NW -> Lighthouse Bluff Ramp
        [(-7.8, 2.2), (-10.0, 3.0), (-12.4, 3.6), (-14.8, 4.1), (-17.2, 4.6), (-18.6, 5.6), (-19.8, 6.8)],
        # West -> Observatory Ridge Ramp
        [(-8.6, -0.8), (-11.4, -1.6), (-14.2, -2.3), (-17.0, -2.8), (-19.8, -3.2), (-21.1, -3.2), (-22.4, -3.2)],
        # South-West -> Starlight Pond & Cottages
        [(-6.4, -3.6), (-8.0, -5.2), (-9.2, -6.8), (-11.0, -11.5), (-14.2, -12.8), (-17.8, -12.2)],
    ]
    for ci, chain in enumerate(path_chains):
        for si, (ux, uz) in enumerate(chain):
            parts.append(_make_cobble_stone(
                f"Cobble_Path_{ci}_{si}",
                ux, uz, rng.uniform(0.75, 0.95), rng.uniform(0.58, 0.74),
                rng.uniform(-0.4, 0.4),
                uy_top=terrain_height_unity(ux, uz) + 0.042,
            ))

    # 3. 36 Natural Shoreline Boulders (skipping East pier opening |theta| < 0.20)
    cx, cz = ISLAND_CENTER_UX, ISLAND_CENTER_UZ
    for i in range(36):
        ang = 2.0 * math.pi * i / 36.0 + 0.09
        if abs(_angle_diff(ang, 0.0)) < 0.20:
            continue
        rx, rz = _island_radius_unity(ang)
        dist_sc = rng.uniform(0.96, 1.02)
        bx = cx + rx * dist_sc * math.cos(ang)
        bz = cz + rz * dist_sc * math.sin(ang)
        by = rng.uniform(-0.32, -0.04)
        bs = rng.uniform(0.75, 1.35)
        parts.append(_make_boulder(
            f"ShoreBoulder_{i:02d}",
            loc_unity=(bx, by, bz),
            scale=(bs * rng.uniform(0.9, 1.25), bs * rng.uniform(0.85, 1.15), bs * rng.uniform(0.68, 0.92)),
            seed=200 + i,
        ))

    # 4. 8 Pond-Rim Boulders around Starlight Pond (-14.2, -8.2)
    for i in range(8):
        ang = 2.0 * math.pi * i / 8.0 + 0.25
        bx = -14.2 + 5.05 * math.cos(ang)
        bz = -8.2 + 4.05 * math.sin(ang)
        by = terrain_height_unity(bx, bz) - 0.12
        bs = rng.uniform(0.45, 0.72)
        parts.append(_make_boulder(f"PondBoulder_{i:02d}", loc_unity=(bx, by, bz), scale=(bs, bs * 0.9, bs * 0.75), seed=400 + i))

    # 2 clean pier abutment boulders framing the pier entrance
    parts.append(_make_boulder("PierAbutment_N", loc_unity=(2.35, -0.08,  2.45), scale=(0.88, 0.76, 0.68), seed=301))
    parts.append(_make_boulder("PierAbutment_S", loc_unity=(2.30, -0.10, -2.42), scale=(0.82, 0.72, 0.64), seed=302))

    join_objects(parts, "Env_StarlightIsland", pivot_world=(0, 0, 0))
    export_fbx(_out("Env_StarlightIsland.fbx"))


# =============================================================================
# 5. Prop_WoodBench.fbx
# =============================================================================
def build_wood_bench():
    clear_scene()
    parts = []

    # Matching reference 7fc9e616: charming rounded slatted timber bench with armrests
    # Bounds: X in [-0.82, 0.82], Y in [-0.32, 0.30], Z in [0.0, 0.95]
    for side in (-1, +1):
        sx = side * 0.66
        # Front leg (Z = 0.0 .. 0.62)
        parts.append(make_box(f"FrontLeg_{side}", size=(0.085, 0.085, 0.62), loc=(sx, -0.21, 0.31), bevel_w=0.015, mat_name="Mat_DarkTimber"))
        # Back leg + slightly reclined backrest upright
        parts.append(make_box(f"BackLeg_{side}", size=(0.085, 0.085, 0.48), loc=(sx, 0.20, 0.24), bevel_w=0.015, mat_name="Mat_DarkTimber"))
        parts.append(make_box(
            f"BackPost_{side}",
            size=(0.082, 0.082, 0.54),
            loc=(sx, 0.23, 0.68),
            rot=(math.radians(-11.0), 0.0, 0.0),
            bevel_w=0.015,
            mat_name="Mat_DarkTimber",
        ))
        # Seat support rail
        parts.append(make_box(f"SeatRail_{side}", size=(0.075, 0.48, 0.075), loc=(sx, 0.0, 0.39), bevel_w=0.014, mat_name="Mat_DarkTimber"))
        # Rounded armrest
        parts.append(make_box(f"Armrest_{side}", size=(0.105, 0.50, 0.062), loc=(sx, 0.01, 0.62), bevel_w=0.018, mat_name="Mat_DarkTimber"))

    # Lower cross-stretcher tying left & right frames
    parts.append(make_box("Stretcher", size=(1.32, 0.07, 0.07), loc=(0.0, 0.0, 0.16), bevel_w=0.012, mat_name="Mat_DarkTimber"))

    # 3 plump beveled seat slats (Mat_PierPlank)
    for idx, sy in enumerate((-0.16, 0.0, 0.16)):
        parts.append(make_box(
            f"SeatSlat_{idx}",
            size=(1.60, 0.135, 0.052),
            loc=(0.0, sy, 0.445),
            bevel_w=0.014,
            mat_name="Mat_PierPlank",
        ))

    # 2 cozy reclined backrest slats (Mat_PierPlank)
    for idx, (sy, sz) in enumerate(((0.20, 0.69), (0.235, 0.86))):
        parts.append(make_box(
            f"BackSlat_{idx}",
            size=(1.60, 0.048, 0.135),
            loc=(0.0, sy, sz),
            rot=(math.radians(-11.0), 0.0, 0.0),
            bevel_w=0.014,
            mat_name="Mat_PierPlank",
        ))

    # Tiny brass bolt heads on backrest ends
    for side in (-1, +1):
        for idx, (sy, sz) in enumerate(((0.175, 0.69), (0.21, 0.86))):
            parts.append(make_uv_sphere(f"Bolt_{side}_{idx}", radius=0.018, loc=(side * 0.66, sy, sz), segments=10, rings=8, mat_name="Mat_Brass"))

    join_objects(parts, "Prop_WoodBench", pivot_world=(0, 0, 0))
    export_fbx(_out("Prop_WoodBench.fbx"))


# =============================================================================
# 6. Prop_MossyStump.fbx
# =============================================================================
def build_mossy_stump():
    clear_scene()
    parts = []

    # Flared storybook stump with 6 organic root flutes (Mat_CocoaWood)
    segs = 48
    z_levels = [
        (-0.04, 0.56, 0.22),
        ( 0.04, 0.50, 0.19),
        ( 0.14, 0.42, 0.14),
        ( 0.28, 0.36, 0.08),
        ( 0.42, 0.34, 0.05),
        ( 0.53, 0.35, 0.04),
        ( 0.55, 0.32, 0.03),
    ]
    bm = bmesh.new()
    rings = []
    for z, r_base, flute_amp in z_levels:
        ring = []
        for i in range(segs):
            ang = 2.0 * math.pi * i / segs
            flute = flute_amp * (0.65 * math.cos(6.0 * ang + 0.3) + 0.35 * math.sin(3.0 * ang - 0.5))
            bark = 0.016 * math.cos(14.0 * ang)
            r = r_base * (1.0 + flute + bark)
            ring.append(bm.verts.new((r * math.cos(ang), r * math.sin(ang), z)))
        rings.append(ring)

    for j in range(len(rings) - 1):
        r0, r1 = rings[j], rings[j + 1]
        for i in range(segs):
            ni = (i + 1) % segs
            bm.faces.new((r0[i], r0[ni], r1[ni], r1[i]))

    c_bot = bm.verts.new((0.0, 0.0, -0.04))
    c_top = bm.verts.new((0.0, 0.0, 0.545))
    for i in range(segs):
        ni = (i + 1) % segs
        bm.faces.new((c_bot, rings[0][ni], rings[0][i]))
        bm.faces.new((c_top, rings[-1][i], rings[-1][ni]))

    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    stump_mesh = bpy.data.meshes.new("Stump_Bark")
    bm.to_mesh(stump_mesh)
    bm.free()
    stump_obj = bpy.data.objects.new("Stump_Bark", stump_mesh)
    bpy.context.collection.objects.link(stump_obj)
    smooth_shade(stump_obj)
    assign_mat(stump_obj, "Mat_CocoaWood")
    parts.append(stump_obj)

    # Warm cut-wood top cap with subtle concentric growth-ring bevels (Mat_PierPlank)
    cap_profile = [
        (0.31, 0.535),
        (0.30, 0.556),
        (0.24, 0.558),
        (0.22, 0.552),
        (0.14, 0.556),
        (0.06, 0.553),
    ]
    parts.append(make_lathe("Stump_TopWood", cap_profile, segments=32, mat_name="Mat_PierPlank"))

    # Tiny plush mossy tuft hugging one side & root crease (Mat_MeadowMoss)
    moss_balls = [
        (0.24, 0.16, 0.54, 0.14, 0.12, 0.075),
        (0.31, 0.08, 0.48, 0.11, 0.10, 0.08),
        (0.36, 0.18, 0.18, 0.13, 0.12, 0.09),
        (0.42, 0.10, 0.09, 0.12, 0.11, 0.08),
    ]
    parts.append(make_metaball_cloud("Stump_Moss", moss_balls, resolution=0.035, threshold=0.58, smooth_iters=4, mat_name="Mat_MeadowMoss"))

    join_objects(parts, "Prop_MossyStump", pivot_world=(0, 0, 0))
    export_fbx(_out("Prop_MossyStump.fbx"))


# =============================================================================
# 7. Prop_DaisyCluster.fbx
# =============================================================================
def _make_single_daisy(prefix, base_xy, height, tilt_dir, tilt_deg):
    parts = []
    bx, by = base_xy
    ang = tilt_dir
    dx = math.cos(ang) * math.sin(math.radians(tilt_deg)) * height
    dy = math.sin(ang) * math.sin(math.radians(tilt_deg)) * height
    top = Vector((bx + dx, by + dy, height))

    # Slender curved stem (Mat_GrassWind)
    stem_pts = [
        (bx, by, -0.01, 0.011),
        (bx + dx * 0.35, by + dy * 0.35, height * 0.50, 0.009),
        (top.x, top.y, top.z, 0.008),
    ]
    parts.append(make_tube_curve(f"{prefix}_Stem", stem_pts, bevel_resolution=4, resolution_u=8, mat_name="Mat_GrassWind"))

    # Head orientation aligned to stem tip
    head_rot = Euler((math.radians(tilt_deg) * math.sin(ang), -math.radians(tilt_deg) * math.cos(ang), ang), "XYZ")
    rot_m = head_rot.to_matrix()

    # Sunny domed center (Mat_Brass)
    center = make_uv_sphere(f"{prefix}_Center", radius=0.036, loc=top, scale=(1.0, 1.0, 0.65), segments=14, rings=10, mat_name="Mat_Brass")
    center.rotation_euler = head_rot
    bpy.context.view_layer.objects.active = center
    center.select_set(True)
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
    center.select_set(False)
    parts.append(center)

    # 8 cute plump rounded petals (Mat_StuccoCream)
    num_petals = 8
    for pi in range(num_petals):
        pa = 2.0 * math.pi * pi / num_petals
        local_off = Vector((math.cos(pa) * 0.056, math.sin(pa) * 0.056, -0.004))
        p_loc = top + (rot_m @ local_off)
        petal = make_uv_sphere(
            f"{prefix}_Petal_{pi}",
            radius=1.0,
            loc=(0, 0, 0),
            scale=(0.034, 0.019, 0.011),
            segments=10,
            rings=8,
            mat_name="Mat_StuccoCream",
        )
        p_rot = head_rot.to_matrix() @ Euler((0.0, 0.0, pa), "XYZ").to_matrix()
        petal.rotation_euler = p_rot.to_euler()
        petal.location = p_loc
        bpy.context.view_layer.objects.active = petal
        petal.select_set(True)
        bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
        petal.select_set(False)
        parts.append(petal)

    return parts


def build_daisy_cluster():
    clear_scene()
    parts = []

    daisy_specs = [
        (( 0.00,  0.00), 0.28, 0.3,  8.0),
        (( 0.14,  0.09), 0.23, 0.9, 16.0),
        ((-0.14,  0.08), 0.25, 2.5, 14.0),
        (( 0.09, -0.11), 0.20, 5.2, 18.0),
        ((-0.11, -0.09), 0.18, 3.8, 17.0),
    ]
    for idx, (xy, h, tdir, tdeg) in enumerate(daisy_specs):
        parts.extend(_make_single_daisy(f"Daisy_{idx}", xy, h, tdir, tdeg))

    # 5 small rounded basal leaves (Mat_GrassWind)
    for li in range(5):
        la = 2.0 * math.pi * li / 5.0 + 0.4
        leaf = make_uv_sphere(
            f"Leaf_{li}",
            radius=1.0,
            loc=(math.cos(la) * 0.09, math.sin(la) * 0.09, 0.032),
            scale=(0.085, 0.034, 0.012),
            rot=(0.0, math.radians(-18.0), la),
            segments=10,
            rings=8,
            mat_name="Mat_GrassWind",
        )
        parts.append(leaf)

    join_objects(parts, "Prop_DaisyCluster", pivot_world=(0, 0, 0))
    export_fbx(_out("Prop_DaisyCluster.fbx"))


# =============================================================================
# 8. Prop_GrassTuft.fbx
# =============================================================================
def _make_grass_blade(name, base_xy, height, width, yaw, bend):
    """Soft curved, gently tapering lush grass blade (Mat_GrassWind)."""
    bm = bmesh.new()
    segs = 6
    rings = []
    ca, sa = math.cos(yaw), math.sin(yaw)
    tx, ty = -sa, ca  # blade width tangent

    for i in range(segs + 1):
        t = i / segs
        w = width * math.pow(1.0 - t, 0.72)
        if i == segs:
            w = 0.002
        arc = bend * (t * t)
        cx = base_xy[0] + ca * arc
        cy = base_xy[1] + sa * arc
        cz = -0.015 + height * t * (1.0 - 0.12 * t * t)

        v_l = bm.verts.new((cx - tx * w * 0.5, cy - ty * w * 0.5, cz))
        v_m = bm.verts.new((cx + ca * 0.004 * (1.0 - t), cy + sa * 0.004 * (1.0 - t), cz))
        v_r = bm.verts.new((cx + tx * w * 0.5, cy + ty * w * 0.5, cz))
        rings.append((v_l, v_m, v_r))

    for j in range(segs):
        l0, m0, r0 = rings[j]
        l1, m1, r1 = rings[j + 1]
        bm.faces.new((l0, m0, m1, l1))
        bm.faces.new((m0, r0, r1, m1))

    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    mesh = bpy.data.meshes.new(name)
    bm.to_mesh(mesh)
    bm.free()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    smooth_shade(obj)
    assign_mat(obj, "Mat_GrassWind")
    return obj


def build_grass_tuft():
    clear_scene()
    rng = random.Random(77)
    parts = []

    blade_count = 9
    for i in range(blade_count):
        ang = 2.0 * math.pi * i / blade_count + rng.uniform(-0.22, 0.22)
        dist = rng.uniform(0.01, 0.045)
        bx = math.cos(ang) * dist
        by = math.sin(ang) * dist
        h = rng.uniform(0.18, 0.32)
        w = rng.uniform(0.036, 0.052)
        bend = rng.uniform(0.055, 0.11)
        parts.append(_make_grass_blade(f"Blade_{i}", (bx, by), h, w, ang, bend))

    join_objects(parts, "Prop_GrassTuft", pivot_world=(0, 0, 0))
    export_fbx(_out("Prop_GrassTuft.fbx"))


# =============================================================================
# 9. Prop_FluffyCloud.fbx
# =============================================================================
def build_fluffy_cloud():
    clear_scene()

    # Seamless pillowy diorama cloud (bounds ~ X [-2.6, 2.7], Y [-1.3, 1.3], Z [-0.5, 1.3])
    cloud_balls = [
        # Soft flattened pillowy base
        ( 0.00,  0.00,  0.08, 1.35, 0.88, 0.56),
        (-1.25, -0.05,  0.00, 1.05, 0.78, 0.48),
        ( 1.28,  0.06,  0.02, 1.08, 0.78, 0.50),
        (-1.95,  0.02, -0.08, 0.68, 0.58, 0.38),
        ( 2.00, -0.04, -0.06, 0.70, 0.58, 0.38),
        # Billowing storybook upper puffs
        (-0.55,  0.10,  0.52, 0.88, 0.76, 0.66),
        ( 0.48, -0.08,  0.58, 0.94, 0.80, 0.70),
        ( 0.02,  0.04,  0.76, 0.78, 0.68, 0.60),
        (-1.32,  0.08,  0.34, 0.64, 0.58, 0.48),
        ( 1.36, -0.06,  0.36, 0.66, 0.58, 0.48),
    ]
    cloud = make_metaball_cloud(
        "Prop_FluffyCloud",
        cloud_balls,
        resolution=0.11,
        threshold=0.58,
        smooth_iters=5,
        mat_name="Mat_CloudLavender",
    )
    join_objects([cloud], "Prop_FluffyCloud", pivot_world=(0, 0, 0))
    export_fbx(_out("Prop_FluffyCloud.fbx"))


def main():
    print("=== Building Star Fishing! Environment, Trees, Pier & Props ===")
    build_blossom_tree()
    build_pine_tree()
    build_wooden_pier()
    build_starlight_island()
    build_wood_bench()
    build_mossy_stump()
    build_daisy_cluster()
    build_grass_tuft()
    build_fluffy_cloud()
    print("=== All 9 environment & prop FBX models exported successfully! ===")


if __name__ == "__main__":
    main()

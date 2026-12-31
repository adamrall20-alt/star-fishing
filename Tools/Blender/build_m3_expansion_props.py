"""
build_m3_expansion_props.py — Blender 5.1.0 (--background) builder for 9 cozy Animal Crossing
village & nature props:
  1. Prop_CozyCottage.fbx
  2. Prop_BoathouseShed.fbx
  3. Prop_Gazebo.fbx
  4. Prop_LanternPost.fbx
  5. Prop_StoneFountain.fbx
  6. Prop_FloweringBush.fbx
  7. Prop_BoulderCluster.fbx
  8. Prop_LilyPadCluster.fbx
  9. Prop_WoodFence.fbx
"""
import math
import os
import random
import sys

SCRIPT_DIR = os.path.dirname(os.path.abspath(__file__))
if SCRIPT_DIR not in sys.path:
    sys.path.insert(0, SCRIPT_DIR)

import bpy
from mathutils import Vector, Euler

from lib_cozy_mesh import (
    clear_scene,
    assign_mat,
    smooth_shade,
    make_uv_sphere,
    make_cylinder,
    make_box,
    export_fbx,
)

PROJECT_ROOT = os.path.abspath(os.path.join(SCRIPT_DIR, "..", ".."))
OUT_DIR = os.path.join(PROJECT_ROOT, "Assets", "_Project", "Art", "Models")


def _out(filename: str) -> str:
    return os.path.join(OUT_DIR, filename)


def _add_recessed_window(prefix, cx, cy_wall, cz, w=0.72, h=0.64, facing_y=-1.0):
    """Non-overlapping perimeter window frame + recessed glow + mullions."""
    s = facing_y
    frame_y = cy_wall + s * 0.04
    glow_y = cy_wall + s * 0.015
    mull_y = cy_wall + s * 0.035

    make_box(f"{prefix}_FrameL", (0.07, 0.08, h), loc=(cx - w * 0.5, frame_y, cz), bevel_w=0.015, mat_name="Mat_DarkTimber")
    make_box(f"{prefix}_FrameR", (0.07, 0.08, h), loc=(cx + w * 0.5, frame_y, cz), bevel_w=0.015, mat_name="Mat_DarkTimber")
    make_box(f"{prefix}_FrameT", (w + 0.07, 0.08, 0.07), loc=(cx, frame_y, cz + h * 0.5), bevel_w=0.015, mat_name="Mat_DarkTimber")
    make_box(f"{prefix}_FrameB", (w + 0.07, 0.08, 0.07), loc=(cx, frame_y, cz - h * 0.5), bevel_w=0.015, mat_name="Mat_DarkTimber")
    make_box(f"{prefix}_Glow", (w - 0.06, 0.03, h - 0.06), loc=(cx, glow_y, cz), bevel_w=0.008, mat_name="Mat_WindowGlow")
    make_box(f"{prefix}_MullV", (0.04, 0.03, h - 0.04), loc=(cx, mull_y, cz), bevel_w=0.006, mat_name="Mat_DarkTimber")
    make_box(f"{prefix}_MullH", (w - 0.04, 0.03, 0.04), loc=(cx, mull_y, cz), bevel_w=0.006, mat_name="Mat_DarkTimber")


# =============================================================================
# 1. Prop_CozyCottage.fbx (~3.2m W x 2.8m D x 3.5m H)
# =============================================================================
def build_cozy_cottage():
    clear_scene()

    make_box("Plinth", (3.20, 2.80, 0.24), loc=(0.0, 0.0, 0.12), bevel_w=0.05, mat_name="Mat_Cobblestone")
    make_box("Walls", (2.92, 2.48, 1.76), loc=(0.0, 0.0, 1.12), bevel_w=0.06, mat_name="Mat_StuccoCream")

    for sx in (-1.42, 1.42):
        for sy in (-1.20, 1.20):
            make_box(f"Beam_{sx}_{sy}", (0.16, 0.16, 1.80), loc=(sx, sy, 1.12), bevel_w=0.025, mat_name="Mat_DarkTimber")

    # Pitched terracotta roof + ridge
    make_box("Roof_L", (1.88, 2.94, 0.16), loc=(-0.82, 0.0, 2.40), rot=(0.0, -0.52, 0.0), bevel_w=0.04, mat_name="Mat_Terracotta")
    make_box("Roof_R", (1.88, 2.94, 0.16), loc=(0.82, 0.0, 2.40), rot=(0.0, 0.52, 0.0), bevel_w=0.04, mat_name="Mat_Terracotta")
    make_box("Roof_Ridge", (0.24, 3.00, 0.18), loc=(0.0, 0.0, 2.88), bevel_w=0.04, mat_name="Mat_DarkTimber")

    # Chimney
    make_box("Chimney", (0.42, 0.42, 0.90), loc=(0.82, 0.45, 2.98), bevel_w=0.04, mat_name="Mat_Cobblestone")
    make_box("ChimneyCap", (0.52, 0.52, 0.10), loc=(0.82, 0.45, 3.45), bevel_w=0.025, mat_name="Mat_Terracotta")

    # Front door (non-overlapping perimeter frame)
    make_box("Door_FrameL", (0.08, 0.09, 1.20), loc=(-0.94, -1.26, 0.84), bevel_w=0.02, mat_name="Mat_DarkTimber")
    make_box("Door_FrameR", (0.08, 0.09, 1.20), loc=(-0.26, -1.26, 0.84), bevel_w=0.02, mat_name="Mat_DarkTimber")
    make_box("Door_FrameT", (0.76, 0.09, 0.09), loc=(-0.60, -1.26, 1.40), bevel_w=0.02, mat_name="Mat_DarkTimber")
    make_box("Door_Leaf", (0.60, 0.05, 1.12), loc=(-0.60, -1.24, 0.80), bevel_w=0.015, mat_name="Mat_CocoaWood")
    make_uv_sphere("Door_Knob", radius=0.045, loc=(-0.38, -1.29, 0.78), mat_name="Mat_Brass")
    make_box("Porch_Step", (0.96, 0.36, 0.12), loc=(-0.60, -1.46, 0.06), bevel_w=0.025, mat_name="Mat_Cobblestone")

    # Front window + flowerbox
    _add_recessed_window("Win_Front", 0.62, -1.24, 1.08, w=0.78, h=0.66, facing_y=-1.0)
    make_box("Flowerbox", (0.88, 0.22, 0.16), loc=(0.62, -1.34, 0.64), bevel_w=0.02, mat_name="Mat_CocoaWood")
    for fx in (0.36, 0.62, 0.88):
        make_uv_sphere(f"Flower_{fx}", radius=0.08, loc=(fx, -1.36, 0.76), mat_name="Mat_BlossomPink")

    export_fbx(_out("Prop_CozyCottage.fbx"))


# =============================================================================
# 2. Prop_BoathouseShed.fbx (~3.0m W x 2.4m D x 2.9m H)
# =============================================================================
def build_boathouse_shed():
    clear_scene()

    make_box("Base", (3.00, 2.40, 0.20), loc=(0.0, 0.0, 0.10), bevel_w=0.04, mat_name="Mat_Cobblestone")
    make_box("Body", (2.78, 2.18, 1.62), loc=(0.0, 0.0, 1.01), bevel_w=0.05, mat_name="Mat_PierPlank")

    # Sloped copper/terracotta roof
    make_box("Roof_L", (1.72, 2.62, 0.14), loc=(-0.74, 0.0, 2.16), rot=(0.0, -0.46, 0.0), bevel_w=0.035, mat_name="Mat_DomeCopper")
    make_box("Roof_R", (1.72, 2.62, 0.14), loc=(0.74, 0.0, 2.16), rot=(0.0, 0.46, 0.0), bevel_w=0.035, mat_name="Mat_DomeCopper")
    make_box("Roof_Ridge", (0.20, 2.68, 0.15), loc=(0.0, 0.0, 2.54), bevel_w=0.03, mat_name="Mat_DarkTimber")

    # Double wooden doors facing -Y
    make_box("Door_FrameL", (0.08, 0.09, 1.24), loc=(-0.66, -1.11, 0.82), bevel_w=0.02, mat_name="Mat_DarkTimber")
    make_box("Door_FrameR", (0.08, 0.09, 1.24), loc=(0.66, -1.11, 0.82), bevel_w=0.02, mat_name="Mat_DarkTimber")
    make_box("Door_FrameT", (1.40, 0.09, 0.09), loc=(0.0, -1.11, 1.42), bevel_w=0.02, mat_name="Mat_DarkTimber")
    make_box("Door_Left", (0.58, 0.05, 1.16), loc=(-0.31, -1.09, 0.78), bevel_w=0.015, mat_name="Mat_CocoaWood")
    make_box("Door_Right", (0.58, 0.05, 1.16), loc=(0.31, -1.09, 0.78), bevel_w=0.015, mat_name="Mat_CocoaWood")

    # Side barrel & rope coil
    make_cylinder("Barrel", radius=0.24, depth=0.58, loc=(1.12, -1.18, 0.49), mat_name="Mat_CocoaWood")
    make_cylinder("RopeCoil", radius=0.22, depth=0.14, loc=(-1.08, -1.18, 0.27), mat_name="Mat_Rope")

    export_fbx(_out("Prop_BoathouseShed.fbx"))


# =============================================================================
# 3. Prop_Gazebo.fbx (~3.4m dia x 3.6m H)
# =============================================================================
def build_gazebo():
    clear_scene()

    make_cylinder("Base", radius=1.70, depth=0.24, loc=(0.0, 0.0, 0.12), vertices=8, bevel_w=0.04, mat_name="Mat_Cobblestone")
    make_cylinder("Deck", radius=1.55, depth=0.08, loc=(0.0, 0.0, 0.28), vertices=8, bevel_w=0.02, mat_name="Mat_PierPlank")

    # 6 perimeter posts (leaving front -Y open)
    for i in range(6):
        ang = math.radians(35.0 + i * 50.0) if i < 3 else math.radians(145.0 + (i - 3) * 50.0)
        px = 1.35 * math.cos(ang)
        py = 1.35 * math.sin(ang)
        make_cylinder(f"Post_{i}", radius=0.08, depth=2.05, loc=(px, py, 1.32), mat_name="Mat_DarkTimber")

    # Roof cone + brass finial + hanging lantern
    make_cylinder("Roof_Cone", radius=1.88, depth=0.95, loc=(0.0, 0.0, 2.78), vertices=8, bevel_w=0.03, mat_name="Mat_Terracotta")
    make_uv_sphere("Roof_Finial", radius=0.14, loc=(0.0, 0.0, 3.36), mat_name="Mat_Brass")
    make_cylinder("Lantern_Chain", radius=0.02, depth=0.32, loc=(0.0, 0.0, 2.18), mat_name="Mat_Brass")
    make_uv_sphere("Lantern_Glow", radius=0.14, loc=(0.0, 0.0, 1.96), mat_name="Mat_LanternGlow")

    export_fbx(_out("Prop_Gazebo.fbx"))


# =============================================================================
# 4. Prop_LanternPost.fbx (~2.5m H)
# =============================================================================
def build_lantern_post():
    clear_scene()

    make_cylinder("Base", radius=0.16, depth=0.22, loc=(0.0, 0.0, 0.11), vertices=8, bevel_w=0.03, mat_name="Mat_Cobblestone")
    make_cylinder("Post", radius=0.075, depth=2.10, loc=(0.0, 0.0, 1.24), mat_name="Mat_DarkTimber")
    make_box("Arm", (0.48, 0.08, 0.08), loc=(0.20, 0.0, 2.24), bevel_w=0.02, mat_name="Mat_DarkTimber")
    make_cylinder("Lantern_Cap", radius=0.10, depth=0.07, loc=(0.40, 0.0, 2.08), mat_name="Mat_Brass")
    make_uv_sphere("Lantern_Core", radius=0.095, loc=(0.40, 0.0, 1.97), mat_name="Mat_LanternGlow")
    make_cylinder("Lantern_Base", radius=0.08, depth=0.05, loc=(0.40, 0.0, 1.87), mat_name="Mat_Brass")

    export_fbx(_out("Prop_LanternPost.fbx"))


# =============================================================================
# 5. Prop_StoneFountain.fbx (~2.4m dia x 1.8m H)
# =============================================================================
def build_stone_fountain():
    clear_scene()

    make_cylinder("Basin_Outer", radius=1.22, depth=0.42, loc=(0.0, 0.0, 0.21), vertices=10, bevel_w=0.04, mat_name="Mat_Cobblestone")
    make_cylinder("Basin_Water", radius=1.02, depth=0.08, loc=(0.0, 0.0, 0.40), vertices=12, mat_name="Mat_StarLedgeRing")
    make_cylinder("Pillar", radius=0.22, depth=1.05, loc=(0.0, 0.0, 0.85), vertices=10, bevel_w=0.03, mat_name="Mat_Cobblestone")
    make_cylinder("UpperBowl", radius=0.52, depth=0.16, loc=(0.0, 0.0, 1.28), vertices=10, bevel_w=0.03, mat_name="Mat_Cobblestone")
    make_uv_sphere("Finial", radius=0.14, loc=(0.0, 0.0, 1.54), mat_name="Mat_Brass")

    export_fbx(_out("Prop_StoneFountain.fbx"))


# =============================================================================
# 6. Prop_FloweringBush.fbx (~1.2m W x 0.95m H)
# =============================================================================
def build_flowering_bush():
    clear_scene()
    rng = random.Random(33)

    lobes = [
        (0.0, 0.0, 0.42, 0.52),
        (-0.34, 0.14, 0.34, 0.38),
        (0.34, -0.10, 0.35, 0.40),
        (0.12, 0.32, 0.32, 0.36),
        (-0.16, -0.30, 0.32, 0.36),
    ]
    for idx, (lx, ly, lz, r) in enumerate(lobes):
        make_uv_sphere(f"LeafLobe_{idx}", radius=r, loc=(lx, ly, lz), mat_name="Mat_DeepLeaf")

    for i in range(9):
        ang = 2.0 * math.pi * i / 9.0 + rng.uniform(-0.15, 0.15)
        r_out = rng.uniform(0.36, 0.54)
        fx = r_out * math.cos(ang)
        fy = r_out * math.sin(ang)
        fz = rng.uniform(0.36, 0.72)
        mat = "Mat_BlossomPink" if i % 2 == 0 else "Mat_BlossomLight"
        make_uv_sphere(f"Blossom_{i}", radius=0.075, loc=(fx, fy, fz), mat_name=mat)

    export_fbx(_out("Prop_FloweringBush.fbx"))


# =============================================================================
# 7. Prop_BoulderCluster.fbx (~1.6m W x 1.0m H)
# =============================================================================
def build_boulder_cluster():
    clear_scene()
    specs = [
        (0.0, 0.0, 0.38, (0.62, 0.54, 0.46)),
        (-0.52, -0.22, 0.24, (0.38, 0.34, 0.28)),
        (0.46, 0.26, 0.22, (0.34, 0.32, 0.25)),
    ]
    for idx, (x, y, z, sc) in enumerate(specs):
        bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2, radius=1.0, location=(x, y, z))
        obj = bpy.context.active_object
        obj.name = f"Boulder_{idx}"
        obj.scale = Vector(sc)
        bpy.ops.object.transform_apply(scale=True)
        smooth_shade(obj)
        assign_mat(obj, "Mat_Boulder")

    make_uv_sphere("MossCap", radius=0.22, loc=(0.0, 0.0, 0.72), mat_name="Mat_MeadowMoss")
    export_fbx(_out("Prop_BoulderCluster.fbx"))


# =============================================================================
# 8. Prop_LilyPadCluster.fbx (~1.1m spread)
# =============================================================================
def build_lily_pad_cluster():
    clear_scene()
    pads = [
        (0.0, 0.0, 0.26),
        (-0.36, 0.24, 0.20),
        (0.38, -0.18, 0.22),
        (-0.18, -0.34, 0.17),
    ]
    for idx, (px, py, r) in enumerate(pads):
        make_cylinder(f"Pad_{idx}", radius=r, depth=0.03, loc=(px, py, 0.015), vertices=14, mat_name="Mat_PineMoss")

    make_uv_sphere("Lotus_Center", radius=0.06, loc=(0.0, 0.0, 0.06), mat_name="Mat_StarLedgeRing")
    for i in range(5):
        ang = 2.0 * math.pi * i / 5.0
        make_uv_sphere(f"Lotus_Petal_{i}", radius=0.045, loc=(0.08 * math.cos(ang), 0.08 * math.sin(ang), 0.05), mat_name="Mat_BlossomPink")

    export_fbx(_out("Prop_LilyPadCluster.fbx"))


# =============================================================================
# 9. Prop_WoodFence.fbx (~2.0m W x 0.85m H)
# =============================================================================
def build_wood_fence():
    clear_scene()
    for sx in (-0.85, 0.0, 0.85):
        make_cylinder(f"Post_{sx}", radius=0.075, depth=0.85, loc=(sx, 0.0, 0.425), mat_name="Mat_DarkTimber")
    make_box("Rail_Top", (1.92, 0.07, 0.09), loc=(0.0, 0.0, 0.66), bevel_w=0.02, mat_name="Mat_CocoaWood")
    make_box("Rail_Bot", (1.92, 0.07, 0.09), loc=(0.0, 0.0, 0.34), bevel_w=0.02, mat_name="Mat_CocoaWood")
    export_fbx(_out("Prop_WoodFence.fbx"))


if __name__ == "__main__":
    os.makedirs(OUT_DIR, exist_ok=True)
    build_cozy_cottage()
    build_boathouse_shed()
    build_gazebo()
    build_lantern_post()
    build_stone_fountain()
    build_flowering_bush()
    build_boulder_cluster()
    build_lily_pad_cluster()
    build_wood_fence()
    print("[build_m3_expansion_props] Exported all 9 expansion FBX models.")

"""
build_m3_town_props.py — Blender 5.1.0 (--background) builder for Star Fishing! M3 Town Hub Props:
  1. Assets/_Project/Art/Models/Prop_MomosShop.fbx
  2. Assets/_Project/Art/Models/Prop_QuestBoard.fbx
  3. Assets/_Project/Art/Models/Prop_StarJarCase.fbx
  4. Assets/_Project/Art/Models/Prop_Signpost.fbx
  5. Assets/_Project/Art/Models/Prop_BrassPlaque.fbx

Front faces -Y in Blender (which becomes +Z in Unity).
"""
import math
import os
import sys

SCRIPT_DIR = os.path.dirname(os.path.abspath(__file__))
if SCRIPT_DIR not in sys.path:
    sys.path.insert(0, SCRIPT_DIR)

from lib_cozy_mesh import (
    clear_scene,
    make_uv_sphere,
    make_cylinder,
    make_box,
    make_lathe,
    export_fbx,
)

PROJECT_ROOT = os.path.abspath(os.path.join(SCRIPT_DIR, "..", ".."))
OUT_DIR = os.path.join(PROJECT_ROOT, "Assets", "_Project", "Art", "Models")


def _out(filename: str) -> str:
    return os.path.join(OUT_DIR, filename)


# =============================================================================
# 1. Prop_MomosShop.fbx (~2.8m W x 2.3m D x 3.4m H)
# =============================================================================
def build_momos_shop():
    clear_scene()

    # Cobblestone plinth
    make_box("Plinth_Base", (2.80, 2.30, 0.24), loc=(0.0, 0.0, 0.12), bevel_w=0.05, mat_name="Mat_Cobblestone")

    # Stucco main walls
    make_box("Wall_Main", (2.56, 2.04, 1.72), loc=(0.0, 0.0, 1.08), bevel_w=0.06, mat_name="Mat_StuccoCream")

    # Dark timber corner beams
    for sx in (-1.24, 1.24):
        for sy in (-0.98, 0.98):
            make_box(f"CornerBeam_{sx}_{sy}", (0.16, 0.16, 1.76), loc=(sx, sy, 1.08), bevel_w=0.025, mat_name="Mat_DarkTimber")

    # Pitched terracotta gable roof (two sloped slabs + ridge beam)
    make_box("Roof_Left", (1.66, 2.46, 0.16), loc=(-0.72, 0.0, 2.32), rot=(0.0, -0.52, 0.0), bevel_w=0.04, mat_name="Mat_Terracotta")
    make_box("Roof_Right", (1.66, 2.46, 0.16), loc=(0.72, 0.0, 2.32), rot=(0.0, 0.52, 0.0), bevel_w=0.04, mat_name="Mat_Terracotta")
    make_box("Roof_Ridge", (0.22, 2.52, 0.18), loc=(0.0, 0.0, 2.74), bevel_w=0.04, mat_name="Mat_DarkTimber")

    # Cozy chimney on right slope
    make_box("Chimney_Stack", (0.38, 0.38, 0.85), loc=(0.72, 0.35, 2.88), bevel_w=0.04, mat_name="Mat_Cobblestone")
    make_box("Chimney_Cap", (0.48, 0.48, 0.10), loc=(0.72, 0.35, 3.33), bevel_w=0.025, mat_name="Mat_Terracotta")

    # Front wooden door (offset left, facing -Y, non-overlapping perimeter frame)
    make_box("Door_Frame_L", (0.08, 0.10, 1.22), loc=(-0.92, -1.07, 0.84), bevel_w=0.02, mat_name="Mat_DarkTimber")
    make_box("Door_Frame_R", (0.08, 0.10, 1.22), loc=(-0.24, -1.07, 0.84), bevel_w=0.02, mat_name="Mat_DarkTimber")
    make_box("Door_Frame_Top", (0.76, 0.10, 0.09), loc=(-0.58, -1.07, 1.40), bevel_w=0.02, mat_name="Mat_DarkTimber")
    make_box("Door_Leaf", (0.60, 0.05, 1.12), loc=(-0.58, -1.045, 0.80), bevel_w=0.015, mat_name="Mat_CocoaWood")
    make_uv_sphere("Door_Knob", radius=0.045, loc=(-0.36, -1.10, 0.78), mat_name="Mat_Brass")

    # Warm display window (offset right, facing -Y, non-overlapping perimeter frame + mullions)
    make_box("Window_Frame_L", (0.08, 0.10, 0.84), loc=(0.12, -1.07, 1.02), bevel_w=0.02, mat_name="Mat_DarkTimber")
    make_box("Window_Frame_R", (0.08, 0.10, 0.84), loc=(1.00, -1.07, 1.02), bevel_w=0.02, mat_name="Mat_DarkTimber")
    make_box("Window_Frame_Top", (0.96, 0.10, 0.08), loc=(0.56, -1.07, 1.40), bevel_w=0.02, mat_name="Mat_DarkTimber")
    make_box("Window_Frame_Bot", (0.96, 0.10, 0.08), loc=(0.56, -1.07, 0.64), bevel_w=0.02, mat_name="Mat_DarkTimber")
    make_box("Window_Glow", (0.78, 0.04, 0.66), loc=(0.56, -1.035, 1.02), bevel_w=0.01, mat_name="Mat_WindowGlow")
    make_box("Window_Mullion_V", (0.05, 0.03, 0.68), loc=(0.56, -1.06, 1.02), bevel_w=0.008, mat_name="Mat_DarkTimber")
    make_box("Window_Mullion_H", (0.80, 0.03, 0.05), loc=(0.56, -1.06, 1.02), bevel_w=0.008, mat_name="Mat_DarkTimber")
    make_box("Window_Sill", (1.06, 0.22, 0.09), loc=(0.56, -1.11, 0.58), bevel_w=0.02, mat_name="Mat_CocoaWood")

    # Striped awning over front
    num_stripes = 7
    stripe_w = 2.50 / num_stripes
    for i in range(num_stripes):
        sx = -1.25 + (i + 0.5) * stripe_w
        mat = "Mat_Terracotta" if i % 2 == 0 else "Mat_KnitCream"
        make_box(f"Awning_Stripe_{i}", (stripe_w - 0.01, 0.62, 0.08), loc=(sx, -1.28, 1.62), rot=(0.35, 0.0, 0.0), bevel_w=0.02, mat_name=mat)

    # Signboard plaque above awning
    make_box("Signboard_Back", (1.65, 0.10, 0.36), loc=(0.0, -1.12, 2.04), bevel_w=0.025, mat_name="Mat_DarkTimber")
    make_box("Signboard_Face", (1.52, 0.08, 0.26), loc=(0.0, -1.15, 2.04), bevel_w=0.015, mat_name="Mat_KnitCream")

    # Two hanging brass lanterns under front eaves
    for sx in (-1.12, 1.12):
        make_cylinder(f"Lantern_Chain_{sx}", 0.02, 0.22, loc=(sx, -1.28, 1.88), mat_name="Mat_Brass")
        make_cylinder(f"Lantern_Cap_{sx}", 0.08, 0.08, loc=(sx, -1.28, 1.76), mat_name="Mat_Brass")
        make_uv_sphere(f"Lantern_Core_{sx}", radius=0.095, loc=(sx, -1.28, 1.66), mat_name="Mat_LanternGlow")
        make_cylinder(f"Lantern_Base_{sx}", 0.085, 0.05, loc=(sx, -1.28, 1.56), mat_name="Mat_Brass")

    export_fbx(_out("Prop_MomosShop.fbx"))


# =============================================================================
# 2. Prop_QuestBoard.fbx (~1.5m W x 1.95m H)
# =============================================================================
def build_quest_board():
    clear_scene()

    # Two chunky timber posts
    for sx in (-0.64, 0.64):
        make_box(f"Post_{sx}", (0.14, 0.14, 1.76), loc=(sx, 0.0, 0.88), bevel_w=0.03, mat_name="Mat_DarkTimber")
        make_box(f"PostBase_{sx}", (0.22, 0.22, 0.14), loc=(sx, 0.0, 0.07), bevel_w=0.03, mat_name="Mat_Cobblestone")

    # Board frame & cork/plank backing
    make_box("Board_Frame", (1.36, 0.12, 0.96), loc=(0.0, 0.0, 1.18), bevel_w=0.03, mat_name="Mat_CocoaWood")
    make_box("Board_Backing", (1.18, 0.08, 0.80), loc=(0.0, -0.04, 1.18), bevel_w=0.02, mat_name="Mat_PierPlank")

    # Pitched shingle cap
    make_box("Cap_Front", (1.56, 0.34, 0.09), loc=(0.0, -0.12, 1.76), rot=(0.38, 0.0, 0.0), bevel_w=0.025, mat_name="Mat_Terracotta")
    make_box("Cap_Back", (1.56, 0.34, 0.09), loc=(0.0, 0.12, 1.76), rot=(-0.38, 0.0, 0.0), bevel_w=0.025, mat_name="Mat_Terracotta")

    # Top wooden banner board
    make_box("Banner_Board", (1.08, 0.09, 0.22), loc=(0.0, -0.12, 1.62), bevel_w=0.02, mat_name="Mat_DarkTimber")

    # 4 slightly tilted parchment notes with gold pinheads
    notes = [
        (-0.34, 1.32, 0.08, 0.24, 0.28),
        (0.06, 1.30, -0.06, 0.26, 0.30),
        (0.38, 1.26, 0.05, 0.22, 0.26),
        (-0.16, 0.98, -0.05, 0.28, 0.24),
    ]
    for idx, (nx, nz, tilt, nw, nh) in enumerate(notes):
        make_box(f"Note_{idx}", (nw, 0.02, nh), loc=(nx, -0.09, nz), rot=(0.0, tilt, 0.0), bevel_w=0.005, mat_name="Mat_KnitCream")
        make_uv_sphere(f"Pin_{idx}", radius=0.025, loc=(nx, -0.105, nz + nh * 0.35), mat_name="Mat_Brass")

    # Side bracket + warm lantern
    make_box("Lantern_Bracket", (0.24, 0.06, 0.06), loc=(0.78, 0.0, 1.56), bevel_w=0.015, mat_name="Mat_DarkTimber")
    make_cylinder("SideLantern_Cap", 0.065, 0.06, loc=(0.86, 0.0, 1.46), mat_name="Mat_Brass")
    make_uv_sphere("SideLantern_Glow", radius=0.075, loc=(0.86, 0.0, 1.37), mat_name="Mat_LanternGlow")

    export_fbx(_out("Prop_QuestBoard.fbx"))


# =============================================================================
# 3. Prop_StarJarCase.fbx (~1.35m W x 1.65m H)
# =============================================================================
def build_star_jar_case():
    clear_scene()

    # Cabinet base & side pillars
    make_box("Cabinet_Base", (1.35, 0.56, 0.34), loc=(0.0, 0.0, 0.17), bevel_w=0.035, mat_name="Mat_CocoaWood")
    for sx in (-0.58, 0.58):
        make_box(f"Pillar_{sx}", (0.12, 0.48, 1.12), loc=(sx, 0.0, 0.90), bevel_w=0.025, mat_name="Mat_DarkTimber")
    make_box("Cabinet_Back", (1.24, 0.08, 1.12), loc=(0.0, 0.20, 0.90), bevel_w=0.02, mat_name="Mat_PierPlank")

    # 2 display shelves
    make_box("Shelf_Bottom", (1.16, 0.44, 0.07), loc=(0.0, 0.0, 0.56), bevel_w=0.02, mat_name="Mat_CocoaWood")
    make_box("Shelf_Top", (1.16, 0.44, 0.07), loc=(0.0, 0.0, 1.00), bevel_w=0.02, mat_name="Mat_CocoaWood")

    # Top header & arched sign
    make_box("Cabinet_Roof", (1.42, 0.58, 0.12), loc=(0.0, 0.0, 1.48), bevel_w=0.03, mat_name="Mat_DarkTimber")
    make_box("Header_Sign", (0.96, 0.10, 0.20), loc=(0.0, -0.22, 1.56), bevel_w=0.02, mat_name="Mat_KnitCream")

    # 6 glowing star jars (3 per shelf)
    jar_xs = (-0.34, 0.0, 0.34)
    jar_zs = (0.72, 1.16)
    for row, jz in enumerate(jar_zs):
        for col, jx in enumerate(jar_xs):
            core_mat = "Mat_StarLedgeRing" if (row + col) % 2 == 0 else "Mat_LanternGlow"
            make_cylinder(f"Jar_Body_{row}_{col}", 0.105, 0.22, loc=(jx, -0.02, jz), mat_name=core_mat)
            make_cylinder(f"Jar_Lid_{row}_{col}", 0.085, 0.05, loc=(jx, -0.02, jz + 0.13), mat_name="Mat_Brass")

    export_fbx(_out("Prop_StarJarCase.fbx"))


# =============================================================================
# 4. Prop_Signpost.fbx (~2.1m H)
# =============================================================================
def build_signpost():
    clear_scene()

    make_cylinder("Post_Base", 0.13, 0.16, loc=(0.0, 0.0, 0.08), mat_name="Mat_Cobblestone")
    make_cylinder("Post_Shaft", 0.08, 1.88, loc=(0.0, 0.0, 1.02), mat_name="Mat_DarkTimber")
    make_uv_sphere("Post_Finial", radius=0.11, loc=(0.0, 0.0, 2.02), mat_name="Mat_Brass")

    # 3 beveled arrow boards: Left (-X), Back-Up (+Y), Right (+X)
    boards = [
        ("Board_Left", (-0.30, -0.06, 1.62), (0.0, 0.0, 0.15)),
        ("Board_North", (0.06, 0.28, 1.36), (0.0, 0.0, 1.45)),
        ("Board_Right", (0.30, -0.06, 1.12), (0.0, 0.0, -0.15)),
    ]
    for name, loc, rot in boards:
        make_box(name, (0.68, 0.07, 0.18), loc=loc, rot=rot, bevel_w=0.02, mat_name="Mat_PierPlank")

    export_fbx(_out("Prop_Signpost.fbx"))


# =============================================================================
# 5. Prop_BrassPlaque.fbx (~1.05m H)
# =============================================================================
def build_brass_plaque():
    clear_scene()

    make_box("Pedestal_Base", (0.58, 0.42, 0.20), loc=(0.0, 0.0, 0.10), bevel_w=0.04, mat_name="Mat_Cobblestone")
    make_box("Pedestal_Post", (0.24, 0.20, 0.68), loc=(0.0, 0.0, 0.52), bevel_w=0.03, mat_name="Mat_DarkTimber")
    make_box("Plaque_Backing", (0.58, 0.36, 0.07), loc=(0.0, -0.03, 0.88), rot=(0.45, 0.0, 0.0), bevel_w=0.02, mat_name="Mat_DarkTimber")
    make_box("Plaque_Plate", (0.48, 0.28, 0.05), loc=(0.0, -0.05, 0.90), rot=(0.45, 0.0, 0.0), bevel_w=0.015, mat_name="Mat_Brass")

    export_fbx(_out("Prop_BrassPlaque.fbx"))


if __name__ == "__main__":
    os.makedirs(OUT_DIR, exist_ok=True)
    build_momos_shop()
    build_quest_board()
    build_star_jar_case()
    build_signpost()
    build_brass_plaque()
    print("[build_m3_town_props] Exported all 5 M3 town hub FBX models.")

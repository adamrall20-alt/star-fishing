"""
build_landmarks.py — Blender 5.1.0 (--background) builder for Star Fishing! Landmarks:
  1. Assets/_Project/Art/Models/Prop_Observatory.fbx
  2. Assets/_Project/Art/Models/Prop_Lighthouse.fbx

Matches References/turnaround_landmarks.jpg proportions, silhouette, and cozy chibi style.
Front doorway faces -Y in Blender (so it faces +Z in Unity).
"""
import math
import os
import sys

SCRIPT_DIR = os.path.dirname(os.path.abspath(__file__))
if SCRIPT_DIR not in sys.path:
    sys.path.insert(0, SCRIPT_DIR)

import bpy
import bmesh
from mathutils import Vector, Matrix, Euler

from lib_cozy_mesh import (
    clear_scene,
    assign_mat,
    smooth_shade,
    add_bevel,
    join_objects,
    make_uv_sphere,
    make_cylinder,
    make_box,
    make_lathe,
    export_fbx,
)

PROJECT_ROOT = os.path.abspath(os.path.join(SCRIPT_DIR, "..", ".."))
OUT_DIR = os.path.join(PROJECT_ROOT, "Assets", "_Project", "Art", "Models")


def make_torus_ring(name, major_r, minor_r, z, major_seg=40, minor_seg=14, mat_name=None):
    """Build a smooth horizontal torus ring centered at (0, 0, z)."""
    profile = []
    for i in range(minor_seg + 1):
        ang = 2.0 * math.pi * i / minor_seg
        r = major_r + minor_r * math.cos(ang)
        zz = z + minor_r * math.sin(ang)
        profile.append((r, zz))
    return make_lathe(
        name,
        profile,
        segments=major_seg,
        cap_bottom=False,
        cap_top=False,
        mat_name=mat_name,
    )


def make_cobblestone_ring(prefix, base_r, height, courses=2, stones_per_course=16, mat_name="Mat_Cobblestone",
                          skip_front_door_half_w=0.0):
    """Build a chunky rounded cobblestone foundation ring with solid core + beveled stone courses."""
    objs = []
    # Solid inner stone core with beveled top rim
    core_profile = [
        (base_r - 0.06, 0.0),
        (base_r - 0.02, 0.03),
        (base_r - 0.02, height - 0.04),
        (base_r - 0.06, height),
    ]
    core = make_lathe(f"{prefix}_Core", core_profile, segments=40, cap_bottom=True, cap_top=True, mat_name=mat_name)
    objs.append(core)

    course_h = (height - 0.04) / courses
    for c in range(courses):
        z_mid = 0.02 + (c + 0.5) * course_h
        phase = (math.pi / stones_per_course) if (c % 2 == 1) else 0.0
        arc_len = (2.0 * math.pi * base_r) / stones_per_course
        stone_w = arc_len * 0.88
        stone_h = course_h * 0.88
        stone_d = 0.16
        for i in range(stones_per_course):
            ang = 2.0 * math.pi * i / stones_per_course + phase
            r_center = base_r - 0.055
            x = r_center * math.cos(ang)
            y = r_center * math.sin(ang)
            if skip_front_door_half_w > 0.0 and y < 0.0 and abs(x) < skip_front_door_half_w:
                continue
            # Slight organic variation per stone
            var_r = 0.012 * math.sin(i * 3.7 + c * 2.1)
            stone = make_box(
                f"{prefix}_Stone_{c}_{i}",
                size=(stone_d + var_r, stone_w, stone_h),
                loc=(x, y, z_mid),
                rot=(0.0, 0.0, ang),
                bevel_w=min(0.035, stone_h * 0.28),
                mat_name=mat_name,
            )
            objs.append(stone)
    return objs


def make_arched_door_assembly(prefix, width, straight_h, arch_r, depth, loc_y, z_bottom,
                              frame_w=0.085, mat_door="Mat_CocoaWood", mat_frame="Mat_DarkTimber",
                              mat_knob="Mat_Brass"):
    """
    Build a cozy arched wooden doorway facing -Y, centered at x=0.
    The assembly extends from y = loc_y (front face) to y = loc_y + depth (embedded into wall).
    """
    objs = []
    # Solid backing plate (slightly recessed behind frame)
    back_y = loc_y + depth * 0.5
    # Build arched door leaf as beveled vertical planks
    num_planks = 5
    plank_w = (width - 0.02) / num_planks
    for i in range(num_planks):
        px = -width * 0.5 + 0.01 + (i + 0.5) * plank_w
        # Compute arch height at outer edges of this plank
        dx = abs(px)
        arch_h_at_x = math.sqrt(max(0.0, arch_r * arch_r - dx * dx)) if dx < arch_r else 0.0
        total_h = straight_h + arch_h_at_x
        plank = make_box(
            f"{prefix}_Plank_{i}",
            size=(plank_w - 0.012, depth * 0.55, total_h),
            loc=(px, loc_y + 0.02 + depth * 0.275, z_bottom + total_h * 0.5),
            bevel_w=0.012,
            mat_name=mat_door,
        )
        objs.append(plank)

    # Smooth arched backing slab slightly behind the plank front faces so grooves stay crisp
    bm = bmesh.new()
    arch_segs = 18
    front_y = loc_y + 0.048
    rear_y = loc_y + depth
    pts_2d = [(-width * 0.5, z_bottom), (width * 0.5, z_bottom)]
    for i in range(arch_segs + 1):
        ang = math.pi * i / arch_segs
        pts_2d.append((arch_r * math.cos(ang), z_bottom + straight_h + arch_r * math.sin(ang)))
    # Build front and back faces
    f_verts = [bm.verts.new((x, front_y, z)) for (x, z) in pts_2d]
    b_verts = [bm.verts.new((x, rear_y, z)) for (x, z) in pts_2d]
    bm.faces.new(list(reversed(f_verts)))
    bm.faces.new(b_verts)
    n = len(pts_2d)
    for i in range(n):
        ni = (i + 1) % n
        bm.faces.new((f_verts[i], f_verts[ni], b_verts[ni], b_verts[i]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    mesh = bpy.data.meshes.new(f"{prefix}_DoorCore")
    bm.to_mesh(mesh)
    bm.free()
    core_obj = bpy.data.objects.new(f"{prefix}_DoorCore", mesh)
    bpy.context.collection.objects.link(core_obj)
    smooth_shade(core_obj)
    assign_mat(core_obj, mat_door)
    objs.append(core_obj)

    # Arched timber frame surround (left jamb, right jamb, and curved arch header)
    frame_d = depth + 0.05
    frame_y = loc_y + depth * 0.5 - 0.025
    for side in (-1, 1):
        jamb = make_box(
            f"{prefix}_Jamb_{side}",
            size=(frame_w, frame_d, straight_h + 0.02),
            loc=(side * (width * 0.5 + frame_w * 0.42), frame_y, z_bottom + straight_h * 0.5),
            bevel_w=0.018,
            mat_name=mat_frame,
        )
        objs.append(jamb)

    # Arch ring using bmesh extruded semicircular arch
    bm_a = bmesh.new()
    segs = 20
    r_in = arch_r - 0.01
    r_out = arch_r + frame_w * 0.95
    y0 = loc_y - 0.03
    y1 = loc_y + depth
    rings = []
    for i in range(segs + 1):
        ang = math.pi * i / segs
        ca, sa = math.cos(ang), math.sin(ang)
        z0 = z_bottom + straight_h
        v0 = bm_a.verts.new((r_in * ca, y0, z0 + r_in * sa))
        v1 = bm_a.verts.new((r_out * ca, y0, z0 + r_out * sa))
        v2 = bm_a.verts.new((r_out * ca, y1, z0 + r_out * sa))
        v3 = bm_a.verts.new((r_in * ca, y1, z0 + r_in * sa))
        rings.append((v0, v1, v2, v3))
    for i in range(segs):
        a = rings[i]
        b = rings[i + 1]
        for k in range(4):
            nk = (k + 1) % 4
            bm_a.faces.new((a[k], a[nk], b[nk], b[k]))
    bm_a.faces.new((rings[0][0], rings[0][3], rings[0][2], rings[0][1]))
    bm_a.faces.new((rings[-1][0], rings[-1][1], rings[-1][2], rings[-1][3]))
    bmesh.ops.recalc_face_normals(bm_a, faces=bm_a.faces)
    mesh_a = bpy.data.meshes.new(f"{prefix}_ArchFrame")
    bm_a.to_mesh(mesh_a)
    bm_a.free()
    arch_obj = bpy.data.objects.new(f"{prefix}_ArchFrame", mesh_a)
    bpy.context.collection.objects.link(arch_obj)
    add_bevel(arch_obj, width=0.015, segments=2, apply_now=True)
    assign_mat(arch_obj, mat_frame)
    objs.append(arch_obj)

    # Brass doorknob (right side when facing door from -Y, i.e., +X)
    knob_x = width * 0.28
    knob_z = z_bottom + straight_h * 0.56
    knob_stem = make_cylinder(
        f"{prefix}_KnobStem",
        radius=0.016,
        depth=0.055,
        loc=(knob_x, loc_y + 0.025, knob_z),
        rot=(math.pi * 0.5, 0.0, 0.0),
        vertices=12,
        mat_name=mat_knob,
    )
    knob_ball = make_uv_sphere(
        f"{prefix}_KnobBall",
        radius=0.036,
        loc=(knob_x, loc_y - 0.005, knob_z),
        segments=16,
        rings=10,
        mat_name=mat_knob,
    )
    objs.extend([knob_stem, knob_ball])
    return objs


def make_arched_window_assembly(prefix, angle_rad, wall_r, z_center,
                                width=0.58, straight_h=0.46, frame_w=0.075, depth=0.22):
    """
    Build a warm glowing arched mullioned window centered at angle_rad on a cylinder of radius wall_r.
    Built facing -Y in local space, then rotated to face outward along angle_rad.
    """
    local_objs = []
    arch_r = width * 0.5
    z_bot = -straight_h * 0.5 - arch_r * 0.25

    # Glowing recessed glass pane (arched shape)
    bm_g = bmesh.new()
    segs = 16
    pts = [(-arch_r, z_bot), (arch_r, z_bot)]
    for i in range(segs + 1):
        a = math.pi * i / segs
        pts.append((arch_r * math.cos(a), z_bot + straight_h + arch_r * math.sin(a)))
    y_front = -0.02
    y_back = depth * 0.85
    fv = [bm_g.verts.new((x, y_front, z)) for (x, z) in pts]
    bv = [bm_g.verts.new((x, y_back, z)) for (x, z) in pts]
    bm_g.faces.new(list(reversed(fv)))
    bm_g.faces.new(bv)
    n = len(pts)
    for i in range(n):
        ni = (i + 1) % n
        bm_g.faces.new((fv[i], fv[ni], bv[ni], bv[i]))
    bmesh.ops.recalc_face_normals(bm_g, faces=bm_g.faces)
    m_g = bpy.data.meshes.new(f"{prefix}_Glass")
    bm_g.to_mesh(m_g)
    bm_g.free()
    glass = bpy.data.objects.new(f"{prefix}_Glass", m_g)
    bpy.context.collection.objects.link(glass)
    smooth_shade(glass)
    assign_mat(glass, "Mat_WindowGlow")
    local_objs.append(glass)

    # Arched wooden frame (jambs + arch)
    for side in (-1, 1):
        jamb = make_box(
            f"{prefix}_Jamb_{side}",
            size=(frame_w, depth, straight_h + 0.02),
            loc=(side * (arch_r + frame_w * 0.40), depth * 0.40 - 0.04, z_bot + straight_h * 0.5),
            bevel_w=0.015,
            mat_name="Mat_CocoaWood",
        )
        local_objs.append(jamb)

    bm_a = bmesh.new()
    r_in = arch_r - 0.008
    r_out = arch_r + frame_w * 0.92
    y0 = -0.075
    y1 = depth * 0.85
    rings = []
    for i in range(segs + 1):
        a = math.pi * i / segs
        ca, sa = math.cos(a), math.sin(a)
        z0 = z_bot + straight_h
        rings.append((
            bm_a.verts.new((r_in * ca, y0, z0 + r_in * sa)),
            bm_a.verts.new((r_out * ca, y0, z0 + r_out * sa)),
            bm_a.verts.new((r_out * ca, y1, z0 + r_out * sa)),
            bm_a.verts.new((r_in * ca, y1, z0 + r_in * sa)),
        ))
    for i in range(segs):
        a, b = rings[i], rings[i + 1]
        for k in range(4):
            nk = (k + 1) % 4
            bm_a.faces.new((a[k], a[nk], b[nk], b[k]))
    bm_a.faces.new((rings[0][0], rings[0][3], rings[0][2], rings[0][1]))
    bm_a.faces.new((rings[-1][0], rings[-1][1], rings[-1][2], rings[-1][3]))
    bmesh.ops.recalc_face_normals(bm_a, faces=bm_a.faces)
    m_a = bpy.data.meshes.new(f"{prefix}_Arch")
    bm_a.to_mesh(m_a)
    bm_a.free()
    arch_obj = bpy.data.objects.new(f"{prefix}_Arch", m_a)
    bpy.context.collection.objects.link(arch_obj)
    add_bevel(arch_obj, width=0.012, segments=2, apply_now=True)
    assign_mat(arch_obj, "Mat_CocoaWood")
    local_objs.append(arch_obj)

    # Chunky protruding window sill
    sill = make_box(
        f"{prefix}_Sill",
        size=(width + frame_w * 2.5, depth + 0.08, 0.095),
        loc=(0.0, depth * 0.36 - 0.06, z_bot - 0.03),
        bevel_w=0.02,
        mat_name="Mat_CocoaWood",
    )
    local_objs.append(sill)

    # Cross mullions (1 vertical, 2 horizontal bars like reference)
    v_mul = make_box(
        f"{prefix}_VMul",
        size=(0.042, 0.05, straight_h + arch_r - 0.02),
        loc=(0.0, -0.042, z_bot + (straight_h + arch_r) * 0.5),
        bevel_w=0.008,
        mat_name="Mat_CocoaWood",
    )
    h_mul1 = make_box(
        f"{prefix}_HMul1",
        size=(width, 0.05, 0.042),
        loc=(0.0, -0.042, z_bot + straight_h * 0.55),
        bevel_w=0.008,
        mat_name="Mat_CocoaWood",
    )
    h_mul2 = make_box(
        f"{prefix}_HMul2",
        size=(width * 0.96, 0.05, 0.042),
        loc=(0.0, -0.042, z_bot + straight_h),
        bevel_w=0.008,
        mat_name="Mat_CocoaWood",
    )
    local_objs.extend([v_mul, h_mul1, h_mul2])

    # Transform all local parts from facing -Y to facing outward at angle_rad on wall_r
    # Local -Y rotated by (angle_rad + pi/2) around Z points along (cos(angle_rad), sin(angle_rad), 0)
    rot_z = angle_rad + math.pi * 0.5
    pos = Vector((wall_r * math.cos(angle_rad), wall_r * math.sin(angle_rad), z_center))
    mat_xform = Matrix.Translation(pos) @ Matrix.Rotation(rot_z, 4, "Z")
    for o in local_objs:
        o.matrix_world = mat_xform @ o.matrix_world
        bpy.context.view_layer.objects.active = o
        o.select_set(True)
        bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
        o.select_set(False)
    return local_objs


def build_observatory():
    """Build Prop_Observatory.fbx (~4.2m tall, base radius ~1.85m, front facing -Y)."""
    clear_scene()
    parts = []

    wall_r = 1.72
    found_h = 0.52
    wall_top_z = 2.38
    cornice_bot_z = 2.35
    cornice_top_z = 2.58
    dome_base_z = 2.55
    dome_r = 1.80
    dome_h = 1.54  # dome crown at z = 4.09m

    # 1. Chunky cobblestone foundation ring + 2 cozy entry steps
    parts.extend(make_cobblestone_ring("Obs_Found", base_r=1.86, height=found_h, courses=2, stones_per_course=18))

    # 2 stone entry steps in front (-Y) + porch post stone plinths
    step_upper = make_box(
        "Obs_StepUpper",
        size=(1.42, 0.72, 0.34),
        loc=(0.0, -1.94, 0.17),
        bevel_w=0.035,
        mat_name="Mat_Cobblestone",
    )
    step_lower = make_box(
        "Obs_StepLower",
        size=(1.18, 0.36, 0.17),
        loc=(0.0, -2.36, 0.085),
        bevel_w=0.03,
        mat_name="Mat_Cobblestone",
    )
    parts.extend([step_upper, step_lower])
    for side in (-1, 1):
        plinth = make_box(
            f"Obs_PorchPlinth_{side}",
            size=(0.28, 0.28, 0.36),
            loc=(side * 0.68, -2.22, 0.18),
            bevel_w=0.03,
            mat_name="Mat_Cobblestone",
        )
        parts.append(plinth)

    # 2. Warm cream stucco cylindrical wall
    stucco_profile = [
        (wall_r, found_h - 0.02),
        (wall_r, wall_top_z + 0.02),
    ]
    stucco_wall = make_lathe("Obs_StuccoWall", stucco_profile, segments=48, cap_bottom=True, cap_top=True,
                             mat_name="Mat_StuccoCream")
    parts.append(stucco_wall)

    # 3. Recessed/framing dark-timber vertical posts + diagonal corner braces + cornice ring
    # 4 corner posts at 45°, 135°, 225°, 315° framing the 4 cardinal bays (Front, Right, Rear, Left)
    post_angles_deg = [45.0, 135.0, 225.0, 315.0]
    post_h = wall_top_z - found_h + 0.04
    post_z = found_h + post_h * 0.5 - 0.02
    for idx, deg in enumerate(post_angles_deg):
        ang = math.radians(deg)
        px = (wall_r + 0.02) * math.cos(ang)
        py = (wall_r + 0.02) * math.sin(ang)
        post = make_box(
            f"Obs_WallPost_{idx}",
            size=(0.14, 0.16, post_h),
            loc=(px, py, post_z),
            rot=(0.0, 0.0, ang),
            bevel_w=0.018,
            mat_name="Mat_DarkTimber",
        )
        parts.append(post)

        # Diagonal corner braces flanking each post under the cornice
        for b_side in (-1, 1):
            b_ang = ang + b_side * math.radians(7.5)
            bx = (wall_r + 0.015) * math.cos(b_ang)
            by = (wall_r + 0.015) * math.sin(b_ang)
            brace = make_box(
                f"Obs_Brace_{idx}_{b_side}",
                size=(0.11, 0.46, 0.11),
                loc=(bx, by, wall_top_z - 0.18),
                rot=(b_side * math.radians(42.0), 0.0, b_ang),
                bevel_w=0.015,
                mat_name="Mat_DarkTimber",
            )
            parts.append(brace)

    # Chunky protruding circular timber cornice ring under the dome
    cornice_profile = [
        (wall_r - 0.04, cornice_bot_z),
        (1.94, cornice_bot_z),
        (1.98, cornice_bot_z + 0.03),
        (1.98, cornice_top_z - 0.03),
        (1.94, cornice_top_z),
        (dome_r - 0.05, cornice_top_z),
    ]
    cornice = make_lathe("Obs_CorniceRing", cornice_profile, segments=48, cap_bottom=True, cap_top=True,
                         mat_name="Mat_DarkTimber")
    parts.append(cornice)

    # 4. Cute arched wooden front door (-Y) + Gabled timber porch + Hanging brass lantern
    parts.extend(
        make_arched_door_assembly(
            "Obs_Door",
            width=0.78,
            straight_h=0.80,
            arch_r=0.39,
            depth=0.28,
            loc_y=-1.78,
            z_bottom=0.34,
            frame_w=0.09,
        )
    )

    # Porch posts
    porch_y = -2.22
    porch_x = 0.68
    porch_eave_z = 1.62
    porch_peak_z = 2.12
    for side in (-1, 1):
        p_post = make_box(
            f"Obs_PorchPost_{side}",
            size=(0.14, 0.14, porch_eave_z - 0.34),
            loc=(side * porch_x, porch_y, 0.34 + (porch_eave_z - 0.34) * 0.5),
            bevel_w=0.018,
            mat_name="Mat_DarkTimber",
        )
        # Horizontal side tie beam from porch post back into main wall
        p_tie = make_box(
            f"Obs_PorchTie_{side}",
            size=(0.12, 0.68, 0.12),
            loc=(side * porch_x, porch_y + 0.32, porch_eave_z - 0.06),
            bevel_w=0.015,
            mat_name="Mat_DarkTimber",
        )
        parts.extend([p_post, p_tie])

    # Porch gable front header beam + triangular infill + pitched roof slabs + shingles
    porch_depth = 0.86
    porch_mid_y = -1.94
    # Triangular gable infill (stucco/wood backing)
    bm_g = bmesh.new()
    y_f = porch_y - 0.02
    y_b = -1.52
    g_pts = [(-porch_x - 0.02, porch_eave_z), (porch_x + 0.02, porch_eave_z), (0.0, porch_peak_z)]
    fv = [bm_g.verts.new((x, y_f, z)) for (x, z) in g_pts]
    bv = [bm_g.verts.new((x, y_b, z)) for (x, z) in g_pts]
    bm_g.faces.new(list(reversed(fv)))
    bm_g.faces.new(bv)
    for i in range(3):
        ni = (i + 1) % 3
        bm_g.faces.new((fv[i], fv[ni], bv[ni], bv[i]))
    bmesh.ops.recalc_face_normals(bm_g, faces=bm_g.faces)
    m_g = bpy.data.meshes.new("Obs_PorchGableFill")
    bm_g.to_mesh(m_g)
    bm_g.free()
    gable_fill = bpy.data.objects.new("Obs_PorchGableFill", m_g)
    bpy.context.collection.objects.link(gable_fill)
    smooth_shade(gable_fill)
    assign_mat(gable_fill, "Mat_CocoaWood")
    parts.append(gable_fill)

    # Pitched porch roof panels + front bargeboards + shingled rows
    dx_roof = porch_x + 0.24
    dz_roof = porch_peak_z - (porch_eave_z - 0.14)
    slope_len = math.hypot(dx_roof, dz_roof)
    slope_ang = math.atan2(dz_roof, dx_roof)
    for side in (-1, 1):
        cx = side * (dx_roof * 0.5)
        cz = porch_peak_z - dz_roof * 0.5 + 0.05
        # Main roof board
        slab = make_box(
            f"Obs_PorchRoof_{side}",
            size=(slope_len + 0.06, porch_depth, 0.09),
            loc=(cx, porch_mid_y, cz),
            rot=(0.0, side * slope_ang, 0.0),
            bevel_w=0.018,
            mat_name="Mat_PierPlank",
        )
        parts.append(slab)

        # Front dark-timber bargeboard trim
        barge = make_box(
            f"Obs_PorchBarge_{side}",
            size=(slope_len + 0.08, 0.11, 0.12),
            loc=(cx, porch_y - 0.10, cz - 0.03),
            rot=(0.0, side * slope_ang, 0.0),
            bevel_w=0.018,
            mat_name="Mat_DarkTimber",
        )
        parts.append(barge)

        # 3 overlapping terracotta/plank shingle courses per side for rich diorama detail
        for row in range(3):
            t = (row + 0.5) / 3.0
            sx = side * (t * dx_roof)
            sz = porch_peak_z - t * dz_roof + 0.095
            shingle = make_box(
                f"Obs_PorchShingle_{side}_{row}",
                size=(slope_len / 3.0 + 0.04, porch_depth - 0.04, 0.045),
                loc=(sx, porch_mid_y, sz),
                rot=(0.0, side * (slope_ang - 0.06), 0.0),
                bevel_w=0.012,
                mat_name="Mat_Terracotta",
            )
            parts.append(shingle)

    # Ridge cap beam on porch roof
    ridge = make_box(
        "Obs_PorchRidge",
        size=(0.14, porch_depth + 0.06, 0.10),
        loc=(0.0, porch_mid_y, porch_peak_z + 0.09),
        bevel_w=0.025,
        mat_name="Mat_DarkTimber",
    )
    parts.append(ridge)

    # Hanging glowing brass porch lantern under the gable peak
    lant_y = porch_y - 0.04
    lant_z = porch_peak_z - 0.34
    parts.append(make_cylinder("Obs_LanternChain", radius=0.015, depth=0.16,
                               loc=(0.0, lant_y, lant_z + 0.16), vertices=10, mat_name="Mat_Brass"))
    parts.append(make_lathe(
        "Obs_LanternCap",
        [(0.11, lant_z + 0.07), (0.08, lant_z + 0.11), (0.025, lant_z + 0.135)],
        segments=8, loc=(0.0, lant_y, 0.0), mat_name="Mat_Brass",
    ))
    parts.append(make_cylinder("Obs_LanternGlass", radius=0.072, depth=0.15,
                               loc=(0.0, lant_y, lant_z - 0.005), vertices=8, mat_name="Mat_LanternGlow"))
    parts.append(make_lathe(
        "Obs_LanternBase",
        [(0.025, lant_z - 0.12), (0.09, lant_z - 0.095), (0.095, lant_z - 0.075)],
        segments=8, loc=(0.0, lant_y, 0.0), mat_name="Mat_Brass",
    ))
    for i in range(4):
        a = math.radians(45.0 + 90.0 * i)
        parts.append(make_cylinder(
            f"Obs_LanternStrut_{i}",
            radius=0.010,
            depth=0.16,
            loc=(0.076 * math.cos(a), lant_y + 0.076 * math.sin(a), lant_z - 0.005),
            vertices=8,
            mat_name="Mat_Brass",
        ))

    # 5. Three warm glowing arched mullioned windows (Right 0°, Rear 90°, Left 180°)
    for w_name, deg in (("Right", 0.0), ("Rear", 90.0), ("Left", 180.0)):
        parts.extend(
            make_arched_window_assembly(
                f"Obs_Win_{w_name}",
                angle_rad=math.radians(deg),
                wall_r=wall_r,
                z_center=1.38,
                width=0.58,
                straight_h=0.46,
                frame_w=0.075,
                depth=0.22,
            )
        )

    # 6. Ribbed Copper-Brown Dome with Real Recessed Front-Upward Telescope Slot
    # Build dome shell as a custom bmesh hemisphere where faces inside the front-upper slot
    # are recessed inward to form a real dark cavity — ZERO clipping!
    slot_half_x = 0.44
    slot_z_min = dome_base_z + 0.24
    slot_z_max = dome_base_z + dome_h - 0.06

    bm_dome = bmesh.new()
    u_segs = 48  # azimuth
    v_segs = 20  # elevation 0..pi/2
    grid = []
    for iv in range(v_segs + 1):
        phi = (math.pi * 0.5) * (iv / v_segs)
        r_ring = dome_r * math.cos(phi)
        z_ring = dome_base_z + dome_h * math.sin(phi)
        row = []
        for iu in range(u_segs):
            theta = 2.0 * math.pi * iu / u_segs
            x = r_ring * math.cos(theta)
            y = r_ring * math.sin(theta)
            row.append(bm_dome.verts.new((x, y, z_ring)))
        grid.append(row)

    # Create outer dome faces, skipping the front-upper slot opening
    for iv in range(v_segs):
        for iu in range(u_segs):
            niu = (iu + 1) % u_segs
            v00 = grid[iv][iu]
            v10 = grid[iv][niu]
            v11 = grid[iv + 1][niu]
            v01 = grid[iv + 1][iu]
            center = (v00.co + v10.co + v11.co + v01.co) * 0.25
            in_slot = (
                center.y < -0.05
                and abs(center.x) < slot_half_x
                and center.z > slot_z_min
                and center.z < slot_z_max
            )
            if not in_slot:
                bm_dome.faces.new((v00, v10, v11, v01))

    # Close bottom of dome
    c_bot = bm_dome.verts.new((0.0, 0.0, dome_base_z))
    for iu in range(u_segs):
        niu = (iu + 1) % u_segs
        bm_dome.faces.new((c_bot, grid[0][niu], grid[0][iu]))

    bmesh.ops.recalc_face_normals(bm_dome, faces=bm_dome.faces)
    m_dome = bpy.data.meshes.new("Obs_DomeShell")
    bm_dome.to_mesh(m_dome)
    bm_dome.free()
    dome_obj = bpy.data.objects.new("Obs_DomeShell", m_dome)
    bpy.context.collection.objects.link(dome_obj)
    # Give the dome shell real thickness with Solidify so the slot edges have clean depth
    sol = dome_obj.modifiers.new(name="Solidify", type="SOLIDIFY")
    sol.thickness = 0.14
    sol.offset = -1.0
    bpy.context.view_layer.objects.active = dome_obj
    dome_obj.select_set(True)
    bpy.ops.object.modifier_apply(modifier=sol.name)
    dome_obj.select_set(False)
    smooth_shade(dome_obj)
    assign_mat(dome_obj, "Mat_DomeCopper")
    parts.append(dome_obj)

    # Dark recessed inner dome cavity behind the slot (slightly smaller hemisphere)
    inner_dome = make_uv_sphere(
        "Obs_DomeInnerCavity",
        radius=1.0,
        loc=(0.0, 0.0, dome_base_z),
        scale=(dome_r - 0.18, dome_r - 0.18, dome_h - 0.16),
        segments=28,
        rings=16,
        mat_name="Mat_DarkTimber",
    )
    # Trim lower half of inner_dome below local z = 0.0 (which is world dome_base_z)
    bm_in = bmesh.new()
    bm_in.from_mesh(inner_dome.data)
    for v in list(bm_in.verts):
        if v.co.z < 0.0:
            v.co.z = 0.0
    bm_in.to_mesh(inner_dome.data)
    bm_in.free()
    smooth_shade(inner_dome)
    parts.append(inner_dome)

    # 8 smooth raised dome ribs (skipping front slot azimuth around -90°)
    rib_angles_deg = [-50.0, -20.0, 15.0, 50.0, 90.0, 130.0, 165.0, 200.0, 230.0]
    for idx, deg in enumerate(rib_angles_deg):
        ang = math.radians(deg)
        bm_r = bmesh.new()
        steps = 18
        rib_w = 0.055
        rib_t = 0.055
        rings = []
        for s in range(steps + 1):
            phi = (math.pi * 0.48) * (s / steps)
            rr = dome_r * math.cos(phi)
            zz = dome_base_z + dome_h * math.sin(phi)
            # Outward normal on ellipsoid
            nx = math.cos(phi) * math.cos(ang)
            ny = math.cos(phi) * math.sin(ang)
            nz = math.sin(phi) * (dome_r / dome_h)
            n_vec = Vector((nx, ny, nz)).normalized()
            t_vec = Vector((-math.sin(ang), math.cos(ang), 0.0)).normalized()
            base_p = Vector((rr * math.cos(ang), rr * math.sin(ang), zz))
            p0 = base_p - t_vec * rib_w - n_vec * 0.02
            p1 = base_p + t_vec * rib_w - n_vec * 0.02
            p2 = base_p + t_vec * (rib_w * 0.65) + n_vec * rib_t
            p3 = base_p - t_vec * (rib_w * 0.65) + n_vec * rib_t
            rings.append([bm_r.verts.new(p) for p in (p0, p1, p2, p3)])
        for s in range(steps):
            a, b = rings[s], rings[s + 1]
            for k in range(4):
                nk = (k + 1) % 4
                bm_r.faces.new((a[k], a[nk], b[nk], b[k]))
        bm_r.faces.new(list(reversed(rings[0])))
        bm_r.faces.new(rings[-1])
        bmesh.ops.recalc_face_normals(bm_r, faces=bm_r.faces)
        m_r = bpy.data.meshes.new(f"Obs_DomeRib_{idx}")
        bm_r.to_mesh(m_r)
        bm_r.free()
        rib_obj = bpy.data.objects.new(f"Obs_DomeRib_{idx}", m_r)
        bpy.context.collection.objects.link(rib_obj)
        smooth_shade(rib_obj)
        assign_mat(rib_obj, "Mat_DarkTimber")
        parts.append(rib_obj)

    # Chunky curved slot frame rails (left & right vertical-curved cheeks + bottom sill)
    for side in (-1, 1):
        bm_f = bmesh.new()
        steps = 16
        rings = []
        fx = side * (slot_half_x + 0.02)
        for s in range(steps + 1):
            t = s / steps
            phi = math.radians(10.0 + 70.0 * t)
            r_at_phi = dome_r * math.cos(phi)
            z_at_phi = dome_base_z + dome_h * math.sin(phi)
            if abs(fx) >= r_at_phi - 0.05:
                continue
            fy = -math.sqrt(max(0.01, r_at_phi * r_at_phi - fx * fx))
            n_vec = Vector((fx / dome_r, fy / dome_r, (z_at_phi - dome_base_z) / dome_h)).normalized()
            p_base = Vector((fx, fy, z_at_phi))
            w = 0.075
            h_out = 0.095
            h_in = 0.14
            v0 = bm_f.verts.new(p_base + Vector((-w, 0, 0)) - n_vec * h_in)
            v1 = bm_f.verts.new(p_base + Vector((w, 0, 0)) - n_vec * h_in)
            v2 = bm_f.verts.new(p_base + Vector((w * 0.85, 0, 0)) + n_vec * h_out)
            v3 = bm_f.verts.new(p_base + Vector((-w * 0.85, 0, 0)) + n_vec * h_out)
            rings.append((v0, v1, v2, v3))
        for s in range(len(rings) - 1):
            a, b = rings[s], rings[s + 1]
            for k in range(4):
                nk = (k + 1) % 4
                bm_f.faces.new((a[k], a[nk], b[nk], b[k]))
        if rings:
            bm_f.faces.new(list(reversed(rings[0])))
            bm_f.faces.new(rings[-1])
        bmesh.ops.recalc_face_normals(bm_f, faces=bm_f.faces)
        m_f = bpy.data.meshes.new(f"Obs_SlotCheek_{side}")
        bm_f.to_mesh(m_f)
        bm_f.free()
        cheek = bpy.data.objects.new(f"Obs_SlotCheek_{side}", m_f)
        bpy.context.collection.objects.link(cheek)
        add_bevel(cheek, width=0.015, segments=2, apply_now=True)
        assign_mat(cheek, "Mat_CocoaWood")
        parts.append(cheek)

    # Bottom sill of telescope slot
    sill_phi = math.radians(10.0)
    sill_y = -dome_r * math.cos(sill_phi)
    sill_z = dome_base_z + dome_h * math.sin(sill_phi)
    slot_sill = make_box(
        "Obs_SlotSill",
        size=(slot_half_x * 2.0 + 0.16, 0.24, 0.13),
        loc=(0.0, sill_y + 0.04, sill_z),
        bevel_w=0.025,
        mat_name="Mat_CocoaWood",
    )
    parts.append(slot_sill)

    # 7. Chunky Brass-Rimmed Telescope emerging cleanly at 35° elevation facing -Y
    # Local +Z tilted by +55° around X points along (0, -sin(55°), cos(55°)) = (0, -0.819, +0.574) => 35° elevation!
    tele_origin = Vector((0.0, -0.72, 3.18))
    tele_rot = (math.radians(55.0), 0.0, 0.0)

    # Main wooden telescope barrel (2 tapered stages)
    barrel_profile = [
        (0.20, -0.25),
        (0.22, 0.25),
        (0.27, 0.28),
        (0.30, 0.92),
    ]
    tele_barrel = make_lathe(
        "Obs_TeleBarrel",
        barrel_profile,
        segments=28,
        loc=tele_origin,
        rot=tele_rot,
        cap_bottom=True,
        cap_top=True,
        mat_name="Mat_CocoaWood",
    )
    parts.append(tele_barrel)

    # Brass mid collar ring
    mid_ring_profile = [
        (0.24, 0.22),
        (0.295, 0.24),
        (0.295, 0.34),
        (0.24, 0.36),
    ]
    parts.append(make_lathe(
        "Obs_TeleMidRing",
        mid_ring_profile,
        segments=28,
        loc=tele_origin,
        rot=tele_rot,
        cap_bottom=False,
        cap_top=False,
        mat_name="Mat_Brass",
    ))

    # Chunky flared brass front lens hood/collar
    collar_profile = [
        (0.29, 0.88),
        (0.37, 0.92),
        (0.40, 0.96),
        (0.40, 1.24),
        (0.36, 1.28),
        (0.30, 1.28),
        (0.28, 1.16),
    ]
    parts.append(make_lathe(
        "Obs_TeleBrassCollar",
        collar_profile,
        segments=32,
        loc=tele_origin,
        rot=tele_rot,
        cap_bottom=False,
        cap_top=False,
        mat_name="Mat_Brass",
    ))

    # Dark recessed glass lens inside the brass hood (curved meniscus)
    lens_profile = [
        (0.285, 1.14),
        (0.22, 1.18),
        (0.11, 1.20),
        (0.005, 1.208),
    ]
    parts.append(make_lathe(
        "Obs_TeleLens",
        lens_profile,
        segments=28,
        loc=tele_origin,
        rot=tele_rot,
        cap_bottom=False,
        cap_top=True,
        mat_name="Mat_DarkTimber",
    ))

    # Join everything into a single clean Prop_Observatory mesh with pivot at (0, 0, 0)
    join_objects(parts, "Prop_Observatory", pivot_world=(0.0, 0.0, 0.0))

    out_path = os.path.join(OUT_DIR, "Prop_Observatory.fbx")
    export_fbx(out_path)


def make_porthole_window(prefix, angle_rad, tower_r, z_center, tilt_rad, radius=0.25):
    """Build a cozy round glowing porthole window tilted cleanly to match the lighthouse taper."""
    local_objs = []
    # Circular wooden bezel ring (built facing -Y in local space)
    bezel = make_torus_ring(
        f"{prefix}_Bezel",
        major_r=radius,
        minor_r=0.062,
        z=0.0,
        major_seg=28,
        minor_seg=12,
        mat_name="Mat_CocoaWood",
    )
    bezel.rotation_euler = Euler((math.pi * 0.5, 0.0, 0.0), "XYZ")
    bpy.context.view_layer.objects.active = bezel
    bezel.select_set(True)
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
    bezel.select_set(False)
    local_objs.append(bezel)

    # Outer cylindrical housing sleeve embedding into tower wall (behind the glass, no gaps!)
    sleeve = make_cylinder(
        f"{prefix}_Sleeve",
        radius=radius + 0.045,
        depth=0.20,
        loc=(0.0, 0.12, 0.0),
        rot=(math.pi * 0.5, 0.0, 0.0),
        vertices=28,
        mat_name="Mat_CocoaWood",
    )
    local_objs.append(sleeve)

    # Recessed glowing glass disc clearly in front of the backing sleeve
    glass = make_cylinder(
        f"{prefix}_Glass",
        radius=radius - 0.015,
        depth=0.05,
        loc=(0.0, -0.005, 0.0),
        rot=(math.pi * 0.5, 0.0, 0.0),
        vertices=28,
        mat_name="Mat_WindowGlow",
    )
    local_objs.append(glass)

    # Cross mullions (+) cleanly in front of the glass
    v_bar = make_box(
        f"{prefix}_VMul",
        size=(0.045, 0.045, radius * 1.92),
        loc=(0.0, -0.038, 0.0),
        bevel_w=0.008,
        mat_name="Mat_CocoaWood",
    )
    h_bar = make_box(
        f"{prefix}_HMul",
        size=(radius * 1.92, 0.045, 0.045),
        loc=(0.0, -0.038, 0.0),
        bevel_w=0.008,
        mat_name="Mat_CocoaWood",
    )
    local_objs.extend([v_bar, h_bar])

    # Transform to tower surface at angle_rad, tilting slightly upward to match tower taper
    rot_z = angle_rad + math.pi * 0.5
    pos = Vector((tower_r * math.cos(angle_rad), tower_r * math.sin(angle_rad), z_center))
    mat_xform = (
        Matrix.Translation(pos)
        @ Matrix.Rotation(rot_z, 4, "Z")
        @ Matrix.Rotation(tilt_rad, 4, "X")
    )
    for o in local_objs:
        o.matrix_world = mat_xform @ o.matrix_world
        bpy.context.view_layer.objects.active = o
        o.select_set(True)
        bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
        o.select_set(False)
    return local_objs


def build_lighthouse():
    """Build Prop_Lighthouse.fbx (~5.8m tall, base radius ~1.38m, front facing -Y)."""
    clear_scene()
    parts = []

    found_h = 0.50
    tower_z0 = 0.48
    tower_z1 = 3.56
    r_bot = 1.24
    r_top = 0.94

    def tower_radius_at(z):
        t = (z - tower_z0) / (tower_z1 - tower_z0)
        return r_bot + (r_top - r_bot) * t

    tower_tilt = math.atan2(r_bot - r_top, tower_z1 - tower_z0)

    # 1. Chunky rounded cobblestone foundation ring + stone entry step
    parts.extend(make_cobblestone_ring("Lh_Found", base_r=1.38, height=found_h, courses=2, stones_per_course=16,
                                       skip_front_door_half_w=0.45))
    entry_step = make_box(
        "Lh_EntryStep",
        size=(0.94, 0.50, 0.18),
        loc=(0.0, -1.48, 0.09),
        bevel_w=0.032,
        mat_name="Mat_Cobblestone",
    )
    parts.append(entry_step)

    # 2. Stout tapered tower with 4 crisp alternating horizontal bands + top corbel collar
    # Contiguous lathe segments sharing exact (r, z) endpoints -> ZERO z-fighting or overlapping shells!
    band_z = [
        (0.48, 1.16, "Mat_Terracotta"),
        (1.16, 1.84, "Mat_StuccoCream"),
        (1.84, 2.52, "Mat_Terracotta"),
        (2.52, 3.22, "Mat_StuccoCream"),
        (3.22, 3.56, "Mat_Terracotta"),
    ]
    for idx, (z0, z1, mat_name) in enumerate(band_z):
        r0 = tower_radius_at(z0)
        r1 = tower_radius_at(z1)
        prof = [
            (r0, z0),
            (r0 + (r1 - r0) * 0.5, (z0 + z1) * 0.5),
            (r1, z1),
        ]
        seg = make_lathe(
            f"Lh_TowerBand_{idx}",
            prof,
            segments=44,
            cap_bottom=(idx == 0),
            cap_top=(idx == len(band_z) - 1),
            mat_name=mat_name,
        )
        parts.append(seg)

    # 3. Cute arched wooden front doorway (-Y) cleanly seated against lower tower band
    parts.extend(
        make_arched_door_assembly(
            "Lh_Door",
            width=0.64,
            straight_h=0.68,
            arch_r=0.32,
            depth=0.38,
            loc_y=-1.41,
            z_bottom=0.18,
            frame_w=0.08,
        )
    )

    # 4. Two warm glowing round porthole windows on upper-mid tower (Front -90° and Right 0°)
    porthole_z = 2.48
    porthole_r = tower_radius_at(porthole_z)
    for p_name, deg in (("Front", -90.0), ("Right", 0.0)):
        parts.extend(
            make_porthole_window(
                f"Lh_Porthole_{p_name}",
                angle_rad=math.radians(deg),
                tower_r=porthole_r,
                z_center=porthole_z,
                tilt_rad=tower_tilt,
                radius=0.24,
            )
        )

    # 5. Chunky circular wooden gallery balcony deck + supportive corbel ring + 12 posts + handrail
    deck_z0 = 3.54
    deck_z1 = 3.80
    deck_r = 1.34

    # 12 wooden corbel brackets under the balcony deck
    num_posts = 12
    for i in range(num_posts):
        ang = 2.0 * math.pi * i / num_posts
        cx = 1.06 * math.cos(ang)
        cy = 1.06 * math.sin(ang)
        corbel = make_box(
            f"Lh_Corbel_{i}",
            size=(0.34, 0.14, 0.24),
            loc=(cx, cy, deck_z0 - 0.08),
            rot=(0.0, math.radians(-28.0), ang),
            bevel_w=0.02,
            mat_name="Mat_CocoaWood",
        )
        parts.append(corbel)

    # Balcony deck slab (beveled lathe)
    deck_profile = [
        (r_top - 0.04, deck_z0),
        (deck_r - 0.05, deck_z0),
        (deck_r, deck_z0 + 0.04),
        (deck_r, deck_z1 - 0.04),
        (deck_r - 0.05, deck_z1),
        (0.70, deck_z1),
    ]
    parts.append(make_lathe("Lh_BalconyDeck", deck_profile, segments=48, cap_bottom=True, cap_top=True,
                            mat_name="Mat_CocoaWood"))

    # 12 rounded railing posts with cute ball finials + smooth circular dark-timber handrail
    rail_r = 1.22
    post_h = 0.56
    post_z_mid = deck_z1 + post_h * 0.5 - 0.02
    for i in range(num_posts):
        ang = 2.0 * math.pi * i / num_posts
        px = rail_r * math.cos(ang)
        py = rail_r * math.sin(ang)
        post = make_cylinder(
            f"Lh_RailPost_{i}",
            radius=0.052,
            depth=post_h,
            loc=(px, py, post_z_mid),
            vertices=14,
            bevel_w=0.01,
            mat_name="Mat_CocoaWood",
        )
        ball = make_uv_sphere(
            f"Lh_RailPostCap_{i}",
            radius=0.068,
            loc=(px, py, deck_z1 + post_h + 0.01),
            segments=14,
            rings=10,
            mat_name="Mat_CocoaWood",
        )
        parts.extend([post, ball])

    # Smooth circular wooden handrail
    parts.append(make_torus_ring("Lh_HandrailTop", major_r=rail_r, minor_r=0.052,
                                 z=deck_z1 + post_h - 0.09, major_seg=48, minor_seg=14,
                                 mat_name="Mat_DarkTimber"))
    parts.append(make_torus_ring("Lh_HandrailLow", major_r=rail_r, minor_r=0.036,
                                 z=deck_z1 + 0.14, major_seg=48, minor_seg=12,
                                 mat_name="Mat_DarkTimber"))

    # 6. Glowing warm glass lantern room + 6 slender timber mullions + top/bottom rings
    lantern_z0 = deck_z1
    lantern_z1 = 4.74
    # Bottom collar ring
    parts.append(make_lathe(
        "Lh_LanternBotRing",
        [(0.86, lantern_z0), (0.88, lantern_z0 + 0.03), (0.88, lantern_z0 + 0.11), (0.82, lantern_z0 + 0.14)],
        segments=36, cap_bottom=True, cap_top=True, mat_name="Mat_DarkTimber",
    ))
    # Glowing glass cylinder
    parts.append(make_cylinder(
        "Lh_LanternGlass",
        radius=0.76,
        depth=(lantern_z1 - lantern_z0 - 0.14),
        loc=(0.0, 0.0, (lantern_z0 + lantern_z1) * 0.5),
        vertices=36,
        mat_name="Mat_LanternGlow",
    ))
    # 6 slender vertical timber mullions
    for i in range(6):
        ang = 2.0 * math.pi * i / 6.0 + math.radians(30.0)
        mx = 0.785 * math.cos(ang)
        my = 0.785 * math.sin(ang)
        parts.append(make_cylinder(
            f"Lh_LanternMullion_{i}",
            radius=0.042,
            depth=(lantern_z1 - lantern_z0 - 0.08),
            loc=(mx, my, (lantern_z0 + lantern_z1) * 0.5),
            vertices=12,
            mat_name="Mat_DarkTimber",
        ))
    # Top collar ring under roof eave
    parts.append(make_lathe(
        "Lh_LanternTopRing",
        [(0.82, lantern_z1 - 0.06), (0.90, lantern_z1 - 0.04), (0.90, lantern_z1 + 0.04), (0.84, lantern_z1 + 0.06)],
        segments=36, cap_bottom=True, cap_top=True, mat_name="Mat_DarkTimber",
    ))

    # 7. Charming flared bell/conical terracotta roof + brass ball finial
    roof_profile = [
        (0.84, 4.74),
        (1.12, 4.77),
        (1.16, 4.82),
        (1.11, 4.88),
        (0.92, 4.98),
        (0.75, 5.10),
        (0.60, 5.24),
        (0.45, 5.38),
        (0.28, 5.50),
        (0.14, 5.56),
        (0.06, 5.58),
    ]
    parts.append(make_lathe("Lh_BellRoof", roof_profile, segments=48, cap_bottom=True, cap_top=True,
                            mat_name="Mat_Terracotta"))

    # Small brass collar + brass ball finial at z ~ 5.80m
    finial_collar = make_lathe(
        "Lh_FinialCollar",
        [(0.15, 5.54), (0.16, 5.58), (0.10, 5.62)],
        segments=24, cap_bottom=True, cap_top=True, mat_name="Mat_Brass",
    )
    finial_ball = make_uv_sphere(
        "Lh_FinialBall",
        radius=0.135,
        loc=(0.0, 0.0, 5.68),
        segments=24,
        rings=16,
        mat_name="Mat_Brass",
    )
    parts.extend([finial_collar, finial_ball])

    # Join everything into a single clean Prop_Lighthouse mesh with pivot at (0, 0, 0)
    join_objects(parts, "Prop_Lighthouse", pivot_world=(0.0, 0.0, 0.0))

    out_path = os.path.join(OUT_DIR, "Prop_Lighthouse.fbx")
    export_fbx(out_path)


if __name__ == "__main__":
    build_observatory()
    build_lighthouse()
    print("[build_landmarks] Done building Prop_Observatory.fbx and Prop_Lighthouse.fbx")

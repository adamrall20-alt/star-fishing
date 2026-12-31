"""
lib_cozy_mesh.py — Shared Blender 5.1.0 Cozy Chibi Diorama Modeling & Anti-Clipping Helpers
for Star Fishing!
"""
import math
import os
import bpy
import bmesh
from mathutils import Vector, Matrix, Euler


# Unified Cozy Chibi Diorama Palette (Linear RGB for Blender Principled BSDF preview,
# while material names match M1SceneBuilder.cs material slots in Unity)
MATERIAL_PREVIEW_COLORS = {
    "Mat_MeadowMoss":    (0.32, 0.56, 0.25, 1.0),
    "Mat_GrassWind":     (0.30, 0.52, 0.22, 1.0),
    "Mat_DeepLeaf":      (0.14, 0.30, 0.18, 1.0),
    "Mat_PineMoss":      (0.22, 0.44, 0.24, 1.0),
    "Mat_CliffSoil":     (0.46, 0.32, 0.24, 1.0),
    "Mat_Cobblestone":   (0.58, 0.54, 0.62, 1.0),
    "Mat_Boulder":       (0.42, 0.40, 0.48, 1.0),
    "Mat_PierPlank":     (0.54, 0.34, 0.20, 1.0),
    "Mat_CocoaWood":     (0.30, 0.17, 0.10, 1.0),
    "Mat_DarkTimber":    (0.20, 0.12, 0.08, 1.0),
    "Mat_Rope":          (0.72, 0.58, 0.36, 1.0),
    "Mat_Brass":         (0.82, 0.60, 0.18, 1.0),
    "Mat_StuccoCream":   (0.86, 0.78, 0.66, 1.0),
    "Mat_Terracotta":    (0.68, 0.18, 0.12, 1.0),
    "Mat_DomeCopper":    (0.38, 0.24, 0.18, 1.0),
    "Mat_BlossomPink":   (0.95, 0.48, 0.68, 1.0),
    "Mat_BlossomLight":  (0.98, 0.68, 0.80, 1.0),
    "Mat_LanternGlow":   (1.00, 0.78, 0.28, 1.0),
    "Mat_WindowGlow":    (1.00, 0.76, 0.30, 1.0),
    "Mat_CloudLavender": (0.76, 0.64, 0.90, 1.0),
    "Mat_CloudPeach":    (0.95, 0.72, 0.78, 1.0),
    # Star-Angler
    "Mat_ChibiSkin":     (0.92, 0.68, 0.52, 1.0),
    "Mat_ChibiHair":     (0.18, 0.10, 0.07, 1.0),
    "Mat_ChibiCheek":    (0.92, 0.38, 0.42, 1.0),
    "Mat_KnitCream":     (0.84, 0.74, 0.58, 1.0),
    "Mat_ChibiCoat":     (0.64, 0.40, 0.20, 1.0),
    "Mat_ChibiDenim":    (0.22, 0.36, 0.54, 1.0),
    "Mat_LeatherBoot":   (0.28, 0.15, 0.09, 1.0),
    "Mat_LeatherSatchel":(0.38, 0.22, 0.12, 1.0),
    "Mat_EyeShine":      (0.98, 0.98, 0.98, 1.0),
}

EMISSIVE_MATERIALS = {"Mat_LanternGlow", "Mat_WindowGlow", "Mat_EyeShine"}


def clear_scene():
    bpy.ops.wm.read_factory_settings(use_empty=True)


def get_or_create_mat(name: str):
    if name in bpy.data.materials:
        return bpy.data.materials[name]
    mat = bpy.data.materials.new(name=name)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    if bsdf:
        col = MATERIAL_PREVIEW_COLORS.get(name, (0.7, 0.7, 0.7, 1.0))
        bsdf.inputs["Base Color"].default_value = col
        bsdf.inputs["Roughness"].default_value = 0.78 if name not in ("Mat_Brass", "Mat_EyeShine") else 0.25
        if name == "Mat_Brass":
            bsdf.inputs["Metallic"].default_value = 0.75
        if name in EMISSIVE_MATERIALS:
            if "Emission Color" in bsdf.inputs:
                bsdf.inputs["Emission Color"].default_value = col
            if "Emission Strength" in bsdf.inputs:
                bsdf.inputs["Emission Strength"].default_value = 2.4 if name != "Mat_EyeShine" else 0.6
    return mat


def assign_mat(obj, mat_name: str):
    mat = get_or_create_mat(mat_name)
    if obj.data.materials:
        obj.data.materials[0] = mat
    else:
        obj.data.materials.append(mat)


def smooth_shade(obj):
    if obj.type != "MESH":
        return
    for poly in obj.data.polygons:
        poly.use_smooth = True


def apply_all_modifiers(obj):
    bpy.context.view_layer.objects.active = obj
    obj.select_set(True)
    for mod in list(obj.modifiers):
        try:
            bpy.ops.object.modifier_apply(modifier=mod.name)
        except Exception:
            pass
    obj.select_set(False)


def add_subsurf(obj, levels=2, apply_now=True):
    mod = obj.modifiers.new(name="Subsurf", type="SUBSURF")
    mod.levels = levels
    mod.render_levels = levels
    if apply_now:
        apply_all_modifiers(obj)
    smooth_shade(obj)
    return obj


def add_bevel(obj, width=0.02, segments=2, apply_now=True):
    mod = obj.modifiers.new(name="Bevel", type="BEVEL")
    mod.width = width
    mod.segments = segments
    mod.limit_method = "ANGLE"
    mod.angle_limit = math.radians(30.0)
    if apply_now:
        apply_all_modifiers(obj)
    smooth_shade(obj)
    return obj


def finalize_mesh(obj, uv_scale=1.0):
    """Recalculate outward normals, generate clean UVs, apply scale."""
    if obj.type != "MESH":
        return
    bpy.context.view_layer.objects.active = obj
    bpy.ops.object.select_all(action="DESELECT")
    obj.select_set(True)

    # Recalculate normals outward
    bm = bmesh.new()
    bm.from_mesh(obj.data)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(obj.data)
    bm.free()

    # Smart UV unwrap if no UV layer or degenerate
    if not obj.data.uv_layers:
        obj.data.uv_layers.new(name="UVMap")
    try:
        bpy.ops.object.mode_set(mode="EDIT")
        bpy.ops.mesh.select_all(action="SELECT")
        bpy.ops.uv.smart_project(angle_limit=math.radians(66.0), island_margin=0.02)
        bpy.ops.object.mode_set(mode="OBJECT")
    except Exception:
        if bpy.context.mode != "OBJECT":
            bpy.ops.object.mode_set(mode="OBJECT")

    if abs(uv_scale - 1.0) > 1e-4 and obj.data.uv_layers.active:
        uv_layer = obj.data.uv_layers.active.data
        for loop in uv_layer:
            loop.uv.x *= uv_scale
            loop.uv.y *= uv_scale

    smooth_shade(obj)
    obj.select_set(False)


def join_objects(objs, name, parent=None, pivot_world=None):
    """Join a list of mesh objects into a single clean mesh preserving material slots."""
    valid = [o for o in objs if o is not None and o.type == "MESH"]
    if not valid:
        return None
    bpy.ops.object.select_all(action="DESELECT")
    for o in valid:
        o.select_set(True)
    bpy.context.view_layer.objects.active = valid[0]
    if len(valid) > 1:
        bpy.ops.object.join()
    joined = bpy.context.active_object
    joined.name = name

    if pivot_world is not None:
        # Move mesh origin to pivot_world without moving vertices in world space
        pivot = Vector(pivot_world)
        world_mat = joined.matrix_world.copy()
        inv_pivot = Matrix.Translation(-pivot)
        joined.data.transform(inv_pivot @ world_mat)
        joined.matrix_world = Matrix.Translation(pivot)

    if parent is not None:
        joined.parent = parent
        joined.matrix_parent_inverse = parent.matrix_world.inverted()

    finalize_mesh(joined)
    return joined


def make_empty(name, location=(0, 0, 0), rotation=(0, 0, 0), parent=None):
    empty = bpy.data.objects.new(name, None)
    bpy.context.collection.objects.link(empty)
    empty.location = Vector(location)
    empty.rotation_euler = Euler(rotation, "XYZ")
    if parent is not None:
        empty.parent = parent
        empty.matrix_parent_inverse = parent.matrix_world.inverted()
    return empty


def make_uv_sphere(name, radius=1.0, loc=(0, 0, 0), scale=(1, 1, 1), rot=(0, 0, 0),
                   segments=28, rings=18, mat_name=None):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=segments, ring_count=rings, radius=radius, location=loc)
    obj = bpy.context.active_object
    obj.name = name
    obj.scale = Vector(scale)
    obj.rotation_euler = Euler(rot, "XYZ")
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
    smooth_shade(obj)
    if mat_name:
        assign_mat(obj, mat_name)
    return obj


def make_cylinder(name, radius=0.5, depth=1.0, loc=(0, 0, 0), rot=(0, 0, 0),
                  vertices=24, bevel_w=0.0, mat_name=None):
    bpy.ops.mesh.primitive_cylinder_add(vertices=vertices, radius=radius, depth=depth, location=loc)
    obj = bpy.context.active_object
    obj.name = name
    obj.rotation_euler = Euler(rot, "XYZ")
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
    if bevel_w > 0:
        add_bevel(obj, width=bevel_w, segments=2, apply_now=True)
    smooth_shade(obj)
    if mat_name:
        assign_mat(obj, mat_name)
    return obj


def make_box(name, size=(1, 1, 1), loc=(0, 0, 0), rot=(0, 0, 0), bevel_w=0.02, mat_name=None):
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=loc)
    obj = bpy.context.active_object
    obj.name = name
    obj.scale = Vector(size)
    obj.rotation_euler = Euler(rot, "XYZ")
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
    if bevel_w > 0:
        add_bevel(obj, width=bevel_w, segments=2, apply_now=True)
    smooth_shade(obj)
    if mat_name:
        assign_mat(obj, mat_name)
    return obj


def make_lathe(name, profile_rz, segments=32, loc=(0, 0, 0), rot=(0, 0, 0),
               cap_bottom=True, cap_top=True, mat_name=None):
    """Create a smooth surface of revolution from a list of (radius, z) points."""
    bm = bmesh.new()
    rings = []
    for r, z in profile_rz:
        ring = []
        for i in range(segments):
            ang = 2.0 * math.pi * i / segments
            v = bm.verts.new((r * math.cos(ang), r * math.sin(ang), z))
            ring.append(v)
        rings.append(ring)

    for j in range(len(rings) - 1):
        r0, r1 = rings[j], rings[j + 1]
        for i in range(segments):
            ni = (i + 1) % segments
            bm.faces.new((r0[i], r0[ni], r1[ni], r1[i]))

    if cap_bottom and profile_rz[0][0] > 1e-4:
        c_bot = bm.verts.new((0.0, 0.0, profile_rz[0][1]))
        for i in range(segments):
            ni = (i + 1) % segments
            bm.faces.new((c_bot, rings[0][ni], rings[0][i]))

    if cap_top and profile_rz[-1][0] > 1e-4:
        c_top = bm.verts.new((0.0, 0.0, profile_rz[-1][1]))
        for i in range(segments):
            ni = (i + 1) % segments
            bm.faces.new((c_top, rings[-1][i], rings[-1][ni]))

    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    mesh = bpy.data.meshes.new(name)
    bm.to_mesh(mesh)
    bm.free()

    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    obj.location = Vector(loc)
    obj.rotation_euler = Euler(rot, "XYZ")
    bpy.context.view_layer.objects.active = obj
    obj.select_set(True)
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
    obj.select_set(False)
    smooth_shade(obj)
    if mat_name:
        assign_mat(obj, mat_name)
    return obj


def make_tube_curve(name, points_with_radius, bevel_resolution=6, resolution_u=16,
                    use_fill_caps=True, mat_name=None):
    """Create a smooth tapered 3D tube along a list of (x, y, z, radius) control points."""
    curve_data = bpy.data.curves.new(name=name + "_Curve", type="CURVE")
    curve_data.dimensions = "3D"
    curve_data.resolution_u = resolution_u
    curve_data.bevel_depth = 1.0
    curve_data.bevel_resolution = bevel_resolution
    curve_data.use_fill_caps = use_fill_caps

    spline = curve_data.splines.new("POLY")
    spline.points.add(len(points_with_radius) - 1)
    for idx, (x, y, z, r) in enumerate(points_with_radius):
        spline.points[idx].co = (x, y, z, 1.0)
        spline.points[idx].radius = r

    # Convert to NURBS for buttery smooth organic curve
    spline_nurbs = curve_data.splines.new("NURBS")
    spline_nurbs.points.add(len(points_with_radius) - 1)
    for idx, (x, y, z, r) in enumerate(points_with_radius):
        spline_nurbs.points[idx].co = (x, y, z, 1.0)
        spline_nurbs.points[idx].radius = r
    spline_nurbs.use_endpoint_u = True
    spline_nurbs.order_u = min(4, len(points_with_radius))
    curve_data.splines.remove(spline)

    curve_obj = bpy.data.objects.new(name, curve_data)
    bpy.context.collection.objects.link(curve_obj)
    bpy.ops.object.select_all(action="DESELECT")
    curve_obj.select_set(True)
    bpy.context.view_layer.objects.active = curve_obj
    bpy.ops.object.convert(target="MESH")
    mesh_obj = bpy.context.active_object
    smooth_shade(mesh_obj)
    if mat_name:
        assign_mat(mesh_obj, mat_name)
    return mesh_obj


def make_metaball_cloud(name, balls, resolution=0.08, threshold=0.6, smooth_iters=4, mat_name=None):
    """
    Build a seamlessly fused organic canopy/cloud from metaballs:
    balls = list of (x, y, z, radius) or (x, y, z, rx, ry, rz)
    Zero raw sphere-intersection seams!
    """
    mb = bpy.data.metaballs.new(name + "_MB")
    mb.resolution = resolution
    mb.render_resolution = resolution
    mb.threshold = threshold
    mb_obj = bpy.data.objects.new(name, mb)
    bpy.context.collection.objects.link(mb_obj)

    for b in balls:
        el = mb.elements.new()
        if len(b) == 4:
            el.type = "BALL"
            el.co = (b[0], b[1], b[2])
            el.radius = b[3]
        else:
            el.type = "ELLIPSOID"
            el.co = (b[0], b[1], b[2])
            el.radius = 1.0
            el.size_x, el.size_y, el.size_z = b[3], b[4], b[5]

    bpy.context.view_layer.update()
    bpy.ops.object.select_all(action="DESELECT")
    mb_obj.select_set(True)
    bpy.context.view_layer.objects.active = mb_obj
    bpy.ops.object.convert(target="MESH")
    mesh_obj = bpy.context.active_object

    if smooth_iters > 0:
        mod = mesh_obj.modifiers.new(name="Smooth", type="SMOOTH")
        mod.factor = 0.5
        mod.iterations = smooth_iters
        apply_all_modifiers(mesh_obj)

    smooth_shade(mesh_obj)
    if mat_name:
        assign_mat(mesh_obj, mat_name)
    return mesh_obj


def u2b(ux: float, uy: float, uz: float):
    """Convert desired Unity world coords (X, Y_up, Z) to Blender coords (X, Y, Z_up)
    for FBX export with axis_forward='-Z', axis_up='Y' (Unity = (-Bx, +Bz, -By))."""
    return (-ux, -uz, uy)


def export_fbx(filepath: str):
    """Export entire current scene cleanly for Unity 3D URP."""
    os.makedirs(os.path.dirname(filepath), exist_ok=True)
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.export_scene.fbx(
        filepath=filepath,
        use_selection=False,
        apply_unit_scale=True,
        apply_scale_options="FBX_SCALE_ALL",
        axis_forward="-Z",
        axis_up="Y",
        use_space_transform=True,
        bake_space_transform=True,
        mesh_smooth_type="FACE",
        use_mesh_modifiers=True,
        add_leaf_bones=False,
        path_mode="AUTO",
    )
    print(f"[ExportFBX] Wrote {filepath}")

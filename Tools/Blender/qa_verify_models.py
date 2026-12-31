"""
qa_verify_models.py — Automated 6-Angle Turntable Contact Sheet Renderer & Mesh/Clipping QA
Runs inside Blender 5.1.0 headless:
  /Applications/Blender.app/Contents/MacOS/Blender --background --python Tools/Blender/qa_verify_models.py -- <fbx_path> <out_png_path> [--title "Asset Name"]
"""
import math
import os
import sys
import tempfile
import bpy
from mathutils import Vector


def parse_args():
    argv = sys.argv
    if "--" in argv:
        argv = argv[argv.index("--") + 1:]
    else:
        argv = []
    if len(argv) < 2:
        print("Usage: qa_verify_models.py -- <fbx_path> <out_contact_sheet_png> [--title NAME]")
        sys.exit(1)
    fbx_path = argv[0]
    out_png = argv[1]
    title = os.path.splitext(os.path.basename(fbx_path))[0]
    if "--title" in argv:
        idx = argv.index("--title")
        if idx + 1 < len(argv):
            title = argv[idx + 1]
    return fbx_path, out_png, title


def compute_scene_bounds(meshes):
    min_v = Vector((1e9, 1e9, 1e9))
    max_v = Vector((-1e9, -1e9, -1e9))
    for obj in meshes:
        for corner in obj.bound_box:
            wc = obj.matrix_world @ Vector(corner)
            min_v.x = min(min_v.x, wc.x)
            min_v.y = min(min_v.y, wc.y)
            min_v.z = min(min_v.z, wc.z)
            max_v.x = max(max_v.x, wc.x)
            max_v.y = max(max_v.y, wc.y)
            max_v.z = max(max_v.z, wc.z)
    center = (min_v + max_v) * 0.5
    size = max_v - min_v
    radius = max(size.length * 0.5, 0.25)
    return min_v, max_v, center, size, radius


def run_mesh_qa(meshes, asset_name):
    total_verts = 0
    total_faces = 0
    missing_uv = []
    for obj in meshes:
        total_verts += len(obj.data.vertices)
        total_faces += len(obj.data.polygons)
        if not obj.data.uv_layers:
            missing_uv.append(obj.name)
    print(f"[QA] {asset_name}: {len(meshes)} meshes, {total_verts} verts, {total_faces} faces")
    if missing_uv:
        print(f"[QA WARNING] Missing UVs on: {missing_uv}")
    return total_verts, total_faces, missing_uv


def setup_studio_lighting(center, radius):
    scene = bpy.context.scene
    # Use EEVEE Next / EEVEE for fast, crisp stylized renders
    for eng in ("BLENDER_EEVEE_NEXT", "BLENDER_EEVEE", "CYCLES"):
        try:
            scene.render.engine = eng
            break
        except Exception:
            continue

    scene.render.resolution_x = 640
    scene.render.resolution_y = 640
    scene.render.resolution_percentage = 100
    scene.render.image_settings.file_format = "PNG"

    # Soft studio twilight-cream background so silhouettes and light colors read clearly
    world = bpy.data.worlds.new("QAStudioWorld")
    scene.world = world
    world.use_nodes = True
    bg = world.node_tree.nodes.get("Background")
    if bg:
        bg.inputs["Color"].default_value = (0.20, 0.19, 0.30, 1.0)
        bg.inputs["Strength"].default_value = 0.75

    # 3-point cozy studio lighting
    def add_light(name, ltype, energy, color, loc, rot_target):
        ldata = bpy.data.lights.new(name=name, type=ltype)
        ldata.energy = energy
        ldata.color = color
        if ltype == "AREA":
            ldata.size = radius * 2.2
        lobj = bpy.data.objects.new(name, ldata)
        bpy.context.collection.objects.link(lobj)
        lobj.location = loc
        direction = (rot_target - loc).normalized()
        lobj.rotation_euler = direction.to_track_quat("-Z", "Y").to_euler()
        return lobj

    add_light("KeyLight", "SUN", 2.6, (1.0, 0.95, 0.90),
              center + Vector((radius * 2.5, -radius * 2.5, radius * 3.0)), center)
    add_light("FillLight", "SUN", 1.1, (0.78, 0.80, 1.0),
              center + Vector((-radius * 2.5, -radius * 1.5, radius * 1.5)), center)
    add_light("RimLight", "SUN", 1.4, (1.0, 0.86, 0.65),
              center + Vector((0.0, radius * 3.0, radius * 2.0)), center)

    # Subtle turntable pedestal disc below min_z
    cam_data = bpy.data.cameras.new("QACam")
    cam_data.lens = 50.0
    cam_obj = bpy.data.objects.new("QACam", cam_data)
    bpy.context.collection.objects.link(cam_obj)
    scene.camera = cam_obj
    return cam_obj


def point_camera(cam_obj, cam_pos, target):
    cam_obj.location = cam_pos
    direction = (target - cam_pos).normalized()
    cam_obj.rotation_euler = direction.to_track_quat("-Z", "Y").to_euler()


def main():
    fbx_path, out_png, title = parse_args()

    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=fbx_path)

    meshes = [o for o in bpy.context.scene.objects if o.type == "MESH"]
    if not meshes:
        print(f"[QA ERROR] No meshes found in {fbx_path}")
        sys.exit(1)

    # Ensure preview colors are applied nicely to imported materials
    sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
    try:
        from lib_cozy_mesh import MATERIAL_PREVIEW_COLORS, EMISSIVE_MATERIALS
        for mat in bpy.data.materials:
            if not mat.use_nodes:
                mat.use_nodes = True
            bsdf = mat.node_tree.nodes.get("Principled BSDF")
            if bsdf:
                base_name = mat.name.split(".")[0]
                if base_name in MATERIAL_PREVIEW_COLORS:
                    col = MATERIAL_PREVIEW_COLORS[base_name]
                    bsdf.inputs["Base Color"].default_value = col
                    bsdf.inputs["Roughness"].default_value = 0.75 if base_name != "Mat_Brass" else 0.25
                    if base_name in EMISSIVE_MATERIALS:
                        if "Emission Color" in bsdf.inputs:
                            bsdf.inputs["Emission Color"].default_value = col
                        if "Emission Strength" in bsdf.inputs:
                            bsdf.inputs["Emission Strength"].default_value = 2.0
    except Exception as e:
        print(f"[QA Note] Preview material sync skipped: {e}")

    min_v, max_v, center, size, radius = compute_scene_bounds(meshes)
    run_mesh_qa(meshes, title)

    cam_obj = setup_studio_lighting(center, radius)

    # 6 verification angles: Front (-Y in Blender after FBX import), Back (+Y), Left (-X), Right (+X), 3/4 Hero, Top-3/4
    dist = radius * 2.85
    angles = [
        ("FRONT",    center + Vector((0.0, -dist, size.z * 0.08))),
        ("3/4 HERO", center + Vector((dist * 0.68, -dist * 0.72, size.z * 0.28))),
        ("RIGHT",    center + Vector((dist, 0.0, size.z * 0.08))),
        ("BACK",     center + Vector((0.0, dist, size.z * 0.08))),
        ("LEFT",     center + Vector((-dist, 0.0, size.z * 0.08))),
        ("TOP-3/4",  center + Vector((dist * 0.55, -dist * 0.55, dist * 0.92))),
    ]

    tmp_dir = tempfile.mkdtemp(prefix="sf_qa_")
    panel_paths = []
    for label, pos in angles:
        point_camera(cam_obj, pos, center)
        p_path = os.path.join(tmp_dir, f"{label.replace('/', '_').replace(' ', '_')}.png")
        bpy.context.scene.render.filepath = p_path
        bpy.ops.render.render(write_still=True)
        panel_paths.append((label, p_path))

    # Stitch 3x2 contact sheet using Blender's bundled image API or system python PIL
    os.makedirs(os.path.dirname(os.path.abspath(out_png)), exist_ok=True)
    # Use numpy (available in Blender) to stitch 3x2 PNG via bpy.data.images
    import numpy as np
    cols, rows = 3, 2
    pw, ph = 640, 640
    canvas = np.zeros((ph * rows, pw * cols, 4), dtype=np.float32)

    for idx, (label, p_path) in enumerate(panel_paths):
        img = bpy.data.images.load(p_path)
        pixels = np.array(img.pixels[:], dtype=np.float32).reshape((ph, pw, 4))
        r_idx = 1 - (idx // cols)  # Blender image Y=0 is bottom
        c_idx = idx % cols
        canvas[r_idx * ph:(r_idx + 1) * ph, c_idx * pw:(c_idx + 1) * pw, :] = pixels
        bpy.data.images.remove(img)

    out_img = bpy.data.images.new(name="ContactSheet", width=pw * cols, height=ph * rows, alpha=True)
    out_img.pixels[:] = canvas.ravel()
    out_img.filepath_raw = out_png
    out_img.file_format = "PNG"
    out_img.save()
    print(f"[QA] Saved 6-angle verification sheet: {out_png}")


if __name__ == "__main__":
    main()

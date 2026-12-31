"""
build_character_and_rod.py — Blender 5.1.0 Sculpted Chibi Star-Angler & Driftwood Lantern Rod
Builds and exports:
  1. Assets/_Project/Art/Models/Char_StarAngler.fbx
  2. Assets/_Project/Art/Models/Prop_DriftwoodLanternRod.fbx

Coordinate convention (Blender Z-up, FBX export axis_forward='-Z', axis_up='Y'):
  - Character faces -Y in Blender  -> +Z forward in Unity
  - Up is +Z in Blender            -> +Y up in Unity
  - Character's LEFT is +X         -> satchel & scarf tails on +X
  - Character's RIGHT is -X        -> fishing rod held in RightArmPivot (-X)
  - Feet rest cleanly on z = 0.0
"""
import math
import os
import sys
import bpy
import bmesh
from mathutils import Vector, Matrix, Euler

SCRIPT_DIR = os.path.dirname(os.path.abspath(__file__))
PROJECT_ROOT = os.path.abspath(os.path.join(SCRIPT_DIR, "..", ".."))
if SCRIPT_DIR not in sys.path:
    sys.path.insert(0, SCRIPT_DIR)

from lib_cozy_mesh import (
    clear_scene,
    assign_mat,
    smooth_shade,
    add_bevel,
    add_subsurf,
    finalize_mesh,
    join_objects,
    make_empty,
    make_uv_sphere,
    make_cylinder,
    make_box,
    make_lathe,
    make_tube_curve,
    export_fbx,
)


# ============================================================================
# PROCEDURAL SCULPT HELPERS
# ============================================================================

def make_ellipsoid_lathe(name, rx, ry, rz, center, z_bulge_low=0.0,
                         segments=36, rings=24, mat_name=None):
    """
    Create a smooth ellipsoid with optional chubby lower-cheek fullness.
    Returns (obj, surface_fn) where surface_fn(theta_u, phi_v) gives exact world pos.
    """
    cx, cy, cz = center
    bm = bmesh.new()
    ring_verts = []

    for j in range(1, rings):
        v = j / rings  # 0 (south pole) -> 1 (north pole)
        phi = -0.5 * math.pi + math.pi * v  # -pi/2 -> +pi/2
        cos_p = math.cos(phi)
        sin_p = math.sin(phi)
        # Subtle lower-cheek plumpness when sin_p < 0
        chubby = 1.0 + z_bulge_low * max(0.0, -sin_p) * (cos_p ** 1.2)
        ring = []
        for i in range(segments):
            theta = 2.0 * math.pi * i / segments
            x = cx + rx * chubby * cos_p * math.cos(theta)
            y = cy + ry * chubby * cos_p * math.sin(theta)
            z = cz + rz * sin_p
            ring.append(bm.verts.new((x, y, z)))
        ring_verts.append(ring)

    south = bm.verts.new((cx, cy, cz - rz))
    north = bm.verts.new((cx, cy, cz + rz))

    for i in range(segments):
        ni = (i + 1) % segments
        bm.faces.new((south, ring_verts[0][ni], ring_verts[0][i]))
        bm.faces.new((north, ring_verts[-1][i], ring_verts[-1][ni]))

    for j in range(len(ring_verts) - 1):
        r0, r1 = ring_verts[j], ring_verts[j + 1]
        for i in range(segments):
            ni = (i + 1) % segments
            bm.faces.new((r0[i], r0[ni], r1[ni], r1[i]))

    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    mesh = bpy.data.meshes.new(name)
    bm.to_mesh(mesh)
    bm.free()

    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    smooth_shade(obj)
    if mat_name:
        assign_mat(obj, mat_name)
    return obj


def head_surface_y_front(x, z, head_center, rx, ry, rz, z_bulge_low=0.065):
    """Exact front (-Y) surface coordinate of the sculpted chibi head at (x, z)."""
    cx, cy, cz = head_center
    dz = (z - cz) / rz
    dz = max(-0.98, min(0.98, dz))
    sin_p = dz
    cos_p = math.sqrt(max(1e-6, 1.0 - dz * dz))
    chubby = 1.0 + z_bulge_low * max(0.0, -sin_p) * (cos_p ** 1.2)
    eff_rx = rx * chubby * cos_p
    eff_ry = ry * chubby * cos_p
    ux = max(-0.98, min(0.98, (x - cx) / max(1e-5, eff_rx)))
    uy = math.sqrt(max(1e-6, 1.0 - ux * ux))
    return cy - eff_ry * uy


def head_surface_point_dir(theta, phi, head_center, rx, ry, rz, radial_offset=0.0, z_bulge_low=0.065):
    """Point on (or offset outside) the sculpted chibi head at spherical angles (theta, phi)."""
    cx, cy, cz = head_center
    cos_p = math.cos(phi)
    sin_p = math.sin(phi)
    chubby = 1.0 + z_bulge_low * max(0.0, -sin_p) * (cos_p ** 1.2)
    px = cx + (rx * chubby + radial_offset) * cos_p * math.cos(theta)
    py = cy + (ry * chubby + radial_offset) * cos_p * math.sin(theta)
    pz = cz + (rz + radial_offset) * sin_p
    return Vector((px, py, pz))


def make_ribbed_ring(name, center_z, rx_in, ry_in, rx_out, ry_out, height,
                     ribs=24, rib_amp=0.008, tilt_x=0.0, y_offset=0.0,
                     segments=96, rings_z=12, mat_name=None):
    """Create a cozy ribbed knit cuff or scarf collar with clean vertical knit ridges."""
    bm = bmesh.new()
    rings = []
    tilt_mat = Matrix.Rotation(tilt_x, 4, "X")
    pivot = Vector((0.0, y_offset, center_z))

    for j in range(rings_z + 1):
        v = j / rings_z  # 0..1 around the cross-section profile (rounded pill)
        ang_p = 2.0 * math.pi * v
        # Superellipse-like soft rounded cuff cross section
        cp = math.cos(ang_p)
        sp = math.sin(ang_p)
        # Map cp in [-1, 1] -> inner to outer
        t_rad = 0.5 * (cp + 1.0)
        z_local = 0.5 * height * (math.copysign(abs(sp) ** 0.72, sp))

        ring = []
        for i in range(segments):
            theta = 2.0 * math.pi * i / segments
            rib = rib_amp * math.cos(ribs * theta) * max(0.0, cp)
            rx = rx_in + (rx_out - rx_in) * t_rad + rib
            ry = ry_in + (ry_out - ry_in) * t_rad + rib
            pt = Vector((rx * math.cos(theta), ry * math.sin(theta), z_local))
            pt = pivot + (tilt_mat @ pt)
            ring.append(bm.verts.new(pt))
        rings.append(ring)

    for j in range(rings_z):
        r0, r1 = rings[j], rings[j + 1]
        for i in range(segments):
            ni = (i + 1) % segments
            bm.faces.new((r0[i], r0[ni], r1[ni], r1[i]))

    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    mesh = bpy.data.meshes.new(name)
    bm.to_mesh(mesh)
    bm.free()

    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    smooth_shade(obj)
    if mat_name:
        assign_mat(obj, mat_name)
    return obj


def make_beanie_crown(name, base_center, rx_base, ry_base, height,
                      tilt_x=0.0, ribs=16, cable_amp=0.011,
                      segments=96, rings_z=22, mat_name=None):
    """Create a domed cable-knit beanie crown with vertical knit ribs & chevron cable relief."""
    bm = bmesh.new()
    tilt_mat = Matrix.Rotation(tilt_x, 4, "X")
    pivot = Vector(base_center)
    rings = []

    for j in range(rings_z):
        v = j / rings_z  # 0 at cuff rim -> near 1 at apex
        # Smooth dome profile (slightly fuller shoulder like a cozy knit beanie)
        phi = v * 0.5 * math.pi
        r_scale = math.cos(phi) ** 0.86
        z_local = height * (math.sin(phi) ** 0.92)
        # Fade ribs smoothly near the very top apex
        rib_fade = math.sin(min(1.0, (1.0 - v) * 2.2) * 0.5 * math.pi)

        ring = []
        for i in range(segments):
            theta = 2.0 * math.pi * i / segments
            # Cable-knit relief: main vertical cable + subtle diagonal twist modulation
            cable = math.cos(ribs * theta) * 0.7 + 0.3 * math.cos(ribs * theta * 2.0 + v * 14.0)
            dr = cable_amp * cable * rib_fade
            rx = rx_base * r_scale + dr
            ry = ry_base * r_scale + dr
            pt = Vector((rx * math.cos(theta), ry * math.sin(theta), z_local))
            pt = pivot + (tilt_mat @ pt)
            ring.append(bm.verts.new(pt))
        rings.append(ring)

    apex = bm.verts.new(pivot + (tilt_mat @ Vector((0.0, 0.0, height))))

    for j in range(len(rings) - 1):
        r0, r1 = rings[j], rings[j + 1]
        for i in range(segments):
            ni = (i + 1) % segments
            bm.faces.new((r0[i], r0[ni], r1[ni], r1[i]))

    for i in range(segments):
        ni = (i + 1) % segments
        bm.faces.new((rings[-1][i], rings[-1][ni], apex))

    # Cap bottom cleanly inside the cuff
    c_bot = bm.verts.new(pivot)
    for i in range(segments):
        ni = (i + 1) % segments
        bm.faces.new((c_bot, rings[0][ni], rings[0][i]))

    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    mesh = bpy.data.meshes.new(name)
    bm.to_mesh(mesh)
    bm.free()

    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    smooth_shade(obj)
    if mat_name:
        assign_mat(obj, mat_name)
    return obj


def make_fluffy_pompom(name, center, radius=0.105, mat_name=None):
    """Create a charming fluffy textured knit pom-pom on top of the beanie."""
    obj = make_uv_sphere(name, radius=radius, loc=center, segments=32, rings=20, mat_name=mat_name)
    bm = bmesh.new()
    bm.from_mesh(obj.data)
    # Vertices in obj.data are in LOCAL space around (0, 0, 0)!
    for v in bm.verts:
        d = v.co
        if d.length > 1e-5:
            n = d.normalized()
            # Soft multi-frequency yarn puff bumps
            bump = (
                0.08 * math.sin(n.x * 13.0) * math.cos(n.y * 13.0)
                + 0.06 * math.sin(n.z * 17.0 + n.x * 9.0)
                + 0.04 * math.cos(n.y * 21.0 - n.z * 11.0)
            )
            v.co = n * (radius * (1.0 + bump))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(obj.data)
    bm.free()
    smooth_shade(obj)
    return obj


def coat_radii_at_z(z):
    """Exact (rx, ry) of the camel-ochre coat outer surface at world z in [0.35, 0.89]."""
    z_bot, z_top = 0.35, 0.89
    t = max(0.0, min(1.0, (z - z_bot) / (z_top - z_bot)))
    # Cozy A-line bell flare at bottom tapering smoothly to shoulders
    rx = 0.258 - 0.058 * (t ** 1.15) + 0.012 * math.sin(t * math.pi)
    ry = 0.214 - 0.044 * (t ** 1.15) + 0.010 * math.sin(t * math.pi)
    return rx, ry


def make_coat_body(name, mat_name="Mat_ChibiCoat"):
    """Sculpted puffy flared camel-ochre winter coat using exact coat_radii_at_z()."""
    bm = bmesh.new()
    z_bot, z_top = 0.35, 0.89
    steps_z = 20
    segments = 40
    rings = []

    for j in range(steps_z + 1):
        t = j / steps_z
        z = z_bot + t * (z_top - z_bot)
        rx, ry = coat_radii_at_z(z)
        # Soft shoulder rounding at very top
        if t > 0.90:
            s = (t - 0.90) / 0.10
            scale = math.cos(s * 0.42 * math.pi)
            rx *= max(0.55, scale)
            ry *= max(0.55, scale)
        ring = []
        for i in range(segments):
            theta = 2.0 * math.pi * i / segments
            # Subtle puffy jacket vertical panel pillowing
            puff = 1.0 + 0.012 * math.cos(2.0 * theta)
            x = rx * puff * math.cos(theta)
            y = ry * math.sin(theta)
            ring.append(bm.verts.new((x, y, z)))
        rings.append(ring)

    for j in range(steps_z):
        r0, r1 = rings[j], rings[j + 1]
        for i in range(segments):
            ni = (i + 1) % segments
            bm.faces.new((r0[i], r0[ni], r1[ni], r1[i]))

    c_bot = bm.verts.new((0.0, 0.0, z_bot))
    c_top = bm.verts.new((0.0, 0.0, z_top))
    for i in range(segments):
        ni = (i + 1) % segments
        bm.faces.new((c_bot, rings[0][ni], rings[0][i]))
        bm.faces.new((c_top, rings[-1][i], rings[-1][ni]))

    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    mesh = bpy.data.meshes.new(name)
    bm.to_mesh(mesh)
    bm.free()

    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    smooth_shade(obj)
    assign_mat(obj, mat_name)
    return obj


def make_flat_ribbon_along_points(name, points, width=0.042, thickness=0.014,
                                  mat_name="Mat_LeatherSatchel"):
    """
    Create a clean beveled leather strap / scarf ribbon following 3D center points,
    oriented outward from the Z-axis so it hugs the body with zero twisting or clipping.
    """
    bm = bmesh.new()
    rings = []
    n_pts = len(points)
    for idx, pt in enumerate(points):
        p = Vector(pt)
        if idx == 0:
            tangent = (Vector(points[1]) - p).normalized()
        elif idx == n_pts - 1:
            tangent = (p - Vector(points[-2])).normalized()
        else:
            tangent = (Vector(points[idx + 1]) - Vector(points[idx - 1])).normalized()

        # Outward normal points radially away from (0, 0, p.z)
        out = Vector((p.x, p.y, 0.0))
        if out.length < 1e-4:
            out = Vector((0.0, -1.0, 0.0))
        out.normalize()
        # Orthogonalize out against tangent
        out = (out - tangent * out.dot(tangent))
        if out.length < 1e-4:
            out = Vector((0.0, 0.0, 1.0))
        out.normalize()
        side = tangent.cross(out).normalized()

        # 8-point rounded-rectangle cross section
        hw = width * 0.5
        ht = thickness * 0.5
        profile = [
            (-hw * 0.85, -ht),
            (hw * 0.85, -ht),
            (hw, -ht * 0.55),
            (hw, ht * 0.55),
            (hw * 0.85, ht),
            (-hw * 0.85, ht),
            (-hw, ht * 0.55),
            (-hw, -ht * 0.55),
        ]
        ring = [bm.verts.new(p + side * u + out * v) for (u, v) in profile]
        rings.append(ring)

    n_seg = len(rings[0])
    for j in range(n_pts - 1):
        r0, r1 = rings[j], rings[j + 1]
        for i in range(n_seg):
            ni = (i + 1) % n_seg
            bm.faces.new((r0[i], r0[ni], r1[ni], r1[i]))

    # Cap ends
    bm.faces.new(list(reversed(rings[0])))
    bm.faces.new(rings[-1])

    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    mesh = bpy.data.meshes.new(name)
    bm.to_mesh(mesh)
    bm.free()

    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    smooth_shade(obj)
    assign_mat(obj, mat_name)
    return obj


# ============================================================================
# 1. BUILD CHAR_STARANGLER.FBX
# ============================================================================

def build_star_angler():
    clear_scene()

    # Root Empty: ChibiBody at (0, 0, 0)
    root = make_empty("ChibiBody", location=(0.0, 0.0, 0.0))

    # ------------------------------------------------------------------
    # TORSO, COAT, FLEECE TRIM, NECK SCARF, SATCHEL & STRAP (on ChibiBody)
    # ------------------------------------------------------------------
    torso_parts = []

    # 1) Camel-ochre puffy coat
    torso_parts.append(make_coat_body("CoatBody", "Mat_ChibiCoat"))

    # Subtle denim hip/pelvis plug tucked inside coat bottom so leg swings never show gaps
    pelvis = make_uv_sphere("PelvisBridge", radius=1.0, loc=(0.0, 0.0, 0.35),
                            scale=(0.20, 0.16, 0.11), segments=24, rings=14,
                            mat_name="Mat_ChibiDenim")
    torso_parts.append(pelvis)

    # 2) Inner cream knit sweater visible down the center front + open jacket plackets & 3 wooden buttons
    sweater_pts = []
    for k in range(12):
        z = 0.36 + (0.855 - 0.36) * (k / 11.0)
        _, ry = coat_radii_at_z(z)
        sweater_pts.append((0.0, -(ry + 0.008), z))
    inner_sweater = make_flat_ribbon_along_points(
        "InnerSweaterFront", sweater_pts, width=0.105, thickness=0.022,
        mat_name="Mat_KnitCream",
    )
    torso_parts.append(inner_sweater)

    # Open jacket left & right front plackets
    for side_sign, s_name in ((-1.0, "R"), (1.0, "L")):
        placket_pts = []
        for k in range(12):
            z = 0.36 + (0.855 - 0.36) * (k / 11.0)
            rx, ry = coat_radii_at_z(z)
            px = side_sign * 0.068
            py = -(ry + 0.012) * math.sqrt(max(0.2, 1.0 - (px / max(0.1, rx)) ** 2))
            placket_pts.append((px, py, z))
        placket = make_flat_ribbon_along_points(
            f"JacketPlacket_{s_name}", placket_pts, width=0.044, thickness=0.022,
            mat_name="Mat_ChibiCoat",
        )
        torso_parts.append(placket)

    # 3 cute round dark-brown wooden buttons down the right front placket (-X)
    for b_idx, z_b in enumerate((0.46, 0.59, 0.72)):
        rx_b, ry_b = coat_radii_at_z(z_b)
        bx = -0.068
        by = -(ry_b + 0.024) * math.sqrt(max(0.2, 1.0 - (bx / max(0.1, rx_b)) ** 2))
        btn = make_cylinder(
            f"JacketButton_{b_idx}", radius=0.015, depth=0.010,
            loc=(bx, by, z_b), rot=(math.radians(90.0), 0.0, 0.0),
            vertices=16, bevel_w=0.003, mat_name="Mat_DarkTimber",
        )
        torso_parts.append(btn)

    # Cute patch pockets with rounded flaps on lower left/right coat front
    for side_sign, s_name in ((-1.0, "R"), (1.0, "L")):
        z_p = 0.45
        rx_p, ry_p = coat_radii_at_z(z_p)
        ang = -math.pi * 0.5 + side_sign * 0.62
        px = (rx_p + 0.010) * math.cos(ang)
        py = (ry_p + 0.010) * math.sin(ang)
        pkt = make_box(
            f"CoatPocket_{s_name}",
            size=(0.088, 0.024, 0.078),
            loc=(px, py, z_p),
            rot=(0.0, 0.0, side_sign * math.radians(32.0)),
            bevel_w=0.008,
            mat_name="Mat_ChibiCoat",
        )
        torso_parts.append(pkt)

    # 4) Cozy layered red-plaid knit scarf collar around neck (z = 0.85 .. 0.98)
    scarf_lower = make_ribbed_ring(
        "ScarfCollarLower", center_z=0.885,
        rx_in=0.135, ry_in=0.125,
        rx_out=0.232, ry_out=0.214,
        height=0.088, ribs=26, rib_amp=0.005,
        tilt_x=math.radians(4.0), y_offset=-0.005,
        segments=72, rings_z=12, mat_name="Mat_ScarfPlaid",
    )
    scarf_upper = make_ribbed_ring(
        "ScarfCollarUpper", center_z=0.945,
        rx_in=0.125, ry_in=0.115,
        rx_out=0.218, ry_out=0.200,
        height=0.072, ribs=24, rib_amp=0.004,
        tilt_x=math.radians(-3.0), y_offset=-0.004,
        segments=72, rings_z=12, mat_name="Mat_ScarfPlaid",
    )
    torso_parts.extend([scarf_lower, scarf_upper])

    # 5) Leather Satchel on LEFT hip (+X), cleanly OUTSIDE coat hem!
    satchel_center = Vector((0.308, 0.005, 0.365))
    satchel_rot = (0.0, math.radians(-10.0), math.radians(4.0))
    satchel_mat = Matrix.Translation(satchel_center) @ Euler(satchel_rot, "XYZ").to_matrix().to_4x4()

    def add_satchel_part(obj):
        obj.matrix_world = satchel_mat @ obj.matrix_world
        bpy.context.view_layer.objects.active = obj
        obj.select_set(True)
        bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
        obj.select_set(False)
        torso_parts.append(obj)

    # Satchel main pouch
    pouch = make_box("SatchelPouch", size=(0.086, 0.175, 0.185), loc=(0, 0, 0),
                     bevel_w=0.024, mat_name="Mat_LeatherSatchel")
    add_satchel_part(pouch)

    # Overlapping rounded satchel flap on outer (+X) face
    flap = make_box("SatchelFlap", size=(0.098, 0.184, 0.105), loc=(0.008, 0.0, 0.044),
                    bevel_w=0.022, mat_name="Mat_LeatherSatchel")
    add_satchel_part(flap)

    # Leather clasp tab
    clasp_tab = make_box("SatchelClaspTab", size=(0.024, 0.036, 0.072), loc=(0.052, 0.0, -0.015),
                         bevel_w=0.006, mat_name="Mat_LeatherBoot")
    add_satchel_part(clasp_tab)

    # Shiny brass buckle frame on outer satchel face
    buckle = make_box("SatchelBrassBuckle", size=(0.018, 0.042, 0.040), loc=(0.058, 0.0, -0.022),
                      bevel_w=0.005, mat_name="Mat_Brass")
    add_satchel_part(buckle)

    # 6) Diagonal leather satchel strap wrapping cleanly OUTSIDE coat (+0.020m clearance!)
    # Goes from Right Shoulder (-X, z=0.85) diagonally across Front (-Y) down to Satchel (+X, z=0.45),
    # and across Back (+Y) from Right Shoulder down to Satchel!
    def build_strap_half(sign_y, name_suffix):
        pts = []
        steps = 18
        for k in range(steps + 1):
            t = k / steps  # 0 at right shoulder (-X, z=0.855) -> 1 at satchel top (+X, z=0.445)
            z = 0.855 + (0.445 - 0.855) * t
            rx, ry = coat_radii_at_z(z)
            # Angle around torso: from right shoulder (-X) through front (-Y) or back (+Y) to left hip (+X)
            # Front: theta goes from -pi -> -pi/2 -> 0
            # Back:  theta goes from +pi -> +pi/2 -> 0
            if sign_y < 0:
                theta = -math.pi + t * math.pi  # -pi (-X) -> -pi/2 (-Y front) -> 0 (+X)
            else:
                theta = math.pi - t * math.pi   # +pi (-X) -> +pi/2 (+Y back) -> 0 (+X)

            # Extra clearance over front fleece placket when near theta = -pi/2
            placket_bump = 0.018 * math.exp(-((theta + 0.5 * math.pi) / 0.35) ** 2) if sign_y < 0 else 0.0
            # Extra flare at satchel attachment (t -> 1)
            satchel_flare = 0.022 * (t ** 3)
            clearance = 0.020 + placket_bump + satchel_flare
            px = (rx + clearance) * math.cos(theta)
            py = (ry + clearance) * math.sin(theta)
            pts.append((px, py, z))
        return make_flat_ribbon_along_points(
            f"SatchelStrap_{name_suffix}", pts, width=0.036, thickness=0.012,
            mat_name="Mat_LeatherSatchel",
        )

    torso_parts.append(build_strap_half(-1.0, "Front"))
    torso_parts.append(build_strap_half(+1.0, "Back"))

    join_objects(torso_parts, "Torso_Mesh", parent=root, pivot_world=(0.0, 0.0, 0.0))

    # ------------------------------------------------------------------
    # SCARF TAIL PIVOT (front-left chest, matching reference sheet!)
    # ------------------------------------------------------------------
    scarf_pivot_pos = (0.105, -0.188, 0.855)
    scarf_tail_parts = []

    pts = []
    for k in range(10):
        s = k / 9.0
        pz = scarf_pivot_pos[2] - 0.25 * s
        _, ry = coat_radii_at_z(max(0.35, pz))
        px = scarf_pivot_pos[0] + 0.012 * s
        py = -(ry + 0.024 + 0.010 * math.sin(s * math.pi))
        pts.append((px, py, pz))
    tail_ribbon = make_flat_ribbon_along_points(
        "ScarfTail_Front", pts, width=0.088, thickness=0.020, mat_name="Mat_ScarfPlaid"
    )
    scarf_tail_parts.append(tail_ribbon)

    # 5 cute sculpted fringe tassels along the bottom edge
    end_p = Vector(pts[-1])
    prev_p = Vector(pts[-2])
    tang = (end_p - prev_p).normalized()
    out_v = Vector((end_p.x, end_p.y, 0.0)).normalized()
    side_v = tang.cross(out_v).normalized()
    for f_idx in range(5):
        u = (f_idx / 4.0 - 0.5) * 0.072
        f_start = end_p + side_v * u
        f_end = f_start + tang * 0.044 + Vector((0.0, -0.006, -0.010))
        tassel = make_tube_curve(
            f"ScarfTail_Fringe_{f_idx}",
            [
                (f_start.x, f_start.y, f_start.z, 0.0070),
                ((f_start.x + f_end.x) * 0.5, (f_start.y + f_end.y) * 0.5, (f_start.z + f_end.z) * 0.5, 0.0060),
                (f_end.x, f_end.y, f_end.z, 0.0045),
            ],
            bevel_resolution=4, resolution_u=6, mat_name="Mat_ScarfPlaid",
        )
        scarf_tail_parts.append(tassel)

    join_objects(scarf_tail_parts, "ScarfTailPivot", parent=root, pivot_world=scarf_pivot_pos)

    # ------------------------------------------------------------------
    # LEGS & BOOTS (LeftLegPivot at +X, RightLegPivot at -X, feet on z=0.0)
    # ------------------------------------------------------------------
    for side_sign, pivot_name in ((+1.0, "LeftLegPivot"), (-1.0, "RightLegPivot")):
        hip_x = side_sign * 0.118
        hip_pos = (hip_x, 0.0, 0.36)
        leg_parts = []

        # Denim leg shaft (z = 0.135 .. 0.38)
        pant_profile = [
            (0.072, 0.135),
            (0.078, 0.180),
            (0.086, 0.280),
            (0.094, 0.360),
            (0.082, 0.395),
        ]
        pant = make_lathe(f"{pivot_name}_Pant", pant_profile, segments=28,
                          loc=(hip_x, 0.0, 0.0), mat_name="Mat_ChibiDenim")
        leg_parts.append(pant)

        # Rolled denim cuff at ankle (z = 0.115 .. 0.178)
        cuff_profile = [
            (0.076, 0.116),
            (0.089, 0.126),
            (0.092, 0.148),
            (0.090, 0.168),
            (0.078, 0.178),
        ]
        cuff = make_lathe(f"{pivot_name}_Cuff", cuff_profile, segments=28,
                          loc=(hip_x, 0.0, 0.0), mat_name="Mat_ChibiDenim")
        leg_parts.append(cuff)

        # Chunky brown leather boot upper (z = 0.025 .. 0.125)
        boot_ankle = make_lathe(
            f"{pivot_name}_BootAnkle",
            [(0.074, 0.028), (0.076, 0.080), (0.073, 0.126)],
            segments=24, loc=(hip_x, 0.008, 0.0), mat_name="Mat_LeatherBoot",
        )
        boot_toe = make_uv_sphere(
            f"{pivot_name}_BootToe", radius=1.0,
            loc=(hip_x, -0.044, 0.056), scale=(0.080, 0.105, 0.048),
            segments=24, rings=14, mat_name="Mat_LeatherBoot",
        )
        # Flatten bottom of boot toe cleanly above sole (z >= 0.026)
        bm = bmesh.new()
        bm.from_mesh(boot_toe.data)
        for v in bm.verts:
            if v.co.z < 0.026:
                v.co.z = 0.026
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        bm.to_mesh(boot_toe.data)
        bm.free()
        leg_parts.extend([boot_ankle, boot_toe])

        # 3 cute horizontal boot laces on the front instep
        for l_idx, (lz, ly) in enumerate(((0.088, -0.058), (0.102, -0.050), (0.116, -0.042))):
            lace = make_box(
                f"{pivot_name}_Lace_{l_idx}", size=(0.052, 0.016, 0.010),
                loc=(hip_x, ly, lz), bevel_w=0.003, mat_name="Mat_DarkTimber",
            )
            leg_parts.append(lace)

        # Darker boot sole resting EXACTLY on z = 0.000!
        sole_heel = make_cylinder(
            f"{pivot_name}_SoleHeel", radius=0.078, depth=0.030,
            loc=(hip_x, 0.008, 0.015), vertices=24, bevel_w=0.005,
            mat_name="Mat_DarkTimber",
        )
        sole_front = make_uv_sphere(
            f"{pivot_name}_SoleFront", radius=1.0,
            loc=(hip_x, -0.044, 0.015), scale=(0.083, 0.108, 0.015),
            segments=24, rings=12, mat_name="Mat_DarkTimber",
        )
        # Clamp sole verts strictly to z >= 0.0
        for s_obj in (sole_heel, sole_front):
            bm = bmesh.new()
            bm.from_mesh(s_obj.data)
            for v in bm.verts:
                wz = s_obj.matrix_world @ v.co
                if wz.z < 0.0:
                    wz.z = 0.0
                    v.co = s_obj.matrix_world.inverted() @ wz
            bm.to_mesh(s_obj.data)
            bm.free()
        leg_parts.extend([sole_heel, sole_front])

        join_objects(leg_parts, pivot_name, parent=root, pivot_world=hip_pos)

    # ------------------------------------------------------------------
    # ARMS (LeftArmPivot at +X, RightArmPivot at -X)
    # Right hand center sits at (0, -0.055, -0.385) relative to RightArmPivot
    # matching M1SceneBuilder.cs RodPivot3D localPosition (0.06, -0.38, 0.06)!
    # ------------------------------------------------------------------
    for side_sign, pivot_name in ((+1.0, "LeftArmPivot"), (-1.0, "RightArmPivot")):
        sh_pos = Vector((side_sign * 0.218, -0.005, 0.785))
        arm_parts = []

        # Seamless shoulder ball cap embedded nicely into coat shoulder
        shoulder_cap = make_uv_sphere(
            f"{pivot_name}_Shoulder", radius=0.092, loc=sh_pos,
            scale=(0.95, 0.95, 0.98), segments=24, rings=16, mat_name="Mat_ChibiCoat",
        )
        arm_parts.append(shoulder_cap)

        # Puffy coat sleeve angling gently outward & slightly forward
        # Note: keep wrist X close to shoulder X on RightArm so rod sits right at (0, -0.06, -0.39),
        # and give LeftArm slightly extra clearance outside the satchel!
        out_dx = side_sign * (0.085 if side_sign > 0 else 0.060)
        sleeve_pts = [
            (sh_pos.x, sh_pos.y, sh_pos.z, 0.088),
            (sh_pos.x + out_dx * 0.45, sh_pos.y - 0.015, sh_pos.z - 0.11, 0.084),
            (sh_pos.x + out_dx * 0.85, sh_pos.y - 0.036, sh_pos.z - 0.22, 0.080),
            (sh_pos.x + out_dx * 1.00, sh_pos.y - 0.052, sh_pos.z - 0.30, 0.074),
        ]
        sleeve = make_tube_curve(
            f"{pivot_name}_Sleeve", sleeve_pts,
            bevel_resolution=8, resolution_u=12, mat_name="Mat_ChibiCoat",
        )
        arm_parts.append(sleeve)

        # Folded camel-ochre jacket wrist cuff + tiny wooden button
        wrist_p = Vector((sh_pos.x + out_dx * 1.00, sh_pos.y - 0.054, sh_pos.z - 0.315))
        wrist_cuff = make_ribbed_ring(
            f"{pivot_name}_WristCuff", center_z=0.0,
            rx_in=0.052, ry_in=0.052, rx_out=0.086, ry_out=0.086,
            height=0.064, ribs=12, rib_amp=0.001,
            segments=36, rings_z=8, mat_name="Mat_ChibiCoat",
        )
        wrist_cuff.location = wrist_p
        wrist_cuff.rotation_euler = Euler((math.radians(-10.0), side_sign * math.radians(10.0), 0.0), "XYZ")
        bpy.context.view_layer.objects.active = wrist_cuff
        wrist_cuff.select_set(True)
        bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
        wrist_cuff.select_set(False)
        arm_parts.append(wrist_cuff)

        cuff_btn = make_uv_sphere(
            f"{pivot_name}_CuffBtn", radius=0.011,
            loc=wrist_p + Vector((side_sign * 0.082, 0.0, 0.005)),
            scale=(0.6, 1.0, 1.0), segments=12, rings=8, mat_name="Mat_DarkTimber",
        )
        arm_parts.append(cuff_btn)

        # Cute rounded peach chibi hand + tiny thumb
        hand_p = Vector((sh_pos.x + out_dx * 1.02, sh_pos.y - 0.060, sh_pos.z - 0.382))
        hand = make_uv_sphere(
            f"{pivot_name}_Hand", radius=0.062, loc=hand_p,
            scale=(0.95, 1.02, 0.98), segments=24, rings=16, mat_name="Mat_ChibiSkin",
        )
        thumb = make_uv_sphere(
            f"{pivot_name}_Thumb", radius=0.024,
            loc=hand_p + Vector((-side_sign * 0.044, -0.026, 0.012)),
            scale=(0.9, 1.15, 0.9), segments=14, rings=10, mat_name="Mat_ChibiSkin",
        )
        arm_parts.extend([hand, thumb])

        join_objects(arm_parts, pivot_name, parent=root, pivot_world=sh_pos)

    # ------------------------------------------------------------------
    # HEAD PIVOT (Head_Mesh joined directly as HeadPivot + 4 Face_* children)
    # ------------------------------------------------------------------
    head_pivot_pos = (0.0, 0.0, 0.94)
    head_parts = []

    head_center = Vector((0.0, 0.0, 1.215))
    h_rx, h_ry, h_rz = 0.345, 0.318, 0.295
    h_bulge = 0.065

    # 1) Sculpted chubby chibi head
    head_mesh = make_ellipsoid_lathe(
        "ChibiHead", rx=h_rx, ry=h_ry, rz=h_rz, center=head_center,
        z_bulge_low=h_bulge, segments=40, rings=26, mat_name="Mat_ChibiSkin",
    )
    head_parts.append(head_mesh)

    # 2) Cute chibi ears (cleanly outside hair line)
    for side_sign, s_name in ((-1.0, "R"), (1.0, "L")):
        ear = make_uv_sphere(
            f"Ear_{s_name}", radius=0.074,
            loc=(side_sign * 0.352, 0.005, 1.158),
            scale=(0.56, 0.85, 1.05),
            rot=(0.0, side_sign * math.radians(-8.0), side_sign * math.radians(10.0)),
            segments=20, rings=14, mat_name="Mat_ChibiSkin",
        )
        head_parts.append(ear)

    # Cute tiny button nose (shared on Head_Mesh)
    nz = 1.138
    ny = head_surface_y_front(0.0, nz, head_center, h_rx, h_ry, h_rz, h_bulge)
    nose = make_uv_sphere(
        "Nose", radius=1.0,
        loc=(0.0, ny - 0.008, nz),
        scale=(0.024, 0.020, 0.015),
        segments=16, rings=12, mat_name="Mat_ChibiSkin",
    )
    head_parts.append(nose)

    # Helper to build shared cheeks + eyebrows on each Face_* expression
    def build_common_face_base(prefix, brow_z_off=0.0):
        parts = []
        for side_sign, s_name in ((-1.0, "R"), (1.0, "L")):
            cx = side_sign * 0.172
            cz = 1.122
            cy = head_surface_y_front(cx, cz, head_center, h_rx, h_ry, h_rz, h_bulge)
            yaw = side_sign * math.radians(30.0)
            cheek = make_uv_sphere(
                f"{prefix}_Cheek_{s_name}", radius=1.0,
                loc=(cx, cy + 0.004, cz),
                scale=(0.056, 0.010, 0.032),
                rot=(math.radians(8.0), 0.0, yaw),
                segments=18, rings=12, mat_name="Mat_ChibiCheek",
            )
            parts.append(cheek)

            # Expressive arched eyebrow
            brow_pts = []
            for k in range(5):
                u = (k / 4.0) * 2.0 - 1.0
                bx = side_sign * 0.120 + u * 0.044
                bz = 1.278 + brow_z_off - 0.010 * (u * u)
                by = head_surface_y_front(bx, bz, head_center, h_rx, h_ry, h_rz, h_bulge) - 0.004
                brow_pts.append((bx, by, bz, 0.0075 * (1.0 - 0.25 * u * u)))
            parts.append(make_tube_curve(f"{prefix}_Brow_{s_name}", brow_pts, bevel_resolution=4, resolution_u=8, mat_name="Mat_ChibiHair"))
        return parts

    def build_smile_tube(name, z_base=1.084, width=0.048, curve=0.016):
        pts = []
        for k in range(7):
            u = (k / 6.0) * 2.0 - 1.0
            mx = u * width
            mz = z_base + curve * (u * u)
            my = head_surface_y_front(mx, mz, head_center, h_rx, h_ry, h_rz, h_bulge) - 0.003
            pts.append((mx, my, mz, 0.0068 * (1.0 - 0.25 * (u * u))))
        return make_tube_curve(name, pts, bevel_resolution=5, resolution_u=12, mat_name="Mat_ChibiHair")

    # Expression 1: Face_Default (Sclera + Chestnut-Amber Iris + Lash Arch + Shines + Smile)
    face_default_parts = build_common_face_base("Def", 0.0)
    for side_sign, s_name in ((-1.0, "R"), (1.0, "L")):
        ex = side_sign * 0.122
        ez = 1.192
        ey = head_surface_y_front(ex, ez, head_center, h_rx, h_ry, h_rz, h_bulge)
        yaw = side_sign * math.radians(20.0)

        sclera = make_uv_sphere(
            f"Def_Sclera_{s_name}", radius=1.0,
            loc=(ex, ey + 0.006, ez),
            scale=(0.056, 0.014, 0.068),
            rot=(math.radians(-4.0), 0.0, yaw),
            segments=22, rings=14, mat_name="Mat_ChibiSclera",
        )
        iris = make_uv_sphere(
            f"Def_Iris_{s_name}", radius=1.0,
            loc=(ex, ey + 0.002, ez),
            scale=(0.045, 0.015, 0.059),
            rot=(math.radians(-4.0), 0.0, yaw),
            segments=22, rings=14, mat_name="Mat_ChibiEye",
        )
        # Curved upper lash arch
        lash_pts = []
        for k in range(6):
            u = (k / 5.0) * 2.0 - 1.0
            lx = ex + u * 0.052
            lz = ez + 0.060 - 0.022 * (u * u)
            ly = head_surface_y_front(lx, lz, head_center, h_rx, h_ry, h_rz, h_bulge) - 0.006
            lash_pts.append((lx, ly, lz, 0.0085 * (1.0 - 0.2 * u * u)))
        lash = make_tube_curve(f"Def_Lash_{s_name}", lash_pts, bevel_resolution=4, resolution_u=8, mat_name="Mat_ChibiHair")

        sx = ex - side_sign * 0.015
        sz = ez + 0.020
        sy = head_surface_y_front(sx, sz, head_center, h_rx, h_ry, h_rz, h_bulge)
        shine1 = make_uv_sphere(
            f"Def_Shine1_{s_name}", radius=0.015,
            loc=(sx, sy - 0.010, sz),
            scale=(1.0, 0.30, 1.12),
            rot=(0.0, 0.0, yaw),
            segments=14, rings=10, mat_name="Mat_EyeShine",
        )
        sx2 = ex + side_sign * 0.016
        sz2 = ez - 0.020
        sy2 = head_surface_y_front(sx2, sz2, head_center, h_rx, h_ry, h_rz, h_bulge)
        shine2 = make_uv_sphere(
            f"Def_Shine2_{s_name}", radius=0.0075,
            loc=(sx2, sy2 - 0.009, sz2),
            scale=(1.0, 0.30, 1.0),
            rot=(0.0, 0.0, yaw),
            segments=10, rings=8, mat_name="Mat_EyeShine",
        )
        face_default_parts.extend([sclera, iris, lash, shine1, shine2])
    face_default_parts.append(build_smile_tube("Def_Smile"))
    face_default_obj = join_objects(face_default_parts, "Face_Default", parent=None, pivot_world=head_pivot_pos)

    # Expression 2: Face_Blink (Soft closed-eye arches)
    face_blink_parts = build_common_face_base("Blink", -0.008)
    for side_sign, s_name in ((-1.0, "R"), (1.0, "L")):
        ex = side_sign * 0.122
        ez = 1.186
        pts = []
        for k in range(6):
            u = (k / 5.0) * 2.0 - 1.0
            lx = ex + u * 0.048
            lz = ez + 0.008 * (u * u)
            ly = head_surface_y_front(lx, lz, head_center, h_rx, h_ry, h_rz, h_bulge) - 0.005
            pts.append((lx, ly, lz, 0.0085))
        face_blink_parts.append(make_tube_curve(f"Blink_Eye_{s_name}", pts, bevel_resolution=4, resolution_u=8, mat_name="Mat_ChibiHair"))
    face_blink_parts.append(build_smile_tube("Blink_Smile"))
    face_blink_obj = join_objects(face_blink_parts, "Face_Blink", parent=None, pivot_world=head_pivot_pos)

    # Expression 3: Face_Happy (Joyful ^ ^ laughing eyes + open happy mouth)
    face_happy_parts = build_common_face_base("Happy", 0.012)
    for side_sign, s_name in ((-1.0, "R"), (1.0, "L")):
        ex = side_sign * 0.122
        ez = 1.192
        pts = []
        for k in range(6):
            u = (k / 5.0) * 2.0 - 1.0
            lx = ex + u * 0.048
            lz = ez + 0.024 - 0.026 * (u * u)
            ly = head_surface_y_front(lx, lz, head_center, h_rx, h_ry, h_rz, h_bulge) - 0.005
            pts.append((lx, ly, lz, 0.009))
        face_happy_parts.append(make_tube_curve(f"Happy_Eye_{s_name}", pts, bevel_resolution=4, resolution_u=8, mat_name="Mat_ChibiHair"))
    mz = 1.080
    my = head_surface_y_front(0.0, mz, head_center, h_rx, h_ry, h_rz, h_bulge)
    face_happy_parts.append(make_uv_sphere(
        "Happy_Mouth", radius=1.0, loc=(0.0, my - 0.004, mz),
        scale=(0.046, 0.012, 0.032), segments=16, rings=10, mat_name="Mat_ChibiMouth",
    ))
    face_happy_obj = join_objects(face_happy_parts, "Face_Happy", parent=None, pivot_world=head_pivot_pos)

    # Expression 4: Face_Surprised (Wide sparkling eyes + raised brows + 'O' mouth)
    face_surp_parts = build_common_face_base("Surp", 0.020)
    for side_sign, s_name in ((-1.0, "R"), (1.0, "L")):
        ex = side_sign * 0.122
        ez = 1.194
        ey = head_surface_y_front(ex, ez, head_center, h_rx, h_ry, h_rz, h_bulge)
        yaw = side_sign * math.radians(20.0)
        face_surp_parts.append(make_uv_sphere(
            f"Surp_Sclera_{s_name}", radius=1.0, loc=(ex, ey + 0.005, ez),
            scale=(0.058, 0.014, 0.072), rot=(math.radians(-4.0), 0.0, yaw),
            segments=20, rings=12, mat_name="Mat_ChibiSclera",
        ))
        face_surp_parts.append(make_uv_sphere(
            f"Surp_Iris_{s_name}", radius=1.0, loc=(ex, ey + 0.001, ez),
            scale=(0.040, 0.015, 0.050), rot=(math.radians(-4.0), 0.0, yaw),
            segments=20, rings=12, mat_name="Mat_ChibiEye",
        ))
        sx = ex - side_sign * 0.014
        sz = ez + 0.018
        sy = head_surface_y_front(sx, sz, head_center, h_rx, h_ry, h_rz, h_bulge)
        face_surp_parts.append(make_uv_sphere(
            f"Surp_Shine_{s_name}", radius=0.014, loc=(sx, sy - 0.010, sz),
            scale=(1.0, 0.30, 1.1), rot=(0.0, 0.0, yaw),
            segments=12, rings=8, mat_name="Mat_EyeShine",
        ))
    mz_s = 1.076
    my_s = head_surface_y_front(0.0, mz_s, head_center, h_rx, h_ry, h_rz, h_bulge)
    face_surp_parts.append(make_uv_sphere(
        "Surp_Mouth", radius=1.0, loc=(0.0, my_s - 0.004, mz_s),
        scale=(0.026, 0.012, 0.032), segments=16, rings=10, mat_name="Mat_ChibiMouth",
    ))
    face_surp_obj = join_objects(face_surp_parts, "Face_Surprised", parent=None, pivot_world=head_pivot_pos)

    # 4) Hair Cap (back + upper forehead band tucked under beanie, cleanly scooped behind ears!)
    bm_hair = bmesh.new()
    hair_rings = []
    u_segs = 48
    v_rings = 14
    for j in range(v_rings + 1):
        v = j / v_rings  # 0 at lower hairline -> 1 at upper crown inside beanie
        ring = []
        for i in range(u_segs):
            # Full 360 around head so there is never a bald seam under the beanie cuff
            theta = 2.0 * math.pi * i / u_segs
            # Angle distance from back (+pi/2) vs front (-pi/2)
            # Front forehead sits higher (phi_min ~ +18 deg), back nape dips lower (phi_min ~ -34 deg),
            # and ears (theta = 0 and pi) scoop cleanly above the ear!
            sin_t = math.sin(theta)  # +1 at back, -1 at front
            cos_t = math.cos(theta)  # +1 at left ear, -1 at right ear
            back_w = 0.5 * (sin_t + 1.0)  # 0 at front, 1 at back
            ear_scoop = 0.22 * (abs(cos_t) ** 4.0) * (1.0 - 0.5 * back_w)
            tuft = 0.025 * math.sin(theta * 14.0) * (1.0 - v) * back_w
            phi_min = math.radians(17.0) * (1.0 - back_w) + math.radians(-33.0) * back_w + ear_scoop + tuft
            phi_max = math.radians(48.0)  # Stops safely inside beanie crown!
            phi = phi_min + v * (phi_max - phi_min)
            # Hair thickness: <= 0.017m outside head surface (beanie cuff is >= +0.055m!)
            r_off = 0.015 * math.sin(min(1.0, v * 3.5) * 0.5 * math.pi) + 0.004
            pt = head_surface_point_dir(theta, phi, head_center, h_rx, h_ry, h_rz,
                                        radial_offset=r_off, z_bulge_low=h_bulge)
            ring.append(bm_hair.verts.new(pt))
        hair_rings.append(ring)

    for j in range(v_rings):
        for i in range(u_segs):
            ni = (i + 1) % u_segs
            bm_hair.faces.new((
                hair_rings[j][i], hair_rings[j][ni],
                hair_rings[j + 1][ni], hair_rings[j + 1][i],
            ))
    bmesh.ops.recalc_face_normals(bm_hair, faces=bm_hair.faces)
    hair_cap_mesh = bpy.data.meshes.new("HairCap")
    bm_hair.to_mesh(hair_cap_mesh)
    bm_hair.free()
    hair_cap = bpy.data.objects.new("HairCap", hair_cap_mesh)
    bpy.context.collection.objects.link(hair_cap)
    sol = hair_cap.modifiers.new(name="Solidify", type="SOLIDIFY")
    sol.thickness = 0.020
    sol.offset = -1.0
    bpy.context.view_layer.objects.active = hair_cap
    hair_cap.select_set(True)
    bpy.ops.object.modifier_apply(modifier=sol.name)
    hair_cap.select_set(False)
    smooth_shade(hair_cap)
    assign_mat(hair_cap, "Mat_ChibiHair")
    head_parts.append(hair_cap)

    # 5) Lush overlapping sculpted forehead bangs & sideburns — cleanly BELOW beanie cuff rim!
    # Every bang stays strictly <= head_r + 0.022 so it NEVER clips through beanie cuff!
    bang_specs = [
        # (theta_start_deg, theta_end_deg, phi_end_deg, r_mid)
        # -90 deg is dead-center front (-Y)
        (-92.0, -104.0, 11.0, 0.044),   # Lush center-right main bang
        (-80.0, -90.0, 14.0, 0.042),    # Center-left bang
        (-106.0, -118.0, 13.0, 0.042),  # Mid-right bang
        (-66.0, -76.0, 12.0, 0.042),    # Mid-left bang
        (-122.0, -134.0, 7.0, 0.038),   # Outer-right temple lock
        (-52.0, -40.0, 7.0, 0.038),     # Outer-left temple lock
        (-140.0, -150.0, -3.0, 0.032),  # Right outer brow lock
        (-40.0, -30.0, -3.0, 0.032),    # Left outer brow lock
        (-156.0, -162.0, -13.0, 0.024), # Right sideburn neatly in front of ear
        (-24.0, -18.0, -13.0, 0.024),   # Left sideburn neatly in front of ear
    ]
    for b_idx, (th0_d, th1_d, phi1_d, r_mid) in enumerate(bang_specs):
        th0 = math.radians(th0_d)
        th1 = math.radians(th1_d)
        phi0 = math.radians(32.0)  # Tucked safely inside cuff!
        phi1 = math.radians(phi1_d)
        pts = []
        for k in range(5):
            s = k / 4.0
            th = th0 + (th1 - th0) * (s ** 1.15)
            ph = phi0 + (phi1 - phi0) * s
            # Stay strictly at head_r + 0.012..0.020 so bangs NEVER poke through beanie!
            r_off = 0.012 + 0.008 * math.sin(s * math.pi)
            pt = head_surface_point_dir(th, ph, head_center, h_rx, h_ry, h_rz,
                                        radial_offset=r_off, z_bulge_low=h_bulge)
            rad = r_mid * (0.85 if k == 0 else (1.0 if k == 1 else (0.86 if k == 2 else (0.54 if k == 3 else 0.16))))
            pts.append((pt.x, pt.y, pt.z, rad))
        bang = make_tube_curve(f"HairBang_{b_idx}", pts, bevel_resolution=5,
                               resolution_u=10, mat_name="Mat_ChibiHair")
        head_parts.append(bang)

    # Cute subtle nape hair tufts peeking out in back view
    for t_idx in range(7):
        th = math.radians(45.0 + t_idx * 15.0)
        pts = []
        for k in range(4):
            s = k / 3.0
            ph = math.radians(-16.0 - s * 22.0)
            r_off = 0.015 + 0.008 * s
            pt = head_surface_point_dir(th, ph, head_center, h_rx, h_ry, h_rz,
                                        radial_offset=r_off, z_bulge_low=h_bulge)
            rad = 0.024 * (1.0 - 0.72 * s)
            pts.append((pt.x, pt.y, pt.z, rad))
        head_parts.append(make_tube_curve(f"NapeTuft_{t_idx}", pts, bevel_resolution=4,
                                          resolution_u=6, mat_name="Mat_ChibiHair"))

    # 6) Cozy Cable-Knit Cream Beanie (Mat_KnitCream)
    # Tilted slightly BACK (-8 deg around X) so front (-Y) rises nicely over forehead bangs
    # and crown + pom-pom sit with adorable cozy beanie silhouette!
    beanie_tilt = math.radians(-8.0)
    cuff_z = 1.385
    cuff_y = 0.010

    beanie_cuff = make_ribbed_ring(
        "BeanieCuff", center_z=cuff_z,
        rx_in=0.318, ry_in=0.296,
        rx_out=0.398, ry_out=0.376,
        height=0.140, ribs=28, rib_amp=0.0085,
        tilt_x=beanie_tilt, y_offset=cuff_y,
        segments=96, rings_z=12, mat_name="Mat_KnitCream",
    )
    head_parts.append(beanie_cuff)

    # Tall cozy domed cable-knit crown seated cleanly inside top of cuff
    crown_base = Vector((0.0, cuff_y, cuff_z)) + (Matrix.Rotation(beanie_tilt, 4, "X") @ Vector((0.0, 0.0, 0.045)))
    beanie_crown = make_beanie_crown(
        "BeanieCrown", base_center=crown_base,
        rx_base=0.368, ry_base=0.348, height=0.285,
        tilt_x=beanie_tilt, ribs=14, cable_amp=0.012,
        segments=96, rings_z=24, mat_name="Mat_KnitCream",
    )
    head_parts.append(beanie_crown)

    # Big fluffy pom-pom seated cleanly right on top of the crown apex!
    pom_center = crown_base + (Matrix.Rotation(beanie_tilt, 4, "X") @ Vector((0.0, 0.0, 0.285 + 0.062)))
    pompom = make_fluffy_pompom("BeaniePomPom", center=pom_center, radius=0.105, mat_name="Mat_KnitCream")
    head_parts.append(pompom)

    head_pivot_obj = join_objects(head_parts, "HeadPivot", parent=root, pivot_world=head_pivot_pos)
    for face_obj in (face_default_obj, face_blink_obj, face_happy_obj, face_surp_obj):
        if face_obj is not None:
            face_obj.parent = head_pivot_obj
            face_obj.matrix_parent_inverse = Matrix.Identity(4)
            face_obj.location = Vector((0.0, 0.0, 0.0))
            face_obj.rotation_euler = Euler((0.0, 0.0, 0.0), "XYZ")

    # Export Char_StarAngler.fbx
    out_path = os.path.join(PROJECT_ROOT, "Assets", "_Project", "Art", "Models", "Char_StarAngler.fbx")
    export_fbx(out_path)
    return out_path


# ============================================================================
# 2. BUILD PROP_DRIFTWOODLANTERNROD.FBX
# ============================================================================

def rod_point_and_radius(t):
    """
    Smooth parametric driftwood fishing rod curve in Blender coords.
    t = 0.0 at hand grip (0, 0, 0), t = 1.0 at slender tip (~2.15m arc length).
    Negative t (-0.11 .. 0.0) is the short handle butt below the fist.
    Curves upward (+Z) and forward (-Y).
    """
    if t < 0.0:
        # Straight-ish handle butt extending below the hand grip
        y = -0.05 * t  # slight +Y behind grip
        z = 2.02 * t
        r = 0.026 + 0.002 * abs(t) / 0.11
        return Vector((0.0, y, z)), r

    # Gentle natural driftwood arc upward (+Z) and forward (-Y)
    x = 0.014 * math.sin(t * math.pi * 1.35)  # subtle organic driftwood character
    y = -(0.08 * t + 0.48 * (t ** 2.15))
    z = 2.06 * t - 0.08 * (t ** 2.6)
    r = 0.026 * ((1.0 - t) ** 0.72) + 0.009 * (t ** 0.72)
    return Vector((x, y, z)), r


def build_driftwood_lantern_rod():
    clear_scene()

    rod_root = make_empty("DriftwoodLanternRodRoot", location=(0.0, 0.0, 0.0))
    rod_parts = []

    # 1) Main tapered driftwood rod shaft (t = -0.11 .. 1.00)
    shaft_pts = []
    n_samples = 22
    for k in range(n_samples):
        t = -0.11 + (1.11) * (k / (n_samples - 1))
        p, r = rod_point_and_radius(t)
        shaft_pts.append((p.x, p.y, p.z, r))
    shaft = make_tube_curve("RodShaft", shaft_pts, bevel_resolution=8, resolution_u=18,
                            mat_name="Mat_CocoaWood")
    rod_parts.append(shaft)

    # 2) Subtle dark timber grip wrap around handle (t = -0.095 .. +0.085)
    grip_pts = []
    for k in range(8):
        t = -0.095 + 0.180 * (k / 7.0)
        p, r = rod_point_and_radius(t)
        grip_pts.append((p.x, p.y, p.z, r + 0.0045))
    grip = make_tube_curve("RodGripWrap", grip_pts, bevel_resolution=8, resolution_u=10,
                           mat_name="Mat_DarkTimber")
    rod_parts.append(grip)

    # Brass butt cap & grip collar rings
    p_butt, r_butt = rod_point_and_radius(-0.11)
    butt_cap = make_uv_sphere("RodButtCap", radius=r_butt + 0.003, loc=p_butt,
                              scale=(1.0, 1.0, 0.8), segments=16, rings=10, mat_name="Mat_Brass")
    rod_parts.append(butt_cap)

    for t_col in (-0.095, 0.085):
        pc, rc = rod_point_and_radius(t_col)
        col_ring = make_cylinder(f"GripCollar_{t_col:.2f}", radius=rc + 0.0065, depth=0.016,
                                 loc=pc, vertices=20, bevel_w=0.003, mat_name="Mat_Brass")
        rod_parts.append(col_ring)

    # 3) 4 delicate brass line-guide rings neatly mounted on underside (-Y / -Z) of rod shaft
    guide_ts = [0.28, 0.48, 0.66, 0.86]
    for g_idx, gt in enumerate(guide_ts):
        p0, r0 = rod_point_and_radius(gt)
        p_next, _ = rod_point_and_radius(min(1.0, gt + 0.02))
        tang = (p_next - p0).normalized()
        # Underside direction (pointing toward -Y / -Z perpendicular to shaft)
        under = Vector((0.0, -tang.z, tang.y)).normalized()
        if under.y > 0:
            under = -under

        # Small brass mount band around shaft
        band = make_uv_sphere(f"GuideBand_{g_idx}", radius=r0 + 0.004, loc=p0,
                              scale=(1.0, 1.0, 1.3), segments=14, rings=10, mat_name="Mat_Brass")
        rod_parts.append(band)

        # Delicate brass eyelet ring hanging slightly under shaft
        ring_r = 0.018 - 0.002 * g_idx
        ring_center = p0 + under * (r0 + ring_r + 0.004)
        bpy.ops.mesh.primitive_torus_add(
            major_radius=ring_r, minor_radius=0.0038,
            major_segments=20, minor_segments=8,
            location=ring_center,
            rotation=(math.radians(90.0), 0.0, 0.0),
        )
        eyelet = bpy.context.active_object
        eyelet.name = f"GuideRing_{g_idx}"
        smooth_shade(eyelet)
        assign_mat(eyelet, "Mat_Brass")
        rod_parts.append(eyelet)

    # Tip brass eyelet at t = 1.0
    p_tip, r_tip = rod_point_and_radius(1.0)
    tip_ring = make_uv_sphere("RodTipCap", radius=r_tip + 0.003, loc=p_tip,
                              segments=14, rings=10, mat_name="Mat_Brass")
    rod_parts.append(tip_ring)

    # 4) Tiny brass hook at ~78% up the rod shaft for the hanging lantern
    hook_t = 0.78
    p_hook_base, r_hook = rod_point_and_radius(hook_t)
    hook_band = make_uv_sphere("LanternHookBand", radius=r_hook + 0.005, loc=p_hook_base,
                               scale=(1.0, 1.0, 1.4), segments=16, rings=10, mat_name="Mat_Brass")
    rod_parts.append(hook_band)

    hook_pts = [
        (p_hook_base.x, p_hook_base.y - r_hook, p_hook_base.z, 0.0045),
        (p_hook_base.x, p_hook_base.y - r_hook - 0.025, p_hook_base.z - 0.015, 0.0040),
        (p_hook_base.x, p_hook_base.y - r_hook - 0.032, p_hook_base.z - 0.042, 0.0040),
        (p_hook_base.x, p_hook_base.y - r_hook - 0.016, p_hook_base.z - 0.052, 0.0038),
    ]
    hook_mesh = make_tube_curve("LanternHook", hook_pts, bevel_resolution=5, resolution_u=10,
                                mat_name="Mat_Brass")
    rod_parts.append(hook_mesh)

    join_objects(rod_parts, "RodShaft_Mesh", parent=rod_root, pivot_world=(0.0, 0.0, 0.0))

    # 5) Separate child pivot LanternSwingPivot hanging STRAIGHT DOWN (-Z) beneath the hook!
    lantern_pivot_pos = Vector((p_hook_base.x, p_hook_base.y - r_hook - 0.028, p_hook_base.z - 0.046))
    lantern_parts = []

    lx, ly, lz = lantern_pivot_pos.x, lantern_pivot_pos.y, lantern_pivot_pos.z

    # Top hanging brass ring & slender hanger stem (dz = 0.00 .. -0.09)
    bpy.ops.mesh.primitive_torus_add(
        major_radius=0.016, minor_radius=0.0038,
        major_segments=18, minor_segments=8,
        location=(lx, ly, lz - 0.012),
        rotation=(math.radians(90.0), 0.0, 0.0),
    )
    top_ring = bpy.context.active_object
    top_ring.name = "LanternTopRing"
    smooth_shade(top_ring)
    assign_mat(top_ring, "Mat_Brass")
    lantern_parts.append(top_ring)

    hanger_rod = make_cylinder("LanternHanger", radius=0.0045, depth=0.068,
                               loc=(lx, ly, lz - 0.058), vertices=12, mat_name="Mat_Brass")
    lantern_parts.append(hanger_rod)

    # Domed brass lantern cap (dz = -0.090 .. -0.155)
    cap_profile = [
        (0.088, lz - 0.158),
        (0.084, lz - 0.146),
        (0.066, lz - 0.132),
        (0.050, lz - 0.112),
        (0.028, lz - 0.096),
        (0.012, lz - 0.088),
    ]
    lantern_cap = make_lathe("LanternBrassCap", cap_profile, segments=28,
                             loc=(lx, ly, 0.0), mat_name="Mat_Brass")
    lantern_parts.append(lantern_cap)

    # Glowing warm amber glass core (dz = -0.156 .. -0.305)
    glass_profile = [
        (0.048, lz - 0.305),
        (0.058, lz - 0.275),
        (0.064, lz - 0.230),
        (0.058, lz - 0.185),
        (0.048, lz - 0.156),
    ]
    lantern_glass = make_lathe("LanternGlowCore", glass_profile, segments=28,
                               loc=(lx, ly, 0.0), mat_name="Mat_LanternGlow")
    lantern_parts.append(lantern_glass)

    # 4 slender vertical dark-timber cage bars cleanly outside the glass core (r = 0.072)
    for c_idx in range(4):
        ang = math.radians(45.0 + c_idx * 90.0)
        bx = lx + 0.072 * math.cos(ang)
        by = ly + 0.072 * math.sin(ang)
        bar = make_cylinder(f"LanternCageBar_{c_idx}", radius=0.0055, depth=0.156,
                            loc=(bx, by, lz - 0.230), vertices=10, mat_name="Mat_DarkTimber")
        lantern_parts.append(bar)

    # Flat stepped brass base (dz = -0.302 .. -0.342) + tiny bottom finial
    base_profile = [
        (0.014, lz - 0.354),
        (0.026, lz - 0.340),
        (0.072, lz - 0.336),
        (0.080, lz - 0.320),
        (0.076, lz - 0.302),
    ]
    lantern_base = make_lathe("LanternBrassBase", base_profile, segments=28,
                              loc=(lx, ly, 0.0), mat_name="Mat_Brass")
    lantern_parts.append(lantern_base)

    join_objects(lantern_parts, "LanternSwingPivot", parent=rod_root, pivot_world=lantern_pivot_pos)

    out_path = os.path.join(PROJECT_ROOT, "Assets", "_Project", "Art", "Models", "Prop_DriftwoodLanternRod.fbx")
    export_fbx(out_path)
    return out_path


def main():
    char_path = build_star_angler()
    rod_path = build_driftwood_lantern_rod()
    print(f"[DONE] Built:\n  - {char_path}\n  - {rod_path}")


if __name__ == "__main__":
    main()

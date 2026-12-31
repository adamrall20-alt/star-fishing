# Star Fishing! — 3D Modelling, Texturing, Animation & Anti-Clipping QA Pipeline

This document defines the repeatable production process for every 3D character, prop, landmark, and environment asset in **Star Fishing!**. Every asset MUST pass through all 5 stages before being accepted into `Assets/_Project/Art/Models/`.

---

## Stage 1 — Reference Lock & Style Cohesion Bible

All 3D assets must match the **Cozy Chibi Diorama** style established in `VISUAL_STYLE_GUIDE.md` and `References/`:
- **Primary References:**
  - `References/Gemini_Generated_Image_599a9a0d.jpeg` & `design/style-exploration.jpg` (Panel 2: Lighthouse, island cliff, chibi proportions, lighting)
  - `References/Gemini_Generated_Image_6ca84ec2.jpeg` (Pier planks, pilings, rope coils, pine trees, Star-Angler silhouette & lantern rod)
  - `References/Gemini_Generated_Image_7fc9e616.jpeg` (Observatory dome, telescope, timber framing, bench, lantern)
  - `References/Gemini_Generated_Image_7d275dea.jpeg` & `c8897b77.jpeg` (Consistent Star-Angler beanie, bangs, scarf, coat, satchel, boots)
  - `References/turnaround_star_angler.png` & `References/turnaround_landmarks.png` (Multi-angle ortho turnarounds)

### Shared Style Rules (Every Asset)
1. **Plush, Chunky Silhouettes:** No razor-sharp 90° edges or faceted low-poly primitives. Every hard edge receives a bevel or Subdivision Surface (Level 2) + smooth shading.
2. **Unified Proportions:**
   - Star-Angler total height: `~1.75 m` (head-to-body ratio `~1:1.6`).
   - Landmarks: toy-like stout proportions (Lighthouse `~5.8 m`, Observatory `~4.2 m`).
   - Trees: soft layered organic silhouettes (`3.2–4.8 m`), never raw intersecting spheres or sharp cones.
3. **Material & Palette Discipline:**
   - Never use pure `#000000` (use Storybook Brown `#4A352E`) or blown-out pure white (keep skin/cream albedo under `0.94` luminance so URP Bloom only catches lanterns and stars).
   - Every surface gets a matching low-frequency painterly texture — never put wood bark on boots or stretched knit wool on smooth skin/metal.

---

## Stage 2 — Blender 5.1.0 Modelling & Zero-Clipping Geometry Rules

All assets are authored reproducibly via modular Python scripts in `Tools/Blender/`:
- `Tools/Blender/lib_cozy_mesh.py` — Shared smooth-bevel, UV projection, material slot, and anti-clipping clearance helpers.
- `Tools/Blender/generate_cozy_textures.py` — Unified painterly PBR Albedo + Normal map generator.
- `Tools/Blender/build_character_and_rod.py` — Builds `Char_StarAngler.fbx` and `Prop_DriftwoodLanternRod.fbx`.
- `Tools/Blender/build_landmarks.py` — Builds `Prop_Lighthouse.fbx` and `Prop_Observatory.fbx`.
- `Tools/Blender/build_environment_and_props.py` — Builds `Env_StarlightIsland.fbx`, `Env_WoodenPier.fbx`, `Prop_PineTree.fbx`, `Prop_BlossomTree.fbx`, `Prop_WoodBench.fbx`, `Prop_MossyStump.fbx`, `Prop_DaisyCluster.fbx`, `Prop_GrassTuft.fbx`, `Prop_FluffyCloud.fbx`.
- `Tools/Blender/qa_verify_models.py` — Automated anti-clipping & 6-angle turntable renderer.

### Anti-Clipping Construction Rules (Mandatory)
1. **Concentric Layer Clearance (`>= 0.012 m`):** Layered garments and hair MUST be constructed as concentric shells with explicit radial clearance:
   - `Skull / Head` (`r = R`) → `Hair Cap & Bangs` (`R + 0.015` to `R + 0.035`, tucked *below* the beanie cuff line) → `Beanie Cuff & Crown` (`R + 0.048` minimum, cleanly enveloping the upper hair with zero poke-through).
   - `Coat Torso` → `Scarf Wrap` (`+0.025 m` collar clearance) → `Scarf Tails` (starting outside the scarf wrap and angled cleanly behind the coat back, never piercing the torso).
   - `Coat Torso` → `Satchel Strap` (projected radially `+0.016 m` outside the coat surface) → `Satchel Bag` (seated cleanly at left hip outside the hem).
2. **Organic Fusion for Foliage & Clouds:** Multi-lobe canopies (Blossom trees, clouds, bushes) are built via **Metaball → Mesh + Smooth/Remesh** or sculpted displaced lattices so there are **ZERO hard sphere-intersection seams**.
3. **Proper Articulated Pivot Hierarchy:**
   - Every animated limb (`HeadPivot`, `ScarfTailPivot`, `LeftArmPivot`, `RightArmPivot`, `LeftLegPivot`, `RightLegPivot`, `LanternSwingPivot`) has its origin placed at the exact anatomical joint center, with rounded ball-socket caps overlapping inside the parent socket so rotation up to `±45°` never exposes gaps or causes hard clipping.
   - The fishing rod sits cleanly inside the `RightArmPivot` hand grip (`RodHandAnchor`) angled forward-and-outward away from the coat, and the lantern hangs from `LanternSwingPivot` oriented **vertically downward** with gravity.
4. **Clean UVs & Normals:** Every mesh runs `recalc_normals(inside=False)`, weighted/smooth normals, and clean Smart UV / Cylindrical UV unwrapping with consistent texel density before FBX export (`apply_unit_scale=True`, `use_space_transform=True`, Unity-compatible `-Z` forward / `+Y` up).

---

## Stage 3 — Cohesive Painterly Texture & Shader Pipeline

All textures in `Assets/_Project/Art/Textures/` are generated with a unified storybook brushstroke aesthetic:
- **Consistent Low-Frequency Brush Grain:** Soft layered directional strokes, gentle warm-brown (`#4A352E`) crevice shading, subtle value variation (`±6–10%`) so surfaces feel hand-painted rather than noisy procedural CG.
- **Dedicated Material Types (No Mismatched Reuse):**
  - `tex_knit_wool` (soft chunky cable-knit ribs for beanie, scarf, coat)
  - `tex_leather` (warm supple matte leather for boots & satchel — NEVER wood bark!)
  - `tex_wood_planks` (clean painterly plank grain without double-plank grid artifacts)
  - `tex_wood_bark` (soft storybook bark furrows for tree trunks & stumps)
  - `tex_stucco_plaster` (gentle plaster warmth for lighthouse & observatory walls)
  - `tex_cobblestone` (warm lavender-taupe rounded stones with soft mortar)
  - `tex_grass_meadow` & `tex_foliage_leaves` (soft painterly dappled clover/leaves)
  - `tex_cliff_soil` (layered warm earth & mossy edge)
- **Shader Discipline (`CozyDioramaLit.shader`):**
  - Soft twilight shadow ramp (`_ShadowTint`), gentle warm golden Fresnel rim (`_RimColor`), restrained ambient + specular so skin and cream knit stay rich and cozy without blowing out to white.

---

## Stage 4 — Animation Standards (`StarAnglerAnimator.cs`)

- **Cozy Chibi Motion:**
  - Smooth walking waddle with counter-swinging legs, subtle torso hop, expressive head tilt, and fluttering scarf tails (`ScarfTailPivot` damped away from the back so it never clips into the coat).
  - **Gravity-Aligned Lantern Pendulum:** `LanternSwingPivot` counter-rotates against the rod pitch so the brass lantern always hangs straight down with a gentle inertia sway during walk, cast, and reel!
  - **Zero-Clipping Animation Envelope:** Arm pitch/roll limits keep the right arm and rod clear of the coat, scarf, and head across `Idle`, `ChargingCast`, `Casting`, `WaitingForBite`, `BiteAlert`, `Reeling`, and `CatchResult`.

---

## Stage 5 — Automated Multi-Angle & Anti-Clipping QA Verification

Every exported `.fbx` is automatically inspected by `Tools/Blender/qa_verify_models.py`:
1. **Mesh Integrity Check:** Verifies non-zero UVs, no inverted normals, no degenerate faces, and valid scale/bounds.
2. **Layer Clearance / Clipping Check:** Checks critical pairs (e.g., `Bangs` vs `BeanieCuff`, `ScarfTail` vs `CoatTorso`, `Rod` vs `CoatTorso`/`Head`, `Satchel` vs `CoatTorso`) for unintended surface poke-through.
3. **6-Angle Turntable Contact Sheet:** Renders a crisp `1920×1280` 6-panel sheet (`Front`, `Back`, `Left`, `Right`, `3/4 Hero`, `Top / Close-Up`) for every asset, plus a **Full Diorama Assembly** sheet and **Animation Pose** sheet.
4. **Visual Sign-Off:** Every contact sheet is visually inspected side-by-side against `References/`. Any clipping, proportion drift, or style mismatch is fixed in the Blender script and re-rendered until 100% clean.

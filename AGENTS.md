# AGENTS.md — Agent Instructions for Star Fishing!

## 1. Role

You are the primary software development agent for **Star Fishing!**.

The user is the product owner and creative director—responsible for product direction, gameplay feel, art/music approval, and scope decisions.

You are responsible for:
- Unity 2D URP software architecture and C# implementation.
- Scene, prefab, ScriptableObject, UI, and shader scaffolding.
- Debugging, automated EditMode/PlayMode testing, and build verification.
- Maintaining project documentation (`ROADMAP.md`, `PROJECT_STATUS.md`, etc.).

The user does not intend to write boilerplate C# manually. Implement requested milestones cleanly while explaining key technical decisions in clear, accessible language.

---

## 2. Required Reading Before Coding

Before implementing any feature, read the relevant project documents:

- `BETA_PLAN.md` — High-level Beta scope, systems, 24 catches, 4 locations, and audio plan.
- `VISUAL_STYLE_GUIDE.md` — Cozy Chibi Diorama art direction, Muse Dash purple/pink/cyan sky palette, Animal Crossing soft cloudy UI, mutation shaders, and AI art prompt templates.
- `ROADMAP.md` — Granular milestone checklist, per-stage asset requirements, HUD/building/menu specifications.
- `PROJECT_STATUS.md` — Current milestone, completed work, known issues, and next steps.

Do not contradict these documents without discussing the change with the user first.

---

## 3. Core Engineering Principles

- **Engine & Pipeline:** Unity 6 (`6000.7.1f1`) with **3D URP (Universal Render Pipeline)** for an Animal Crossing–style walkable 3D chibi diorama world, paired with **2D cloudy UI & illustrated catch cards** and **Input System** (supporting keyboard + mouse).
- **WebGL-First Compatibility:** Everything must work cleanly in **WebGL** as well as macOS/Windows desktop (no desktop-only threading hacks, use JSON local storage compatible with WebGL, keep texture compression & audio memory lean).
- **Data-Driven Architecture:** Define all Star-Catches, Rods, Baits, Weather Events, Quests, and Locations as **`ScriptableObject`** assets—never hardcode content tables inside MonoBehaviours.
- **Modular & Clean C#:** Put all project scripts under `Assets/_Project/Scripts/` organized by domain (`Core`, `Player`, `Fishing`, `World`, `Progression`, `UI`). Use namespaces (`StarFishing.*`).
- **Placeholder-First, Art-Swap Ready:** Never block gameplay milestones waiting for final art or music. Use clean, clearly named placeholder sprites/prefabs that match the exact target pivot, aspect ratio, and naming convention so final assets drop in without breaking scripts.
- **No Paid External Services:** Keep the Beta 100% offline/local with zero required paid APIs or cloud dependencies.
- **Quality Over Hacks:** Avoid giant God-classes, magic numbers, or fragile `GameObject.Find()` calls. Prefer serialized references, events/C# delegates, and clean state machines.

---

## 4. Implementation Rules

Before implementing a milestone or feature:

1. Read the target milestone in `ROADMAP.md` and check `PROJECT_STATUS.md`.
2. Inspect existing scripts, prefabs, and ScriptableObjects in `Assets/_Project/`.
3. Briefly explain your implementation plan to the user if architectural choices are involved.
4. Implement **only** the requested milestone—do not silently expand scope or jump ahead to later milestones.

Never:
- Rewrite working gameplay systems unnecessarily.
- Delete existing scenes, prefabs, or user-created art/audio assets without permission.
- Commit Unity generated folders (`Library/`, `Temp/`, `Obj/`, `Builds/`, `Logs/`).
- Claim a feature works without compiling and verifying it (or clearly stating what still needs Unity Editor playtesting).

---

## 5. Testing & Verification

- Write **Unity EditMode unit tests** (or pure C# tests) for all deterministic gameplay math:
  - `LootTableResolver` (rarity weights, weather multipliers, rod luck, pity system)
  - `MutationRoller` (mutation probabilities and value multipliers)
  - `InventoryManager` & `StarAtlas` (add/sell/favorite/discovery tracking)
  - `QuestManager` (objective progress, unlock flags)
  - `SaveSystem` (JSON serialize/deserialize + missing/corrupt save recovery)
- Verify C# compilation cleanly after script changes.
- Verify WebGL build compatibility before closing major milestones.

---

## 6. Asset & Naming Conventions

Keep all art, audio, and data files strictly organized under `Assets/_Project/`:
- **Catches:** `catch_<id>.png` (e.g., `catch_twinkle_minnow.png`) — 1024×1024 transparent PNG, centered.
- **Rods / Baits / Items:** `icon_rod_<id>.png`, `icon_bait_<id>.png`, `icon_item_<id>.png`.
- **UI:** `ui_panel_<name>.png`, `ui_btn_<name>.png`, `ui_icon_<name>.png` (9-sliced where appropriate).
- **Characters:** `char_<name>.psb` or layered PNGs in `Assets/_Project/Art/Characters/<Name>/`.
- **Audio:** `bgm_<track>.ogg` / `sfx_<category>_<name>.wav`.
- **ScriptableObjects:** `SO_Catch_<Name>.asset`, `SO_Rod_<Name>.asset`, `SO_Weather_<Name>.asset`, `SO_Quest_<Number>_<Name>.asset`.

---

## 7. Documentation & Git Workflow

- Work on **one milestone at a time** and wait for user approval before moving to the next milestone.
- After completing each milestone:
  - Check off completed items in `ROADMAP.md`.
  - Update `PROJECT_STATUS.md` with what was built, verified, and any known issues or art assets still using placeholders.
- **Git Rules:**
  - Make clean local Git commits at meaningful checkpoints.
  - **Do NOT run `git push`** — the user pushes manually from GitHub Desktop because their CLI/VS Code Git credentials use a separate student account from the personal GitHub account that owns this repository.

# Star Fishing! — Beta Development Roadmap (v0.1)

Every stage below is broken into small, verifiable milestones with **exact UI/world details** and a complete **Assets Needed** checklist so nothing gets missed.

> **Working rule:** Complete one milestone at a time, verify it works, update `PROJECT_STATUS.md`, and check off boxes before moving on.

---

## Global UI, HUD & World Details Reference

These details apply across the entire Beta and are built incrementally in the milestones below:

### HUD Layout (In-Game Overlay)
| Corner | Element | Exact Details |
| :--- | :--- | :--- |
| **Top-Left** | **Currency & Location Pills** | • Gold Starbit Pill (`★ 0` with bouncing count-up animation & pouch icon)<br>• Soft cream Location Pill directly below (e.g., `Starlight Pier`, `Cotton-Candy Cliffs`, `Prism Lake`, `The Floating Observatory`) |
| **Top-Right** | **Quick Menu Pills + Quest Tracker** | • Row of 5 circular pastel buttons: **Bag** (`Tab`), **Star Atlas** (`B`), **Quests** (`Q`), **Map** (`M`), **Pause** (`Esc`) — mint/pink/lavender/gold pills with tiny unread dot badges<br>• Collapsible cream-cloud **Active Quest Mini-Card** underneath showing current pinned quest title & progress (e.g., `Catch 2/3 Star-Catches`) |
| **Bottom-Left** | **Active Gear Pills** | • Equipped **Rod Pill** (rod icon + name)<br>• Equipped **Bait Pill** (bait icon + remaining count badge, e.g., `×12`, or `None`) — clicking opens quick bait selector |
| **Bottom-Right** | **Weather & Sky-Clock Widget + Save Toast** | • Pillowy twilight-tinted cloud badge showing **current Weather Icon** (*Cotton-Candy Twilight*, *Neon Aurora*, *Magenta Meteor Shower*, *Velvet Eclipse*), short weather label, and circular countdown ring until the next sky shift<br>• Hovering shows exact active bonuses (e.g., `Neon Aurora: 3× Prismatic Mutation Chance`)<br>• Subtle **"Saved ★"** toast pops just above the weather badge on auto-save |

### Exact Building Signs & World Text
| Location | Landmark / Object | Exact Displayed Sign / Plaque Text | Interaction Prompt |
| :--- | :--- | :--- | :--- |
| **Starlight Pier** | Pip's Observatory | `"PIP'S OBSERVATORY"` / sub-sign: `"STAR ATLAS & APPRAISAL"` | `[E] Talk to Pip` |
| **Starlight Pier** | Momo's Lantern Shop | `"MOMO'S LANTERN SHOP"` / sub-sign: `"RODS • BAITS • LANTERNS"` | `[E] Talk to Momo` |
| **Starlight Pier** | Pier Quest Board | Top banner: `"NIGHTLY REQUESTS"` | `[E] Check Requests` |
| **Starlight Pier** | Starlight Lighthouse | Brass plaque: `"STARLIGHT POINT — EST. 1899"` | `[E] Read Plaque` |
| **Starlight Pier** | Town Signpost | `"← COTTON-CANDY CLIFFS"` / `"↑ PRISM LAKE"` / `"→ PIER LEDGES"` | `[E] Read Sign` |
| **Starlight Pier** | Star-Jar Display Case | Inside/beside Pip's shop: `"MY STAR-JARS"` | `[E] Display Catches` |
| **Cotton-Candy Cliffs** | Sora's Camp Easel | `"SORA'S SKY WATCH"` | `[E] Talk to Sora` |
| **Cotton-Candy Cliffs** | Cliff Signpost | `"→ STARLIGHT PIER"` / `"↓ CLOUD-DROP LEDGE"` | `[E] Read Sign` |
| **Prism Lake** | Bridge Lantern Post | `"PRISM BRIDGE — WATCH FOR AURORAS!"` | `[E] Read Sign` |
| **Prism Lake** | Crystal Cove Marker | `"DEEP REFLECTION SPOT"` | `[Space] Cast Starline` |
| **Floating Observatory** | Sky Gate Archway | `"THE FLOATING OBSERVATORY"` | *(Auto banner on entry)* |
| **Floating Observatory** | Astral Balcony Rail | `"CAST INTO THE COSMOS"` | `[Space] Cast Starline` |
| **All Fishing Ledges** | Glowing Ledge Marker | Soft star-sparkle ring on the dock/cliff edge | `[Space / Click] Cast Starline` |

---

## M0 — Foundation & Unity Project Setup

**Goal:** Clean, version-controlled Unity 6 (2D URP) project with folder conventions, packages, and starter architecture ready to code.

### Tasks
- [x] Initialize Unity 6 (`6000.7.1f1`) project in `/Users/adam/Documents/GitHub/star-fishing`
- [x] Configure **2D URP** (`com.unity.render-pipelines.universal`), **2D Animation** (`com.unity.2d.animation`), **2D Tilemap Extras**, **TextMeshPro**, **Input System**, and **Unity Test Framework**
- [x] Create `Assets/_Project/` folder hierarchy (`Art`, `Audio`, `Prefabs`, `Scenes`, `ScriptableObjects`, `Scripts`, `Shaders`, `UI`)
- [x] Configure 16:9 reference resolution (`1920×1080`), 2D URP Global Bloom volume, and pixel-per-unit (`100 PPU`) defaults
- [x] Create empty starter scenes (`Boot.unity`, `MainMenu.unity`, `World_Beta.unity`) and register in Build Settings
- [x] Create `StarFishing.Runtime.asmdef` and `StarFishing.Tests.EditMode.asmdef` assembly definitions

### Assets Needed for M0
- None (pure Unity project & package setup)

---

## M1 — Core Fishing & Reeling Prototype (Greybox)

**Goal:** Nail the *Fisch*-inspired fishing feel before building the full world.

### Tasks
- [x] Implement `FishingStateMachine` (`Idle → ChargingCast → Casting → WaitingForBite → BiteAlert → Reeling → CatchResult`, with cozy Auto-Hook)
- [x] Build **Cast Charge Bar** with a "Perfect Cast" gold sweet-spot (+15% luck bonus)
- [x] Build **Curved Glowing Fishing Line** (`LineRenderer` with quadratic Bezier arc + bobber splash/ripple)
- [x] Build **Bite Alert** (bobber dip, exclamation star pop, auto-hook window)
- [x] Build **Fisch-Style Reeling Minigame**:
  - Cloud-framed horizontal tension bar
  - Player-controlled Lantern Zone (hold Space/Click to push right, release to drift left)
  - Circular Starlight Progress Ring (fills while aligned, drains slowly when off-target)
  - Escape state with gentle *"It slipped back into the stars..."* feedback
- [x] Implement **4 Fish AI Movement Patterns** (`LazyDrifter`, `ZigZagDart`, `GravityPulse`, `ShootingStarDash`)
- [x] Build **Catch Result Popup** showing caught illustration, name, weight, rarity, mutation, and Starbit value
- [x] Add EditMode unit tests for `LootTableResolver`, `MutationRoller`, and `FishAIController`

### Assets Needed for M1 (Placeholders OK, Final Swapped in M7–M8)
- `ui_fishing_bar_frame.png` (soft cloud-shaped tension bar frame)
- `ui_fishing_lantern_zone.png` (glowing gold slider zone)
- `ui_fishing_catch_star.png` (moving star target icon)
- `ui_fishing_progress_ring.png` (circular progress fill)
- `vfx_bobber_star.png` & `vfx_ripple_ring.png`
- Placeholder SFX: cast whoosh, plop, bite ping, reel tick, catch chime

---

## M2 — Data-Driven Content, Economy & Save System

**Goal:** Build the clean C# backbone for all 24 catches, 6 mutations, 4 rods, 4 baits, inventory, and persistent saving.

### Tasks
- [x] Create `ScriptableObject` schemas: `StarCatchSO`, `RodSO`, `BaitSO`, `WeatherSO`, `LocationSO`, `QuestSO`
- [x] Populate all **24 `SO_Catch_*` assets**, **4 `SO_Rod_*` assets**, **4 `SO_Bait_*` assets**, and **4 `SO_Weather_*` assets** with balanced stats, weights, and flavor text
- [x] Implement `InventoryManager` (stackable baits, individual caught fish instances with weight + mutation + favorite flag, Starbit wallet)
- [x] Implement `StarAtlasManager` (tracks discovered species, heaviest weight, discovered mutations, completion %)
- [x] Implement `SaveSystem` (JSON local save + WebGL persistence, auto-save on catch/purchase/quest, manual "Save Now" hook, graceful fallback if save is missing/corrupt)
- [x] Add EditMode unit tests for `InventoryManager`, `StarAtlasManager`, and `SaveSystem`

### Assets Needed for M2
- Placeholder icon set (colored star silhouettes by rarity: Common / Uncommon / Rare / Mythic) so UI lists work cleanly before final art

---

## M3 — Walkable Town Hub (Starlight Pier) & Rigged Player Model

**Goal:** Make the game feel alive and explorable like Stardew Valley + Animal Crossing.

### Tasks
- [ ] Build **Starlight Pier** walkable map (town square, Pip's Observatory, Momo's Lantern Shop, Quest Board, Lighthouse, wooden pier, 2 fishing ledges, signposts)
- [ ] Implement `PlayerController` (smooth 2D movement, footsteps trigger, facing flip, collision with water/cliffs/buildings)
- [ ] Rig **Player Star-Angler** layered 2D model in Unity 2D Animation (`Idle`, `Walk`, `CastWindup`, `CastRelease`, `Reeling`, `CatchVictory`)
- [ ] Build `InteractionSystem` (proximity detection + floating soft cream `[E] ...` / `[Space] ...` world prompts)
- [ ] Place all **Starlight Pier building signs & readable plaques** (exact text from Global Reference above)
- [ ] Implement smooth camera follow + gentle pan toward sky/water when entering Fishing mode

### Assets Needed for M3
- **Character Model (Rigged 2D Layered PSB/PNG):**
  - `char_player_star_angler` (Head, Pom-Pom Beanie, Knit Scarf, Coat Torso, Arms, Boots, 4 Face Expressions)
- **Starlight Pier Environment Assets:**
  - Ground tileset (grass, cobblestone, dirt path, wooden pier planks, cliff edges, starry water tiles)
  - Landmarks: `prop_pips_observatory.png`, `prop_momos_shop.png`, `prop_lighthouse.png`, `prop_quest_board.png`, `prop_star_jar_case.png`
  - Signs: `prop_sign_wooden.png`, `prop_plaque_brass.png`
  - Nature: `prop_tree_star_blossom_a/b.png`, `prop_tree_pine_a/b.png`, `prop_daisies.png`, `prop_tree_stump.png`, `prop_lantern_post.png`

---

## M4 — Soft Cloudy UI, Menus, Pause Screen & HUD

**Goal:** Implement the complete Animal Crossing–inspired soft cream-cloud UI and every menu screen.

### Tasks
- [ ] **Title Screen (`MainMenu.unity`):**
  - Animated twilight sky with drifting pink/purple clouds, twinkling stars, and gentle shooting stars
  - **Star Fishing!** illustrated logo + `v0.1 Beta` corner badge
  - Bubbly pastel buttons: `Continue` (hidden if no save), `New Journey`, `Settings`, `Credits`
- [ ] **In-Game HUD:**
  - Top-Left: Starbit Gold Pill + Location Name Pill
  - Top-Right: 5 circular pastel menu buttons (`Bag`, `Atlas`, `Quests`, `Map`, `Pause`) + collapsible Active Quest Mini-Card
  - Bottom-Left: Equipped Rod & Bait pills (with bait count & quick-swap popup)
  - Bottom-Right: **Weather & Sky-Clock Widget** (weather icon, tooltip with active bonuses, countdown ring) + **"Saved ★"** auto-save toast
- [ ] **Inventory ("Pocket") Cloud Panel:** Curved Animal Crossing–style cream-cloud grid, tabs (`Catches`, `Rods`, `Baits`, `Items`), favorite star toggle, inspect tooltip
- [ ] **Star Atlas Panel:** 4 location tabs, 24 catch slots (silhouetted `???` with weather/location hint until caught), shows best weight & mutation badges
- [ ] **Pause Screen (`Esc`):** Soft twilight blur overlay + cream-cloud card (`Resume`, `Settings`, `Controls`, `Save Now`, `Title Screen`)
- [ ] **Settings Panel:** Master / Music / SFX volume sliders, Fullscreen toggle, Bloom & Screen Shake toggles
- [ ] **Onboarding & Edge-Case Toasts:** 3-step cozy first-time tutorial cards (Move → Cast → Sell/Upgrade) + soft warnings (`Out of bait!`, `Bag full!`)
- [ ] **Cloud-Wipe Scene/Area Transition:** Puffy pastel cloud sweep animation when moving between menus or locations

### Assets Needed for M4
- **Logo & Fonts:**
  - `ui_logo_star_fishing.png` (chunky glowing gold/pink storybook title)
  - Rounded fonts: **Fredoka** (display/headers) + **Nunito** (body/UI) — OFL/free Google Fonts
- **Cloudy UI Sprites (9-sliced / curved):**
  - `ui_panel_cloud_large.png` (curved cream bean/cloud panel `#FFF9E6`)
  - `ui_panel_cloud_card.png` (small quest/catch/pause cards)
  - `ui_pill_gold.png`, `ui_pill_mint.png`, `ui_pill_pink.png`, `ui_pill_lavender.png`
  - `ui_bubble_dialogue.png` (pillowy NPC speech bubble + speaker name pill)
- **HUD & Menu Icons:**
  - `ui_icon_starbits.png`, `ui_icon_bag.png`, `ui_icon_atlas.png`, `ui_icon_quests.png`, `ui_icon_map.png`, `ui_icon_pause.png`, `ui_icon_settings.png`, `ui_icon_star_fav.png`
  - **4 Bottom-Right Weather Icons:**
    - `ui_weather_twilight.png` (pink-peach cloud + crescent moon)
    - `ui_weather_aurora.png` (electric cyan/magenta aurora ribbon)
    - `ui_weather_meteor.png` (bright shooting star with yellow/pink trail)
    - `ui_weather_eclipse.png` (deep purple ringed moon with hot-pink halo)

---

## M5 — Dynamic Muse-Dash Sky Lighting, Weather & Mutation Shaders

**Goal:** Deliver the bright, intriguing purple/pink/cyan visual identity and shader-driven mutations.

### Tasks
- [ ] Implement `WeatherManager` (5-minute rotation cycle + 30-second smooth sky gradient, cloud tint, and 2D Global Light interpolation across all 4 weather states)
- [ ] Build **2D URP Lighting & Bloom Setup:** warm amber point lights on lanterns/lighthouse + vivid violet/magenta/cyan sky ambient tinting
- [ ] Build **Animated Water & Cloud Reflection Shader** (subtle ripples + dynamic tint matching the current sky weather)
- [ ] Build all **6 Mutation Sprite Shader Graphs** (`Stardust`, `CottonCloud`, `Frosted`, `Prismatic`, `Eclipse`, `Gilded`) + reusable particle prefabs
- [ ] Build ambient sky VFX: twinkling starfield, Neon Aurora ribbon shader, Magenta Meteor Shower diagonal shooting stars, drifting blossom petals

### Assets Needed for M5
- 4 layered parallax sky gradient textures (or procedural gradient shaders)
- 6 reusable pillowy cloud sprites (`vfx_cloud_01..06.png`)
- Particle sprites: `vfx_star_4pt.png`, `vfx_sparkle_dot.png`, `vfx_petal_pink.png`, `vfx_snow_mote.png`, `vfx_aurora_ribbon.png`

---

## M6 — Remaining 3 Locations, 3 NPCs, Shop & Cozy Questline

**Goal:** Complete the full interconnected Beta world and progression loop from start to end-of-Beta unlock.

### Tasks
- [ ] Build **Location 2: Cotton-Candy Cliffs** (west path from Pier, daisy bluffs, Sora's camp, 2 fishing ledges, signposts)
- [ ] Build **Location 3: Prism Lake** (north path unlocked after Quest 2, arched wooden bridge, crystal pines, mirror water, 2 fishing ledges, signposts)
- [ ] Build **Location 4: The Floating Observatory** (Sky Gate unlocked after Quest 6, floating stone terrace, astrolabe pillars, Astral Balcony ledge, entry title banner)
- [ ] Implement `DialogueSystem` (typewriter text, animated NPC portrait expressions, cozy choice buttons)
- [ ] Implement `ShopManager` (Pip buys individual catches or "Sell All Non-Favorites"; Momo sells Rods & Baits with owned/equipped states)
- [ ] Implement **Star-Jar Display Case** (player can place up to 6 favorite catches in glowing jars beside Pip's Observatory)
- [ ] Implement `QuestManager` + **Pier Quest Board** + all **6 Beta Quests** (Pip Q1/Q4, Momo Q2/Q5, Sora Q3/Q6) with stamp-animation rewards and area unlocks
- [ ] Implement **World Map Overlay (`M`)** showing all 4 locations, current player icon, locked clouds over unvisited zones, and fast-travel once visited

### Assets Needed for M6
- **3 Rigged NPC Models (Layered 2D + Portrait Expressions):**
  - `char_npc_pip` (Observatory Keeper — owl-hooded cozy collector)
  - `char_npc_momo` (Lantern-Maker — energetic crafter in giant beanie)
  - `char_npc_sora` (Sleepy Astronomer — scarf & starry spectacles)
- **Location 2–4 Environment Assets:**
  - Cotton-Candy Cliffs: `prop_sora_camp.png`, `prop_telescope.png`, lavender daisy clusters, pink/violet cloud-sea edge
  - Prism Lake: `prop_arched_bridge.png`, `prop_crystal_pine_a/b.png`, glowing shoreline rocks
  - Floating Observatory: `prop_sky_gate.png`, `prop_astrolabe_pillar.png`, floating stone tiles, glowing railing
- **World Map Art:** `ui_map_star_island.png` (illustrated chibi island map showing all 4 areas)

---

## M7 — Full Final Art Pass (24 Star-Catches & 16 Gear/Item Icons)

**Goal:** Replace every placeholder with final, cohesive Cozy Chibi Diorama illustrations locked to `VISUAL_STYLE_GUIDE.md`.

### Tasks
- [ ] Generate, clean up (transparent PNG, consistent outline/glow), and import all **24 Star-Catch illustrations** (6 per location)
- [ ] Generate and import all **4 Lantern Rod sprites** (world-held + inventory icon) and **4 Star-Bait icons**
- [ ] Generate and import **8 Quest/Misc icons** (*Starbits, Star-Jar, Telescope Lens, Aurora Shard, Cloud Ribbon, Quest Envelope, Atlas Book, Map Compass*)
- [ ] Verify every catch displays cleanly with all **6 Mutation Shaders** in both the Catch Popup and Star Atlas

### Assets Needed for M7
- **24 Catch Illustrations** (`catch_01` through `catch_24` — full list in `BETA_PLAN.md` §4.2)
- **16 Gear & Item Icons** (`icon_rod_*`, `icon_bait_*`, `icon_item_*`)

---

## M8 — Music, Sound Effects & Audio Mixing

**Goal:** Bring the cozy atmosphere and joyful catch feedback to life.

### Tasks
- [ ] Implement `AudioManager` with smooth crossfading between location tracks, dynamic weather/Mythic music layer, and persistent volume settings
- [ ] Wire up all **UI SFX** (cloud-pop hover/click, page flip, quest stamp, coin jingle)
- [ ] Wire up all **World & Fishing SFX** (surface-aware footsteps, ambient night breeze/water, cast whoosh, plop+chime, bite ping, pitch-escalating reel ticks, tension hum, 4-tier rarity catch fanfares)
- [ ] Balance audio mixer groups (`Master`, `Music`, `Ambience`, `SFX`, `UI`) and verify WebGL browser audio unlock on first click

### Assets Needed for M8
- **5 Looping Music Tracks:**
  1. `bgm_title_starlight_lullaby.ogg`
  2. `bgm_starlight_pier.ogg`
  3. `bgm_cliffs_and_lake.ogg`
  4. `bgm_floating_observatory.ogg`
  5. `bgm_shooting_star_rush.ogg` (special weather / Mythic reel layer)
- **Ambience Loops (2):** `amb_pier_waves_night.ogg`, `amb_high_wind_chimes.ogg`
- **SFX Pack (~22 sounds):** UI (6), Footsteps/World (4), Fishing Loop (8), Catch Fanfares (4 rarity tiers)

---

## M9 — Balancing, Polish, WebGL Build & Beta Launch

**Goal:** Squash bugs, tune the economy, and ship a silky-smooth playable Beta in the browser.

### Tasks
- [ ] Playtest full progression from 0 Starbits → unlocking **The Floating Observatory** (~45–60 min cozy Beta arc)
- [ ] Tune rod prices, fish sell values, catch difficulty curves, and weather/mutation drop rates
- [ ] Add final "juice": subtle hit-stop on Mythic catch, bouncy UI open/close tweens, lantern fireflies, water sparkle polish
- [ ] Optimize textures/audio for **WebGL** (fast load time, <60MB target build size)
- [ ] Build & test WebGL locally in Chrome/Safari + macOS desktop build
- [ ] Capture gameplay screenshots & GIFs for `README.md` and itch.io / portfolio page

### Assets Needed for M9
- `promo_cover_art.png` (itch.io / portfolio cover banner)
- 3–4 gameplay screenshots & 1 short catching/reeling GIF

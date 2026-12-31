# Star Fishing! — Project Status

**Current Phase:** M3 Complete (Walkable Town Hub & Interaction System) — Ready for M4 (Soft Cloudy UI, Menus, Pause Screen & HUD)  
**Engine:** Unity 6 (`6000.7.1f1`) — **3D URP** (Walkable 3D Chibi Diorama + 2D Cloudy UI & Catch Illustrations)  
**Target:** Beta v0.1 (WebGL + macOS/Windows)

---

## Completed

- [x] Repository initialized at `/Users/adam/Documents/GitHub/star-fishing`
- [x] Visual Style Guide finalized (`VISUAL_STYLE_GUIDE.md`) — Cozy Chibi Diorama + Muse Dash vibrant purple/pink/cyan sky lighting + Animal Crossing soft cloudy UI
- [x] Beta Master Plan finalized (`BETA_PLAN.md`) & Roadmap (`ROADMAP.md`)
- [x] **M0 Complete:** Unity 6 (`6000.7.1f1`) configured with **3D URP** (`Renderer3D.asset` + `UniversalRP.asset`), packages resolved, `.meta` files generated, 16:9 (`1920×1080`) HUD scaling, `100 PPU` Sprite defaults, Global Bloom volume, starter scenes (`Boot`, `MainMenu`, `World_Beta`) registered in Build Settings, and `ProjectSetupTests` passing.
- [x] **M1 Complete (Walkable 3D Starlight Pier Vertical Slice in `World_Beta.unity`):**
  - **Walkable 3D Starlight Pier Diorama:** Grassy island cliff, cobblestone plaza & stepping path, wooden pier with pilings & glowing brass lantern post, red-and-cream striped 3D lighthouse, Pip's observatory dome, pink star-blossom & pine trees, daisies, pillowy 3D horizon clouds, custom `StarlightTwilightSky` skybox shader, and animated `StarryWater3D` shader.
  - **3D Chibi Star-Angler & Movement:** Chunky 3D chibi Star-Angler (pom-pom beanie, terracotta scarf, coat, satchel, articulated arms/legs, 3D Driftwood Lantern Rod with warm Point Light), `PlayerController3D` (`WASD`/Arrow Keys + `CharacterController` collision), `CozyFollowCamera3D` (classic Animal Crossing ~38° tilted 3/4 follow camera that frames the water when fishing), and `FishingSpotTrigger` at the glowing Pier Tip.
  - **Core Fishing & Reeling Loop:** `FishingStateMachine` (`Idle → ChargingCast → Casting → WaitingForBite → BiteAlert [Auto-Hook] → Reeling → CatchResult`), gold Perfect Cast sweet-spot (`+15%` luck), 3D curved glowing Bezier fishing line + 3D bobber + flat-on-water starlight ripples, horizontal Fisch-style cloud-framed reeling bar + circular Starlight Progress Ring, all 4 Fish AI patterns, deterministic `LootTableResolver` & `MutationRoller`, 4 transparent 1024×1024 Star-Catch illustrations, cloudy Animal Crossing UI, and 9 placeholder SFX.
  - **41 / 41 Unity EditMode unit tests passing** (`ProjectSetupTests`, `LootTableResolverTests`, `MutationRollerTests`, `FishAIControllerTests`, `ShorelineFishingSolverTests`, `InventoryManagerTests`, `StarAtlasManagerTests`, `SaveSystemTests`, `ContentDatabaseTests`).
- [x] **M2 Complete (Data-Driven Content, Economy & Save System):**
  - **ScriptableObject Schemas & Content Database (`Assets/_Project/Scripts/Data/`):** `StarCatchSO`, `RodSO`, `BaitSO`, `WeatherSO`, `LocationSO`, `QuestSO`, and `ContentDatabaseSO`.
  - **Generated Beta Content (`Assets/_Project/ScriptableObjects/`):** All **24 `SO_Catch_*`** assets (6 per location), **4 `SO_Rod_*`**, **4 `SO_Bait_*`**, **4 `SO_Weather_*`**, **4 `SO_Location_*`**, **6 `SO_Quest_*`**, and `SO_ContentDatabase.asset` via `M2ContentGenerator`, plus 7 placeholder rarity/gear star icons in `Assets/_Project/Art/Icons/`.
  - **Economy & Collection (`Assets/_Project/Scripts/Progression/`):** `InventoryManager` (Starbit wallet, stackable baits with auto-unequip, catch capacity, favorite protection, single/bulk sell, rod unlock/purchase/equip, Star-Jar display slots) and `StarAtlasManager` (species discovery, heaviest weight records, mutation tracking, completion %).
  - **Persistent Save System (`Assets/_Project/Scripts/Core/`):** `SaveData`, `SaveStorage` (`FileSaveStorage` atomic writes, `PlayerPrefsSaveStorage` for WebGL, `InMemorySaveStorage` for tests), and `SaveSystem` (JSON serialize/deserialize, missing/corrupt save recovery, auto-save binding).
- [x] **M3 Complete (Walkable Town Hub — Starlight Pier & Interaction System):**
  - **5× Expanded Animal Crossing–Style Starlight Pier Island (`Env_StarlightIsland.fbx`, `Tools/Blender/build_m3_expansion_props.py`):** ~38m × 38m multi-tier island with 3 walkable hills & ramps (Lighthouse Bluff, Blossom Hill, Observatory Ridge), carved fishable Starlight Pond with lily pads & pond-rim boulders, Town Square Fountain, 3 Villager Cottages, Boathouse Shed, Hilltop Gazebo, 9 Lantern Posts, 14 Flowering Bushes, 10 Boulder Clusters, 30 trees, and 5 stylized `WaterBubbleSpot`s.
  - **Interaction System (`StarFishing.World`, `StarFishing.Player`, `StarFishing.UI`):** `InteractionTargetSelector` (pure C# proximity + facing-bias selector), `WorldInteractable` (exact `ROADMAP.md` sign/plaque/NPC text), `PlayerInteractionController` (`[E]` inspect + input lock), `InteractionPromptUI` (floating `[E]` / `[Space / Click]` prompt pill + cozy Sign Inspection Card), and `StarAnglerAnimator.PlayInteractEmote()`.
  - **Surface-Aware Footsteps:** `PlayerFootstepAudio` with 3 synthesized placeholder `.wav` clips (`sfx_footstep_grass.wav`, `sfx_footstep_stone.wav`, `sfx_footstep_wood.wav`) triggered by `PlayerController3D`.
  - **46 / 46 Unity EditMode unit tests passing** (including `InteractionSystemTests`).

## Next Up

- **M4 — Soft Cloudy UI, Menus, Pause Screen & HUD:** Title screen (`MainMenu.unity`), full HUD, Pocket/Inventory panel, Star Atlas panel, Pause screen, Settings, and cloud-wipe transitions.

## Known Issues / Notes

- Open `Assets/_Project/Scenes/World_Beta.unity` in Unity `6000.7.1f1` and press **Play**:
  - Walk around Starlight Pier with **`WASD` / Arrow Keys**.
  - Walk onto the **glowing golden ring at the tip of the wooden pier**, then hold **`Space` / Left-Click** to cast & reel!
  - *(Optional testing shortcut: press `1`–`4` before a bite to force `LazyDrifter`, `ZigZagDart`, `GravityPulse`, or `ShootingStarDash`.)*
- M1 audio uses lightweight synthesized placeholder `.wav` clips until M8; UI uses Unity's built-in font until Fredoka/Nunito TMP fonts are imported in M4.

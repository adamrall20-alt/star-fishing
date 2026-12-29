# Star Fishing! — Project Status

**Current Phase:** M1 Complete (3D Walkable Animal Crossing–Style Diorama) — Ready for M2 (Data-Driven Content, Economy & Save System)  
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
  - **13 / 13 Unity EditMode unit tests passing** (`ProjectSetupTests`, `LootTableResolverTests`, `MutationRollerTests`, `FishAIControllerTests`).

## Next Up

- **M2 — Data-Driven Content, Economy & Save System:** `ScriptableObject` schemas for all 24 catches, 4 rods, 4 baits, 4 weather states, `InventoryManager`, `StarAtlasManager`, JSON `SaveSystem`, and EditMode unit tests.

## Known Issues / Notes

- Open `Assets/_Project/Scenes/World_Beta.unity` in Unity `6000.7.1f1` and press **Play**:
  - Walk around Starlight Pier with **`WASD` / Arrow Keys**.
  - Walk onto the **glowing golden ring at the tip of the wooden pier**, then hold **`Space` / Left-Click** to cast & reel!
  - *(Optional testing shortcut: press `1`–`4` before a bite to force `LazyDrifter`, `ZigZagDart`, `GravityPulse`, or `ShootingStarDash`.)*
- M1 audio uses lightweight synthesized placeholder `.wav` clips until M8; UI uses Unity's built-in font until Fredoka/Nunito TMP fonts are imported in M4.

# Star Fishing! — Project Status

**Current Phase:** M1 Complete — Ready for M2 (Data-Driven Content, Economy & Save System)  
**Engine:** Unity 6 (`6000.7.1f1`) — 2D URP  
**Target:** Beta v0.1 (WebGL + macOS/Windows)

---

## Completed

- [x] Repository initialized at `/Users/adam/Documents/GitHub/star-fishing`
- [x] Visual Style Guide finalized (`VISUAL_STYLE_GUIDE.md`) — Cozy Chibi Diorama + Muse Dash vibrant purple/pink/cyan sky lighting + Animal Crossing soft cloudy UI
- [x] Beta Master Plan finalized (`BETA_PLAN.md`)
- [x] Granular Development Roadmap finalized (`ROADMAP.md`)
- [x] Agent rules established (`AGENTS.md`)
- [x] Design inspiration references archived in `design/` and `References/`
- [x] **M0 Complete:** Unity 6 (`6000.7.1f1`) 2D URP project configured, packages resolved, `.meta` files generated, 16:9 (`1920×1080`) + 100 PPU Sprite defaults + 2D URP Global Bloom volume configured, starter scenes (`Boot`, `MainMenu`, `World_Beta`) registered in Build Settings, and `ProjectSetupTests` verified passing.
- [x] **M1 Complete (Styled Vertical Slice in `World_Beta.unity`):**
  - Core fishing state machine (`Idle → ChargingCast → Casting → WaitingForBite → BiteAlert [Auto-Hook] → Reeling → CatchResult`)
  - Cast Charge Bar with gold Perfect Cast sweet-spot (`+15%` luck bonus)
  - Curved glowing quadratic Bezier fishing line, star bobber, and expanding water ripples
  - Horizontal Fisch-style cloud-framed reeling bar with glowing Lantern Zone, Catch Star (with dash telegraph flash), circular Starlight Progress Ring, and gentle escape toast
  - All 4 Fish AI patterns (`LazyDrifter`, `ZigZagDart`, `GravityPulse`, `ShootingStarDash`) + deterministic `LootTableResolver` & `MutationRoller`
  - Styled Cozy Chibi Diorama art & models: Starlight Pier twilight backdrop, layered Star-Angler + Driftwood Lantern Rod model with procedural 2D animation & 2D Point Light, 4 transparent Star-Catch illustrations (`Twinkle Minnow`, `Ribbon Koi`, `Crescent Owl`, `Sunken Crown Ray`), cloudy UI/VFX sprites, and 9 synthesized placeholder SFX
  - **13 / 13 Unity EditMode unit tests passing** (`ProjectSetupTests`, `LootTableResolverTests`, `MutationRollerTests`, `FishAIControllerTests`)

## Next Up

- **M2 — Data-Driven Content, Economy & Save System:** `ScriptableObject` schemas for all 24 catches, 4 rods, 4 baits, 4 weather states, `InventoryManager`, `StarAtlasManager`, JSON `SaveSystem`, and EditMode unit tests.

## Known Issues / Notes

- Open `Assets/_Project/Scenes/World_Beta.unity` in Unity `6000.7.1f1` and press **Play** to playtest M1 (hold Space/Left-Click to cast & reel; optional keys `1`–`4` force a specific Fish AI pattern on the next bite for testing).
- M1 audio uses lightweight synthesized placeholder `.wav` clips until the M8 music & SFX polish pass.
- UI uses Unity's built-in font for M1 until Fredoka/Nunito TMP font assets are added in M4.

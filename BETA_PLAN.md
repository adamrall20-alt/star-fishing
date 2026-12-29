# Star Fishing! — Beta Master Plan (v0.1)

A complete production blueprint for the **Star Fishing!** Beta: gameplay systems, world & locations, full asset/model manifest, UI, music & SFX, Unity architecture, and milestone schedule.

---

## 1. Beta Vision & Definition of Done

**The Pitch:** A cozy, vibrant star-catching & collection RPG that blends:
- **Fisch's** addictive cast → reel → rarity/mutation → gear-upgrade collection loop
- **Animal Crossing's** soft, pillowy, cloud-like UI and charming chibi character models
- **Muse Dash's** bright, electric magenta/purple/cyan sky lighting and joyful visual pop
- **Stardew Valley's** cozy, explorable interconnected town and relaxing NPC questlines

**Beta v0.1 is complete when a player can:**
1. Walk around **4 interconnected cozy locations** with dynamic purple/pink/cyan sky lighting and weather events.
2. Cast, play a juicy **Fisch-style reeling minigame**, and catch **24 unique Star-Catches** with **6 shader mutations** and size rolls.
3. Fill out their **Star Atlas**, display favorite catches in their **Observatory Star-Jars**, and upgrade across **4 Lantern Rods** and **4 Star-Baits**.
4. Talk to **3 cozy NPCs** and complete a **6-quest Beta story arc** that unlocks the final location.
5. Enjoy full **original/curated cozy music, reactive SFX, cloud-soft UI, save/load**, and a smooth **WebGL browser build**.

---

## 2. Core Gameplay Loop & Systems

### 2.1 Exploration & World Navigation
- **Top-down / 2.5D Cozy Walkable World** (Stardew-inspired paths, bridges, cliffs, and piers).
- Walk freely with `WASD` / Arrow Keys (or click-to-move) between fishing ledges, NPC shops, the Quest Board, and area transitions.
- Approaching any marked **Star-Ledge** shows a soft floating prompt (`[Space / Click] Cast Starline`) and smoothly pans the camera to frame the vivid twilight sky and water.

### 2.2 Fishing & Reeling Minigame (Fisch-Inspired)
1. **Cast Phase:** Hold to charge a curved glowing power meter; release in the sweet spot for a **Perfect Cast** (+15% luck bonus & extra sparkle trail).
2. **Wait & Bite Phase:** Bobber floats with concentric pink/gold star ripples. Ambient sky critters drift nearby. A bright chime + exclamation star pops when hooked.
3. **Reel Phase (Tension Balance Bar):**
   - A soft cloud-framed bar with a glowing **Catch Star** moving inside it and a player-controlled **Lantern Zone** (hold to push right/up, release to drift back).
   - Keeping the Catch Star inside the Lantern Zone fills the circular **Starlight Progress Ring**; letting it escape drains progress.
   - **4 Distinct Fish AI Patterns** (scales with rarity):
     - *Lazy Drifter* (Common): slow smooth sine-wave glides.
     - *Zig-Zag Dart* (Uncommon): short playful hops with brief pauses.
     - *Gravity Pulse* (Rare): rhythmic elastic pulls toward the edges.
     - *Shooting Star Dash* (Mythic): fast bright dashes with a brief telegraph flash before darting.
4. **Catch Celebration:** Slow-mo sparkle burst → bubbly catch card bounces in showing **Illustration, Name, Weight (kg), Rarity Badge, Mutation Shimmer, Starbit Value**, and a **"NEW!"** badge if first discovery.

### 2.3 Dynamic Sky Weather & Lighting (Muse Dash Palette)
Weather rotates every **5 real-time minutes** (with a 30-second cozy sky transition) and visibly transforms the sky gradient, cloud tint, ambient 2D lighting, and spawn table:
1. **Cotton-Candy Twilight** *(Default)* — Vivid magenta-pink horizon, soft violet zenith, warm peach clouds. Boosts Common/Uncommon cozy catches.
2. **Neon Aurora** — Electric cyan & hot-pink ribbon shaders dancing overhead. Boosts *Prismatic* mutation chance (3x) and Aurora-exclusive catches.
3. **Magenta Meteor Shower** — Diagonal shooting stars with neon-yellow trails. Boosts Rare/Mythic spawn rates and *Stardust* mutations.
4. **Velvet Eclipse** — Deep royal purple sky with a glowing hot-pink/gold ringed moon. Unlocks Mythic nocturnal catches and *Eclipse* mutations.

### 2.4 Cozy Quests & NPCs (3 NPCs, 6 Beta Quests)
| NPC | Role & Location | Personality | Quest Arc |
| :--- | :--- | :--- | :--- |
| **Pip** | Observatory Keeper (*Starlight Pier*) | Cheerful owl-hooded collector who buys catches & manages the Star Atlas | Q1: *First Starfall* (catch 3 critters) → Q4: *Atlas of Wonders* (10 unique entries) |
| **Momo** | Lantern-Maker (*Pier Workshop*) | Energetic crafter in a giant beanie who builds rods & baits | Q2: *Warming the Wick* (bring 2 Stardust catches) → Q5: *Prism Lens* (unlock Prism Lake rod) |
| **Sora** | Sleepy Astronomer (*Cotton-Candy Cliffs*) | Dreamy stargazer who studies sky anomalies | Q3: *Chasing the Aurora* (catch during Neon Aurora) → Q6: *Key to the Clouds* (unlocks **The Floating Observatory**) |

### 2.5 Progression: Rods & Baits
**4 Lantern Rods:**
1. **Driftwood Lantern Rod** *(Starter)* — Balanced bar size, warm gold glow.
2. **Cotton-Cloud Rod** *(450 Starbits)* — Wider Lantern Zone, softer control, pink glow.
3. **Prism Crystal Rod** *(1,800 Starbits)* — +25% Mutation chance, cyan/magenta sparkle line.
4. **Celestial Crown Rod** *(5,500 Starbits, Quest-unlocked)* — High luck, steady against Mythic dashes, rainbow starlight trail.

**4 Star-Baits (Consumables):**
1. **Sugar-Star Crumb** — Faster bite time.
2. **Berry Nebula Jelly** — Boosts Pink/Twilight & Uncommon catches.
3. **Aurora Dewdrop** — Boosts Mutation chance & Rare catches.
4. **Comet Dust** — Boosts Mythic spawn rate & heavier weight rolls.

---

## 3. World & Locations (4 Beta Locations)

All 4 areas connect seamlessly like a miniature Stardew Valley town/island:

1. **Starlight Pier (Town Hub & Starting Spot)**
   - **Layout:** Cozy cobbled square, Pip's Observatory Shop, Momo's Lantern Workshop, wooden Quest Board, glowing pink star-blossom trees, a striped red-and-cream Lighthouse, and a long wooden pier extending into starry water.
   - **Fishing Spots:** Pier Tip & Lighthouse Rocks.
2. **Cotton-Candy Cliffs (West Path — Unlocked from Start)**
   - **Layout:** Stepped grassy bluffs lined with white & lavender daisies, a cozy picnic blanket with Sora's telescope, tiny pine trees, and a cliff edge overlooking drifting pink-and-violet clouds.
   - **Fishing Spots:** Daisy Overlook & Cloud-Drop Ledge.
3. **Prism Lake (North Path — Unlocked after Quest 2)**
   - **Layout:** High-altitude mirror lake crossed by an arched wooden footbridge, ringed by glowing crystal-tipped pines and mossy boulders. Water mirrors the Muse-Dash purple/cyan/pink sky.
   - **Fishing Spots:** Bridge Arch & Crystal Cove.
4. **The Floating Observatory (Sky Gate — Unlocked after Quest 6)**
   - **Layout:** Dreamy floating stone terrace suspended in a sea of magenta-lit clouds, ringed by ancient star-pillars, floating brass astrolabes, and glowing constellations swimming at eye level.
   - **Fishing Spots:** Astral Balcony (highest Mythic rate in Beta).

---

## 4. Complete Asset & Model Manifest

To achieve **genuinely high-quality models** without janky AI 3D meshes, we will build **layered, rigged 2D chibi models** (Unity 2D Animation / Sprite Skinning with clean vector/painted parts) paired with **2D URP Lighting & Shader Graph**.

### 4.1 Rigged Character & NPC Models (4 Models)
Each model is authored as cleanly separated, high-res painted parts (`Head`, `Hat/Hair`, `Face Expressions [Happy/Focused/Surprised/Sleepy]`, `Torso`, `Scarf/Cloak`, `Left/Right Arms`, `Legs`) and rigged in Unity 2D Animation:
1. **Player — Star-Angler**
   - *Animations:* Idle (breathing + scarf sway), Walk (4-directional or left/right bounce), Cast Windup, Cast Release, Reeling Loop (leaning back with effort), Catch Victory (holding star-catch overhead).
2. **NPC — Pip (Observatory Keeper):** Idle bounce, Happy wave, Talking bob.
3. **NPC — Momo (Lantern-Maker):** Idle hammering/tinkering, Excited hop, Talking bob.
4. **NPC — Sora (Sleepy Astronomer):** Idle looking through telescope, Yawning/blinking, Talking bob.

### 4.2 Star-Catch Roster (24 Unique Illustrated Creature Models)
Each creature needs 1 crisp isolated 2D illustration (1024×1024 PNG, transparent background) + subtle idle bob/glow shader:

**Starlight Pier (6 Catches)**
1. *Twinkle Minnow* (Common) — tiny glowing golden-cream fish with a star tail
2. *Lantern Moth* (Common) — plump pastel-pink moth carrying a tiny amber orb
3. *Pebble Starfish* (Common) — chubby lavender starfish with sleepy eyes
4. *Ribbon Koi* (Uncommon) — pink-and-cyan koi with flowing stardust fins
5. *Lighthouse Firefly-Jar* (Rare) — floating glass bottle housing mini constellation sprites
6. *Sunken Crown Ray* (Mythic) — luminous violet manta ray trailing golden constellations

**Cotton-Candy Cliffs (6 Catches)**
7. *Cloud Puffin* (Common) — round cotton-pink sky-bird shaped like a marshmallow
8. *Dream Jelly* (Common) — translucent lavender jellyfish with pastel bubbles
9. *Fluffy Sky-Slug* (Common) — chubby pastel sea-bunny floating on clouds
10. *Peach Comet-Fin* (Uncommon) — warm peach-and-gold fish with a sparkling tail
11. *Crescent Owl* (Rare) — sleepy chibi owl perched on a glowing crescent moon
12. *Cotton-Candy Whale* (Mythic) — miniature pastel-pink & violet sky-whale spraying star mist

**Prism Lake (6 Catches)**
13. *Neon Tetra-Star* (Common) — electric cyan & magenta glowing minnow
14. *Crystal Tadpole* (Common) — clear prism-bodied tadpole with neon reflections
15. *Mirror Carp* (Uncommon) — sleek indigo-and-cyan fish reflecting constellations
16. *Aurora Eel* (Uncommon) — ribbon-like eel shimmering in pink and aqua
17. *Prism Axolotl* (Rare) — adorable chibi axolotl with glowing magenta star-gills
18. *Northern Light Leviathan* (Mythic) — cozy dragon-serpent woven from neon aurora ribbons

**The Floating Observatory (6 Catches)**
19. *Starlight Seahorse* (Uncommon) — golden-violet seahorse curled around a mini star
20. *Clockwork Beetle* (Uncommon) — brass-and-enamel chibi beetle with spinning star gears
21. *Bottled Nebula* (Rare) — round potion-orb swirling with miniature pink/purple galaxies
22. *Zodiac Fox* (Rare) — tiny floating nine-tailed star-fox made of glowing constellations
23. *Eclipse Phoenix* (Mythic) — radiant magenta-and-gold chibi bird with a ringed halo
24. *The Astral Monarch* (Mythic — Beta Final Trophy) — majestic translucent star-butterfly crowned with a glowing ring of planets

### 4.3 Shader-Driven Mutations (6 Variants — Zero Extra Drawings)
Built in Unity Shader Graph + Particle Systems:
1. **Stardust** (1.5× value) — golden sparkle particles + warm bloom
2. **Cotton-Cloud** (1.8× value) — soft pink-pastel tint + floating cloud puffs
3. **Frosted** (2.0× value) — icy cyan shimmer + drifting snow motes
4. **Prismatic / Muse-Pop** (2.5× value) — vibrant scrolling pink/cyan/yellow iridescent sheen
5. **Eclipse** (3.0× value) — deep velvet-purple core + glowing hot-pink/gold outline
6. **Gilded** (4.0× value) — radiant metallic gold remap + four-point star glints

### 4.4 Gear, Item & Currency Icons (16 Assets)
- **4 Lantern Rods** (world-held sprite + inventory icon each)
- **4 Star-Baits** (inventory icons)
- **1 Currency Icon:** *Starbits* (cute glowing gold star-coin pouch, Animal Crossing style)
- **7 Quest & Misc Icons:** *Star-Jar, Telescope Lens, Aurora Shard, Cloud Ribbon, Quest Envelope, Atlas Book, Map Compass*

### 4.5 Environment Graphics & Props
- **Ground & Terrain Tilesets (Stardew-style modularity, Cozy Chibi painted quality):**
  - Lush grass, cobblestone town plaza, dirt path, wooden pier planks, cliff edges, stone bridges, star-reflecting water tiles (with animated shader).
- **Hero Landmarks (2D Illustrated Diorama Props):**
  - Striped Lighthouse, Pip's Observatory Dome, Momo's Lantern Workshop, Cozy Quest Board, Wooden Pier Bench, Sora's Picnic & Telescope, Arched Lake Bridge, Floating Astrolabe Pillars.
- **Nature & Detail Props:**
  - Pink Star-Blossom Trees (2 variants), Plump Pine Trees (2 variants), Glowing Crystal Pines, Daisy Clusters, Mossy Tree Stumps, Hanging Lantern Posts (with 2D Point Lights), Wooden Fences.
- **Parallax Sky & Clouds (4 Weather Palettes):**
  - Layered sky gradient backdrops + 6 reusable pillowy cloud sprites tinted dynamically by weather.

### 4.6 Soft Cloudy UI Graphics (Animal Crossing–Inspired)
- **Curved Cream-Cloud Panels** (`#FFF9E6` with soft rounded bean/cloud silhouettes, zero sharp rectangles): Inventory pocket, Star Atlas book, Shop menu, Quest log.
- **Bubbly Pill Badges & Buttons:** Mint-teal (`#52D1B8`), Berry-Pink (`#FF6EB4`), Lavender (`#A78BFA`), Star-Gold (`#FFD447`) with soft drop shadows and hover-bounce animation.
- **HUD Widgets:** Top-left Starbit pill counter, Top-right Weather & Sky-Clock cloud bubble, Bottom-right quick-icon pills (Bag, Atlas, Quests, Map).
- **Fishing Minigame UI:** Cloud-framed tension bar, glowing star target, pulsing lantern zone, circular catch progress ring.
- **Dialogue System:** Pillowy speech bubble with speaker name pill, animated chibi NPC portrait frame, and bouncy "next" star indicator.

### 4.7 VFX & Shaders Checklist
- [ ] 2D URP Global Bloom + per-weather Color Adjustments
- [ ] Animated Water/Cloud Reflection Shader (ripples + sky tint reflection)
- [ ] Glowing Curved Fishing Line (`LineRenderer` with quadratic Bezier sag + additive glow)
- [ ] 6 Mutation Sprite Shader Graphs
- [ ] Particle Systems: Ambient Twinkling Stars, Shooting Stars, Bobber Ripples, Catch Celebration Starburst, Lantern Fireflies, Sakura/Star-Blossom Petals.

---

## 5. Music & Sound Design Plan

### 5.1 Soundtrack (5 Looping Tracks)
**Musical Vibe:** Cozy Nintendo (*Animal Crossing* / *Kirby*) meets bright sparkling synth-pop (*Muse Dash* chill vibes)—warm Rhodes electric piano, acoustic guitar plucks, music-box glockenspiel, soft lo-fi percussion, and airy synth pads.

| Track | Where It Plays | Tempo & Mood |
| :--- | :--- | :--- |
| **1. "Starlight Lullaby"** | Title Screen & Menus | ~82 BPM, gentle music box + dreamy pad swells |
| **2. "Lantern Pier"** | Starlight Pier (Town Hub) | ~96 BPM, cozy acoustic guitar, Rhodes, soft shaker, warm bass |
| **3. "Cotton-Candy Sky"** | Cotton-Candy Cliffs & Prism Lake | ~108 BPM, bright shimmering marimba + pastel synth arpeggios |
| **4. "Above the Clouds"** | The Floating Observatory | ~88 BPM, ethereal celesta, harp glissandos, deep cozy reverb |
| **5. "Shooting Star Rush!"** | Special Weather (*Meteor Shower / Aurora*) & Rare/Mythic Reeling | ~124 BPM, bouncy upbeat sparkle-synth layer that crossfades in seamlessly |

### 5.2 Sound Effects (SFX) Checklist
- **UI (Soft & Tactile):** Bubbly cloud-pop (hover/click), soft paper-page flip (Atlas), cheerful chime (quest accepted), cozy stamp *thud* (quest complete), coin pouch jingle (sell/buy).
- **World:** Soft footsteps (grass, wood pier, cobblestone), gentle night wind & lapping water ambience loop, distant lighthouse bell.
- **Fishing Loop:** Rod charge rising synth-hum, cast *whoosh*, starry water *plop + chime*, bite alert *sparkle-ding!*, soft rhythmic reel clicks (pitch rises with progress!), tension warning soft hum, snap/escape sad *bloop*.
- **Catch Fanfares (4 Tiers):**
  - Common: short cute 3-note chime
  - Uncommon: bright arpeggio
  - Rare: shimmering harp + bell chord
  - Mythic: dazzling Muse-Dash-style sparkle fanfare + shimmer tail!

---

## 6. Unity 2D Technical Architecture

### Folder Structure
```text
Assets/_Project/
├── Art/
│   ├── Characters/        # Rigged player & NPC layered PSB/PNGs
│   ├── Catches/           # 24 star-catch illustrations
│   ├── Environments/      # Tilesets, landmarks, sky layers
│   ├── Icons/             # Rods, baits, items, currency
│   └── UI/                # Cloudy panels, buttons, HUD sprites
├── Audio/
│   ├── Music/             # 5 looping tracks
│   └── SFX/               # Categorized UI, world, fishing SFX
├── Prefabs/
├── Scenes/                # Boot, MainMenu, World_Beta
├── ScriptableObjects/     # Data-driven catches, rods, baits, quests, weather
├── Scripts/
│   ├── Core/              # GameManager, SaveSystem, AudioManager
│   ├── Player/            # Movement, Animation, Interaction
│   ├── Fishing/           # Casting, ReelMinigame, FishAI, LootTable
│   ├── World/             # WeatherManager, LightingController, AreaTransition
│   ├── Progression/       # Inventory, StarAtlas, Shop, QuestManager
│   └── UI/                # CloudyPanelAnimator, HUD, DialogueUI, CatchPopup
└── Shaders/               # 6 Mutation graphs, Water reflection, Glow line
```

### Data-Driven Design (Clean CS Portfolio Signal)
- Every Catch, Rod, Bait, Weather Event, and Quest is a Unity **`ScriptableObject`**—no hardcoded magic numbers, easy to balance, and clean to test.
- **Weighted Loot Resolver:** Pure C# class (`LootTableResolver.cs`) with unit tests verifying drop rates, weather multipliers, luck scaling, and pity protection.
- **JSON Save System:** Local persistent save (`Application.persistentDataPath` + WebGL IndexedDB sync) storing Starbits, unlocked rods, inventory, Star Atlas discoveries (best weight + unlocked mutations), and quest states.

---

## 7. Phased Beta Build Roadmap (6 Milestones)

| Phase | Goal | Deliverable |
| :--- | :--- | :--- |
| **M1 — Core Loop Prototype** | Nail the *feel* first | Greybox Unity 2D URP scene with casting, Fisch-style tension bar, 4 Fish AI patterns, and catch popup |
| **M2 — Cozy World & Cloudy UI** | Make it feel like a real game | Walkable **Starlight Pier**, rigged Player model, Animal Crossing–style cloudy Inventory & HUD, Save/Load |
| **M3 — Collection, Weather & Shaders** | The addictive hook | All 24 Star-Catch `ScriptableObject` entries, 4 Muse-Dash weather lighting states, 6 Mutation Shaders, Star Atlas |
| **M4 — Full Beta World & Quests** | Exploration & progression | Add **Cotton-Candy Cliffs**, **Prism Lake**, **Floating Observatory**, 3 rigged NPCs, 6 cozy quests, Shop & Rod/Bait upgrades |
| **M5 — Art & Audio Polish** | Make it unforgettable | Finalize all 24 catch illustrations, environment props, particle VFX, all 5 music tracks, and full SFX pass |
| **M6 — Balance & WebGL Release** | Ship it! | Economy/drop-rate tuning, WebGL build optimization, itch.io / portfolio publish + demo GIFs |

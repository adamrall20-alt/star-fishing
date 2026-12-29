# Star Fishing! — Visual Style Guide

**Selected Direction:** Cozy Chibi Diorama (Animal Crossing–inspired 2.5D storybook illustration) infused with **Muse Dash–inspired vibrant purple/pink/cyan sky lighting**, **Animal Crossing soft cloudy UI**, and **Stardew Valley cozy town layout**.  
**Reference Sheets:**
- [style-exploration.jpg](design/style-exploration.jpg) — Panel 2 (Chibi Diorama Character & Environment Style)
- [ref-colors-muse-dash.jpg](design/ref-colors-muse-dash.jpg) — Vibrant pink/purple/cyan sky & lighting energy
- [ref-ui-animal-crossing.jpg](design/ref-ui-animal-crossing.jpg) — Soft curved cream-cloud UI & bubbly pill badges
- [ref-world-stardew.jpg](design/ref-world-stardew.jpg) — Cozy interconnected town/island layout & landmarks

---

## 1. Art Direction Pillars

1. **Cozy Chibi Diorama**
   Every scene should feel like a miniature, handcrafted diorama sitting on a shelf—rounded edges, chunky silhouettes, and charming miniature landmarks (striped lighthouses, mossy stumps, tiny pine trees, wooden docks).
2. **Warm Lantern vs. Cool Twilight**
   Every composition balances a **cool, dreamy twilight/night sky** (indigo, periwinkle, soft lavender) against **warm, inviting light sources** (amber lantern glow, golden starlight, terracotta scarves, warm wood).
3. **Soft, Tactile & Plush**
   Shapes are pillowy and approachable. Nothing looks sharp, gritty, or hyper-realistic. Surfaces suggest gentle storybook textures—chunky knit wool, smooth painted wood, soft grass tufts, and cotton-like clouds.
4. **Gameplay-First Readability**
   Backgrounds stay low-contrast and dreamy so the **glowing fishing line, bobber, tension UI, and luminous star-catches** pop immediately on screen.

---

## 2. Color Palette

### Twilight Sky & Water (Vibrant Muse-Dash–Infused Base)
| Role | Hex | Usage |
| :--- | :--- | :--- |
| Deep Night Indigo | `#2C3266` | Upper night sky, deep water shadows |
| Electric Violet Sky | `#7B4AE2` | Vivid purple sky lighting, Aurora & Eclipse glow |
| Muse-Pop Magenta | `#FF5CA8` | Bright pink horizon lighting, Neon Aurora ribbons, rare VFX |
| Pastel Lavender Mist | `#B892FF` | Cloud midtones, dreamy twilight transitions |
| Electric Starlight Cyan | `#4CE6FF` | Aurora highlights, Prism Lake reflections, Mythic sparkles |
| Cotton-Candy Peach | `#FFBFD3` | Warm low-horizon cloud highlights |
| Cream Cloud Highlight | `#FFF4E8` | Moonlit cloud tops, foam highlights |

### Soft Cloudy UI Palette (Animal Crossing–Inspired)
| Role | Hex | Usage |
| :--- | :--- | :--- |
| Cloud Cream Panel | `#FFF9E6` | Curved bean/cloud inventory, Atlas, dialogue & quest cards |
| Mint Pill Accent | `#52D1B8` | Primary circular/pill action buttons |
| Berry Pink Accent | `#FF6EB4` | Quest notifications, "NEW!" badges, favorite stars |
| Starbit Gold Pill | `#FFD447` | Currency counter, rarity stars, completion stamps |

### Warm Lantern & Starlight (Accents & VFX)
| Role | Hex | Usage |
| :--- | :--- | :--- |
| Lantern Core Gold | `#FFF2B2` | Lantern flame core, fishing line glow, star centers |
| Warm Amber Glow | `#F7B955` | Rim lighting on character/ground, star fills, rare highlights |
| Soft Starlight Outline | `#FCE8B6` | Translucent celestial fish outlines, sparkles |

### Cozy World & Character (Earthy & Warm)
| Role | Hex | Usage |
| :--- | :--- | :--- |
| Storybook Brown (Ink) | `#4A352E` | Primary outlines, eyes, shadows (never pure `#000000`) |
| Warm Cocoa Wood | `#7D5642` | Tree stumps, fishing rod, leather satchel, hair |
| Knit Cream | `#E6D3B8` | Beanies, lighthouse stripes, daisies |
| Cozy Terracotta | `#C95B48` | Scarf, lighthouse roof & stripes, warm accents |
| Meadow Moss | `#6E9E5E` | Grassy cliffs, pine trees, foreground foliage |
| Deep Leaf Shadow | `#3D6344` | Bush shadows, cliff greenery depth |

---

## 3. Linework, Shading & Texture Rules

* **Outlines:** Soft, consistent warm dark-brown linework (`#4A352E`) with slightly rounded caps. Never use harsh pure black (`#000000`) or scratchy sketchy lines.
* **Shading:** Smooth, soft painterly gradients with gentle ambient occlusion where objects meet (e.g., character sitting on grass, stump meeting soil).
* **Rim Lighting:** Warm golden rim light (`#F7B955` / `#FFF2B2`) kisses the edges of the character, rod, and grass facing the lantern and glowing line.
* **Textures:** Subtle, cozy materiality—ribbed knit patterns on hats/scarves, soft wood rings on stumps, tiny clustered flowers on hills. Keep textures low-frequency so sprites scale cleanly.

---

## 4. Character & Prop Proportions

* **Chibi Proportions:** ~1:1.5 to 1:2 head-to-body ratio. Large rounded head, compact cozy torso, stubby boots and mittens/hands.
* **Facial Features:** Simple, expressive, and iconic—small dark-brown oval eyes, tiny smiling mouth, soft rosy cheeks. Avoid detailed noses or realistic anatomy.
* **Outfits & Gear:** Layered cold-night cozy wear (pom-pom beanies, knit scarves, puffy coats, satchels, chunky boots).
* **Props & Landmarks:** Slightly chunky and toy-like—curved wooden fishing rods with a hanging brass lantern, short stout lighthouses, plump pine trees, rounded boulders.

---

## 5. Star-Catches & Mutation Visual Language

To keep art production fast and consistent, every collectible is a **single static 2D illustration** paired with **Unity shaders & particles** for rarity variants.

### Base Star-Catches
* **Silhouette:** Cute, plump, readable silhouettes (chubby star-fish, moon-jellies, lantern-moths, bottled constellations, sleepy cloud-whales).
* **Rendering:** Semi-translucent luminous bodies with glowing cream/gold outlines (`#FCE8B6`), tiny internal sparkles, and soft pastel starlight fills—so they clearly read as magical sky creatures rather than ordinary fish.

### Shader-Driven Mutations (No Extra AI Art Required)
| Mutation | Visual Treatment in Unity (2D URP + Shader Graph) |
| :--- | :--- |
| **Stardust** | Twinkling gold/white sparkle particle emitter + soft warm bloom |
| **Prismatic** | Iridescent pastel rainbow sheen scrolling across the sprite |
| **Eclipse** | Deep indigo-violet body tint with a bright fiery-gold rim outline |
| **Frosted** | Pale ice-blue tint + subtle crystalline shimmer & drifting snow motes |
| **Gilded** | Warm metallic gold gradient remap + slow glinting star-crosses |

---

## 6. Scene & Diorama Composition

Every fishing location follows the same cozy, readable layout:
* **Left / Foreground Island (40%):** Rounded grassy cliff, wooden pier, or snowy ledge where the Star-Angler sits with a small landmark in the mid-ground (lighthouse, observatory dome, shrine, cozy cabin).
* **Right / Open Sky & Water Stage (60%):** Calm star-reflecting water and open twilight sky with puffy layered clouds. This open negative space is where the glowing line casts, catches leap, and the reeling minigame sits cleanly without visual clutter.
* **Depth Layers (for subtle parallax & life):**
  1. Far twilight sky gradient + twinkling star particles
  2. Slowly drifting pillowy clouds
  3. Distant horizon & water reflection plane
  4. Mid-ground landmark (lighthouse/trees)
  5. Foreground island + Star-Angler + swaying lantern glow

---

## 7. UI & Typography Direction

* **Panels & Cards:** Warm cream parchment (`#FAF3E3`) or soft translucent twilight-navy cards (`#232852` at ~90% opacity) with rounded corners, thin gold/brown borders, and tiny four-point star ornaments.
* **Typography:** Friendly, chunky rounded sans-serif for headings and catch popups (e.g., **Fredoka**, **Nunito**, or **Baloo 2**) paired with a clean rounded body font (**Quicksand** or **Nunito**) for bestiary descriptions and stats.
* **Catch Popup ("Juicy" Moment):** Darken the scene slightly, burst soft gold star particles behind the caught creature, bounce-scale the illustration in, and display its name, weight, rarity badge, and mutation shimmer.

---

## 8. AI Art Generation Prompt Templates

Use these templates to keep all generated assets locked to the **Cozy Chibi Diorama** style.

### Style Anchor (append to every prompt)
> `cozy chibi diorama art style inspired by Animal Crossing, soft 2.5D storybook illustration, warm dark-brown outlines, plush rounded proportions, gentle painterly shading, dreamy twilight periwinkle and lavender sky with warm golden lantern glow, cozy charming atmosphere, clean readable shapes, no photorealism, no harsh black outlines, no text`

### Template A — Fishing Overlook Background
> `2D game background illustration of [LOCATION, e.g., a cozy snowy observatory hilltop overlooking a calm starry sea], rounded miniature diorama cliff on the left side with [LANDMARK, e.g., a tiny striped lighthouse and pine tree], open twilight sky and calm star-reflecting water on the right side for gameplay space, pillowy pastel lavender clouds, warm golden light accents, [STYLE ANCHOR], wide 16:9 composition, no characters, no UI`

### Template B — Star-Catch / Bestiary Illustration
> `single cozy 2D game collectible sprite of [CREATURE, e.g., a chubby glowing crescent-moon jellyfish with tiny golden stars inside], centered on a solid dark indigo background for easy cutout, translucent starlight body with warm cream-gold glowing outline, cute rounded chibi proportions, [STYLE ANCHOR], centered isolated icon, no background scenery`

### Template C — Rods, Baits & Inventory Icons
> `single cozy 2D game item icon of [ITEM, e.g., a curved wooden fishing rod with a tiny brass star lantern], centered on a solid plain background, chunky toy-like chibi proportions, soft warm brown outlines, warm golden glow, [STYLE ANCHOR], clean isolated game asset`

### Negative Prompt (if your tool supports it)
> `photorealistic, 3D render noise, harsh black lineart, anime sharp angles, gritty, dark horror, messy sketch lines, pixel art, text, watermark, UI elements`

---

## 9. Unity 2D Implementation Notes

* **Pipeline:** Unity **2D URP** (Universal Render Pipeline) with **2D Lights** (point light on the lantern + global soft twilight tint) and subtle **Bloom** post-processing so the lantern, fishing line, and star-catches glow effortlessly.
* **Animation Without Sprite Sheets:**
  * Character: subtle breathing scale tween + rod bend curve + swaying lantern hinge.
  * Water & Sky: scrolling cloud layers, gentle sine-wave bobbing on floating star-fish, and particle systems for shooting stars and fireflies/stardust.
* **Target Aspect Ratio:** 16:9 (1920×1080 reference resolution) for crisp browser WebGL and desktop play.

using System.Collections.Generic;
using System.IO;
using StarFishing.Data;
using StarFishing.Fishing;
using UnityEditor;
using UnityEngine;

namespace StarFishing.Editor
{
    public static class M2ContentGenerator
    {
        private const string IconsDir = "Assets/_Project/Art/Icons";
        private const string CatchesArtDir = "Assets/_Project/Art/Catches";
        private const string SoRoot = "Assets/_Project/ScriptableObjects";

        [MenuItem("Star Fishing/Generate M2 Data Assets & Icons")]
        public static void GenerateAll()
        {
            EnsureFolder(IconsDir);
            EnsureFolder(SoRoot + "/Catches");
            EnsureFolder(SoRoot + "/Rods");
            EnsureFolder(SoRoot + "/Baits");
            EnsureFolder(SoRoot + "/Weather");
            EnsureFolder(SoRoot + "/Locations");
            EnsureFolder(SoRoot + "/Quests");

            var icons = GeneratePlaceholderIcons();
            var catches = GenerateCatches(icons);
            var rods = GenerateRods(icons["rod"]);
            var baits = GenerateBaits(icons["bait"]);
            var weathers = GenerateWeathers(icons["weather"]);
            var locations = GenerateLocations(catches);
            var quests = GenerateQuests();

            var db = LoadOrCreateAsset<ContentDatabaseSO>(SoRoot + "/SO_ContentDatabase.asset");
            db.catches = catches;
            db.rods = rods;
            db.baits = baits;
            db.weathers = weathers;
            db.locations = locations;
            db.quests = quests;
            EditorUtility.SetDirty(db);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[M2ContentGenerator] Generated {catches.Count} catches, {rods.Count} rods, {baits.Count} baits, {weathers.Count} weathers, {locations.Count} locations, {quests.Count} quests, and SO_ContentDatabase.");
        }

        private static Dictionary<string, Sprite> GeneratePlaceholderIcons()
        {
            var result = new Dictionary<string, Sprite>
            {
                ["common"] = CreateStarIcon(IconsDir + "/icon_rarity_common.png", new Color(1.00f, 0.95f, 0.77f), new Color(0.29f, 0.21f, 0.18f), new Color(1.00f, 0.88f, 0.65f, 0.35f)),
                ["uncommon"] = CreateStarIcon(IconsDir + "/icon_rarity_uncommon.png", new Color(0.32f, 0.82f, 0.72f), new Color(0.18f, 0.30f, 0.28f), new Color(0.55f, 0.96f, 0.88f, 0.40f)),
                ["rare"] = CreateStarIcon(IconsDir + "/icon_rarity_rare.png", new Color(1.00f, 0.43f, 0.71f), new Color(0.35f, 0.14f, 0.26f), new Color(1.00f, 0.68f, 0.86f, 0.45f)),
                ["mythic"] = CreateStarIcon(IconsDir + "/icon_rarity_mythic.png", new Color(1.00f, 0.83f, 0.28f), new Color(0.42f, 0.22f, 0.64f), new Color(0.65f, 0.54f, 0.98f, 0.55f)),
                ["rod"] = CreateStarIcon(IconsDir + "/icon_rod_placeholder.png", new Color(0.97f, 0.73f, 0.33f), new Color(0.29f, 0.21f, 0.18f), new Color(1.00f, 0.86f, 0.55f, 0.35f)),
                ["bait"] = CreateStarIcon(IconsDir + "/icon_bait_placeholder.png", new Color(1.00f, 0.62f, 0.78f), new Color(0.29f, 0.21f, 0.18f), new Color(1.00f, 0.80f, 0.90f, 0.35f)),
                ["weather"] = CreateStarIcon(IconsDir + "/icon_weather_placeholder.png", new Color(0.65f, 0.55f, 0.98f), new Color(0.24f, 0.14f, 0.45f), new Color(0.85f, 0.75f, 1.00f, 0.40f))
            };
            return result;
        }

        private static Sprite CreateStarIcon(string assetPath, Color fill, Color outline, Color glow)
        {
            const int size = 256;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color32[size * size];

            float cx = size * 0.5f;
            float cy = size * 0.5f;
            float outerR = size * 0.34f;
            float innerR = size * 0.16f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - cx;
                    float dy = y - cy;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float angle = Mathf.Atan2(dy, dx) + Mathf.PI * 0.5f;
                    float sector = Mathf.Repeat(angle, Mathf.PI * 2f / 5f);
                    float halfSector = Mathf.PI / 5f;
                    float t = Mathf.Abs(sector - halfSector) / halfSector;
                    float starRadius = Mathf.Lerp(innerR, outerR, Mathf.Pow(t, 0.85f));

                    float signedDist = dist - starRadius;
                    Color c = Color.clear;

                    if (signedDist <= -4f)
                    {
                        c = fill;
                    }
                    else if (signedDist <= 3f)
                    {
                        c = outline;
                    }
                    else if (signedDist <= 22f)
                    {
                        float a = 1f - (signedDist - 3f) / 19f;
                        c = new Color(glow.r, glow.g, glow.b, glow.a * a * a);
                    }

                    pixels[y * size + x] = c;
                }
            }

            tex.SetPixels32(pixels);
            tex.Apply();

            string fullPath = Path.GetFullPath(assetPath);
            File.WriteAllBytes(fullPath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);

            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spritePixelsPerUnit = 100f;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }

        private static List<StarCatchSO> GenerateCatches(Dictionary<string, Sprite> icons)
        {
            var specs = new[]
            {
                // Starlight Pier (6)
                new CatchSpec("twinkle_minnow", "Twinkle Minnow", "TwinkleMinnow", LocationId.StarlightPier, StarRarity.Common, FishAIPattern.LazyDrifter, 0.15f, 0.65f, 18, 34f, 0.45f, WeatherType.CottonCandyTwilight, false, false, "A tiny golden-cream minnow whose star-shaped tail leaves warm sparkles in the pier wake.", "catch_twinkle_minnow.png"),
                new CatchSpec("lantern_moth", "Lantern Moth", "LanternMoth", LocationId.StarlightPier, StarRarity.Common, FishAIPattern.LazyDrifter, 0.10f, 0.45f, 22, 30f, 0.50f, WeatherType.CottonCandyTwilight, false, false, "A plump pastel-pink moth that carries a tiny amber orb above the water.", null),
                new CatchSpec("pebble_starfish", "Pebble Starfish", "PebbleStarfish", LocationId.StarlightPier, StarRarity.Common, FishAIPattern.LazyDrifter, 0.25f, 0.90f, 24, 26f, 0.55f, WeatherType.CottonCandyTwilight, false, false, "A chubby lavender starfish with sleepy eyes that naps along the pier pilings.", null),
                new CatchSpec("ribbon_koi", "Ribbon Koi", "RibbonKoi", LocationId.StarlightPier, StarRarity.Uncommon, FishAIPattern.ZigZagDart, 0.80f, 2.40f, 55, 16f, 0.85f, WeatherType.CottonCandyTwilight, true, false, "A pink-and-cyan koi whose flowing stardust fins shimmer like silk ribbons.", "catch_ribbon_koi.png"),
                new CatchSpec("lighthouse_firefly_jar", "Lighthouse Firefly-Jar", "LighthouseFireflyJar", LocationId.StarlightPier, StarRarity.Rare, FishAIPattern.GravityPulse, 0.50f, 1.40f, 135, 7f, 1.20f, WeatherType.MagentaMeteorShower, true, false, "A floating glass bottle housing miniature constellation sprites.", null),
                new CatchSpec("sunken_crown_ray", "Sunken Crown Ray", "SunkenCrownRay", LocationId.StarlightPier, StarRarity.Mythic, FishAIPattern.ShootingStarDash, 3.20f, 8.50f, 380, 2.2f, 1.65f, WeatherType.VelvetEclipse, true, false, "A luminous violet manta ray trailing golden constellations beneath the lighthouse.", "catch_sunken_crown_ray.png"),

                // Cotton-Candy Cliffs (6)
                new CatchSpec("cloud_puffin", "Cloud Puffin", "CloudPuffin", LocationId.CottonCandyCliffs, StarRarity.Common, FishAIPattern.LazyDrifter, 0.30f, 1.10f, 28, 32f, 0.55f, WeatherType.CottonCandyTwilight, false, false, "A round cotton-pink sky-bird shaped like a toasted marshmallow.", null),
                new CatchSpec("dream_jelly", "Dream Jelly", "DreamJelly", LocationId.CottonCandyCliffs, StarRarity.Common, FishAIPattern.LazyDrifter, 0.20f, 0.80f, 30, 30f, 0.60f, WeatherType.CottonCandyTwilight, false, false, "A translucent lavender jellyfish drifting on pastel bubbles.", null),
                new CatchSpec("fluffy_sky_slug", "Fluffy Sky-Slug", "FluffySkySlug", LocationId.CottonCandyCliffs, StarRarity.Common, FishAIPattern.LazyDrifter, 0.18f, 0.70f, 32, 26f, 0.60f, WeatherType.CottonCandyTwilight, false, false, "A chubby pastel sea-bunny that rides the warm cliffside updrafts.", null),
                new CatchSpec("peach_comet_fin", "Peach Comet-Fin", "PeachCometFin", LocationId.CottonCandyCliffs, StarRarity.Uncommon, FishAIPattern.ZigZagDart, 0.65f, 1.90f, 70, 17f, 0.95f, WeatherType.MagentaMeteorShower, true, false, "A warm peach-and-gold fish with a sparkling comet tail.", null),
                new CatchSpec("crescent_owl", "Crescent Owl", "CrescentOwl", LocationId.CottonCandyCliffs, StarRarity.Rare, FishAIPattern.GravityPulse, 0.90f, 2.30f, 165, 7.5f, 1.28f, WeatherType.VelvetEclipse, true, false, "A sleepy chibi owl perched on a glowing crescent moon.", "catch_crescent_owl.png"),
                new CatchSpec("cotton_candy_whale", "Cotton-Candy Whale", "CottonCandyWhale", LocationId.CottonCandyCliffs, StarRarity.Mythic, FishAIPattern.ShootingStarDash, 6.00f, 14.50f, 440, 2.2f, 1.72f, WeatherType.CottonCandyTwilight, true, false, "A miniature pastel-pink and violet sky-whale spraying warm star mist.", null),

                // Prism Lake (6)
                new CatchSpec("neon_tetra_star", "Neon Tetra-Star", "NeonTetraStar", LocationId.PrismLake, StarRarity.Common, FishAIPattern.LazyDrifter, 0.12f, 0.45f, 36, 32f, 0.68f, WeatherType.NeonAurora, false, false, "An electric cyan and magenta minnow that glows like a tiny neon sign.", null),
                new CatchSpec("crystal_tadpole", "Crystal Tadpole", "CrystalTadpole", LocationId.PrismLake, StarRarity.Common, FishAIPattern.LazyDrifter, 0.10f, 0.40f, 38, 28f, 0.70f, WeatherType.NeonAurora, false, false, "A clear prism-bodied tadpole reflecting the aurora overhead.", null),
                new CatchSpec("mirror_carp", "Mirror Carp", "MirrorCarp", LocationId.PrismLake, StarRarity.Uncommon, FishAIPattern.ZigZagDart, 1.10f, 3.20f, 88, 18f, 1.00f, WeatherType.NeonAurora, true, false, "A sleek indigo-and-cyan carp whose scales mirror the night constellations.", null),
                new CatchSpec("aurora_eel", "Aurora Eel", "AuroraEel", LocationId.PrismLake, StarRarity.Uncommon, FishAIPattern.ZigZagDart, 0.85f, 2.60f, 96, 15f, 1.08f, WeatherType.NeonAurora, true, false, "A ribbon-like eel shimmering in bright pink and aqua.", null),
                new CatchSpec("prism_axolotl", "Prism Axolotl", "PrismAxolotl", LocationId.PrismLake, StarRarity.Rare, FishAIPattern.GravityPulse, 0.75f, 1.80f, 210, 7.5f, 1.38f, WeatherType.NeonAurora, true, false, "An adorable chibi axolotl with glowing magenta star-gills.", null),
                new CatchSpec("northern_light_leviathan", "Northern Light Leviathan", "NorthernLightLeviathan", LocationId.PrismLake, StarRarity.Mythic, FishAIPattern.ShootingStarDash, 8.50f, 19.00f, 560, 2.0f, 1.85f, WeatherType.NeonAurora, true, false, "A cozy dragon-serpent woven from dancing neon aurora ribbons.", null),

                // The Floating Observatory (6)
                new CatchSpec("starlight_seahorse", "Starlight Seahorse", "StarlightSeahorse", LocationId.FloatingObservatory, StarRarity.Uncommon, FishAIPattern.ZigZagDart, 0.35f, 1.05f, 120, 28f, 1.12f, WeatherType.CottonCandyTwilight, false, false, "A golden-violet seahorse curled around a miniature star.", null),
                new CatchSpec("clockwork_beetle", "Clockwork Beetle", "ClockworkBeetle", LocationId.FloatingObservatory, StarRarity.Uncommon, FishAIPattern.ZigZagDart, 0.40f, 1.25f, 130, 25f, 1.18f, WeatherType.MagentaMeteorShower, false, false, "A brass-and-enamel chibi beetle with spinning star gears.", null),
                new CatchSpec("bottled_nebula", "Bottled Nebula", "BottledNebula", LocationId.FloatingObservatory, StarRarity.Rare, FishAIPattern.GravityPulse, 0.60f, 1.60f, 260, 15f, 1.45f, WeatherType.MagentaMeteorShower, true, false, "A round potion-orb swirling with miniature pink and purple galaxies.", null),
                new CatchSpec("zodiac_fox", "Zodiac Fox", "ZodiacFox", LocationId.FloatingObservatory, StarRarity.Rare, FishAIPattern.GravityPulse, 1.40f, 3.60f, 290, 13f, 1.52f, WeatherType.VelvetEclipse, true, false, "A tiny floating nine-tailed star-fox made of glowing constellations.", null),
                new CatchSpec("eclipse_phoenix", "Eclipse Phoenix", "EclipsePhoenix", LocationId.FloatingObservatory, StarRarity.Mythic, FishAIPattern.ShootingStarDash, 2.80f, 7.20f, 680, 4.5f, 1.90f, WeatherType.VelvetEclipse, true, false, "A radiant magenta-and-gold chibi bird wearing a ringed eclipse halo.", null),
                new CatchSpec("astral_monarch", "The Astral Monarch", "AstralMonarch", LocationId.FloatingObservatory, StarRarity.Mythic, FishAIPattern.ShootingStarDash, 4.20f, 11.50f, 950, 2.8f, 2.00f, WeatherType.VelvetEclipse, true, false, "A majestic translucent star-butterfly crowned with a glowing ring of planets.", null)
            };

            var list = new List<StarCatchSO>(specs.Length);
            foreach (var s in specs)
            {
                string path = $"{SoRoot}/Catches/SO_Catch_{s.AssetSuffix}.asset";
                var so = LoadOrCreateAsset<StarCatchSO>(path);
                so.id = s.Id;
                so.displayName = s.DisplayName;
                so.location = s.Location;
                so.rarity = s.Rarity;
                so.aiPattern = s.AiPattern;
                so.minWeightKg = s.MinWeightKg;
                so.maxWeightKg = s.MaxWeightKg;
                so.baseValueStarbits = s.BaseValueStarbits;
                so.spawnWeight = s.SpawnWeight;
                so.difficulty = s.Difficulty;
                so.preferredWeather = s.PreferredWeather;
                so.hasPreferredWeather = s.HasPreferredWeather;
                so.requiresPreferredWeather = s.RequiresPreferredWeather;
                so.flavorText = s.FlavorText;

                Sprite sprite = null;
                if (!string.IsNullOrEmpty(s.ExistingArtFile))
                {
                    sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{CatchesArtDir}/{s.ExistingArtFile}");
                }
                if (sprite == null)
                {
                    sprite = icons[s.Rarity.ToString().ToLowerInvariant()];
                }
                so.illustration = sprite;

                EditorUtility.SetDirty(so);
                list.Add(so);
            }
            return list;
        }

        private static List<RodSO> GenerateRods(Sprite icon)
        {
            var list = new List<RodSO>(4);

            var r1 = LoadOrCreateAsset<RodSO>(SoRoot + "/Rods/SO_Rod_DriftwoodLantern.asset");
            r1.id = "driftwood_lantern";
            r1.displayName = "Driftwood Lantern Rod";
            r1.description = "A cozy starter rod hung with a warm brass lantern. Balanced and reliable.";
            r1.priceStarbits = 0;
            r1.unlockedByDefault = true;
            r1.requiredQuestId = string.Empty;
            r1.lanternZoneWidthBonus = 0f;
            r1.controlSmoothing = 0f;
            r1.luckBonus = 0f;
            r1.mutationChanceBonus = 0f;
            r1.dashResistance = 0f;
            r1.lineGlowColor = new Color(1.00f, 0.83f, 0.28f, 1f);
            r1.icon = icon;
            EditorUtility.SetDirty(r1);
            list.Add(r1);

            var r2 = LoadOrCreateAsset<RodSO>(SoRoot + "/Rods/SO_Rod_CottonCloud.asset");
            r2.id = "cotton_cloud";
            r2.displayName = "Cotton-Cloud Rod";
            r2.description = "Cushioned with pastel cloud-silk for a wider Lantern Zone and gentler reeling.";
            r2.priceStarbits = 450;
            r2.unlockedByDefault = false;
            r2.requiredQuestId = string.Empty;
            r2.lanternZoneWidthBonus = 0.04f;
            r2.controlSmoothing = 0.15f;
            r2.luckBonus = 0.05f;
            r2.mutationChanceBonus = 0.03f;
            r2.dashResistance = 0.10f;
            r2.lineGlowColor = new Color(1.00f, 0.68f, 0.82f, 1f);
            r2.icon = icon;
            EditorUtility.SetDirty(r2);
            list.Add(r2);

            var r3 = LoadOrCreateAsset<RodSO>(SoRoot + "/Rods/SO_Rod_PrismCrystal.asset");
            r3.id = "prism_crystal";
            r3.displayName = "Prism Crystal Rod";
            r3.description = "Refracts starlight into +25% mutation chance with a sparkling cyan-magenta line.";
            r3.priceStarbits = 1800;
            r3.unlockedByDefault = false;
            r3.requiredQuestId = string.Empty;
            r3.lanternZoneWidthBonus = 0.05f;
            r3.controlSmoothing = 0.20f;
            r3.luckBonus = 0.12f;
            r3.mutationChanceBonus = 0.25f;
            r3.dashResistance = 0.20f;
            r3.lineGlowColor = new Color(0.32f, 0.82f, 0.96f, 1f);
            r3.icon = icon;
            EditorUtility.SetDirty(r3);
            list.Add(r3);

            var r4 = LoadOrCreateAsset<RodSO>(SoRoot + "/Rods/SO_Rod_CelestialCrown.asset");
            r4.id = "celestial_crown";
            r4.displayName = "Celestial Crown Rod";
            r4.description = "Momo's masterwork. High luck, steady against Mythic dashes, and a rainbow starlight trail.";
            r4.priceStarbits = 5500;
            r4.unlockedByDefault = false;
            r4.requiredQuestId = "q5_prism_lens";
            r4.lanternZoneWidthBonus = 0.08f;
            r4.controlSmoothing = 0.30f;
            r4.luckBonus = 0.25f;
            r4.mutationChanceBonus = 0.30f;
            r4.dashResistance = 0.40f;
            r4.lineGlowColor = new Color(1.00f, 0.43f, 0.71f, 1f);
            r4.icon = icon;
            EditorUtility.SetDirty(r4);
            list.Add(r4);

            return list;
        }

        private static List<BaitSO> GenerateBaits(Sprite icon)
        {
            var list = new List<BaitSO>(4);

            var b1 = LoadOrCreateAsset<BaitSO>(SoRoot + "/Baits/SO_Bait_SugarStarCrumb.asset");
            b1.id = "sugar_star_crumb";
            b1.displayName = "Sugar-Star Crumb";
            b1.description = "Sweet stardust crumbs that attract bites 30% faster.";
            b1.priceStarbits = 30;
            b1.packQuantity = 5;
            b1.biteTimeMultiplier = 0.70f;
            b1.luckBonus = 0.02f;
            b1.mutationChanceBonus = 0f;
            b1.weightBonus = 0f;
            b1.preferredRarity = StarRarity.Common;
            b1.preferredRarityMultiplier = 1.0f;
            b1.icon = icon;
            EditorUtility.SetDirty(b1);
            list.Add(b1);

            var b2 = LoadOrCreateAsset<BaitSO>(SoRoot + "/Baits/SO_Bait_BerryNebulaJelly.asset");
            b2.id = "berry_nebula_jelly";
            b2.displayName = "Berry Nebula Jelly";
            b2.description = "Swirled berry jelly that boosts Uncommon star-catches.";
            b2.priceStarbits = 75;
            b2.packQuantity = 5;
            b2.biteTimeMultiplier = 0.85f;
            b2.luckBonus = 0.08f;
            b2.mutationChanceBonus = 0.04f;
            b2.weightBonus = 0.05f;
            b2.preferredRarity = StarRarity.Uncommon;
            b2.preferredRarityMultiplier = 1.6f;
            b2.icon = icon;
            EditorUtility.SetDirty(b2);
            list.Add(b2);

            var b3 = LoadOrCreateAsset<BaitSO>(SoRoot + "/Baits/SO_Bait_AuroraDewdrop.asset");
            b3.id = "aurora_dewdrop";
            b3.displayName = "Aurora Dewdrop";
            b3.description = "Iridescent dew that boosts Mutation chance and Rare catches.";
            b3.priceStarbits = 160;
            b3.packQuantity = 5;
            b3.biteTimeMultiplier = 0.90f;
            b3.luckBonus = 0.14f;
            b3.mutationChanceBonus = 0.18f;
            b3.weightBonus = 0.10f;
            b3.preferredRarity = StarRarity.Rare;
            b3.preferredRarityMultiplier = 1.75f;
            b3.icon = icon;
            EditorUtility.SetDirty(b3);
            list.Add(b3);

            var b4 = LoadOrCreateAsset<BaitSO>(SoRoot + "/Baits/SO_Bait_CometDust.asset");
            b4.id = "comet_dust";
            b4.displayName = "Comet Dust";
            b4.description = "Finely ground comet tail that lures Mythic catches and heavier weights.";
            b4.priceStarbits = 320;
            b4.packQuantity = 5;
            b4.biteTimeMultiplier = 0.95f;
            b4.luckBonus = 0.25f;
            b4.mutationChanceBonus = 0.15f;
            b4.weightBonus = 0.25f;
            b4.preferredRarity = StarRarity.Mythic;
            b4.preferredRarityMultiplier = 2.0f;
            b4.icon = icon;
            EditorUtility.SetDirty(b4);
            list.Add(b4);

            return list;
        }

        private static List<WeatherSO> GenerateWeathers(Sprite icon)
        {
            var list = new List<WeatherSO>(4);

            var w1 = LoadOrCreateAsset<WeatherSO>(SoRoot + "/Weather/SO_Weather_CottonCandyTwilight.asset");
            w1.id = "cotton_candy_twilight";
            w1.weatherType = WeatherType.CottonCandyTwilight;
            w1.displayName = "Cotton-Candy Twilight";
            w1.bonusSummary = "Cozy Twilight: Boosts Common & Uncommon catches + Cotton-Cloud mutations";
            w1.description = "Vivid magenta-pink horizon, soft violet zenith, and warm peach clouds.";
            w1.durationSeconds = 300f;
            w1.rareAndMythicMultiplier = 1.0f;
            w1.commonAndUncommonMultiplier = 1.25f;
            w1.boostedMutation = MutationType.CottonCloud;
            w1.mutationWeightMultiplier = 1.5f;
            w1.zenithColor = new Color(0.24f, 0.14f, 0.45f, 1f);
            w1.horizonColor = new Color(1.00f, 0.48f, 0.72f, 1f);
            w1.cloudTint = new Color(1.00f, 0.84f, 0.89f, 1f);
            w1.ambientLightColor = new Color(0.86f, 0.72f, 0.96f, 1f);
            w1.icon = icon;
            EditorUtility.SetDirty(w1);
            list.Add(w1);

            var w2 = LoadOrCreateAsset<WeatherSO>(SoRoot + "/Weather/SO_Weather_NeonAurora.asset");
            w2.id = "neon_aurora";
            w2.weatherType = WeatherType.NeonAurora;
            w2.displayName = "Neon Aurora";
            w2.bonusSummary = "Neon Aurora: 3x Prismatic Mutation Chance";
            w2.description = "Electric cyan and hot-pink aurora ribbons dance overhead.";
            w2.durationSeconds = 300f;
            w2.rareAndMythicMultiplier = 1.25f;
            w2.commonAndUncommonMultiplier = 1.0f;
            w2.boostedMutation = MutationType.Prismatic;
            w2.mutationWeightMultiplier = 3.0f;
            w2.zenithColor = new Color(0.11f, 0.15f, 0.40f, 1f);
            w2.horizonColor = new Color(0.32f, 0.88f, 0.86f, 1f);
            w2.cloudTint = new Color(0.75f, 0.92f, 1.00f, 1f);
            w2.ambientLightColor = new Color(0.68f, 0.92f, 0.96f, 1f);
            w2.icon = icon;
            EditorUtility.SetDirty(w2);
            list.Add(w2);

            var w3 = LoadOrCreateAsset<WeatherSO>(SoRoot + "/Weather/SO_Weather_MagentaMeteorShower.asset");
            w3.id = "magenta_meteor_shower";
            w3.weatherType = WeatherType.MagentaMeteorShower;
            w3.displayName = "Magenta Meteor Shower";
            w3.bonusSummary = "Meteor Shower: Boosts Rare/Mythic rates & Stardust mutations";
            w3.description = "Diagonal shooting stars streak across the sky with neon-yellow trails.";
            w3.durationSeconds = 300f;
            w3.rareAndMythicMultiplier = 1.75f;
            w3.commonAndUncommonMultiplier = 1.0f;
            w3.boostedMutation = MutationType.Stardust;
            w3.mutationWeightMultiplier = 2.5f;
            w3.zenithColor = new Color(0.28f, 0.10f, 0.46f, 1f);
            w3.horizonColor = new Color(1.00f, 0.36f, 0.66f, 1f);
            w3.cloudTint = new Color(1.00f, 0.72f, 0.86f, 1f);
            w3.ambientLightColor = new Color(0.95f, 0.72f, 0.88f, 1f);
            w3.icon = icon;
            EditorUtility.SetDirty(w3);
            list.Add(w3);

            var w4 = LoadOrCreateAsset<WeatherSO>(SoRoot + "/Weather/SO_Weather_VelvetEclipse.asset");
            w4.id = "velvet_eclipse";
            w4.weatherType = WeatherType.VelvetEclipse;
            w4.displayName = "Velvet Eclipse";
            w4.bonusSummary = "Velvet Eclipse: Boosts Mythic spawns & 3x Eclipse mutations";
            w4.description = "Deep royal purple sky crowned by a glowing hot-pink and gold ringed moon.";
            w4.durationSeconds = 300f;
            w4.rareAndMythicMultiplier = 2.0f;
            w4.commonAndUncommonMultiplier = 0.9f;
            w4.boostedMutation = MutationType.Eclipse;
            w4.mutationWeightMultiplier = 3.0f;
            w4.zenithColor = new Color(0.10f, 0.06f, 0.24f, 1f);
            w4.horizonColor = new Color(0.62f, 0.22f, 0.68f, 1f);
            w4.cloudTint = new Color(0.68f, 0.52f, 0.88f, 1f);
            w4.ambientLightColor = new Color(0.72f, 0.56f, 0.94f, 1f);
            w4.icon = icon;
            EditorUtility.SetDirty(w4);
            list.Add(w4);

            return list;
        }

        private static List<LocationSO> GenerateLocations(List<StarCatchSO> allCatches)
        {
            var list = new List<LocationSO>(4);

            list.Add(BuildLocation("SO_Location_StarlightPier.asset", "starlight_pier", LocationId.StarlightPier, "Starlight Pier",
                "Cozy cobbled town square, Pip's Observatory, Momo's Lantern Shop, and a long wooden pier extending into starry water.",
                true, string.Empty, new[] { "Pier Tip", "Lighthouse Rocks" }, allCatches));

            list.Add(BuildLocation("SO_Location_CottonCandyCliffs.asset", "cotton_candy_cliffs", LocationId.CottonCandyCliffs, "Cotton-Candy Cliffs",
                "Stepped grassy bluffs lined with daisies, Sora's sky-watch camp, and a cliff edge overlooking pink-and-violet clouds.",
                true, string.Empty, new[] { "Daisy Overlook", "Cloud-Drop Ledge" }, allCatches));

            list.Add(BuildLocation("SO_Location_PrismLake.asset", "prism_lake", LocationId.PrismLake, "Prism Lake",
                "High-altitude mirror lake crossed by an arched wooden footbridge and ringed by glowing crystal pines.",
                false, "q2_warming_the_wick", new[] { "Bridge Arch", "Crystal Cove" }, allCatches));

            list.Add(BuildLocation("SO_Location_FloatingObservatory.asset", "floating_observatory", LocationId.FloatingObservatory, "The Floating Observatory",
                "Dreamy floating stone terrace suspended in magenta-lit clouds, ringed by ancient star-pillars and astrolabes.",
                false, "q6_key_to_the_clouds", new[] { "Astral Balcony" }, allCatches));

            return list;
        }

        private static LocationSO BuildLocation(
            string fileName,
            string id,
            LocationId locationId,
            string displayName,
            string description,
            bool unlockedByDefault,
            string requiredQuestId,
            string[] spots,
            List<StarCatchSO> allCatches)
        {
            var loc = LoadOrCreateAsset<LocationSO>($"{SoRoot}/Locations/{fileName}");
            loc.id = id;
            loc.locationId = locationId;
            loc.displayName = displayName;
            loc.description = description;
            loc.unlockedByDefault = unlockedByDefault;
            loc.requiredQuestId = requiredQuestId;
            loc.fishingSpotNames = spots;
            loc.catchPool = new List<StarCatchSO>();
            for (int i = 0; i < allCatches.Count; i++)
            {
                if (allCatches[i] != null && allCatches[i].location == locationId)
                {
                    loc.catchPool.Add(allCatches[i]);
                }
            }
            EditorUtility.SetDirty(loc);
            return loc;
        }

        private static List<QuestSO> GenerateQuests()
        {
            var list = new List<QuestSO>(6);

            var q1 = LoadOrCreateAsset<QuestSO>(SoRoot + "/Quests/SO_Quest_01_FirstStarfall.asset");
            q1.id = "q1_first_starfall";
            q1.questNumber = 1;
            q1.title = "First Starfall";
            q1.giverNpc = QuestNpcId.Pip;
            q1.description = "Catch 3 Star-Catches from Starlight Pier and bring them to Pip's Observatory.";
            q1.prerequisiteQuestId = string.Empty;
            q1.objectiveType = QuestObjectiveType.CatchAnyCount;
            q1.targetCount = 3;
            q1.rewardStarbits = 120;
            q1.unlocksLocationId = string.Empty;
            q1.unlocksRodId = string.Empty;
            EditorUtility.SetDirty(q1);
            list.Add(q1);

            var q2 = LoadOrCreateAsset<QuestSO>(SoRoot + "/Quests/SO_Quest_02_WarmingTheWick.asset");
            q2.id = "q2_warming_the_wick";
            q2.questNumber = 2;
            q2.title = "Warming the Wick";
            q2.giverNpc = QuestNpcId.Momo;
            q2.description = "Catch 2 Stardust-mutated critters so Momo can kindle the path to Prism Lake.";
            q2.prerequisiteQuestId = "q1_first_starfall";
            q2.objectiveType = QuestObjectiveType.CatchWithMutationCount;
            q2.targetCount = 2;
            q2.requiredMutation = MutationType.Stardust;
            q2.rewardStarbits = 250;
            q2.unlocksLocationId = "prism_lake";
            q2.unlocksRodId = string.Empty;
            EditorUtility.SetDirty(q2);
            list.Add(q2);

            var q3 = LoadOrCreateAsset<QuestSO>(SoRoot + "/Quests/SO_Quest_03_ChasingTheAurora.asset");
            q3.id = "q3_chasing_the_aurora";
            q3.questNumber = 3;
            q3.title = "Chasing the Aurora";
            q3.giverNpc = QuestNpcId.Sora;
            q3.description = "Catch 2 Star-Catches while Neon Aurora is lighting up the sky.";
            q3.prerequisiteQuestId = "q1_first_starfall";
            q3.objectiveType = QuestObjectiveType.CatchDuringWeatherCount;
            q3.targetCount = 2;
            q3.requiredWeather = WeatherType.NeonAurora;
            q3.rewardStarbits = 320;
            q3.unlocksLocationId = string.Empty;
            q3.unlocksRodId = string.Empty;
            EditorUtility.SetDirty(q3);
            list.Add(q3);

            var q4 = LoadOrCreateAsset<QuestSO>(SoRoot + "/Quests/SO_Quest_04_AtlasOfWonders.asset");
            q4.id = "q4_atlas_of_wonders";
            q4.questNumber = 4;
            q4.title = "Atlas of Wonders";
            q4.giverNpc = QuestNpcId.Pip;
            q4.description = "Discover 10 unique Star-Catch species in your Star Atlas.";
            q4.prerequisiteQuestId = "q1_first_starfall";
            q4.objectiveType = QuestObjectiveType.DiscoverUniqueSpeciesCount;
            q4.targetCount = 10;
            q4.rewardStarbits = 450;
            q4.unlocksLocationId = string.Empty;
            q4.unlocksRodId = string.Empty;
            EditorUtility.SetDirty(q4);
            list.Add(q4);

            var q5 = LoadOrCreateAsset<QuestSO>(SoRoot + "/Quests/SO_Quest_05_PrismLens.asset");
            q5.id = "q5_prism_lens";
            q5.questNumber = 5;
            q5.title = "Prism Lens";
            q5.giverNpc = QuestNpcId.Momo;
            q5.description = "Catch 2 Rare Star-Catches at Prism Lake to calibrate the Celestial Crown Rod.";
            q5.prerequisiteQuestId = "q2_warming_the_wick";
            q5.objectiveType = QuestObjectiveType.CatchRarityCount;
            q5.targetCount = 2;
            q5.requiredLocation = LocationId.PrismLake;
            q5.filterByLocation = true;
            q5.requiredRarity = StarRarity.Rare;
            q5.filterByRarity = true;
            q5.rewardStarbits = 600;
            q5.unlocksLocationId = string.Empty;
            q5.unlocksRodId = "celestial_crown";
            EditorUtility.SetDirty(q5);
            list.Add(q5);

            var q6 = LoadOrCreateAsset<QuestSO>(SoRoot + "/Quests/SO_Quest_06_KeyToTheClouds.asset");
            q6.id = "q6_key_to_the_clouds";
            q6.questNumber = 6;
            q6.title = "Key to the Clouds";
            q6.giverNpc = QuestNpcId.Sora;
            q6.description = "Catch 1 Mythic Star-Catch to unlock the Sky Gate to The Floating Observatory.";
            q6.prerequisiteQuestId = "q3_chasing_the_aurora";
            q6.objectiveType = QuestObjectiveType.CatchRarityCount;
            q6.targetCount = 1;
            q6.requiredRarity = StarRarity.Mythic;
            q6.filterByRarity = true;
            q6.rewardStarbits = 900;
            q6.unlocksLocationId = "floating_observatory";
            q6.unlocksRodId = string.Empty;
            EditorUtility.SetDirty(q6);
            list.Add(q6);

            return list;
        }

        private static T LoadOrCreateAsset<T>(string path) where T : ScriptableObject
        {
            T existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null) return existing;

            T created = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(created, path);
            return created;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string[] parts = path.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, parts[i]);
                }
                current = next;
            }
        }

        private readonly struct CatchSpec
        {
            public readonly string Id;
            public readonly string DisplayName;
            public readonly string AssetSuffix;
            public readonly LocationId Location;
            public readonly StarRarity Rarity;
            public readonly FishAIPattern AiPattern;
            public readonly float MinWeightKg;
            public readonly float MaxWeightKg;
            public readonly int BaseValueStarbits;
            public readonly float SpawnWeight;
            public readonly float Difficulty;
            public readonly WeatherType PreferredWeather;
            public readonly bool HasPreferredWeather;
            public readonly bool RequiresPreferredWeather;
            public readonly string FlavorText;
            public readonly string ExistingArtFile;

            public CatchSpec(
                string id,
                string displayName,
                string assetSuffix,
                LocationId location,
                StarRarity rarity,
                FishAIPattern aiPattern,
                float minWeightKg,
                float maxWeightKg,
                int baseValueStarbits,
                float spawnWeight,
                float difficulty,
                WeatherType preferredWeather,
                bool hasPreferredWeather,
                bool requiresPreferredWeather,
                string flavorText,
                string existingArtFile)
            {
                Id = id;
                DisplayName = displayName;
                AssetSuffix = assetSuffix;
                Location = location;
                Rarity = rarity;
                AiPattern = aiPattern;
                MinWeightKg = minWeightKg;
                MaxWeightKg = maxWeightKg;
                BaseValueStarbits = baseValueStarbits;
                SpawnWeight = spawnWeight;
                Difficulty = difficulty;
                PreferredWeather = preferredWeather;
                HasPreferredWeather = hasPreferredWeather;
                RequiresPreferredWeather = requiresPreferredWeather;
                FlavorText = flavorText;
                ExistingArtFile = existingArtFile;
            }
        }
    }
}

using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using StarFishing.Fishing;
using StarFishing.Player;
using StarFishing.UI;
using StarFishing.World;

namespace StarFishing.Editor
{
    public static class M1SceneBuilder
    {
        // Style Guide Palette (VISUAL_STYLE_GUIDE.md)
        private static readonly Color InkBrown = new Color(0.29f, 0.21f, 0.18f, 1f);         // #4A352E
        private static readonly Color CocoaWood = new Color(0.56f, 0.39f, 0.30f, 1f);
        private static readonly Color PlankWood = new Color(0.95f, 0.88f, 0.80f, 1f);        // Light tint over warm plank texture
        private static readonly Color KnitCream = new Color(0.90f, 0.84f, 0.75f, 1f);        // #E6D3B8 warm cream
        private static readonly Color CloudCream = new Color(1.00f, 0.98f, 0.90f, 1f);       // #FFF9E6
        private static readonly Color Terracotta = new Color(0.84f, 0.38f, 0.30f, 1f);       // #C95B48
        private static readonly Color MeadowMoss = new Color(0.92f, 0.96f, 0.88f, 1f);       // Subtle tint over grass texture
        private static readonly Color PineMoss = new Color(0.46f, 0.68f, 0.42f, 1f);
        private static readonly Color DeepLeaf = new Color(0.26f, 0.46f, 0.33f, 1f);         // #3D6344
        private static readonly Color CliffSoil = new Color(0.92f, 0.84f, 0.78f, 1f);        // Subtle tint over soil texture
        private static readonly Color CobbleStone = new Color(0.96f, 0.94f, 0.98f, 1f);      // Subtle tint over cobble texture
        private static readonly Color BoulderTint = new Color(0.72f, 0.70f, 0.80f, 1f);
        private static readonly Color BlossomPink = new Color(1.00f, 0.64f, 0.82f, 1f);
        private static readonly Color BlossomLight = new Color(1.00f, 0.80f, 0.90f, 1f);
        private static readonly Color DomeCopper = new Color(0.58f, 0.37f, 0.26f, 1f);
        private static readonly Color DarkTimber = new Color(0.32f, 0.21f, 0.15f, 1f);
        private static readonly Color LeatherBoot = new Color(0.46f, 0.28f, 0.19f, 1f);
        private static readonly Color LeatherSatchel = new Color(0.56f, 0.36f, 0.22f, 1f);
        private static readonly Color RopeTan = new Color(0.88f, 0.78f, 0.58f, 1f);
        private static readonly Color BrassGold = new Color(0.90f, 0.72f, 0.32f, 1f);
        private static readonly Color BerryPink = new Color(1.00f, 0.43f, 0.71f, 1f);        // #FF6EB4
        private static readonly Color MintTeal = new Color(0.32f, 0.82f, 0.72f, 1f);         // #52D1B8
        private static readonly Color StarbitGold = new Color(1.00f, 0.83f, 0.28f, 1f);      // #FFD447
        private static readonly Color WarmAmber = new Color(0.99f, 0.78f, 0.38f, 1f);        // #F7B955
        private static readonly Color SkinPeach = new Color(1.00f, 0.86f, 0.76f, 1f);
        private static readonly Color RosyCheek = new Color(1.00f, 0.56f, 0.65f, 1f);
        private static readonly Color DenimBlue = new Color(0.38f, 0.54f, 0.74f, 1f);
        private static readonly Color CoatCaramel = new Color(0.76f, 0.56f, 0.40f, 1f);
        private static readonly Color CloudLavender = new Color(0.88f, 0.78f, 0.98f, 1f);
        private static readonly Color CloudPeach = new Color(1.00f, 0.84f, 0.89f, 1f);
        private static readonly Color RimWarmGold = new Color(1.00f, 0.86f, 0.64f, 1f);
        private static readonly Color RimLavender = new Color(0.86f, 0.76f, 1.00f, 1f);

        private const string MatDir = "Assets/_Project/Art/Materials";
        private const string TexDir = "Assets/_Project/Art/Textures";
        private const string ModelDir = "Assets/_Project/Art/Models";

        [MenuItem("Star Fishing/Build M0 & M1 3D World_Beta Scene")]
        [MenuItem("Star Fishing/Build M3 Starlight Pier Hub Scene")]
        public static void BuildAll()
        {
            EnsureFolder(MatDir);
            ConfigureBuildSettings();
            Configure3DURPRenderer();
            ConfigureAllArtTextures();
            ConfigureAllModels();
            ConfigureGlobalPostProcessing();
            BuildWorldBeta3DScene();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[M1SceneBuilder] Successfully built upgraded Animal Crossing-style 3D World_Beta.unity with Blender models, PBR textures, and stylized shaders.");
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

        private static void ConfigureBuildSettings()
        {
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/_Project/Scenes/Boot.unity", true),
                new EditorBuildSettingsScene("Assets/_Project/Scenes/MainMenu.unity", true),
                new EditorBuildSettingsScene("Assets/_Project/Scenes/World_Beta.unity", true)
            };
        }

        private static void Configure3DURPRenderer()
        {
            const string renderer3DPath = "Assets/Settings/Renderer3D.asset";
            UniversalRendererData renderer3D = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(renderer3DPath);
            if (renderer3D == null)
            {
                renderer3D = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(renderer3D, renderer3DPath);
                EditorUtility.SetDirty(renderer3D);
            }

            const string urpPath = "Assets/Settings/UniversalRP.asset";
            UniversalRenderPipelineAsset urpAsset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(urpPath);
            if (urpAsset != null)
            {
                SerializedObject so = new SerializedObject(urpAsset);
                SerializedProperty listProp = so.FindProperty("m_RendererDataList");
                if (listProp != null)
                {
                    if (listProp.arraySize == 0) listProp.arraySize = 1;
                    listProp.GetArrayElementAtIndex(0).objectReferenceValue = renderer3D;
                }
                SetProp(so, "m_DefaultRendererIndex", 0);
                // Enable Depth & Opaque textures for shoreline foam & water refraction!
                SetProp(so, "m_RequireDepthTexture", 1);
                SetProp(so, "m_RequireOpaqueTexture", 1);
                SetProp(so, "m_SoftShadowsSupported", 1);
                SetProp(so, "m_MSAA", 4);
                SetProp(so, "m_SupportsHDR", 1);
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(urpAsset);
            }
        }

        private static void SetProp(SerializedObject so, string name, int val)
        {
            SerializedProperty p = so.FindProperty(name);
            if (p != null)
            {
                if (p.propertyType == SerializedPropertyType.Boolean) p.boolValue = val != 0;
                else if (p.propertyType == SerializedPropertyType.Integer) p.intValue = val;
            }
        }

        private static void ConfigureAllArtTextures()
        {
            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/_Project/Art" });
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) continue;

                bool changed = false;
                if (path.StartsWith(TexDir))
                {
                    // 3D PBR Albedo & Normal Maps
                    bool isNormal = path.Contains("_normal");
                    TextureImporterType desiredType = isNormal ? TextureImporterType.NormalMap : TextureImporterType.Default;
                    if (importer.textureType != desiredType)
                    {
                        importer.textureType = desiredType;
                        changed = true;
                    }
                    if (importer.wrapMode != TextureWrapMode.Repeat)
                    {
                        importer.wrapMode = TextureWrapMode.Repeat;
                        changed = true;
                    }
                    if (!importer.mipmapEnabled)
                    {
                        importer.mipmapEnabled = true;
                        changed = true;
                    }
                    if (importer.anisoLevel < 4)
                    {
                        importer.anisoLevel = 4;
                        changed = true;
                    }
                }
                else
                {
                    // 2D UI, Catch Cards, VFX Sprites
                    if (importer.textureType != TextureImporterType.Sprite)
                    {
                        importer.textureType = TextureImporterType.Sprite;
                        changed = true;
                    }
                    if (importer.spriteImportMode != SpriteImportMode.Single)
                    {
                        importer.spriteImportMode = SpriteImportMode.Single;
                        changed = true;
                    }
                    if (!Mathf.Approximately(importer.spritePixelsPerUnit, 100f))
                    {
                        importer.spritePixelsPerUnit = 100f;
                        changed = true;
                    }
                    if (!importer.alphaIsTransparency)
                    {
                        importer.alphaIsTransparency = true;
                        changed = true;
                    }
                }

                if (changed) importer.SaveAndReimport();
            }
        }

        private static void ConfigureAllModels()
        {
            string[] guids = AssetDatabase.FindAssets("t:Model", new[] { ModelDir });
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                ModelImporter importer = AssetImporter.GetAtPath(path) as ModelImporter;
                if (importer == null) continue;
                if (importer.bakeAxisConversion)
                {
                    importer.bakeAxisConversion = false;
                    importer.SaveAndReimport();
                }
            }
        }

        private static void ConfigureGlobalPostProcessing()
        {
            const string profilePath = "Assets/Settings/DefaultVolumeProfile.asset";
            VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(profilePath);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, profilePath);
            }

            if (!profile.TryGet(out Bloom bloom)) bloom = profile.Add<Bloom>(true);
            bloom.active = true;
            bloom.threshold.overrideState = true;
            bloom.threshold.value = 1.05f;
            bloom.intensity.overrideState = true;
            bloom.intensity.value = 0.38f;
            bloom.scatter.overrideState = true;
            bloom.scatter.value = 0.62f;

            if (!profile.TryGet(out Tonemapping tone)) tone = profile.Add<Tonemapping>(true);
            tone.active = true;
            tone.mode.overrideState = true;
            tone.mode.value = TonemappingMode.ACES;

            if (!profile.TryGet(out ColorAdjustments colorAdj)) colorAdj = profile.Add<ColorAdjustments>(true);
            colorAdj.active = true;
            colorAdj.postExposure.overrideState = true;
            colorAdj.postExposure.value = 0.12f;
            colorAdj.contrast.overrideState = true;
            colorAdj.contrast.value = 6f;
            colorAdj.saturation.overrideState = true;
            colorAdj.saturation.value = 14f;

            if (!profile.TryGet(out Vignette vig)) vig = profile.Add<Vignette>(true);
            vig.active = true;
            vig.color.overrideState = true;
            vig.color.value = new Color(0.14f, 0.12f, 0.28f, 1f);
            vig.intensity.overrideState = true;
            vig.intensity.value = 0.18f;
            vig.smoothness.overrideState = true;
            vig.smoothness.value = 0.45f;

            EditorUtility.SetDirty(profile);
        }

        private static Dictionary<string, Material> CreateStylizedMaterialPalette()
        {
            Texture2D texGrass = LoadTex("tex_grass_meadow_albedo.png");
            Texture2D normGrass = LoadTex("tex_grass_meadow_normal.png");
            Texture2D texPlank = LoadTex("tex_wood_planks_albedo.png");
            Texture2D normPlank = LoadTex("tex_wood_planks_normal.png");
            Texture2D texBark = LoadTex("tex_wood_bark_albedo.png");
            Texture2D normBark = LoadTex("tex_wood_bark_normal.png");
            Texture2D texCobble = LoadTex("tex_cobblestone_albedo.png");
            Texture2D normCobble = LoadTex("tex_cobblestone_normal.png");
            Texture2D texSoil = LoadTex("tex_cliff_soil_albedo.png");
            Texture2D normSoil = LoadTex("tex_cliff_soil_normal.png");
            Texture2D texKnit = LoadTex("tex_knit_wool_albedo.png");
            Texture2D normKnit = LoadTex("tex_knit_wool_normal.png");
            Texture2D texStucco = LoadTex("tex_stucco_plaster_albedo.png");
            Texture2D normStucco = LoadTex("tex_stucco_plaster_normal.png");
            Texture2D texFoliage = LoadTex("tex_foliage_leaves_albedo.png");
            Texture2D normFoliage = LoadTex("tex_foliage_leaves_normal.png");
            Texture2D texLeather = LoadTex("tex_leather_albedo.png");
            Texture2D normLeather = LoadTex("tex_leather_normal.png");

            var map = new Dictionary<string, Material>
            {
                ["Mat_MeadowMoss"]   = CreateCozyMaterial("Mat_MeadowMoss",   MeadowMoss,   texGrass,   normGrass,   0.85f, 0.15f, RimWarmGold, 0.35f, outlineWidth: 0f),
                ["Mat_GrassWind"]    = CreateCozyMaterial("Mat_GrassWind",    PineMoss,     texGrass,   normGrass,   0.60f, 0.15f, RimWarmGold, 0.40f, null, 0.08f, 2.1f, 0.9f),
                ["Mat_DeepLeaf"]     = CreateCozyMaterial("Mat_DeepLeaf",     DeepLeaf,     texFoliage, normFoliage, 0.90f, 0.18f, RimLavender, 0.36f, null, 0.05f, 1.5f, 1.35f),
                ["Mat_PineMoss"]     = CreateCozyMaterial("Mat_PineMoss",     PineMoss,     texFoliage, normFoliage, 0.85f, 0.18f, RimWarmGold, 0.42f, null, 0.05f, 1.5f, 1.35f),
                ["Mat_CliffSoil"]    = CreateCozyMaterial("Mat_CliffSoil",    CliffSoil,    texSoil,    normSoil,    1.00f, 0.12f, RimLavender, 0.22f, outlineWidth: 0f),
                ["Mat_Cobblestone"]  = CreateCozyMaterial("Mat_Cobblestone",  CobbleStone,  texCobble,  normCobble,  1.05f, 0.24f, RimWarmGold, 0.28f, outlineWidth: 1.0f),
                ["Mat_Boulder"]      = CreateCozyMaterial("Mat_Boulder",      BoulderTint,  texStucco,  normSoil,    0.85f, 0.22f, RimLavender, 0.32f, outlineWidth: 1.1f),
                ["Mat_PierPlank"]    = CreateCozyMaterial("Mat_PierPlank",    PlankWood,    texPlank,   normPlank,   1.00f, 0.22f, RimWarmGold, 0.34f, outlineWidth: 1.1f),
                ["Mat_CocoaWood"]    = CreateCozyMaterial("Mat_CocoaWood",    CocoaWood,    texBark,    normBark,    0.85f, 0.18f, RimWarmGold, 0.30f, outlineWidth: 1.35f),
                ["Mat_DarkTimber"]   = CreateCozyMaterial("Mat_DarkTimber",   DarkTimber,   texBark,    normBark,    0.75f, 0.16f, RimWarmGold, 0.24f, outlineWidth: 1.35f),
                ["Mat_Rope"]         = CreateCozyMaterial("Mat_Rope",         RopeTan,      texKnit,    normKnit,    0.85f, 0.10f, RimWarmGold, 0.30f, outlineWidth: 1.25f),
                ["Mat_Brass"]        = CreateCozyMaterial("Mat_Brass",        BrassGold,    texStucco,  normStucco,  0.30f, 0.72f, RimWarmGold, 0.50f, outlineWidth: 1.35f),
                ["Mat_StuccoCream"]  = CreateCozyMaterial("Mat_StuccoCream",  KnitCream,    texStucco,  normStucco,  0.60f, 0.16f, RimWarmGold, 0.30f, outlineWidth: 1.35f),
                ["Mat_Terracotta"]   = CreateCozyMaterial("Mat_Terracotta",   Terracotta,   texStucco,  normStucco,  0.70f, 0.22f, RimWarmGold, 0.34f, outlineWidth: 1.35f),
                ["Mat_DomeCopper"]   = CreateCozyMaterial("Mat_DomeCopper",   DomeCopper,   texStucco,  normStucco,  0.50f, 0.42f, RimWarmGold, 0.40f, outlineWidth: 1.35f),
                ["Mat_BlossomPink"]  = CreateCozyMaterial("Mat_BlossomPink",  BlossomPink,  texFoliage, normFoliage, 0.80f, 0.20f, RimWarmGold, 0.44f, BlossomPink * 0.06f, 0.06f, 1.7f, 1.35f),
                ["Mat_BlossomLight"] = CreateCozyMaterial("Mat_BlossomLight", BlossomLight, texFoliage, normFoliage, 0.70f, 0.22f, RimWarmGold, 0.48f, BlossomLight * 0.10f, 0.06f, 1.7f, 1.35f),
                ["Mat_LanternGlow"]  = CreateCozyMaterial("Mat_LanternGlow",  WarmAmber,    null,       null,        0.0f,  0.35f, RimWarmGold, 0.40f, WarmAmber * 2.2f, outlineWidth: 0f),
                ["Mat_WindowGlow"]   = CreateCozyMaterial("Mat_WindowGlow",   WarmAmber,    null,       null,        0.0f,  0.30f, RimWarmGold, 0.35f, WarmAmber * 1.85f, outlineWidth: 0f),
                ["Mat_StarLedgeRing"]= CreateCozyMaterial("Mat_StarLedgeRing",StarbitGold,  null,       null,        0.0f,  0.35f, RimWarmGold, 0.50f, StarbitGold * 1.9f, outlineWidth: 0f),
                ["Mat_CloudLavender"]= CreateCozyMaterial("Mat_CloudLavender",CloudLavender,texStucco,  null,        0.2f,  0.08f, RimLavender, 0.55f, CloudLavender * 0.28f, outlineWidth: 0f),
                ["Mat_CloudPeach"]   = CreateCozyMaterial("Mat_CloudPeach",   CloudPeach,   texStucco,  null,        0.2f,  0.08f, RimWarmGold, 0.55f, CloudPeach * 0.32f, outlineWidth: 0f),

                // Chibi Star-Angler tactile knit, smooth skin & supple leather materials
                ["Mat_ChibiSkin"]    = CreateCozyMaterial("Mat_ChibiSkin",    SkinPeach,    null,       null,        0.0f,  0.16f, RimWarmGold, 0.28f, outlineWidth: 2.2f),
                ["Mat_ChibiHair"]    = CreateCozyMaterial("Mat_ChibiHair",    new Color(0.34f, 0.20f, 0.14f, 1f), null, null, 0.0f, 0.28f, RimWarmGold, 0.32f, outlineWidth: 2.2f),
                ["Mat_ChibiCheek"]   = CreateCozyMaterial("Mat_ChibiCheek",   RosyCheek,    null,       null,        0.0f,  0.15f, RimWarmGold, 0.20f, outlineWidth: 0f),
                ["Mat_ChibiSclera"]  = CreateCozyMaterial("Mat_ChibiSclera",  new Color(0.98f, 0.96f, 0.94f, 1f), null, null, 0.0f, 0.20f, Color.white, 0.10f, outlineWidth: 0f),
                ["Mat_ChibiEye"]     = CreateCozyMaterial("Mat_ChibiEye",     Color.white,  LoadTex("tex_chibi_eye_albedo.png"), null, 0.0f, 0.65f, Color.white, 0.15f, outlineWidth: 0f),
                ["Mat_ChibiMouth"]   = CreateCozyMaterial("Mat_ChibiMouth",   new Color(0.85f, 0.41f, 0.39f, 1f), null, null, 0.0f, 0.18f, RimWarmGold, 0.15f, outlineWidth: 0f),
                ["Mat_ScarfPlaid"]   = CreateCozyMaterial("Mat_ScarfPlaid",   Color.white,  LoadTex("tex_scarf_plaid_albedo.png"), LoadTex("tex_scarf_plaid_normal.png"), 0.70f, 0.14f, RimWarmGold, 0.32f, outlineWidth: 2.2f),
                ["Mat_KnitCream"]    = CreateCozyMaterial("Mat_KnitCream",    KnitCream,    texKnit,    normKnit,    0.85f, 0.12f, RimWarmGold, 0.32f, outlineWidth: 2.2f),
                ["Mat_ChibiCoat"]    = CreateCozyMaterial("Mat_ChibiCoat",    CoatCaramel,  texKnit,    normKnit,    0.65f, 0.15f, RimWarmGold, 0.36f, outlineWidth: 2.2f),
                ["Mat_ChibiDenim"]   = CreateCozyMaterial("Mat_ChibiDenim",   DenimBlue,    texKnit,    normKnit,    0.50f, 0.16f, RimLavender, 0.32f, outlineWidth: 2.2f),
                ["Mat_LeatherBoot"]  = CreateCozyMaterial("Mat_LeatherBoot",  LeatherBoot,  texLeather, normLeather, 0.65f, 0.28f, RimWarmGold, 0.34f, outlineWidth: 2.2f),
                ["Mat_LeatherSatchel"]=CreateCozyMaterial("Mat_LeatherSatchel",LeatherSatchel,texLeather,normLeather,0.65f, 0.26f, RimWarmGold, 0.34f, outlineWidth: 2.2f),
                ["Mat_EyeShine"]     = CreateCozyMaterial("Mat_EyeShine",     Color.white,  null,       null,        0.0f,  0.80f, Color.white, 0.25f, Color.white * 0.55f, outlineWidth: 0f),
            };
            return map;
        }

        private static void BuildWorldBeta3DScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // 1. Skybox & Dreamy Muse-Dash Twilight Lighting
            Material skyMat = CreateShaderMaterial("Mat_StarlightTwilightSky", "StarFishing/StarlightTwilightSky");
            RenderSettings.skybox = skyMat;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.58f, 0.44f, 0.90f, 1f);
            RenderSettings.ambientEquatorColor = new Color(0.96f, 0.58f, 0.80f, 1f);
            RenderSettings.ambientGroundColor = new Color(0.28f, 0.24f, 0.44f, 1f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.60f, 0.40f, 0.78f, 1f);
            RenderSettings.fogStartDistance = 58f;
            RenderSettings.fogEndDistance = 175f;

            GameObject sunGo = new GameObject("TwilightMoonLight");
            sunGo.transform.rotation = Quaternion.Euler(44f, -38f, 0f);
            Light sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1.00f, 0.92f, 0.98f, 1f);
            sun.intensity = 1.28f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.48f;
            sun.shadowBias = 0.04f;
            sun.shadowNormalBias = 0.35f;

            // Global Post-Processing Volume (Bloom + ACES + Saturation + Vignette)
            GameObject volGo = new GameObject("Global Volume");
            Volume vol = volGo.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.sharedProfile = AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/Settings/DefaultVolumeProfile.asset");

            // 2. Stylized PBR Material Palette
            var mats = CreateStylizedMaterialPalette();

            // 3. Upgraded Subdivided 3D Starry Water with Normal Map & Depth Shoreline Foam
            Material matWater = CreateShaderMaterial("Mat_StarryWater3D", "StarFishing/StarryWater3D");
            matWater.SetTexture("_BumpMap", LoadTex("tex_water_normal.png"));
            EditorUtility.SetDirty(matWater);

            GameObject waterGo = InstantiateModel("Env_WaterPlane.fbx", "StarryWater3D", null, new Vector3(-8f, 0f, 0f), Vector3.zero, new Vector3(2.8f, 1f, 2.8f));
            if (waterGo != null)
            {
                foreach (var r in waterGo.GetComponentsInChildren<Renderer>())
                {
                    r.sharedMaterial = matWater;
                    r.shadowCastingMode = ShadowCastingMode.Off;
                    r.receiveShadows = false;
                }
            }
            else
            {
                CreatePrimitive("StarryWater3D", PrimitiveType.Plane, null, new Vector3(12f, 0f, 0f), Vector3.zero, new Vector3(14f, 1f, 14f), matWater, false);
            }

            // 4. Sculpted Walkable Starlight Pier Island, Wooden Pier & Cozy Landmarks
            GameObject worldRoot = new GameObject("StarlightPier_3DWorld");
            AmbientWorldAnimator ambientAnim = worldRoot.AddComponent<AmbientWorldAnimator>();

            var envRefs = BuildSculptedDioramaWorld(worldRoot.transform, mats);

            // Wire AmbientWorldAnimator
            WireSerialized(ambientAnim, so =>
            {
                so.FindProperty("lighthouseBeamPivot").objectReferenceValue = envRefs.lighthouseBeamPivot;
                so.FindProperty("pierLanternLight").objectReferenceValue = envRefs.pierLanternLight;
                so.FindProperty("lighthouseLight").objectReferenceValue = envRefs.lighthouseLight;

                SerializedProperty cloudsProp = so.FindProperty("driftingClouds");
                cloudsProp.arraySize = envRefs.clouds.Count;
                for (int i = 0; i < envRefs.clouds.Count; i++)
                    cloudsProp.GetArrayElementAtIndex(i).objectReferenceValue = envRefs.clouds[i];

                SerializedProperty fishProp = so.FindProperty("swimmingStarFish");
                fishProp.arraySize = envRefs.starFish.Count;
                for (int i = 0; i < envRefs.starFish.Count; i++)
                    fishProp.GetArrayElementAtIndex(i).objectReferenceValue = envRefs.starFish[i];
            });

            // 6. Sculpted 3D Chibi Star-Angler Character + Curved Lantern Rod
            var playerRig = BuildStarAngler3D(mats);

            // 7. Fishing System (3D LineRenderer + 3D Bobber + Audio + StateMachine)
            GameObject fishingRoot = new GameObject("FishingSystem");
            LineRenderer lr = fishingRoot.AddComponent<LineRenderer>();
            lr.startWidth = 0.055f;
            lr.endWidth = 0.032f;
            lr.useWorldSpace = true;
            lr.material = new Material(Shader.Find("Sprites/Default"));
            lr.startColor = new Color(1.00f, 0.95f, 0.72f, 0.96f);
            lr.endColor = new Color(0.99f, 0.91f, 0.71f, 0.88f);

            GameObject bobberGo = CreatePrimitive("StarBobber3D", PrimitiveType.Sphere, fishingRoot.transform, Vector3.zero, Vector3.zero, Vector3.one * 0.36f, mats["Mat_StarLedgeRing"], false);
            GameObject bobberLightGo = new GameObject("BobberLight");
            bobberLightGo.transform.SetParent(bobberGo.transform, false);
            bobberLightGo.transform.localPosition = new Vector3(0f, 0.4f, 0f);
            Light bobberLight = bobberLightGo.AddComponent<Light>();
            bobberLight.type = LightType.Point;
            bobberLight.color = StarbitGold;
            bobberLight.intensity = 3.2f;
            bobberLight.range = 6.0f;

            FishingLineRenderer lineComp = fishingRoot.AddComponent<FishingLineRenderer>();
            WireSerialized(lineComp, so =>
            {
                so.FindProperty("lineRenderer").objectReferenceValue = lr;
                so.FindProperty("rodTipTransform").objectReferenceValue = playerRig.rodTip;
                so.FindProperty("bobberTransform").objectReferenceValue = bobberGo.transform;
                so.FindProperty("rippleSprite").objectReferenceValue = LoadSprite("Assets/_Project/Art/VFX/vfx_ripple_ring.png");
            });

            SimpleFishingAudio audioComp = fishingRoot.AddComponent<SimpleFishingAudio>();
            AudioSource sfxSrc = fishingRoot.AddComponent<AudioSource>();
            sfxSrc.playOnAwake = false;
            WireSerialized(audioComp, so =>
            {
                so.FindProperty("sfxSource").objectReferenceValue = sfxSrc;
                so.FindProperty("chargeClip").objectReferenceValue = LoadAudio("Assets/_Project/Audio/SFX/sfx_fishing_charge.wav");
                so.FindProperty("castWhooshClip").objectReferenceValue = LoadAudio("Assets/_Project/Audio/SFX/sfx_fishing_cast_whoosh.wav");
                so.FindProperty("plopClip").objectReferenceValue = LoadAudio("Assets/_Project/Audio/SFX/sfx_fishing_plop.wav");
                so.FindProperty("biteChimeClip").objectReferenceValue = LoadAudio("Assets/_Project/Audio/SFX/sfx_fishing_bite_chime.wav");
                so.FindProperty("reelTickClip").objectReferenceValue = LoadAudio("Assets/_Project/Audio/SFX/sfx_fishing_reel_tick.wav");
                so.FindProperty("escapeClip").objectReferenceValue = LoadAudio("Assets/_Project/Audio/SFX/sfx_fishing_escape.wav");
                so.FindProperty("catchCommonClip").objectReferenceValue = LoadAudio("Assets/_Project/Audio/SFX/sfx_catch_common.wav");
                so.FindProperty("catchRareClip").objectReferenceValue = LoadAudio("Assets/_Project/Audio/SFX/sfx_catch_rare.wav");
                so.FindProperty("catchMythicClip").objectReferenceValue = LoadAudio("Assets/_Project/Audio/SFX/sfx_catch_mythic.wav");
            });

            FishingStateMachine fsm = fishingRoot.AddComponent<FishingStateMachine>();
            WireSerialized(fsm, so =>
            {
                so.FindProperty("lineRenderer").objectReferenceValue = lineComp;
                so.FindProperty("anglerAnimator").objectReferenceValue = playerRig.animator;
                so.FindProperty("fishingAudio").objectReferenceValue = audioComp;

                SerializedProperty poolProp = so.FindProperty("catchPool");
                poolProp.arraySize = 4;
                SetCatchElement(poolProp.GetArrayElementAtIndex(0), "twinkle_minnow", "Twinkle Minnow", StarRarity.Common, FishAIPattern.LazyDrifter, 0.25f, 1.15f, 25, 52f, 0.85f, "Assets/_Project/Art/Catches/catch_twinkle_minnow.png");
                SetCatchElement(poolProp.GetArrayElementAtIndex(1), "ribbon_koi", "Ribbon Koi", StarRarity.Uncommon, FishAIPattern.ZigZagDart, 0.90f, 2.60f, 65, 28f, 1.00f, "Assets/_Project/Art/Catches/catch_ribbon_koi.png");
                SetCatchElement(poolProp.GetArrayElementAtIndex(2), "crescent_owl", "Crescent Owl", StarRarity.Rare, FishAIPattern.GravityPulse, 1.60f, 4.20f, 165, 14f, 1.12f, "Assets/_Project/Art/Catches/catch_crescent_owl.png");
                SetCatchElement(poolProp.GetArrayElementAtIndex(3), "sunken_crown_ray", "Sunken Crown Ray", StarRarity.Mythic, FishAIPattern.ShootingStarDash, 4.50f, 11.50f, 450, 6f, 1.25f, "Assets/_Project/Art/Catches/catch_sunken_crown_ray.png");
            });

            WireSerialized(playerRig.controller, so =>
            {
                so.FindProperty("fishingStateMachine").objectReferenceValue = fsm;
                so.FindProperty("anglerAnimator").objectReferenceValue = playerRig.animator;
            });

            // 8. Classic Animal Crossing 3/4 Follow Camera
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.position = playerRig.root.transform.position + new Vector3(-1.8f, 8.8f, -11.2f);
            camGo.transform.LookAt(playerRig.root.transform.position + new Vector3(0.2f, 1.0f, 0.8f));
            Camera cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = 42f;
            cam.nearClipPlane = 0.2f;
            cam.farClipPlane = 260f;
            camGo.AddComponent<AudioListener>();
            UniversalAdditionalCameraData urpCam = camGo.AddComponent<UniversalAdditionalCameraData>();
            urpCam.renderPostProcessing = true;
            urpCam.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;

            CozyFollowCamera3D followCam = camGo.AddComponent<CozyFollowCamera3D>();
            WireSerialized(followCam, so =>
            {
                so.FindProperty("target").objectReferenceValue = playerRig.root.transform;
                so.FindProperty("fishingStateMachine").objectReferenceValue = fsm;
                so.FindProperty("interactionController").objectReferenceValue = playerRig.interactionController;
            });

            WireSerialized(playerRig.controller, so =>
            {
                so.FindProperty("followCamera").objectReferenceValue = followCam;
            });

            // 9. EventSystem + Cloudy Animal Crossing HUD Canvas
            GameObject esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<InputSystemUIInputModule>();
            BuildM1Canvas(fsm, playerRig.interactionController, cam);

            EditorSceneManager.SaveScene(scene, "Assets/_Project/Scenes/World_Beta.unity");
        }

        private class DioramaRefs
        {
            public Transform lighthouseBeamPivot;
            public Light pierLanternLight;
            public Light lighthouseLight;
            public List<Transform> clouds = new List<Transform>();
            public List<Transform> starFish = new List<Transform>();
        }

        private static float SmoothStep(float edge0, float edge1, float x)
        {
            float t = Mathf.Abs(edge1 - edge0) > 1e-6f ? Mathf.Clamp01((x - edge0) / (edge1 - edge0)) : 0f;
            return t * t * (3f - 2f * t);
        }

        private static float HillWithRamp(float ux, float uz, float cx, float cz, float rFlat, float rOuter, float height,
            float rx0, float rz0, float rx1, float rz1, float rampHalfW)
        {
            float d = Mathf.Sqrt((ux - cx) * (ux - cx) + (uz - cz) * (uz - cz));
            float hillT = 1f - SmoothStep(rFlat, rOuter, d);
            float vx = rx1 - rx0, vz = rz1 - rz0;
            float wx = ux - rx0, wz = uz - rz0;
            float len2 = vx * vx + vz * vz;
            float segT = len2 > 1e-6f ? Mathf.Clamp01((wx * vx + wz * vz) / len2) : 0f;
            float px = rx0 + segT * vx, pz = rz0 + segT * vz;
            float dSeg = Mathf.Sqrt((ux - px) * (ux - px) + (uz - pz) * (uz - pz));
            float rampMask = 1f - SmoothStep(rampHalfW * 0.55f, rampHalfW, dSeg);
            float rampH = SmoothStep(0f, 1f, segT) * height;
            return Mathf.Max(hillT * height, rampMask * rampH);
        }

        private static float GetTerrainHeightUnity(float ux, float uz)
        {
            float h = 0.58f;
            float h1 = HillWithRamp(ux, uz, -22.5f, 9.5f, 5.2f, 7.8f, 1.47f, -17.8f, 4.8f, -19.8f, 6.8f, 1.9f);
            float h2 = HillWithRamp(ux, uz, -9.5f, 11.8f, 4.2f, 6.6f, 1.27f, -9.5f, 5.8f, -9.5f, 8.4f, 1.8f);
            float h3 = HillWithRamp(ux, uz, -26.5f, -3.2f, 4.8f, 7.4f, 0.87f, -19.8f, -3.2f, -22.4f, -3.2f, 1.9f);
            h += Mathf.Max(h1, Mathf.Max(h2, h3));

            float pdx = (ux - (-14.2f)) / 4.9f;
            float pdz = (uz - (-8.2f)) / 3.9f;
            float pd = Mathf.Sqrt(pdx * pdx + pdz * pdz);
            if (pd < 1.08f)
            {
                h -= (1f - SmoothStep(0.80f, 1.08f, pd)) * 1.23f;
            }
            return h;
        }

        private static Vector2 GetIslandRadiusUnity(float theta)
        {
            float wobble =
                1.0f
                + 0.045f * Mathf.Cos(2.0f * theta - 0.35f)
                + 0.035f * Mathf.Sin(3.0f * theta + 0.4f)
                + 0.020f * Mathf.Cos(5.0f * theta - 0.6f);
            float dNw = Mathf.DeltaAngle(theta * Mathf.Rad2Deg, 2.30f * Mathf.Rad2Deg) * Mathf.Deg2Rad;
            float nwBump = 1.0f + 0.10f * Mathf.Exp(-(dNw * dNw) / 0.42f);
            float dEast = Mathf.DeltaAngle(theta * Mathf.Rad2Deg, 0f) * Mathf.Deg2Rad;
            float eastFactor = 1.0f - 0.195f * Mathf.Exp(-(dEast * dEast) / 0.28f);
            return new Vector2(20.5f * wobble * nwBump * eastFactor, 18.8f * wobble * nwBump);
        }

        private static DioramaRefs BuildSculptedDioramaWorld(Transform parent, Dictionary<string, Material> mats)
        {
            var refs = new DioramaRefs();

            // 1. Sculpted Organic Island Diorama + Exact MeshCollider for Walkable Terrain & Shoreline Solver
            GameObject island = InstantiateModel("Env_StarlightIsland.fbx", "StarlightIsland_Mesh", parent, Vector3.zero, Vector3.zero, Vector3.one);
            ApplyMaterialMap(island, mats);
            if (island != null)
            {
                foreach (MeshFilter mf in island.GetComponentsInChildren<MeshFilter>(true))
                {
                    if (mf.sharedMesh != null && mf.GetComponent<Collider>() == null)
                    {
                        MeshCollider mc = mf.gameObject.AddComponent<MeshCollider>();
                        mc.sharedMesh = mf.sharedMesh;
                    }
                }
            }

            // 2. Sculpted Wooden Pier + Clean Walkable Deck Collider
            GameObject pier = InstantiateModel("Env_WoodenPier.fbx", "WoodenPier_Mesh", parent, Vector3.zero, Vector3.zero, Vector3.one);
            ApplyMaterialMap(pier, mats);
            CreateInvisibleFloor(parent, "PierWalkCollider", new Vector3(6.2f, 0.40f, 0f), new Vector3(9.4f, 0.5f, 3.96f));

            // Warm Pier Lantern Point Light right inside the sculpted hexagonal lantern (North side of pier)
            GameObject postLightGo = new GameObject("PierLanternLight");
            postLightGo.transform.SetParent(parent, false);
            postLightGo.transform.position = new Vector3(5.8f, 3.12f, 1.16f);
            Light postLight = postLightGo.AddComponent<Light>();
            postLight.type = LightType.Point;
            postLight.color = WarmAmber;
            postLight.intensity = 6.2f;
            postLight.range = 12.0f;
            refs.pierLanternLight = postLight;

            // Organic Perimeter Guard Colliders along 0.93 * GetIslandRadiusUnity(theta) (skipping East pier opening)
            const float islandCx = -15.5f;
            const float islandCz = 0.0f;
            const int wallSegs = 40;
            for (int i = 0; i < wallSegs; i++)
            {
                float a0 = (2.0f * Mathf.PI * i) / wallSegs;
                float a1 = (2.0f * Mathf.PI * (i + 1)) / wallSegs;
                Vector2 r0 = GetIslandRadiusUnity(a0) * 0.93f;
                Vector2 r1 = GetIslandRadiusUnity(a1) * 0.93f;
                Vector3 p0 = new Vector3(islandCx + r0.x * Mathf.Cos(a0), 1.8f, islandCz + r0.y * Mathf.Sin(a0));
                Vector3 p1 = new Vector3(islandCx + r1.x * Mathf.Cos(a1), 1.8f, islandCz + r1.y * Mathf.Sin(a1));
                Vector3 mid = 0.5f * (p0 + p1);
                if (mid.x > 0.2f && Mathf.Abs(mid.z) < 2.2f) continue;

                float segLen = Vector3.Distance(p0, p1) + 0.35f;
                float yaw = Mathf.Atan2(p1.x - p0.x, p1.z - p0.z) * Mathf.Rad2Deg;
                GameObject wall = new GameObject($"Wall_Coast_{i:00}");
                wall.transform.SetParent(parent, false);
                wall.transform.position = mid;
                wall.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
                BoxCollider bc = wall.AddComponent<BoxCollider>();
                bc.size = new Vector3(0.55f, 3.6f, segLen);
            }

            // Starlight Pond Rim Guard Colliders (-14.2, -8.2)
            const int pondSegs = 16;
            for (int i = 0; i < pondSegs; i++)
            {
                float a0 = (2.0f * Mathf.PI * i) / pondSegs;
                float a1 = (2.0f * Mathf.PI * (i + 1)) / pondSegs;
                Vector3 p0 = new Vector3(-14.2f + 4.65f * Mathf.Cos(a0), 1.1f, -8.2f + 3.7f * Mathf.Sin(a0));
                Vector3 p1 = new Vector3(-14.2f + 4.65f * Mathf.Cos(a1), 1.1f, -8.2f + 3.7f * Mathf.Sin(a1));
                Vector3 mid = 0.5f * (p0 + p1);
                float segLen = Vector3.Distance(p0, p1) + 0.2f;
                float yaw = Mathf.Atan2(p1.x - p0.x, p1.z - p0.z) * Mathf.Rad2Deg;
                GameObject wall = new GameObject($"Wall_Pond_{i:00}");
                wall.transform.SetParent(parent, false);
                wall.transform.position = mid;
                wall.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
                BoxCollider bc = wall.AddComponent<BoxCollider>();
                bc.size = new Vector3(0.45f, 2.2f, segLen);
            }

            // Pier Guard Colliders
            CreateInvisibleWall(parent, "Wall_PierNorth", new Vector3(6.25f, 1.8f, 2.10f), new Vector3(9.4f, 3.0f, 0.4f));
            CreateInvisibleWall(parent, "Wall_PierSouth", new Vector3(6.25f, 1.8f, -2.10f), new Vector3(9.4f, 3.0f, 0.4f));
            CreateInvisibleWall(parent, "Wall_PierTip", new Vector3(10.95f, 1.8f, 0f), new Vector3(0.4f, 3.0f, 4.4f));

            // 3. Sculpted Starlight Lighthouse on NW Bluff (-23.2, 2.05, 10.2) + Rotating Beacon Beam
            GameObject lh = InstantiateModel("Prop_Lighthouse.fbx", "StarlightLighthouse", parent, new Vector3(-23.2f, GetTerrainHeightUnity(-23.2f, 10.2f), 10.2f), new Vector3(0f, 135f, 0f), Vector3.one);
            ApplyMaterialMap(lh, mats);
            if (lh != null)
            {
                CapsuleCollider lhCol = lh.AddComponent<CapsuleCollider>();
                lhCol.center = new Vector3(0f, 2.5f, 0f);
                lhCol.radius = 1.45f;
                lhCol.height = 5.5f;

                GameObject lhLightGo = new GameObject("LighthouseLight");
                lhLightGo.transform.SetParent(lh.transform, false);
                lhLightGo.transform.localPosition = new Vector3(0f, 5.05f, 0f);
                Light lhLight = lhLightGo.AddComponent<Light>();
                lhLight.type = LightType.Point;
                lhLight.color = WarmAmber;
                lhLight.intensity = 8.5f;
                lhLight.range = 18f;
                refs.lighthouseLight = lhLight;

                Material beamMat = CreateShaderMaterial("Mat_LighthouseBeam", "StarFishing/LighthouseBeam");
                GameObject beamPivot = new GameObject("LighthouseBeamPivot");
                beamPivot.transform.SetParent(lh.transform, false);
                beamPivot.transform.localPosition = new Vector3(0f, 5.05f, 0f);
                beamPivot.transform.localRotation = Quaternion.Euler(0f, -25f, 0f);
                GameObject beamCone = CreatePrimitive("BeamCone", PrimitiveType.Cylinder, beamPivot.transform, new Vector3(4.8f, -0.3f, 0f), new Vector3(0f, 0f, -86f), new Vector3(1.1f, 4.5f, 1.1f), beamMat, false);
                beamCone.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
                refs.lighthouseBeamPivot = beamPivot.transform;
            }

            // 4. Pip's Sculpted Cozy Observatory Dome on West Ridge (-27.2, 1.45, -3.0)
            GameObject obs = InstantiateModel("Prop_Observatory.fbx", "PipsObservatory", parent, new Vector3(-27.2f, GetTerrainHeightUnity(-27.2f, -3.0f), -3.0f), new Vector3(0f, 95f, 0f), Vector3.one);
            ApplyMaterialMap(obs, mats);
            if (obs != null)
            {
                CapsuleCollider obsCol = obs.AddComponent<CapsuleCollider>();
                obsCol.center = new Vector3(0f, 1.8f, 0f);
                obsCol.radius = 1.9f;
                obsCol.height = 4.0f;

                GameObject obsLightGo = new GameObject("ObservatoryWindowLight");
                obsLightGo.transform.SetParent(obs.transform, false);
                obsLightGo.transform.localPosition = new Vector3(0f, 1.72f, 2.30f);
                Light obsLight = obsLightGo.AddComponent<Light>();
                obsLight.type = LightType.Point;
                obsLight.color = WarmAmber;
                obsLight.intensity = 3.5f;
                obsLight.range = 8.0f;

                AddWorldInteractable(
                    obs,
                    "pips_observatory",
                    InteractableKind.BuildingNpc,
                    "F",
                    "Talk to Pip",
                    "PIP'S OBSERVATORY",
                    "STAR ATLAS & APPRAISAL",
                    "\"Hoo-hoo! Welcome to Pip's Observatory!\"\nBring your Star-Catches here to record new species in the Star Atlas and trade them for Starbits.",
                    3.2f,
                    new Vector3(0f, 2.8f, 1.4f));
                CreateFramedBuildingSign(obs.transform, "PIP'S OBSERVATORY", "STAR ATLAS & APPRAISAL", new Vector3(0f, 2.38f, 2.02f), new Vector2(380f, 96f), new Color(0.28f, 0.25f, 0.52f, 1f));
            }

            // 4b. Momo's Lantern Shop (North Plaza)
            GameObject momoShop = InstantiateModel("Prop_MomosShop.fbx", "MomosLanternShop", parent, new Vector3(-5.4f, GetTerrainHeightUnity(-5.4f, 5.6f), 5.6f), new Vector3(0f, 172f, 0f), Vector3.one);
            ApplyMaterialMap(momoShop, mats);
            if (momoShop != null)
            {
                BoxCollider bc = momoShop.AddComponent<BoxCollider>();
                bc.center = new Vector3(0f, 1.5f, 0f);
                bc.size = new Vector3(2.8f, 3.0f, 2.4f);

                GameObject shopLightGo = new GameObject("ShopEaveLight");
                shopLightGo.transform.SetParent(momoShop.transform, false);
                shopLightGo.transform.localPosition = new Vector3(0f, 1.9f, 1.45f);
                Light shopLight = shopLightGo.AddComponent<Light>();
                shopLight.type = LightType.Point;
                shopLight.color = WarmAmber;
                shopLight.intensity = 4.0f;
                shopLight.range = 8.5f;

                AddWorldInteractable(
                    momoShop,
                    "momos_lantern_shop",
                    InteractableKind.BuildingNpc,
                    "F",
                    "Talk to Momo",
                    "MOMO'S LANTERN SHOP",
                    "RODS • BAITS • LANTERNS",
                    "\"Heya, Star-Angler!\" Momo's cozy workshop crafts glowing Lantern Rods and Star-Baits for every twilight tide.",
                    3.1f,
                    new Vector3(0f, 2.6f, 1.3f));
                CreateFramedBuildingSign(momoShop.transform, "MOMO'S LANTERN SHOP", "RODS • BAITS • LANTERNS", new Vector3(0f, 2.04f, 1.22f), new Vector2(360f, 84f), Terracotta);
            }

            // 4c. Pier Quest Board
            GameObject questBoard = InstantiateModel("Prop_QuestBoard.fbx", "PierQuestBoard", parent, new Vector3(0.2f, GetTerrainHeightUnity(0.2f, 2.6f), 2.6f), new Vector3(0f, 205f, 0f), Vector3.one);
            ApplyMaterialMap(questBoard, mats);
            if (questBoard != null)
            {
                BoxCollider bc = questBoard.AddComponent<BoxCollider>();
                bc.center = new Vector3(0f, 0.95f, 0f);
                bc.size = new Vector3(1.5f, 1.9f, 0.55f);

                GameObject qbLightGo = new GameObject("QuestBoardLight");
                qbLightGo.transform.SetParent(questBoard.transform, false);
                qbLightGo.transform.localPosition = new Vector3(0.86f, 1.45f, 0.25f);
                Light qbLight = qbLightGo.AddComponent<Light>();
                qbLight.type = LightType.Point;
                qbLight.color = WarmAmber;
                qbLight.intensity = 2.4f;
                qbLight.range = 5.5f;

                AddWorldInteractable(
                    questBoard,
                    "pier_quest_board",
                    InteractableKind.QuestBoard,
                    "F",
                    "Check Requests",
                    "NIGHTLY REQUESTS",
                    "STARLIGHT PIER BOARD",
                    "• Pip: Catch 3 Star-Catches to calibrate the Observatory.\n• Momo: Reel in a glowing Ribbon Koi.\n• Sora: Watch for Cotton-Candy Twilight skies.",
                    2.4f,
                    new Vector3(0f, 2.05f, 0f));
                CreateFramedBuildingSign(questBoard.transform, "NIGHTLY REQUESTS", "", new Vector3(0f, 1.62f, 0.19f), new Vector2(260f, 56f), MintTeal);
            }

            // 4d. Star-Jar Display Case (beside Pip's Observatory on West Ridge)
            GameObject jarCase = InstantiateModel("Prop_StarJarCase.fbx", "StarJarDisplayCase", parent, new Vector3(-23.6f, GetTerrainHeightUnity(-23.6f, -5.8f), -5.8f), new Vector3(0f, 125f, 0f), Vector3.one);
            ApplyMaterialMap(jarCase, mats);
            if (jarCase != null)
            {
                BoxCollider bc = jarCase.AddComponent<BoxCollider>();
                bc.center = new Vector3(0f, 0.82f, 0f);
                bc.size = new Vector3(1.35f, 1.65f, 0.65f);

                GameObject jarLightGo = new GameObject("StarJarLight");
                jarLightGo.transform.SetParent(jarCase.transform, false);
                jarLightGo.transform.localPosition = new Vector3(0f, 1.1f, 0.45f);
                Light jarLight = jarLightGo.AddComponent<Light>();
                jarLight.type = LightType.Point;
                jarLight.color = StarbitGold;
                jarLight.intensity = 2.6f;
                jarLight.range = 5.0f;

                AddWorldInteractable(
                    jarCase,
                    "star_jar_case",
                    InteractableKind.StarJarCase,
                    "F",
                    "Display Catches",
                    "MY STAR-JARS",
                    "PIP'S SHOWCASE",
                    "Six glowing Star-Jar shelves! Place your favorite Star-Catches here to illuminate Starlight Pier.",
                    2.4f,
                    new Vector3(0f, 1.85f, 0f));
                CreateFramedBuildingSign(jarCase.transform, "MY STAR-JARS", "", new Vector3(0f, 1.56f, 0.29f), new Vector2(230f, 52f), StarbitGold);
            }

            // 4e. Town Signpost
            GameObject signpost = InstantiateModel("Prop_Signpost.fbx", "TownSignpost", parent, new Vector3(-2.2f, GetTerrainHeightUnity(-2.2f, -1.8f), -1.8f), new Vector3(0f, 18f, 0f), Vector3.one);
            ApplyMaterialMap(signpost, mats);
            if (signpost != null)
            {
                CapsuleCollider cc = signpost.AddComponent<CapsuleCollider>();
                cc.center = new Vector3(0f, 1.0f, 0f);
                cc.radius = 0.28f;
                cc.height = 2.0f;

                AddWorldInteractable(
                    signpost,
                    "town_signpost",
                    InteractableKind.Sign,
                    "F",
                    "Read Sign",
                    "STARLIGHT PIER SIGNPOST",
                    "",
                    "← COTTON-CANDY CLIFFS\n↑ PRISM LAKE\n→ PIER LEDGES",
                    2.3f,
                    new Vector3(0f, 2.25f, 0f));
            }

            // 4f. Lighthouse Brass Plaque
            GameObject plaque = InstantiateModel("Prop_BrassPlaque.fbx", "LighthouseBrassPlaque", parent, new Vector3(-19.8f, GetTerrainHeightUnity(-19.8f, 7.8f), 7.8f), new Vector3(0f, 138f, 0f), Vector3.one);
            ApplyMaterialMap(plaque, mats);
            if (plaque != null)
            {
                BoxCollider bc = plaque.AddComponent<BoxCollider>();
                bc.center = new Vector3(0f, 0.55f, 0f);
                bc.size = new Vector3(0.7f, 1.1f, 0.45f);

                AddWorldInteractable(
                    plaque,
                    "lighthouse_plaque",
                    InteractableKind.Plaque,
                    "F",
                    "Read Plaque",
                    "STARLIGHT POINT — EST. 1899",
                    "BRASS PLAQUE",
                    "\"STARLIGHT POINT — EST. 1899\"\nBuilt to guide wandering boats and drifting shooting stars safely home to the pier.",
                    2.3f,
                    new Vector3(0f, 1.45f, 0f));
            }

            // 4g. Stylized Water Bubble Spots (out in the ocean + Starlight Pond)
            Material bubbleMat = CreateShaderMaterial("Mat_WaterBubbles", "StarFishing/CozyWaterBubbles");
            CreateWaterBubbleSpot(parent, "WaterBubbles_PierTip", new Vector3(12.6f, 0.04f, 0.0f), bubbleMat);
            CreateWaterBubbleSpot(parent, "WaterBubbles_SouthPier", new Vector3(5.8f, 0.04f, -3.6f), bubbleMat);
            CreateWaterBubbleSpot(parent, "WaterBubbles_NorthPier", new Vector3(7.4f, 0.04f, 3.6f), bubbleMat);
            CreateWaterBubbleSpot(parent, "WaterBubbles_Pond", new Vector3(-14.2f, 0.04f, -8.2f), bubbleMat);
            CreateWaterBubbleSpot(parent, "WaterBubbles_SouthCove", new Vector3(-6.0f, 0.04f, -20.5f), bubbleMat);

            // 4h. Town Square Fountain & Cozy Filler Buildings
            GameObject fountain = InstantiateModel("Prop_StoneFountain.fbx", "TownSquareFountain", parent, new Vector3(-5.2f, GetTerrainHeightUnity(-5.2f, 0.2f), 0.2f), Vector3.zero, Vector3.one);
            ApplyMaterialMap(fountain, mats);
            if (fountain != null)
            {
                CapsuleCollider fc = fountain.AddComponent<CapsuleCollider>();
                fc.center = new Vector3(0f, 0.8f, 0f);
                fc.radius = 1.22f;
                fc.height = 1.8f;
            }

            var cottageSpecs = new (string name, float x, float z, float rotY)[]
            {
                ("Cottage_SWMeadow", -22.5f, -11.8f, 42f),
                ("Cottage_NWGarden", -15.8f, 3.8f, 155f),
                ("Cottage_SECove", -6.2f, -11.6f, 15f),
            };
            foreach (var cs in cottageSpecs)
            {
                GameObject cot = InstantiateModel("Prop_CozyCottage.fbx", cs.name, parent, new Vector3(cs.x, GetTerrainHeightUnity(cs.x, cs.z), cs.z), new Vector3(0f, cs.rotY, 0f), Vector3.one);
                ApplyMaterialMap(cot, mats);
                if (cot != null)
                {
                    BoxCollider bc = cot.AddComponent<BoxCollider>();
                    bc.center = new Vector3(0f, 1.5f, 0f);
                    bc.size = new Vector3(3.2f, 3.0f, 2.8f);
                    GameObject cl = new GameObject("CottageLight");
                    cl.transform.SetParent(cot.transform, false);
                    cl.transform.localPosition = new Vector3(0.5f, 1.4f, 1.6f);
                    Light l = cl.AddComponent<Light>();
                    l.type = LightType.Point;
                    l.color = WarmAmber;
                    l.intensity = 2.6f;
                    l.range = 6.5f;
                }
            }

            GameObject boathouse = InstantiateModel("Prop_BoathouseShed.fbx", "BoathouseShed", parent, new Vector3(-1.8f, GetTerrainHeightUnity(-1.8f, -6.2f), -6.2f), new Vector3(0f, 65f, 0f), Vector3.one);
            ApplyMaterialMap(boathouse, mats);
            if (boathouse != null)
            {
                BoxCollider bc = boathouse.AddComponent<BoxCollider>();
                bc.center = new Vector3(0f, 1.3f, 0f);
                bc.size = new Vector3(3.0f, 2.6f, 2.4f);
            }

            GameObject gazebo = InstantiateModel("Prop_Gazebo.fbx", "HilltopGazebo", parent, new Vector3(-9.5f, GetTerrainHeightUnity(-9.5f, 12.2f), 12.2f), new Vector3(0f, 180f, 0f), Vector3.one);
            ApplyMaterialMap(gazebo, mats);
            if (gazebo != null)
            {
                GameObject gl = new GameObject("GazeboLight");
                gl.transform.SetParent(gazebo.transform, false);
                gl.transform.localPosition = new Vector3(0f, 2.0f, 0f);
                Light l = gl.AddComponent<Light>();
                l.type = LightType.Point;
                l.color = WarmAmber;
                l.intensity = 3.6f;
                l.range = 8.0f;
            }

            // 4i. Village Lantern Posts, Flowering Bushes, Boulder Clusters, Fences & Lily Pads
            var lanternCoords = new (float x, float z, float rotY)[]
            {
                (-1.2f, 1.8f, 0f), (-8.5f, 1.5f, 45f), (-13.5f, 4.2f, 20f),
                (-18.2f, 5.2f, -35f), (-9.5f, 7.0f, 90f), (-19.5f, -2.5f, 0f),
                (-8.8f, -5.8f, -45f), (-17.5f, -11.5f, 30f), (-4.5f, -9.2f, 15f),
            };
            for (int i = 0; i < lanternCoords.Length; i++)
            {
                var lc = lanternCoords[i];
                GameObject lp = InstantiateModel("Prop_LanternPost.fbx", $"LanternPost_{i}", parent, new Vector3(lc.x, GetTerrainHeightUnity(lc.x, lc.z), lc.z), new Vector3(0f, lc.rotY, 0f), Vector3.one);
                ApplyMaterialMap(lp, mats);
                if (lp != null)
                {
                    CapsuleCollider cc = lp.AddComponent<CapsuleCollider>();
                    cc.center = new Vector3(0f, 1.1f, 0f);
                    cc.radius = 0.22f;
                    cc.height = 2.2f;
                    GameObject lgo = new GameObject("PostLight");
                    lgo.transform.SetParent(lp.transform, false);
                    lgo.transform.localPosition = new Vector3(0.4f, 1.97f, 0f);
                    Light l = lgo.AddComponent<Light>();
                    l.type = LightType.Point;
                    l.color = WarmAmber;
                    l.intensity = 2.8f;
                    l.range = 7.0f;
                }
            }

            Vector2[] bushCoords =
            {
                new Vector2(-7.8f, 5.8f), new Vector2(-3.2f, 5.8f), new Vector2(-13.2f, 3.8f),
                new Vector2(-17.8f, 3.4f), new Vector2(-20.4f, -11.2f), new Vector2(-24.4f, -10.8f),
                new Vector2(-4.2f, -11.2f), new Vector2(-8.2f, -11.8f), new Vector2(-11.2f, -4.8f),
                new Vector2(-17.6f, -6.2f), new Vector2(-12.2f, 11.4f), new Vector2(-6.8f, 11.8f),
                new Vector2(-24.8f, -0.8f), new Vector2(-24.5f, -5.8f),
            };
            for (int i = 0; i < bushCoords.Length; i++)
            {
                var bc = bushCoords[i];
                GameObject b = InstantiateModel("Prop_FloweringBush.fbx", $"FloweringBush_{i}", parent, new Vector3(bc.x, GetTerrainHeightUnity(bc.x, bc.y), bc.y), new Vector3(0f, i * 42f, 0f), Vector3.one * (0.9f + (i % 3) * 0.12f));
                ApplyMaterialMap(b, mats);
            }

            Vector2[] boulderCoords =
            {
                new Vector2(-19.2f, 12.2f), new Vector2(-25.8f, 7.6f), new Vector2(-7.2f, 13.8f),
                new Vector2(-28.8f, -5.8f), new Vector2(-20.2f, -7.8f), new Vector2(-10.5f, -9.8f),
                new Vector2(-15.5f, -13.2f), new Vector2(-2.8f, -9.8f), new Vector2(-12.5f, 1.5f),
                new Vector2(-24.5f, 2.2f),
            };
            for (int i = 0; i < boulderCoords.Length; i++)
            {
                var rc = boulderCoords[i];
                GameObject r = InstantiateModel("Prop_BoulderCluster.fbx", $"BoulderCluster_{i}", parent, new Vector3(rc.x, GetTerrainHeightUnity(rc.x, rc.y), rc.y), new Vector3(0f, i * 55f, 0f), Vector3.one * (0.85f + (i % 3) * 0.15f));
                ApplyMaterialMap(r, mats);
                if (r != null) r.AddComponent<SphereCollider>().radius = 0.75f;
            }

            var fenceCoords = new (float x, float z, float rotY)[]
            {
                (-20.6f, -13.6f, 42f), (-24.4f, -10.2f, 42f), (-13.8f, 5.4f, 155f),
                (-17.8f, 5.6f, 155f), (-4.2f, -13.2f, 15f), (-8.2f, -13.2f, 15f),
            };
            for (int i = 0; i < fenceCoords.Length; i++)
            {
                var fc = fenceCoords[i];
                GameObject f = InstantiateModel("Prop_WoodFence.fbx", $"WoodFence_{i}", parent, new Vector3(fc.x, GetTerrainHeightUnity(fc.x, fc.z), fc.z), new Vector3(0f, fc.rotY, 0f), Vector3.one);
                ApplyMaterialMap(f, mats);
            }

            Vector2[] lilyCoords = { new Vector2(-15.6f, -7.4f), new Vector2(-12.8f, -8.8f), new Vector2(-14.4f, -9.6f) };
            for (int i = 0; i < lilyCoords.Length; i++)
            {
                GameObject lp = InstantiateModel("Prop_LilyPadCluster.fbx", $"LilyPadCluster_{i}", parent, new Vector3(lilyCoords[i].x, 0.03f, lilyCoords[i].y), new Vector3(0f, i * 75f, 0f), Vector3.one);
                ApplyMaterialMap(lp, mats);
            }

            // 5. Lush Pink Star-Blossom Trees (14 across the island groves)
            var blossomSpecs = new (string name, float x, float z, float rotY, float scale)[]
            {
                ("StarBlossom_01", -1.2f, 6.2f, 25f, 1.08f),
                ("StarBlossom_02", -5.8f, 10.6f, 85f, 1.02f),
                ("StarBlossom_03", -13.2f, 13.8f, -40f, 1.05f),
                ("StarBlossom_04", -9.5f, 15.6f, 140f, 0.96f),
                ("StarBlossom_05", -16.8f, 11.2f, 55f, 1.04f),
                ("StarBlossom_06", -26.5f, 13.2f, 15f, 1.08f),
                ("StarBlossom_07", -30.5f, 4.8f, 110f, 0.98f),
                ("StarBlossom_08", -28.8f, -8.8f, 200f, 1.02f),
                ("StarBlossom_09", -24.5f, -15.2f, 70f, 0.96f),
                ("StarBlossom_10", -17.5f, -15.8f, 130f, 1.05f),
                ("StarBlossom_11", -9.8f, -14.8f, 35f, 1.00f),
                ("StarBlossom_12", -2.8f, -13.2f, 170f, 0.94f),
                ("StarBlossom_13", -11.2f, -3.5f, 95f, 0.92f),
                ("StarBlossom_14", -1.8f, 10.2f, 250f, 1.02f),
            };
            foreach (var b in blossomSpecs)
            {
                GameObject t = InstantiateModel("Prop_BlossomTree.fbx", b.name, parent, new Vector3(b.x, GetTerrainHeightUnity(b.x, b.z), b.z), new Vector3(0f, b.rotY, 0f), Vector3.one * b.scale);
                ApplyMaterialMap(t, mats);
                if (t != null)
                {
                    CapsuleCollider col = t.AddComponent<CapsuleCollider>();
                    col.center = new Vector3(0f, 1.0f, 0f);
                    col.radius = 0.45f;
                    col.height = 2.0f;
                }
            }

            // 6. Plump Scalloped Pine Trees (16 across woodland groves)
            var pineMats = new Dictionary<string, Material>(mats)
            {
                ["Mat_MeadowMoss"] = mats["Mat_PineMoss"]
            };
            var pineSpecs = new (string name, float x, float z, float rotY, float scale)[]
            {
                ("PineTree_01", -27.2f, 9.8f, 15f, 1.12f),
                ("PineTree_02", -24.8f, 14.5f, 85f, 1.04f),
                ("PineTree_03", -20.2f, 14.8f, 190f, 1.08f),
                ("PineTree_04", -32.2f, -1.2f, 210f, 1.05f),
                ("PineTree_05", -31.8f, -5.8f, 45f, 0.98f),
                ("PineTree_06", -27.5f, -12.4f, 120f, 1.10f),
                ("PineTree_07", -21.2f, -16.5f, 30f, 0.96f),
                ("PineTree_08", -13.2f, -16.2f, 160f, 1.04f),
                ("PineTree_09", -6.2f, -15.8f, 240f, 0.95f),
                ("PineTree_10", -0.8f, -9.8f, 75f, 1.02f),
                ("PineTree_11", -0.6f, 6.8f, 115f, 0.96f),
                ("PineTree_12", -6.2f, 15.2f, 185f, 1.06f),
                ("PineTree_13", -12.8f, 9.2f, 50f, 0.94f),
                ("PineTree_14", -18.5f, 1.2f, 220f, 1.00f),
                ("PineTree_15", -21.8f, -0.5f, 10f, 0.95f),
                ("PineTree_16", -15.2f, -1.5f, 145f, 0.92f),
            };
            foreach (var p in pineSpecs)
            {
                GameObject t = InstantiateModel("Prop_PineTree.fbx", p.name, parent, new Vector3(p.x, GetTerrainHeightUnity(p.x, p.z), p.z), new Vector3(0f, p.rotY, 0f), Vector3.one * p.scale);
                ApplyMaterialMap(t, pineMats);
                if (t != null)
                {
                    CapsuleCollider col = t.AddComponent<CapsuleCollider>();
                    col.center = new Vector3(0f, 1.0f, 0f);
                    col.radius = 0.40f;
                    col.height = 2.0f;
                }
            }

            // 7. Cozy Props (4 Mossy Stumps, 4 Wooden Benches)
            var stumpCoords = new (float x, float z, float rotY)[]
            {
                (-1.2f, -3.6f, 35f), (-11.2f, 2.8f, 110f), (-18.5f, -9.2f, 210f), (-7.2f, 11.2f, 65f)
            };
            for (int i = 0; i < stumpCoords.Length; i++)
            {
                var sc = stumpCoords[i];
                GameObject stump = InstantiateModel("Prop_MossyStump.fbx", $"MossyStump_{i}", parent, new Vector3(sc.x, GetTerrainHeightUnity(sc.x, sc.z), sc.z), new Vector3(0f, sc.rotY, 0f), Vector3.one * 1.05f);
                ApplyMaterialMap(stump, mats);
                if (stump != null) stump.AddComponent<SphereCollider>().radius = 0.5f;
            }

            var benchCoords = new (float x, float z, float rotY)[]
            {
                (-0.4f, 4.2f, 172f), (-20.4f, 9.8f, 145f), (-10.2f, -6.2f, 35f), (-14.2f, 2.4f, 165f)
            };
            for (int i = 0; i < benchCoords.Length; i++)
            {
                var bc = benchCoords[i];
                GameObject bench = InstantiateModel("Prop_WoodBench.fbx", $"PierBench_{i}", parent, new Vector3(bc.x, GetTerrainHeightUnity(bc.x, bc.z), bc.z), new Vector3(0f, bc.rotY, 0f), Vector3.one);
                ApplyMaterialMap(bench, mats);
                if (bench != null)
                {
                    BoxCollider col = bench.AddComponent<BoxCollider>();
                    col.center = new Vector3(0f, 0.45f, 0f);
                    col.size = new Vector3(1.65f, 0.9f, 0.7f);
                }
            }

            // 8. Scattered 3D Daisy Clusters (22) & Wind-Swaying Grass Tufts (32)
            Vector2[] daisySpots =
            {
                new Vector2(-1.4f, 2.8f), new Vector2(-3.6f, 4.2f), new Vector2(-7.8f, -2.4f), new Vector2(-0.8f, -2.8f),
                new Vector2(-10.5f, 1.4f), new Vector2(-12.2f, -3.6f), new Vector2(-16.5f, 1.5f), new Vector2(-5.6f, -5.8f),
                new Vector2(-8.6f, 8.2f), new Vector2(-11.2f, 13.8f), new Vector2(-21.2f, 11.8f), new Vector2(-25.2f, 6.8f),
                new Vector2(-25.8f, -1.2f), new Vector2(-28.2f, -4.8f), new Vector2(-20.4f, -9.8f), new Vector2(-23.8f, -13.2f),
                new Vector2(-16.2f, -13.8f), new Vector2(-11.8f, -12.8f), new Vector2(-4.2f, -13.8f), new Vector2(-2.2f, -8.2f),
                new Vector2(-14.2f, 6.4f), new Vector2(-17.8f, 8.2f),
            };
            for (int i = 0; i < daisySpots.Length; i++)
            {
                var ds = daisySpots[i];
                GameObject d = InstantiateModel("Prop_DaisyCluster.fbx", $"DaisyCluster_{i}", parent, new Vector3(ds.x, GetTerrainHeightUnity(ds.x, ds.y) + 0.01f, ds.y), new Vector3(0f, i * 47f, 0f), Vector3.one * (0.95f + (i % 3) * 0.15f));
                ApplyMaterialMap(d, mats);
            }

            var tuftMats = new Dictionary<string, Material>(mats) { ["Mat_MeadowMoss"] = mats["Mat_GrassWind"] };
            Vector2[] tuftSpots =
            {
                new Vector2(-1.3f, 3.8f), new Vector2(-3.9f, 3.1f), new Vector2(-8.2f, 4.1f), new Vector2(-12.8f, 3.2f),
                new Vector2(-16.2f, -1.0f), new Vector2(-8.8f, -4.2f), new Vector2(-3.6f, -3.1f), new Vector2(-0.6f, -4.4f),
                new Vector2(-1.8f, 5.2f), new Vector2(-6.2f, 12.9f), new Vector2(-10.4f, 14.1f), new Vector2(-19.6f, 12.4f),
                new Vector2(-24.0f, 8.2f), new Vector2(-26.0f, -0.9f), new Vector2(-29.2f, -3.6f), new Vector2(-21.8f, -6.4f),
                new Vector2(-19.2f, -12.8f), new Vector2(-24.8f, -12.2f), new Vector2(-14.8f, -14.2f), new Vector2(-9.2f, -13.2f),
                new Vector2(-3.4f, -12.2f), new Vector2(-1.2f, -7.8f), new Vector2(-13.4f, 8.8f), new Vector2(-16.8f, 6.8f),
                new Vector2(-21.2f, 4.2f), new Vector2(-24.2f, 0.8f), new Vector2(-18.2f, -4.8f), new Vector2(-11.4f, -5.8f),
                new Vector2(-7.2f, -8.8f), new Vector2(-4.8f, 8.4f), new Vector2(-8.4f, 10.2f), new Vector2(-15.2f, 11.4f),
            };
            for (int i = 0; i < tuftSpots.Length; i++)
            {
                var ts = tuftSpots[i];
                GameObject g = InstantiateModel("Prop_GrassTuft.fbx", $"GrassTuft_{i}", parent, new Vector3(ts.x, GetTerrainHeightUnity(ts.x, ts.y), ts.y), new Vector3(0f, i * 63f, 0f), Vector3.one * (0.9f + (i % 3) * 0.25f));
                ApplyMaterialMap(g, tuftMats);
            }

            // 9. Pillowy Sculpted 3D Clouds Floating Around the 360 Horizon
            var cloudSpecs = new (Vector3 pos, float scale, bool peach, float rotY)[]
            {
                (new Vector3(36f, 11.2f, 14f), 1.75f, false, 15f),
                (new Vector3(44f, 8.2f, -8f), 2.15f, true, -20f),
                (new Vector3(26f, 12.6f, -28f), 1.65f, false, 40f),
                (new Vector3(12f, 14.0f, 34f), 1.85f, true, -10f),
                (new Vector3(-18f, 13.5f, 42f), 2.20f, false, 30f),
                (new Vector3(-46f, 10.8f, 24f), 1.95f, true, 5f),
                (new Vector3(-52f, 9.5f, -12f), 2.10f, false, -35f),
                (new Vector3(-38f, 12.2f, -38f), 1.80f, true, 55f),
                (new Vector3(-10f, 11.0f, -44f), 1.90f, false, 20f),
                (new Vector3(38f, 12.5f, 32f), 2.30f, false, -15f),
            };
            for (int i = 0; i < cloudSpecs.Length; i++)
            {
                var c = cloudSpecs[i];
                GameObject cl = InstantiateModel("Prop_FluffyCloud.fbx", $"Cloud_{i}", parent, c.pos, new Vector3(0f, c.rotY, 0f), Vector3.one * c.scale);
                var cMat = c.peach ? mats["Mat_CloudPeach"] : mats["Mat_CloudLavender"];
                if (cl != null)
                {
                    foreach (var r in cl.GetComponentsInChildren<Renderer>())
                    {
                        r.sharedMaterial = cMat;
                        r.shadowCastingMode = ShadowCastingMode.Off;
                    }
                    refs.clouds.Add(cl.transform);
                }
            }

            // 10. Cozy Ambient Particle Systems (Twinkling Fireflies / Stardust + Falling Blossom Petals)
            BuildAmbientParticles(parent);

            return refs;
        }

        private static void BuildAmbientParticles(Transform parent)
        {
            // Custom URP Transparent Particle Shader (guarantees crisp alpha transparency, zero opaque black squares!)
            Shader particleShader = Shader.Find("StarFishing/CozyParticleSprite") ?? Shader.Find("Sprites/Default");
            Material sparkleMat = AssetDatabase.LoadAssetAtPath<Material>($"{MatDir}/Mat_ParticleStardust.mat");
            if (sparkleMat == null)
            {
                sparkleMat = new Material(particleShader);
                AssetDatabase.CreateAsset(sparkleMat, $"{MatDir}/Mat_ParticleStardust.mat");
            }
            sparkleMat.shader = particleShader;
            sparkleMat.SetTexture("_BaseMap", LoadTexFromPath("Assets/_Project/Art/VFX/vfx_sparkle_4pt.png"));
            sparkleMat.SetColor("_BaseColor", new Color(1.15f, 1.05f, 0.72f, 0.95f));
            sparkleMat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            sparkleMat.SetFloat("_DstBlend", (float)BlendMode.One);
            sparkleMat.renderQueue = 3000;
            EditorUtility.SetDirty(sparkleMat);

            // Firefly / Stardust Motes
            GameObject firefliesGo = new GameObject("StardustFireflies_VFX");
            firefliesGo.transform.SetParent(parent, false);
            firefliesGo.transform.position = new Vector3(-14f, 3.2f, 0f);
            ParticleSystem ps = firefliesGo.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(4.0f, 7.5f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.15f, 0.45f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.10f, 0.24f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.92f, 0.52f, 0.85f), new Color(0.42f, 0.94f, 1f, 0.85f));
            main.maxParticles = 60;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var emission = ps.emission;
            emission.rateOverTime = 8f;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(42f, 6.0f, 38f);
            var noise = ps.noise;
            noise.enabled = true;
            noise.strength = 0.45f;
            noise.frequency = 0.35f;
            var colOverLife = ps.colorOverLifetime;
            colOverLife.enabled = true;
            Gradient fadeGrad = new Gradient();
            fadeGrad.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.20f), new GradientAlphaKey(1f, 0.75f), new GradientAlphaKey(0f, 1f) }
            );
            colOverLife.color = new ParticleSystem.MinMaxGradient(fadeGrad);
            var sizeOverLife = ps.sizeOverLifetime;
            sizeOverLife.enabled = true;
            sizeOverLife.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(
                new Keyframe(0f, 0.2f), new Keyframe(0.35f, 1.0f), new Keyframe(0.70f, 0.75f), new Keyframe(1f, 0.1f)
            ));
            var psr = firefliesGo.GetComponent<ParticleSystemRenderer>();
            psr.sharedMaterial = sparkleMat;

            // Drifting Pink Blossom Petals (soft transparent cherry-blossom petal sprite, no opaque squares!)
            Material petalMat = AssetDatabase.LoadAssetAtPath<Material>($"{MatDir}/Mat_ParticlePetal.mat");
            if (petalMat == null)
            {
                petalMat = new Material(particleShader);
                AssetDatabase.CreateAsset(petalMat, $"{MatDir}/Mat_ParticlePetal.mat");
            }
            petalMat.shader = particleShader;
            petalMat.SetTexture("_BaseMap", LoadTexFromPath("Assets/_Project/Art/VFX/vfx_blossom_petal.png"));
            petalMat.SetColor("_BaseColor", new Color(1f, 0.88f, 0.94f, 0.92f));
            petalMat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            petalMat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            petalMat.renderQueue = 3000;
            EditorUtility.SetDirty(petalMat);

            GameObject petalsGo = new GameObject("BlossomPetals_VFX");
            petalsGo.transform.SetParent(parent, false);
            petalsGo.transform.position = new Vector3(-14f, 5.2f, 0f);
            ParticleSystem pps = petalsGo.AddComponent<ParticleSystem>();
            var pmain = pps.main;
            pmain.startLifetime = new ParticleSystem.MinMaxCurve(5.0f, 8.0f);
            pmain.startSpeed = new ParticleSystem.MinMaxCurve(0.2f, 0.5f);
            pmain.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.15f);
            pmain.gravityModifier = 0.04f;
            pmain.startColor = new ParticleSystem.MinMaxGradient(BlossomPink, BlossomLight);
            pmain.maxParticles = 40;
            var pem = pps.emission;
            pem.rateOverTime = 5f;
            var pshape = pps.shape;
            pshape.shapeType = ParticleSystemShapeType.Box;
            pshape.scale = new Vector3(34f, 2.5f, 32f);
            var pnoise = pps.noise;
            pnoise.enabled = true;
            pnoise.strength = 0.6f;
            pnoise.frequency = 0.4f;
            var pColOverLife = pps.colorOverLifetime;
            pColOverLife.enabled = true;
            pColOverLife.color = new ParticleSystem.MinMaxGradient(fadeGrad);
            var pRotOverLife = pps.rotationOverLifetime;
            pRotOverLife.enabled = true;
            pRotOverLife.z = new ParticleSystem.MinMaxCurve(-65f * Mathf.Deg2Rad, 65f * Mathf.Deg2Rad);
            petalsGo.GetComponent<ParticleSystemRenderer>().sharedMaterial = petalMat;
        }

        private struct StarAnglerRig
        {
            public GameObject root;
            public PlayerController3D controller;
            public PlayerInteractionController interactionController;
            public StarAnglerAnimator animator;
            public Transform rodTip;
        }

        private static StarAnglerRig BuildStarAngler3D(Dictionary<string, Material> mats)
        {
            GameObject root = new GameObject("Player_StarAngler");
            root.transform.position = new Vector3(-2.2f, GetTerrainHeightUnity(-2.2f, 0.2f) + 0.05f, 0.2f);
            root.transform.rotation = Quaternion.Euler(0f, 90f, 0f); // Facing east down the wooden pier!

            CharacterController cc = root.AddComponent<CharacterController>();
            cc.skinWidth = 0.02f;
            cc.stepOffset = 0.35f;
            cc.slopeLimit = 50f;
            cc.center = new Vector3(0f, 0.85f, 0f);
            cc.radius = 0.42f;
            cc.height = 1.7f;

            PlayerController3D controller = root.AddComponent<PlayerController3D>();
            PlayerInteractionController interactionController = root.AddComponent<PlayerInteractionController>();
            PlayerFootstepAudio footstepAudio = root.AddComponent<PlayerFootstepAudio>();
            AudioSource footstepSrc = root.AddComponent<AudioSource>();
            footstepSrc.playOnAwake = false;
            WireSerialized(footstepAudio, so =>
            {
                so.FindProperty("audioSource").objectReferenceValue = footstepSrc;
                so.FindProperty("grassClip").objectReferenceValue = LoadAudio("Assets/_Project/Audio/SFX/sfx_footstep_grass.wav");
                so.FindProperty("stoneClip").objectReferenceValue = LoadAudio("Assets/_Project/Audio/SFX/sfx_footstep_stone.wav");
                so.FindProperty("woodClip").objectReferenceValue = LoadAudio("Assets/_Project/Audio/SFX/sfx_footstep_wood.wav");
            });
            StarAnglerAnimator anim = root.AddComponent<StarAnglerAnimator>();

            // Instantiate sculpted Blender Chibi Star-Angler
            GameObject charModel = InstantiateModel("Char_StarAngler.fbx", "StarAngler_Model", root.transform, Vector3.zero, Vector3.zero, Vector3.one);
            ApplyMaterialMap(charModel, mats);

            Transform bodyT = FindDeepChild(charModel.transform, "ChibiBody") ?? charModel.transform;
            Transform headT = FindDeepChild(charModel.transform, "HeadPivot");
            Transform scarfT = FindDeepChild(charModel.transform, "ScarfTailPivot");
            Transform leftLegT = FindDeepChild(charModel.transform, "LeftLegPivot");
            Transform rightLegT = FindDeepChild(charModel.transform, "RightLegPivot");
            Transform leftArmT = FindDeepChild(charModel.transform, "LeftArmPivot");
            Transform rightArmT = FindDeepChild(charModel.transform, "RightArmPivot");
            Transform faceDefT = FindDeepChild(charModel.transform, "Face_Default");
            Transform faceBlinkT = FindDeepChild(charModel.transform, "Face_Blink");
            Transform faceHappyT = FindDeepChild(charModel.transform, "Face_Happy");
            Transform faceSurpT = FindDeepChild(charModel.transform, "Face_Surprised");
            if (faceDefT != null) faceDefT.gameObject.SetActive(true);
            if (faceBlinkT != null) faceBlinkT.gameObject.SetActive(false);
            if (faceHappyT != null) faceHappyT.gameObject.SetActive(false);
            if (faceSurpT != null) faceSurpT.gameObject.SetActive(false);

            // Attach sculpted Curved Driftwood Lantern Rod to Right Hand!
            GameObject rodPivot = new GameObject("RodPivot3D");
            rodPivot.transform.SetParent(rightArmT != null ? rightArmT : bodyT, false);
            rodPivot.transform.localPosition = new Vector3(0.06f, -0.38f, 0.06f);
            rodPivot.transform.localRotation = Quaternion.Euler(42f, 6f, -6f);

            GameObject rodModel = InstantiateModel("Prop_DriftwoodLanternRod.fbx", "DriftwoodLanternRod", rodPivot.transform, Vector3.zero, Vector3.zero, Vector3.one);
            ApplyMaterialMap(rodModel, mats);
            Transform lanternSwingT = FindDeepChild(rodModel != null ? rodModel.transform : null, "LanternSwingPivot");

            GameObject rodLightGo = new GameObject("RodLanternLight");
            if (lanternSwingT != null)
            {
                rodLightGo.transform.SetParent(lanternSwingT, false);
                rodLightGo.transform.localPosition = new Vector3(0f, -0.22f, 0f);
            }
            else
            {
                rodLightGo.transform.SetParent(rodPivot.transform, false);
                rodLightGo.transform.localPosition = new Vector3(0f, 1.48f, 0.38f);
            }
            Light rodLight = rodLightGo.AddComponent<Light>();
            rodLight.type = LightType.Point;
            rodLight.color = WarmAmber;
            rodLight.intensity = 1.8f;
            rodLight.range = 8.5f;

            GameObject rodTip = new GameObject("RodTip");
            rodTip.transform.SetParent(rodPivot.transform, false);
            rodTip.transform.localPosition = new Vector3(0f, 2.08f, 0.62f);

            WireSerialized(anim, so =>
            {
                so.FindProperty("bodyTransform").objectReferenceValue = bodyT;
                so.FindProperty("headTransform").objectReferenceValue = headT;
                so.FindProperty("scarfTailTransform").objectReferenceValue = scarfT;
                so.FindProperty("leftLegTransform").objectReferenceValue = leftLegT;
                so.FindProperty("rightLegTransform").objectReferenceValue = rightLegT;
                so.FindProperty("leftArmTransform").objectReferenceValue = leftArmT;
                so.FindProperty("rightArmTransform").objectReferenceValue = rightArmT;
                so.FindProperty("rodPivotTransform").objectReferenceValue = rodPivot.transform;
                so.FindProperty("lanternSwingPivotTransform").objectReferenceValue = lanternSwingT;
                so.FindProperty("lanternLight").objectReferenceValue = rodLight;
                if (faceDefT != null) so.FindProperty("faceDefault").objectReferenceValue = faceDefT.gameObject;
                if (faceBlinkT != null) so.FindProperty("faceBlink").objectReferenceValue = faceBlinkT.gameObject;
                if (faceHappyT != null) so.FindProperty("faceHappy").objectReferenceValue = faceHappyT.gameObject;
                if (faceSurpT != null) so.FindProperty("faceSurprised").objectReferenceValue = faceSurpT.gameObject;
            });

            return new StarAnglerRig
            {
                root = root,
                controller = controller,
                interactionController = interactionController,
                animator = anim,
                rodTip = rodTip.transform
            };
        }

        private static Transform FindDeepChild(Transform parent, string targetName)
        {
            if (parent == null) return null;
            if (parent.name == targetName) return parent;
            for (int i = 0; i < parent.childCount; i++)
            {
                Transform res = FindDeepChild(parent.GetChild(i), targetName);
                if (res != null) return res;
            }
            return null;
        }

        private static GameObject InstantiateModel(string fbxFile, string objName, Transform parent, Vector3 pos, Vector3 euler, Vector3 scale)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{ModelDir}/{fbxFile}");
            if (prefab == null)
            {
                Debug.LogWarning($"[M1SceneBuilder] Could not load model {ModelDir}/{fbxFile}");
                return null;
            }
            GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            inst.name = objName;
            if (parent != null) inst.transform.SetParent(parent, false);
            inst.transform.localPosition = pos;
            inst.transform.localEulerAngles = euler;
            inst.transform.localScale = scale;
            return inst;
        }

        private static void ApplyMaterialMap(GameObject root, Dictionary<string, Material> map)
        {
            if (root == null) return;
            foreach (Renderer r in root.GetComponentsInChildren<Renderer>(true))
            {
                Material[] shared = r.sharedMaterials;
                bool modified = false;
                for (int i = 0; i < shared.Length; i++)
                {
                    if (shared[i] == null) continue;
                    string rawName = shared[i].name.Replace(" (Instance)", "");
                    // Blender sometimes suffixes .001
                    int dotIdx = rawName.IndexOf('.');
                    if (dotIdx > 0) rawName = rawName.Substring(0, dotIdx);

                    if (map.TryGetValue(rawName, out Material replacement))
                    {
                        shared[i] = replacement;
                        modified = true;
                    }
                }
                if (modified) r.sharedMaterials = shared;
            }
        }

        private static void BuildM1Canvas(FishingStateMachine fsm, PlayerInteractionController interactionController, Camera worldCam)
        {
            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            GameObject canvasGo = new GameObject("M1_HUD_Canvas");
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            Sprite barFrameSprite = LoadSprite("Assets/_Project/Art/UI/ui_fishing_bar_frame.png");
            Sprite lanternZoneSprite = LoadSprite("Assets/_Project/Art/UI/ui_fishing_lantern_zone.png");
            Sprite catchStarSprite = LoadSprite("Assets/_Project/Art/UI/ui_fishing_catch_star.png");
            Sprite progBgSprite = LoadSprite("Assets/_Project/Art/UI/ui_fishing_progress_bg.png");
            Sprite progRingSprite = LoadSprite("Assets/_Project/Art/UI/ui_fishing_progress_ring.png");
            Sprite cardSprite = LoadSprite("Assets/_Project/Art/UI/ui_panel_cloud_card.png");
            Sprite pillSprite = LoadSprite("Assets/_Project/Art/UI/ui_pill_badge.png");
            Sprite sparkleSprite = LoadSprite("Assets/_Project/Art/VFX/vfx_sparkle_4pt.png");

            GameObject starbitPill = CreateImage("StarbitPill", canvasGo.transform, pillSprite, StarbitGold, new Vector2(230f, 64f));
            RectTransform sbRt = starbitPill.GetComponent<RectTransform>();
            sbRt.anchorMin = sbRt.anchorMax = new Vector2(0f, 1f);
            sbRt.pivot = new Vector2(0f, 1f);
            sbRt.anchoredPosition = new Vector2(36f, -32f);
            Text starbitText = CreateText("StarbitText", starbitPill.transform, uiFont, "★ 0", 30, FontStyle.Bold, InkBrown);

            GameObject locPill = CreateImage("LocationPill", canvasGo.transform, pillSprite, CloudCream, new Vector2(260f, 52f));
            RectTransform locRt = locPill.GetComponent<RectTransform>();
            locRt.anchorMin = locRt.anchorMax = new Vector2(0f, 1f);
            locRt.pivot = new Vector2(0f, 1f);
            locRt.anchoredPosition = new Vector2(36f, -106f);
            CreateText("LocationText", locPill.transform, uiFont, "Starlight Pier", 24, FontStyle.Bold, InkBrown);

            GameObject chargeRoot = CreateImage("CastChargeBar", canvasGo.transform, barFrameSprite, Color.white, new Vector2(620f, 102f));
            AnchorBottomCenter(chargeRoot.GetComponent<RectTransform>(), new Vector2(0f, 84f));

            GameObject chargeTrack = new GameObject("Track", typeof(RectTransform));
            chargeTrack.transform.SetParent(chargeRoot.transform, false);
            RectTransform ctRt = chargeTrack.GetComponent<RectTransform>();
            ctRt.anchorMin = Vector2.zero;
            ctRt.anchorMax = Vector2.one;
            ctRt.offsetMin = new Vector2(36f, 26f);
            ctRt.offsetMax = new Vector2(-36f, -26f);

            GameObject perfectZone = CreateImage("PerfectZone", chargeTrack.transform, null, new Color(1.00f, 0.83f, 0.28f, 0.55f), Vector2.zero);
            GameObject chargeFill = CreateImage("ChargeFill", chargeTrack.transform, null, new Color(0.30f, 0.90f, 1.00f, 0.92f), Vector2.zero);

            GameObject chargeLabelGo = new GameObject("ChargeLabel", typeof(RectTransform));
            chargeLabelGo.transform.SetParent(chargeRoot.transform, false);
            RectTransform clRt = chargeLabelGo.GetComponent<RectTransform>();
            clRt.anchoredPosition = new Vector2(0f, 68f);
            clRt.sizeDelta = new Vector2(460f, 40f);
            Text clText = chargeLabelGo.AddComponent<Text>();
            clText.font = uiFont;
            clText.text = "Release in Gold Zone for Perfect Cast!";
            clText.fontSize = 24;
            clText.fontStyle = FontStyle.Bold;
            clText.alignment = TextAnchor.MiddleCenter;
            clText.color = CloudCream;

            GameObject biteRoot = CreateImage("BiteAlertStar", canvasGo.transform, sparkleSprite, StarbitGold, new Vector2(150f, 150f));
            biteRoot.GetComponent<RectTransform>().anchoredPosition = new Vector2(240f, 70f);
            CreateText("BiteExclamation", biteRoot.transform, uiFont, "!", 72, FontStyle.Bold, InkBrown);

            GameObject reelRoot = new GameObject("ReelingMinigameRoot", typeof(RectTransform));
            reelRoot.transform.SetParent(canvasGo.transform, false);
            RectTransform reelRt = reelRoot.GetComponent<RectTransform>();
            reelRt.sizeDelta = new Vector2(1060f, 160f);
            AnchorBottomCenter(reelRt, new Vector2(0f, 96f));

            GameObject reelFrame = CreateImage("ReelBarFrame", reelRoot.transform, barFrameSprite, Color.white, new Vector2(840f, 136f));
            reelFrame.GetComponent<RectTransform>().anchoredPosition = new Vector2(-80f, 0f);

            GameObject reelTrack = new GameObject("ReelTrack", typeof(RectTransform));
            reelTrack.transform.SetParent(reelFrame.transform, false);
            RectTransform rTrackRt = reelTrack.GetComponent<RectTransform>();
            rTrackRt.anchorMin = Vector2.zero;
            rTrackRt.anchorMax = Vector2.one;
            rTrackRt.offsetMin = new Vector2(44f, 28f);
            rTrackRt.offsetMax = new Vector2(-44f, -28f);

            GameObject lanternZoneGo = CreateImage("LanternZone", reelTrack.transform, lanternZoneSprite, Color.white, new Vector2(200f, 76f));
            Image lanternZoneImg = lanternZoneGo.GetComponent<Image>();

            GameObject catchStarGo = CreateImage("CatchStar", reelTrack.transform, catchStarSprite, Color.white, new Vector2(86f, 86f));
            Image catchStarImg = catchStarGo.GetComponent<Image>();

            GameObject progBgGo = CreateImage("ProgressRingBg", reelRoot.transform, progBgSprite, Color.white, new Vector2(148f, 148f));
            progBgGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(430f, 0f);

            GameObject progFillGo = CreateImage("ProgressRingFill", progBgGo.transform, progRingSprite, StarbitGold, new Vector2(148f, 148f));
            Image progFillImg = progFillGo.GetComponent<Image>();
            progFillImg.type = Image.Type.Filled;
            progFillImg.fillMethod = Image.FillMethod.Radial360;
            progFillImg.fillOrigin = (int)Image.Origin360.Top;
            progFillImg.fillClockwise = true;
            progFillImg.fillAmount = 0.28f;

            Text progPctText = CreateText("ProgressPercent", progBgGo.transform, uiFont, "28%", 24, FontStyle.Bold, InkBrown);

            GameObject reelHintGo = new GameObject("ReelHint", typeof(RectTransform));
            reelHintGo.transform.SetParent(reelRoot.transform, false);
            RectTransform rhRt = reelHintGo.GetComponent<RectTransform>();
            rhRt.anchoredPosition = new Vector2(-80f, 88f);
            rhRt.sizeDelta = new Vector2(680f, 40f);
            Text rhText = reelHintGo.AddComponent<Text>();
            rhText.font = uiFont;
            rhText.text = "Hold [Space / Click] → Push Right   •   Keep the Star in the Lantern Glow!";
            rhText.fontSize = 22;
            rhText.fontStyle = FontStyle.Bold;
            rhText.alignment = TextAnchor.MiddleCenter;
            rhText.color = CloudCream;

            GameObject toastRoot = CreateImage("ToastBanner", canvasGo.transform, pillSprite, CloudCream, new Vector2(540f, 64f));
            RectTransform toastRt = toastRoot.GetComponent<RectTransform>();
            toastRt.anchorMin = toastRt.anchorMax = new Vector2(0.5f, 1f);
            toastRt.pivot = new Vector2(0.5f, 1f);
            toastRt.anchoredPosition = new Vector2(0f, -38f);
            CanvasGroup toastCg = toastRoot.AddComponent<CanvasGroup>();
            Text toastText = CreateText("ToastText", toastRoot.transform, uiFont, "", 25, FontStyle.Bold, InkBrown);

            GameObject popupRoot = CreateImage("CatchResultPopup", canvasGo.transform, null, new Color(0.10f, 0.11f, 0.24f, 0.62f), Vector2.zero);
            RectTransform popRt = popupRoot.GetComponent<RectTransform>();
            popRt.anchorMin = Vector2.zero;
            popRt.anchorMax = Vector2.one;
            popRt.offsetMin = Vector2.zero;
            popRt.offsetMax = Vector2.zero;

            GameObject cardGo = CreateImage("CloudCard", popupRoot.transform, cardSprite, Color.white, new Vector2(760f, 620f));
            RectTransform cardRt = cardGo.GetComponent<RectTransform>();

            GameObject catchImgGo = CreateImage("CatchIllustration", cardGo.transform, null, Color.white, new Vector2(300f, 300f));
            catchImgGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 88f);
            Image catchImg = catchImgGo.GetComponent<Image>();
            catchImg.preserveAspect = true;

            GameObject nameGo = new GameObject("CatchName", typeof(RectTransform));
            nameGo.transform.SetParent(cardGo.transform, false);
            RectTransform nameRt = nameGo.GetComponent<RectTransform>();
            nameRt.anchoredPosition = new Vector2(0f, -92f);
            nameRt.sizeDelta = new Vector2(640f, 54f);
            Text nameText = nameGo.AddComponent<Text>();
            nameText.font = uiFont;
            nameText.text = "Twinkle Minnow";
            nameText.fontSize = 42;
            nameText.fontStyle = FontStyle.Bold;
            nameText.alignment = TextAnchor.MiddleCenter;
            nameText.color = InkBrown;

            GameObject rarityPill = CreateImage("RarityBadge", cardGo.transform, pillSprite, StarbitGold, new Vector2(210f, 50f));
            rarityPill.GetComponent<RectTransform>().anchoredPosition = new Vector2(-120f, -154f);
            Text rarityText = CreateText("RarityText", rarityPill.transform, uiFont, "COMMON", 22, FontStyle.Bold, InkBrown);

            GameObject mutPill = CreateImage("MutationBadge", cardGo.transform, pillSprite, BerryPink, new Vector2(260f, 50f));
            mutPill.GetComponent<RectTransform>().anchoredPosition = new Vector2(130f, -154f);
            Text mutText = CreateText("MutationText", mutPill.transform, uiFont, "Stardust (1.5×)", 22, FontStyle.Bold, InkBrown);

            GameObject statsGo = new GameObject("WeightAndValue", typeof(RectTransform));
            statsGo.transform.SetParent(cardGo.transform, false);
            RectTransform statsRt = statsGo.GetComponent<RectTransform>();
            statsRt.anchoredPosition = new Vector2(0f, -214f);
            statsRt.sizeDelta = new Vector2(640f, 44f);
            Text statsText = statsGo.AddComponent<Text>();
            statsText.font = uiFont;
            statsText.text = "0.75 kg   •   ★ 25 Starbits";
            statsText.fontSize = 26;
            statsText.fontStyle = FontStyle.Bold;
            statsText.alignment = TextAnchor.MiddleCenter;
            statsText.color = InkBrown;

            GameObject contPill = CreateImage("ContinueHint", cardGo.transform, pillSprite, MintTeal, new Vector2(360f, 52f));
            contPill.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -268f);
            CreateText("ContinueText", contPill.transform, uiFont, "[Space / Click] Continue", 22, FontStyle.Bold, InkBrown);

            FishingMinigameUI minigameUI = canvasGo.AddComponent<FishingMinigameUI>();
            WireSerialized(minigameUI, so =>
            {
                so.FindProperty("stateMachine").objectReferenceValue = fsm;
                so.FindProperty("chargeBarRoot").objectReferenceValue = chargeRoot;
                so.FindProperty("chargeTrackRect").objectReferenceValue = ctRt;
                so.FindProperty("chargeFillRect").objectReferenceValue = chargeFill.GetComponent<RectTransform>();
                so.FindProperty("perfectZoneRect").objectReferenceValue = perfectZone.GetComponent<RectTransform>();
                so.FindProperty("biteAlertRoot").objectReferenceValue = biteRoot;
                so.FindProperty("reelBarRoot").objectReferenceValue = reelRoot;
                so.FindProperty("reelTrackRect").objectReferenceValue = rTrackRt;
                so.FindProperty("lanternZoneRect").objectReferenceValue = lanternZoneGo.GetComponent<RectTransform>();
                so.FindProperty("lanternZoneImage").objectReferenceValue = lanternZoneImg;
                so.FindProperty("catchStarRect").objectReferenceValue = catchStarGo.GetComponent<RectTransform>();
                so.FindProperty("catchStarImage").objectReferenceValue = catchStarImg;
                so.FindProperty("progressRingFill").objectReferenceValue = progFillImg;
                so.FindProperty("progressPercentText").objectReferenceValue = progPctText;
                so.FindProperty("toastRoot").objectReferenceValue = toastRoot;
                so.FindProperty("toastText").objectReferenceValue = toastText;
                so.FindProperty("toastCanvasGroup").objectReferenceValue = toastCg;
            });

            CatchResultPopupUI popupUI = canvasGo.AddComponent<CatchResultPopupUI>();
            WireSerialized(popupUI, so =>
            {
                so.FindProperty("stateMachine").objectReferenceValue = fsm;
                so.FindProperty("popupRoot").objectReferenceValue = popupRoot;
                so.FindProperty("cardTransform").objectReferenceValue = cardRt;
                so.FindProperty("catchIllustrationImage").objectReferenceValue = catchImg;
                so.FindProperty("catchNameText").objectReferenceValue = nameText;
                so.FindProperty("weightAndValueText").objectReferenceValue = statsText;
                so.FindProperty("rarityBadgeImage").objectReferenceValue = rarityPill.GetComponent<Image>();
                so.FindProperty("rarityBadgeText").objectReferenceValue = rarityText;
                so.FindProperty("mutationBadgeRoot").objectReferenceValue = mutPill;
                so.FindProperty("mutationBadgeImage").objectReferenceValue = mutPill.GetComponent<Image>();
                so.FindProperty("mutationBadgeText").objectReferenceValue = mutText;
                so.FindProperty("sessionStarbitsText").objectReferenceValue = starbitText;
            });

            // Floating Interaction Prompt Pill
            GameObject promptRoot = CreateImage("InteractionPromptPill", canvasGo.transform, pillSprite, CloudCream, new Vector2(280f, 54f));
            RectTransform promptRt = promptRoot.GetComponent<RectTransform>();
            GameObject keyBadge = CreateImage("KeyBadge", promptRoot.transform, pillSprite, StarbitGold, new Vector2(78f, 38f));
            RectTransform keyRt = keyBadge.GetComponent<RectTransform>();
            keyRt.anchorMin = keyRt.anchorMax = new Vector2(0f, 0.5f);
            keyRt.pivot = new Vector2(0f, 0.5f);
            keyRt.anchoredPosition = new Vector2(12f, 0f);
            Text keyText = CreateText("KeyText", keyBadge.transform, uiFont, "E", 20, FontStyle.Bold, InkBrown);

            GameObject labelGo = new GameObject("PromptLabel", typeof(RectTransform), typeof(Text));
            labelGo.transform.SetParent(promptRoot.transform, false);
            RectTransform labelRt = labelGo.GetComponent<RectTransform>();
            labelRt.anchorMin = new Vector2(0f, 0f);
            labelRt.anchorMax = new Vector2(1f, 1f);
            labelRt.offsetMin = new Vector2(98f, 0f);
            labelRt.offsetMax = new Vector2(-14f, 0f);
            Text labelText = labelGo.GetComponent<Text>();
            labelText.font = uiFont;
            labelText.text = "Read Sign";
            labelText.fontSize = 22;
            labelText.fontStyle = FontStyle.Bold;
            labelText.alignment = TextAnchor.MiddleLeft;
            labelText.color = InkBrown;

            // Cozy Sign / Plaque / NPC Inspection Card
            GameObject inspectRoot = CreateImage("SignInspectionCard", canvasGo.transform, null, new Color(0.10f, 0.11f, 0.24f, 0.55f), Vector2.zero);
            RectTransform inspectBgRt = inspectRoot.GetComponent<RectTransform>();
            inspectBgRt.anchorMin = Vector2.zero;
            inspectBgRt.anchorMax = Vector2.one;
            inspectBgRt.offsetMin = Vector2.zero;
            inspectBgRt.offsetMax = Vector2.zero;

            GameObject inspectCard = CreateImage("InspectionCloudCard", inspectRoot.transform, cardSprite, Color.white, new Vector2(680f, 410f));
            RectTransform inspectCardRt = inspectCard.GetComponent<RectTransform>();

            GameObject titleGo = new GameObject("InspectionTitle", typeof(RectTransform), typeof(Text));
            titleGo.transform.SetParent(inspectCard.transform, false);
            RectTransform titleRt = titleGo.GetComponent<RectTransform>();
            titleRt.anchoredPosition = new Vector2(0f, 128f);
            titleRt.sizeDelta = new Vector2(600f, 52f);
            Text titleText = titleGo.GetComponent<Text>();
            titleText.font = uiFont;
            titleText.text = "STARLIGHT PIER";
            titleText.fontSize = 34;
            titleText.fontStyle = FontStyle.Bold;
            titleText.alignment = TextAnchor.MiddleCenter;
            titleText.color = InkBrown;

            GameObject subPill = CreateImage("InspectionSubPill", inspectCard.transform, pillSprite, StarbitGold, new Vector2(360f, 42f));
            subPill.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 76f);
            Text subText = CreateText("InspectionSubText", subPill.transform, uiFont, "SUBTITLE", 20, FontStyle.Bold, InkBrown);

            GameObject bodyGo = new GameObject("InspectionBody", typeof(RectTransform), typeof(Text));
            bodyGo.transform.SetParent(inspectCard.transform, false);
            RectTransform bodyRt = bodyGo.GetComponent<RectTransform>();
            bodyRt.anchoredPosition = new Vector2(0f, -18f);
            bodyRt.sizeDelta = new Vector2(560f, 140f);
            Text bodyText = bodyGo.GetComponent<Text>();
            bodyText.font = uiFont;
            bodyText.text = "";
            bodyText.fontSize = 24;
            bodyText.fontStyle = FontStyle.Normal;
            bodyText.alignment = TextAnchor.MiddleCenter;
            bodyText.color = InkBrown;

            GameObject closeBtnGo = CreateImage("CloseInspectButton", inspectCard.transform, pillSprite, MintTeal, new Vector2(260f, 50f));
            closeBtnGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -138f);
            Button closeBtn = closeBtnGo.AddComponent<Button>();
            CreateText("CloseInspectText", closeBtnGo.transform, uiFont, "[F / Esc] Close", 22, FontStyle.Bold, InkBrown);

            InteractionPromptUI promptUI = canvasGo.AddComponent<InteractionPromptUI>();
            WireSerialized(promptUI, so =>
            {
                so.FindProperty("interactionController").objectReferenceValue = interactionController;
                so.FindProperty("fishingStateMachine").objectReferenceValue = fsm;
                so.FindProperty("worldCamera").objectReferenceValue = worldCam;
                so.FindProperty("promptRoot").objectReferenceValue = promptRoot;
                so.FindProperty("promptRect").objectReferenceValue = promptRt;
                so.FindProperty("promptKeyText").objectReferenceValue = keyText;
                so.FindProperty("promptLabelText").objectReferenceValue = labelText;
                so.FindProperty("promptKeyBg").objectReferenceValue = keyBadge.GetComponent<Image>();
                so.FindProperty("promptKeyBgRect").objectReferenceValue = keyRt;
                so.FindProperty("promptLabelRect").objectReferenceValue = labelRt;
                so.FindProperty("inspectionRoot").objectReferenceValue = inspectRoot;
                so.FindProperty("inspectionCardRect").objectReferenceValue = inspectCardRt;
                so.FindProperty("inspectionTitleText").objectReferenceValue = titleText;
                so.FindProperty("inspectionSubTitleRoot").objectReferenceValue = subPill;
                so.FindProperty("inspectionSubTitleText").objectReferenceValue = subText;
                so.FindProperty("inspectionBodyText").objectReferenceValue = bodyText;
                so.FindProperty("closeButton").objectReferenceValue = closeBtn;
            });
        }

        private static void AddWorldInteractable(
            GameObject target,
            string id,
            InteractableKind kind,
            string promptKey,
            string promptAction,
            string title,
            string subTitle,
            string body,
            float radius,
            Vector3 anchorLocalPos)
        {
            if (target == null) return;
            GameObject anchor = new GameObject("PromptAnchor");
            anchor.transform.SetParent(target.transform, false);
            anchor.transform.localPosition = anchorLocalPos;

            WorldInteractable interactable = target.AddComponent<WorldInteractable>();
            WireSerialized(interactable, so =>
            {
                so.FindProperty("interactableId").stringValue = id;
                so.FindProperty("kind").enumValueIndex = (int)kind;
                so.FindProperty("promptKey").stringValue = promptKey;
                so.FindProperty("promptActionText").stringValue = promptAction;
                so.FindProperty("signTitle").stringValue = title;
                so.FindProperty("signSubTitle").stringValue = subTitle;
                so.FindProperty("inspectionBody").stringValue = body;
                so.FindProperty("interactionRadius").floatValue = radius;
                so.FindProperty("promptAnchor").objectReferenceValue = anchor.transform;
            });
        }

        private static void CreateFramedBuildingSign(
            Transform parent,
            string title,
            string subTitle,
            Vector3 localPos,
            Vector2 signSize,
            Color accentColor)
        {
            Font uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            GameObject signRoot = new GameObject("BuildingSignCanvas", typeof(RectTransform), typeof(Canvas));
            signRoot.transform.SetParent(parent, false);
            signRoot.transform.localPosition = localPos;
            signRoot.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            signRoot.transform.localScale = Vector3.one * 0.0045f;

            Canvas c = signRoot.GetComponent<Canvas>();
            c.renderMode = RenderMode.WorldSpace;
            c.sortingOrder = 2;

            RectTransform canvasRt = signRoot.GetComponent<RectTransform>();
            canvasRt.sizeDelta = signSize;

            GameObject borderGo = CreateImage("SignBorder", signRoot.transform, null, InkBrown, signSize);
            RectTransform borderRt = borderGo.GetComponent<RectTransform>();
            borderRt.anchorMin = Vector2.zero;
            borderRt.anchorMax = Vector2.one;
            borderRt.offsetMin = Vector2.zero;
            borderRt.offsetMax = Vector2.zero;

            GameObject innerGo = CreateImage("SignCream", borderGo.transform, null, CloudCream, Vector2.zero);
            RectTransform innerRt = innerGo.GetComponent<RectTransform>();
            innerRt.anchorMin = Vector2.zero;
            innerRt.anchorMax = Vector2.one;
            innerRt.offsetMin = new Vector2(8f, 8f);
            innerRt.offsetMax = new Vector2(-8f, -8f);

            GameObject accentGo = CreateImage("SignAccentStrip", innerGo.transform, null, accentColor, Vector2.zero);
            RectTransform accRt = accentGo.GetComponent<RectTransform>();
            accRt.anchorMin = new Vector2(0f, 1f);
            accRt.anchorMax = new Vector2(1f, 1f);
            accRt.pivot = new Vector2(0.5f, 1f);
            accRt.sizeDelta = new Vector2(0f, 12f);
            accRt.anchoredPosition = Vector2.zero;

            bool hasSub = !string.IsNullOrEmpty(subTitle);
            Text titleTxt = CreateText("SignTitle", innerGo.transform, uiFont, title, hasSub ? 28 : 26, FontStyle.Bold, InkBrown);
            RectTransform titleRt = titleTxt.GetComponent<RectTransform>();
            titleRt.offsetMin = new Vector2(10f, hasSub ? 28f : 6f);
            titleRt.offsetMax = new Vector2(-10f, -12f);
            Outline ol = titleTxt.gameObject.AddComponent<Outline>();
            ol.effectColor = new Color(1f, 1f, 1f, 0.7f);
            ol.effectDistance = new Vector2(1f, -1f);
            Shadow sh = titleTxt.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0.29f, 0.21f, 0.18f, 0.22f);
            sh.effectDistance = new Vector2(1f, -2f);

            if (hasSub)
            {
                Text subTxt = CreateText("SignSub", innerGo.transform, uiFont, subTitle, 17, FontStyle.Bold, accentColor);
                RectTransform subRt = subTxt.GetComponent<RectTransform>();
                subRt.offsetMin = new Vector2(10f, 6f);
                subRt.offsetMax = new Vector2(-10f, -52f);
            }
        }

        private static void CreateWaterBubbleSpot(Transform parent, string name, Vector3 pos, Material bubbleMat)
        {
            GameObject spotGo = new GameObject(name);
            spotGo.transform.SetParent(parent, false);
            spotGo.transform.position = pos;

            Vector3[] offsets =
            {
                new Vector3(0.0f, 0.0f, 0.0f),
                new Vector3(-0.24f, -0.04f, 0.18f),
                new Vector3(0.22f, -0.02f, -0.16f),
                new Vector3(0.08f, 0.02f, 0.26f),
                new Vector3(-0.18f, 0.01f, -0.22f),
            };
            float[] scales = { 0.18f, 0.13f, 0.15f, 0.11f, 0.12f };

            Transform[] bubbleTransforms = new Transform[offsets.Length];
            for (int i = 0; i < offsets.Length; i++)
            {
                GameObject b = CreatePrimitive($"Bubble_{i}", PrimitiveType.Sphere, spotGo.transform, offsets[i], Vector3.zero, Vector3.one * scales[i], bubbleMat, false);
                b.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
                bubbleTransforms[i] = b.transform;
            }

            WaterBubbleSpot spot = spotGo.AddComponent<WaterBubbleSpot>();
            WireSerialized(spot, so =>
            {
                SerializedProperty arr = so.FindProperty("bubbles");
                arr.arraySize = bubbleTransforms.Length;
                for (int i = 0; i < bubbleTransforms.Length; i++)
                {
                    arr.GetArrayElementAtIndex(i).objectReferenceValue = bubbleTransforms[i];
                }
            });
        }

        private static GameObject CreatePrimitive(
            string name,
            PrimitiveType type,
            Transform parent,
            Vector3 localPos,
            Vector3 localEuler,
            Vector3 localScale,
            Material mat,
            bool keepCollider)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localEulerAngles = localEuler;
            go.transform.localScale = localScale;
            if (!keepCollider)
            {
                Collider col = go.GetComponent<Collider>();
                if (col != null) Object.DestroyImmediate(col);
            }
            if (mat != null)
            {
                Renderer r = go.GetComponent<Renderer>();
                if (r != null) r.sharedMaterial = mat;
            }
            return go;
        }

        private static void CreateInvisibleFloor(Transform parent, string name, Vector3 pos, Vector3 size)
        {
            GameObject floor = new GameObject(name);
            floor.transform.SetParent(parent, false);
            floor.transform.position = pos;
            BoxCollider bc = floor.AddComponent<BoxCollider>();
            bc.size = size;
        }

        private static void CreateInvisibleWall(Transform parent, string name, Vector3 pos, Vector3 size)
        {
            GameObject wall = new GameObject(name);
            wall.transform.SetParent(parent, false);
            wall.transform.position = pos;
            BoxCollider bc = wall.AddComponent<BoxCollider>();
            bc.size = size;
        }

        private static Material CreateCozyMaterial(
            string name,
            Color baseColor,
            Texture2D albedoTex,
            Texture2D normalTex,
            float bumpScale,
            float smoothness,
            Color rimColor,
            float rimStrength,
            Color? emission = null,
            float windStrength = 0f,
            float windSpeed = 1.6f,
            float outlineWidth = 1.35f)
        {
            string path = $"{MatDir}/{name}.mat";
            Shader cozyShader = Shader.Find("StarFishing/CozyDioramaLit") ?? Shader.Find("Universal Render Pipeline/Lit");
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(cozyShader);
                AssetDatabase.CreateAsset(mat, path);
            }
            else
            {
                mat.shader = cozyShader;
            }

            mat.SetColor("_BaseColor", baseColor);
            mat.SetTexture("_BaseMap", albedoTex);
            mat.SetTexture("_BumpMap", normalTex);
            mat.SetFloat("_BumpScale", normalTex != null ? bumpScale : 0f);
            mat.SetColor("_ShadowTint", new Color(0.42f, 0.36f, 0.62f, 1f));
            mat.SetFloat("_ShadowRampMin", 0.02f);
            mat.SetFloat("_ShadowRampMax", 0.14f);
            mat.SetFloat("_Smoothness", smoothness);
            mat.SetColor("_RimColor", rimColor);
            mat.SetFloat("_RimStrength", rimStrength);
            mat.SetFloat("_OutlineWidth", outlineWidth);
            mat.SetColor("_EmissionColor", emission ?? Color.black);
            mat.SetFloat("_WindStrength", windStrength);
            mat.SetFloat("_WindSpeed", windSpeed);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material CreateShaderMaterial(string name, string shaderName)
        {
            string path = $"{MatDir}/{name}.mat";
            Shader sh = Shader.Find(shaderName) ?? Shader.Find("Universal Render Pipeline/Lit");
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(sh);
                AssetDatabase.CreateAsset(mat, path);
            }
            else
            {
                mat.shader = sh;
            }
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static void SetCatchElement(
            SerializedProperty elem,
            string id,
            string displayName,
            StarRarity rarity,
            FishAIPattern pattern,
            float minKg,
            float maxKg,
            int baseVal,
            float spawnW,
            float difficulty,
            string spritePath)
        {
            elem.FindPropertyRelative("id").stringValue = id;
            elem.FindPropertyRelative("displayName").stringValue = displayName;
            elem.FindPropertyRelative("rarity").enumValueIndex = (int)rarity;
            elem.FindPropertyRelative("aiPattern").enumValueIndex = (int)pattern;
            elem.FindPropertyRelative("minWeightKg").floatValue = minKg;
            elem.FindPropertyRelative("maxWeightKg").floatValue = maxKg;
            elem.FindPropertyRelative("baseValueStarbits").intValue = baseVal;
            elem.FindPropertyRelative("spawnWeight").floatValue = spawnW;
            elem.FindPropertyRelative("difficulty").floatValue = difficulty;
            elem.FindPropertyRelative("illustration").objectReferenceValue = LoadSprite(spritePath);
        }

        private static GameObject CreateImage(string name, Transform parent, Sprite sprite, Color color, Vector2 size)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = size;
            Image img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            return go;
        }

        private static Text CreateText(string name, Transform parent, Font font, string content, int size, FontStyle style, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            Text txt = go.GetComponent<Text>();
            txt.font = font;
            txt.text = content;
            txt.fontSize = size;
            txt.fontStyle = style;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.color = color;
            return txt;
        }

        private static void AnchorBottomCenter(RectTransform rt, Vector2 pos)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
        }

        private static Texture2D LoadTex(string fileName) => AssetDatabase.LoadAssetAtPath<Texture2D>($"{TexDir}/{fileName}");
        private static Texture2D LoadTexFromPath(string path) => AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        private static Sprite LoadSprite(string path) => AssetDatabase.LoadAssetAtPath<Sprite>(path);
        private static AudioClip LoadAudio(string path) => AssetDatabase.LoadAssetAtPath<AudioClip>(path);

        private static void WireSerialized(Object target, System.Action<SerializedObject> configure)
        {
            SerializedObject so = new SerializedObject(target);
            configure(so);
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}

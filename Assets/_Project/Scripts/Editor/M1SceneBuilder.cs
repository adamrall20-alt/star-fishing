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

namespace StarFishing.Editor
{
    public static class M1SceneBuilder
    {
        // Style Guide Palette (VISUAL_STYLE_GUIDE.md)
        private static readonly Color InkBrown = new Color(0.29f, 0.21f, 0.18f, 1f);         // #4A352E
        private static readonly Color CocoaWood = new Color(0.49f, 0.34f, 0.26f, 1f);        // #7D5642
        private static readonly Color PlankWood = new Color(0.65f, 0.46f, 0.33f, 1f);
        private static readonly Color KnitCream = new Color(0.90f, 0.83f, 0.72f, 1f);        // #E6D3B8
        private static readonly Color CloudCream = new Color(1.00f, 0.98f, 0.90f, 1f);       // #FFF9E6
        private static readonly Color Terracotta = new Color(0.79f, 0.36f, 0.28f, 1f);       // #C95B48
        private static readonly Color MeadowMoss = new Color(0.43f, 0.62f, 0.37f, 1f);       // #6E9E5E
        private static readonly Color DeepLeaf = new Color(0.24f, 0.39f, 0.27f, 1f);         // #3D6344
        private static readonly Color CliffSoil = new Color(0.47f, 0.35f, 0.28f, 1f);
        private static readonly Color CobbleStone = new Color(0.74f, 0.70f, 0.76f, 1f);
        private static readonly Color BlossomPink = new Color(1.00f, 0.64f, 0.80f, 1f);
        private static readonly Color BerryPink = new Color(1.00f, 0.43f, 0.71f, 1f);        // #FF6EB4
        private static readonly Color MintTeal = new Color(0.32f, 0.82f, 0.72f, 1f);         // #52D1B8
        private static readonly Color StarbitGold = new Color(1.00f, 0.83f, 0.28f, 1f);      // #FFD447
        private static readonly Color WarmAmber = new Color(0.97f, 0.73f, 0.33f, 1f);        // #F7B955
        private static readonly Color SkinPeach = new Color(1.00f, 0.86f, 0.76f, 1f);
        private static readonly Color RosyCheek = new Color(1.00f, 0.57f, 0.64f, 1f);
        private static readonly Color DenimBlue = new Color(0.33f, 0.48f, 0.66f, 1f);
        private static readonly Color CloudLavender = new Color(0.84f, 0.73f, 0.96f, 1f);
        private static readonly Color CloudPeach = new Color(1.00f, 0.80f, 0.86f, 1f);

        private const string MatDir = "Assets/_Project/Art/Materials";

        [MenuItem("Star Fishing/Build M0 & M1 3D World_Beta Scene")]
        public static void BuildAll()
        {
            EnsureFolder(MatDir);
            ConfigureBuildSettings();
            Configure3DURPRenderer();
            ConfigureAllSprites();
            ConfigureGlobalBloom();
            BuildWorldBeta3DScene();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[M1SceneBuilder] Successfully configured 3D URP and built walkable 3D World_Beta.unity.");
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
                SerializedProperty defIdx = so.FindProperty("m_DefaultRendererIndex");
                if (defIdx != null) defIdx.intValue = 0;
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(urpAsset);
            }
        }

        private static void ConfigureAllSprites()
        {
            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/_Project/Art" });
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) continue;

                bool changed = false;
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

                if (changed) importer.SaveAndReimport();
            }
        }

        private static void ConfigureGlobalBloom()
        {
            const string profilePath = "Assets/Settings/DefaultVolumeProfile.asset";
            VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(profilePath);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, profilePath);
            }

            if (!profile.TryGet(out Bloom bloom))
            {
                bloom = profile.Add<Bloom>(true);
            }
            bloom.active = true;
            bloom.threshold.overrideState = true;
            bloom.threshold.value = 0.85f;
            bloom.intensity.overrideState = true;
            bloom.intensity.value = 0.45f;
            bloom.scatter.overrideState = true;
            bloom.scatter.value = 0.65f;
            EditorUtility.SetDirty(profile);
        }

        private static void BuildWorldBeta3DScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // 1. Skybox & Cozy Twilight Lighting
            Material skyMat = CreateShaderMaterial("Mat_StarlightTwilightSky", "StarFishing/StarlightTwilightSky");
            RenderSettings.skybox = skyMat;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.56f, 0.42f, 0.86f, 1f);
            RenderSettings.ambientEquatorColor = new Color(0.92f, 0.56f, 0.78f, 1f);
            RenderSettings.ambientGroundColor = new Color(0.26f, 0.24f, 0.40f, 1f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.62f, 0.42f, 0.78f, 1f);
            RenderSettings.fogStartDistance = 28f;
            RenderSettings.fogEndDistance = 85f;

            GameObject sunGo = new GameObject("TwilightMoonLight");
            sunGo.transform.rotation = Quaternion.Euler(42f, -35f, 0f);
            Light sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(0.96f, 0.88f, 1.00f, 1f);
            sun.intensity = 1.15f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.45f;

            // Global Bloom Volume
            GameObject volGo = new GameObject("Global Volume");
            Volume vol = volGo.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.sharedProfile = AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/Settings/DefaultVolumeProfile.asset");

            // 2. Materials
            Material matGrass = CreateLitMaterial("Mat_MeadowMoss", MeadowMoss, 0.15f);
            Material matDeepLeaf = CreateLitMaterial("Mat_DeepLeaf", DeepLeaf, 0.15f);
            Material matSoil = CreateLitMaterial("Mat_CliffSoil", CliffSoil, 0.10f);
            Material matWood = CreateLitMaterial("Mat_CocoaWood", CocoaWood, 0.20f);
            Material matPlank = CreateLitMaterial("Mat_PierPlank", PlankWood, 0.20f);
            Material matCobble = CreateLitMaterial("Mat_Cobblestone", CobbleStone, 0.18f);
            Material matCream = CreateLitMaterial("Mat_KnitCream", KnitCream, 0.12f);
            Material matTerracotta = CreateLitMaterial("Mat_Terracotta", Terracotta, 0.18f);
            Material matBlossom = CreateLitMaterial("Mat_BlossomPink", BlossomPink, 0.18f);
            Material matGoldGlow = CreateLitMaterial("Mat_LanternGlow", WarmAmber, 0.3f, WarmAmber * 2.2f);
            Material matStarRing = CreateLitMaterial("Mat_StarLedgeRing", StarbitGold, 0.2f, StarbitGold * 1.8f);
            Material matCloudLav = CreateLitMaterial("Mat_CloudLavender", CloudLavender, 0.05f, CloudLavender * 0.25f);
            Material matCloudPeach = CreateLitMaterial("Mat_CloudPeach", CloudPeach, 0.05f, CloudPeach * 0.25f);
            Material matWater = CreateShaderMaterial("Mat_StarryWater3D", "StarFishing/StarryWater3D");

            // 3. Expansive 3D Starry Water
            GameObject waterGo = CreatePrimitive("StarryWater3D", PrimitiveType.Plane, null, new Vector3(12f, 0f, 0f), Vector3.zero, new Vector3(14f, 1f, 14f), matWater, false);
            waterGo.isStatic = false;

            // 4. Walkable Starlight Pier Island & Wooden Pier
            GameObject worldRoot = new GameObject("StarlightPier_3DWorld");
            BuildIslandAndPier(worldRoot.transform, matGrass, matSoil, matCobble, matWood, matPlank, matGoldGlow, matStarRing);
            BuildLandmarksAndTrees(worldRoot.transform, matCream, matTerracotta, matWood, matGoldGlow, matBlossom, matGrass, matDeepLeaf, matCloudLav, matCloudPeach);

            // 5. Fishing Spot Trigger at Pier Tip
            GameObject spotGo = new GameObject("FishingSpot_PierTip");
            spotGo.transform.SetParent(worldRoot.transform, false);
            spotGo.transform.position = new Vector3(9.4f, 0.65f, 0f);
            FishingSpotTrigger spotTrigger = spotGo.AddComponent<FishingSpotTrigger>();

            GameObject castFace = new GameObject("CastFaceTarget");
            castFace.transform.SetParent(spotGo.transform, false);
            castFace.transform.position = new Vector3(16.0f, 0.05f, 0f);

            GameObject waterMin = new GameObject("WaterCastMinPoint");
            waterMin.transform.SetParent(spotGo.transform, false);
            waterMin.transform.position = new Vector3(13.0f, 0.06f, 0f);

            GameObject waterMax = new GameObject("WaterCastMaxPoint");
            waterMax.transform.SetParent(spotGo.transform, false);
            waterMax.transform.position = new Vector3(19.5f, 0.06f, 0f);

            WireSerialized(spotTrigger, so =>
            {
                so.FindProperty("spotName").stringValue = "Starlight Pier Tip";
                so.FindProperty("castFaceTarget").objectReferenceValue = castFace.transform;
                so.FindProperty("waterCastMinPoint").objectReferenceValue = waterMin.transform;
                so.FindProperty("waterCastMaxPoint").objectReferenceValue = waterMax.transform;
                so.FindProperty("interactionRadius").floatValue = 2.8f;
            });

            // 6. 3D Chibi Star-Angler Player Character + Lantern Rod
            var playerRig = BuildStarAngler3D(matCream, matTerracotta, matWood, matGoldGlow);

            // 7. Fishing System (3D LineRenderer + 3D Bobber + Audio + StateMachine)
            GameObject fishingRoot = new GameObject("FishingSystem");
            LineRenderer lr = fishingRoot.AddComponent<LineRenderer>();
            lr.startWidth = 0.05f;
            lr.endWidth = 0.03f;
            lr.useWorldSpace = true;
            lr.material = new Material(Shader.Find("Sprites/Default"));
            lr.startColor = new Color(1.00f, 0.95f, 0.70f, 0.95f);
            lr.endColor = new Color(0.99f, 0.91f, 0.71f, 0.85f);

            GameObject bobberGo = CreatePrimitive("StarBobber3D", PrimitiveType.Sphere, fishingRoot.transform, Vector3.zero, Vector3.zero, Vector3.one * 0.36f, matStarRing, false);
            GameObject bobberLightGo = new GameObject("BobberLight");
            bobberLightGo.transform.SetParent(bobberGo.transform, false);
            bobberLightGo.transform.localPosition = new Vector3(0f, 0.4f, 0f);
            Light bobberLight = bobberLightGo.AddComponent<Light>();
            bobberLight.type = LightType.Point;
            bobberLight.color = StarbitGold;
            bobberLight.intensity = 2.8f;
            bobberLight.range = 5.0f;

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
                so.FindProperty("waterCastMinPoint").objectReferenceValue = waterMin.transform;
                so.FindProperty("waterCastMaxPoint").objectReferenceValue = waterMax.transform;

                SerializedProperty poolProp = so.FindProperty("catchPool");
                poolProp.arraySize = 4;
                SetCatchElement(poolProp.GetArrayElementAtIndex(0), "twinkle_minnow", "Twinkle Minnow", StarRarity.Common, FishAIPattern.LazyDrifter, 0.25f, 1.15f, 25, 52f, 0.85f, "Assets/_Project/Art/Catches/catch_twinkle_minnow.png");
                SetCatchElement(poolProp.GetArrayElementAtIndex(1), "ribbon_koi", "Ribbon Koi", StarRarity.Uncommon, FishAIPattern.ZigZagDart, 0.90f, 2.60f, 65, 28f, 1.00f, "Assets/_Project/Art/Catches/catch_ribbon_koi.png");
                SetCatchElement(poolProp.GetArrayElementAtIndex(2), "crescent_owl", "Crescent Owl", StarRarity.Rare, FishAIPattern.GravityPulse, 1.60f, 4.20f, 165, 14f, 1.12f, "Assets/_Project/Art/Catches/catch_crescent_owl.png");
                SetCatchElement(poolProp.GetArrayElementAtIndex(3), "sunken_crown_ray", "Sunken Crown Ray", StarRarity.Mythic, FishAIPattern.ShootingStarDash, 4.50f, 11.50f, 450, 6f, 1.25f, "Assets/_Project/Art/Catches/catch_sunken_crown_ray.png");
            });

            // Wire PlayerController3D to FSM & FishingSpotTrigger
            WireSerialized(playerRig.controller, so =>
            {
                so.FindProperty("fishingStateMachine").objectReferenceValue = fsm;
                so.FindProperty("anglerAnimator").objectReferenceValue = playerRig.animator;
                SerializedProperty spotsProp = so.FindProperty("fishingSpots");
                spotsProp.arraySize = 1;
                spotsProp.GetArrayElementAtIndex(0).objectReferenceValue = spotTrigger;
            });

            // 8. Classic Animal Crossing 3/4 Follow Camera
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.position = playerRig.root.transform.position + new Vector3(-2.0f, 8.2f, -10.5f);
            camGo.transform.LookAt(playerRig.root.transform.position + new Vector3(0.4f, 1.0f, 0.5f));
            Camera cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = 42f;
            cam.nearClipPlane = 0.2f;
            cam.farClipPlane = 160f;
            camGo.AddComponent<AudioListener>();
            UniversalAdditionalCameraData urpCam = camGo.AddComponent<UniversalAdditionalCameraData>();
            urpCam.renderPostProcessing = true;

            CozyFollowCamera3D followCam = camGo.AddComponent<CozyFollowCamera3D>();
            WireSerialized(followCam, so =>
            {
                so.FindProperty("target").objectReferenceValue = playerRig.root.transform;
                so.FindProperty("fishingStateMachine").objectReferenceValue = fsm;
            });

            // 9. EventSystem + Cloudy Animal Crossing HUD Canvas
            GameObject esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<InputSystemUIInputModule>();
            BuildM1Canvas(fsm);

            EditorSceneManager.SaveScene(scene, "Assets/_Project/Scenes/World_Beta.unity");
        }

        private static void BuildIslandAndPier(
            Transform parent,
            Material matGrass,
            Material matSoil,
            Material matCobble,
            Material matWood,
            Material matPlank,
            Material matGoldGlow,
            Material matStarRing)
        {
            // Main walkable grassy island top (top surface at y = 0.6)
            CreatePrimitive("IslandGrassTop", PrimitiveType.Cube, parent, new Vector3(-4.5f, 0.35f, 0f), Vector3.zero, new Vector3(13.5f, 0.5f, 14.5f), matGrass, true);
            // Cozy cliff skirt dipping into water
            CreatePrimitive("IslandCliffBase", PrimitiveType.Cube, parent, new Vector3(-4.5f, -0.35f, 0f), Vector3.zero, new Vector3(14.0f, 1.1f, 15.0f), matSoil, false);

            // Soft rounded grass hills around the back/edges for diorama silhouette
            CreatePrimitive("GrassMoundNW", PrimitiveType.Sphere, parent, new Vector3(-8.5f, 0.4f, 5.2f), Vector3.zero, new Vector3(6.5f, 1.6f, 6.0f), matGrass, false);
            CreatePrimitive("GrassMoundSW", PrimitiveType.Sphere, parent, new Vector3(-8.8f, 0.35f, -5.0f), Vector3.zero, new Vector3(6.0f, 1.4f, 5.8f), matGrass, false);

            // Cobblestone Town Plaza & Stepping Stones to Pier
            for (int i = 0; i < 6; i++)
            {
                float x = -3.8f + i * 1.05f;
                float zOff = (i % 2 == 0) ? 0.12f : -0.12f;
                CreatePrimitive($"CobblePath_{i}", PrimitiveType.Cylinder, parent, new Vector3(x, 0.61f, zOff), Vector3.zero, new Vector3(1.1f, 0.03f, 1.1f), matCobble, false);
            }
            CreatePrimitive("PlazaCircle", PrimitiveType.Cylinder, parent, new Vector3(-3.6f, 0.605f, 0f), Vector3.zero, new Vector3(4.2f, 0.03f, 4.2f), matCobble, false);

            // Walkable Wooden Pier Collider (seamless step from island y=0.6 to pier y=0.65)
            CreatePrimitive("PierWalkCollider", PrimitiveType.Cube, parent, new Vector3(6.2f, 0.40f, 0f), Vector3.zero, new Vector3(9.4f, 0.5f, 3.8f), matPlank, true);

            // Individual stylized pier planks for cozy visual detail
            for (int i = 0; i < 15; i++)
            {
                float px = 1.9f + i * 0.60f;
                CreatePrimitive($"PierPlank_{i}", PrimitiveType.Cube, parent, new Vector3(px, 0.66f, 0f), new Vector3(0f, (i % 3 - 1) * 0.8f, 0f), new Vector3(0.52f, 0.08f, 3.9f), matPlank, false);
            }

            // Chunky Pier Pilings
            float[] postXs = { 2.4f, 5.8f, 9.8f };
            foreach (float px in postXs)
            {
                CreatePrimitive($"PierPostL_{px}", PrimitiveType.Cylinder, parent, new Vector3(px, 0.4f, 1.85f), Vector3.zero, new Vector3(0.36f, 1.25f, 0.36f), matWood, false);
                CreatePrimitive($"PierPostR_{px}", PrimitiveType.Cylinder, parent, new Vector3(px, 0.4f, -1.85f), Vector3.zero, new Vector3(0.36f, 1.25f, 0.36f), matWood, false);
            }

            // Glowing Pier Lantern Post
            GameObject lanternPost = new GameObject("PierLanternPost");
            lanternPost.transform.SetParent(parent, false);
            lanternPost.transform.position = new Vector3(5.8f, 0.65f, 1.85f);
            CreatePrimitive("PostShaft", PrimitiveType.Cylinder, lanternPost.transform, new Vector3(0f, 1.5f, 0f), Vector3.zero, new Vector3(0.18f, 1.5f, 0.18f), matWood, false);
            CreatePrimitive("PostArm", PrimitiveType.Cube, lanternPost.transform, new Vector3(0f, 2.85f, -0.35f), Vector3.zero, new Vector3(0.14f, 0.14f, 0.85f), matWood, false);
            CreatePrimitive("LanternOrb", PrimitiveType.Sphere, lanternPost.transform, new Vector3(0f, 2.50f, -0.68f), Vector3.zero, Vector3.one * 0.42f, matGoldGlow, false);
            GameObject postLightGo = new GameObject("PierLanternLight");
            postLightGo.transform.SetParent(lanternPost.transform, false);
            postLightGo.transform.localPosition = new Vector3(0f, 2.45f, -0.68f);
            Light postLight = postLightGo.AddComponent<Light>();
            postLight.type = LightType.Point;
            postLight.color = WarmAmber;
            postLight.intensity = 5.5f;
            postLight.range = 10.5f;

            // Glowing Star-Ledge Ring at Pier Tip so the player sees where to stand & fish!
            CreatePrimitive("FishingLedgeRing", PrimitiveType.Cylinder, parent, new Vector3(9.4f, 0.71f, 0f), Vector3.zero, new Vector3(1.8f, 0.02f, 1.8f), matStarRing, false);

            // Invisible Guard Colliders so player stays safely on the island and pier
            CreateInvisibleWall(parent, "Wall_West", new Vector3(-11.2f, 1.8f, 0f), new Vector3(0.6f, 3.0f, 15.5f));
            CreateInvisibleWall(parent, "Wall_NorthIsland", new Vector3(-4.5f, 1.8f, 7.2f), new Vector3(13.8f, 3.0f, 0.6f));
            CreateInvisibleWall(parent, "Wall_SouthIsland", new Vector3(-4.5f, 1.8f, -7.2f), new Vector3(13.8f, 3.0f, 0.6f));
            CreateInvisibleWall(parent, "Wall_EastNorth", new Vector3(2.25f, 1.8f, 4.7f), new Vector3(0.6f, 3.0f, 5.4f));
            CreateInvisibleWall(parent, "Wall_EastSouth", new Vector3(2.25f, 1.8f, -4.7f), new Vector3(0.6f, 3.0f, 5.4f));
            CreateInvisibleWall(parent, "Wall_PierNorth", new Vector3(6.2f, 1.8f, 2.05f), new Vector3(9.4f, 3.0f, 0.4f));
            CreateInvisibleWall(parent, "Wall_PierSouth", new Vector3(6.2f, 1.8f, -2.05f), new Vector3(9.4f, 3.0f, 0.4f));
            CreateInvisibleWall(parent, "Wall_PierTip", new Vector3(10.85f, 1.8f, 0f), new Vector3(0.4f, 3.0f, 4.4f));
        }

        private static void BuildLandmarksAndTrees(
            Transform parent,
            Material matCream,
            Material matTerracotta,
            Material matWood,
            Material matGoldGlow,
            Material matBlossom,
            Material matGrass,
            Material matDeepLeaf,
            Material matCloudLav,
            Material matCloudPeach)
        {
            // 1. Striped Red-and-Cream Lighthouse (NW Bluff)
            GameObject lh = new GameObject("StarlightLighthouse");
            lh.transform.SetParent(parent, false);
            lh.transform.position = new Vector3(-6.2f, 0.6f, 4.8f);
            CreatePrimitive("LH_Base", PrimitiveType.Cylinder, lh.transform, new Vector3(0f, 0.6f, 0f), Vector3.zero, new Vector3(2.3f, 0.6f, 2.3f), matCream, true);
            CreatePrimitive("LH_Stripe1", PrimitiveType.Cylinder, lh.transform, new Vector3(0f, 1.6f, 0f), Vector3.zero, new Vector3(2.05f, 0.5f, 2.05f), matTerracotta, false);
            CreatePrimitive("LH_Stripe2", PrimitiveType.Cylinder, lh.transform, new Vector3(0f, 2.6f, 0f), Vector3.zero, new Vector3(1.85f, 0.5f, 1.85f), matCream, false);
            CreatePrimitive("LH_Stripe3", PrimitiveType.Cylinder, lh.transform, new Vector3(0f, 3.55f, 0f), Vector3.zero, new Vector3(1.65f, 0.45f, 1.65f), matTerracotta, false);
            CreatePrimitive("LH_Gallery", PrimitiveType.Cylinder, lh.transform, new Vector3(0f, 4.15f, 0f), Vector3.zero, new Vector3(2.15f, 0.16f, 2.15f), matWood, false);
            CreatePrimitive("LH_BeaconGlass", PrimitiveType.Cylinder, lh.transform, new Vector3(0f, 4.75f, 0f), Vector3.zero, new Vector3(1.25f, 0.48f, 1.25f), matGoldGlow, false);
            CreatePrimitive("LH_Roof", PrimitiveType.Sphere, lh.transform, new Vector3(0f, 5.35f, 0f), Vector3.zero, new Vector3(1.75f, 1.25f, 1.75f), matTerracotta, false);
            GameObject lhLightGo = new GameObject("LighthouseLight");
            lhLightGo.transform.SetParent(lh.transform, false);
            lhLightGo.transform.localPosition = new Vector3(0f, 4.8f, 0f);
            Light lhLight = lhLightGo.AddComponent<Light>();
            lhLight.type = LightType.Point;
            lhLight.color = WarmAmber;
            lhLight.intensity = 7.5f;
            lhLight.range = 16f;

            // 2. Pip's Cozy Observatory Dome (SW Corner)
            GameObject obs = new GameObject("PipsObservatory");
            obs.transform.SetParent(parent, false);
            obs.transform.position = new Vector3(-7.2f, 0.6f, -4.4f);
            CreatePrimitive("Obs_Wall", PrimitiveType.Cylinder, obs.transform, new Vector3(0f, 1.1f, 0f), Vector3.zero, new Vector3(3.4f, 1.1f, 3.4f), matCream, true);
            CreatePrimitive("Obs_Dome", PrimitiveType.Sphere, obs.transform, new Vector3(0f, 2.2f, 0f), Vector3.zero, new Vector3(3.5f, 2.6f, 3.5f), matWood, false);
            CreatePrimitive("Obs_Door", PrimitiveType.Cube, obs.transform, new Vector3(1.55f, 0.85f, 0.4f), new Vector3(0f, 15f, 0f), new Vector3(0.4f, 1.5f, 0.95f), matTerracotta, false);
            CreatePrimitive("Obs_Window", PrimitiveType.Sphere, obs.transform, new Vector3(1.45f, 1.25f, -0.8f), Vector3.zero, new Vector3(0.45f, 0.65f, 0.65f), matGoldGlow, false);

            // 3. Pink Star-Blossom Trees
            BuildBlossomTree(parent, "StarBlossomTree_A", new Vector3(-2.0f, 0.6f, 4.6f), 1.15f, matWood, matBlossom);
            BuildBlossomTree(parent, "StarBlossomTree_B", new Vector3(-2.6f, 0.6f, -4.8f), 0.95f, matWood, matBlossom);

            // 4. Plump Pine Trees
            BuildPineTree(parent, "PineTree_1", new Vector3(-9.2f, 0.6f, 1.5f), 1.1f, matWood, matGrass, matDeepLeaf);
            BuildPineTree(parent, "PineTree_2", new Vector3(-9.5f, 0.6f, -1.8f), 0.95f, matWood, matGrass, matDeepLeaf);
            BuildPineTree(parent, "PineTree_3", new Vector3(0.2f, 0.6f, 5.2f), 0.85f, matWood, matGrass, matDeepLeaf);
            BuildPineTree(parent, "PineTree_4", new Vector3(0.1f, 0.6f, -5.0f), 0.90f, matWood, matGrass, matDeepLeaf);

            // 5. Cozy Details (Stump, Bench, Daisies)
            CreatePrimitive("MossyStump", PrimitiveType.Cylinder, parent, new Vector3(-0.2f, 0.85f, -2.5f), Vector3.zero, new Vector3(0.85f, 0.30f, 0.85f), matWood, true);
            CreatePrimitive("PierBenchSeat", PrimitiveType.Cube, parent, new Vector3(-1.2f, 1.0f, 2.7f), new Vector3(0f, -18f, 0f), new Vector3(1.6f, 0.18f, 0.65f), matWood, true);

            Vector3[] daisySpots =
            {
                new Vector3(-1.0f, 0.65f, 2.0f), new Vector3(-0.5f, 0.65f, 3.3f),
                new Vector3(-3.2f, 0.65f, -2.8f), new Vector3(0.4f, 0.65f, -2.8f),
                new Vector3(-5.0f, 0.65f, 1.8f), new Vector3(-4.2f, 0.65f, -3.5f)
            };
            for (int i = 0; i < daisySpots.Length; i++)
            {
                CreatePrimitive($"Daisy_{i}", PrimitiveType.Sphere, parent, daisySpots[i], Vector3.zero, new Vector3(0.28f, 0.12f, 0.28f), matCream, false);
                CreatePrimitive($"DaisyCore_{i}", PrimitiveType.Sphere, parent, daisySpots[i] + new Vector3(0f, 0.05f, 0f), Vector3.zero, new Vector3(0.12f, 0.08f, 0.12f), matGoldGlow, false);
            }

            // 6. Pillowy 3D Clouds Floating Over the Twilight Horizon
            BuildCloudCluster(parent, "Cloud_1", new Vector3(24f, 9.5f, 12f), 1.4f, matCloudLav);
            BuildCloudCluster(parent, "Cloud_2", new Vector3(30f, 6.5f, -6f), 1.7f, matCloudPeach);
            BuildCloudCluster(parent, "Cloud_3", new Vector3(20f, 11.0f, -15f), 1.25f, matCloudLav);
            BuildCloudCluster(parent, "Cloud_4", new Vector3(10f, 12.5f, 18f), 1.5f, matCloudPeach);
        }

        private static void BuildBlossomTree(Transform parent, string name, Vector3 pos, float scale, Material matWood, Material matBlossom)
        {
            GameObject tree = new GameObject(name);
            tree.transform.SetParent(parent, false);
            tree.transform.position = pos;
            tree.transform.localScale = Vector3.one * scale;
            CreatePrimitive("Trunk", PrimitiveType.Cylinder, tree.transform, new Vector3(0f, 1.0f, 0f), Vector3.zero, new Vector3(0.55f, 1.0f, 0.55f), matWood, true);
            CreatePrimitive("CanopyCenter", PrimitiveType.Sphere, tree.transform, new Vector3(0f, 2.5f, 0f), Vector3.zero, new Vector3(2.3f, 1.9f, 2.3f), matBlossom, false);
            CreatePrimitive("CanopyPuff1", PrimitiveType.Sphere, tree.transform, new Vector3(0.85f, 2.2f, 0.4f), Vector3.zero, new Vector3(1.5f, 1.35f, 1.5f), matBlossom, false);
            CreatePrimitive("CanopyPuff2", PrimitiveType.Sphere, tree.transform, new Vector3(-0.8f, 2.25f, -0.35f), Vector3.zero, new Vector3(1.6f, 1.4f, 1.6f), matBlossom, false);
        }

        private static void BuildPineTree(Transform parent, string name, Vector3 pos, float scale, Material matWood, Material matGrass, Material matDeepLeaf)
        {
            GameObject tree = new GameObject(name);
            tree.transform.SetParent(parent, false);
            tree.transform.position = pos;
            tree.transform.localScale = Vector3.one * scale;
            CreatePrimitive("Trunk", PrimitiveType.Cylinder, tree.transform, new Vector3(0f, 0.7f, 0f), Vector3.zero, new Vector3(0.45f, 0.7f, 0.45f), matWood, true);
            CreatePrimitive("Tier1", PrimitiveType.Sphere, tree.transform, new Vector3(0f, 1.65f, 0f), Vector3.zero, new Vector3(2.1f, 1.3f, 2.1f), matDeepLeaf, false);
            CreatePrimitive("Tier2", PrimitiveType.Sphere, tree.transform, new Vector3(0f, 2.55f, 0f), Vector3.zero, new Vector3(1.6f, 1.2f, 1.6f), matGrass, false);
            CreatePrimitive("Tier3", PrimitiveType.Sphere, tree.transform, new Vector3(0f, 3.35f, 0f), Vector3.zero, new Vector3(1.0f, 1.0f, 1.0f), matGrass, false);
        }

        private static void BuildCloudCluster(Transform parent, string name, Vector3 pos, float scale, Material matCloud)
        {
            GameObject cloud = new GameObject(name);
            cloud.transform.SetParent(parent, false);
            cloud.transform.position = pos;
            cloud.transform.localScale = Vector3.one * scale;
            CreatePrimitive("C1", PrimitiveType.Sphere, cloud.transform, Vector3.zero, Vector3.zero, new Vector3(3.6f, 1.7f, 2.4f), matCloud, false);
            CreatePrimitive("C2", PrimitiveType.Sphere, cloud.transform, new Vector3(-1.5f, -0.15f, 0.4f), Vector3.zero, new Vector3(2.4f, 1.3f, 1.9f), matCloud, false);
            CreatePrimitive("C3", PrimitiveType.Sphere, cloud.transform, new Vector3(1.6f, -0.1f, -0.3f), Vector3.zero, new Vector3(2.5f, 1.35f, 2.0f), matCloud, false);
        }

        private struct StarAnglerRig
        {
            public GameObject root;
            public PlayerController3D controller;
            public StarAnglerAnimator animator;
            public Transform rodTip;
        }

        private static StarAnglerRig BuildStarAngler3D(Material matCream, Material matTerracotta, Material matWood, Material matGoldGlow)
        {
            Material matSkin = CreateLitMaterial("Mat_ChibiSkin", SkinPeach, 0.12f);
            Material matHair = CreateLitMaterial("Mat_ChibiHair", InkBrown, 0.15f);
            Material matCheek = CreateLitMaterial("Mat_ChibiCheek", RosyCheek, 0.10f);
            Material matDenim = CreateLitMaterial("Mat_ChibiDenim", DenimBlue, 0.15f);
            Material matCoat = CreateLitMaterial("Mat_ChibiCoat", new Color(0.68f, 0.51f, 0.36f, 1f), 0.12f);

            GameObject root = new GameObject("Player_StarAngler");
            root.transform.position = new Vector3(-1.2f, 0.65f, 0f);
            root.transform.rotation = Quaternion.Euler(0f, 90f, 0f); // Facing east down the wooden pier!

            CharacterController cc = root.AddComponent<CharacterController>();
            cc.center = new Vector3(0f, 0.85f, 0f);
            cc.radius = 0.45f;
            cc.height = 1.7f;

            PlayerController3D controller = root.AddComponent<PlayerController3D>();
            StarAnglerAnimator anim = root.AddComponent<StarAnglerAnimator>();

            GameObject body = new GameObject("ChibiBody");
            body.transform.SetParent(root.transform, false);

            // Chibi Legs & Chunky Boots
            GameObject leftLeg = new GameObject("LeftLegPivot");
            leftLeg.transform.SetParent(body.transform, false);
            leftLeg.transform.localPosition = new Vector3(-0.18f, 0.45f, 0f);
            CreatePrimitive("PantL", PrimitiveType.Capsule, leftLeg.transform, new Vector3(0f, -0.18f, 0f), Vector3.zero, new Vector3(0.24f, 0.22f, 0.24f), matDenim, false);
            CreatePrimitive("BootL", PrimitiveType.Sphere, leftLeg.transform, new Vector3(0f, -0.36f, 0.05f), Vector3.zero, new Vector3(0.27f, 0.18f, 0.34f), matWood, false);

            GameObject rightLeg = new GameObject("RightLegPivot");
            rightLeg.transform.SetParent(body.transform, false);
            rightLeg.transform.localPosition = new Vector3(0.18f, 0.45f, 0f);
            CreatePrimitive("PantR", PrimitiveType.Capsule, rightLeg.transform, new Vector3(0f, -0.18f, 0f), Vector3.zero, new Vector3(0.24f, 0.22f, 0.24f), matDenim, false);
            CreatePrimitive("BootR", PrimitiveType.Sphere, rightLeg.transform, new Vector3(0f, -0.36f, 0.05f), Vector3.zero, new Vector3(0.27f, 0.18f, 0.34f), matWood, false);

            // Puffy Cozy Coat Torso + Satchel
            CreatePrimitive("CoatTorso", PrimitiveType.Sphere, body.transform, new Vector3(0f, 0.78f, 0f), Vector3.zero, new Vector3(0.72f, 0.74f, 0.62f), matCoat, false);
            CreatePrimitive("Satchel", PrimitiveType.Cube, body.transform, new Vector3(-0.34f, 0.68f, -0.05f), new Vector3(0f, 0f, 12f), new Vector3(0.18f, 0.26f, 0.30f), matWood, false);

            // Terracotta Knit Scarf + Tail
            CreatePrimitive("ScarfRing", PrimitiveType.Cylinder, body.transform, new Vector3(0f, 1.10f, 0f), Vector3.zero, new Vector3(0.58f, 0.11f, 0.58f), matTerracotta, false);
            CreatePrimitive("ScarfTail", PrimitiveType.Cube, body.transform, new Vector3(-0.18f, 0.94f, -0.34f), new Vector3(22f, 0f, 10f), new Vector3(0.20f, 0.40f, 0.10f), matTerracotta, false);

            // Big Cute Chibi Head + Face + Pom-Pom Beanie
            CreatePrimitive("Head", PrimitiveType.Sphere, body.transform, new Vector3(0f, 1.54f, 0f), Vector3.zero, new Vector3(0.84f, 0.78f, 0.80f), matSkin, false);
            CreatePrimitive("HairBack", PrimitiveType.Sphere, body.transform, new Vector3(0f, 1.58f, -0.08f), Vector3.zero, new Vector3(0.86f, 0.76f, 0.78f), matHair, false);
            // Eyes & Rosy Cheeks
            CreatePrimitive("EyeL", PrimitiveType.Sphere, body.transform, new Vector3(-0.16f, 1.52f, 0.38f), Vector3.zero, new Vector3(0.09f, 0.12f, 0.06f), matHair, false);
            CreatePrimitive("EyeR", PrimitiveType.Sphere, body.transform, new Vector3(0.16f, 1.52f, 0.38f), Vector3.zero, new Vector3(0.09f, 0.12f, 0.06f), matHair, false);
            CreatePrimitive("CheekL", PrimitiveType.Sphere, body.transform, new Vector3(-0.26f, 1.43f, 0.35f), Vector3.zero, new Vector3(0.13f, 0.08f, 0.05f), matCheek, false);
            CreatePrimitive("CheekR", PrimitiveType.Sphere, body.transform, new Vector3(0.26f, 1.43f, 0.35f), Vector3.zero, new Vector3(0.13f, 0.08f, 0.05f), matCheek, false);
            // Cream Ribbed Beanie + Pom-Pom
            CreatePrimitive("BeanieBrim", PrimitiveType.Cylinder, body.transform, new Vector3(0f, 1.82f, -0.04f), new Vector3(-12f, 0f, 0f), new Vector3(0.88f, 0.16f, 0.88f), matCream, false);
            CreatePrimitive("BeanieCrown", PrimitiveType.Sphere, body.transform, new Vector3(0f, 1.96f, -0.08f), Vector3.zero, new Vector3(0.82f, 0.56f, 0.82f), matCream, false);
            CreatePrimitive("BeaniePom", PrimitiveType.Sphere, body.transform, new Vector3(0f, 2.28f, -0.14f), Vector3.zero, Vector3.one * 0.28f, matCream, false);

            // Articulated Arms
            GameObject leftArm = new GameObject("LeftArmPivot");
            leftArm.transform.SetParent(body.transform, false);
            leftArm.transform.localPosition = new Vector3(-0.38f, 0.96f, 0f);
            CreatePrimitive("SleeveL", PrimitiveType.Capsule, leftArm.transform, new Vector3(0f, -0.18f, 0f), Vector3.zero, new Vector3(0.22f, 0.24f, 0.22f), matCoat, false);
            CreatePrimitive("HandL", PrimitiveType.Sphere, leftArm.transform, new Vector3(0f, -0.36f, 0f), Vector3.zero, Vector3.one * 0.18f, matSkin, false);

            GameObject rightArm = new GameObject("RightArmPivot");
            rightArm.transform.SetParent(body.transform, false);
            rightArm.transform.localPosition = new Vector3(0.38f, 0.96f, 0.06f);
            CreatePrimitive("SleeveR", PrimitiveType.Capsule, rightArm.transform, new Vector3(0f, -0.18f, 0f), Vector3.zero, new Vector3(0.22f, 0.24f, 0.22f), matCoat, false);
            CreatePrimitive("HandR", PrimitiveType.Sphere, rightArm.transform, new Vector3(0f, -0.36f, 0f), Vector3.zero, Vector3.one * 0.18f, matSkin, false);

            // 3D Driftwood Lantern Rod attached to Right Hand
            GameObject rodPivot = new GameObject("RodPivot3D");
            rodPivot.transform.SetParent(rightArm.transform, false);
            rodPivot.transform.localPosition = new Vector3(0f, -0.36f, 0.06f);
            rodPivot.transform.localRotation = Quaternion.Euler(46f, 0f, 0f);

            CreatePrimitive("RodShaft", PrimitiveType.Cylinder, rodPivot.transform, new Vector3(0f, 1.05f, 0f), Vector3.zero, new Vector3(0.065f, 1.15f, 0.065f), matWood, false);
            CreatePrimitive("RodReel", PrimitiveType.Cylinder, rodPivot.transform, new Vector3(0.08f, 0.35f, 0.06f), new Vector3(0f, 0f, 90f), new Vector3(0.18f, 0.09f, 0.18f), matGoldGlow, false);
            CreatePrimitive("RodLantern", PrimitiveType.Sphere, rodPivot.transform, new Vector3(0f, 1.88f, 0.22f), Vector3.zero, new Vector3(0.22f, 0.28f, 0.22f), matGoldGlow, false);

            GameObject rodLightGo = new GameObject("RodLanternLight");
            rodLightGo.transform.SetParent(rodPivot.transform, false);
            rodLightGo.transform.localPosition = new Vector3(0f, 1.88f, 0.22f);
            Light rodLight = rodLightGo.AddComponent<Light>();
            rodLight.type = LightType.Point;
            rodLight.color = WarmAmber;
            rodLight.intensity = 3.2f;
            rodLight.range = 7.5f;

            GameObject rodTip = new GameObject("RodTip");
            rodTip.transform.SetParent(rodPivot.transform, false);
            rodTip.transform.localPosition = new Vector3(0f, 2.22f, 0f);

            WireSerialized(anim, so =>
            {
                so.FindProperty("bodyTransform").objectReferenceValue = body.transform;
                so.FindProperty("leftLegTransform").objectReferenceValue = leftLeg.transform;
                so.FindProperty("rightLegTransform").objectReferenceValue = rightLeg.transform;
                so.FindProperty("leftArmTransform").objectReferenceValue = leftArm.transform;
                so.FindProperty("rightArmTransform").objectReferenceValue = rightArm.transform;
                so.FindProperty("rodPivotTransform").objectReferenceValue = rodPivot.transform;
                so.FindProperty("lanternLight").objectReferenceValue = rodLight;
            });

            return new StarAnglerRig
            {
                root = root,
                controller = controller,
                animator = anim,
                rodTip = rodTip.transform
            };
        }

        private static void BuildM1Canvas(FishingStateMachine fsm)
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

            // Top-Left: Starbits Pill & Location Pill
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

            // Bottom-Center: Dynamic Walk / Cast Prompt Pill
            GameObject idlePrompt = CreateImage("IdlePromptPill", canvasGo.transform, pillSprite, CloudCream, new Vector2(720f, 72f));
            AnchorBottomCenter(idlePrompt.GetComponent<RectTransform>(), new Vector2(0f, 72f));
            Text idlePromptText = CreateText("PromptText", idlePrompt.transform, uiFont, "WASD to Walk Around  •  Go to the Glowing Pier Tip to Fish!", 24, FontStyle.Bold, InkBrown);

            // Bottom-Center: Cast Charge Bar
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

            // Bite Alert '!' Star
            GameObject biteRoot = CreateImage("BiteAlertStar", canvasGo.transform, sparkleSprite, StarbitGold, new Vector2(150f, 150f));
            biteRoot.GetComponent<RectTransform>().anchoredPosition = new Vector2(240f, 70f);
            CreateText("BiteExclamation", biteRoot.transform, uiFont, "!", 72, FontStyle.Bold, InkBrown);

            // Bottom-Center: Horizontal Fisch-Style Reeling Bar + Circular Progress Ring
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

            // Top-Center Toast Banner
            GameObject toastRoot = CreateImage("ToastBanner", canvasGo.transform, pillSprite, CloudCream, new Vector2(540f, 64f));
            RectTransform toastRt = toastRoot.GetComponent<RectTransform>();
            toastRt.anchorMin = toastRt.anchorMax = new Vector2(0.5f, 1f);
            toastRt.pivot = new Vector2(0.5f, 1f);
            toastRt.anchoredPosition = new Vector2(0f, -38f);
            CanvasGroup toastCg = toastRoot.AddComponent<CanvasGroup>();
            Text toastText = CreateText("ToastText", toastRoot.transform, uiFont, "", 25, FontStyle.Bold, InkBrown);

            // Catch Result Popup Overlay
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

            // Wire FishingMinigameUI
            FishingMinigameUI minigameUI = canvasGo.AddComponent<FishingMinigameUI>();
            WireSerialized(minigameUI, so =>
            {
                so.FindProperty("stateMachine").objectReferenceValue = fsm;
                so.FindProperty("idlePromptRoot").objectReferenceValue = idlePrompt;
                so.FindProperty("idlePromptText").objectReferenceValue = idlePromptText;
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

            // Wire CatchResultPopupUI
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

        private static void CreateInvisibleWall(Transform parent, string name, Vector3 pos, Vector3 size)
        {
            GameObject wall = new GameObject(name);
            wall.transform.SetParent(parent, false);
            wall.transform.position = pos;
            BoxCollider bc = wall.AddComponent<BoxCollider>();
            bc.size = size;
        }

        private static Material CreateLitMaterial(string name, Color baseColor, float smoothness, Color? emission = null)
        {
            string path = $"{MatDir}/{name}.mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            Shader litShader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            if (mat == null)
            {
                mat = new Material(litShader);
                AssetDatabase.CreateAsset(mat, path);
            }
            else
            {
                mat.shader = litShader;
            }
            mat.SetColor("_BaseColor", baseColor);
            mat.SetFloat("_Smoothness", smoothness);
            mat.SetFloat("_Metallic", 0f);
            if (emission.HasValue)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", emission.Value);
            }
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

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
using StarFishing.UI;

namespace StarFishing.Editor
{
    public static class M1SceneBuilder
    {
        private static readonly Color InkBrown = new Color(0.29f, 0.21f, 0.18f, 1f);         // #4A352E
        private static readonly Color CloudCream = new Color(1.00f, 0.98f, 0.90f, 1f);       // #FFF9E6
        private static readonly Color StarbitGold = new Color(1.00f, 0.83f, 0.28f, 1f);      // #FFD447
        private static readonly Color WarmAmber = new Color(0.97f, 0.73f, 0.33f, 1f);        // #F7B955
        private static readonly Color BerryPink = new Color(1.00f, 0.43f, 0.71f, 1f);        // #FF6EB4
        private static readonly Color MintTeal = new Color(0.32f, 0.82f, 0.72f, 1f);         // #52D1B8

        [MenuItem("Star Fishing/Build M0 & M1 World_Beta Scene")]
        public static void BuildAll()
        {
            ConfigureBuildSettings();
            ConfigureAllSprites();
            ConfigureGlobalBloom();
            BuildWorldBetaScene();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[M1SceneBuilder] Successfully configured M0 settings and built World_Beta.unity.");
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

                if (changed)
                {
                    importer.SaveAndReimport();
                }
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
            bloom.threshold.value = 0.88f;
            bloom.intensity.overrideState = true;
            bloom.intensity.value = 0.45f;
            bloom.scatter.overrideState = true;
            bloom.scatter.value = 0.65f;
            EditorUtility.SetDirty(profile);
        }

        private static void BuildWorldBetaScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // 1. Main Camera (16:9 @ 100 PPU -> ortho size 5.4 covers 19.2 x 10.8 world units)
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(0f, 0f, -10f);
            Camera cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5.4f;
            cam.backgroundColor = new Color(0.17f, 0.20f, 0.40f, 1f);
            camGo.AddComponent<AudioListener>();
            UniversalAdditionalCameraData urpCam = camGo.AddComponent<UniversalAdditionalCameraData>();
            urpCam.renderPostProcessing = true;

            // 2. Global Bloom Volume
            GameObject volGo = new GameObject("Global Volume");
            Volume vol = volGo.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.sharedProfile = AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/Settings/DefaultVolumeProfile.asset");

            // 3. Global 2D Twilight Light
            GameObject globalLightGo = new GameObject("Global Light 2D");
            Light2D globalLight = globalLightGo.AddComponent<Light2D>();
            globalLight.lightType = Light2D.LightType.Global;
            globalLight.color = new Color(0.92f, 0.88f, 1.00f, 1f);
            globalLight.intensity = 0.92f;

            // 4. Starlight Pier Backdrop
            Sprite bgSprite = LoadSprite("Assets/_Project/Art/Environments/bg_starlight_pier_twilight.png");
            GameObject bgGo = new GameObject("StarlightPierBackdrop");
            SpriteRenderer bgSr = bgGo.AddComponent<SpriteRenderer>();
            bgSr.sprite = bgSprite;
            bgSr.sortingOrder = -10;

            // 5. Layered Star-Angler + Driftwood Lantern Rod Model
            GameObject anglerRoot = new GameObject("StarAnglerModel");
            anglerRoot.transform.position = new Vector3(-2.35f, -1.65f, 0f);
            StarAnglerAnimator anglerAnim = anglerRoot.AddComponent<StarAnglerAnimator>();

            GameObject bodyGo = new GameObject("Body");
            bodyGo.transform.SetParent(anglerRoot.transform, false);
            bodyGo.transform.localScale = Vector3.one * 0.34f;
            SpriteRenderer bodySr = bodyGo.AddComponent<SpriteRenderer>();
            bodySr.sprite = LoadSprite("Assets/_Project/Art/Characters/StarAngler/char_star_angler_body.png");
            bodySr.sortingOrder = 10;

            GameObject rodPivot = new GameObject("RodPivot");
            rodPivot.transform.SetParent(anglerRoot.transform, false);
            rodPivot.transform.localPosition = new Vector3(0.42f, -0.15f, 0f);

            GameObject rodVisual = new GameObject("RodSprite");
            rodVisual.transform.SetParent(rodPivot.transform, false);
            rodVisual.transform.localPosition = new Vector3(0.95f, 0.82f, 0f);
            rodVisual.transform.localScale = Vector3.one * 0.30f;
            SpriteRenderer rodSr = rodVisual.AddComponent<SpriteRenderer>();
            rodSr.sprite = LoadSprite("Assets/_Project/Art/Characters/StarAngler/prop_rod_driftwood_lantern.png");
            rodSr.sortingOrder = 12;

            GameObject rodTip = new GameObject("RodTip");
            rodTip.transform.SetParent(rodPivot.transform, false);
            rodTip.transform.localPosition = new Vector3(1.92f, 1.98f, 0f);

            GameObject lanternLightGo = new GameObject("LanternLight2D");
            lanternLightGo.transform.SetParent(rodPivot.transform, false);
            lanternLightGo.transform.localPosition = new Vector3(1.78f, 1.45f, 0f);
            Light2D lanternLight = lanternLightGo.AddComponent<Light2D>();
            lanternLight.lightType = Light2D.LightType.Point;
            lanternLight.color = WarmAmber;
            lanternLight.intensity = 1.35f;
            lanternLight.pointLightOuterRadius = 3.2f;
            lanternLight.pointLightInnerRadius = 0.4f;

            WireSerialized(anglerAnim, so =>
            {
                so.FindProperty("bodyTransform").objectReferenceValue = bodyGo.transform;
                so.FindProperty("rodPivotTransform").objectReferenceValue = rodPivot.transform;
                so.FindProperty("lanternLight").objectReferenceValue = lanternLight;
            });

            // 6. Fishing System (LineRenderer + Bobber + Audio + StateMachine)
            GameObject fishingRoot = new GameObject("FishingSystem");
            LineRenderer lr = fishingRoot.AddComponent<LineRenderer>();
            lr.startWidth = 0.045f;
            lr.endWidth = 0.025f;
            lr.useWorldSpace = true;
            lr.sortingOrder = 15;
            lr.material = new Material(Shader.Find("Sprites/Default"));
            lr.startColor = new Color(1.00f, 0.95f, 0.70f, 0.95f);
            lr.endColor = new Color(0.99f, 0.91f, 0.71f, 0.85f);

            GameObject bobberGo = new GameObject("StarBobber");
            bobberGo.transform.SetParent(fishingRoot.transform, false);
            bobberGo.transform.localScale = Vector3.one * 0.42f;
            SpriteRenderer bobberSr = bobberGo.AddComponent<SpriteRenderer>();
            bobberSr.sprite = LoadSprite("Assets/_Project/Art/VFX/vfx_bobber_star.png");
            bobberSr.sortingOrder = 16;

            GameObject bobberLightGo = new GameObject("BobberGlow2D");
            bobberLightGo.transform.SetParent(bobberGo.transform, false);
            Light2D bobberLight = bobberLightGo.AddComponent<Light2D>();
            bobberLight.lightType = Light2D.LightType.Point;
            bobberLight.color = StarbitGold;
            bobberLight.intensity = 1.1f;
            bobberLight.pointLightOuterRadius = 1.8f;

            FishingLineRenderer lineComp = fishingRoot.AddComponent<FishingLineRenderer>();
            WireSerialized(lineComp, so =>
            {
                so.FindProperty("lineRenderer").objectReferenceValue = lr;
                so.FindProperty("rodTipTransform").objectReferenceValue = rodTip.transform;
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

            GameObject waterMin = new GameObject("WaterCastMinPoint");
            waterMin.transform.SetParent(fishingRoot.transform, false);
            waterMin.transform.position = new Vector3(1.6f, -2.0f, 0f);

            GameObject waterMax = new GameObject("WaterCastMaxPoint");
            waterMax.transform.SetParent(fishingRoot.transform, false);
            waterMax.transform.position = new Vector3(6.4f, -1.2f, 0f);

            FishingStateMachine fsm = fishingRoot.AddComponent<FishingStateMachine>();
            WireSerialized(fsm, so =>
            {
                so.FindProperty("lineRenderer").objectReferenceValue = lineComp;
                so.FindProperty("anglerAnimator").objectReferenceValue = anglerAnim;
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

            // 7. EventSystem (Input System UI)
            GameObject esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<InputSystemUIInputModule>();

            // 8. Soft Cloudy HUD & Minigame Canvas (1920x1080)
            BuildM1Canvas(fsm);

            EditorSceneManager.SaveScene(scene, "Assets/_Project/Scenes/World_Beta.unity");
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

            // Bottom-Center: Idle Prompt Pill
            GameObject idlePrompt = CreateImage("IdlePromptPill", canvasGo.transform, pillSprite, CloudCream, new Vector2(540f, 72f));
            AnchorBottomCenter(idlePrompt.GetComponent<RectTransform>(), new Vector2(0f, 78f));
            CreateText("PromptText", idlePrompt.transform, uiFont, "Hold [Space / Click] to Cast Starline", 26, FontStyle.Bold, InkBrown);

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

            // Center-Right: Bite Alert '!' Star
            GameObject biteRoot = CreateImage("BiteAlertStar", canvasGo.transform, sparkleSprite, StarbitGold, new Vector2(150f, 150f));
            RectTransform biteRt = biteRoot.GetComponent<RectTransform>();
            biteRt.anchoredPosition = new Vector2(280f, 60f);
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

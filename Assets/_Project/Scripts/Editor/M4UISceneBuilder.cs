using System;
using StarFishing.Core;
using StarFishing.Data;
using StarFishing.Fishing;
using StarFishing.Player;
using StarFishing.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace StarFishing.Editor
{
    public static class M4UISceneBuilder
    {
        private const string UiArtDir = "Assets/_Project/Art/UI";
        private const string FontPath = "Assets/_Project/UI/Fonts/Nunito-Bold.ttf";
        private const string DisplayFontPath = "Assets/_Project/UI/Fonts/Fredoka-Bold.ttf";
        private const string ContentDbPath = "Assets/_Project/ScriptableObjects/SO_ContentDatabase.asset";

        private static readonly Color InkBrown = new Color(0.29f, 0.21f, 0.18f, 1f);
        private static readonly Color CloudCream = new Color(1.00f, 0.98f, 0.90f, 1f);
        private static readonly Color MintTeal = new Color(0.32f, 0.82f, 0.72f, 1f);
        private static readonly Color BerryPink = new Color(1.00f, 0.43f, 0.71f, 1f);
        private static readonly Color StarbitGold = new Color(1.00f, 0.83f, 0.28f, 1f);
        private static readonly Color LavenderMist = new Color(0.72f, 0.57f, 1.00f, 1f);
        private static readonly Color DeepIndigo = new Color(0.17f, 0.20f, 0.40f, 1f);

        [MenuItem("Star Fishing/Build M4 UI, MainMenu & Boot Scenes")]
        public static void BuildAll()
        {
            ConfigureUISprites();
            AssignWeatherIcons();
            ConfigureBuildSettings();
            BuildBootScene();
            BuildMainMenuScene();
            UpdateWorldBetaScene();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[M4UISceneBuilder] Successfully built Boot.unity, MainMenu.unity, and upgraded World_Beta.unity with M4 Soft Cloudy UI.");
        }

        private static void ConfigureUISprites()
        {
            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { UiArtDir });
            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) continue;

                bool dirty = false;
                if (importer.textureType != TextureImporterType.Sprite)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    dirty = true;
                }
                if (importer.spriteImportMode != SpriteImportMode.Single)
                {
                    importer.spriteImportMode = SpriteImportMode.Single;
                    dirty = true;
                }
                float targetPpu = 100f;
                Vector4 border = Vector4.zero;
                if (path.EndsWith("ui_panel_cloud_large.png"))
                {
                    targetPpu = 160f;
                    border = new Vector4(108f, 108f, 108f, 108f);
                }
                else if (path.EndsWith("ui_panel_cloud_card.png"))
                {
                    targetPpu = 200f;
                    border = new Vector4(84f, 84f, 84f, 84f);
                }
                else if (path.EndsWith("ui_bubble_dialogue.png"))
                {
                    targetPpu = 180f;
                    border = new Vector4(80f, 56f, 80f, 56f);
                }
                else if (path.Contains("ui_pill_"))
                {
                    targetPpu = 260f;
                    border = new Vector4(86f, 24f, 86f, 24f);
                }

                if (Mathf.Abs(importer.spritePixelsPerUnit - targetPpu) > 0.01f)
                {
                    importer.spritePixelsPerUnit = targetPpu;
                    dirty = true;
                }

                if (border != Vector4.zero && importer.spriteBorder != border)
                {
                    importer.spriteBorder = border;
                    dirty = true;
                }

                if (dirty) importer.SaveAndReimport();
            }
        }

        private static void AssignWeatherIcons()
        {
            AssignWeatherIcon("Assets/_Project/ScriptableObjects/Weather/SO_Weather_CottonCandyTwilight.asset", $"{UiArtDir}/ui_weather_twilight.png");
            AssignWeatherIcon("Assets/_Project/ScriptableObjects/Weather/SO_Weather_NeonAurora.asset", $"{UiArtDir}/ui_weather_aurora.png");
            AssignWeatherIcon("Assets/_Project/ScriptableObjects/Weather/SO_Weather_MagentaMeteorShower.asset", $"{UiArtDir}/ui_weather_meteor.png");
            AssignWeatherIcon("Assets/_Project/ScriptableObjects/Weather/SO_Weather_VelvetEclipse.asset", $"{UiArtDir}/ui_weather_eclipse.png");
        }

        private static void AssignWeatherIcon(string soPath, string iconPath)
        {
            WeatherSO w = AssetDatabase.LoadAssetAtPath<WeatherSO>(soPath);
            Sprite sp = LoadSprite(iconPath);
            if (w != null && sp != null && w.icon != sp)
            {
                w.icon = sp;
                EditorUtility.SetDirty(w);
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

        private static void BuildBootScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camGo = new GameObject("Main Camera", typeof(Camera));
            camGo.tag = "MainCamera";
            camGo.GetComponent<Camera>().backgroundColor = DeepIndigo;
            camGo.GetComponent<Camera>().clearFlags = CameraClearFlags.SolidColor;

            var bootGo = new GameObject("BootController");
            var boot = bootGo.AddComponent<BootSceneController>();
            WireSerialized(boot, so =>
            {
                so.FindProperty("contentDatabase").objectReferenceValue = AssetDatabase.LoadAssetAtPath<ContentDatabaseSO>(ContentDbPath);
                so.FindProperty("cloudPuffSprite").objectReferenceValue = LoadSprite($"{UiArtDir}/ui_cloud_wipe_puff.png");
                so.FindProperty("mainMenuSceneName").stringValue = "MainMenu";
            });

            EditorSceneManager.SaveScene(scene, "Assets/_Project/Scenes/Boot.unity");
        }

        private static void BuildMainMenuScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            camGo.tag = "MainCamera";
            camGo.GetComponent<Camera>().backgroundColor = DeepIndigo;
            camGo.GetComponent<Camera>().clearFlags = CameraClearFlags.SolidColor;

            EnsureEventSystem();

            Font bodyFont = LoadFont(FontPath);
            Font displayFont = LoadFont(DisplayFontPath);
            Sprite cloudLarge = LoadSprite($"{UiArtDir}/ui_panel_cloud_large.png");
            Sprite cloudCard = LoadSprite($"{UiArtDir}/ui_panel_cloud_card.png");
            Sprite pillGold = LoadSprite($"{UiArtDir}/ui_pill_gold.png");
            Sprite pillMint = LoadSprite($"{UiArtDir}/ui_pill_mint.png");
            Sprite pillPink = LoadSprite($"{UiArtDir}/ui_pill_pink.png");
            Sprite pillLav = LoadSprite($"{UiArtDir}/ui_pill_lavender.png");
            Sprite cloudPuff = LoadSprite($"{UiArtDir}/ui_cloud_wipe_puff.png");
            Sprite logoSprite = LoadSprite($"{UiArtDir}/ui_logo_star_fishing.png");
            Sprite sparkleSprite = LoadSprite("Assets/_Project/Art/VFX/vfx_sparkle_4pt.png");

            GameObject canvasGo = CreateOverlayCanvas("MainMenu_Canvas", 10);

            // Twilight sky gradient bands
            GameObject skyBg = CreateImage("SkyBackdrop", canvasGo.transform, null, DeepIndigo, Vector2.zero);
            StretchFull(skyBg.GetComponent<RectTransform>());
            GameObject horizonGlow = CreateImage("HorizonGlow", canvasGo.transform, null, new Color(0.48f, 0.29f, 0.89f, 0.45f), Vector2.zero);
            RectTransform hgRt = horizonGlow.GetComponent<RectTransform>();
            hgRt.anchorMin = new Vector2(0f, 0f);
            hgRt.anchorMax = new Vector2(1f, 0.52f);
            hgRt.offsetMin = hgRt.offsetMax = Vector2.zero;

            // Twinkling stars
            var stars = new Image[12];
            for (int i = 0; i < stars.Length; i++)
            {
                float x = -820f + (i * 155f) % 1640f;
                float y = 140f + ((i * 97f) % 340f);
                float sz = 16f + (i % 3) * 8f;
                GameObject st = CreateImage($"Star_{i}", canvasGo.transform, sparkleSprite, CloudCream, new Vector2(sz, sz));
                st.GetComponent<RectTransform>().anchoredPosition = new Vector2(x, y);
                stars[i] = st.GetComponent<Image>();
            }

            // Shooting star
            GameObject shootGo = CreateImage("ShootingStar", canvasGo.transform, sparkleSprite, StarbitGold, new Vector2(36f, 36f));
            shootGo.SetActive(false);

            // Drifting clouds
            var clouds = new RectTransform[4];
            float[] speeds = { 16f, -12f, 22f, -18f };
            Vector2[] cloudPos = { new Vector2(-500f, 240f), new Vector2(420f, 310f), new Vector2(-180f, -320f), new Vector2(560f, -260f) };
            Color[] cloudColors = { new Color(1f, 0.75f, 0.83f, 0.55f), new Color(0.72f, 0.57f, 1f, 0.48f), new Color(1f, 0.96f, 0.91f, 0.45f), new Color(1f, 0.75f, 0.83f, 0.42f) };
            for (int i = 0; i < 4; i++)
            {
                GameObject cl = CreateImage($"DriftingCloud_{i}", canvasGo.transform, cloudPuff, cloudColors[i], new Vector2(440f, 260f));
                clouds[i] = cl.GetComponent<RectTransform>();
                clouds[i].anchoredPosition = cloudPos[i];
            }

            // Logo
            GameObject logoGo = CreateImage("StarFishingLogo", canvasGo.transform, logoSprite, Color.white, new Vector2(820f, 308f));
            logoGo.GetComponent<Image>().preserveAspect = true;
            RectTransform logoRt = logoGo.GetComponent<RectTransform>();
            logoRt.anchoredPosition = new Vector2(0f, 220f);

            // Version corner badge
            GameObject verPill = CreateSlicedImage("VersionPill", canvasGo.transform, pillLav, Color.white, new Vector2(180f, 48f));
            RectTransform verRt = verPill.GetComponent<RectTransform>();
            verRt.anchorMin = verRt.anchorMax = new Vector2(1f, 0f);
            verRt.pivot = new Vector2(1f, 0f);
            verRt.anchoredPosition = new Vector2(-28f, 24f);
            CreateText("VersionText", verPill.transform, bodyFont, GameConstants.BetaVersion, 20, FontStyle.Bold, InkBrown);

            // Menu Buttons
            Button contBtn = CreateMenuButton("ContinueButton", canvasGo.transform, pillGold, bodyFont, "Continue", new Vector2(0f, 10f), new Vector2(320f, 68f));
            Button newBtn = CreateMenuButton("NewJourneyButton", canvasGo.transform, pillMint, bodyFont, "New Journey", new Vector2(0f, -74f), new Vector2(320f, 68f));
            Button setBtn = CreateMenuButton("SettingsButton", canvasGo.transform, pillLav, bodyFont, "Settings", new Vector2(0f, -158f), new Vector2(320f, 68f));
            Button credBtn = CreateMenuButton("CreditsButton", canvasGo.transform, pillPink, bodyFont, "Credits", new Vector2(0f, -242f), new Vector2(320f, 68f));

            // Shared Settings Panel
            SettingsPanelUI settingsPanel = BuildSettingsPanel(canvasGo.transform, cloudLarge, pillMint, bodyFont);

            // Credits Card
            GameObject credRoot = CreateImage("CreditsOverlay", canvasGo.transform, null, new Color(0.10f, 0.11f, 0.24f, 0.60f), Vector2.zero);
            StretchFull(credRoot.GetComponent<RectTransform>());
            GameObject credCard = CreateSlicedImage("CreditsCard", credRoot.transform, cloudCard, Color.white, new Vector2(620f, 400f));
            CreateText("CreditsTitle", credCard.transform, displayFont, "Credits", 38, FontStyle.Bold, InkBrown).GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 130f);
            CreateText("CreditsBody", credCard.transform, bodyFont,
                "Star Fishing! (v0.1 Beta)\n\nCozy Chibi Diorama Fishing Adventure\nBuilt with Unity 6 & 3D URP\nFonts: Fredoka & Nunito (OFL)",
                22, FontStyle.Normal, InkBrown).GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 0f);
            Button credClose = CreateMenuButton("CreditsCloseButton", credCard.transform, pillMint, bodyFont, "Close", new Vector2(0f, -130f), new Vector2(200f, 52f));

            var controller = canvasGo.AddComponent<MainMenuController>();
            WireSerialized(controller, so =>
            {
                so.FindProperty("contentDatabase").objectReferenceValue = AssetDatabase.LoadAssetAtPath<ContentDatabaseSO>(ContentDbPath);
                so.FindProperty("cloudPuffSprite").objectReferenceValue = cloudPuff;
                so.FindProperty("worldSceneName").stringValue = "World_Beta";
                so.FindProperty("logoRect").objectReferenceValue = logoRt;
                so.FindProperty("continueButton").objectReferenceValue = contBtn;
                so.FindProperty("newJourneyButton").objectReferenceValue = newBtn;
                so.FindProperty("settingsButton").objectReferenceValue = setBtn;
                so.FindProperty("creditsButton").objectReferenceValue = credBtn;
                so.FindProperty("settingsPanel").objectReferenceValue = settingsPanel;
                so.FindProperty("creditsRoot").objectReferenceValue = credRoot;
                so.FindProperty("creditsCloseButton").objectReferenceValue = credClose;

                SerializedProperty cloudsProp = so.FindProperty("driftingClouds");
                cloudsProp.arraySize = clouds.Length;
                for (int i = 0; i < clouds.Length; i++) cloudsProp.GetArrayElementAtIndex(i).objectReferenceValue = clouds[i];

                SerializedProperty spdProp = so.FindProperty("cloudSpeeds");
                spdProp.arraySize = speeds.Length;
                for (int i = 0; i < speeds.Length; i++) spdProp.GetArrayElementAtIndex(i).floatValue = speeds[i];

                SerializedProperty starsProp = so.FindProperty("twinklingStars");
                starsProp.arraySize = stars.Length;
                for (int i = 0; i < stars.Length; i++) starsProp.GetArrayElementAtIndex(i).objectReferenceValue = stars[i];

                so.FindProperty("shootingStarRect").objectReferenceValue = shootGo.GetComponent<RectTransform>();
            });

            EditorSceneManager.SaveScene(scene, "Assets/_Project/Scenes/MainMenu.unity");
        }

        private static void UpdateWorldBetaScene()
        {
            Scene scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/World_Beta.unity", OpenSceneMode.Single);
            EnsureEventSystem();

            // Clean up any previous M4_UI_Root if re-running
            GameObject existing = GameObject.Find("M4_UI_Root");
            if (existing != null) UnityEngine.Object.DestroyImmediate(existing);

            // Hide M1 placeholder StarbitPill & LocationPill so M4 HUD owns them cleanly
            GameObject m1Canvas = GameObject.Find("M1_HUD_Canvas");
            if (m1Canvas != null)
            {
                Transform oldSb = m1Canvas.transform.Find("StarbitPill");
                if (oldSb != null) oldSb.gameObject.SetActive(false);
                Transform oldLoc = m1Canvas.transform.Find("LocationPill");
                if (oldLoc != null) oldLoc.gameObject.SetActive(false);
            }

            Font bodyFont = LoadFont(FontPath);
            Font displayFont = LoadFont(DisplayFontPath);
            Sprite cloudLarge = LoadSprite($"{UiArtDir}/ui_panel_cloud_large.png");
            Sprite cloudCard = LoadSprite($"{UiArtDir}/ui_panel_cloud_card.png");
            Sprite pillGold = LoadSprite($"{UiArtDir}/ui_pill_gold.png");
            Sprite pillMint = LoadSprite($"{UiArtDir}/ui_pill_mint.png");
            Sprite pillPink = LoadSprite($"{UiArtDir}/ui_pill_pink.png");
            Sprite pillLav = LoadSprite($"{UiArtDir}/ui_pill_lavender.png");
            Sprite progBg = LoadSprite($"{UiArtDir}/ui_fishing_progress_bg.png");
            Sprite progRing = LoadSprite($"{UiArtDir}/ui_fishing_progress_ring.png");

            GameObject root = new GameObject("M4_UI_Root");
            GameObject canvasGo = CreateOverlayCanvas("M4_HUD_Canvas", 20);
            canvasGo.transform.SetParent(root.transform, false);

            // Top-Left: Starbit Pill + Location Pill
            GameObject sbPill = CreateSlicedImage("M4_StarbitPill", canvasGo.transform, pillGold, Color.white, new Vector2(236f, 64f));
            AnchorTopLeft(sbPill.GetComponent<RectTransform>(), new Vector2(36f, -30f));
            CreateImage("StarbitIcon", sbPill.transform, LoadSprite($"{UiArtDir}/ui_icon_starbits.png"), Color.white, new Vector2(38f, 38f))
                .GetComponent<RectTransform>().anchoredPosition = new Vector2(-72f, 0f);
            Text sbText = CreateText("StarbitText", sbPill.transform, displayFont, "★ 0", 28, FontStyle.Bold, InkBrown);
            sbText.GetComponent<RectTransform>().anchoredPosition = new Vector2(18f, 0f);

            GameObject locPill = CreateSlicedImage("M4_LocationPill", canvasGo.transform, pillLav, CloudCream, new Vector2(260f, 48f));
            AnchorTopLeft(locPill.GetComponent<RectTransform>(), new Vector2(36f, -104f));
            Text locText = CreateText("LocationText", locPill.transform, bodyFont, "Starlight Pier", 22, FontStyle.Bold, InkBrown);

            // Top-Right: 5 Quick Menu Pills + Active Quest Mini-Card
            (Button bagBtn, GameObject bagDot) = CreateHudIconButton("BagButton", canvasGo.transform, pillMint, LoadSprite($"{UiArtDir}/ui_icon_bag.png"), new Vector2(-360f, -30f));
            (Button atlasBtn, GameObject atlasDot) = CreateHudIconButton("AtlasButton", canvasGo.transform, pillPink, LoadSprite($"{UiArtDir}/ui_icon_atlas.png"), new Vector2(-280f, -30f));
            (Button questsBtn, _) = CreateHudIconButton("QuestsButton", canvasGo.transform, pillLav, LoadSprite($"{UiArtDir}/ui_icon_quests.png"), new Vector2(-200f, -30f));
            (Button mapBtn, _) = CreateHudIconButton("MapButton", canvasGo.transform, pillGold, LoadSprite($"{UiArtDir}/ui_icon_map.png"), new Vector2(-120f, -30f));
            (Button pauseBtn, _) = CreateHudIconButton("PauseButton", canvasGo.transform, pillMint, LoadSprite($"{UiArtDir}/ui_icon_pause.png"), new Vector2(-40f, -30f));

            GameObject questCard = CreateSlicedImage("ActiveQuestMiniCard", canvasGo.transform, cloudCard, Color.white, new Vector2(340f, 126f));
            AnchorTopRight(questCard.GetComponent<RectTransform>(), new Vector2(-36f, -104f));
            Button qColBtn = CreateMenuButton("CollapseBtn", questCard.transform, pillGold, bodyFont, "—", new Vector2(108f, 28f), new Vector2(36f, 26f));
            Text qTitle = CreateText("QuestTitle", questCard.transform, bodyFont, "First Star-Catch", 17, FontStyle.Bold, InkBrown);
            qTitle.GetComponent<RectTransform>().anchoredPosition = new Vector2(-14f, 22f);
            GameObject qBody = new GameObject("QuestBody", typeof(RectTransform));
            qBody.transform.SetParent(questCard.transform, false);
            Text qProg = CreateText("QuestProgress", qBody.transform, bodyFont, "Catch 0/3 Star-Catches", 15, FontStyle.Normal, InkBrown);
            qProg.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -14f);

            // Bottom-Left: Rod & Bait Pills + Quick Bait Popup
            GameObject rodPill = CreateSlicedImage("RodPill", canvasGo.transform, pillGold, CloudCream, new Vector2(260f, 52f));
            AnchorBottomLeft(rodPill.GetComponent<RectTransform>(), new Vector2(36f, 94f));
            Text rodText = CreateText("RodText", rodPill.transform, bodyFont, "Driftwood Lantern Rod", 18, FontStyle.Bold, InkBrown);

            GameObject baitPill = CreateSlicedImage("BaitPill", canvasGo.transform, pillMint, Color.white, new Vector2(260f, 50f));
            AnchorBottomLeft(baitPill.GetComponent<RectTransform>(), new Vector2(36f, 34f));
            Button baitBtn = baitPill.AddComponent<Button>();
            Text baitText = CreateText("BaitText", baitPill.transform, bodyFont, "Bait: None", 18, FontStyle.Bold, InkBrown);

            GameObject baitPopup = CreateSlicedImage("QuickBaitPopup", canvasGo.transform, cloudCard, Color.white, new Vector2(240f, 200f));
            AnchorBottomLeft(baitPopup.GetComponent<RectTransform>(), new Vector2(36f, 156f));
            var baitVlg = baitPopup.AddComponent<VerticalLayoutGroup>();
            baitVlg.padding = new RectOffset(14, 14, 14, 14);
            baitVlg.spacing = 6f;
            baitVlg.childAlignment = TextAnchor.UpperCenter;
            baitVlg.childControlHeight = false;
            baitVlg.childControlWidth = false;

            // Bottom-Right: Weather & Sky-Clock Widget + Saved Toast
            GameObject weatherCard = CreateSlicedImage("WeatherWidget", canvasGo.transform, cloudCard, Color.white, new Vector2(310f, 104f));
            AnchorBottomRight(weatherCard.GetComponent<RectTransform>(), new Vector2(-36f, 32f));
            GameObject wRingBg = CreateImage("RingBg", weatherCard.transform, progBg, Color.white, new Vector2(58f, 58f));
            wRingBg.GetComponent<RectTransform>().anchoredPosition = new Vector2(-92f, 0f);
            GameObject wRingFillGo = CreateImage("RingFill", wRingBg.transform, progRing, StarbitGold, new Vector2(58f, 58f));
            Image wRingFill = wRingFillGo.GetComponent<Image>();
            wRingFill.type = Image.Type.Filled;
            wRingFill.fillMethod = Image.FillMethod.Radial360;
            wRingFill.fillOrigin = (int)Image.Origin360.Top;
            Image wIcon = CreateImage("WeatherIcon", wRingBg.transform, LoadSprite($"{UiArtDir}/ui_weather_twilight.png"), Color.white, new Vector2(40f, 40f)).GetComponent<Image>();
            Text wLabel = CreatePositionedText("WeatherLabel", weatherCard.transform, bodyFont, "Cotton-Candy Twilight", 16, FontStyle.Bold, InkBrown, new Vector2(34f, 0f), new Vector2(165f, 56f));

            GameObject wTooltip = CreateSlicedImage("WeatherTooltip", canvasGo.transform, cloudCard, Color.white, new Vector2(300f, 86f));
            AnchorBottomRight(wTooltip.GetComponent<RectTransform>(), new Vector2(-36f, 128f));
            Text wTooltipText = CreateText("TooltipText", wTooltip.transform, bodyFont, "", 16, FontStyle.Bold, InkBrown);
            var trigger = weatherCard.AddComponent<WeatherTooltipTrigger>();
            trigger.tooltipRoot = wTooltip;

            GameObject savedToast = CreateSlicedImage("SavedToast", canvasGo.transform, pillGold, Color.white, new Vector2(160f, 42f));
            AnchorBottomRight(savedToast.GetComponent<RectTransform>(), new Vector2(-36f, 126f));
            CreateText("SavedText", savedToast.transform, bodyFont, "Saved ★", 18, FontStyle.Bold, InkBrown);

            // Top-Center Warning Toast
            GameObject warnToast = CreateSlicedImage("WarningToast", canvasGo.transform, pillPink, Color.white, new Vector2(460f, 52f));
            RectTransform wtRt = warnToast.GetComponent<RectTransform>();
            wtRt.anchorMin = wtRt.anchorMax = new Vector2(0.5f, 1f);
            wtRt.pivot = new Vector2(0.5f, 1f);
            wtRt.anchoredPosition = new Vector2(0f, -28f);
            Text warnText = CreateText("WarningText", warnToast.transform, bodyFont, "", 20, FontStyle.Bold, InkBrown);

            // Panels
            InventoryPanelUI invPanel = BuildInventoryPanel(canvasGo.transform, cloudLarge, cloudCard, pillGold, pillMint, bodyFont, displayFont);
            StarAtlasPanelUI atlasPanel = BuildAtlasPanel(canvasGo.transform, cloudLarge, cloudCard, pillGold, pillMint, bodyFont, displayFont);
            QuestsAndMapPanelUI qmPanel = BuildQuestsAndMapPanels(canvasGo.transform, cloudLarge, cloudCard, pillMint, bodyFont, displayFont);
            SettingsPanelUI settingsPanel = BuildSettingsPanel(canvasGo.transform, cloudLarge, pillMint, bodyFont);
            PauseMenuUI pauseMenu = BuildPauseMenu(canvasGo.transform, cloudCard, pillGold, pillMint, pillLav, pillPink, bodyFont, displayFont, settingsPanel);
            OnboardingCardUI onboarding = BuildOnboardingCard(canvasGo.transform, cloudCard, pillGold, pillMint, bodyFont, displayFont);

            // Wire GameHUDController
            var hud = canvasGo.AddComponent<GameHUDController>();
            WireSerialized(hud, so =>
            {
                so.FindProperty("contentDatabase").objectReferenceValue = AssetDatabase.LoadAssetAtPath<ContentDatabaseSO>(ContentDbPath);
                so.FindProperty("fishingStateMachine").objectReferenceValue = UnityEngine.Object.FindAnyObjectByType<FishingStateMachine>();
                so.FindProperty("playerController").objectReferenceValue = UnityEngine.Object.FindAnyObjectByType<PlayerController3D>();
                so.FindProperty("interactionController").objectReferenceValue = UnityEngine.Object.FindAnyObjectByType<PlayerInteractionController>();
                so.FindProperty("starbitPillRect").objectReferenceValue = sbPill.GetComponent<RectTransform>();
                so.FindProperty("starbitText").objectReferenceValue = sbText;
                so.FindProperty("locationText").objectReferenceValue = locText;
                so.FindProperty("bagButton").objectReferenceValue = bagBtn;
                so.FindProperty("bagUnreadDot").objectReferenceValue = bagDot;
                so.FindProperty("atlasButton").objectReferenceValue = atlasBtn;
                so.FindProperty("atlasUnreadDot").objectReferenceValue = atlasDot;
                so.FindProperty("questsButton").objectReferenceValue = questsBtn;
                so.FindProperty("mapButton").objectReferenceValue = mapBtn;
                so.FindProperty("pauseButton").objectReferenceValue = pauseBtn;
                so.FindProperty("questCollapseButton").objectReferenceValue = qColBtn;
                so.FindProperty("questBodyRoot").objectReferenceValue = qBody;
                so.FindProperty("questTitleText").objectReferenceValue = qTitle;
                so.FindProperty("questProgressText").objectReferenceValue = qProg;
                so.FindProperty("rodNameText").objectReferenceValue = rodText;
                so.FindProperty("baitPillButton").objectReferenceValue = baitBtn;
                so.FindProperty("baitNameText").objectReferenceValue = baitText;
                so.FindProperty("quickBaitPopupRoot").objectReferenceValue = baitPopup;
                so.FindProperty("quickBaitListContainer").objectReferenceValue = baitPopup.transform;
                so.FindProperty("pillSprite").objectReferenceValue = pillGold;
                so.FindProperty("uiFont").objectReferenceValue = bodyFont;
                so.FindProperty("weatherIconImage").objectReferenceValue = wIcon;
                so.FindProperty("weatherLabelText").objectReferenceValue = wLabel;
                so.FindProperty("weatherRingFill").objectReferenceValue = wRingFill;
                so.FindProperty("weatherTooltipRoot").objectReferenceValue = wTooltip;
                so.FindProperty("weatherTooltipText").objectReferenceValue = wTooltipText;
                so.FindProperty("savedToastRoot").objectReferenceValue = savedToast;
                so.FindProperty("warningToastRoot").objectReferenceValue = warnToast;
                so.FindProperty("warningToastText").objectReferenceValue = warnText;
                so.FindProperty("inventoryPanel").objectReferenceValue = invPanel;
                so.FindProperty("atlasPanel").objectReferenceValue = atlasPanel;
                so.FindProperty("questsAndMapPanel").objectReferenceValue = qmPanel;
                so.FindProperty("pauseMenu").objectReferenceValue = pauseMenu;
                so.FindProperty("onboardingCard").objectReferenceValue = onboarding;
            });

            EditorSceneManager.SaveScene(scene, "Assets/_Project/Scenes/World_Beta.unity");
        }

        private static InventoryPanelUI BuildInventoryPanel(Transform parent, Sprite cloudLarge, Sprite cloudCard, Sprite pillGold, Sprite pillMint, Font bodyFont, Font displayFont)
        {
            GameObject overlay = CreateDimOverlay("InventoryOverlay", parent);
            GameObject panel = CreateSlicedImage("InventoryCloudPanel", overlay.transform, cloudLarge, Color.white, new Vector2(1220f, 780f));
            CreatePositionedText("Title", panel.transform, displayFont, "Pocket", 34, FontStyle.Bold, InkBrown, new Vector2(-410f, 270f), new Vector2(200f, 48f), TextAnchor.MiddleLeft);
            Text countTxt = CreatePositionedText("Count", panel.transform, bodyFont, "Catches: 0 / 100", 19, FontStyle.Bold, InkBrown, new Vector2(170f, 270f), new Vector2(260f, 40f));
            Button closeBtn = CreateMenuButton("Close", panel.transform, pillMint, bodyFont, "Close", new Vector2(415f, 270f), new Vector2(120f, 44f));

            Button tCatches = CreateMenuButton("TabCatches", panel.transform, pillGold, bodyFont, "Catches", new Vector2(-410f, 208f), new Vector2(140f, 42f));
            Button tRods = CreateMenuButton("TabRods", panel.transform, pillGold, bodyFont, "Rods", new Vector2(-255f, 208f), new Vector2(140f, 42f));
            Button tBaits = CreateMenuButton("TabBaits", panel.transform, pillGold, bodyFont, "Baits", new Vector2(-100f, 208f), new Vector2(140f, 42f));
            Button tItems = CreateMenuButton("TabItems", panel.transform, pillGold, bodyFont, "Items", new Vector2(55f, 208f), new Vector2(140f, 42f));

            GameObject gridGo = new GameObject("Grid", typeof(RectTransform), typeof(GridLayoutGroup));
            gridGo.transform.SetParent(panel.transform, false);
            var grt = gridGo.GetComponent<RectTransform>();
            grt.anchoredPosition = new Vector2(-165f, -45f);
            grt.sizeDelta = new Vector2(670f, 430f);
            var glg = gridGo.GetComponent<GridLayoutGroup>();
            glg.cellSize = new Vector2(158f, 136f);
            glg.spacing = new Vector2(10f, 10f);

            GameObject detail = CreateSlicedImage("DetailPane", panel.transform, cloudCard, CloudCream, new Vector2(310f, 440f));
            detail.GetComponent<RectTransform>().anchoredPosition = new Vector2(345f, -45f);
            Image dIcon = CreateImage("Icon", detail.transform, null, Color.white, new Vector2(120f, 120f)).GetComponent<Image>();
            dIcon.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 128f);
            Text dTitle = CreatePositionedText("Title", detail.transform, displayFont, "", 22, FontStyle.Bold, InkBrown, new Vector2(0f, 38f), new Vector2(240f, 36f));
            Text dSub = CreatePositionedText("Sub", detail.transform, bodyFont, "", 15, FontStyle.Bold, InkBrown, new Vector2(0f, 4f), new Vector2(240f, 28f));
            Text dBody = CreatePositionedText("Body", detail.transform, bodyFont, "", 15, FontStyle.Normal, InkBrown, new Vector2(0f, -64f), new Vector2(236f, 104f));
            Button dActBtn = CreateMenuButton("ActionBtn", detail.transform, pillMint, bodyFont, "Action", new Vector2(0f, -156f), new Vector2(190f, 44f));
            Text dActTxt = dActBtn.GetComponentInChildren<Text>();

            var ui = overlay.AddComponent<InventoryPanelUI>();
            WireSerialized(ui, so =>
            {
                so.FindProperty("root").objectReferenceValue = overlay;
                so.FindProperty("closeButton").objectReferenceValue = closeBtn;
                so.FindProperty("catchesTabButton").objectReferenceValue = tCatches;
                so.FindProperty("rodsTabButton").objectReferenceValue = tRods;
                so.FindProperty("baitsTabButton").objectReferenceValue = tBaits;
                so.FindProperty("itemsTabButton").objectReferenceValue = tItems;
                so.FindProperty("headerCountText").objectReferenceValue = countTxt;
                so.FindProperty("gridContainer").objectReferenceValue = gridGo.transform;
                so.FindProperty("cardSprite").objectReferenceValue = cloudCard;
                so.FindProperty("pillSprite").objectReferenceValue = pillGold;
                so.FindProperty("starFavSprite").objectReferenceValue = LoadSprite($"{UiArtDir}/ui_icon_star_fav.png");
                so.FindProperty("starbitsSprite").objectReferenceValue = LoadSprite($"{UiArtDir}/ui_icon_starbits.png");
                so.FindProperty("uiFont").objectReferenceValue = bodyFont;
                so.FindProperty("detailIconImage").objectReferenceValue = dIcon;
                so.FindProperty("detailTitleText").objectReferenceValue = dTitle;
                so.FindProperty("detailSubtitleText").objectReferenceValue = dSub;
                so.FindProperty("detailBodyText").objectReferenceValue = dBody;
                so.FindProperty("detailActionButton").objectReferenceValue = dActBtn;
                so.FindProperty("detailActionText").objectReferenceValue = dActTxt;
            });
            return ui;
        }

        private static StarAtlasPanelUI BuildAtlasPanel(Transform parent, Sprite cloudLarge, Sprite cloudCard, Sprite pillGold, Sprite pillMint, Font bodyFont, Font displayFont)
        {
            GameObject overlay = CreateDimOverlay("AtlasOverlay", parent);
            GameObject panel = CreateSlicedImage("AtlasCloudPanel", overlay.transform, cloudLarge, Color.white, new Vector2(1220f, 780f));
            CreatePositionedText("Title", panel.transform, displayFont, "Star Atlas", 34, FontStyle.Bold, InkBrown, new Vector2(-380f, 270f), new Vector2(260f, 48f), TextAnchor.MiddleLeft);
            Text compTxt = CreatePositionedText("Completion", panel.transform, bodyFont, "Discovered: 0 / 24 (0%)", 19, FontStyle.Bold, InkBrown, new Vector2(140f, 270f), new Vector2(300f, 40f));
            Button closeBtn = CreateMenuButton("Close", panel.transform, pillMint, bodyFont, "Close", new Vector2(415f, 270f), new Vector2(120f, 44f));

            Button tPier = CreateMenuButton("TabPier", panel.transform, pillGold, bodyFont, "Starlight Pier", new Vector2(-330f, 208f), new Vector2(195f, 42f));
            Button tCliffs = CreateMenuButton("TabCliffs", panel.transform, pillGold, bodyFont, "Cotton-Candy Cliffs", new Vector2(-110f, 208f), new Vector2(215f, 42f));
            Button tLake = CreateMenuButton("TabLake", panel.transform, pillGold, bodyFont, "Prism Lake", new Vector2(110f, 208f), new Vector2(195f, 42f));
            Button tObs = CreateMenuButton("TabObs", panel.transform, pillGold, bodyFont, "Observatory", new Vector2(330f, 208f), new Vector2(195f, 42f));

            GameObject gridGo = new GameObject("Grid", typeof(RectTransform), typeof(GridLayoutGroup));
            gridGo.transform.SetParent(panel.transform, false);
            var grt = gridGo.GetComponent<RectTransform>();
            grt.anchoredPosition = new Vector2(0f, -45f);
            grt.sizeDelta = new Vector2(960f, 440f);
            var glg = gridGo.GetComponent<GridLayoutGroup>();
            glg.cellSize = new Vector2(305f, 200f);
            glg.spacing = new Vector2(16f, 16f);

            var ui = overlay.AddComponent<StarAtlasPanelUI>();
            WireSerialized(ui, so =>
            {
                so.FindProperty("root").objectReferenceValue = overlay;
                so.FindProperty("closeButton").objectReferenceValue = closeBtn;
                so.FindProperty("completionText").objectReferenceValue = compTxt;
                so.FindProperty("pierTabButton").objectReferenceValue = tPier;
                so.FindProperty("cliffsTabButton").objectReferenceValue = tCliffs;
                so.FindProperty("lakeTabButton").objectReferenceValue = tLake;
                so.FindProperty("observatoryTabButton").objectReferenceValue = tObs;
                so.FindProperty("gridContainer").objectReferenceValue = gridGo.transform;
                so.FindProperty("cardSprite").objectReferenceValue = cloudCard;
                so.FindProperty("fallbackStarSprite").objectReferenceValue = LoadSprite($"{UiArtDir}/ui_icon_star_fav.png");
                so.FindProperty("uiFont").objectReferenceValue = bodyFont;
            });
            return ui;
        }

        private static QuestsAndMapPanelUI BuildQuestsAndMapPanels(Transform parent, Sprite cloudLarge, Sprite cloudCard, Sprite pillMint, Font bodyFont, Font displayFont)
        {
            GameObject qOverlay = CreateDimOverlay("QuestsOverlay", parent);
            GameObject qPanel = CreateSlicedImage("QuestsPanel", qOverlay.transform, cloudLarge, Color.white, new Vector2(960f, 700f));
            CreateText("Title", qPanel.transform, displayFont, "Nightly Requests", 36, FontStyle.Bold, InkBrown).GetComponent<RectTransform>().anchoredPosition = new Vector2(-260f, 290f);
            Button qClose = CreateMenuButton("Close", qPanel.transform, pillMint, bodyFont, "Close", new Vector2(370f, 290f), new Vector2(120f, 46f));
            GameObject qList = CreateVerticalList("QuestsList", qPanel.transform, new Vector2(0f, -30f), new Vector2(860f, 540f));

            GameObject mOverlay = CreateDimOverlay("MapOverlay", parent);
            GameObject mPanel = CreateSlicedImage("MapPanel", mOverlay.transform, cloudLarge, Color.white, new Vector2(960f, 640f));
            CreateText("Title", mPanel.transform, displayFont, "Starlight Island Map", 36, FontStyle.Bold, InkBrown).GetComponent<RectTransform>().anchoredPosition = new Vector2(-240f, 255f);
            Button mClose = CreateMenuButton("Close", mPanel.transform, pillMint, bodyFont, "Close", new Vector2(370f, 255f), new Vector2(120f, 46f));
            GameObject mList = CreateVerticalList("MapList", mPanel.transform, new Vector2(0f, -25f), new Vector2(860f, 440f));

            var ui = parent.gameObject.AddComponent<QuestsAndMapPanelUI>();
            WireSerialized(ui, so =>
            {
                so.FindProperty("questsRoot").objectReferenceValue = qOverlay;
                so.FindProperty("questsCloseButton").objectReferenceValue = qClose;
                so.FindProperty("questsListContainer").objectReferenceValue = qList.transform;
                so.FindProperty("mapRoot").objectReferenceValue = mOverlay;
                so.FindProperty("mapCloseButton").objectReferenceValue = mClose;
                so.FindProperty("mapListContainer").objectReferenceValue = mList.transform;
                so.FindProperty("cardSprite").objectReferenceValue = cloudCard;
                so.FindProperty("uiFont").objectReferenceValue = bodyFont;
            });
            return ui;
        }

        private static PauseMenuUI BuildPauseMenu(Transform parent, Sprite cloudCard, Sprite pillGold, Sprite pillMint, Sprite pillLav, Sprite pillPink, Font bodyFont, Font displayFont, SettingsPanelUI settingsPanel)
        {
            GameObject pOverlay = CreateDimOverlay("PauseOverlay", parent);
            GameObject pCard = CreateSlicedImage("PauseCard", pOverlay.transform, cloudCard, Color.white, new Vector2(460f, 540f));
            CreateText("Title", pCard.transform, displayFont, "Paused", 40, FontStyle.Bold, InkBrown).GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 200f);

            Button resume = CreateMenuButton("Resume", pCard.transform, pillMint, bodyFont, "Resume", new Vector2(0f, 110f), new Vector2(300f, 56f));
            Button settings = CreateMenuButton("Settings", pCard.transform, pillLav, bodyFont, "Settings", new Vector2(0f, 38f), new Vector2(300f, 56f));
            Button controls = CreateMenuButton("Controls", pCard.transform, pillGold, bodyFont, "Controls", new Vector2(0f, -34f), new Vector2(300f, 56f));
            Button saveNow = CreateMenuButton("SaveNow", pCard.transform, pillGold, bodyFont, "Save Now", new Vector2(0f, -106f), new Vector2(300f, 56f));
            Button titleBtn = CreateMenuButton("TitleScreen", pCard.transform, pillPink, bodyFont, "Title Screen", new Vector2(0f, -178f), new Vector2(300f, 56f));

            GameObject cOverlay = CreateDimOverlay("ControlsOverlay", parent);
            GameObject cCard = CreateSlicedImage("ControlsCard", cOverlay.transform, cloudCard, Color.white, new Vector2(620f, 440f));
            CreateText("Title", cCard.transform, displayFont, "Controls", 36, FontStyle.Bold, InkBrown).GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 155f);
            CreateText("Body", cCard.transform, bodyFont,
                "WASD / Arrows — Move\nQ / E — Rotate Camera\nSpace / Left-Click — Cast & Reel\nF — Inspect Signs / Talk\nTab / B / Q / M — Pocket / Atlas / Quests / Map\nEsc — Pause",
                20, FontStyle.Normal, InkBrown).GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 5f);
            Button cBack = CreateMenuButton("Back", cCard.transform, pillMint, bodyFont, "Back", new Vector2(0f, -150f), new Vector2(200f, 50f));

            var ui = parent.gameObject.AddComponent<PauseMenuUI>();
            WireSerialized(ui, so =>
            {
                so.FindProperty("pauseRoot").objectReferenceValue = pOverlay;
                so.FindProperty("controlsRoot").objectReferenceValue = cOverlay;
                so.FindProperty("resumeButton").objectReferenceValue = resume;
                so.FindProperty("settingsButton").objectReferenceValue = settings;
                so.FindProperty("controlsButton").objectReferenceValue = controls;
                so.FindProperty("controlsBackButton").objectReferenceValue = cBack;
                so.FindProperty("saveNowButton").objectReferenceValue = saveNow;
                so.FindProperty("titleScreenButton").objectReferenceValue = titleBtn;
                so.FindProperty("settingsPanel").objectReferenceValue = settingsPanel;
                so.FindProperty("mainMenuSceneName").stringValue = "MainMenu";
            });
            return ui;
        }

        private static SettingsPanelUI BuildSettingsPanel(Transform parent, Sprite cloudLarge, Sprite pillMint, Font bodyFont)
        {
            GameObject overlay = CreateDimOverlay("SettingsOverlay", parent);
            GameObject card = CreateSlicedImage("SettingsCard", overlay.transform, cloudLarge, Color.white, new Vector2(660f, 580f));
            CreateText("Title", card.transform, bodyFont, "Settings", 36, FontStyle.Bold, InkBrown).GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 225f);

            (Slider mSl, Text mVal) = CreateSliderRow("Master Volume", card.transform, bodyFont, 140f);
            (Slider muSl, Text muVal) = CreateSliderRow("Music Volume", card.transform, bodyFont, 75f);
            (Slider sSl, Text sVal) = CreateSliderRow("SFX Volume", card.transform, bodyFont, 10f);

            Toggle fsTog = CreateToggleRow("Fullscreen", card.transform, bodyFont, -60f);
            Toggle blTog = CreateToggleRow("Bloom Glow", card.transform, bodyFont, -112f);
            Toggle shTog = CreateToggleRow("Screen Shake", card.transform, bodyFont, -164f);
            Button closeBtn = CreateMenuButton("Close", card.transform, pillMint, bodyFont, "Save & Close", new Vector2(0f, -225f), new Vector2(220f, 52f));

            var ui = overlay.AddComponent<SettingsPanelUI>();
            WireSerialized(ui, so =>
            {
                so.FindProperty("root").objectReferenceValue = overlay;
                so.FindProperty("masterSlider").objectReferenceValue = mSl;
                so.FindProperty("masterValueText").objectReferenceValue = mVal;
                so.FindProperty("musicSlider").objectReferenceValue = muSl;
                so.FindProperty("musicValueText").objectReferenceValue = muVal;
                so.FindProperty("sfxSlider").objectReferenceValue = sSl;
                so.FindProperty("sfxValueText").objectReferenceValue = sVal;
                so.FindProperty("fullscreenToggle").objectReferenceValue = fsTog;
                so.FindProperty("bloomToggle").objectReferenceValue = blTog;
                so.FindProperty("screenShakeToggle").objectReferenceValue = shTog;
                so.FindProperty("closeButton").objectReferenceValue = closeBtn;
            });
            return ui;
        }

        private static OnboardingCardUI BuildOnboardingCard(Transform parent, Sprite cloudCard, Sprite pillGold, Sprite pillMint, Font bodyFont, Font displayFont)
        {
            GameObject card = CreateSlicedImage("OnboardingCard", parent, cloudCard, Color.white, new Vector2(540f, 200f));
            RectTransform rt = card.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.anchoredPosition = new Vector2(0f, 28f);

            GameObject badge = CreateSlicedImage("StepBadge", card.transform, pillGold, Color.white, new Vector2(140f, 32f));
            badge.GetComponent<RectTransform>().anchoredPosition = new Vector2(-180f, 66f);
            Text stepTxt = CreateText("StepText", badge.transform, bodyFont, "GUIDE 1 / 3", 15, FontStyle.Bold, InkBrown);
            Text titleTxt = CreateText("Title", card.transform, displayFont, "Explore Starlight Pier", 22, FontStyle.Bold, InkBrown);
            titleTxt.GetComponent<RectTransform>().anchoredPosition = new Vector2(40f, 66f);
            Text bodyTxt = CreateText("Body", card.transform, bodyFont, "", 16, FontStyle.Normal, InkBrown);
            bodyTxt.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 8f);
            bodyTxt.GetComponent<RectTransform>().sizeDelta = new Vector2(480f, 64f);

            Button nextBtn = CreateMenuButton("Next", card.transform, pillMint, bodyFont, "Next", new Vector2(160f, -58f), new Vector2(140f, 40f));
            Button skipBtn = CreateMenuButton("Skip", card.transform, pillGold, bodyFont, "Skip", new Vector2(10f, -58f), new Vector2(120f, 40f));

            var ui = card.AddComponent<OnboardingCardUI>();
            WireSerialized(ui, so =>
            {
                so.FindProperty("root").objectReferenceValue = card;
                so.FindProperty("stepBadgeText").objectReferenceValue = stepTxt;
                so.FindProperty("titleText").objectReferenceValue = titleTxt;
                so.FindProperty("bodyText").objectReferenceValue = bodyTxt;
                so.FindProperty("nextButton").objectReferenceValue = nextBtn;
                so.FindProperty("nextButtonText").objectReferenceValue = nextBtn.GetComponentInChildren<Text>();
                so.FindProperty("skipButton").objectReferenceValue = skipBtn;
            });
            return ui;
        }

        private static (Button btn, GameObject dot) CreateHudIconButton(string name, Transform parent, Sprite pillSprite, Sprite iconSprite, Vector2 anchoredPos)
        {
            GameObject go = CreateSlicedImage(name, parent, pillSprite, Color.white, new Vector2(74f, 58f));
            AnchorTopRight(go.GetComponent<RectTransform>(), anchoredPos);
            Button btn = go.AddComponent<Button>();
            CreateImage("Icon", go.transform, iconSprite, Color.white, new Vector2(34f, 34f));

            GameObject dot = CreateImage("UnreadDot", go.transform, null, BerryPink, new Vector2(14f, 14f));
            RectTransform drt = dot.GetComponent<RectTransform>();
            drt.anchorMin = drt.anchorMax = new Vector2(1f, 1f);
            drt.anchoredPosition = new Vector2(-8f, -8f);
            return (btn, dot);
        }

        private static (Slider slider, Text valueText) CreateSliderRow(string label, Transform parent, Font font, float y)
        {
            Text lbl = CreateText($"{label}Label", parent, font, label, 20, FontStyle.Bold, InkBrown);
            lbl.alignment = TextAnchor.MiddleLeft;
            lbl.GetComponent<RectTransform>().anchoredPosition = new Vector2(-170f, y);
            lbl.GetComponent<RectTransform>().sizeDelta = new Vector2(200f, 36f);

            var slGo = new GameObject($"{label}Slider", typeof(RectTransform), typeof(Slider));
            slGo.transform.SetParent(parent, false);
            var slRt = slGo.GetComponent<RectTransform>();
            slRt.anchoredPosition = new Vector2(40f, y);
            slRt.sizeDelta = new Vector2(220f, 24f);
            var bg = CreateImage("Background", slGo.transform, null, new Color(0.85f, 0.80f, 0.72f, 1f), Vector2.zero);
            StretchFull(bg.GetComponent<RectTransform>());
            var handle = CreateImage("Handle", slGo.transform, null, MintTeal, new Vector2(24f, 24f));
            var sl = slGo.GetComponent<Slider>();
            sl.targetGraphic = handle.GetComponent<Image>();
            sl.handleRect = handle.GetComponent<RectTransform>();

            Text val = CreateText($"{label}Val", parent, font, "100%", 18, FontStyle.Bold, InkBrown);
            val.GetComponent<RectTransform>().anchoredPosition = new Vector2(210f, y);
            val.GetComponent<RectTransform>().sizeDelta = new Vector2(80f, 36f);
            return (sl, val);
        }

        private static Toggle CreateToggleRow(string label, Transform parent, Font font, float y)
        {
            var go = new GameObject($"{label}Toggle", typeof(RectTransform), typeof(Toggle));
            go.transform.SetParent(parent, false);
            go.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, y);
            go.GetComponent<RectTransform>().sizeDelta = new Vector2(360f, 36f);
            var bg = CreateImage("Box", go.transform, null, CloudCream, new Vector2(28f, 28f));
            bg.GetComponent<RectTransform>().anchoredPosition = new Vector2(-140f, 0f);
            var check = CreateImage("Check", bg.transform, null, MintTeal, new Vector2(18f, 18f));
            var tog = go.GetComponent<Toggle>();
            tog.targetGraphic = bg.GetComponent<Image>();
            tog.graphic = check.GetComponent<Image>();
            Text lbl = CreateText("Label", go.transform, font, label, 20, FontStyle.Bold, InkBrown);
            lbl.alignment = TextAnchor.MiddleLeft;
            lbl.GetComponent<RectTransform>().anchoredPosition = new Vector2(30f, 0f);
            return tog;
        }

        private static GameObject CreateVerticalList(string name, Transform parent, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(VerticalLayoutGroup));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var vlg = go.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 10f;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlHeight = false;
            vlg.childControlWidth = false;
            return go;
        }

        private static GameObject CreateDimOverlay(string name, Transform parent)
        {
            GameObject go = CreateImage(name, parent, null, new Color(0.10f, 0.11f, 0.24f, 0.62f), Vector2.zero);
            StretchFull(go.GetComponent<RectTransform>());
            return go;
        }

        private static Button CreateMenuButton(string name, Transform parent, Sprite sprite, Font font, string label, Vector2 pos, Vector2 size)
        {
            GameObject go = CreateSlicedImage(name, parent, sprite, Color.white, size);
            go.GetComponent<RectTransform>().anchoredPosition = pos;
            Button btn = go.AddComponent<Button>();
            CreateText("Label", go.transform, font, label, 22, FontStyle.Bold, InkBrown);
            return btn;
        }

        private static GameObject CreateOverlayCanvas(string name, int sortOrder)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var c = go.GetComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = sortOrder;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            return go;
        }

        private static void EnsureEventSystem()
        {
            if (UnityEngine.Object.FindAnyObjectByType<EventSystem>() != null) return;
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        }

        private static GameObject CreateSlicedImage(string name, Transform parent, Sprite sprite, Color color, Vector2 size)
        {
            GameObject go = CreateImage(name, parent, sprite, color, size);
            if (sprite != null) go.GetComponent<Image>().type = Image.Type.Sliced;
            return go;
        }

        private static GameObject CreateImage(string name, Transform parent, Sprite sprite, Color color, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<RectTransform>().sizeDelta = size;
            var img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            return go;
        }

        private static Text CreatePositionedText(
            string name,
            Transform parent,
            Font font,
            string text,
            int size,
            FontStyle style,
            Color color,
            Vector2 anchoredPos,
            Vector2 sizeDelta,
            TextAnchor alignment = TextAnchor.MiddleCenter)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = sizeDelta;
            var t = go.GetComponent<Text>();
            t.font = font;
            t.text = text;
            t.fontSize = size;
            t.fontStyle = style;
            t.alignment = alignment;
            t.color = color;
            return t;
        }

        private static Text CreateText(string name, Transform parent, Font font, string text, int size, FontStyle style, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            StretchFull(go.GetComponent<RectTransform>());
            var t = go.GetComponent<Text>();
            t.font = font;
            t.text = text;
            t.fontSize = size;
            t.fontStyle = style;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = color;
            return t;
        }

        private static void StretchFull(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static void AnchorTopLeft(RectTransform rt, Vector2 pos)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = pos;
        }

        private static void AnchorTopRight(RectTransform rt, Vector2 pos)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(1f, 1f);
            rt.anchoredPosition = pos;
        }

        private static void AnchorBottomLeft(RectTransform rt, Vector2 pos)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 0f);
            rt.pivot = new Vector2(0f, 0f);
            rt.anchoredPosition = pos;
        }

        private static void AnchorBottomRight(RectTransform rt, Vector2 pos)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(1f, 0f);
            rt.pivot = new Vector2(1f, 0f);
            rt.anchoredPosition = pos;
        }

        private static Font LoadFont(string path)
        {
            Font f = AssetDatabase.LoadAssetAtPath<Font>(path);
            return f != null ? f : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        private static Sprite LoadSprite(string path) => AssetDatabase.LoadAssetAtPath<Sprite>(path);

        private static void WireSerialized(UnityEngine.Object target, Action<SerializedObject> configure)
        {
            var so = new SerializedObject(target);
            configure(so);
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}

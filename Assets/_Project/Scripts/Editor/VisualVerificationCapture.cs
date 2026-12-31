using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace StarFishing.Editor
{
    /// <summary>
    /// Renders multi-angle verification screenshots of World_Beta.unity via a dedicated URP camera
    /// with post-processing enabled so we can inspect every asset, shader, water reflection, and character angle.
    /// </summary>
    public static class VisualVerificationCapture
    {
        private const string OutDir = "/Users/adam/.gemini/antigravity/brain/74cd04fb-e628-45e6-9798-7d26ecc5d668/screenshots";

        [MenuItem("Star Fishing/Capture Multi-Angle Visual Verification Screenshots")]
        public static void CaptureAllAngles()
        {
            Directory.CreateDirectory(OutDir);
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/World_Beta.unity", OpenSceneMode.Single);

            // Hide screen-space overlay HUD during pure 3D beauty shots
            Canvas hud = Object.FindFirstObjectByType<Canvas>();
            if (hud != null) hud.enabled = false;

            GameObject camGo = new GameObject("VerificationCamera");
            Camera cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = 42f;
            cam.nearClipPlane = 0.15f;
            cam.farClipPlane = 180f;
            cam.clearFlags = CameraClearFlags.Skybox;
            UniversalAdditionalCameraData urpCam = camGo.AddComponent<UniversalAdditionalCameraData>();
            urpCam.renderPostProcessing = true;
            urpCam.requiresDepthOption = CameraOverrideOption.On;
            urpCam.requiresColorOption = CameraOverrideOption.On;
            urpCam.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;

            try
            {
                // Warm-up render so URP lighting, shadow maps, and depth texture initialize cleanly before Shot 1
                cam.transform.position = new Vector3(-3.2f, 8.8f, -10.5f);
                cam.transform.LookAt(new Vector3(-0.8f, 1.4f, 0.5f));
                RenderTexture warmupRt = new RenderTexture(256, 144, 24, RenderTextureFormat.ARGB32);
                cam.targetTexture = warmupRt;
                cam.Render();
                cam.targetTexture = null;
                warmupRt.Release();
                Object.DestroyImmediate(warmupRt);

                // 1. Main Animal Crossing 3/4 Gameplay View
                CaptureAngle(cam, "01_gameplay_3quarter.png",
                    new Vector3(-3.4f, 9.43f, -11.2f),
                    new Vector3(-1.4f, 1.63f, 0.8f), 42f);

                // 2. Pier Fishing Vista (looking out along the pier over the starry water & sunset sky)
                CaptureAngle(cam, "02_pier_fishing_vista.png",
                    new Vector3(0.5f, 4.4f, -6.4f),
                    new Vector3(9.5f, 1.6f, 0.5f), 45f);

                // 3. Close-Up Portrait of Sculpted Chibi Star-Angler & Lantern Rod
                CaptureAngle(cam, "03_chibi_closeup.png",
                    new Vector3(1.25f, 2.35f, -1.75f),
                    new Vector3(-1.5f, 1.65f, 0.0f), 36f);

                // 4. Lighthouse Bluff, Observatory, Blossom Trees & Plaza Vista
                CaptureAngle(cam, "04_landmarks_village.png",
                    new Vector3(2.8f, 5.8f, -8.5f),
                    new Vector3(-6.8f, 2.2f, 1.4f), 44f);

                // 5. Starry Water Shoreline, Pier Pilings, Foam & Reflections
                CaptureAngle(cam, "05_water_shoreline.png",
                    new Vector3(11.8f, 2.8f, -6.8f),
                    new Vector3(3.2f, 0.6f, 0.8f), 44f);

                // 6. High Miniature Diorama Overview
                CaptureAngle(cam, "06_diorama_overview.png",
                    new Vector3(4.5f, 14.5f, -17.5f),
                    new Vector3(-1.2f, 0.8f, 0.0f), 40f);
            }
            finally
            {
                Object.DestroyImmediate(camGo);
                if (hud != null) hud.enabled = true;
            }

            Debug.Log($"[VisualVerificationCapture] Captured 6 multi-angle screenshots to {OutDir}");
        }

        private static void CaptureAngle(Camera cam, string fileName, Vector3 pos, Vector3 lookAt, float fov)
        {
            const int width = 1280;
            const int height = 720;

            cam.fieldOfView = fov;
            cam.transform.position = pos;
            cam.transform.LookAt(lookAt);

            RenderTexture rt = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            rt.antiAliasing = 4;
            rt.Create();

            cam.targetTexture = rt;
            cam.Render();

            RenderTexture prev = RenderTexture.active;
            RenderTexture.active = rt;
            Texture2D tex = new Texture2D(width, height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            tex.Apply();

            cam.targetTexture = null;
            RenderTexture.active = prev;
            rt.Release();
            Object.DestroyImmediate(rt);

            string fullPath = Path.Combine(OutDir, fileName);
            File.WriteAllBytes(fullPath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            Debug.Log($"[VisualVerificationCapture] Saved {fullPath}");
        }
    }
}

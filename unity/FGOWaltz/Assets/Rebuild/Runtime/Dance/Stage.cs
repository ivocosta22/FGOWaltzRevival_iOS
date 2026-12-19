// Stage helpers shared by the dance and Home: load a map scene additively and apply its MapSetting.
using System.Collections;
using Dress.Map;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Rebuild.Dance
{
    public static class Stage
    {
        /// Loads the map scene additively, makes it active (its lightmaps and render settings) and
        /// disables any preview cameras it carries.
        public static IEnumerator Load(string mapScene)
        {
            yield return SceneManager.LoadSceneAsync(mapScene, LoadSceneMode.Additive);
            var map = SceneManager.GetSceneByName(mapScene);
            SceneManager.SetActiveScene(map);
            foreach (var cam in Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))
                if (cam.gameObject.scene == map) cam.enabled = false;
        }

        public static void Apply(MapSetting mapSetting, Transform parent)
        {
            if (mapSetting == null) return;
            // Characters get a flat ambient term in their SH (the toon shader reads ShadeSH9).
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = mapSetting.ambientColor;
            var sh = new SphericalHarmonicsL2();
            sh.AddAmbientLight(mapSetting.ambientColor);
            RenderSettings.ambientProbe = sh;
            RenderSettings.fog = mapSetting.fog;
            RenderSettings.fogColor = mapSetting.fogColor;
            RenderSettings.fogMode = mapSetting.fogMode;
            RenderSettings.fogDensity = mapSetting.fogDensity;
            RenderSettings.fogStartDistance = mapSetting.fogStartDistance;
            RenderSettings.fogEndDistance = mapSetting.fogEndDistance;
            if (mapSetting.charaLightPrefab != null)
            {
                var rig = Object.Instantiate(mapSetting.charaLightPrefab, parent);
                // the character lights reach layer 20 (the dress prefabs' layer); our dancers are
                // moved to 21 for their own camera: the lights (and their shadows) follow them there
                foreach (var l in rig.GetComponentsInChildren<Light>(true))
                {
                    if ((l.cullingMask & (1 << DancePostProcess.DancerExtraLayer)) != 0) l.cullingMask |= 1 << DancePostProcess.DancerLayer;
                    if (ShadowDebug && l.shadows != LightShadows.None) l.shadowStrength = 1f;
                    Debug.Log($"[Light] {l.name}: {(l.isActiveAndEnabled ? "on" : "off")} {l.type} x{l.intensity} shadows {l.shadows} strength {l.shadowStrength} mask {l.cullingMask} render {l.renderMode}");
                }
            }
        }

        /// The dance camera lens (and the Home cameras'): FOV 48.57, clip 0.01 to 10000.
        public static void SetLens(Camera cam)
        {
            cam.fieldOfView = 48.57283f;
            cam.nearClipPlane = 0.01f;
            cam.farClipPlane = 10000f;
        }

        static readonly int NowTimeId = Shader.PropertyToID("_NowTime");

        public static void UpdateTime(float time)
        {
            Shader.SetGlobalFloat(NowTimeId, time);
        }

        /// Test: env SHADOW_DEBUG=1 puts the character lights' shadows at full strength.
        static readonly bool ShadowDebug = System.Environment.GetEnvironmentVariable("SHADOW_DEBUG") == "1";

        public static bool ClothEnabled =>
            System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-noCloth") < 0 &&
            System.Environment.GetEnvironmentVariable("NO_CLOTH") != "1";
    }
}

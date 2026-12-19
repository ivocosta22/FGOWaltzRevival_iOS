// The Graphics setting, as the original's GraphicSetting prefab (GameObject/GraphicSetting.prefab)
// defines it, applied by GraphicSetting.SetGraphicQualitySetting:
//                 post-processing  realtime shadows  resolution  frame rate
//   Low (0)       off              off               60 %        30
//   Standard (1)  on               on                85 %        30
//   High (2)      on               on                100 %       60
// Post-processing is read by DancePostProcess. The shadows are the character lights' realtime
// shadows (QualitySettings at the project's level: Medium, hard, as the Android build); the
// floor drop shadow (DropShadow) shows at every level. CameraWorker.UpdateShadowDistance sets
// the shadow distance from the camera's distance to its target: 0.65..1.6 m maps to the
// ShadowSetting of the current shadow resolution (Low: 1.2..4 m, others 1..4 m).
using UnityEngine;

namespace Rebuild.UI
{
    public static class GraphicsQuality
    {
        static readonly float[] ResolutionRate = { 0.6f, 0.85f, 1f };
        static readonly float[] ShadowDistanceMin = { 1.2f, 1f, 1f, 1f }; // by ShadowResolution
        const float ShadowDistanceMax = 4f, TargetMin = 0.65f, TargetMax = 1.6f;

        static int nativeW, nativeH, applied = -1;
        static ShadowQuality projectShadows;

        public static int Level => Mathf.Clamp(Data.SaveStore.Setting.Graphics, 0, 2);

        /// Applies the saved setting (at launch and whenever it changes).
        public static void Apply()
        {
            if (nativeW == 0)
            {
                nativeW = Screen.width; nativeH = Screen.height;
                projectShadows = QualitySettings.shadows;
                if (projectShadows == ShadowQuality.Disable) projectShadows = ShadowQuality.HardOnly;
            }
            int l = Level;
            QualitySettings.shadows = l == 0 ? ShadowQuality.Disable : projectShadows;
            Application.targetFrameRate = l == 2 ? 60 : 30;
            if (l != applied)
            {
                applied = l;
                int w = Mathf.RoundToInt(nativeW * ResolutionRate[l]), h = Mathf.RoundToInt(nativeH * ResolutionRate[l]);
                if (w != Screen.width || h != Screen.height) Screen.SetResolution(w, h, true);
                Debug.Log($"[Graphics] level {l}: shadows {QualitySettings.shadows}, {w}x{h}, {Application.targetFrameRate} fps");
            }
        }

        /// CameraWorker.UpdateShadowDistance: targetLength is the camera's distance to its target.
        public static void UpdateShadowDistance(float targetLength)
        {
            float t = Mathf.Clamp01((targetLength - TargetMin) / (TargetMax - TargetMin));
            float min = ShadowDistanceMin[Mathf.Clamp((int)QualitySettings.shadowResolution, 0, 3)];
            QualitySettings.shadowDistance = Mathf.Lerp(min, ShadowDistanceMax, t);
        }
    }
}

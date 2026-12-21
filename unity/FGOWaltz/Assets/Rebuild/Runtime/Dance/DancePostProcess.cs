// The dance camera's post-processing, rebuilt from Dress.Core.Graphics.CustomPostProcess / CameraWorker.
// The original renders the stage (map camera, MapSetting.mapPostProcessSetting: depth of field) and the
// dancers (main camera, mainPostProcessSetting: bloom) separately; the rebuild has one camera, so both
// settings run on it, DoF first, then bloom.
//   DoF (CustomPostProcess.RenderDof): the setting is lerped between DofFocusMin/MaxSetting by
//   clamp01((targetLength − MinDistance)/(MaxDistance − MinDistance)) (GetDofDistanceRatio), where
//   targetLength = camera → dofTarget distance. Three mips, each half the previous size, blurred H+V with
//   _Factor = (i·k + 1) × intensity (k is a constant I couldn't read; assumed 1). Shader params:
//   NearRange = max(nearMax − nearMin, ε), FarRange = max(farMax − farMin, ε).
//   Bloom (RenderBloom + Hidden/FastMobileBloom, exact): ¼-size threshold prefilter, BloomBlurIterations−1
//   halvings then as many doublings (_Spread = BloomBlurSize), added × BloomIntensity. Needs HDR to matter
//   (threshold > 1), so the camera gets allowHDR.
// NO_PP=1 disables it (for comparisons).
using Dress.Core.Graphics;
using UnityEngine;

namespace Rebuild.Dance
{
    [RequireComponent(typeof(Camera))]
    public class DancePostProcess : MonoBehaviour
    {
        public CustomPostProcessSetting dof;     // map setting
        public CustomPostProcessSetting bloom;   // main setting
        public System.Func<Transform> dofTarget;   // the current lead dancer (CameraWorker.SetDofTarget)
        public Vector3 dofTargetAdjust = new Vector3(0, 1f, 0);   // assumed (CameraWorker.dofTargetAdjust)
        const float MipStep = 1f;                // assumed (constant in RenderDof)

        Material mat;
        Camera cam;
        CustomPostProcessSetting baseDof, baseBloom;
        DancePostProcess mapPP;                  // on the main camera's instance: the map camera's
        public static DancePostProcess Current;  // the main camera's instance

        /// DanceTensionUpSceneEffectSetting.mainPPSetting/mapPPSetting while the cut-in shows (CameraWorker
        /// mainPPSetting/mapPPSetting swap; timing assumed: from the cross-fade in to the cross-fade out).
        public static void Override(CustomPostProcessSetting main, CustomPostProcessSetting map)
        {
            var c = Current;
            if (!c) return;
            if (main) c.Use(main);
            if (map && c.mapPP) c.mapPP.Use(map);
        }
        public static void ClearOverride()
        {
            var c = Current;
            if (!c) return;
            c.Use(c.baseBloom);
            if (c.mapPP) c.mapPP.Use(c.mapPP.baseDof);
        }

        void Use(CustomPostProcessSetting s) { dof = bloom = s; Refresh(); }

        void Refresh()
        {
            if (dof && dof.DofEnabled) cam.depthTextureMode |= DepthTextureMode.Depth;
            if (bloom && bloom.BloomEnabled) cam.allowHDR = true;
        }

        // Dancers render on their own camera, as in the original (CameraWorker.mainCamera vs mapCamera), so the
        // stage's depth of field never blurs them. The dress prefabs use layers 0 and 20; dancers get 21 at spawn.
        public const int DancerLayer = 21, DancerExtraLayer = 20;
        public const int DancerMask = (1 << DancerLayer) | (1 << DancerExtraLayer);
        public const int MapLayer = 22;   // the map scene's geometry (the original's "Map" layer), drawn by the map camera

        /// Moves a dancer (and anything parented to it later via this call) onto the dancer layer.
        public static void MarkDancer(GameObject go)
        {
            if (!go) return;
            foreach (var t in go.GetComponentsInChildren<Transform>(true))
                if (t.gameObject.layer != DancerExtraLayer) t.gameObject.layer = DancerLayer;
        }

        Camera mainCam;   // set on the map camera's instance: the lens is copied from it each frame

        void LateUpdate()
        {
            if (!mainCam) return;
            cam.fieldOfView = mainCam.fieldOfView;
            cam.nearClipPlane = mainCam.nearClipPlane;
            cam.farClipPlane = mainCam.farClipPlane;
        }

        /// Splits the dance camera: a "Map Camera" child renders everything but the dancers with DoF
        /// (mapPostProcessSetting), then the Main Camera renders the dancers over it (depth cleared) and
        /// blooms the result (mainPostProcessSetting).
        public static DancePostProcess Attach(Camera cam, object mapSetting, System.Func<Transform> target)
        {
            if (!cam || mapSetting == null || System.Environment.GetEnvironmentVariable("NO_PP") == "1") return null;
            var sh = Resources.Load<Shader>("Shaders/DancePostProcess");
            if (!sh || !sh.isSupported) { Debug.LogWarning("[PostProcess] shader missing"); return null; }

            // The original's MapLoader moves the stage to the "Map" layer, the map camera's only layer, but
            // leaves its particle systems on Default. The main camera draws Default and the rest, so the
            // stage particles and every effect spawned later (skills, Tricks) stay sharp and bloom.
            var stage = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (r.gameObject.scene == stage && !(r is ParticleSystemRenderer) && (DancerMask & (1 << r.gameObject.layer)) == 0)
                    r.gameObject.layer = MapLayer; // the dancers, spawned into the active (map) scene, stay theirs
            int mapMask = (1 << MapLayer) | (1 << DropShadow.ReceiverLayer);

            var mapGo = new GameObject("Map Camera");
            mapGo.transform.SetParent(cam.transform, false);
            var mapCam = mapGo.AddComponent<Camera>();
            mapCam.CopyFrom(cam);
            mapCam.depth = cam.depth - 1;
            mapCam.cullingMask = mapMask;
            cam.clearFlags = CameraClearFlags.Depth;
            cam.cullingMask &= ~mapMask;

            var dofPP = mapGo.AddComponent<DancePostProcess>();
            dofPP.mat = new Material(sh);
            dofPP.cam = mapCam;
            dofPP.mainCam = cam;
            dofPP.dof = Data.GameData.Field<CustomPostProcessSetting>(mapSetting, "mapPostProcessSetting");
            dofPP.dofTarget = target;
            dofPP.bloom = dofPP.dof;
            dofPP.baseDof = dofPP.baseBloom = dofPP.dof;
            dofPP.Refresh();

            var pp = cam.gameObject.AddComponent<DancePostProcess>();
            pp.mat = new Material(sh);
            pp.cam = cam;
            pp.mapPP = dofPP;
            pp.bloom = Data.GameData.Field<CustomPostProcessSetting>(mapSetting, "mainPostProcessSetting");
            pp.dof = pp.bloom;
            pp.dofTarget = target;
            pp.baseDof = pp.baseBloom = pp.bloom;
            pp.Refresh();
            Current = pp;
            if (cam.allowHDR) mapCam.allowHDR = true;
            // GraphicSetting: Low (the original's default, UserSettingData.GraphicsInit) has
            // postProcessingEnabled off: no DoF, no bloom
            if (Data.SaveStore.Setting.Graphics <= 0) { dofPP.enabled = false; pp.enabled = false; Debug.Log("[PostProcess] graphics Low: post-processing off"); }
            Debug.Log($"[PostProcess] map camera dof {(dofPP.dof ? dofPP.dof.name + " " + dofPP.dof.DofEnabled : "none")}, main camera bloom {(pp.bloom ? pp.bloom.name + " " + pp.bloom.BloomEnabled : "none")}");
            return pp;
        }

        static float Lerp(CustomPostProcessSetting s, float r, System.Func<CustomPostProcessSetting.DofSetting, float> f)
        {
            float a = s.DofFocusMinSetting != null ? f(s.DofFocusMinSetting) : 0;
            float b = s.DofFocusMaxSetting != null ? f(s.DofFocusMaxSetting) : a;
            return Mathf.Lerp(a, b, r);
        }

        bool loggedFormat;
        void OnRenderImage(RenderTexture src, RenderTexture dst)
        {
            bool doDof = dof && dof.DofEnabled && !DofSuspended, doBloom = bloom && bloom.BloomEnabled;
            if (!loggedFormat) { loggedFormat = true; Debug.Log($"[PostProcess] {name}: source {src.format} {src.width}x{src.height}, allowHDR {GetComponent<Camera>()?.allowHDR}, bloom {doBloom} (threshold {(bloom ? bloom.BloomThreshold : 0)}), dof {doDof}"); }
            if (!mat || (!doDof && !doBloom)) { Graphics.Blit(src, dst); return; }
            var cur = src;
            RenderTexture dofOut = null;
            if (doDof)
            {
                dofOut = RenderTexture.GetTemporary(src.descriptor);
                RenderDof(src, dofOut);
                cur = dofOut;
            }
            if (doBloom) RenderBloom(cur, dst);
            else Graphics.Blit(cur, dst);
            if (dofOut) RenderTexture.ReleaseTemporary(dofOut);
        }

        public static bool DofSuspended;
        /// 0..1 strength: 0 through the entrance, 1 from the cut to the dance's opening frame.
        public static float DofWeight = 1f;
        /// How far the blend runs into the blur levels (tuned against Android; test env DOF_SCALE).
        static readonly float DofScale = float.TryParse(System.Environment.GetEnvironmentVariable("DOF_SCALE"),
            System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var ds) ? ds : 0.42f;

        void RenderDof(RenderTexture src, RenderTexture dst)
        {
            var tt = dofTarget?.Invoke();
            float target = tt ? Vector3.Distance(cam.transform.position, tt.position + dofTargetAdjust) : dof.DofFocusMinDistance;
            float r = dof.DofFocusMaxDistance == dof.DofFocusMinDistance ? 0
                : Mathf.Clamp01((target - dof.DofFocusMinDistance) / (dof.DofFocusMaxDistance - dof.DofFocusMinDistance));
            float intensity = Lerp(dof, r, d => d.intensity);
            float nearMin = Lerp(dof, r, d => d.nearMinLength), nearMax = Lerp(dof, r, d => d.nearMaxLength);
            float farMin = Lerp(dof, r, d => d.farMinLength), farMax = Lerp(dof, r, d => d.farMaxLength);

            // the blur steps are in texels: scaled so it looks the same on a denser screen than Android's 1080
            float density = Mathf.Max(1f, Mathf.Min(src.width, src.height) / 1080f);
            var mips = new RenderTexture[3];
            var prev = src;
            for (int i = 0; i < 3; i++)
            {
                int w = Mathf.Max(1, prev.width / 2), h = Mathf.Max(1, prev.height / 2);
                var tmp = RenderTexture.GetTemporary(w, h, 0, src.format);
                mips[i] = RenderTexture.GetTemporary(w, h, 0, src.format);
                Graphics.Blit(prev, tmp);
                mat.SetFloat("_Factor", (i * MipStep + 1) * intensity * density);
                Graphics.Blit(tmp, mips[i], mat, 0);
                Graphics.Blit(mips[i], tmp, mat, 1);
                Graphics.Blit(tmp, mips[i]);
                RenderTexture.ReleaseTemporary(tmp);
                prev = mips[i];
            }
            mat.SetFloat("_DofWeight", Mathf.Clamp01(DofWeight));
            mat.SetFloat("_DofScale", DofScale);
            mat.SetFloat("_TargetLength", target);
            mat.SetFloat("_NearMinLength", nearMin);
            mat.SetFloat("_NearRangeLength", Mathf.Max(nearMax - nearMin, 0.0001f));
            mat.SetFloat("_FarMinLength", farMin);
            mat.SetFloat("_FarRangeLength", Mathf.Max(farMax - farMin, 0.0001f));
            mat.SetTexture("_MipmapTex0", mips[0]);
            mat.SetTexture("_MipmapTex1", mips[1]);
            mat.SetTexture("_MipmapTex2", mips[2]);
            Graphics.Blit(src, dst, mat, 2);
            foreach (var m in mips) RenderTexture.ReleaseTemporary(m);
        }

        void RenderBloom(RenderTexture src, RenderTexture dst)
        {
            // CustomPostProcess.RenderBloom: ¼-size prefilter, (iterations − 1) halvings, as many doublings.
            mat.SetFloat("_Spread", bloom.BloomBlurSize);
            mat.SetVector("_ThresholdParams", new Vector4(1, -bloom.BloomThreshold, 0, 0));
            var cur = RenderTexture.GetTemporary(Mathf.Max(1, src.width / 4), Mathf.Max(1, src.height / 4), 0, src.format);
            Graphics.Blit(src, cur, mat, 3);
            int steps = bloom.BloomBlurIterations - 1;
            for (int i = 0; i < steps; i++)
            {
                var n = RenderTexture.GetTemporary(Mathf.Max(1, cur.width / 2), Mathf.Max(1, cur.height / 2), 0, src.format);
                Graphics.Blit(cur, n, mat, 4);
                RenderTexture.ReleaseTemporary(cur);
                cur = n;
            }
            for (int i = 0; i < steps; i++)
            {
                var n = RenderTexture.GetTemporary(cur.width * 2, cur.height * 2, 0, src.format);
                Graphics.Blit(cur, n, mat, 5);
                RenderTexture.ReleaseTemporary(cur);
                cur = n;
            }
            mat.SetFloat("_BloomIntensity", bloom.BloomIntensity);
            mat.SetTexture("_BloomTex", cur);
            Graphics.Blit(src, dst, mat, 6);
            RenderTexture.ReleaseTemporary(cur);
        }

        void OnDestroy() { if (mat) Destroy(mat); }
    }
}

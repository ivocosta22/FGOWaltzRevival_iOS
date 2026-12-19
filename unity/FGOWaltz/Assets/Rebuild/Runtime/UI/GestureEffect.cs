// The touch splash (Dress.UI.Common.GestureEffect, GameObject/GestureEffect.prefab, read from the ISIL):
//   touchEffectPrefab = EP_MouseFXTest_001_01_it (ParticleSystem, pooled), cameraDistance = 8.
//   Start: on touch down, MakeEffectInstance puts an instance at
//     UICamera.ScreenToWorldPoint(touch + camera.forward × cameraDistance) and plays it;
//   DragEffectBind: while the touch is held the instance follows it; on touch up it Stops (the
//     particles already emitted finish) and goes back to the pool.
//   SetActive(false) during dance play (DancePhaseStart; DancePhasePlayPause turns it on while paused).
// The original draws it with the UI camera (perspective, fov 48.57) on top of the UI. Here the UI is
// mostly Screen Space Overlay, which draws after every camera, so a private camera renders the
// particles (layer 30) into a RenderTexture shown additively by a top-most overlay canvas.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Rebuild.UI
{
    public class GestureEffect : MonoBehaviour
    {
        const int Layer = 30;
        const float CameraDistance = 8f, Fov = 48.57283f, Linger = 2.5f;
        // Size on screen: 1 = the original's distance; smaller places the effect farther away
        // (every particle and its spread shrink together). Tuned by eye on the iPhone.
        const float SplashScale = 0.6f;

        /// Set every frame by the dance while notes are playing (the original turns the effect off
        /// there); lapses by itself a frame after the setter stops (scene change).
        public static bool Suppressed
        {
            get => suppressedFrame >= Time.frameCount - 1;
            set { if (value) suppressedFrame = Time.frameCount; else suppressedFrame = -10; }
        }
        static int suppressedFrame = -10;

        static GestureEffect instance;
        GameObject prefab;
        Camera cam;
        RawImage image;
        RenderTexture rt;
        readonly Stack<ParticleSystem> pool = new Stack<ParticleSystem>();
        readonly List<(ParticleSystem ps, float until)> fading = new List<(ParticleSystem, float)>();
        ParticleSystem held;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (instance) return;
            var go = new GameObject("GestureEffect");
            DontDestroyOnLoad(go);
            instance = go.AddComponent<GestureEffect>();
        }

        void Awake()
        {
            var cat = Rebuild.Data.ContentCatalog.I;
            prefab = cat ? cat.touchEffect : null;
            if (!prefab) { enabled = false; return; }

            cam = new GameObject("GestureEffectCamera").AddComponent<Camera>();
            cam.transform.SetParent(transform, false);
            cam.transform.position = new Vector3(0, -5000, 0); // away from every scene
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0, 0, 0, 0);
            cam.cullingMask = 1 << Layer;
            cam.fieldOfView = Fov;
            cam.nearClipPlane = 0.01f;
            cam.farClipPlane = 100f;
            cam.depth = 100;
            cam.allowHDR = false;
            cam.allowMSAA = false;
            cam.enabled = false;

            var cgo = new GameObject("GestureEffectCanvas", typeof(Canvas));
            cgo.transform.SetParent(transform, false);
            var canvas = cgo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 32767;
            image = new GameObject("Image", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
            image.transform.SetParent(cgo.transform, false);
            var r = image.rectTransform;
            r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero;
            image.raycastTarget = false;
            var sh = Resources.Load<Shader>("Shaders/UIAdditive");
            if (sh) image.material = new Material(sh);
            image.enabled = false;
        }

        void EnsureTarget()
        {
            if (rt && rt.width == Screen.width && rt.height == Screen.height) return;
            if (rt) { rt.Release(); Destroy(rt); }
            rt = new RenderTexture(Screen.width, Screen.height, 16, RenderTextureFormat.ARGB32);
            rt.name = "GestureEffectRT";
            cam.targetTexture = rt;
            image.texture = rt;
        }

        static void SetLayer(Transform t)
        {
            t.gameObject.layer = Layer;
            foreach (Transform c in t) SetLayer(c);
        }

        ParticleSystem Get()
        {
            var ps = pool.Count > 0 ? pool.Pop() : null;
            if (!ps)
            {
                var go = Instantiate(prefab, transform, false);
                SetLayer(go.transform);
                ps = go.GetComponent<ParticleSystem>() ?? go.GetComponentInChildren<ParticleSystem>();
            }
            ps.gameObject.SetActive(true);
            return ps;
        }

        Vector3 World(Vector2 screen) =>
            cam.ScreenToWorldPoint(new Vector3(screen.x, screen.y, CameraDistance / SplashScale));

        static bool Down(out Vector2 pos)
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                var t = Input.GetTouch(i);
                if (t.phase == TouchPhase.Began) { pos = t.position; return true; }
            }
            pos = Input.mousePosition;
            return Input.touchCount == 0 && Input.GetMouseButtonDown(0);
        }

        static bool Held(out Vector2 pos)
        {
            if (Input.touchCount > 0) { pos = Input.GetTouch(0).position; return true; }
            pos = Input.mousePosition;
            return Input.GetMouseButton(0);
        }

        void Release(ParticleSystem ps, float now)
        {
            ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            fading.Add((ps, now + Linger));
        }

        void Update()
        {
            float now = Time.unscaledTime;
            if (Suppressed) { if (held) { Release(held, now); held = null; } }
            else
            {
                if (Down(out var p))
                {
                    if (held) Release(held, now);
                    EnsureTarget();
                    held = Get();
                    held.transform.position = World(p);
                    held.Clear(true);
                    held.Play(true);
                }
                else if (held)
                {
                    if (Held(out var hp)) held.transform.position = World(hp);
                    else { Release(held, now); held = null; }
                }
            }
            for (int i = fading.Count - 1; i >= 0; i--)
            {
                var f = fading[i];
                if (!f.ps) { fading.RemoveAt(i); continue; }
                if (now >= f.until || !f.ps.IsAlive(true))
                {
                    f.ps.gameObject.SetActive(false);
                    pool.Push(f.ps);
                    fading.RemoveAt(i);
                }
            }
            bool live = held || fading.Count > 0;
            if (cam.enabled != live) { cam.enabled = live; image.enabled = live; }
        }
    }
}

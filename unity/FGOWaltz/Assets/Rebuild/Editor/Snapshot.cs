// Command-line rendering for checking the rebuild without opening the editor UI.
//
//   Unity -batchmode -quit -projectPath <p> -executeMethod Rebuild.Snapshot.Run \
//         -snapScene <scene path> | -snapPrefab <prefab path>  -snapOut <png> [-snapCam x,y,z,lookx,looky,lookz]
//
// Not -nographics: rendering needs the GPU.
using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Rebuild
{
    public static class Snapshot
    {
        static string Arg(string name, string def = null)
        {
            var a = Environment.GetCommandLineArgs();
            for (int i = 0; i < a.Length - 1; i++)
                if (a[i] == name) return a[i + 1];
            return def;
        }

        public static void Run()
        {
            string scene = Arg("-snapScene"), prefab = Arg("-snapPrefab"), outPath = Arg("-snapOut", "snapshot.png");
            if (scene != null) EditorSceneManager.OpenScene(scene, OpenSceneMode.Single);
            else EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            Bounds bounds = new Bounds(Vector3.zero, Vector3.one);
            if (Arg("-snapAnimTime") != null)
            {
                float at = float.Parse(Arg("-snapAnimTime"));
                foreach (var an in UnityEngine.Object.FindObjectsByType<Animator>(FindObjectsSortMode.None))
                    if (an.runtimeAnimatorController != null)
                        foreach (var clip in an.runtimeAnimatorController.animationClips)
                            clip.SampleAnimation(an.gameObject, at);
            }
            if (prefab != null)
            {
                var asset = AssetDatabase.LoadAssetAtPath<GameObject>(prefab);
                if (asset == null) throw new Exception("prefab not found: " + prefab);
                var go = (GameObject)PrefabUtility.InstantiatePrefab(asset);
                if (Arg("-snapDance") != null) // pose from song 004's dance clip at this time (seconds)
                {
                    var tl = AssetDatabase.LoadAssetAtPath<Dress.Scenes.Dance.DanceAnimSetting>("Assets/GameData/Dress/Dance/004/DanceAnimSetting.asset").timeline;
                    foreach (var t in tl.GetOutputTracks())
                        if (t.name == "character")
                            foreach (var c in t.GetClips())
                                if (c.asset is UnityEngine.Timeline.AnimationPlayableAsset a && a.clip) { a.clip.SampleAnimation(go, float.Parse(Arg("-snapDance"))); break; }
                }
                if (Arg("-snapMark") != null) // "<mesh name>:<submesh>": draw that submesh in flat magenta
                {
                    var mk = Arg("-snapMark").Split(':');
                    foreach (var r in go.GetComponentsInChildren<Renderer>(true))
                    {
                        var sm = r is SkinnedMeshRenderer k ? k.sharedMesh : null;
                        if (sm == null || sm.name != mk[0]) continue;
                        var mats = r.sharedMaterials;
                        var mag = new Material(Shader.Find("Unlit/Color")); mag.color = Color.magenta;
                        mats[int.Parse(mk[1])] = mag; r.sharedMaterials = mats;
                    }
                }
                bool first = true;
                foreach (var r in go.GetComponentsInChildren<Renderer>())
                {
                    if (first) { bounds = r.bounds; first = false; } else bounds.Encapsulate(r.bounds);
                }
            }

            if (Arg("-snapSceneCams") != null) // render the scene's own enabled cameras (UI canvases included)
            {
                int sw = int.Parse(Arg("-snapW", "828")), sh = int.Parse(Arg("-snapH", "1792"));
                var srt = new RenderTexture(sw, sh, 24);
                var uiCam = Array.Find(UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None), c => c.name == "UI Camera");
                if (uiCam != null)
                    foreach (var cv in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))
                        if (cv.isRootCanvas && cv.renderMode == RenderMode.ScreenSpaceOverlay) { cv.renderMode = RenderMode.ScreenSpaceCamera; cv.worldCamera = uiCam; cv.planeDistance = 10; }
                if (uiCam != null) { uiCam.targetTexture = srt; uiCam.targetTexture = null; }
                Canvas.ForceUpdateCanvases();
                var cams = UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None);
                Array.Sort(cams, (a, b) => a.depth.CompareTo(b.depth));
                bool firstCam = true;
                foreach (var c in cams)
                {
                    if (!c.enabled || !c.gameObject.activeInHierarchy) continue;
                    var keep = c.targetTexture; c.targetTexture = srt; Canvas.ForceUpdateCanvases();
                    if (firstCam && c.clearFlags == CameraClearFlags.Depth) { RenderTexture.active = srt; GL.Clear(true, true, Color.black); }
                    c.Render(); c.targetTexture = keep; firstCam = false;
                    Debug.Log($"[Snapshot] rendered camera {c.name} depth {c.depth} mask {c.cullingMask}");
                }
                foreach (var cv in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))
                    Debug.Log($"[Snapshot] canvas {cv.name} mode {cv.renderMode} cam {(cv.worldCamera ? cv.worldCamera.name : "none")} active {cv.isActiveAndEnabled}");
                RenderTexture.active = srt;
                var stex = new Texture2D(sw, sh, TextureFormat.RGB24, false);
                stex.ReadPixels(new Rect(0, 0, sw, sh), 0, 0); stex.Apply();
                File.WriteAllBytes(outPath, stex.EncodeToPNG());
                Debug.Log($"[Snapshot] wrote {outPath}");
                return;
            }
            var camGo = new GameObject("SnapshotCamera");
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.25f, 0.25f, 0.3f);
            cam.fieldOfView = float.Parse(Arg("-snapFov", "30"));
            cam.nearClipPlane = 0.05f;
            if (Arg("-snapBg") != null) { var c = Array.ConvertAll(Arg("-snapBg").Split(','), float.Parse); cam.backgroundColor = new Color(c[0], c[1], c[2]); }
            cam.farClipPlane = 2000;
            string camArg = Arg("-snapCam");
            if (camArg != null)
            {
                var v = Array.ConvertAll(camArg.Split(','), float.Parse);
                cam.transform.position = new Vector3(v[0], v[1], v[2]);
                cam.transform.LookAt(new Vector3(v[3], v[4], v[5]));
            }
            else if (prefab != null)
            {
                float d = bounds.extents.magnitude / Mathf.Tan(15 * Mathf.Deg2Rad);
                cam.transform.position = bounds.center + new Vector3(0, 0, d);
                cam.transform.LookAt(bounds.center);
            }
            else if (Camera.main != null && Camera.main != cam)
            {
                cam.transform.SetPositionAndRotation(Camera.main.transform.position, Camera.main.transform.rotation);
                cam.clearFlags = Camera.main.clearFlags;
            }

            int w = int.Parse(Arg("-snapW", "1280")), h = int.Parse(Arg("-snapH", "720"));
            var rt = new RenderTexture(w, h, 24);
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            File.WriteAllBytes(outPath, tex.EncodeToPNG());
            Debug.Log($"[Snapshot] wrote {outPath} (bounds {bounds})");
        }
    }
}

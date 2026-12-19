// Builds Assets/Rebuild/Scenes/DancePrototype.unity (song 004 "Chaldea Lunchtime", Mash in
// dress 0001, stage Bnd011) and captures play-mode frames from the command line.
//
//   Unity -batchmode -quit -projectPath <p> -executeMethod Rebuild.DancePrototypeBuilder.Build
//   Unity -batchmode -projectPath <p> -executeMethod Rebuild.DancePrototypeBuilder.Capture \
//         -captureTimes 10,30,60 -captureOut <dir>          (no -quit: it exits by itself)
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Dress.Map;
using Dress.Scenes.Dance;
using Rebuild.Dance;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Rebuild
{
    public static class DancePrototypeBuilder
    {
        const string ScenePath = "Assets/Rebuild/Scenes/DancePrototype.unity";
        const string MapScenePath = "Assets/GameData/Dress/Map/Bnd011/Scenes/Bnd011.unity";

        static T Load<T>(string path) where T : UnityEngine.Object
        {
            var a = AssetDatabase.LoadAssetAtPath<T>(path);
            if (a == null) throw new Exception($"missing {typeof(T).Name}: {path}");
            return a;
        }

        static Sprite LoadSprite(string path)
        {
            var s = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().FirstOrDefault();
            if (s == null) throw new Exception("missing sprite: " + path);
            return s;
        }

        [MenuItem("Rebuild/Build Dance Prototype Scene")]
        public static void Build()
        {
            Directory.CreateDirectory("Assets/Rebuild/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var go = new GameObject("DancePrototype");
            var p = go.AddComponent<DancePrototype>();
            p.danceSetting = Load<DanceSetting>("Assets/GameData/MonoBehaviour/DanceSetting.asset");
            p.animSetting = Load<DanceAnimSetting>("Assets/GameData/Dress/Dance/004/DanceAnimSetting.asset");
            p.song = Load<AudioClip>("Assets/GameData/Audio/Songs/Sg004_1.wav");
            p.chart = Load<TextAsset>("Assets/GameData/Dress/Dance/004/004_score_1.json");
            p.globalSetting = Load<DanceGlobalSetting>("Assets/GameData/Dress/Dance/Common/DanceGlobalSetting.asset");
            p.mapScene = "Bnd011";
            p.mapSetting = Load<MapSetting>("Assets/GameData/Dress/Map/Bnd011/MapSetting.asset");
            p.dressPrefab = Load<GameObject>("Assets/GameData/Dress/Chara/001/0001/Ch001_0001.prefab");
            p.ringSprite = LoadSprite("Assets/GameData/Sprite/vfx_notes_01_0.asset");
            p.orbSprite = LoadSprite("Assets/GameData/Sprite/vfx_notes_02_0.asset");
            // the original note materials (Dress/UI/RingShader: opaque, clipped to a ring/disc)
            p.ringMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/GameData/Material/TapNoteFrame_0.mat");
            p.orbMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/GameData/Material/TapNoteBest_0.mat");
            EditorSceneManager.SaveScene(scene, ScenePath);

            var scenes = EditorBuildSettings.scenes.ToList();
            foreach (var path in new[] { ScenePath, MapScenePath })
                if (!scenes.Any(s => s.path == path)) scenes.Add(new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = scenes.ToArray();
            AssetDatabase.SaveAssets();
            Debug.Log("[DancePrototype] scene built: " + ScenePath);
        }

        // ---- play-mode capture (batch mode) ----
        const string PrefTimes = "Rebuild.Capture.Times", PrefOut = "Rebuild.Capture.Out";

        static string Arg(string name, string def)
        {
            var a = Environment.GetCommandLineArgs();
            for (int i = 0; i < a.Length - 1; i++) if (a[i] == name) return a[i + 1];
            return def;
        }

        public static void Capture()
        {
            SessionState.SetString(PrefTimes, Arg("-captureTimes", "8,20"));
            SessionState.SetString(PrefOut, Arg("-captureOut", Path.GetFullPath("../shots")));
            EditorSceneManager.OpenScene(ScenePath);
            EditorApplication.EnterPlaymode();
        }

        [InitializeOnLoadMethod]
        static void HookCapture()
        {
            EditorApplication.playModeStateChanged += s =>
            {
                if (s != PlayModeStateChange.EnteredPlayMode || string.IsNullOrEmpty(SessionState.GetString(PrefTimes, ""))) return;
                var times = new Queue<float>(SessionState.GetString(PrefTimes, "").Split(',').Select(float.Parse));
                string outDir = SessionState.GetString(PrefOut, ".");
                SessionState.EraseString(PrefTimes);
                Directory.CreateDirectory(outDir);
                var started = DateTime.Now;
                EditorApplication.update += Tick;

                void Tick()
                {
                    var proto = UnityEngine.Object.FindAnyObjectByType<DancePrototype>();
                    if ((DateTime.Now - started).TotalSeconds > 60 + (times.Count > 0 ? times.Max() : 0)) { Quit(1); return; }
                    if (proto == null || times.Count == 0) { if (times.Count == 0) Quit(0); return; }
                    var src = proto.GetComponent<AudioSource>();
                    if (src == null || !src.isPlaying) return;
                    float t = times.Peek();
                    if (proto.SongTime < t - 1.5f) { src.time = t - 1f; return; } // seek ahead; 1 s of play lets physics settle
                    if (proto.SongTime < t) return;
                    times.Dequeue();
                    Shoot(Path.Combine(outDir, $"proto_{t:000.0}s.png"));
                }

                void Quit(int code)
                {
                    EditorApplication.update -= Tick;
                    EditorApplication.ExitPlaymode();
                    EditorApplication.Exit(code);
                }
            };
        }

        static void Shoot(string path)
        {
            const int w = 720, h = 1280; // portrait, like the game
            var rt = new RenderTexture(w, h, 24);
            // -captureCam x,y,z,lookX,lookY,lookZ: shoot from a fixed camera instead of the dance camera
            var camArg = Arg("-captureCam", "");
            Transform camT = Camera.main.transform; Vector3 keepP = camT.position; Quaternion keepR = camT.rotation; float keepF = Camera.main.fieldOfView;
            if (camArg.Length > 0)
            {
                var v = camArg.Split(',').Select(float.Parse).ToArray();
                camT.position = new Vector3(v[0], v[1], v[2]);
                camT.rotation = Quaternion.LookRotation(new Vector3(v[3], v[4], v[5]) - camT.position);
                Camera.main.fieldOfView = 40;
            }
            foreach (var cam in UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None).Where(c => c.enabled).OrderBy(c => c.depth))
            {
                var prev = cam.targetTexture;
                cam.targetTexture = rt;
                cam.Render();
                cam.targetTexture = prev;
            }
            RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            File.WriteAllBytes(path, tex.EncodeToPNG());
            RenderTexture.active = null;
            if (camArg.Length > 0) { camT.position = keepP; camT.rotation = keepR; Camera.main.fieldOfView = keepF; }
            var main = Camera.main;
            Debug.Log($"[DancePrototype] captured {path} cam pos {main.transform.position.ToString("F3")} fwd {main.transform.forward.ToString("F3")} fov {main.fieldOfView:F1}");
            foreach (var cs in UnityEngine.Object.FindObjectsByType<Rebuild.Physics.MeshClothSolver>(FindObjectsSortMode.None))
                Debug.Log($"[DancePrototype]   cloth {cs.name}: max offset {cs.MaxOffset * 100:F1} cm");
            foreach (var cs in UnityEngine.Object.FindObjectsByType<Rebuild.Physics.BoneClothSolver>(FindObjectsSortMode.None))
                Debug.Log($"[DancePrototype]   cloth {cs.name}: max offset {cs.MaxOffset * 100:F1} cm");
            foreach (var an in UnityEngine.Object.FindObjectsByType<Animator>(FindObjectsSortMode.None))
                if (an.isHuman)
                    Debug.Log($"[DancePrototype]   {an.name} hips {an.GetBoneTransform(HumanBodyBones.Hips).position.ToString("F3")} lhand {an.GetBoneTransform(HumanBodyBones.LeftHand).position.ToString("F3")} rfoot {an.GetBoneTransform(HumanBodyBones.RightFoot).position.ToString("F3")}");
            foreach (var smr in UnityEngine.Object.FindObjectsByType<SkinnedMeshRenderer>(FindObjectsSortMode.None))
            {
                var m = smr.sharedMesh;
                if (!m || m.blendShapeCount == 0) continue;
                var on = Enumerable.Range(0, m.blendShapeCount).Where(i => smr.GetBlendShapeWeight(i) > 0.5f)
                    .Select(i => $"{m.GetBlendShapeName(i)}={smr.GetBlendShapeWeight(i):F0}");
                Debug.Log($"[DancePrototype]   {smr.name} shapes: {string.Join(", ", on)}");
            }
        }
    }
}

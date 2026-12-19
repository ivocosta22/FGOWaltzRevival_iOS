// Renders rebuild UI screens to PNG from the command line (overlay canvases are switched to a camera).
//   -executeMethod Rebuild.UITest.Result -snapOut <png> [-quest 16 -lv 5 -perfects 130 -combo 20]
using System;
using System.IO;
using Rebuild.Data;
using Rebuild.UI;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Rebuild
{
    public static class UITest
    {
        static string Arg(string n, string d) { var a = Environment.GetCommandLineArgs(); for (int i = 0; i < a.Length - 1; i++) if (a[i] == n) return a[i + 1]; return d; }

        public static void Result()
        {
            EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var q = GameData.Quest(int.Parse(Arg("-quest", "16")));
            var stats = new PlayStats { tension = (int.Parse(Arg("-lv", "5")) - 1) * 10000, perfects = int.Parse(Arg("-perfects", "130")), maxCombo = int.Parse(Arg("-combo", "20")) };
            var o = QuestRules.Evaluate(q, stats, null);
            ResultScreen.Show(ContentCatalog.I.resultPrefab, q, stats, o, null, 1234, null);
            Render(Arg("-snapOut", "result.png"));
        }

        /// -executeMethod Rebuild.UITest.Prefab -prefab <asset path> -snapOut <png> [-tree 1]
        /// Instantiates a UI prefab on a fresh 1080x1920 canvas and renders it; -tree logs the hierarchy.
        public static void Prefab()
        {
            EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var path = Arg("-prefab", "");
            var prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(path);
            GameObject go;
            if (prefab.GetComponent<Canvas>() != null) { go = UnityEngine.Object.Instantiate(prefab); UIUtil.EnsureEventSystem(); } // its own root canvas
            else
            {
                go = UnityEngine.Object.Instantiate(prefab, UIUtil.MakeCanvas("Canvas", 0).transform, false);
                var rt = (RectTransform)go.transform;
                if (Arg("-stretch", "0") == "1") { rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero; }
                else { rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f); rt.anchoredPosition = Vector2.zero; }
            }
            foreach (var cg in go.GetComponentsInChildren<CanvasGroup>(true)) cg.alpha = 1;
            foreach (var p in Arg("-on", "").Split(',', StringSplitOptions.RemoveEmptyEntries)) { var t = go.transform.Find(p); if (t) t.gameObject.SetActive(true); }
            if (Arg("-tree", "0") == "1") LogTree(go.transform, "");
            Render(Arg("-snapOut", "prefab.png"));
        }

        static void LogTree(Transform t, string indent)
        {
            var comps = string.Join(",", Array.ConvertAll(t.GetComponents<Component>(), c => c == null ? "MISSING" : c.GetType().Name));
            string txt = t.TryGetComponent<TMPro.TMP_Text>(out var tmp) ? $" \"{tmp.text.Replace("\n", " ")}\"" : "";
            string rect = t is RectTransform r ? $" pos {r.anchoredPosition} size {r.sizeDelta} anchors {r.anchorMin}-{r.anchorMax}" : "";
            Debug.Log($"[Tree] {indent}{t.name}{(t.gameObject.activeSelf ? "" : " (off)")} [{comps}]{txt}{rect}");
            foreach (Transform c in t) LogTree(c, indent + "  ");
        }

        public static void Render(string outPath)
        {
            int w = 828, h = 1792;
            var rt = new RenderTexture(w, h, 24);
            var cam = new GameObject("UICam").AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.2f, 0.25f, 0.3f);
            cam.targetTexture = rt;
            foreach (var c in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))
                if (c.isRootCanvas) { c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = cam; c.planeDistance = 10; }
            for (int i = 0; i < 3; i++) // TMP rebuilds its geometry in the canvas update after it is enabled
            {
                foreach (var t in UnityEngine.Object.FindObjectsByType<TMPro.TMP_Text>(FindObjectsSortMode.None)) t.ForceMeshUpdate(true, true);
                Canvas.ForceUpdateCanvases();
                cam.Render();
            }
            RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0); tex.Apply();
            File.WriteAllBytes(outPath, tex.EncodeToPNG());
            Debug.Log($"[UITest] wrote {outPath}");
        }
    }
}

// -executeMethod Rebuild.TMPSetup.Run   (run twice: the first run imports the package, which compiles asynchronously)
// The export's TextMeshPro shaders (Assets/GameData/Shader/TextMeshPro_*.shader) are AssetRipper placeholders,
// so every TMP text rendered nothing. This imports TMP Essential Resources and points each material
// that uses a placeholder at the real shader of the same name, then deletes the placeholders.
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace Rebuild
{
    public static class TMPSetup
    {
        const string RealDir = "Assets/TextMesh Pro/Shaders";

        /// The material's m_CustomRenderQueue in the AssetRipper export (-1: the shader's own queue).
        static int ExportQueue(string assetPath)
        {
            var f = Path.Combine("../../../reference/export_full/ExportedProject", assetPath.Replace("Assets/GameData/", "Assets/"));
            if (!File.Exists(f)) return -1;
            var m = Regex.Match(File.ReadAllText(f), @"m_CustomRenderQueue: (-?\d+)");
            return m.Success ? int.Parse(m.Groups[1].Value) : -1;
        }

        public static void Run()
        {
            if (!Directory.Exists(RealDir))
            {
                var pkg = Directory.GetFiles("Library/PackageCache", "TMP Essential Resources.unitypackage", SearchOption.AllDirectories).FirstOrDefault();
                Debug.Log($"[TMPSetup] importing {pkg}");
                AssetDatabase.ImportPackage(pkg, false);
                AssetDatabase.Refresh();
            }
            if (!Directory.Exists(RealDir)) { Debug.LogError("[TMPSetup] TMP Essential Resources not imported yet; run again"); return; }

            var real = Directory.GetFiles(RealDir, "*.shader")
                .Select(p => (name: Regex.Match(File.ReadAllText(p), "Shader\\s+\"([^\"]+)\"").Groups[1].Value, path: p.Replace('\\', '/')))
                .Where(x => x.name != "")
                .GroupBy(x => x.name).ToDictionary(g => g.Key, g => AssetDatabase.LoadAssetAtPath<Shader>(g.First().path));
            var placeholders = Directory.GetFiles("Assets/GameData/Shader", "TextMeshPro*.shader").Select(p => p.Replace('\\', '/')).ToList();
            var placeholderSet = placeholders.Select(p => AssetDatabase.LoadAssetAtPath<Shader>(p)).Where(s => s).ToHashSet();
            Debug.Log($"[TMPSetup] real: {string.Join(", ", real.Keys)}; {placeholders.Count} placeholders");

            int fixedCount = 0, missing = 0;
            foreach (var guid in AssetDatabase.FindAssets("t:Material"))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var m = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (m == null || m.shader == null || !placeholderSet.Contains(m.shader)) continue;
                if (real.TryGetValue(m.shader.name, out var s) && s)
                {
                    m.shader = s;
                    m.renderQueue = ExportQueue(path);
                    EditorUtility.SetDirty(m); fixedCount++;
                }
                else { missing++; Debug.LogWarning($"[TMPSetup] {path}: no real shader '{m.shader.name}'"); }
            }
            // repair: an earlier version froze the placeholder's default queue (2000) into the materials
            int queues = 0;
            foreach (var guid in AssetDatabase.FindAssets("t:Material"))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var m = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (m == null || m.shader == null || !m.shader.name.StartsWith("TextMeshPro")) continue;
                int q = ExportQueue(path);
                if (m.renderQueue != (q < 0 ? m.shader.renderQueue : q)) { m.renderQueue = q; EditorUtility.SetDirty(m); queues++; }
            }
            Debug.Log($"[TMPSetup] restored the render queue of {queues} text materials");
            AssetDatabase.SaveAssets();
            Debug.Log($"[TMPSetup] re-pointed {fixedCount} materials ({missing} without a match)");
            if (missing == 0)
            {
                foreach (var p in placeholders) AssetDatabase.DeleteAsset(p);
                Debug.Log($"[TMPSetup] deleted {placeholders.Count} placeholder shaders");
            }
        }
    }
}

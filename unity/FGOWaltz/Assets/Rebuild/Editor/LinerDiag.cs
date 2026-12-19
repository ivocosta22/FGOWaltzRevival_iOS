// -executeMethod Rebuild.LinerDiag.Run : where do Mesh_cloth2's submeshes go when the dancer animates?
using System.Linq;
using Dress.Scenes.Dance;
using UnityEditor;
using UnityEngine;

namespace Rebuild
{
    public static class LinerDiag
    {
        public static void Run()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/Dress/Chara/001/0001/Ch001_0001.prefab");
            var go = Object.Instantiate(prefab);
            var smr = go.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(r => r.sharedMesh && r.sharedMesh.name == "Mesh_cloth2");
            var m = smr.sharedMesh;
            foreach (var r in go.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                var bm = new Mesh(); r.BakeMesh(bm, true);
                var ys = bm.vertices.Select(p => r.transform.TransformPoint(p).y).ToArray();
                Debug.Log($"[LinerDiag] renderer {r.name} mesh {r.sharedMesh?.name} active {r.gameObject.activeInHierarchy} enabled {r.enabled} miny {(ys.Length > 0 ? ys.Min() : 0):F3} subs {r.sharedMesh?.subMeshCount} mats {string.Join(",", r.sharedMaterials.Select(x => x ? x.name : "null"))}");
            }
            Debug.Log($"[LinerDiag] smr {smr.name} enabled {smr.enabled} active {smr.gameObject.activeInHierarchy} bones {smr.bones.Length} null {smr.bones.Count(b => !b)} bind {m.bindposes.Length} root {(smr.rootBone ? smr.rootBone.name : "null")} mats {string.Join(",", smr.sharedMaterials.Select(x => x ? x.name + "/" + x.shader.name : "null"))}");
            for (var t = smr.transform; t; t = t.parent) Debug.Log($"[LinerDiag] chain {t.name} localScale {t.localScale:F3} lossy {t.lossyScale:F3}");
            Debug.Log($"[LinerDiag] root {smr.rootBone.name} lossy {smr.rootBone.lossyScale:F3} det {smr.rootBone.localToWorldMatrix.determinant:F3}; smr det {smr.transform.localToWorldMatrix.determinant:F3}");
            {
                var uv = m.uv; var vv = m.vertices;
                for (int s = 0; s < m.subMeshCount; s++)
                {
                    var ix = m.GetIndices(s);
                    Debug.Log($"[LinerDiag] idx sub {s}: count {ix.Length} min {ix.Min()} max {ix.Max()} below1918 {ix.Count(i => i < 1918)} miny {ix.Min(i => vv[i].y):F3} maxy {ix.Max(i => vv[i].y):F3} uv v {ix.Min(i => uv[i].y):F3}..{ix.Max(i => uv[i].y):F3}");
                }
                for (int s = 0; s < m.subMeshCount; s++)
                {
                    var d = m.GetSubMesh(s);
                    var u = uv.Skip(d.firstVertex).Take(d.vertexCount).ToArray();
                    Debug.Log($"[LinerDiag] uv sub {s}: u {u.Min(x => x.x):F3}..{u.Max(x => x.x):F3} v {u.Min(x => x.y):F3}..{u.Max(x => x.y):F3}");
                }
                var mat = smr.sharedMaterials[1];
                foreach (var n in new[] { "_MainTex", "_BackTex" })
                {
                    var t = mat.GetTexture(n);
                    Debug.Log($"[LinerDiag] {n} {(t ? AssetDatabase.GetAssetPath(t) + " " + t.width + "x" + t.height : "null")}");
                }
                Debug.Log($"[LinerDiag] mat1 keywords {string.Join(" ", mat.shaderKeywords)} shader {mat.shader.name}");
            }
            var bw = m.boneWeights;
            for (int s = 0; s < m.subMeshCount; s++)
            {
                var d = m.GetSubMesh(s);
                var used = new System.Collections.Generic.Dictionary<int, float>();
                for (int v = d.firstVertex; v < d.firstVertex + d.vertexCount; v++)
                {
                    var w = bw[v];
                    void add(int i, float x) { if (x > 0) used[i] = (used.TryGetValue(i, out var o) ? o : 0) + x; }
                    add(w.boneIndex0, w.weight0); add(w.boneIndex1, w.weight1); add(w.boneIndex2, w.weight2); add(w.boneIndex3, w.weight3);
                }
                Debug.Log($"[LinerDiag] sub {s} bones: " + string.Join(" ", used.OrderByDescending(k => k.Value).Take(12).Select(k => $"{(k.Key < smr.bones.Length && smr.bones[k.Key] ? smr.bones[k.Key].name : "?" + k.Key)}:{k.Value:F0}")));
            }
            {
                var vs0 = m.vertices; var ns0 = m.normals;
                for (int s = 0; s < m.subMeshCount; s++)
                {
                    var ix = m.GetIndices(s); int pos = 0, neg = 0, outward = 0;
                    var c = m.GetSubMesh(s).bounds.center;
                    for (int k = 0; k < ix.Length; k += 3)
                    {
                        Vector3 a = vs0[ix[k]], b = vs0[ix[k + 1]], cc = vs0[ix[k + 2]];
                        var fn = Vector3.Cross(b - a, cc - a);
                        var vn = ns0[ix[k]] + ns0[ix[k + 1]] + ns0[ix[k + 2]];
                        if (Vector3.Dot(fn, vn) > 0) pos++; else neg++;
                        var mid = (a + b + cc) / 3; mid.y = c.y; var dir = mid - new Vector3(c.x, c.y, c.z);
                        if (Vector3.Dot(new Vector3(fn.x, 0, fn.z), dir) > 0) outward++;
                    }
                    Debug.Log($"[LinerDiag] winding sub {s}: tri normal agrees with vertex normal {pos}, disagrees {neg}; tri faces outward {outward}/{ix.Length / 3}");
                }
            }
            var tl = AssetDatabase.LoadAssetAtPath<DanceAnimSetting>("Assets/GameData/Dress/Dance/004/DanceAnimSetting.asset").timeline;
            var dance = (tl.GetOutputTracks().First(t => t.name == "character").GetClips().First().asset as UnityEngine.Timeline.AnimationPlayableAsset).clip;
            foreach (float time in new[] { -1f, 0f, 20f, 30f })
            {
                if (time >= 0) dance.SampleAnimation(go, time);
                var baked = new Mesh(); smr.BakeMesh(baked, true);
                var vs = baked.vertices;
                for (int s = 0; s < m.subMeshCount; s++)
                {
                    var d = m.GetSubMesh(s);
                    var w = vs.Skip(d.firstVertex).Take(d.vertexCount).Select(p => smr.transform.TransformPoint(p)).ToArray();
                    Debug.Log($"[LinerDiag] t={time} sub {s} miny {w.Min(p => p.y):F3} maxy {w.Max(p => p.y):F3} minz {w.Min(p => p.z):F3} maxz {w.Max(p => p.z):F3} cx {w.Average(p => p.x):F3}");
                }
            }
        }
    }
}

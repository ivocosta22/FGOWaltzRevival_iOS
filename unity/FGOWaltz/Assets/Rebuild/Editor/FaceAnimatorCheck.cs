// Batch check for FaceAnimator's proxy sampling: -executeMethod Rebuild.FaceAnimatorCheck.Run
// Instantiates Ch001_0001, samples a voice lip clip and a cut-in facial clip onto the proxy the same way
// FaceAnimator does, and logs the blend shapes they set.
using System.Collections;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Rebuild
{
    public static class FaceAnimatorCheck
    {
        public static void Run()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/Dress/Chara/001/0001/Ch001_0001.prefab");
            var go = Object.Instantiate(prefab);
            var fa = Rebuild.Dance.FaceAnimator.Attach(go, "Ch001_0001");
            Debug.Log($"[FaceCheck] attach {(fa ? "ok" : "FAILED")}");
            if (!fa) return;
            var face = go.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(r => r.name == "Mesh_Face");
            var vs = AssetDatabase.LoadAssetAtPath<ScriptableObject>("Assets/GameData/Dress/Chara/001/VoiceSetting.asset");
            AnimationClip lip = null;
            foreach (var e in (IList)Rebuild.Data.GameData.Field<IList>(vs, "list"))
            {
                int id = Rebuild.Data.GameData.Field<int>(e, "id");
                var c = Rebuild.Data.GameData.Field<AnimationClip>(e, "lipAnimationClip");
                if (id >= 1001 && c) { lip = c; Debug.Log($"[FaceCheck] voice {id} lip {c.name} {c.length:F2}s"); break; }
            }
            var facial = AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/GameData/AnimationClip/Take 001_26.anim");
            foreach (var (label, clip) in new[] { ("lip", lip), ("facial", facial) })
            {
                if (!clip) continue;
                var proxy = GameObject.Find("FaceProxy_" + go.name);
                var pf = proxy.GetComponentsInChildren<SkinnedMeshRenderer>(true)[0];
                int n = pf.sharedMesh.blendShapeCount;
                for (int i = 0; i < n; i++) pf.SetBlendShapeWeight(i, 99.987f);
                clip.SampleAnimation(proxy, clip.length * 0.4f);
                var set = Enumerable.Range(0, n).Where(i => pf.GetBlendShapeWeight(i) != 99.987f)
                    .Select(i => $"{pf.sharedMesh.GetBlendShapeName(i)}={pf.GetBlendShapeWeight(i):F0}").ToArray();
                Debug.Log($"[FaceCheck] {label} {clip.name}: {set.Length}/{n} shapes set at 40%: {string.Join(", ", set.Take(12))}");
                Debug.Log($"[FaceCheck] proxy root moved? {proxy.transform.position} (body curves must stay on the proxy)");
            }
            Debug.Log($"[FaceCheck] real face shapes: {face.sharedMesh.blendShapeCount}");
        }
    }
}

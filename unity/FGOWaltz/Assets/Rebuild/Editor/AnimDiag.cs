// Diagnostics for the dance animation: -executeMethod Rebuild.AnimDiag.Run
using System.Linq;
using Dress.Scenes.Dance;
using UnityEditor;
using UnityEngine;
using UnityEngine.Timeline;

namespace Rebuild
{
    public static class AnimDiag
    {
        public static void Run()
        {
            var anim = AssetDatabase.LoadAssetAtPath<DanceAnimSetting>("Assets/GameData/Dress/Dance/004/DanceAnimSetting.asset");
            var tl = anim.timeline;
            foreach (var t in tl.GetOutputTracks())
            {
                Debug.Log($"[AnimDiag] track {t.name} {t.GetType().Name} muted {t.muted} parent {(t.parent as TrackAsset)?.name}");
                foreach (var c in t.GetClips())
                {
                    var a = c.asset as AnimationPlayableAsset;
                    var clip = a ? a.clip : null;
                    Debug.Log($"[AnimDiag]   clip {c.displayName} start {c.start} dur {c.duration} in {c.clipIn} asset {(clip ? AssetDatabase.GetAssetPath(clip) : "null")} " +
                              (clip ? $"len {clip.length} human {clip.humanMotion} legacy {clip.legacy} empty {clip.empty} bindings {AnimationUtility.GetCurveBindings(clip).Length}" : ""));
                }
            }
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GameData/Dress/Chara/001/0001/Ch001_0001.prefab");
            var an = prefab.GetComponent<Animator>();
            Debug.Log($"[AnimDiag] animator avatar {(an.avatar ? AssetDatabase.GetAssetPath(an.avatar) : "null")} valid {an.avatar && an.avatar.isValid} human {an.avatar && an.avatar.isHuman} controller {an.runtimeAnimatorController}");
            // sample the dance clip directly
            var go = Object.Instantiate(prefab);
            var anim2 = go.GetComponent<Animator>();
            var dance = tl.GetOutputTracks().First(t => t.name == "character").GetClips().First().asset as AnimationPlayableAsset;
            foreach (float time in new[] { 20f, 45f })
            {
                dance.clip.SampleAnimation(go, time);
                Debug.Log($"[AnimDiag] SampleAnimation t={time} lhand {anim2.GetBoneTransform(HumanBodyBones.LeftHand).position:F3}");
            }
        }
    }
}

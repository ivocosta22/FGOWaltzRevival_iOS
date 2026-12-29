// Facial expression and lip animation over the dance (ActorController.PlayFacialBlendShape / BlendShapeFace,
// VoiceSetting, DanceAnimSetting.tensionUpSceneFacial).
//   - Voices: VoiceSetting (per character) gives each voice id a facialAnimationClip and a lipAnimationClip
//     (in-game: chara 001 has 27 lip and 7 facial clips, chara 002 24 and 2). When a voice of this dancer's
//     character starts (Sound.OnVoice), both play from 0 until their length, or facial/lipForceEndTime when
//     set; endFacialKeep holds the facial clip's last frame (until the next one or Stop).
//   - The TensionUp cut-in plays DanceAnimSetting.tensionUpSceneFacial for its duration. The clip spans
//     the whole song: DancePhasePlayTensionUpScene.PlayLoop starts it at the song time
//     (PlayFacialBlendShape(VoiceFacial, clip, FrameToTime(frame), ...)). From 0 it showed the song's
//     opening faces, eyes shut for seconds.
// The clips are "Take" exports whose blend-shape curves bind ".../Head/ChNNN_0000_fixface/Mesh_Face"
// (blendShape.blendShape1.<name>; some also carry body curves, which must not move the dancer). A
// runtime clip's curves can't be read, so each clip is sampled onto a hidden proxy that copies the face's
// transform path and mesh; the shapes the clip set (found with a sentinel weight) override the timeline's
// face in LateUpdate. Order: scene facial, voice facial, voice lip (the lip wins on the mouth).
using System.Collections;
using UnityEngine;

namespace Rebuild.Dance
{
    public class FaceAnimator : MonoBehaviour
    {
        class Track { public AnimationClip clip; public float start, end; public bool keep; public bool On => clip; }

        SkinnedMeshRenderer face, proxyFace;
        GameObject proxyRoot;
        string chara;
        readonly Track scene = new Track(), facial = new Track(), lip = new Track();
        float[] sampled;
        const float Sentinel = 99.987f; // inside [0, 100] in case the weights are clamped

        public static FaceAnimator Attach(GameObject dancer, string dressId)
        {
            if (!dancer || string.IsNullOrEmpty(dressId) || dressId.Length < 5) return null;
            SkinnedMeshRenderer f = null;
            foreach (var r in dancer.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                if (r.name == "Mesh_Face" && r.sharedMesh && r.sharedMesh.blendShapeCount > 0) { f = r; break; }
            if (!f) return null;
            var fa = dancer.AddComponent<FaceAnimator>();
            fa.face = f;
            fa.chara = dressId.Substring(2, 3);
            fa.BuildProxy(dancer.transform);
            Rebuild.Audio.Sound.OnVoice += fa.OnVoice;
            return fa;
        }

        void BuildProxy(Transform root)
        {
            proxyRoot = new GameObject($"FaceProxy_{name}");
            proxyRoot.transform.position = new Vector3(0, -10000, 0);
            // a player can sample a non-legacy clip only onto an object with an Animator (without it
            // every sample logged an error and the voice faces never played on device)
            proxyRoot.AddComponent<Animator>();
            var t = proxyRoot.transform;
            // the face's path below the dancer root, e.g. JointRoot/Root/Hip/Spine1/Chest/Neck/Head/Ch001_0000_fixface/Mesh_Face
            var chain = new System.Collections.Generic.List<string>();
            for (var p = face.transform; p && p != root; p = p.parent) chain.Insert(0, p.name);
            foreach (var n in chain) { var c = new GameObject(n).transform; c.SetParent(t, false); t = c; }
            proxyFace = t.gameObject.AddComponent<SkinnedMeshRenderer>();
            proxyFace.sharedMesh = face.sharedMesh;
            proxyFace.enabled = false;
            sampled = new float[face.sharedMesh.blendShapeCount];
        }

        void OnDestroy()
        {
            Rebuild.Audio.Sound.OnVoice -= OnVoice;
            if (proxyRoot) Destroy(proxyRoot);
        }

        static void Start(Track tr, AnimationClip clip, float forceEnd, bool keep)
        {
            tr.clip = clip; tr.start = Time.time; tr.keep = keep;
            tr.end = clip ? (forceEnd > 0 ? forceEnd : clip.length) : 0;
        }

        /// The cut-in's facial clip from time `from` (the song time; null stops it).
        public void PlayScene(AnimationClip clip, float from = 0)
        {
            Start(scene, clip, 0, true);
            scene.start -= from;
        }
        /// The start scene: a voice's facial clip keeps its last frame (the start line 1035 ends on
        /// hohoemi_small 80 / _mouth 70, the smile Android holds through Tap to Start).
        public bool holdLast;
        /// The held world (Home under a menu): the clips stay where they are.
        public bool paused;
        /// A voice played outside Sound.Voice (Home's own source).
        public void PlayVoice(string dressId, int id) => OnVoice(dressId, id);
        public void StopAll() { scene.clip = facial.clip = lip.clip = null; }

        void OnVoice(string dressId, int id)
        {
            if (!isActiveAndEnabled || paused || dressId == null || dressId.Length < 5 || dressId.Substring(2, 3) != chara) return;
            var e = FindVoice(chara, id);
            if (e == null) return;
            var fc = Data.GameData.Field<AnimationClip>(e, "facialAnimationClip");
            var lc = Data.GameData.Field<AnimationClip>(e, "lipAnimationClip");
            if (fc) Start(facial, fc, Data.GameData.Field<float>(e, "facialForceEndTime"), Data.GameData.Field<bool>(e, "endFacialKeep"));
            if (lc) Start(lip, lc, Data.GameData.Field<float>(e, "lipForceEndTime"), false);
            if (fc || lc) Debug.Log($"[Face] voice {chara}_{id}: facial {(fc ? fc.name : "-")}, lip {(lc ? lc.name : "-")}");
        }

        static object FindVoice(string chara, int id)
        {
            var cat = Data.ContentCatalog.I;
            if (!cat || cat.voiceSettings == null) return null;
            foreach (var vs in cat.voiceSettings)
            {
                if (!vs || Data.GameData.Field<string>(vs, "charaId") != chara) continue;
                if (Data.GameData.Field<IList>(vs, "list") is IList list)
                    foreach (var e in list)
                        if (e != null && Data.GameData.Field<int>(e, "id") == id) return e;
            }
            return null;
        }

        void LateUpdate()
        {
            if (!face) return;
            if (paused) { scene.start += Time.deltaTime; facial.start += Time.deltaTime; lip.start += Time.deltaTime; }
            string before = Trace ? Shapes() : null;
            Apply(scene); Apply(facial); Apply(lip);
            if (Trace && Time.time >= nextTrace)
            {
                nextTrace = Time.time + 0.2f;
                Debug.Log($"[FaceTrace] {name} lip {(lip.On ? lip.clip.name : "-")} facial {(facial.On ? facial.clip.name : "-")} scene {(scene.On ? scene.clip.name : "-")} | timeline {before} | final {Shapes()}");
            }
        }

        // test env FACE_TRACE=1: the face's blend shapes above 5, before and after the clips, 5 times a second
        static readonly bool Trace = System.Environment.GetEnvironmentVariable("FACE_TRACE") == "1";
        float nextTrace;
        string Shapes()
        {
            var sb = new System.Text.StringBuilder();
            var m = face.sharedMesh;
            for (int i = 0; i < m.blendShapeCount; i++) { float w = face.GetBlendShapeWeight(i); if (w > 5f) sb.Append(m.GetBlendShapeName(i)).Append('=').Append((int)w).Append(' '); }
            return sb.ToString();
        }

        void Apply(Track tr)
        {
            if (!tr.On) return;
            float t = Time.time - tr.start;
            if (t > tr.end)
            {
                if (!tr.keep && !(holdLast && tr == facial)) { tr.clip = null; return; }
                t = tr.end;
            }
            int n = sampled.Length;
            for (int i = 0; i < n; i++) proxyFace.SetBlendShapeWeight(i, Sentinel);
            tr.clip.SampleAnimation(proxyRoot, Mathf.Min(t, tr.clip.length));
            for (int i = 0; i < n; i++)
            {
                float w = proxyFace.GetBlendShapeWeight(i);
                if (w != Sentinel) face.SetBlendShapeWeight(i, w);
            }
        }
    }
}

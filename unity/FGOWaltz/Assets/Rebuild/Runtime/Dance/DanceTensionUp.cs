// The Unison level-up cut-in (DancePhasePlayTensionUpScene, from the ISIL: Setup, PlayLoop,
// UpdateCamera, GetInCameraMove, GetOutCameraMove, GetNormalCamera):
//   States, lengths from the song's DanceSetting (BeatToFrame of each beat):
//     IN_CAMERA_MOVE   tensionUpSceneInCameraMoveBeat   the normal camera pushes in: world z −=
//                      Clamp01(inCurve(t)) × tensionUpSceneInCameraMoveLength (0.3 m)
//     IN_CROSS_FADE    tensionUpSceneInCrossFadeBeat    screen cross-fade to the CHAIN camera
//                      (the timeline's camera_chain track) + head adjust; the UI fades out
//     PLAY             tensionUpSceneBeat (12)          SE 117, the level's particles
//     OUT_CAMERA_MOVE  tensionUpSceneOutCameraMoveBeat  moves from the chain view toward the
//                      normal camera (approximation: the ISIL's look-at-head blend isn't rebuilt)
//     OUT_CROSS_FADE   tensionUpSceneOutCrossFadeBeat   cross-fade back to the normal camera, UI in
//   The effect set is effectTable[GetTensionUpSceneLevel(level)] (tensionUpSceneLevelList ranges:
//   Lv1 for levels 1–2, Lv2 3, Lv3 4, Lv4 5+): a random voice of its voiceIds at the start
//   (GetVoiceRand), and its particles (one prefab holding Ef1001..Ef1004; rootName picks the child).
//   Notes during the cut-in are judged PERFECT automatically (DancePhasePlayNormal.PlayLoopPerfectNotes).
//   When it ends, DancePhasePlay.PlayLoop starts the main dress skill (TentionUpSkillActive).
//   Not rebuilt: the per-level lights (all intensity 0 in the data), post-process settings, the
//   facial expression and lip animation, tensionUpSceneVoiceDelaySettings (empty in the songs checked).
using System;
using System.Collections;
using Dress.Scenes.Dance;
using Rebuild.Data;
using UnityEngine;
using UnityEngine.UI;

namespace Rebuild.Dance
{
    public class DanceTensionUp : MonoBehaviour
    {
        enum State { IN_CAMERA_MOVE, IN_CROSS_FADE, PLAY_CAMERA_MOVE, OUT_CAMERA_MOVE, OUT_CROSS_FADE, END }

        DanceSetting setting;
        DanceCameraDirector cam;
        DanceTensionUpSceneEffectSetting[] effects;
        readonly int[] durations = new int[5];
        float inLength, outLength;
        AnimationCurve inCurve, outCurve;
        DanceSetting.TensionUpSceneLevel[] levelList;

        public Func<string> currentDressId;
        public Action<float> setUiAlpha;
        public Action onEnd;
        public bool Running { get; private set; }

        State state = State.END;
        int startFrame, prevLevel, lastVoice;
        // EffectData.particleInstances: one per level's effect, made once; ShowParticle(level) only
        // re-activates and re-plays it (SetActive + ParticleSystem.Play) and nothing stops it, so an
        // effect plays out after the cut-in (the Lv3 scene's crystals float on in the song)
        readonly System.Collections.Generic.Dictionary<string, GameObject> particleInstances = new System.Collections.Generic.Dictionary<string, GameObject>();
        Transform effectRoot;
        readonly System.Collections.Generic.List<int> queuedLevels = new System.Collections.Generic.List<int>();
        /// While true (the Master Skill runs) level-ups wait.
        public Func<bool> blocked;

        public void Setup(DanceSetting s, DanceCameraDirector camera, DanceTensionUpSceneEffectSetting[] table, Transform root)
        {
            setting = s; cam = camera; effects = table; effectRoot = root;
            int F(string n) { var b = GameData.Field<Dress.Scenes.Dance.Model.Beat>(s, n); return b != null ? global::Dress.DressHelper.BeatToFrame(b.Value, s.bpm) : 0; }
            durations[0] = F("tensionUpSceneInCameraMoveBeat");
            durations[1] = F("tensionUpSceneInCrossFadeBeat");
            durations[2] = F("tensionUpSceneBeat");
            durations[3] = F("tensionUpSceneOutCameraMoveBeat");
            durations[4] = F("tensionUpSceneOutCrossFadeBeat");
            inLength = GameData.Field<float>(s, "tensionUpSceneInCameraMoveLength");
            outLength = GameData.Field<float>(s, "tensionUpSceneOutCameraMoveLength");
            inCurve = GameData.Field<AnimationCurve>(s, "tensionUpSceneInCameraMoveCurve");
            outCurve = GameData.Field<AnimationCurve>(s, "tensionUpSceneOutCameraMoveCurve");
            levelList = GameData.Field<DanceSetting.TensionUpSceneLevel[]>(s, "tensionUpSceneLevelList");
            Debug.Log($"[TensionUp] frames {string.Join("/", durations)}, push {inLength}/{outLength}");
        }

        public DanceGlobalSetting globalSetting;

        // tensionUpSceneVoiceDelaySettings (CharacterVoiceDelaySetting per CharaId: VoiceConstant, DelayTime s):
        // the song's list first, else DanceGlobalSetting's (only the global one is filled: chara 001/002,
        // voices 1001-1012, 0.75-2.25 s). The delay counts from the cut-in's start (assumed).
        float VoiceDelay(string dressId, int voice)
        {
            if (dressId == null || dressId.Length < 5) return 0;
            string chara = dressId.Substring(2, 3);
            foreach (var src in new object[] { setting, globalSetting })
            {
                var list = src != null ? GameData.Field<Dress.Core.Sound.CharacterVoiceDelaySetting[]>(src, "tensionUpSceneVoiceDelaySettings") : null;
                if (list == null || list.Length == 0) continue;
                foreach (var c in list)
                    if (c != null && c.CharaId == chara && c.VoiceDelays != null)
                        foreach (var d in c.VoiceDelays)
                            if ((int)d.VoiceConstant == voice) return d.DelayTime;
                return 0;
            }
            return 0;
        }

        System.Collections.IEnumerator VoiceAfter(float delay, string dressId, int voice)
        {
            yield return new WaitForSeconds(delay);
            if (Running) Rebuild.Audio.Sound.Voice(dressId, voice);
        }

        int SceneLevel(int level)
        {
            if (levelList != null)
                for (int i = 0; i < levelList.Length; i++)
                    if (levelList[i].minLevel <= level && level <= levelList[i].maxLevel) return i;
            return 0;
        }

        /// A level-up: starts the cut-in (or queues it behind the running one).
        public void Begin(int level, int frame)
        {
            if (Running || (blocked != null && blocked())) { queuedLevels.Add(level); return; }
            Running = true;
            onBegin?.Invoke();
            prevLevel = level - 1;
            startFrame = frame;
            state = State.IN_CAMERA_MOVE;
            int sl = SceneLevel(level);
            var fx = effects != null && sl < effects.Length ? effects[sl] : null;
            Debug.Log($"[TensionUp] Lv {level} at frame {frame}: scene Lv{sl + 1}");
            if (fx != null && fx.voiceIds != null && fx.voiceIds.Length > 0)
            {
                int v;
                do v = (int)fx.voiceIds[UnityEngine.Random.Range(0, fx.voiceIds.Length)];
                while (fx.voiceIds.Length > 1 && v == lastVoice);
                lastVoice = v;
                var dressId = currentDressId?.Invoke();
                float delay = VoiceDelay(dressId, v);
                if (delay > 0) StartCoroutine(VoiceAfter(delay, dressId, v));
                else Rebuild.Audio.Sound.Voice(dressId, v);
            }
            pendingFx = fx;
            cam.overridePose = Pose;
        }

        DanceTensionUpSceneEffectSetting pendingFx;
        public System.Action onBegin;   // the cut-in starts (the dancer's facial clip)

        public void Tick(int frame)
        {
            if (!Running && queuedLevels.Count > 0 && (blocked == null || !blocked()))
            {
                int lv = queuedLevels[0]; queuedLevels.RemoveAt(0);
                Begin(lv, frame);
            }
            if (!Running) return;
            int e = frame - startFrame, acc = 0;
            var s = State.END;
            for (int i = 0; i < 5; i++) { if (e < acc + durations[i]) { s = (State)i; break; } acc += durations[i]; }
            stateFrame = e - acc;
            if (s != state)
            {
                for (var k = state + 1; k <= s; k++) Enter(k);
                state = s;
            }
            if (state == State.END) Finish();
        }

        int stateFrame;

        void Enter(State s)
        {
            float beatSec(int i) => durations[i] / 60f;
            switch (s)
            {
                case State.IN_CROSS_FADE:
                    StartCoroutine(CrossFade(beatSec(1)));
                    StartCoroutine(UiFade(1, 0, beatSec(1)));
                    if (pendingFx != null) DancePostProcess.Override(pendingFx.mainPPSetting, pendingFx.mapPPSetting);
                    break;
                case State.PLAY_CAMERA_MOVE:
                    Rebuild.Audio.Sound.Se(Dress.Core.Sound.SeConstants.INGAME_LEVELUP);
                    ShowParticles(pendingFx);
                    break;
                case State.OUT_CROSS_FADE:
                    StartCoroutine(CrossFade(beatSec(4)));
                    StartCoroutine(UiFade(0, 1, beatSec(4)));
                    DancePostProcess.ClearOverride();
                    break;
            }
        }

        void ShowParticles(DanceTensionUpSceneEffectSetting fx)
        {
            if (fx == null || fx.particles == null) return;
            foreach (var p in fx.particles)
            {
                if (!p.prefab) continue;
                string key = p.prefab.name + "/" + p.rootName;
                if (!particleInstances.TryGetValue(key, out var inst) || !inst)
                {
                    inst = Instantiate(p.prefab, effectRoot, false);
                    var only = inst.transform.Find(p.rootName);
                    foreach (Transform c in inst.transform) c.gameObject.SetActive(c == only);
                    particleInstances[key] = inst;
                }
                var child = inst.transform.Find(p.rootName);
                inst.SetActive(true);
                if (child) { child.gameObject.SetActive(true); child.GetComponent<ParticleSystem>()?.Play(true); }
            }
        }

        void Finish()
        {
            Running = false;
            cam.overridePose = null;
            DancePostProcess.ClearOverride();
            setUiAlpha?.Invoke(1);
            onEnd?.Invoke();
        }

        int Total => durations[0] + durations[1] + durations[2] + durations[3] + durations[4];

        static float Eval(AnimationCurve c, float t) => c != null && c.length > 0 ? c.Evaluate(t) : t;

        // until the cross-fade has captured its frame, the camera stays on the previous state's pose
        bool captured = true;
        (Vector3, Quaternion)? lastPose;

        (Vector3, Quaternion)? Pose()
        {
            if (!captured) return lastPose;
            return lastPose = StatePose();
        }

        (Vector3, Quaternion)? StatePose()
        {
            int frame = cam.Frame;
            Vector3 adj = cam.HeadAdjust(frame);
            switch (state)
            {
                case State.IN_CAMERA_MOVE:
                {
                    float t = durations[0] > 0 ? Mathf.Clamp01(stateFrame / (float)durations[0]) : 1;
                    var (p, r) = cam.Normal(cam.ZoomRatio(prevLevel, prevLevel * 10000));
                    p.z -= Mathf.Clamp01(Eval(inCurve, t)) * inLength;
                    return (p + adj, r);
                }
                case State.OUT_CAMERA_MOVE:
                {
                    float t = durations[3] > 0 ? Mathf.Clamp01(stateFrame / (float)durations[3]) : 1;
                    float c = Mathf.Clamp01(Eval(outCurve, t));
                    var chainPos = cam.chainLocator.position + adj;
                    var (np, nr) = cam.Normal(0);
                    np.z -= outLength;
                    return (Vector3.Lerp(chainPos, np + adj, c), Quaternion.Lerp(cam.chainLocator.rotation, nr, c));
                }
                case State.OUT_CROSS_FADE:
                case State.END:
                    return null; // the normal camera (the cross-fade hides the cut)
                default:
                    return (cam.chainLocator.position + adj, cam.chainLocator.rotation);
            }
        }

        // ScreenEffectCrossFade: the last frame, captured, fades out over the new camera.
        RawImage fadeImage;
        IEnumerator CrossFade(float seconds)
        {
            captured = false;
            yield return new WaitForEndOfFrame();
            // RGB24: the back buffer's alpha (left partial by transparent effects) must not show through
            var shot = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
            shot.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0, false);
            shot.Apply(false);
            captured = true;
            if (!fadeImage)
            {
                var c = new GameObject("CrossFade").AddComponent<Canvas>();
                c.renderMode = RenderMode.ScreenSpaceOverlay;
                c.sortingOrder = 400;
                c.transform.SetParent(transform, false);
                fadeImage = new GameObject("Shot").AddComponent<RawImage>();
                fadeImage.transform.SetParent(c.transform, false);
                var rt = fadeImage.rectTransform;
                rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
                fadeImage.raycastTarget = false;
            }
            if (fadeImage.texture) Destroy(fadeImage.texture);
            fadeImage.texture = shot;
            fadeImage.enabled = true;
            for (float t = 0; t < seconds; t += Time.deltaTime)
            {
                fadeImage.color = new Color(1, 1, 1, 1 - t / seconds);
                yield return null;
            }
            fadeImage.enabled = false;
        }

        IEnumerator UiFade(float from, float to, float seconds)
        {
            for (float t = 0; t < seconds; t += Time.deltaTime)
            {
                setUiAlpha?.Invoke(Mathf.Lerp(from, to, t / seconds));
                yield return null;
            }
            setUiAlpha?.Invoke(to);
        }
    }
}

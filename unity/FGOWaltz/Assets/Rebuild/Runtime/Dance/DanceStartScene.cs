// The start scene before Tap to Start (DancePhaseStart: PlayStartEnter / PlayStartWait / PlayBridge).
// From the ISIL (the async bodies have none, so the order below is partly assumed):
//   - Settings: "Dance/Common/DanceStartSetting" + chara ("001" Mash, "002" Altria): timeline[] (two
//     variants that differ only in the camera track; the pick is assumed random), headPositionList and
//     frame (315 / 305).
//   - The timeline's tracks: "character" (the lead dancer's entry), "camera" (the normal camera's
//     locator) and "master" (the Master's first-person hands, Ch003_0001 / Ch004_0001 by gender:
//     CreateMasterHand(isFemale)).
//   - Update: nowFrame = TimeToFrame(Time.time − startTime, 60), pushed into the frame provider, so the
//     timeline runs on its own clock (and holds its last frame).
//   - UpdateCamera: the normal locator through BlendTensionZoomCamera, plus CalcAdjustHeadPostion with
//     the start setting's head list at nowFrame (isRoot); the master hand is moved to that adjust.
//   - Once the timeline reaches `frame` the screen cross-fades (ScreenEffectCrossFade,
//     danceStartCrossfadeFrame = 20) to the dance's opening frame (DanceSetting.danceStartFrame) and the
//     hands go: CutToDance. She idles there (PlayStartWait: AutoIdle DANCE_START_LOOP sway, look-at,
//     blinking) through the How to Play pages and Tap to Start; after the tap her line is heard out, the
//     sway fades (danceAutoIdleFadeoutTime = 20) and the dance starts (PlayBridge).
// Test env: START_SCENE=1 plays it even with AUTOPLAY (auto tap 1 s after the button), START_SCENE=0
// skips it. START_CAPS=240,300 saves start_<frame>.png at those frames.
using System;
using System.Collections;
using Dress.Scenes.Dance;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.UI;

namespace Rebuild.Dance
{
    public class DanceStartScene : MonoBehaviour
    {
        DanceStartSetting setting;
        PlayableDirector director;
        Transform locator;
        GameObject dancer, master;
        Vector3 masterBase;
        Transform[] handBones;
        DanceCameraDirector cam;
        float startTime;
        int total;
        StartSceneLife life;
        public int Frame { get; private set; }
        public bool Running { get; private set; }

        public static DanceStartScene Create(MonoBehaviour host, string dressId, GameObject dancerGo, DanceCameraDirector camera,
            Func<GameObject, GameObject> spawnMaster, GameObject masterPrefab)
        {
            var cat = Data.ContentCatalog.I;
            if (!cat || cat.startSettings == null || string.IsNullOrEmpty(dressId) || dressId.Length < 5 || !dancerGo) return null;
            string chara = dressId.Substring(2, 3);
            var s = Array.Find(cat.startSettings, x => x && x.name == "DanceStartSetting" + chara);
            if (!s || s.timeline == null || s.timeline.Length == 0) return null;
            int pick = UnityEngine.Random.Range(0, s.timeline.Length);
            if (int.TryParse(Environment.GetEnvironmentVariable("START_TL"), out var forced)) pick = Mathf.Clamp(forced, 0, s.timeline.Length - 1);
            var tl = s.timeline[pick];
            if (!tl) return null;

            var self = host.gameObject.AddComponent<DanceStartScene>();
            self.setting = s; self.cam = camera; self.dancer = dancerGo;
            var holder = new GameObject("StartSceneDirector");
            holder.transform.SetParent(host.transform, false);
            var d = self.director = holder.AddComponent<PlayableDirector>();
            d.playOnAwake = false;
            d.timeUpdateMode = DirectorUpdateMode.Manual;
            d.extrapolationMode = DirectorWrapMode.Hold;
            d.playableAsset = tl;
            var locCtrl = DanceCameraRig.CreateLocatorController("CameraCtrl_Start", host.transform, out self.locator);
            if (masterPrefab && spawnMaster != null)
            {
                self.master = spawnMaster(masterPrefab);
                if (self.master) { self.master.name = "MasterHand"; self.masterBase = self.master.transform.position; self.handBones = HandBones(self.master.transform); }
            }
            foreach (var track in tl.GetOutputTracks())
            {
                switch (track.name)
                {
                    case "character": d.SetGenericBinding(track, dancerGo.GetComponent<Animator>()); break;
                    case "camera": d.SetGenericBinding(track, locCtrl); break;
                    case "master": d.SetGenericBinding(track, self.master ? self.master.GetComponent<Animator>() : null); break;
                }
            }
            d.RebuildGraph();
            self.life = StartSceneLife.Attach(dancerGo, Camera.main);
            self.total = Mathf.CeilToInt((float)tl.duration * 60f);
            Debug.Log($"[StartScene] {s.name}: {tl.name}, {self.total} frames, button at {s.frame}, master {(self.master ? masterPrefab.name : "none")}");
            return self;
        }

        /// Starts the timeline and returns once it reaches the setting's frame (the Start button's cue).
        public IEnumerator Enter()
        {
            Running = true;
            var fa = dancer ? dancer.GetComponent<FaceAnimator>() : null;
            if (fa) fa.holdLast = true;
            startTime = Time.time;
            if (master) master.SetActive(true);
            cam.overridePose = Pose;
            Step();
            while (Frame < setting.frame) yield return null;
        }

        void Update() { if (Running) Step(); }

        (Vector3, Quaternion)? endPose;   // the camera at the timeline's end, kept while she idles

        void Step()
        {
            float secs = Time.time - startTime;
            Frame = Mathf.FloorToInt(secs * 60f);
            // Continuous time (not whole 1/60 frames): stepped poses at uneven frame times shook the hair.
            director.time = Mathf.Clamp(secs, 0f, total / 60f);
            if (life)
            {
                if (!life.cam) life.cam = Camera.main;
                life.lookWeight = Mathf.Clamp01(secs / 1f);
                life.idleWeight = Mathf.Clamp01((secs - total / 60f) / 1f);
            }
            director.Evaluate();
        }

        (Vector3, Quaternion)? Pose()
        {
            if (!Running) return null;
            // past the timeline's end only she keeps moving (the idle back-and-forth): the camera stays
            if (Frame >= total && endPose.HasValue) return endPose;
            var (pos, rot) = cam.Normal(locator: locator);
            var adj = noAdjust ? Vector3.zero : HeadAdjust(Frame);
            // the clip's camera aims ~15 degrees beside her head through the walk-in, which on a portrait
            // screen puts her at or past the right edge; Android keeps her face in view. Aim at the
            // head (the rig's camera looks along -forward), easing back to the clip's own aim by the
            // Tap to Start frame, whose framing matches Android.
            var headT = HeadBone();
            if (headT && Frame < setting.frame)
            {
                var to = headT.position - (pos + adj);
                if (to.sqrMagnitude > 1e-4f)
                {
                    var look = Quaternion.LookRotation(-to.normalized, Vector3.up);
                    float w = Mathf.Clamp01((setting.frame - Frame) / 70f);
                    rot = Quaternion.Slerp(rot, look, w);
                }
            }
            if (logFrames && Frame / 30 != lastLogged && Frame <= 330) { lastLogged = Frame / 30; { var an = dancer.GetComponent<Animator>(); var hips = an && an.isHuman ? an.GetBoneTransform(HumanBodyBones.Hips) : null; Debug.Log($"[StartScene] frame {Frame}: cam {pos} fwd {rot * Vector3.forward} adj {HeadAdjust(Frame)}{(noAdjust ? " (off)" : "")}, dancer {dancer.transform.position} rotY {dancer.transform.eulerAngles.y:F0}, hips {(hips ? hips.position.ToString() : "-")}, body yaw {(an ? an.bodyRotation.eulerAngles.y : 0):F0}, animator {(an && an.runtimeAnimatorController ? an.runtimeAnimatorController.name : "none")} rm {(an ? an.applyRootMotion : false)}"); } }
            if (master)
            {
                master.transform.position = masterBase + adj;
                // Android shows nothing of the Master once the hands are gone; here the arm's cut end
                // came into view at the right as the camera pulled back
                if (master.activeSelf && Frame >= setting.frame - 100 && !HandsInView())
                {
                    master.SetActive(false);
                    Debug.Log($"[StartScene] the Master's hands left at frame {Frame}");
                }
            }
            if (capFrames != null && capNext < capFrames.Length && Frame >= capFrames[capNext])
            {
                ScreenCapture.CaptureScreenshot($"start_{capFrames[capNext]}.png");
                Debug.Log($"[StartScene] capture {capFrames[capNext++]} at frame {Frame}");
            }
            if (Frame >= total) endPose = (pos + adj, rot);
            return (pos + adj, rot);
        }

        static readonly bool noAdjust = Environment.GetEnvironmentVariable("START_ADJ") == "0";
        static readonly bool logFrames = Environment.GetEnvironmentVariable("START_LOG") == "1";

        static readonly int[] capFrames = Environment.GetEnvironmentVariable("START_CAPS") is { Length: > 0 } caps
            ? Array.ConvertAll(caps.Split(','), int.Parse) : null;
        int capNext;

        /// Android's first visible frame of the entrance is the close-up of her face (the walk-in
        /// before it, the camera beside and behind her, stays under the loading cover).
        public const int RevealFrame = 60;
        int lastLogged = -1;

        static Transform[] HandBones(Transform root) =>
            Array.FindAll(root.GetComponentsInChildren<Transform>(true),
                t => t.name.StartsWith("Hand_") || t.name.Contains("Finger"));

        bool HandsInView()
        {
            var view = Camera.main;
            if (!view) return true;
            const float margin = 0.04f;   // the glove is wider than its bones
            foreach (var b in handBones)
            {
                var v = view.WorldToViewportPoint(b.position);
                if (v.z > 0 && v.x > -margin && v.x < 1 + margin && v.y > -margin && v.y < 1 + margin) return true;
            }
            return false;
        }

        Transform headBone;
        Transform HeadBone()
        {
            if (headBone) return headBone;
            var a = dancer ? dancer.GetComponent<Animator>() : null;
            headBone = a && a.isHuman ? a.GetBoneTransform(HumanBodyBones.Head) : null;
            return headBone;
        }

        Vector3 HeadAdjust(int frame)
        {
            var heads = setting.headPositionList;
            if (!heads || heads.positions == null || heads.positions.Length < 5) return Vector3.zero;
            var a = dancer.GetComponent<Animator>();
            var head = a && a.isHuman ? a.GetBoneTransform(HumanBodyBones.Head) : null;
            var root = a && a.isHuman ? a.GetBoneTransform(HumanBodyBones.Hips) : null;
            if (!head || !root) return Vector3.zero;
            int n = heads.positions.Length / 5;
            int hit = Mathf.Clamp(frame, heads.startFrame, heads.startFrame + n - 1);
            int i = (hit - heads.startFrame) * 5;
            var p = heads.positions;
            return new Vector3(root.position.x - p[i + 3], head.position.y - p[i + 1], root.position.z - p[i + 4]);
        }

        /// PlayStartEnter's end, in every quest: a screen cross-fade to the dance's opening frame (toDance
        /// poses it), where the How to Play pages and Tap to Start show.
        public IEnumerator CutToDance(Action toDance, float seconds = 20f / 60f)
        {
            yield return new WaitForEndOfFrame();
            var shot = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
            shot.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0, false);
            shot.Apply(false);
            var canvas = new GameObject("StartCutFade").AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 400;
            var img = new GameObject("Shot").AddComponent<RawImage>();
            img.transform.SetParent(canvas.transform, false);
            var rt = img.rectTransform; rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            img.raycastTarget = false;
            img.texture = shot;
            Running = false;
            if (master) Destroy(master);
            director.Stop();
            Destroy(director.gameObject);
            Destroy(locator.parent.gameObject);
            // she stays alive over the opening frame until the dance starts (Android: breathing, blinking,
            // looking at the camera, her start line's smile held)
            if (life) { life.cam = Camera.main; life.lookWeight = 1; life.idleWeight = 1; }
            foreach (var c in dancer.GetComponentsInChildren<Rebuild.Physics.MeshClothSolver>(true)) c.SetSkipSwing();
            foreach (var c in dancer.GetComponentsInChildren<Rebuild.Physics.BoneClothSolver>(true)) c.SetSkipSwing();
            cam.overridePose = null;
            toDance?.Invoke();
            Debug.Log($"[StartScene] cut to the dance at frame {Frame}");
            for (float t = 0; t < seconds; t += Time.deltaTime)
            {
                img.color = new Color(1, 1, 1, 1 - t / seconds);
                yield return null;
            }
            Destroy(canvas.gameObject);
            Destroy(shot);
        }

        /// The tap: PlayStartWait turns blinking and eye shaking off.
        public void StopBlinking() { if (life) life.blinking = false; }

        /// After her line: the idle sway and the look-at ease out (danceAutoIdleFadeoutTime, 20 frames),
        /// so the dance takes over from its own pose.
        public IEnumerator FadeIdle(float seconds = 20f / 60f)
        {
            for (float t = 0; life && t < seconds; t += Time.deltaTime)
            {
                life.idleWeight = life.lookWeight = 1 - t / seconds;
                yield return null;
            }
            if (life) life.idleWeight = life.lookWeight = 0;
        }

        /// The dance starts.
        public void EndHold()
        {
            if (life) Destroy(life);
            var fa = dancer ? dancer.GetComponent<FaceAnimator>() : null;
            if (fa) fa.holdLast = false;
            Destroy(this);
        }
    }
}

// The close-up after the tutorial dance (DancePhaseResult.PlayResultTutorial): Mash steps up to the
// camera, joins her hands and says INGAME_RESULT_TUTORIAL (1037, "I can't believe that was your
// first dance. / You were wonderful, Master!").
//   - Timeline: Dress/Dance/Common/TutorialResult (9 s): "character" (TutorialResult, blended from
//     the song's last pose), "camera" (TutorialResultCamera on a locator), "master" (empty).
//     ChangeTimelineAnimatorBind binds the dancer's Animator by stream name.
//   - The voice: an Observable.Timer of resultVoiceDirayTime (3166.7 ms, Dance.unity) calling
//     ActorController.PlayVoiceWithPlayingCheck(1037).
//   - PlayWait: until the director ends; then the clear scenario follows as for any first clear.
//   - No fade: the original sets the new playableAsset on the dance's own director, so Mash goes
//     straight on from the song's last pose. The bones ease from that pose over BlendTime here, in
//     case the clip's first frame and the song's last frame differ a little.
using System.Collections;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Rebuild.Dance
{
    public class TutorialResultScene : MonoBehaviour
    {
        const float VoiceDelay = 3.1667f;
        PlayableDirector director;
        Transform locator;
        DanceCameraDirector cam;
        float startTime;
        double duration;
        Transform[] bones;
        Quaternion[] fromRot;
        Vector3[] fromPos;
        const float BlendTime = 0.3f;

        public static IEnumerator Play(MonoBehaviour host, string dressId, GameObject dancer, DanceCameraDirector camera)
        {
            var cat = Data.ContentCatalog.I;
            var tl = cat ? cat.tutorialResult : null;
            if (!tl || !dancer) { Debug.LogWarning("[TutorialResult] no timeline"); yield break; }

            var self = host.gameObject.AddComponent<TutorialResultScene>();
            // the song's last pose, to ease from
            var bones = new System.Collections.Generic.List<Transform>();
            foreach (var t in dancer.GetComponentsInChildren<Transform>(true))
                if (t != dancer.transform && !t.GetComponent<Renderer>()) bones.Add(t);
            self.bones = bones.ToArray();
            self.fromRot = new Quaternion[self.bones.Length];
            self.fromPos = new Vector3[self.bones.Length];
            for (int i = 0; i < self.bones.Length; i++) { self.fromRot[i] = self.bones[i].localRotation; self.fromPos[i] = self.bones[i].localPosition; }
            self.cam = camera;
            var holder = new GameObject("TutorialResultDirector");
            holder.transform.SetParent(host.transform, false);
            var d = self.director = holder.AddComponent<PlayableDirector>();
            d.playOnAwake = false;
            d.timeUpdateMode = DirectorUpdateMode.Manual;
            d.extrapolationMode = DirectorWrapMode.Hold;
            d.playableAsset = tl;
            var locCtrl = DanceCameraRig.CreateLocatorController("CameraCtrl_TutorialResult", host.transform, out self.locator);
            foreach (var track in tl.GetOutputTracks())
            {
                if (track.name == "character") d.SetGenericBinding(track, dancer.GetComponent<Animator>());
                else if (track.name == "camera") d.SetGenericBinding(track, locCtrl);
            }
            d.RebuildGraph();
            self.duration = tl.duration;
            foreach (var c in dancer.GetComponentsInChildren<Rebuild.Physics.MeshClothSolver>(true)) c.SetSkipSwing();
            foreach (var c in dancer.GetComponentsInChildren<Rebuild.Physics.BoneClothSolver>(true)) c.SetSkipSwing();
            self.startTime = Time.time;
            camera.overridePose = self.Pose;
            self.Step();
            Debug.Log($"[TutorialResult] {tl.name}, {tl.duration:F1}s");

            bool voiced = false;
            while (Time.time - self.startTime < self.duration)
            {
                if (!voiced && Time.time - self.startTime >= VoiceDelay) { voiced = true; Rebuild.Audio.Sound.Voice(dressId, 1037); }
                yield return null;
            }
            // let the line finish if it runs past the timeline
            float wait = 0;
            while (Rebuild.Audio.Sound.VoicePlaying && wait < 4f) { wait += Time.deltaTime; yield return null; }
        }

        void Update() => Step();

        void Step()
        {
            if (!director) return;
            director.time = System.Math.Min(Time.time - startTime, duration);
            director.Evaluate();
            float k = (Time.time - startTime) / BlendTime;
            if (bones == null || k >= 1f) { bones = null; return; }
            k = k * k * (3f - 2f * k);
            for (int i = 0; i < bones.Length; i++)
            {
                var b = bones[i];
                if (!b) continue;
                b.localRotation = Quaternion.Slerp(fromRot[i], b.localRotation, k);
                b.localPosition = Vector3.Lerp(fromPos[i], b.localPosition, k);
            }
        }

        (Vector3, Quaternion)? Pose() => cam.Normal(locator: locator);
    }
}

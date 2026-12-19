// What keeps the dancer alive through the start scene, from the original's runtime components
// (CharacterGenerator.AttachEyeComponents adds them; none are in the prefabs):
//   - EyeLookAt: head (FinalIK LookAtIK, CharacterGlobalSetting.ikHeadWeight, 0.75 for Mash) and eyes
//     (blend shapes EyeLeft/Right_Up/Down/Left/Right, 6-13, scaled by eyeLookAtOuter/Inner/Up/Down ratio)
//     towards the camera. The angle-to-weight scale is assumed (full shape at 30 degrees x ratio).
//   - EyeBlinking: ctor defaults speed 0.3 s, interval 3-8 s; EyeClose (shape 5) goes 0 -> 100 -> 0.
//   - AutoIdle "DANCE_START_LOOP" (AutoIdleSetting): over the held last frame, a sine sway per bone,
//     degrees per axis with a period: LeftUpperArm/RightUpperArm (1, 0.5, 0.5; 3 s / 2.5 s),
//     Neck and Hips (0.5, 0.25, 0.25; 5 s / 4 s).
// Order 100: after the timeline's pose and FaceAnimator, before the cloth (1000+) so hair follows the head.
using UnityEngine;

namespace Rebuild.Dance
{
    [DefaultExecutionOrder(100)]
    public class StartSceneLife : MonoBehaviour
    {
        public Camera cam;
        public float lookWeight;          // eased by the scene: 0 off, 1 full
        public float idleWeight;          // the AutoIdle sway (after the entry clip ends)
        public bool blinking = true;      // off from the tap (a blink under way finishes)

        Animator anim;
        Transform head, neck;
        Vector3 faceLocal, upLocal;       // the face's forward/up in head space (from the spawn pose)
        SkinnedMeshRenderer face;
        float blinkLeft = -1, nextBlink;
        float idleTime;

        struct Sway { public Transform t; public Vector3 deg; public float period; }
        Sway[] sways;

        const float HeadWeight = 0.75f, HeadLimit = 50f;
        const float RatioOuter = 0.8f, RatioInner = 0.8f, RatioUp = 0.4f, RatioDown = 1f;

        public static StartSceneLife Attach(GameObject dancer, Camera camera)
        {
            var a = dancer ? dancer.GetComponent<Animator>() : null;
            if (!a || !a.isHuman) return null;
            var l = dancer.AddComponent<StartSceneLife>();
            l.anim = a; l.cam = camera;
            l.head = a.GetBoneTransform(HumanBodyBones.Head);
            l.neck = a.GetBoneTransform(HumanBodyBones.Neck);
            if (l.head)
            {
                l.faceLocal = Quaternion.Inverse(l.head.rotation) * dancer.transform.forward;
                l.upLocal = Quaternion.Inverse(l.head.rotation) * dancer.transform.up;
            }
            foreach (var r in dancer.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                if (r.name == "Mesh_Face" && r.sharedMesh && r.sharedMesh.blendShapeCount > 13) { l.face = r; break; }
            Sway S(HumanBodyBones b, Vector3 d, float p) => new Sway { t = a.GetBoneTransform(b), deg = d, period = p };
            l.sways = new[]
            {
                S(HumanBodyBones.LeftUpperArm, new Vector3(1, 0.5f, 0.5f), 3f),
                S(HumanBodyBones.RightUpperArm, new Vector3(1, 0.5f, 0.5f), 2.5f),
                S(HumanBodyBones.Neck, new Vector3(0.5f, 0.25f, 0.25f), 5f),
                S(HumanBodyBones.Hips, new Vector3(0.5f, 0.25f, 0.25f), 4f),
            };
            l.nextBlink = Time.time + Random.Range(3f, 8f);
            return l;
        }

        void LateUpdate()
        {
            Idle();
            Look();
            Blink();
        }

        void Idle()
        {
            if (idleWeight <= 0) { idleTime = 0; return; }
            idleTime += Time.deltaTime;
            foreach (var s in sways)
            {
                if (!s.t) continue;
                float k = Mathf.Sin(idleTime * 2 * Mathf.PI / s.period) * idleWeight;
                s.t.localRotation *= Quaternion.Euler(s.deg * k);
            }
        }

        void Look()
        {
            if (!head || !cam || lookWeight <= 0) { ClearEyes(); return; }
            var to = cam.transform.position - head.position;
            if (to.sqrMagnitude < 1e-4f) return;
            to.Normalize();
            var fwd = head.rotation * faceLocal;
            // the head turns most of the way (ikHeadWeight), limited so it never twists
            var full = Quaternion.FromToRotation(fwd, to);
            full.ToAngleAxis(out float ang, out Vector3 axis);
            if (ang > 180) ang -= 360;
            float turn = Mathf.Clamp(ang * HeadWeight, -HeadLimit, HeadLimit) * lookWeight;
            var rot = Quaternion.AngleAxis(turn, axis);
            if (neck) { neck.rotation = Quaternion.AngleAxis(turn * 0.3f, axis) * neck.rotation; head.rotation = Quaternion.AngleAxis(turn * 0.7f, axis) * head.rotation; }
            else head.rotation = rot * head.rotation;

            // the eyes take the rest, as blend shapes
            if (!face) return;
            var local = Quaternion.Inverse(head.rotation) * to;
            var f = faceLocal.normalized; var u = upLocal.normalized; var r = Vector3.Cross(u, f);
            // r = up x forward is her right (Unity is left-handed); yaw > 0: the target is to her right
            float yaw = Mathf.Atan2(Vector3.Dot(local, r), Vector3.Dot(local, f)) * Mathf.Rad2Deg;
            float pitch = Mathf.Asin(Mathf.Clamp(Vector3.Dot(local, u), -1, 1)) * Mathf.Rad2Deg;
            float W(float deg, float ratio) => Mathf.Clamp(deg * ratio * 100f / 60f, 0, 100) * lookWeight;
            float right = W(yaw, 1), left = W(-yaw, 1);
            // shape names from her side; the eye on the side looked to turns outward ("outer")
            face.SetBlendShapeWeight(6, W(pitch, RatioUp));
            face.SetBlendShapeWeight(7, W(pitch, RatioUp));
            face.SetBlendShapeWeight(8, W(-pitch, RatioDown));
            face.SetBlendShapeWeight(9, W(-pitch, RatioDown));
            face.SetBlendShapeWeight(10, left * RatioOuter);   // left eye looking left: outer
            face.SetBlendShapeWeight(11, left * RatioInner);   // right eye looking left: inner
            face.SetBlendShapeWeight(12, right * RatioInner);  // left eye looking right: inner
            face.SetBlendShapeWeight(13, right * RatioOuter);  // right eye looking right: outer
            eyesSet = true;
        }

        bool eyesSet;
        void ClearEyes()
        {
            if (!eyesSet || !face) return;
            for (int i = 6; i <= 13; i++) face.SetBlendShapeWeight(i, 0);
            eyesSet = false;
        }

        void Blink()
        {
            if (!face) return;
            if (blinking && blinkLeft < 0 && Time.time >= nextBlink) blinkLeft = 0.3f;
            if (blinkLeft < 0) return;
            blinkLeft -= Time.deltaTime;
            if (blinkLeft <= 0)
            {
                blinkLeft = -1;
                face.SetBlendShapeWeight(5, 0);
                nextBlink = Time.time + Random.Range(3f, 8f);
                return;
            }
            float p = 1 - blinkLeft / 0.3f;                       // 0..1 through the blink
            float w = 100 - Mathf.Abs(Mathf.Lerp(-100, 100, p));  // 0 -> 100 -> 0
            face.SetBlendShapeWeight(5, w);
        }

        void OnDestroy() { ClearEyes(); }
    }
}

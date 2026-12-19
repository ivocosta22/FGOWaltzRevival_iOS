// Mash's head and eyes on Home, from the original's runtime components (CharacterGenerator adds them):
//   - EyeLookAt (homeMode) with FinalIK's LookAtIK: she looks at the camera through the greeting and
//     through a reaction; LookAtActive(false) lets go over 1.8 s, and she idles as animated.
//     The head turns by homeIkHeadWeight, less when the camera is more than 40 degrees off her neck's
//     forward, not at all past 90. The eyes are the blend shapes 6-13: angle x ratio.
//   - EyeBlinking and EyeShaking: only while she idles.
// Order 100: after the animator, before the cloth (1000+) so the hair follows the head.
using UnityEngine;

namespace Rebuild.UI
{
    [DefaultExecutionOrder(100)]
    public class HomeGaze : MonoBehaviour
    {
        // CharacterGlobalSetting, home values
        const float HeadWeight = 0.9f, Outer = 0.75f, Inner = 0.25f, Up = 0f, Down = 1f;
        // EyeLookAt's defaults
        const float HalfIpd = 0.04f, LimitFrom = 40f, LimitTo = 90f, Transition = 1.8f;
        // LookAtIK's defaults
        const float ClampHead = 0.5f;
        const int ClampSmoothing = 2;

        Transform target, head, neck, eyes;
        Vector3 headAxis;
        SkinnedMeshRenderer face;
        float weight = 1, time;
        int transition; // 1 turning to the camera, 2 letting go
        bool idle;
        public bool paused; // the world is held: she keeps her look, nothing moves on

        public static HomeGaze Attach(GameObject dancer, Transform camera)
        {
            var a = dancer.GetComponent<Animator>();
            if (!a || !a.isHuman) return null;
            var g = dancer.AddComponent<HomeGaze>();
            g.target = camera;
            g.head = a.GetBoneTransform(HumanBodyBones.Head);
            g.neck = a.GetBoneTransform(HumanBodyBones.Neck);
            foreach (var r in dancer.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                if (r.name == "Mesh_Face" && r.sharedMesh && r.sharedMesh.blendShapeCount > 13) { g.face = r; g.eyes = r.transform.parent; break; }
            if (!g.head || !g.neck) { Destroy(g); return null; }
            g.headAxis = Quaternion.Inverse(g.head.rotation) * dancer.transform.forward; // the spawn pose faces forward
            return g;
        }

        /// ActorController.LookAtActive.
        public void Look(bool on)
        {
            int want = on ? 1 : 2;
            if (transition == want || transition == 0 && weight == (on ? 1 : 0)) return;
            time = transition != 0 ? Transition - time : 0;
            transition = want;
        }

        /// Blinking and the small eye movements.
        public void Idle(bool on)
        {
            if (idle == on) return;
            idle = on;
            blinkLeft = shakeLeft = 0;
            nextBlink = Time.time + Random.value * 8f;
            nextShake = Time.time + Random.value * 3f;
        }

        void LateUpdate()
        {
            if (!target) return;
            if (transition != 0 && !paused)
            {
                time += Time.deltaTime;
                float t = Mathf.Clamp01(time / Transition);
                weight = transition == 1 ? t : 1 - t;
                if (t >= 1) { transition = 0; time = 0; }
            }
            if (face)
            {
                Eye(-HalfIpd, 6, 8, 10, 12, Outer, Inner);
                Eye(HalfIpd, 7, 9, 11, 13, Inner, Outer);
                if (idle && !paused) { Shake(); Blink(); }
            }
            Head();
        }

        static Vector2 Angles(Vector3 v) => new Vector2(Mathf.Atan2(v.x, v.z), Mathf.Atan2(v.y, Mathf.Sqrt(v.x * v.x + v.z * v.z))) * Mathf.Rad2Deg;

        void Eye(float offset, int up, int down, int left, int right, float leftRatio, float rightRatio)
        {
            var a = Angles(Quaternion.Inverse(eyes.rotation) * (target.position - eyes.position) + new Vector3(offset, 0, 0));
            void Set(int shape, float angle, float ratio) => face.SetBlendShapeWeight(shape, Mathf.Clamp(angle * ratio * weight, 0, 100));
            Set(left, -a.x, leftRatio);
            Set(right, a.x, rightRatio);
            Set(down, -a.y, Down);
            Set(up, a.y, Up);
        }

        void Head()
        {
            // "LookAtBase", the object CharacterGenerator hangs on the neck
            var off = Angles(Quaternion.Inverse(neck.rotation * Quaternion.Euler(-90, 0, 90)) * (target.position - neck.TransformPoint(-0.15f, 0, 0)));
            float angle = Mathf.Max(Mathf.Abs(off.x), Mathf.Abs(off.y));
            float w = weight * HeadWeight * (1 - Mathf.InverseLerp(LimitFrom, LimitTo, angle));
            if (w <= 0) return;
            // IKSolverLookAt.SolveHead, without a spine
            var forward = head.rotation * headAxis;
            var to = Vector3.Lerp(forward, (target.position - head.position).normalized, w).normalized;
            float dot = 1 - Vector3.Angle(forward, to) / 180f;
            float targetClamp = dot >= 1 ? 1 : Mathf.Clamp01(1 - (ClampHead - dot) / (1 - dot));
            float clamp = Mathf.Clamp01(dot / ClampHead);
            for (int i = 0; i < ClampSmoothing; i++) clamp = Mathf.Sin(clamp * Mathf.PI * 0.5f);
            to = Vector3.Slerp(forward, to, clamp * targetClamp);
            head.rotation = Quaternion.Lerp(head.rotation, Quaternion.FromToRotation(forward, to) * head.rotation, w);
        }

        float blinkLeft, nextBlink, shakeLeft, nextShake;

        void Blink()
        {
            if (blinkLeft <= 0 && Time.time > nextBlink) blinkLeft = 0.3f;
            if (blinkLeft <= 0) return;
            blinkLeft -= Time.deltaTime;
            face.SetBlendShapeWeight(5, blinkLeft <= 0 ? 0 : 100 - Mathf.Abs(Mathf.Lerp(-100, 100, 1 - blinkLeft / 0.3f)));
            if (blinkLeft <= 0) nextBlink = Time.time + Random.value * 8f;
        }

        void Shake()
        {
            if (shakeLeft <= 0 && Time.time > nextShake) shakeLeft = 0.1f;
            if (shakeLeft <= 0) return;
            shakeLeft -= Time.deltaTime;
            if (shakeLeft <= 0) { nextShake = Time.time + Random.value * 3f; return; }
            for (int side = 0; side < 2; side++)
            {
                int shape = 6 + side + 2 * Random.Range(0, 3);
                face.SetBlendShapeWeight(shape, face.GetBlendShapeWeight(shape) + Random.Range(1, 5));
            }
        }
    }
}

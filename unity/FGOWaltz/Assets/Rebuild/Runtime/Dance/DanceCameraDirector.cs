// The dance camera's pose on top of the timeline locators, as DancePhasePlayNormal.UpdateCamera builds
// it (ISIL):
//   1. Tension zoom. DanceSetting.GetTensionZoomRatio(level, tension): the table whose
//      [minLevel, maxLevel] holds the level; p = tension − (level − 1) × 10000; the ratio is the
//      dollyRatio of the entry with the highest point ≤ p (a step, no interpolation).
//      DanceHelper.BlendTensionZoomCamera: pos = locator.position + Lerp(normalPosition, dollyPosition, r)
//      (world space), rot = locator.rotation × Euler(Lerp(normalRotation, dollyRotation, r)).
//      In Watch mode (IsPlayModeNormal false) it uses appreciationPosition / appreciationRotation.
//      When the ratio changes, the pose moves there over tensionZoomMoveFrame frames along
//      tensionZoomMoveCurve (the original lerps the poses; here the ratio is eased).
//   2. Head adjust. DancePhaseBase.CalcAdjustHeadPostion(animSetting.headPositionList, frame, ref pos,
//      isRoot: true): pos += actual − recorded, where recorded = DanceHeadPositionList.Get (5 floats
//      per frame: head x, y, z, root x, root z; with isRoot: (root x, head y, root z); frame clamped
//      to the list) and actual = (root.x, head.y, root.z) of the current dancer. Dancers of a
//      different size are framed like the recorded model. The cross-fade between the old and new
//      actor during a dress change is not rebuilt (the current dancer is used at once).
//   3. Cut-in (DancePhasePlayTensionUpScene): see DanceTensionUp; it supplies its own pose here.
using System;
using Dress.Scenes.Dance;
using Rebuild.Data;
using UnityEngine;

namespace Rebuild.Dance
{
    public class DanceCameraDirector
    {
        readonly DanceSetting setting;
        readonly DanceHeadPositionList heads;
        readonly bool watch;
        public Transform normalLocator, chainLocator;
        public Func<GameObject> currentDancer;

        // tension zoom state
        float zoomFrom, zoomTo, zoomNow;
        int zoomStart = int.MinValue;
        readonly int zoomMoveFrames;
        readonly AnimationCurve zoomCurve;
        readonly Vector3 nPos, dPos, nRot, dRot, appPos, appRot;
        readonly DanceSetting.TensionZoomTable[] tables;

        /// Set by the cut-in while it runs: overrides the pose.
        public Func<(Vector3, Quaternion)?> overridePose;

        GameObject boneOwner;
        Transform head, root;
        bool logged;

        public DanceCameraDirector(DanceSetting s, DanceAnimSetting anim, bool watch)
        {
            setting = s; this.watch = watch;
            heads = anim ? anim.headPositionList : null;
            tables = GameData.Field<DanceSetting.TensionZoomTable[]>(s, "tensionZoomTables");
            zoomMoveFrames = GameData.Field<int>(s, "tensionZoomMoveFrame");
            zoomCurve = GameData.Field<AnimationCurve>(s, "tensionZoomMoveCurve");
            var adj = GameData.Field<DanceSetting.TensionZoomAdjustData>(s, "tensionZoomAdjust");
            if (adj != null)
            {
                nPos = GameData.Field<Vector3>(adj, "normalPosition"); dPos = GameData.Field<Vector3>(adj, "dollyPosition");
                nRot = GameData.Field<Vector3>(adj, "normalRotation"); dRot = GameData.Field<Vector3>(adj, "dollyRotation");
            }
            appPos = GameData.Field<Vector3>(s, "appreciationPosition");
            appRot = GameData.Field<Vector3>(s, "appreciationRotation");
        }

        public float ZoomRatio(int level, int tension)
        {
            if (tables == null) return 0;
            foreach (var t in tables)
            {
                if (t.minLevel > level || t.maxLevel < level) continue;
                int p = tension - (level - 1) * 10000;
                float r = 0; int best = 0;
                if (t.list != null)
                    foreach (var e in t.list)
                        if (e.point <= p && e.point > best) { best = e.point; r = e.dollyRatio; }
                return r;
            }
            return 0;
        }

        /// Called each frame with the song frame and the Unison state.
        public void Tick(int frame, int level, int tension)
        {
            float target = watch ? 0 : ZoomRatio(level, tension);
            if (!Mathf.Approximately(target, zoomTo))
            {
                zoomFrom = zoomNow; zoomTo = target; zoomStart = frame;
            }
            float k = zoomMoveFrames > 0 ? Mathf.Clamp01((frame - zoomStart) / (float)zoomMoveFrames) : 1f;
            zoomNow = Mathf.LerpUnclamped(zoomFrom, zoomTo, zoomCurve != null && zoomCurve.length > 0 ? zoomCurve.Evaluate(k) : k);
            Frame = frame;
        }

        public int Frame { get; private set; }

        /// BlendTensionZoomCamera on the given locator (the normal one by default).
        public (Vector3 pos, Quaternion rot) Normal(float? ratio = null, Transform locator = null)
        {
            locator = locator ? locator : normalLocator;
            float r = ratio ?? zoomNow;
            if (watch)
                return (locator.position + appPos, locator.rotation * Quaternion.Euler(appRot));
            return (locator.position + Vector3.Lerp(nPos, dPos, r),
                    locator.rotation * Quaternion.Euler(Vector3.Lerp(nRot, dRot, r)));
        }

        /// CalcAdjustHeadPostion with isRoot = true.
        public Vector3 HeadAdjust(int frame)
        {
            if (heads == null || heads.positions == null || heads.positions.Length < 5) return Vector3.zero;
            var go = currentDancer?.Invoke();
            if (!go) return Vector3.zero;
            if (go != boneOwner)
            {
                boneOwner = go;
                var a = go.GetComponentInChildren<Animator>();
                head = a && a.isHuman ? a.GetBoneTransform(HumanBodyBones.Head) : null;
                root = a && a.isHuman ? a.GetBoneTransform(HumanBodyBones.Hips) : null;
                if (!head) head = FindBone(go.transform, "head");
                if (!root) root = FindBone(go.transform, "hips");
            }
            if (!head || !root) return Vector3.zero;
            int n = heads.positions.Length / 5;
            int hit = Mathf.Clamp(frame, heads.startFrame, heads.startFrame + n - 1);
            int i = (hit - heads.startFrame) * 5;
            var p = heads.positions;
            var recorded = new Vector3(p[i + 3], p[i + 1], p[i + 4]);
            var actual = new Vector3(root.position.x, head.position.y, root.position.z);
            if (!logged && frame > 600)
            {
                logged = true;
                Debug.Log($"[Camera] head adjust at {frame}: recorded {recorded:F3} actual {actual:F3} (head {head.name} {head.position:F3}, root {root.name} {root.position:F3}; list head {new Vector3(p[i], p[i + 1], p[i + 2]):F3})");
            }
            return actual - recorded;
        }

        static Transform FindBone(Transform t, string part)
        {
            foreach (var c in t.GetComponentsInChildren<Transform>(true))
                if (c.name.ToLowerInvariant().EndsWith(part)) return c;
            return null;
        }

        public (Vector3 pos, Quaternion rot) Pose()
        {
            var o = overridePose?.Invoke();
            if (o.HasValue) return o.Value;
            var (pos, rot) = Normal();
            return (pos + HeadAdjust(Frame), rot);
        }
    }
}

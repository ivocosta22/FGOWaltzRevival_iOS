// The position-based solver shared by the mesh and bone cloth replacements. Particles are the
// cloth's used vertices (indices as in ClothData); base = the animated pose this frame.
using System.Collections.Generic;
using MagicaCloth;
using UnityEngine;

namespace Rebuild.Physics
{
    public class ClothSim
    {
        public ClothData data;
        public ClothParams P;
        public int iterations = 3;
        public bool[] moves;
        public float[] depth, radius;
        public Vector3[] pos, prev, basePos;
        public readonly List<ClothCollider> colliders = new List<ClothCollider>();
        float accum;

        public ClothSim(ClothData data, ClothParams p, int count)
        {
            this.data = data; P = p;
            moves = new bool[count]; depth = new float[count]; radius = new float[count];
            pos = new Vector3[count]; prev = new Vector3[count]; basePos = new Vector3[count];
            for (int k = 0; k < count; k++)
            {
                moves[k] = k < data.selectionData.Count && data.selectionData[k] == SelectionData.Move;
                depth[k] = k < data.vertexDepthList.Count ? data.vertexDepthList[k] : 0f;
                radius[k] = ClothParamUtil.Eval(P.radius, depth[k]);
            }
        }

        // largest distance of a moving particle from its animated position (diagnostics)
        public float MaxOffset()
        {
            float m = 0;
            for (int k = 0; k < pos.Length; k++) if (moves[k]) m = Mathf.Max(m, (pos[k] - basePos[k]).magnitude);
            return m;
        }

        public void Reset()
        {
            for (int k = 0; k < pos.Length; k++) pos[k] = prev[k] = basePos[k];
        }

        // basePos must be filled for this frame. Steps at 60 Hz; resets on teleports/seeks.
        public void Advance(float deltaTime, IEnumerable<ColliderComponent> colliderList)
        {
            float jump = 0;
            for (int k = 0; k < pos.Length; k++) if (!moves[k]) jump = Mathf.Max(jump, (basePos[k] - pos[k]).magnitude);
            if (jump > 0.3f) { Reset(); accum = 0; }
            const float dt = 1f / 60f;
            // one step per rendered frame at 60 fps (2-3 on long frames): a fixed-rate accumulator gives
            // 0 or 2 steps on frames whose time jitters around 1/60 s, and the cloth (chest ribbon, hair
            // tips) then lags the body one frame and catches up the next, which reads as stutter
            int steps = Mathf.Clamp(Mathf.RoundToInt(deltaTime / dt), 1, 3);
            ClothCollider.Gather(colliderList, colliders);
            for (int i = 0; i < steps; i++) Step(dt);
        }

        public void Step(float dt)
        {
            var p = P;
            float gravity = p.useGravity ? ClothParamUtil.Eval(p.gravity, 0) : 0f;
            int n = pos.Length;
            for (int k = 0; k < n; k++)
            {
                if (!moves[k]) { prev[k] = pos[k] = basePos[k]; continue; }
                var v = pos[k] - prev[k];
                if (p.useDrag) v *= 1f - ClothParamUtil.Eval(p.drag, depth[k]);
                if (p.useMaxVelocity)
                {
                    float max = ClothParamUtil.Eval(p.maxVelocity, depth[k]) * dt;
                    if (v.sqrMagnitude > max * max) v = v.normalized * max;
                }
                prev[k] = pos[k];
                pos[k] += v + new Vector3(0, gravity * dt * dt, 0);
            }
            for (int it = 0; it < iterations; it++)
            {
                Distances(data.structDistanceDataList, data.structDistanceReferenceList, p.structDistanceStiffness, float.MaxValue);
                if (p.useBendDistance)
                    Distances(data.bendDistanceDataList, data.bendDistanceReferenceList, p.bendDistanceStiffness, float.MaxValue);
                if (p.useNearDistance)
                    Distances(data.nearDistanceDataList, data.nearDistanceReferenceList, p.nearDistanceStiffness, -1f);
                if (p.useRestoreRotation) RestoreRotation();
                if (p.useClampRotation) ClampRotation();
                if (p.useClampDistanceRatio) ClampRootDistance();
                if (p.useClampPositionLength) ClampPosition();
                if (p.useSpring) Spring();
                if (p.useCollision) Collide();
            }
        }

        // one-sided: each listed vertex moves toward its rest distance to the target (rest = base pose)
        void Distances(RestoreDistanceConstraint.RestoreDistanceData[] list, ReferenceDataIndex[] refs, BezierParam stiffness, float nearLimit)
        {
            if (list == null || refs == null) return;
            var p = P;
            for (int k = 0; k < refs.Length && k < pos.Length; k++)
            {
                if (!moves[k]) continue;
                var r = refs[k];
                float s = ClothParamUtil.Eval(stiffness, depth[k]);
                float nearLen = nearLimit < 0 ? ClothParamUtil.Eval(p.nearDistanceLength, depth[k]) : 0f;
                Vector3 corr = default; int cnt = 0;
                for (int i = r.startIndex; i < r.startIndex + r.count; i++)
                {
                    int t = list[i].targetVertexIndex;
                    float rest = (basePos[k] - basePos[t]).magnitude;
                    if (nearLimit < 0 && rest > nearLen) continue;
                    var d = pos[k] - pos[t]; float len = d.magnitude;
                    if (len < 1e-6f) continue;
                    float share = moves[t] ? 0.5f : 1f;
                    corr += d / len * (rest - len) * share; cnt++;
                }
                if (cnt > 0) pos[k] += corr / cnt * s;
            }
        }

        void RestoreRotation()
        {
            var list = data.restoreRotationDataList; var refs = data.restoreRotationReferenceList;
            if (list == null || refs == null) return;
            for (int k = 0; k < refs.Length && k < pos.Length; k++)
            {
                if (!moves[k]) continue;
                float power = ClothParamUtil.Eval(P.restoreRotation, depth[k]);
                var r = refs[k];
                for (int i = r.startIndex; i < r.startIndex + r.count; i++)
                {
                    int t = list[i].targetVertexIndex;
                    var want = pos[t] + (basePos[k] - basePos[t]);
                    pos[k] += (want - pos[k]) * power;
                }
            }
        }

        void ClampRotation()
        {
            var list = data.clampRotationDataList;
            if (list == null) return;
            foreach (var d in list)
            {
                int k = d.vertexIndex, pi = d.parentVertexIndex;
                if (pi < 0 || !moves[k]) continue;
                float maxAng = ClothParamUtil.Eval(P.clampRotationAngle, depth[k]);
                var baseDir = basePos[k] - basePos[pi];
                var cur = pos[k] - pos[pi];
                float len = cur.magnitude;
                if (len < 1e-6f || baseDir.sqrMagnitude < 1e-12f) continue;
                float ang = Vector3.Angle(baseDir, cur);
                if (ang <= maxAng) continue;
                var dir = Vector3.Slerp(baseDir.normalized, cur / len, maxAng / ang);
                pos[k] = pos[pi] + dir * len;
            }
        }

        void ClampRootDistance()
        {
            var list = data.rootDistanceDataList;
            if (list == null) return;
            var p = P;
            foreach (var d in list)
            {
                int k = d.vertexIndex, t = d.targetVertexIndex;
                if (!moves[k]) continue;
                float rest = (basePos[k] - basePos[t]).magnitude;
                var v = pos[k] - pos[t]; float len = v.magnitude;
                if (len < 1e-6f) continue;
                float cl = Mathf.Clamp(len, rest * p.clampDistanceMinRatio, rest * p.clampDistanceMaxRatio);
                if (cl != len) pos[k] = pos[t] + v / len * cl;
            }
        }

        void ClampPosition()
        {
            for (int k = 0; k < pos.Length; k++)
            {
                if (!moves[k]) continue;
                float max = ClothParamUtil.Eval(P.clampPositionLength, depth[k]);
                var d = pos[k] - basePos[k];
                if (d.sqrMagnitude > max * max) pos[k] = basePos[k] + d.normalized * max;
            }
        }

        void Spring()
        {
            for (int k = 0; k < pos.Length; k++)
                if (moves[k]) pos[k] += (basePos[k] - pos[k]) * P.springPower * P.springIntensity * 10f;
        }

        void Collide()
        {
            for (int k = 0; k < pos.Length; k++)
            {
                if (!moves[k]) continue;
                foreach (var c in colliders) c.Push(ref pos[k], radius[k]);
            }
        }
    }
}

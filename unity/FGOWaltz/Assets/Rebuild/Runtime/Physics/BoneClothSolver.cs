// Free replacement for MagicaCloth's MagicaBoneCloth and MagicaBoneSpring (hair, ribbons, stole,
// bust). Particles are the component's useTransformList entries picked by clothData.useVertexList.
// Every frame: restore the bones' rest local pose under their (animated) parents, read that as the
// base pose, simulate with ClothSim, then rotate each bone so it points at its simulated child
// particles (average over children). Bones without child particles (springs) are moved instead.
using System.Collections.Generic;
using System.Linq;
using MagicaCloth;
using UnityEngine;

namespace Rebuild.Physics
{
    [DefaultExecutionOrder(1001)]
    public class BoneClothSolver : MonoBehaviour
    {
        public BaseCloth source;
        public bool simulate = true;
        public float MaxOffset => sim != null ? sim.MaxOffset() : 0f;

        Transform[] bones;          // per particle
        Vector3[] restLocalPos;
        Quaternion[] restLocalRot;
        int[] order;                // particles sorted parents-first
        List<int>[] childParticles;
        ClothSim sim;
        bool isSpring;

        public static void AttachAll(GameObject root)
        {
            foreach (var c in root.GetComponentsInChildren<MagicaBoneCloth>(true))
                c.gameObject.AddComponent<BoneClothSolver>().source = c;
            foreach (var c in root.GetComponentsInChildren<MagicaBoneSpring>(true))
                c.gameObject.AddComponent<BoneClothSolver>().source = c;
        }

        void Start()
        {
            List<Transform> list; ClothData data;
            if (source is MagicaBoneCloth bc) { list = bc.useTransformList; }
            else { list = ((MagicaBoneSpring)source).useTransformList; isSpring = true; }
            data = source.clothData;
            var use = data.useVertexList;
            int n = use.Count;
            bones = new Transform[n];
            for (int k = 0; k < n; k++) bones[k] = list[use[k]];
            restLocalPos = bones.Select(b => b.localPosition).ToArray();
            restLocalRot = bones.Select(b => b.localRotation).ToArray();
            sim = new ClothSim(data, source.clothParams, n);

            var index = new Dictionary<Transform, int>();
            for (int k = 0; k < n; k++) index[bones[k]] = k;
            childParticles = new List<int>[n];
            for (int k = 0; k < n; k++) childParticles[k] = new List<int>();
            for (int k = 0; k < n; k++)
                for (var t = bones[k].parent; t != null; t = t.parent)
                    if (index.TryGetValue(t, out int pk)) { childParticles[pk].Add(k); break; }
            order = Enumerable.Range(0, n).OrderBy(k => Depth(bones[k])).ToArray();

            RestorePose();
            ReadBase();
            sim.Reset();
        }

        static int Depth(Transform t) { int d = 0; for (; t != null; t = t.parent) d++; return d; }

        void RestorePose()
        {
            foreach (int k in order) { bones[k].localPosition = restLocalPos[k]; bones[k].localRotation = restLocalRot[k]; }
        }

        void ReadBase()
        {
            for (int k = 0; k < bones.Length; k++) sim.basePos[k] = bones[k].position;
        }

        bool skipSwing; // ActorController.SetSkipSwing: no swing on the first frame after re-enabling
        public void SetSkipSwing() { skipSwing = true; }
        void OnEnable() { skipSwing = true; }

        void LateUpdate()
        {
            if (sim == null) return;
            RestorePose();
            ReadBase();
            if (!simulate || skipSwing) { skipSwing = false; sim.Reset(); return; }
            sim.Advance(Time.deltaTime, source.teamData.colliderList);

            // write back parents-first: rotate each bone toward its children's simulated positions
            foreach (int k in order)
            {
                var b = bones[k];
                var kids = childParticles[k];
                if (kids.Count == 0)
                {
                    if (isSpring && sim.moves[k]) b.position = sim.pos[k];
                    continue;
                }
                if (sim.moves[k]) b.position = sim.pos[k];
                Quaternion acc = Quaternion.identity; int cnt = 0;
                Vector4 sum = Vector4.zero;
                foreach (int c in kids)
                {
                    var from = bones[c].position - b.position;   // current (rest) direction
                    var to = sim.pos[c] - b.position;              // simulated direction
                    if (from.sqrMagnitude < 1e-12f || to.sqrMagnitude < 1e-12f) continue;
                    var q = Quaternion.FromToRotation(from, to);
                    if (cnt > 0 && Quaternion.Dot(q, acc) < 0) q = new Quaternion(-q.x, -q.y, -q.z, -q.w);
                    sum += new Vector4(q.x, q.y, q.z, q.w); acc = q; cnt++;
                }
                if (cnt == 0) continue;
                sum /= cnt;
                var avg = new Quaternion(sum.x, sum.y, sum.z, sum.w);
                float m = Mathf.Sqrt(Quaternion.Dot(avg, avg));
                if (m < 1e-6f) continue;
                avg = new Quaternion(avg.x / m, avg.y / m, avg.z / m, avg.w / m);
                b.rotation = avg * b.rotation;
            }
        }
    }
}

// Free replacement for MagicaCloth's MagicaMeshCloth (the skirt). It reads the original data:
//  - MagicaVirtualDeformer.meshData: the reduced "virtual" mesh, skinned to its boneList
//    (vertexInfoList packs count << 28 | start into vertexWeightList; localPos/Nor/Tan per bone);
//  - its MagicaRenderDeformer's meshData.childDataList[0]: each render vertex hangs off up to 4
//    virtual vertices with offsets in that vertex's (normal, tangent) frame;
//  - MagicaMeshCloth.clothData: used vertices, selection (1 = moves), depth, and the precomputed
//    constraint lists (struct/bend/near distance, root distance, restore/clamp rotation);
//  - clothParams and the team's collider list.
// The solver is a plain position-based (Verlet) one, run at 60 Hz in world space after the
// animation. The render mesh's SkinnedMeshRenderer is hidden and a dynamic copy of its mesh is
// drawn with the result.
using System.Collections.Generic;
using MagicaCloth;
using UnityEngine;

namespace Rebuild.Physics
{
    [DefaultExecutionOrder(1000)]
    public class MeshClothSolver : MonoBehaviour
    {
        public MagicaMeshCloth source;
        public int iterations = 3;
        public bool simulate = true;
        public float MaxOffset => sim != null ? sim.MaxOffset() : 0f;
        public float lastRenderError; // validation: base-pose rebuild vs Unity skinning (m)

        // virtual mesh
        Transform[] bones;
        MeshData vmesh;
        Vector3[] vBase, vNorBase, vTanBase, vOut;
        Quaternion[] vFrame;
        // particles (used vertices)
        ClothData data;
        int[] use;
        ClothSim sim;
        // render
        MeshData.ChildData child;
        SkinnedMeshRenderer smr;
        Mesh outMesh;
        Vector3[] rPos, rNor;
        Vector4[] rTan;
        float[] rTanW;
        bool frameNT = true; // LookRotation(normal, tangent) vs (tangent, normal), picked by validation
        Vector3[] triNorBase, triNorSim;
        bool initialized;
        GameObject renderObject; // world-space copy: follows this component's enabled state
        bool skipSwing;          // ActorController.SetSkipSwing: no swing on the first frame after re-enabling

        public void SetSkipSwing() { skipSwing = true; }
        void OnEnable() { skipSwing = true; if (renderObject) renderObject.SetActive(true); }
        void OnDisable() { if (renderObject) renderObject.SetActive(false); }

        ClothParams P => source.clothParams;

        public static void AttachAll(GameObject root)
        {
            foreach (var mc in root.GetComponentsInChildren<MagicaMeshCloth>(true))
                mc.gameObject.AddComponent<MeshClothSolver>().source = mc;
        }

        void Start()
        {
            var vd = source.virtualDeformer.deformer;
            vmesh = vd.meshData;
            bones = vd.boneList.ToArray();
            var rd = vd.renderDeformerList[0].deformer;
            child = vmesh.childDataList[0];
            smr = rd.targetObject.GetComponent<SkinnedMeshRenderer>();
            data = source.clothData;

            int nv = vmesh.vertexCount;
            vBase = new Vector3[nv]; vNorBase = new Vector3[nv]; vTanBase = new Vector3[nv];
            vOut = new Vector3[nv]; vFrame = new Quaternion[nv];
            triNorBase = new Vector3[nv]; triNorSim = new Vector3[nv];

            use = data.useVertexList.ToArray();
            sim = new ClothSim(data, P, use.Length) { iterations = iterations };

            // render output: dynamic copy of the skinned mesh, drawn in world space
            var src = smr.sharedMesh;
            outMesh = Instantiate(src);
            outMesh.name = src.name + " (cloth)";
            outMesh.MarkDynamic();
            int rc = child.vertexCount;
            rPos = new Vector3[rc]; rNor = new Vector3[rc]; rTan = new Vector4[rc]; rTanW = new float[rc];
            var tans = src.tangents;
            for (int i = 0; i < rc; i++) rTanW[i] = i < tans.Length && tans[i].w < 0 ? -1f : 1f;
            var go = new GameObject(smr.name + " (cloth)");
            renderObject = go;
            go.layer = smr.gameObject.layer;
            go.AddComponent<MeshFilter>().sharedMesh = outMesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterials = smr.sharedMaterials;
            mr.shadowCastingMode = smr.shadowCastingMode;
            mr.receiveShadows = smr.receiveShadows;
            mr.lightProbeUsage = smr.lightProbeUsage;

            // validate the frame convention against Unity's own skinning
            SkinVirtual();
            var baked = new Mesh();
            smr.BakeMesh(baked, true);
            var bv = baked.vertices;
            var m = smr.transform.localToWorldMatrix;
            float best = float.MaxValue; bool bestNT = true;
            foreach (bool nt in new[] { true, false })
            {
                frameNT = nt;
                for (int v = 0; v < nv; v++) vOut[v] = vBase[v];
                BaseFrames(); BuildRender();
                float err = 0; int cnt = Mathf.Min(rc, bv.Length);
                for (int i = 0; i < cnt; i++) err += (rPos[i] - m.MultiplyPoint3x4(bv[i])).magnitude;
                err /= Mathf.Max(1, cnt);
                Debug.Log($"[MeshClothSolver] {name}: frame {(nt ? "LookRotation(n,t)" : "LookRotation(t,n)")} mean error {err * 1000f:F2} mm over {cnt} vertices");
                if (err < best) { best = err; bestNT = nt; }
            }
            frameNT = bestNT; lastRenderError = best;
            Destroy(baked);
            smr.enabled = false;
            ResetParticles();
            initialized = true;
        }

        void SkinVirtual()
        {
            for (int v = 0; v < vmesh.vertexCount; v++)
            {
                uint info = vmesh.vertexInfoList[v];
                int start = (int)(info & 0xFFFFFFF), count = (int)(info >> 28);
                Vector3 p = default, nn = default, tt = default;
                for (int w = 0; w < count; w++)
                {
                    var vw = vmesh.vertexWeightList[start + w];
                    var b = bones[vw.parentIndex];
                    p += b.TransformPoint(vw.localPos) * vw.weight;
                    nn += b.TransformDirection(vw.localNor) * vw.weight;
                    tt += b.TransformDirection(vw.localTan) * vw.weight;
                }
                vBase[v] = p; vNorBase[v] = nn.normalized; vTanBase[v] = tt.normalized;
            }
        }

        void ResetParticles()
        {
            for (int k = 0; k < use.Length; k++) sim.basePos[k] = vBase[use[k]];
            sim.Reset();
        }

        Quaternion Frame(Vector3 n, Vector3 t) =>
            frameNT ? Quaternion.LookRotation(n, t) : Quaternion.LookRotation(t, n);

        void BaseFrames()
        {
            for (int v = 0; v < vmesh.vertexCount; v++) vFrame[v] = Frame(vNorBase[v], vTanBase[v]);
        }

        // frames rotated by how each vertex's triangle normal turned between base and simulated pose
        void SimFrames()
        {
            TriNormals(vBase, triNorBase);
            TriNormals(vOut, triNorSim);
            for (int v = 0; v < vmesh.vertexCount; v++)
            {
                var d = Quaternion.FromToRotation(triNorBase[v], triNorSim[v]);
                vFrame[v] = d * Frame(vNorBase[v], vTanBase[v]);
            }
        }

        void TriNormals(Vector3[] p, Vector3[] outN)
        {
            System.Array.Clear(outN, 0, outN.Length);
            var tl = vmesh.triangleList;
            for (int i = 0; i + 2 < tl.Length; i += 3)
            {
                int a = tl[i], b = tl[i + 1], c = tl[i + 2];
                var n = Vector3.Cross(p[b] - p[a], p[c] - p[a]);
                outN[a] += n; outN[b] += n; outN[c] += n;
            }
            for (int v = 0; v < outN.Length; v++)
                outN[v] = outN[v].sqrMagnitude > 1e-16f ? outN[v].normalized : vNorBase[v];
        }

        void BuildRender()
        {
            for (int i = 0; i < child.vertexCount; i++)
            {
                uint info = child.vertexInfoList[i];
                int start = (int)(info & 0xFFFFFFF), count = (int)(info >> 28);
                Vector3 p = default, nn = default, tt = default;
                for (int w = 0; w < count; w++)
                {
                    var vw = child.vertexWeightList[start + w];
                    int v = vw.parentIndex;
                    var q = vFrame[v];
                    p += (vOut[v] + q * vw.localPos) * vw.weight;
                    nn += q * vw.localNor * vw.weight;
                    tt += q * vw.localTan * vw.weight;
                }
                rPos[i] = p; rNor[i] = nn.normalized;
                var tn = tt.normalized;
                rTan[i] = new Vector4(tn.x, tn.y, tn.z, rTanW[i]);
            }
        }

        static readonly bool DiagHem = System.Environment.GetEnvironmentVariable("CLOTH_DIAG") == "1";

        // Diagnostic: lowest point of each submesh, simulated and as skinned (no simulation).
        void LogHem()
        {
            var sb = new System.Text.StringBuilder($"[MeshClothSolver] hem t={Time.time:F1}");
            var m = smr.sharedMesh;
            var basePos = new Vector3[child.vertexCount];
            var keep = (Vector3[])vOut.Clone();
            for (int v = 0; v < vmesh.vertexCount; v++) vOut[v] = vBase[v];
            BaseFrames();
            var simPos = (Vector3[])rPos.Clone();
            BuildRender(); System.Array.Copy(rPos, basePos, rPos.Length);
            System.Array.Copy(keep, vOut, vOut.Length); SimFrames(); System.Array.Copy(simPos, rPos, rPos.Length);
            for (int s = 0; s < m.subMeshCount; s++)
            {
                var d = m.GetSubMesh(s);
                float simY = float.MaxValue, baseY = float.MaxValue, maxD = 0;
                for (int i = d.firstVertex; i < d.firstVertex + d.vertexCount && i < rPos.Length; i++)
                { simY = Mathf.Min(simY, rPos[i].y); baseY = Mathf.Min(baseY, basePos[i].y); maxD = Mathf.Max(maxD, (rPos[i] - basePos[i]).magnitude); }
                sb.Append($" | sub{s} sim miny {simY:F3} skinned miny {baseY:F3} max move {maxD:F3}");
            }
            Debug.Log(sb.ToString());
        }

        void LateUpdate()
        {
            if (!initialized) return;
            SkinVirtual();
            for (int k = 0; k < use.Length; k++) sim.basePos[k] = vBase[use[k]];
            if (simulate && !skipSwing) sim.Advance(Time.deltaTime, source.teamData.colliderList);
            else sim.Reset();
            skipSwing = false;

            for (int v = 0; v < vmesh.vertexCount; v++) vOut[v] = vBase[v];
            for (int k = 0; k < use.Length; k++) vOut[use[k]] = sim.pos[k];
            SimFrames();
            BuildRender();
            if (DiagHem && Time.frameCount % 20 == 0) LogHem();
            outMesh.vertices = rPos;
            outMesh.normals = rNor;
            outMesh.tangents = rTan;
            outMesh.RecalculateBounds();
        }

    }
}

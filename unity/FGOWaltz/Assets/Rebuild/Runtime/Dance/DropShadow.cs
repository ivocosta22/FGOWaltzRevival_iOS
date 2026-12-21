// The dancer's floor shadow, rebuilt from the original Dance/Home scenes' "ShadowReceiver" object:
//   ShadowReceiver (Dress.Map.ShadowReceiver, layer 11): a 3 x 3 m plane that follows the actor's
//     root on the floor; its MapSetting gives the shadow colour (rgb) and intensity (alpha).
//   MobileFastShadow (taecg): an orthographic camera (size 2, 1024², euler 120/45/-3, set back
//     along its forward by Direction.z as the compiled LateUpdate does) draws the casters (the
//     character layers) white on black through Hidden/Taecg/ReplacementShadow; its Projector laid
//     that texture, times shadow_falloff, onto the receiver plane only (LayerIgnoreReceiver).
//     Here the plane does the projector's work itself (Rebuild/ShadowReceiverPlane, with the
//     camera's world-to-texture matrix), multiplying the floor towards the shadow colour.
// Not tied to the graphics setting (the original's shadowEnabled drives the realtime shadows).
using UnityEngine;

namespace Rebuild.Dance
{
    public class DropShadow : MonoBehaviour
    {
        public const int ReceiverLayer = 11;
        static readonly Vector3 Direction = new Vector3(120f, 45f, -3f);
        const float ProjectionSize = 2f;

        Transform target, follow;
        Transform rig;
        Camera cam;
        RenderTexture rt;
        Material mat;

        /// A drop shadow under `root` (the actor's root, at its feet). Colour and intensity from the map.
        public static DropShadow Create(Transform parent, Transform root, Color mapShadowColor, int casterMask)
        {
            var sil = Resources.Load<Shader>("Shaders/ShadowSilhouette");
            if (!sil || !root || !Resources.Load<Shader>("Shaders/ShadowReceiverPlane")) { Debug.LogWarning("[DropShadow] shaders missing"); return null; }

            // the scene's plane: Unity's 10 x 10 m Plane scaled 0.3 (built here: CreatePrimitive wants
            // a MeshCollider, stripped from the build)
            var plane = new GameObject("ShadowReceiver", typeof(MeshFilter), typeof(MeshRenderer));
            plane.layer = ReceiverLayer;
            plane.transform.SetParent(parent, false);
            var mesh = new Mesh { name = "ShadowReceiverQuad" };
            mesh.vertices = new[] { new Vector3(-1.5f, 0, -1.5f), new Vector3(-1.5f, 0, 1.5f), new Vector3(1.5f, 0, 1.5f), new Vector3(1.5f, 0, -1.5f) };
            mesh.triangles = new[] { 0, 1, 2, 0, 2, 3 };
            mesh.RecalculateNormals(); mesh.RecalculateBounds();
            plane.GetComponent<MeshFilter>().sharedMesh = mesh;
            var pr = plane.GetComponent<MeshRenderer>();
            pr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            pr.receiveShadows = false;
            // the scene's TransparentShadowReceiver2 shows only realtime shadows that no light casts on
            // layer 11: an invisible stand-in (a missing material would draw magenta)
            var recvShader = Resources.Load<Shader>("Shaders/ShadowReceiverPlane");
            if (!recvShader) { Destroy(plane); Debug.LogWarning("[DropShadow] receiver shader missing"); return null; }
            pr.sharedMaterial = new Material(recvShader);
            pr.sortingOrder = 0;

            var d = plane.AddComponent<DropShadow>();
            d.target = root;
            // ActorController.RootTransform travels with the dance: the hips stand in for it on x/z
            var a = root.GetComponent<Animator>();
            d.follow = a && a.isHuman ? a.GetBoneTransform(HumanBodyBones.Hips) : null;
            if (!d.follow) d.follow = FindDeep(root, "Hip");
            if (!d.follow) d.follow = root;
            var rigGo = new GameObject("MobileFastShadow");
            rigGo.transform.SetParent(parent, false);
            d.rig = rigGo.transform;

            d.rt = new RenderTexture(1024, 1024, 16) { name = "MobileFastShadowRT", wrapMode = TextureWrapMode.Clamp };
            d.cam = rigGo.AddComponent<Camera>();
            d.cam.orthographic = true;
            d.cam.orthographicSize = ProjectionSize;
            d.cam.nearClipPlane = 0.3f; d.cam.farClipPlane = 1000f;
            d.cam.clearFlags = CameraClearFlags.SolidColor;
            d.cam.backgroundColor = new Color(0, 0, 0, 0);
            d.cam.cullingMask = casterMask;
            d.cam.depth = -100;
            d.cam.allowHDR = false; d.cam.allowMSAA = false;
            d.cam.targetTexture = d.rt;
            d.cam.SetReplacementShader(sil, "RenderType");

            var falloff = Resources.Load<Texture2D>("Shaders/ShadowFalloff");
            if (falloff) falloff.wrapMode = TextureWrapMode.Clamp;
            // ShadowReceiver.UpdateShadowColor: Color = the map's shadowColor, Intensity = its alpha
            d.mat = pr.sharedMaterial;
            d.mat.SetTexture("_ShadowTex", d.rt);
            if (falloff) d.mat.SetTexture("_FalloffTex", falloff);
            d.mat.SetColor("_Color", mapShadowColor);
            d.mat.SetFloat("_Intensity", mapShadowColor.a);
            d.LateUpdate();
            return d;
        }

        void LateUpdate()
        {
            if (!target) return;
            // ShadowReceiver.Update: on the actor's root, just above the floor
            var p = follow ? follow.position : target.position;
            transform.position = new Vector3(p.x, target.position.y + 0.001f, p.z);
            // MobileFastShadow.LateUpdate: rotation from Direction, position = target + forward * Direction.z
            rig.rotation = Quaternion.Euler(Direction);
            rig.position = transform.position + rig.forward * Direction.z;
            // the projector's mapping: world -> the shadow camera's 0..1 texture space
            var m = Matrix4x4.Translate(new Vector3(0.5f, 0.5f, 0.5f)) * Matrix4x4.Scale(new Vector3(0.5f, 0.5f, 0.5f))
                    * cam.projectionMatrix * cam.worldToCameraMatrix;
            mat.SetMatrix("_ShadowMatrix", m);
        }

        static Transform FindDeep(Transform t, string name)
        {
            if (t.name == name) return t;
            foreach (Transform c in t) { var r = FindDeep(c, name); if (r) return r; }
            return null;
        }

        void OnDestroy()
        {
            if (rig) Destroy(rig.gameObject);
            if (rt) { rt.Release(); Destroy(rt); }
            if (mat) Destroy(mat);
        }
    }
}

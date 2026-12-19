// The dance camera as the original builds it (Dance.unity): an animated "Cam_Locator" (one per
// DanceCameraController, driven by the timeline's camera tracks), and a CameraRig that copies the
// active locator's pose each frame. The Main Camera sits under the rig rotated 180° about Y.
// The lens is fixed (Main Camera in Dance.unity: FOV 48.57283, clip 0.01-10000): the original's
// DanceSequence.LateUpdate copies only position and rotation, never the locator's scale.
using UnityEngine;

namespace Rebuild.Dance
{
    public class DanceCameraRig : MonoBehaviour
    {
        public Transform locator;      // the active Cam_Locator
        public Camera[] cameras;       // cameras on the rig (main, and optionally a map camera)
        public bool followLocator = true;
        /// When set, gives the camera pose instead of the bare locator (DanceCameraDirector).
        public System.Func<(Vector3 pos, Quaternion rot)> pose;

        public static DanceCameraRig Create(Transform parent)
        {
            var rig = new GameObject("CameraRig").AddComponent<DanceCameraRig>();
            rig.transform.SetParent(parent, false);
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.SetParent(rig.transform, false);
            camGo.transform.localRotation = Quaternion.Euler(0, 180, 0);
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cam.fieldOfView = 48.57283f;
            cam.nearClipPlane = 0.01f;
            cam.farClipPlane = 10000f;
            // no AudioListener here: Sound owns the only one (it lives across scenes)
            rig.cameras = new[] { cam };
            return rig;
        }

        // An animator target with the "Cam_Locator" child the camera clips animate.
        public static Animator CreateLocatorController(string name, Transform parent, out Transform locator)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var anim = go.AddComponent<Animator>();
            locator = new GameObject("Cam_Locator").transform;
            locator.SetParent(go.transform, false);
            return anim;
        }

        void LateUpdate()
        {
            if (!followLocator || locator == null) return;
            if (pose != null) { var p = pose(); transform.SetPositionAndRotation(p.pos, p.rot); }
            else transform.SetPositionAndRotation(locator.position, locator.rotation);
        }
    }
}

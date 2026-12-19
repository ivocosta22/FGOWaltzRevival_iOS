// Stand-ins for the Vuforia types the game scripts mention. AR is not rebuilt; the original stub
// DLLs (removed from the project) crash Unity's IL2CPP linker on their P/Invoke stubs.
using UnityEngine;

public class DefaultTrackableEventHandler : MonoBehaviour
{
    protected virtual void OnTrackingFound() { }
    protected virtual void OnTrackingLost() { }
}

namespace Vuforia
{
    public static class VuforiaUnity
    {
        public enum InitError { INIT_SUCCESS = 100 }
    }

    public class VuforiaBehaviour : MonoBehaviour { }
    public class PlaneFinderBehaviour : MonoBehaviour { }
    public class PositionalDeviceTracker { }
    public class StateManager { }

    public class TrackableBehaviour : MonoBehaviour
    {
        public enum Status { NO_POSE, LIMITED, DETECTED, TRACKED, EXTENDED_TRACKED }
        public enum StatusInfo { NORMAL, UNKNOWN, INITIALIZING, EXCESSIVE_MOTION, INSUFFICIENT_FEATURES, RELOCALIZING }
    }
}

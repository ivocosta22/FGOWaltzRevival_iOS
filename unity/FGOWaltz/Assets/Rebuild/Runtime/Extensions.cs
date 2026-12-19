// Extension points for optional modules that live outside this repository. A module is a folder
// dropped into Assets/Modules/ (ignored by git); it registers itself from a
// [RuntimeInitializeOnLoadMethod] and needs no edits to the core code.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rebuild
{
    public static class Extensions
    {
        /// A dance is set up: its camera rig and the lead dancer exist. DancePrototype.SongPlaying tells
        /// whether the song is running (not the start scene, the pause menu or the results).
        public static event Action<Dance.DancePrototype, Dance.DanceCameraRig, Transform> DanceReady;

        /// Extra rows for Settings > Game Options, called with the settings screen's root after the
        /// built-in panels are set up.
        public static readonly List<Action<Transform>> SettingsRows = new List<Action<Transform>>();

        internal static void RaiseDanceReady(Dance.DancePrototype dance, Dance.DanceCameraRig rig, Transform dancer)
        {
            if (DanceReady == null) return;
            foreach (Action<Dance.DancePrototype, Dance.DanceCameraRig, Transform> h in DanceReady.GetInvocationList())
            {
                try { h(dance, rig, dancer); }
                catch (Exception e) { Debug.LogException(e); }
            }
        }

        internal static void AddSettingsRows(Transform screen)
        {
            foreach (var row in SettingsRows)
            {
                try { row(screen); }
                catch (Exception e) { Debug.LogException(e); }
            }
        }
    }
}

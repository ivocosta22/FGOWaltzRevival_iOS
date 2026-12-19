// Note chart of one song and difficulty: Assets/GameData/Dress/Dance/<NNN>/<NNN>_score_<difficulty>.json.
// Same format and parsing trick as the original (Dress.Scenes.Dance.Model.Score.LoadFromJson):
// the top-level JSON array is wrapped as { "list" : [...] } so JsonUtility can read it.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rebuild.Dance
{
    // Dress.Scenes.Dance.Model.Note.Type. SCENE_RETURN rows are not notes: the original only reads
    // them in Score.GetNextReturnFrame (when to come back from special scenes).
    public enum NoteType { Tap = 1, Slide = 2, Hold = 3, SceneReturn = 99 }

    [Serializable]
    public class ChartNoteData
    {
        public int t;          // note type
        public List<float> p;  // screen position (x, y, z) on the 1080-wide canvas, centred; empty for SCENE_RETURN
        public int rcm;
        public int[] vfs;
        public int[] jfs;
        public int endf;
    }

    [Serializable]
    public class ChartRow
    {
        public int frm;        // frame at 60 fps on the song clock
        public List<ChartNoteData> n;
    }

    [Serializable]
    class ChartRowList { public List<ChartRow> list; }

    public struct ChartNote
    {
        public int frame;
        public NoteType type;
        public Vector2 position;
        public bool skill; // a Master Skill note (DancePhasePlayDressSkill's own chart)
    }

    public static class DanceChart
    {
        public const float FramesPerSecond = 60f;

        // Playable notes only; scene-return markers go to `returns` if given.
        public static List<ChartNote> Parse(string json, List<int> returns = null)
        {
            var rows = JsonUtility.FromJson<ChartRowList>("{ \"list\" : " + json + " }").list;
            var notes = new List<ChartNote>();
            foreach (var row in rows)
                foreach (var n in row.n)
                    if (n.t == (int)NoteType.SceneReturn) returns?.Add(row.frm);
                    else notes.Add(new ChartNote
                    {
                        frame = row.frm,
                        type = (NoteType)n.t,
                        position = n.p != null && n.p.Count >= 2 ? new Vector2(n.p[0], n.p[1]) : Vector2.zero,
                    });
            notes.Sort((a, b) => a.frame.CompareTo(b.frame));
            return notes;
        }
    }
}

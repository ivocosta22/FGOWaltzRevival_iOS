// Headless check of NotePlayer's judgement: plays song 004's chart frame by frame, tapping every
// note at a fixed offset from its frame, and logs the judge counts per offset.
// -executeMethod Rebuild.JudgeSelfTest.Run   (batch mode, -quit)
using System.Linq;
using Dress.Scenes.Dance;
using Rebuild.Dance;
using UnityEditor;
using UnityEngine;

namespace Rebuild
{
    public static class JudgeSelfTest
    {
        public static void Run()
        {
            var song = AssetDatabase.LoadAssetAtPath<DanceSetting>("Assets/GameData/MonoBehaviour/DanceSetting.asset");
            var global = AssetDatabase.LoadAssetAtPath<DanceGlobalSetting>("Assets/GameData/Dress/Dance/Common/DanceGlobalSetting.asset");
            var chart = DanceChart.Parse(AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/GameData/Dress/Dance/004/004_score_1.json").text);
            int end = chart.Max(n => n.frame) + 120;
            foreach (int? offset in new int?[] { null, -12, -10, -9, 0, 5, 6, 11, 12, 17, 18 })
            {
                var go = new GameObject("JudgeTest");
                var p = go.AddComponent<NotePlayer>();
                p.Setup(chart, song, global, Difficulty.NORMAL);
                p.autoTapOffset = offset;
                for (int f = 0; f <= end; f++) p.Tick(f);
                Debug.Log($"[JudgeSelfTest] offset {(offset.HasValue ? offset.Value.ToString("+0;-0;0") : "none"),5}: " +
                          $"P {p.counts[0]} G {p.counts[1]} g {p.counts[2]} M {p.counts[3]}  score {p.score} maxCombo {p.maxCombo}  ({chart.Count} notes)");
                Object.DestroyImmediate(go);
            }
        }
    }
}

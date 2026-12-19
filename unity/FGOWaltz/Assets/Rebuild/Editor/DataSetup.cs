// -executeMethod Rebuild.DataSetup.Run [-saveXml <android playerprefs.xml>]
// Creates Assets/Rebuild/Resources/MasterDataSet.asset and self-tests the data layer.
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Dress.Core.Data;
using Rebuild.Data;
using UnityEditor;
using UnityEngine;

namespace Rebuild
{
    public static class DataSetup
    {
        static readonly string[] Releases = { "ReleaseMasterData-1", "ReleaseMasterData0", "ReleaseMasterData1", "ReleaseMasterData2" };

        public static void Run()
        {
            Directory.CreateDirectory("Assets/Rebuild/Resources");
            const string path = "Assets/Rebuild/Resources/MasterDataSet.asset";
            var set = AssetDatabase.LoadAssetAtPath<MasterDataSet>(path);
            if (set == null) { set = ScriptableObject.CreateInstance<MasterDataSet>(); AssetDatabase.CreateAsset(set, path); }
            set.releases = Releases.Select(n => AssetDatabase.LoadAssetAtPath<ReleaseMasterData>($"Assets/GameData/Dress/Core/{n}.asset")).ToArray();
            EditorUtility.SetDirty(set);
            AssetDatabase.SaveAssets();

            Debug.Log($"[DataSetup] {GameData.Quests.Count} quests; tutorial {GameData.TutorialQuestId} prologue {GameData.PrologueQuestId} epilogue {GameData.EpilogueQuestId}");
            foreach (SetListId s in System.Enum.GetValues(typeof(SetListId)))
            {
                var ids = GameData.QuestsOf(s);
                Debug.Log($"[DataSetup] setlist {s}: " + string.Join(", ", ids.Select(id => { var q = GameData.Quest(id); return $"{id} {StripTags(q.songTitle)} [{q.songId} {q.difficulty} {q.mapId} {string.Join("/", q.actorIds)}]"; })));
            }

            // round trip and Android save decoding
            var enc = SaveStore.Encrypt("{\"BgmVolume\":7}");
            Debug.Log($"[DataSetup] round trip: {SaveStore.Decrypt(enc)}");
            var xmlPath = Arg("-saveXml");
            if (xmlPath != null)
                foreach (Match m in Regex.Matches(File.ReadAllText(xmlPath), "<string name=\"(drs_[^\"]+)\">([^<]*)</string>"))
                {
                    var json = SaveStore.Decrypt(m.Groups[2].Value);
                    Debug.Log($"[DataSetup] {m.Groups[1].Value}: {json.Substring(0, Mathf.Min(300, json.Length))}");
                    if (m.Groups[1].Value == "drs_QuestSaveData")
                    {
                        var qs = JsonUtility.FromJson<QuestSaveData>(json);
                        Debug.Log($"[DataSetup] quest 2 status {qs.QuestDatas[2].Status} assessment {qs.QuestDatas[2].Assessment}; re-encoded equal: {JsonUtility.ToJson(qs) == json}");
                    }
                }

            var q16 = GameData.Quest(16);
            var o = QuestRules.Evaluate(q16, new PlayStats { tension = 40000, perfects = 130, maxCombo = 20 }, null);
            Debug.Log($"[DataSetup] quest 16 sample (Lv5, 130 perfects, combo 20): rank {(AssessmentId)o.rank} cleared {o.Cleared} DP {o.TotalDP} ({string.Join(", ", o.dp.Select(d => d.what + " " + d.dp))})");
        }

        static string StripTags(string s) => Regex.Replace(s, "<[^>]+>", "");

        static string Arg(string name)
        {
            var a = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < a.Length - 1; i++) if (a[i] == name) return a[i + 1];
            return null;
        }
    }
}

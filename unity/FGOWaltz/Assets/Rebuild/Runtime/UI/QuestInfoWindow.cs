// The quest info window ("Confirm Mission": Scenes/DanceProgram/Modal/QuestInfoWindow.prefab), opened
// by a quest banner's Info button. QuestInfoWindow.MissionTableInitialize, as recovered, calls
// missionTable[i].Initialize(missions[i], missionAchievement[i], i) for each mission.
// MissionPanel.Initialize itself is only partly readable in the ISIL; rebuilt here: the gauge sprites by
// mission type (MissionPanel.ChangeSprite: tension/perfect/combo Bg/Gauge1/Gauge2), the next tier not
// yet met (its sentence and DP reward), the best value against it, and the GET stamp and gold
// background (bgSprite2) once every tier is met, the value in textColor2 once it is past the border.
// The original hides Info while TutorialManager.IsRestrictQuestInfo (tutorialStep < Step3_2, 19).
using System;
using System.Collections;
using Dress.Core.Data;
using Dress.Scenes.DanceProgram;
using Dress.Scenes.Tutorial;
using Rebuild.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rebuild.UI
{
    public static class QuestInfoWindow
    {
        public static bool Allowed => SaveStore.User.tutorialStep >= TutorialConstants.Step3_2;

        public static IEnumerator Show(int questId)
        {
            var prefab = ContentCatalog.I.questInfoPrefab;
            var q = GameData.Quest(questId);
            if (prefab == null || q == null) { Debug.LogWarning("[QuestInfo] prefab or quest missing"); yield break; }
            var canvas = UIUtil.MakeCanvas("QuestInfo", 95); // above the tutorial mask (90): Android shows the window whole
            var go = UnityEngine.Object.Instantiate(prefab, canvas.transform, false);
            foreach (var gr in go.GetComponentsInChildren<GraphicRaycaster>(true)) UnityEngine.Object.Destroy(gr);
            foreach (var cs in go.GetComponentsInChildren<CanvasScaler>(true)) UnityEngine.Object.Destroy(cs);
            foreach (var nc in go.GetComponentsInChildren<Canvas>(true)) UnityEngine.Object.Destroy(nc);
            var rt = (RectTransform)go.transform;
            rt.localScale = Vector3.one;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            foreach (var a in go.GetComponentsInChildren<Animator>(true)) a.enabled = false;
            foreach (var cg in go.GetComponentsInChildren<CanvasGroup>(true)) cg.alpha = 1;
            foreach (var tmp in go.GetComponentsInChildren<TMP_Text>(true))
                if (tmp.GetComponentInParent<Button>(true)) FontFallback.Use(tmp);
            UIUtil.EnsureEventSystem();

            // a dim backdrop that also closes the window (EnabledCloseOnBackdropTapped)
            bool closed = false;
            var dim = new GameObject("Backdrop", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            dim.transform.SetParent(canvas.transform, false);
            dim.transform.SetAsFirstSibling();
            var drt = (RectTransform)dim.transform;
            drt.anchorMin = Vector2.zero; drt.anchorMax = Vector2.one; drt.offsetMin = drt.offsetMax = Vector2.zero;
            dim.GetComponent<Image>().color = new Color(0, 0, 0, 0.6f);
            dim.GetComponent<Button>().onClick.AddListener(() => closed = true);

            var window = go.GetComponent<Dress.Scenes.DanceProgram.QuestInfoWindow>();
            var panels = GameData.Field<MissionPanel[]>(window, "missionTable");
            GameData.Field<Button>(window, "button")?.onClick.AddListener(() => closed = true);
            var missions = GameData.Missions(q);
            var stored = SaveStore.QuestState(questId).MissionAchievement;
            for (int i = 0; panels != null && i < panels.Length; i++)
            {
                bool has = i < missions.Length;
                panels[i].gameObject.SetActive(has);
                if (has) Fill(panels[i], missions[i], QuestRules.StoredValue(stored, i), i, i == 0 && stored != null && stored.Length > 0 ? stored[0] : -1);
            }
            Debug.Log($"[QuestInfo] quest {questId} '{q.songTitle}'");
            if (Environment.GetEnvironmentVariable("MENU_RETURN_CAP") == "1")
            {
                yield return new WaitForSeconds(0.5f);
                yield return new WaitForEndOfFrame();
                var tex = ScreenCapture.CaptureScreenshotAsTexture();
                System.IO.File.WriteAllBytes(System.IO.Path.Combine(Application.persistentDataPath, "menu_questinfo.png"), tex.EncodeToPNG());
                UnityEngine.Object.Destroy(tex);
            }
            Close = () => closed = true;
            while (!closed) yield return null;
            Close = null;
            UnityEngine.Object.Destroy(canvas.gameObject);
        }

        /// Closes the open window (MENU_SCRIPT "back"); null when none is open.
        public static Action Close;

        /// tension: the raw tension for a Unison mission (-1 unknown). MissionPanel.Initialize fills that
        /// gauge by tension (PointModel; a level is 10000), so at Lv.1 with no tension it shows "1/3" empty.
        public static void Fill(MissionPanel p, QuestMissionData m, int value, int no, int tension = -1, bool updateProc = false)
        {
            T F<T>(string name) => GameData.Field<T>(p, name);
            string type = m.Type == MissionType.Tension ? "tension" : m.Type == MissionType.Perfect ? "perfect" : "combo";
            void SetSprite(string img, string sprite) { var i = F<Image>(img); var s = F<Sprite>(sprite); if (i && s) i.sprite = s; }
            SetSprite("achievementGaugeBack", type + "Bg");
            SetSprite("achievementGauge1", type + "Gauge1");
            SetSprite("achievementGauge2", type + "Gauge2");

            // a tier with Border 0 is unused (the Promenade quests have one tier, the Exhibition two)
            var tiers = Array.FindAll(m.Missions, x => x.Border > 0);
            if (tiers.Length == 0) { p.gameObject.SetActive(false); return; }
            int t = 0;
            while (t < tiers.Length - 1 && value >= tiers[t].Border) t++;
            bool all = value >= tiers[tiers.Length - 1].Border;
            var tier = tiers[t];
            var text = F<TextMeshProUGUI>("missionText");
            if (text) text.text = ResultScreen.MissionSentence(m.Type, tier.Border);
            var reward = F<TextMeshProUGUI>("rewardText");
            if (reward) reward.text = tier.Reward.ToString();
            float f1 = Mathf.Clamp01(value / (float)tiers[0].Border);
            float f2 = tiers.Length > 1 && value >= tiers[0].Border ? Mathf.Clamp01(value / (float)tiers[1].Border) : 0;
            if (m.Type == MissionType.Tension && tension >= 0)
            {
                float T(int level) => Mathf.Max(1, level - 1) * 10000f;
                f1 = Mathf.Clamp01(tension / T(tiers[0].Border));
                f2 = tiers.Length > 1 && value >= tiers[0].Border ? Mathf.Clamp01(tension / T(tiers[1].Border)) : 0;
            }
            // the gauges are 9-sliced bars (rounded left cap) stretched over the back: as Filled images
            // the sprite's transparent edge left a gap at the start; their width follows the fill instead
            void Gauge(Image g, float f)
            {
                if (!g) return;
                var grt = g.rectTransform;
                grt.anchorMin = Vector2.zero;
                grt.anchorMax = new Vector2(f, 1);
                grt.offsetMin = grt.offsetMax = Vector2.zero;
                g.enabled = f > 0.001f;
            }
            Gauge(F<Image>("achievementGauge1"), f1);
            Gauge(F<Image>("achievementGauge2"), f2);
            // achievementText is the "AchievementRatio" object; the "Best" label stays as it is
            // MissionPanel.Initialize: string.Format("<color=#{2}>{0}</color>/{1}", value, border,
            // ColorUtility.ToHtmlStringRGB(textColor)): textColor2 (#EFB62F) once the value goes past the
            // last border (153/90), textColor1 (white) otherwise (90/90 stays white)
            var ratio = F<TextMeshProUGUI>("achievementText");
            bool over = value > tiers[tiers.Length - 1].Border;
            var tc = F<Color>(over ? "textColor2" : "textColor1");
            if (!over) tc = Color.white;
            else if (tc.a <= 0) tc = new Color(0.937255f, 0.713726f, 0.184314f);
            if (ratio) { ratio.richText = true; ratio.text = $"<color=#{ColorUtility.ToHtmlStringRGB(tc)}>{value}</color>/{tier.Border}"; }
            F<GameObject>("noObject")?.SetActive(true); // "No.N" stays beside the GET stamp (Initialize: SetActive(true))
            // the GET stamp only where Initialize runs with updateProc (the RESULT's gauges); the info
            // window keeps "No.N" and the DP icon for a cleared mission (Android)
            F<GameObject>("getObject")?.SetActive(updateProc && all);
            F<GameObject>("newRecordObject")?.SetActive(false);
            var no2 = F<TextMeshProUGUI>("missionNo");
            if (no2) no2.text = (no + 1).ToString();
            var bg = F<Image>("bgImage");
            var bgs = F<Sprite>(all ? "bgSprite2" : "bgSprite1");
            if (bg && bgs) bg.sprite = bgs;
        }
    }
}

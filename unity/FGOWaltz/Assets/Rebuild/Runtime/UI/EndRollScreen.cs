// The credits after the Epilogue quest (QuestSettingScene.GetDanceSceneParameter sends that quest's
// dance to SceneHandle.EndRoll). EndRollSceneController, as recovered:
//   1. Scenes/EndRoll/EndRoll.unity plays its legacy Animation (Ending_01, 38.4 s: a line typed out
//      letter by letter, "Ah... ... can't they?").
//   2. EndRollLayer.prefab (EndRollLayerController) overlays the credits: song 21 after bgmStartWait
//      (3 s); after scrollStartWait (4 s) the text (Drama/end_roll.txt through parseText) is set and
//      scrolls from below the screen by its height + the screen height, y = start + scroll *
//      length / (songLength + scrollEndWait (-3)); when scroll reaches songLength it finishes.
//      A tap on the background skips, but only once UserSaveData.endroll is set (seen before).
//   parseText: "#if open N" keeps the block if quest N isn't Closed, "#if clear N" if it's Cleared.
// Assumed: songLength = the clip minus cutTime (2 s); endroll is set when the credits finish.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Dress.Core.Data;
using Rebuild.Data;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Rebuild.UI
{
    public static class EndRollScreen
    {
        public static IEnumerator Play()
        {
            var cat = ContentCatalog.I;
            var user = SaveStore.User;
            float fast = float.TryParse(Environment.GetEnvironmentVariable("ENDROLL_FAST"), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var f) && f > 0 ? f : 1;
            Debug.Log($"[EndRoll] start (seen before: {user.endroll})");
            Rebuild.Audio.Sound.StopBgm(1f); // the credits play a dance song of their own

            // 1. the closing line
            yield return SceneManager.LoadSceneAsync(cat.endRollScene, LoadSceneMode.Additive);
            var scene = SceneManager.GetSceneByName(cat.endRollScene);
            Animation anim = null;
            foreach (var root in scene.GetRootGameObjects())
                if (!anim) anim = root.GetComponentInChildren<Animation>(true);
            // ending_02 (1357x2034) was trimmed in the export and came out 1.5x too wide in its 2048x2048 slot
            if (anim) ResultScreen.FitTrimmed(anim.transform.Find("roman_00")?.GetComponent<Image>());
            ScreenFader.FromBlack(0.5f); // out of the closing story's fade: nothing else lifts it, and the credits played unseen
            if (anim && anim.clip)
            {
                anim.Play(anim.clip.name);
                foreach (AnimationState st in anim) st.speed = fast;
                yield return UIUtil.Capture("endroll_line_start");
                float len = anim.clip.length / fast;
                yield return new WaitForSecondsRealtime(len * 0.6f);
                yield return UIUtil.Capture("endroll_line");
                while (anim.isPlaying) yield return null;
            }
            else Debug.LogWarning("[EndRoll] no Animation in the EndRoll scene");

            // 2. the credits
            var canvas = UIUtil.Mount(cat.endRollLayerPrefab, "EndRoll", 95, out var go);
            var layer = go.GetComponent<EndRollLayerController>();
            T F<T>(string n) => GameData.Field<T>(layer, n);
            float bgmStartWait = F<float>("bgmStartWait"), scrollStartWait = F<float>("scrollStartWait");
            float scrollEndWait = F<float>("scrollEndWait"), cutTime = F<float>("cutTime");
            int songId = (int)F<Dress.Core.Sound.SongConstants>("songId");
            var text = F<TextMeshProUGUI>("text");
            if (text) text.text = "";

            bool skip = false;
            if (user.endroll) F<Button>("bgButton")?.onClick.AddListener(() => skip = true);

            var clip = cat.GetSong(songId)?.clip;
            var src = new GameObject("EndRollSong").AddComponent<AudioSource>();
            src.clip = clip; src.volume = SaveStore.BgmVolume; src.pitch = fast;
            float songLength = clip ? clip.length - cutTime : 180f;

            float t = 0;
            bool started = false, scrolling = false, done = false;
            float scroll = 0, length = 0, start = 0;
            int shots = 0;
            while (!done && !skip)
            {
                float dt = Time.deltaTime * fast;
                t += dt;
                if (!started && t >= bgmStartWait) { started = true; if (clip) src.Play(); }
                if (!scrolling && t >= scrollStartWait && text)
                {
                    scrolling = true;
                    text.text = Parse(cat.endRollText ? cat.endRollText.text : "");
                    var rt = text.rectTransform;
                    rt.pivot = new Vector2(0.5f, 1); // top edge at the screen's bottom
                    rt.anchoredPosition = Vector2.zero;
                    float h = text.preferredHeight;
                    rt.sizeDelta = new Vector2(rt.sizeDelta.x, h);
                    length = h + ((RectTransform)go.transform).rect.height;
                    start = rt.anchoredPosition.y;
                    Debug.Log($"[EndRoll] song {songId} ({songLength:F1}s), text {h:F0} units, scroll {length:F0}");
                }
                if (scrolling)
                {
                    scroll += dt;
                    var rt = text.rectTransform;
                    rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, start + scroll * length / (songLength + scrollEndWait));
                    if (shots < 3 && scroll > (shots + 1) * songLength / 4f)
                    {
                        shots++;
                        yield return UIUtil.Capture($"endroll_{shots}");
                    }
                    if (scroll >= songLength) done = true;
                }
                yield return null;
            }

            UnityEngine.Object.Destroy(src.gameObject);
            UnityEngine.Object.Destroy(canvas.gameObject);
            yield return SceneManager.UnloadSceneAsync(scene);
            if (Environment.GetEnvironmentVariable("ENDROLL") == null) { user.endroll = true; SaveStore.SaveAll(); } // a test run doesn't count as seen
            Debug.Log($"[EndRoll] {(skip ? "skipped" : "finished")}");
        }

        /// EndRollLayerController.parseText.
        public static string Parse(string text)
        {
            var sb = new StringBuilder();
            var keep = new Stack<bool>();
            bool on = true;
            foreach (var raw in text.Replace("\r\n", "\n").Split('\n'))
            {
                if (raw.StartsWith("#if"))
                {
                    var p = raw.Split(' ');
                    bool cond = true;
                    if (p.Length >= 3 && int.TryParse(p[2], out var q) && SaveStore.Quest.QuestDatas.Length > q)
                    {
                        var st = SaveStore.QuestState(q).Status;
                        cond = p[1] == "open" ? st != QuestStatus.Closed : p[1] == "clear" ? st == QuestStatus.Cleared : true;
                    }
                    keep.Push(on);
                    on = on && cond;
                    continue;
                }
                if (raw.StartsWith("#endif")) { on = keep.Count > 0 ? keep.Pop() : true; continue; }
                if (on) sb.Append(raw).Append('\n');
            }
            return sb.ToString();
        }
    }
}

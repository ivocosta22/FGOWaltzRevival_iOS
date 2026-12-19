// A completion-rate reward on the original AchievementRewardWindow.prefab (Scenes/DanceProgram/Modal):
// AchievementRewardWindow.Create(data) sets mainText = "{0}％" of the goal and descriptionText = the
// reward's Description; a tap anywhere (backButton, the full-screen Background) closes it.
// Its Animator fades Back_black out and plays the flash; with the Animator off, Back_black and the
// flash frames are hidden instead.
using System;
using System.Collections;
using Dress.Core.Data;
using Rebuild.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rebuild.UI
{
    public static class AchievementRewardView
    {
        /// Closes the open window (MENU_SCRIPT "ok").
        public static Action Close;

        public static IEnumerator Show(AchievementData data)
        {
            var canvas = UIUtil.MakeCanvas("AchievementReward", 90);
            var go = UnityEngine.Object.Instantiate(ContentCatalog.I.achievementRewardPrefab, canvas.transform, false);
            foreach (var gr in go.GetComponentsInChildren<GraphicRaycaster>(true)) UnityEngine.Object.Destroy(gr);
            foreach (var cs in go.GetComponentsInChildren<CanvasScaler>(true)) UnityEngine.Object.Destroy(cs);
            foreach (var nc in go.GetComponentsInChildren<Canvas>(true)) UnityEngine.Object.Destroy(nc);
            var rt = (RectTransform)go.transform;
            rt.localScale = Vector3.one;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            foreach (var a in go.GetComponentsInChildren<Animator>(true)) a.enabled = false;
            foreach (var cg in go.GetComponentsInChildren<CanvasGroup>(true)) cg.alpha = 1;
            // frames the Animator would fade or move: the black cover, the flash, the line sparkles
            // (white squares without it) and the tap hint's offset glow copy
            foreach (var n in new[] { "Back_black", "Flash", "Line_Up/eff_light", "Line_Down/eff_light", "TextArea (1)/touch_eff" })
                UIUtil.SetActive(go.transform, n, false);
            // "Exhibition" uses a font asset whose atlas doesn't match its glyph table
            FontFallback.Use(go.transform.Find("ExhibitionText")?.GetComponent<TMP_Text>());

            var w = go.GetComponent<Dress.Scenes.DanceProgram.AchievementRewardWindow>();
            var main = GameData.Field<TextMeshProUGUI>(w, "mainText");
            if (main) main.text = $"{data.Goal}％";
            var desc = GameData.Field<TextMeshProUGUI>(w, "descriptionText");
            if (desc) desc.text = data.Description;
            bool closed = false;
            Close = () => closed = true;
            GameData.Field<Button>(w, "backButton")?.onClick.AddListener(() => closed = true);
            Debug.Log($"[Achievement] {data.Goal}%: {data.Description.Replace("\r\n", " ")}");
            yield return new WaitForSecondsRealtime(0.3f); // the original waits out its opening animation
            if (Environment.GetEnvironmentVariable("MENU_RETURN_CAP") == "1")
            {
                yield return new WaitForEndOfFrame();
                var tex = ScreenCapture.CaptureScreenshotAsTexture();
                System.IO.File.WriteAllBytes(System.IO.Path.Combine(Application.persistentDataPath, $"menu_achievement{data.Id}.png"), tex.EncodeToPNG());
                UnityEngine.Object.Destroy(tex);
            }
            while (!closed) yield return null;
            Close = null;
            UnityEngine.Object.Destroy(canvas.gameObject);
        }
    }
}

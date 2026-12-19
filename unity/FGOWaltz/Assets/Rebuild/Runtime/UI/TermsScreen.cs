// The first-run agreements over the title (Scenes/Title/Terms.prefab), as on Android: after
// "Touch Screen", the Terms of Use (its own text in Contents) and then the AR Terms of Use (the same
// window, titled "AR Terms of Use", text from Scenes/Title/terms_ar). Agree goes on; Disagree
// closes the window and returns to the title. Agreement is kept (PlayerPrefs "rebuild_terms").
using System.Collections;
using TMPro;
using UnityEngine;

namespace Rebuild.UI
{
    public static class TermsScreen
    {
        const string Key = "rebuild_terms";
        public static bool Agreed => PlayerPrefs.GetInt(Key, 0) == 1;

        /// Runs both windows; result true when both were agreed to.
        public static IEnumerator Run(System.Action<bool> done)
        {
            var cat = Data.ContentCatalog.I;
            if (!cat || !cat.termsPrefab) { done(true); yield break; }
            bool ok = false;
            yield return One(cat.termsPrefab, null, null, r => ok = r);
            if (!ok) { done(false); yield break; }
            yield return One(cat.termsPrefab, "AR Terms of Use", cat.termsArText ? cat.termsArText.text : null, r => ok = r);
            if (!ok) { done(false); yield break; }
            PlayerPrefs.SetInt(Key, 1);
            PlayerPrefs.Save();
            done(true);
        }

        static IEnumerator One(GameObject prefab, string title, string body, System.Action<bool> answer)
        {
            var canvas = UIUtil.Mount(prefab, "Terms", 60, out var go);
            UIUtil.EnsureEventSystem();
            var t = go.transform;
            const string w = "SafeArea/MaxArea/Window";
            if (title != null) UIUtil.SetText(t, $"{w}/Title", title);
            if (body != null)
            {
                var contents = UIUtil.Find(t, $"{w}/ContentArea/ScrollArea/ScrollView/Contents")?.GetComponent<TMP_Text>();
                if (contents) contents.text = body;
            }
            foreach (var b in new[] { "CancelButton", "ConsentButton" })
                FontFallback.Use(UIUtil.Find(t, $"{w}/ButtonArea /{b}/Text (TMP)")?.GetComponent<TMP_Text>());
            int result = 0;
            UIUtil.OnClick(t, $"{w}/ButtonArea /ConsentButton", () => result = 1);
            UIUtil.OnClick(t, $"{w}/ButtonArea /CancelButton", () => result = -1);
            bool auto = System.Environment.GetEnvironmentVariable("PROFILE_AUTO") == "1";
            float waited = 0;
            while (result == 0)
            {
                if (auto && (waited += Time.deltaTime) > 1f) result = 1;
                yield return null;
            }
            Object.Destroy(canvas.gameObject);
            answer(result > 0);
        }
    }
}

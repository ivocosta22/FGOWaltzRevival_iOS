// InformationWindow (Scenes/Home/InformationWindow.prefab): the Settings menu's Terms of Use and
// Licenses. The original puts a WebViewObject over ViewArea (InformationWindow.LoadLocal with the
// APK's terms.html / copyright_notation.html); here a WKWebView (WebPage) shows the same files
// (Resources/Info/*.txt, copied unchanged). Without one (the editor) they are turned into TMP rich
// text in a ScrollRect over ViewArea: they only use <br>, one centred <div>, one <hr> and &lt; / &gt;.
// The menu bar's information button and the Settings menu's News open pages of the revival's site
// (v1.3's libil2cpp.so; the original fate-go.jp ones are gone).
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Rebuild.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rebuild.UI
{
    public static class InformationScreen
    {
        public const string HowToUrl = "https://fgowaltz.web.app/en/webview/howto/", NewsUrl = "https://fgowaltz.web.app/en/webview/";

        static Canvas Window(out RectTransform view, System.Action close)
        {
            var canvas = UIUtil.Mount(ContentCatalog.I.informationWindowPrefab, "Information", 70, out var go);
            UIUtil.FitSafeArea(UIUtil.Find(go.transform, "Background/SafeArea") as RectTransform);
            var w = go.GetComponent<Dress.Scenes.Home.InformationWindow>();
            view = GameData.Field<RectTransform>(w, "viewArea");
            GameData.Field<Button>(w, "closeButton")?.onClick.AddListener(() => close());
            return canvas;
        }

        static IEnumerator ShowWeb(string url, string html, string capture)
        {
            bool closed = false;
            var canvas = Window(out var view, () => closed = true);
            yield return null; // laid out
            WebPage.Open(view, url, html);
            Debug.Log($"[Information] {url ?? capture}");
            if (System.Environment.GetEnvironmentVariable("MENU_RETURN_CAP") == "1")
            {
                yield return new WaitForSecondsRealtime(5);
                WebPage.Snapshot(System.IO.Path.Combine(Application.persistentDataPath, $"web_{capture}.png"));
                yield return UIUtil.Capture(capture);
            }
            while (!closed && canvas) yield return null;
            WebPage.Close();
            if (canvas) Object.Destroy(canvas.gameObject);
        }

        /// An online page.
        public static IEnumerator ShowPage(string url, string capture)
        {
            if (WebPage.Available) { yield return ShowWeb(url, null, capture); yield break; }
            Application.OpenURL(url);
        }

        /// One of the bundled files.
        public static IEnumerator Show(string file, string capture)
        {
            var html = Resources.Load<TextAsset>("Info/" + file);
            if (!html) { Debug.LogWarning($"[Information] Info/{file} missing"); yield break; }
            if (WebPage.Available) { yield return ShowWeb(null, html.text, capture); yield break; }
            bool closed = false;
            var canvas = Window(out var view, () => closed = true);

            // ScrollRect > Viewport (mask) > Content (vertical layout of text blocks)
            var scroll = new GameObject("Scroll", typeof(RectTransform), typeof(ScrollRect)).GetComponent<ScrollRect>();
            Stretch(scroll.transform, view, 0);
            var viewport = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            Stretch(viewport.transform, scroll.transform, 0);
            var content = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            var crt = (RectTransform)content.transform;
            crt.SetParent(viewport.transform, false);
            crt.anchorMin = new Vector2(0, 1); crt.anchorMax = new Vector2(1, 1); crt.pivot = new Vector2(0.5f, 1);
            crt.offsetMin = crt.offsetMax = Vector2.zero;
            var layout = content.GetComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(36, 36, 30, 60);
            layout.childControlHeight = layout.childControlWidth = true;
            layout.childForceExpandHeight = false;
            content.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            scroll.viewport = (RectTransform)viewport.transform;
            scroll.content = crt;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 40;

            // one TMP per few thousand characters (a single mesh is capped at 65k vertices)
            foreach (var block in Blocks(ToRichText(html.text), 3000))
            {
                var t = new GameObject("Text", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
                t.transform.SetParent(crt, false);
                if (FontFallback.Asset) { t.font = FontFallback.Asset; t.fontSharedMaterial = FontFallback.Asset.material; }
                t.fontSize = 26;
                t.color = new Color(0.16f, 0.16f, 0.18f);
                t.textWrappingMode = TextWrappingModes.Normal;
                t.text = block;
            }
            Debug.Log($"[Information] {file}: {html.text.Length} chars");
            yield return UIUtil.Capture(capture);
            if (System.Environment.GetEnvironmentVariable("MENU_RETURN_CAP") == "1")
            {
                yield return null;
                scroll.verticalNormalizedPosition = 0.5f;
                yield return UIUtil.Capture(capture + "_mid");
            }
            while (!closed && canvas) yield return null;
            if (canvas) Object.Destroy(canvas.gameObject);
        }

        static void Stretch(Transform t, Transform parent, float inset)
        {
            var rt = (RectTransform)t;
            rt.SetParent(parent, false);
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(inset, inset); rt.offsetMax = new Vector2(-inset, -inset);
        }

        /// The bundled pages' HTML as TMP rich text.
        public static string ToRichText(string html)
        {
            var body = Regex.Match(html, @"<body[^>]*>(.*)</body>", RegexOptions.Singleline | RegexOptions.IgnoreCase);
            var s = body.Success ? body.Groups[1].Value : html;
            s = Regex.Replace(s, @"\s*\r?\n\s*", " ");                                  // HTML whitespace
            s = Regex.Replace(s, @"<div[^>]*align=""center""[^>]*>(.*?)</div>", "<align=center><b>$1</b></align>\n", RegexOptions.IgnoreCase);
            s = Regex.Replace(s, @"<hr[^>]*>", "\n<align=center>――――――――</align>\n", RegexOptions.IgnoreCase);
            s = Regex.Replace(s, @"<br\s*/?>\s?", "\n", RegexOptions.IgnoreCase);
            s = Regex.Replace(s, @"</?(div|p|span|html|head|body|meta)[^>]*>", "", RegexOptions.IgnoreCase);
            s = s.Replace("&lt;", "<noparse><</noparse>").Replace("&gt;", ">").Replace("&amp;", "&").Replace("&quot;", "\"").Replace("&nbsp;", " ");
            return s.Trim();
        }

        /// Splits at line breaks into pieces of about max characters, keeping tags within a line.
        static IEnumerable<string> Blocks(string text, int max)
        {
            var sb = new StringBuilder();
            foreach (var line in text.Split('\n'))
            {
                if (sb.Length > 0 && sb.Length + line.Length > max) { yield return sb.ToString().TrimEnd('\n'); sb.Clear(); }
                sb.Append(line).Append('\n');
            }
            if (sb.Length > 0) yield return sb.ToString().TrimEnd('\n');
        }
    }
}

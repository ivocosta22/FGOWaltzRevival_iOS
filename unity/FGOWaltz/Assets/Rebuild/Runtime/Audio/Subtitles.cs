// Voice subtitles, as the V1.3 English patch shows them: a white line in a dark band near the
// bottom of the screen while a character's voice plays, the line changing at set times.
// The text and timings are the patch's own table (libil2cpp.so, 0xa91000: count, then
// {voice id, start ms, text offset}), saved as Resources/Subtitles.txt: key<TAB>ms<TAB>text, the key
// being the voice id for Vo001 (Mash) and the voice id + 2000 for Vo002 (Altria).
// Story voices (Vo101) are not listed: their lines are already the scenario text.
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rebuild.Audio
{
    public class Subtitles : MonoBehaviour
    {
        static Subtitles instance;
        static Dictionary<int, List<(int ms, string text)>> table;

        TextMeshProUGUI label;
        RectTransform band;
        AudioSource source;
        AudioClip clip;
        List<(int ms, string text)> lines;
        int shown = -1;
        bool paused;

        /// The band's bottom edge in screen pixels (Home: above its menu); 0 for the usual place.
        public static float Bottom;

        static void Load()
        {
            if (table != null) return;
            table = new Dictionary<int, List<(int, string)>>();
            var ta = Resources.Load<TextAsset>("Subtitles");
            if (!ta) { Debug.LogWarning("[Subtitles] no Resources/Subtitles"); return; }
            foreach (var raw in ta.text.Split('\n'))
            {
                if (raw.Length == 0 || raw[0] == '#') continue;
                var p = raw.TrimEnd('\r').Split('\t');
                if (p.Length < 3 || !int.TryParse(p[0], out var key) || !int.TryParse(p[1], out var ms)) continue;
                if (!table.TryGetValue(key, out var l)) table[key] = l = new List<(int, string)>();
                l.Add((ms, p[2]));
            }
            foreach (var l in table.Values) l.Sort((a, b) => a.Item1.CompareTo(b.Item1));
        }

        /// The subtitle key of a voice: Vo001 → id, Vo002 → id + 2000 (other characters: none).
        public static int Key(string chara, int id) => chara == "001" ? id : chara == "002" ? id + 2000 : -1;

        /// Shows the lines of a voice while <paramref name="src"/> plays <paramref name="voiceClip"/>.
        public static void Show(int key, AudioSource src, AudioClip voiceClip)
        {
            Load();
            if (key < 0 || !table.TryGetValue(key, out var l)) { Hide(); return; }
            var s = I;
            s.lines = l; s.source = src; s.clip = voiceClip; s.shown = -1; s.paused = false;
            s.enabled = true;
            float y = Bottom > 0 ? Bottom / Screen.height : 0.19f;
            s.band.anchorMin = s.band.anchorMax = new Vector2(0.5f, y);
            s.band.pivot = new Vector2(0.5f, Bottom > 0 ? 0 : 0.5f);
            s.Tick();
        }

        /// The voice pauses (its source paused): its line goes until it plays on.
        public static void Pause(AudioSource src, bool on)
        {
            if (!instance || instance.lines == null || instance.source != src) return;
            instance.paused = on;
            instance.shown = -1;
            if (on) instance.band.gameObject.SetActive(false);
        }

        public static void Hide()
        {
            if (!instance) return;
            instance.lines = null;
            instance.band.gameObject.SetActive(false);
        }

        static Subtitles I
        {
            get
            {
                if (instance) return instance;
                var go = new GameObject("Subtitles");
                DontDestroyOnLoad(go);
                var canvas = go.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 900; // over the menus and the dance HUD; no raycaster: taps pass through
                var scaler = go.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1080, 1920);
                scaler.matchWidthOrHeight = 0;
                instance = go.AddComponent<Subtitles>();

                var bandGo = new GameObject("Band", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(ContentSizeFitter));
                instance.band = (RectTransform)bandGo.transform;
                instance.band.SetParent(go.transform, false);
                instance.band.anchorMin = instance.band.anchorMax = new Vector2(0.5f, 0.19f);
                instance.band.pivot = new Vector2(0.5f, 0.5f);
                var img = bandGo.GetComponent<Image>();
                img.color = new Color(0, 0, 0, 0.55f);
                img.raycastTarget = false;
                var layout = bandGo.GetComponent<HorizontalLayoutGroup>();
                layout.padding = new RectOffset(28, 28, 10, 12);
                layout.childControlWidth = layout.childControlHeight = true;
                layout.childForceExpandWidth = layout.childForceExpandHeight = false;
                var fit = bandGo.GetComponent<ContentSizeFitter>();
                fit.horizontalFit = fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

                var textGo = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI), typeof(LayoutElement));
                textGo.transform.SetParent(instance.band, false);
                var t = instance.label = textGo.GetComponent<TextMeshProUGUI>();
                var font = GameFont();
                if (font)
                {
                    t.font = font;
                    // the font's preset tints the face; the patch's subtitles are plain white
                    var m = new Material(font.material);
                    m.SetColor(ShaderUtilities.ID_FaceColor, Color.white);
                    t.fontSharedMaterial = m;
                }
                t.fontSize = 34;
                t.color = Color.white;
                t.alignment = TextAlignmentOptions.Center;
                t.raycastTarget = false;
                t.textWrappingMode = TextWrappingModes.Normal;
                textGo.GetComponent<LayoutElement>().preferredWidth = -1;
                bandGo.SetActive(false);
                return instance;
            }
        }

        // the story screen's text font (TextFont-B), the game's own; the fallback font otherwise
        static TMP_FontAsset GameFont()
        {
            var prefab = Rebuild.Data.StoryCatalog.ScenarioPrefab;
            var t = prefab ? prefab.transform.Find("group/SafeArea/TextArea/BgGray/Text (TMP)") : null;
            var tmp = t ? t.GetComponent<TMP_Text>() : null;
            return tmp && tmp.font ? tmp.font : Rebuild.UI.FontFallback.Asset;
        }

        void Update() => Tick();

        void Tick()
        {
            if (lines == null || paused) return;
            if (!source || !source.isPlaying || source.clip != clip) { Hide(); return; }
            int ms = (int)(source.time * 1000);
            int i = 0;
            while (i + 1 < lines.Count && lines[i + 1].ms <= ms) i++;
            if (i == shown) return;
            shown = i;
            label.text = lines[i].text;
            // long lines wrap at most of the screen width
            var w = label.GetPreferredValues(lines[i].text).x;
            label.GetComponent<LayoutElement>().preferredWidth = Mathf.Min(w, 900);
            band.gameObject.SetActive(true);
        }
    }
}

// The original's PointUI (Dance.unity SafeArea/PointUI, extracted to a prefab by ContentCatalogBuilder),
// driven like PointUI / DanceMissionGaugeComponent in the ISIL:
//   Initialize: three mission gauges; their lap thresholds are
//     tension {1, border(0, 1st), border(0, 2nd)}, perfect {0, border(1, 1st), border(1, 2nd)},
//     combo {0, border(2, 1st), border(2, 2nd)}; border(type, second) = missions[type].Missions[second ? 1 : 0].Border.
//     Each DanceMissionGaugeComponent.Initialize(type) zeroes the three masks and sets the type's sprites
//     (back, gauge1–3); gageInWidth = gageImageWidth − 2 × maskWBuf.
//   LapGauge(x, values): the lap i is the last one with values[i + 1] ≤ x (at most len − 2);
//     amount = (x − lo) / (hi − lo) (no range: 1 if hi < 1 else 0); a full last lap fills mask 3.
//   SetValue(gauge, v): fill = v ≤ 0 ? 0 : v ≥ 1 ? 1 : (gageInWidth × v + maskWBuf) / gageImageWidth;
//     masks before the lap full, the lap's mask = fill, masks after it empty.
//   OnChangedTensionLevel / TotalPerfect / MaxCombo: the gauge's lap; the level text shows the level.
//   OnChangedPerfect: PerfectCount's Count / TargetPoint (the Master Skill charge and its trigger).
//   OnChangedCombo: ComboCount shows the combo, hidden below 2.
// Not rebuilt: the lap-complete particles' exact trigger (played here when a lap fills), Parts alpha
// (the whole HUD fades instead), the TensionRatio text effect.
using Dress.Core.Data;
using Rebuild.Data;
using UnityEngine;
using UnityEngine.UI;

namespace Rebuild.Dance
{
    public class PointUiView
    {
        class Gauge
        {
            public Component c;
            public Image m1, m2, m3;
            public int width, buf;
            public float inWidth;
            public int[] values;
            public ParticleSystem particle;
            public int lastFullLap = -1;

            public void SetValue(int gauge, float v)
            {
                float f = v <= 0 ? 0 : v >= 1 ? 1 : (inWidth * v + buf) / width;
                if (m1) m1.fillAmount = gauge <= 0 ? f : 1;
                if (m2) m2.fillAmount = gauge <= 0 ? 0 : gauge == 1 ? f : 1;
                if (m3) m3.fillAmount = gauge <= 1 ? 0 : f;
            }

            public void Lap(int x)
            {
                int n = values.Length, i = 0;
                while (i + 1 < n && i != n - 2 && values[i + 1] <= x) i++;
                float lo = values[i], hi = values[i + 1];
                float a = x - lo, b = hi - lo;
                float amount = a > 0 && b > 0 ? a / b : (hi < 1 ? 1 : 0);
                bool full = i + 1 > 1 && amount >= 1 && hi > 0;
                SetValue(full ? 2 : i, amount);
                int fullLap = amount >= 1 ? (full ? 2 : i) : i - 1;
                if (fullLap > lastFullLap) { if (lastFullLap >= -1 && fullLap >= 0 && particle) particle.Play(true); lastFullLap = fullLap; }
            }
        }

        public readonly GameObject root;
        readonly Gauge tension, perfect, combo;
        readonly Text tensionText, perfectText, perfectTarget, perfectText2, comboText;
        readonly CanvasGroup perfectBase1, perfectBase2;
        int shownLevel = -1, shownPerfects = -1, shownCombo = -1, shownMaxCombo = -1;
        long shownCharge_ = -1;

        public PointUiView(GameObject prefab, RectTransform parent, QuestMissionData[] missions)
        {
            root = Object.Instantiate(prefab, parent, false);
            root.name = "PointUI";
            var ui = root.GetComponent<Dress.Scenes.Dance.UI.PointUI>();
            int Border(int type, bool second)
            {
                if (missions == null || type >= missions.Length) return 0;
                var m = missions[type].Missions;
                int k = second ? 1 : 0;
                return m != null && k < m.Length ? m[k].Border : 0;
            }
            tension = MakeGauge(GameData.Field<Component>(ui, "tensionGauge"), 0, new[] { 1, Border(0, false), Border(0, true) });
            perfect = MakeGauge(GameData.Field<Component>(ui, "perfectGauge"), 1, new[] { 0, Border(1, false), Border(1, true) });
            combo = MakeGauge(GameData.Field<Component>(ui, "comboGauge"), 2, new[] { 0, Border(2, false), Border(2, true) });
            tension.particle = GameData.Field<ParticleSystem>(ui, "tensionPerticle");
            perfect.particle = GameData.Field<ParticleSystem>(ui, "perfectPerticle");
            combo.particle = GameData.Field<ParticleSystem>(ui, "comboPerticle");
            tensionText = GameData.Field<Text>(ui, "tensionText");
            perfectText = GameData.Field<Text>(ui, "perfectText");
            perfectTarget = GameData.Field<Text>(ui, "perfectTargetText");
            perfectText2 = GameData.Field<Text>(ui, "perfectText2");
            perfectBase1 = GameData.Field<CanvasGroup>(ui, "perfectBase1");
            perfectBase2 = GameData.Field<CanvasGroup>(ui, "perfectBase2");
            comboText = GameData.Field<Text>(ui, "comboText");
            // "Lv.": its sprite was cropped on export (62×54 of 64×64), stretched it sat low and tall
            var lv = root.transform.Find("Tension/BaseLv");
            if (lv) Rebuild.UI.ResultScreen.FitTrimmed(lv.GetComponent<Image>());
            // the tension-ratio text effect is spawned and animated by TextEffectPointUITensionRatio (not rebuilt)
            var ratio = root.transform.Find("ScoreEffect_PointUITensionRatio");
            if (ratio) ratio.gameObject.SetActive(false);
            foreach (var ps in root.GetComponentsInChildren<ParticleSystem>(true)) { ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); var m = ps.main; m.playOnAwake = false; }
            Debug.Log($"[PointUI] gauges T{string.Join("/", tension.values)} P{string.Join("/", perfect.values)} C{string.Join("/", combo.values)}; texts {(tensionText ? 1 : 0)}{(perfectText ? 1 : 0)}{(comboText ? 1 : 0)}");
        }

        static Gauge MakeGauge(Component c, int type, int[] values)
        {
            var g = new Gauge { c = c, values = values };
            if (!c) return g;
            g.m1 = GameData.Field<Image>(c, "mask1"); g.m2 = GameData.Field<Image>(c, "mask2"); g.m3 = GameData.Field<Image>(c, "mask3");
            g.width = GameData.Field<int>(c, "gageImageWidth"); g.buf = GameData.Field<int>(c, "maskWBuf");
            g.inWidth = g.width - 2 * g.buf;
            if (g.width <= 0) { g.width = 1; g.buf = 0; g.inWidth = 1; }
            string[] n = { "tension", "perfect", "combo" };
            void Set(string img, string sprite) { var i = GameData.Field<Image>(c, img); var s = GameData.Field<Sprite>(c, sprite); if (i && s) i.sprite = s; }
            Set("back", n[type] + "Bg");
            Set("gauge1", n[type] + "Gauge1"); Set("gauge2", n[type] + "Gauge2"); Set("gauge3", n[type] + "Gauge3");
            FitTrimmedGauge(c.transform as RectTransform, g);
            foreach (var m in new[] { g.m1, g.m2, g.m3 }) if (m) m.fillAmount = 0;
            return g;
        }

        /// The gauge's frame and fills are stretched over the 192×32 gauge, but their sprites were cropped
        /// to the visible pixels on export: each is placed at its own size where the full image's centre
        /// (the sprite's pivot) is the gauge's centre, so the fills sit inside the frame. The masks stay
        /// stretched (some carry a small placeholder sprite; their fill runs over the full width).
        static void FitTrimmedGauge(RectTransform gauge, Gauge g)
        {
            if (!gauge) return;
            // each image's centre relative to the gauge's centre, parents first
            var placed = new System.Collections.Generic.Dictionary<Transform, Vector2>();
            placed[gauge] = Vector2.zero;
            foreach (var img in gauge.GetComponentsInChildren<Image>(true))
            {
                var rt = img.rectTransform;
                if (rt == gauge || rt.anchorMin != Vector2.zero || rt.anchorMax != Vector2.one || !img.sprite) continue;
                var parent = rt.parent;
                if (!placed.TryGetValue(parent, out var parentCentre)) continue;
                if (img.GetComponent<Mask>())
                {
                    // over the whole gauge, as authored (its parent, the frame, is now smaller)
                    rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
                    rt.sizeDelta = gauge.rect.size;
                    rt.anchoredPosition = -parentCentre;
                    placed[rt] = Vector2.zero;
                    continue;
                }
                var sp = img.sprite;
                Vector2 size = sp.rect.size, centre = size * 0.5f - sp.pivot;
                rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
                rt.sizeDelta = size;
                rt.anchoredPosition = centre - parentCentre;
                placed[rt] = centre;
            }
        }

        /// skillCharge/skillTrigger: the Master Skill's Perfect count and target (trigger 0: no skill).
        public void Update(int level, int totalPerfects, int combo_, int maxCombo, int skillCharge, int skillTrigger)
        {
            if (level != shownLevel) { shownLevel = level; if (tensionText) tensionText.text = level.ToString(); tension.Lap(level); }
            if (totalPerfects != shownPerfects) { shownPerfects = totalPerfects; perfect.Lap(totalPerfects); }
            if (maxCombo != shownMaxCombo) { shownMaxCombo = maxCombo; combo.Lap(maxCombo); }
            if (combo_ != shownCombo)
            {
                shownCombo = combo_;
                if (comboText) { comboText.text = combo_.ToString(); comboText.gameObject.SetActive(combo_ > 1); }
            }
            long key = ((long)skillTrigger * 100000 + skillCharge) * 100000 + totalPerfects;
            if (key != shownCharge_)
            {
                shownCharge_ = key;
                bool hasSkill = skillTrigger > 0;
                if (perfectBase1) perfectBase1.alpha = hasSkill ? 1 : 0;
                if (perfectBase2) perfectBase2.alpha = hasSkill ? 0 : 1;
                if (perfectText) perfectText.text = skillCharge.ToString();
                if (perfectTarget) perfectTarget.text = skillTrigger.ToString();
                if (perfectText2) perfectText2.text = totalPerfects.ToString();
            }
        }
    }
}

// Hit effects on judged notes (DancePhasePlayNormal.TappedNote / NoteEffect, read from the ISIL):
//   - a particle burst from notePrefabs[GetNotePoolKey(judge, noteType, isScreen)], key =
//     (isScreen ? 9 : 0) + NoteType × 3 + judge, played at the note (ParticlePool.Create(pos, rot));
//     NoteType comes from the last active passive skill when the note was created (CreateNote:
//     TENSION → TENSION_UP "B" art, PERFECT → PERFECT_UP "R" art, else NOMAL);
//   - PERFECT and GREAT also show their text effect (textEffectPrefab / textEffectPrefab2,
//     ScoreEffect_Perfect/Great): placed movePlusY above the note, the TweenBase's DOTween scale
//     "from 0" with its custom ease curve (1.0 → 1.32 → 1.2 over 0.3 s), then a CanvasGroup fade to 0
//     after 0.35 s over 0.15 s (OutQuad). GOOD shows only the particles; MISS nothing.
//     TextEffectPool.CreateImpl sets the text's localScale to `zoom` (replacing the prefab's 2) and
//     TextEffect.Activate places it at y + movePlusY + (moveMaxPlusY − movePlusY) × zoom, where
//     zoom = DanceGlobalSetting.GetAssessmentZoomSize(judge, ratio > 90) = zoomAssessment[judge]
//     (0.8 / 0.6 / 0.5 / 0.5) × (zoom90 = 1.5 when the tension ratio is over 90).
//   - the tension ratio ("23%"): TextEffectTensionRatio (Dance.unity TextEffectRootPool/
//     ScoreEffect_TensionRatio, one instance, restarted per hit), from DancePhasePlayNormal.AddTension:
//     Activate(note, PointModel.GetTensionRatio, activeSkills, judge, lastPasvSkill):
//       localPosition = note + (0, plusPosY 130); text set by the pasv skill (plain / B tension /
//       R perfect, the others' alpha 0); TensionText(2) = ratio (number_01 bitmap fonts);
//       zoomRoot (the "OnlyGreaterThan90" flash) active when ratio > 90;
//       textPerTrans.x = (w(T)/2 + w(%)/2) × 0.5, text2PerTrans.x = w(T)/2 + w(%)/2 (preferredWidth);
//       localScale = zoom (above); every DOTweenAnimation restarted (pop from 0, fades).
//     Left of the number, an up arrow per skill active when the note was made (PasvIconActiveChange:
//       red for Perfect, blue for Tension, up to 6, the next ones further left), rising 50 into place in
//       0.05 s and fading in over 0.03 s, 0.06 s apart from the leftmost on.
// Instances are pooled per prefab, as the original's ObjectPools.
using System.Collections.Generic;
using Dress.Scenes.Dance;
using UnityEngine;

namespace Rebuild.Dance
{
    public class NoteEffects : MonoBehaviour
    {
        GameObject[] hitPrefabs;
        GameObject textPerfect, textGreat;
        RectTransform root;
        readonly Dictionary<GameObject, Stack<GameObject>> pools = new Dictionary<GameObject, Stack<GameObject>>();
        readonly List<(GameObject prefab, GameObject go, float until)> busy = new List<(GameObject, GameObject, float)>();
        readonly List<Text> texts = new List<Text>();

        class Text
        {
            public GameObject prefab, go;
            public Transform tween;
            public CanvasGroup group;
            public float t;
            public bool combo; // the Master Skill's count: its own, slower tweens
        }

        // The TweenBase scale ease (DOTweenAnimation.easeCurve of ScoreEffect_Perfect/Great).
        static readonly AnimationCurve PopCurve = new AnimationCurve(
            new Keyframe(0f, 1.0011139f, 2f, 2f),
            new Keyframe(0.19234766f, 1.2025256f, 0.4431117f, 0.4431117f),
            new Keyframe(0.7469152f, 1.31558f, -0.10065651f, -0.10065651f),
            new Keyframe(0.99749756f, 1.2f, -1.7319442f, -1.7319442f));
        const float PopTime = 0.3f, FadeDelay = 0.35f, FadeTime = 0.15f;

        // ScoreEffect_Combo's: the same pop, quicker up, over 0.6 s; the fade after 0.7 s over 0.3 s
        static readonly AnimationCurve ComboPopCurve = new AnimationCurve(
            new Keyframe(0f, 1.0011139f, 2f, 2f),
            new Keyframe(0.10202608f, 1.1985438f, 0.4431117f, 0.4431117f),
            new Keyframe(0.7469152f, 1.31558f, -0.10065651f, -0.10065651f),
            new Keyframe(0.99749756f, 1.2f, -1.7319442f, -1.7319442f));
        const float ComboPopTime = 0.6f, ComboFadeDelay = 0.7f, ComboFadeTime = 0.3f, ComboScale = 1.2f;
        static readonly Color ComboColor = new Color(1f, 0.957f, 0.0235f); // dressSkillStrColor

        // DanceGlobalSetting.asset: zoomAssessment (by NoteJudge) and zoom90
        static readonly float[] ZoomAssessment = { 0.8f, 0.6f, 0.5f, 0.5f };
        const float Zoom90 = 1.5f;
        public static float AssessmentZoom(NoteJudge judge, bool ratioGt90) =>
            ZoomAssessment[Mathf.Clamp((int)judge, 0, 3)] * (ratioGt90 ? Zoom90 : 1f);

        public GameObject ratioPrefab;
        RatioFx ratioFx;

        class RatioFx
        {
            public GameObject go;
            public Text2[] sets;
            public Transform perTrans, per2Trans;
            public GameObject zoomRoot;
            public CanvasGroup[] groups;
            public CanvasGroup rootGroup; // the prefab root's group: faded here, in step with the judgement text
            public float t = -1;          // seconds since the last Play; < 0 when hidden
            class Icon { public Transform root, anim; public CanvasGroup group; public GameObject perfect, tension; public float delay; public bool on; }
            readonly List<Icon> icons = new List<Icon>();
            const int IconCount = 6;                            // stackCount
            const float IconWidth = 64f - 28f;                  // the art's width less cutWidthSize
            const float IconDelay = 0.06f, IconRise = 0.05f, IconFade = 0.03f, IconFromY = -50f; // buffAnim*, resetLocalDefPos
            public readonly List<(Transform t, Vector3 s)> scales = new List<(Transform, Vector3)>();

            public class Text2
            {
                public UnityEngine.UI.Text t, per, t2, per2;
                public float a, aPer, a2, aPer2;
            }

            static UnityEngine.UI.Text T(Transform b, string path)
            {
                var x = b.Find(path);
                return x ? x.GetComponent<UnityEngine.UI.Text>() : null;
            }

            public static RatioFx Create(GameObject prefab, Transform parent)
            {
                var go = Instantiate(prefab, parent, false);
                var b = go.transform.Find("TweenBase");
                if (!b) { Destroy(go); return null; }
                const string Z = "OnlyGreaterThan90/";
                Text2 Set(string sfx) => new Text2
                {
                    t = T(b, sfx == "" ? "Text" : "Text/Text" + sfx),
                    per = T(b, sfx == "" ? "TextPer" : "TextPer/TextPer" + sfx),
                    t2 = T(b, Z + "OnlyGreaterThan90" + (sfx == "" ? "" : "/OnlyGreaterThan90" + sfx)),
                    per2 = T(b, Z + "OnlyGreaterThan90Per" + (sfx == "" ? "" : "/OnlyGreaterThan90Per" + sfx)),
                };
                var fx = new RatioFx
                {
                    go = go,
                    sets = new[] { Set(""), Set("B"), Set("R") },
                    perTrans = b.Find("TextPer"),
                    per2Trans = b.Find(Z + "OnlyGreaterThan90Per"),
                    zoomRoot = b.Find("OnlyGreaterThan90")?.gameObject,
                    groups = System.Array.FindAll(go.GetComponentsInChildren<CanvasGroup>(true), g => g.name != "BuffIconPasvSkill"),
                    rootGroup = go.GetComponent<CanvasGroup>(),
                };
                // DORestart rewinds every tween to its start values; TweenSpec rebuilds them from the
                // current ones, so the rest scales are kept here (the pop curve ends at 1.2 × the end
                // value: replaying from the last end value grew the number with every hit)
                foreach (var ts in go.GetComponentsInChildren<Rebuild.UI.TweenSpec>(true))
                    if (ts.animationType == 5) fx.scales.Add((ts.transform, ts.transform.localScale));
                foreach (var s in fx.sets)
                {
                    s.a = s.t ? s.t.color.a : 1; s.aPer = s.per ? s.per.color.a : 1;
                    s.a2 = s.t2 ? s.t2.color.a : 1; s.aPer2 = s.per2 ? s.per2.color.a : 1;
                }
                var proto = go.transform.Find("Canvas/BuffIconPasvSkillRoot");
                for (int i = 0; proto && i < IconCount; i++)
                {
                    var r = i == 0 ? proto : Instantiate(proto.gameObject, proto.parent, false).transform;
                    var anim = r.Find("BuffIconPasvSkill");
                    if (!anim) break;
                    var ic = new Icon { root = r, anim = anim, group = anim.GetComponent<CanvasGroup>(), perfect = anim.Find("Perfect")?.gameObject, tension = anim.Find("Tension")?.gameObject };
                    foreach (var img in r.GetComponentsInChildren<UnityEngine.UI.Image>(true)) Rebuild.UI.ResultScreen.FitTrimmed(img);
                    fx.icons.Add(ic);
                }
                go.SetActive(false);
                return fx;
            }

            static void Alpha(UnityEngine.UI.Text t, float a)
            {
                if (!t) return;
                var c = t.color; c.a = a; t.color = c;
            }

            void ShowIcons(List<Dress.PasvSkill.PasvSkillSetting.PasvSkillType> skills, int digits)
            {
                int n = Mathf.Min(skills?.Count ?? 0, icons.Count);
                float x = digits * 32f; // half the number: its digits × the font size (128) × the text's scale (0.5)
                for (int i = 0; i < icons.Count; i++)
                {
                    var ic = icons[i];
                    bool perfect = i < n && skills[i] == Dress.PasvSkill.PasvSkillSetting.PasvSkillType.PERFECT;
                    ic.on = perfect || (i < n && skills[i] == Dress.PasvSkill.PasvSkillSetting.PasvSkillType.TENSION);
                    ic.root.gameObject.SetActive(ic.on);
                    if (!ic.on) continue;
                    x += i == 0 ? IconWidth * 0.5f : IconWidth;
                    ic.root.localPosition = new Vector3(-x, 0, 0);
                    if (ic.perfect) ic.perfect.SetActive(perfect);
                    if (ic.tension) ic.tension.SetActive(!perfect);
                    ic.delay = IconDelay * (n - 1 - i);
                }
                AnimateIcons(0);
            }

            void AnimateIcons(float time)
            {
                foreach (var ic in icons)
                {
                    if (!ic.on) continue;
                    ic.anim.localPosition = new Vector3(0, Mathf.Lerp(IconFromY, 0, (time - ic.delay) / IconRise), 0);
                    if (ic.group) ic.group.alpha = Mathf.Clamp01((time - ic.delay) / IconFade);
                }
            }

            public void Play(int set, Vector2 pos, int ratio, float zoom, List<Dress.PasvSkill.PasvSkillSetting.PasvSkillType> skills)
            {
                go.transform.SetAsLastSibling();
                go.transform.localPosition = pos + new Vector2(0, 130f); // plusPosY
                string str = ratio.ToString();
                for (int i = 0; i < sets.Length; i++)
                {
                    var s = sets[i];
                    bool on = i == set;
                    Alpha(s.t, on ? s.a : 0); Alpha(s.per, on ? s.aPer : 0);
                    Alpha(s.t2, on ? s.a2 : 0); Alpha(s.per2, on ? s.aPer2 : 0);
                    if (s.t) s.t.text = str;
                    if (s.t2) s.t2.text = str;
                }
                bool gt90 = ratio > 90;
                if (zoomRoot) zoomRoot.SetActive(gt90);
                var cur = sets[Mathf.Clamp(set, 0, sets.Length - 1)];
                float w = (cur.t ? cur.t.preferredWidth : 0) * 0.5f + (cur.per ? cur.per.preferredWidth : 0) * 0.5f;
                if (perTrans) { var p = perTrans.localPosition; p.x = w * 0.5f; perTrans.localPosition = p; }
                if (per2Trans) { var p = per2Trans.localPosition; p.x = w; per2Trans.localPosition = p; }
                go.transform.localScale = Vector3.one * zoom;
                if (!go.activeSelf) go.SetActive(true);
                Rebuild.UI.TweenSpec.KillAll(go);
                foreach (var (t, sc) in scales) if (t) t.localScale = sc;
                foreach (var g in groups) if (g) g.alpha = 1f; // DORestart rewinds the fades
                Rebuild.UI.TweenSpec.PlayAll(go);
                ShowIcons(skills, str.Length);
                t = 0;
            }

            /// Fades out with the Perfect/Great text (same delay, time and OutQuad), then hides.
            public void Tick(float dt)
            {
                if (t < 0) return;
                t += dt;
                AnimateIcons(t);
                float f = Mathf.Clamp01((t - FadeDelay) / FadeTime);
                if (rootGroup) rootGroup.alpha = 1f - f * (2f - f);
                if (t >= FadeDelay + FadeTime) { t = -1; Rebuild.UI.TweenSpec.KillAll(go); go.SetActive(false); }
            }
        }

        /// The tension-ratio number under the judgement text. noteType picks the plain / B / R digits.
        public void PlayRatio(NoteJudge judge, int noteType, Vector2 pos, int ratio, float zoom, List<Dress.PasvSkill.PasvSkillSetting.PasvSkillType> skills)
        {
            if (judge == NoteJudge.MISS || !ratioPrefab) return;
            if (ratioFx == null) ratioFx = RatioFx.Create(ratioPrefab, root);
            if (ratioFx == null) return;
            root.SetAsLastSibling();
            ratioFx.Play(Mathf.Clamp(noteType, 0, 2), pos, Mathf.Clamp(ratio, 0, 100), zoom, skills);
        }

        public static NoteEffects Create(RectTransform canvasRect, GameObject[] hits, GameObject perfect, GameObject great)
        {
            var go = new GameObject("NoteEffects", typeof(RectTransform));
            go.layer = 5;
            var rt = (RectTransform)go.transform;
            rt.SetParent(canvasRect, false);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            var fx = go.AddComponent<NoteEffects>();
            fx.root = rt;
            fx.hitPrefabs = hits;
            fx.textPerfect = perfect;
            fx.textGreat = great;
            return fx;
        }

        GameObject Get(GameObject prefab)
        {
            if (!pools.TryGetValue(prefab, out var st)) pools[prefab] = st = new Stack<GameObject>();
            var go = st.Count > 0 ? st.Pop() : Instantiate(prefab, root, false);
            go.SetActive(true);
            go.transform.SetAsLastSibling();
            return go;
        }

        void Release(GameObject prefab, GameObject go)
        {
            go.SetActive(false);
            pools[prefab].Push(go);
        }

        // DancePhasePlayDressSkill.hitParticlePrefab / hitParticleScreenPrefab (HitEffect_Y03, Y03f),
        // textEffectComboPrefab (ScoreEffect_Combo)
        public GameObject skillHit, skillHitScreen, comboText;

        /// A Master Skill note: its own burst, and the combo it made in place of a judgement
        /// (TextEffectCombo.Activate: 100 above the note, in dressSkillStrColor).
        public void PlaySkill(Vector2 pos, bool isScreen, int combo)
        {
            root.SetAsLastSibling();
            var prefab = isScreen && skillHitScreen ? skillHitScreen : skillHit;
            if (prefab)
            {
                var go = Get(prefab);
                go.transform.localPosition = pos;
                var ps = go.GetComponent<ParticleSystem>();
                ps.Clear(true);
                ps.Play(true);
                busy.Add((prefab, go, Time.time + 1.6f));
            }
            if (comboText)
            {
                var go = Get(comboText);
                go.transform.localPosition = pos + new Vector2(0, 100f);
                var label = go.GetComponentInChildren<UnityEngine.UI.Text>(true);
                Rebuild.UI.ResultScreen.FitTrimmed(go.GetComponentInChildren<UnityEngine.UI.Image>(true)); // "COMBO"
                if (label) { label.text = combo.ToString(); label.color = ComboColor; }
                var t = new Text { prefab = comboText, go = go, tween = go.transform, group = go.GetComponent<CanvasGroup>(), combo = true };
                Animate(t);
                texts.Add(t);
            }
        }

        /// noteType: 0 plain, 1 Tension (B), 2 Perfect (R). pos: canvas position of the note.
        public void Play(NoteJudge judge, int noteType, Vector2 pos, bool isScreen = false, float zoom = 1f)
        {
            if (judge == NoteJudge.MISS) return;
            root.SetAsLastSibling(); // above the notes, like TextEffectRootPool after NoteRoot
            int key = (isScreen ? 9 : 0) + noteType * 3 + (int)judge;
            var prefab = hitPrefabs != null && key < hitPrefabs.Length ? hitPrefabs[key] : null;
            if (prefab)
            {
                var go = Get(prefab);
                go.transform.localPosition = pos; // the particle root is a plain Transform on the canvas
                var ps = go.GetComponent<ParticleSystem>();
                ps.Clear(true);
                ps.Play(true);
                busy.Add((prefab, go, Time.time + 1.6f));
            }
            var tp = judge == NoteJudge.PERFECT ? textPerfect : judge == NoteJudge.GREAT ? textGreat : null;
            if (tp)
            {
                var go = Get(tp);
                var te = go.GetComponent<Dress.Scenes.Dance.UI.TextEffect>();
                float plusY = te ? Rebuild.Data.GameData.Field<float>(te, "movePlusY") : 174f;
                float maxY = te ? Rebuild.Data.GameData.Field<float>(te, "moveMaxPlusY") : plusY + 40f;
                go.transform.localPosition = pos + new Vector2(0, plusY + (maxY - plusY) * zoom);
                go.transform.localScale = Vector3.one * zoom;
                var tween = go.transform.Find("TweenBase");
                var t = new Text { prefab = tp, go = go, tween = tween, group = tween ? tween.GetComponent<CanvasGroup>() : null };
                Animate(t);
                texts.Add(t);
            }
        }

        static void Animate(Text t)
        {
            float pop = t.combo ? ComboPopTime : PopTime, delay = t.combo ? ComboFadeDelay : FadeDelay, fade = t.combo ? ComboFadeTime : FadeTime;
            if (t.tween) t.tween.localScale = Vector3.one * (t.combo ? ComboScale : 1f) * (t.combo ? ComboPopCurve : PopCurve).Evaluate(Mathf.Clamp01(t.t / pop));
            if (t.group)
            {
                float f = Mathf.Clamp01((t.t - delay) / fade);
                t.group.alpha = 1f - f * (2f - f); // OutQuad
            }
        }

        void Update()
        {
            for (int i = busy.Count - 1; i >= 0; i--)
                if (Time.time >= busy[i].until) { Release(busy[i].prefab, busy[i].go); busy.RemoveAt(i); }
            float dt = Time.deltaTime;
            ratioFx?.Tick(dt);
            for (int i = texts.Count - 1; i >= 0; i--)
            {
                var t = texts[i];
                t.t += dt;
                Animate(t);
                if (t.t >= (t.combo ? ComboFadeDelay + ComboFadeTime : FadeDelay + FadeTime)) { Release(t.prefab, t.go); texts.RemoveAt(i); }
            }
        }
    }
}

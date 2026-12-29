// Tap notes and judgement, following the original (Dress.Scenes.Dance.Notes.NoteBase/TapNote,
// Model.Note.JudgeFrom/NoProcessBeforeJudgeFrom, DanceSetting.NoteAdjust, NoteSetting; read from
// the ISIL dump). All timings are integer frames on the 60 fps song clock:
//   beatFrames   = DressHelper.BeatToFrame(1, bpm)                  (30 at 120 bpm)
//   viewFrames   = NoteSetting.GetViewFrames(beatFrames)            [start, wait, end, vanish]
//   note appears at StartFrame = frame - viewFrames[0]; LivedFrame = now - StartFrame
//   judgeFrames  = NoteSetting.GetJudgeFrames(beatFrames) + the song's NoteAdjust, thresholds on LivedFrame:
//     tap before judgeFrames[PERFECT] is ignored; the judge is the last one whose threshold has passed;
//     from judgeFrames[MISS] on the note is missed.
// Points and combo come from the song's DanceSetting point table: `normal` for a tap on the note,
// `screen` for a screen tap.
// Screen taps (NoteRaycast.GetHitNotes, TapNote.CheckHit, DancePhasePlayNormal.OnTapped/AddTension/
// NoteEffect): a tap within collisionRadius × scale of a note hits it (several: the lowest StartFrame).
// A tap that hits no note goes to the active note with the lowest StartFrame instead, as a screen tap:
// `screen` points (Perfect 200 vs 300), the `f` particle set, same text and SE. Early taps are
// ignored either way. Every touch that begins in a frame is a tap of its own. Keys Space/Z/X/J/K are screen taps too (for keyboard play); a click on a uGUI
// button (pause, Master Skill) is not.
// Master Skill notes (DancePhasePlayDressSkill) use the "high touch" NoteSetting: they can be hit from
// 0.4 beat after they appear until 2 beats, and a tap hits every one under it, or else the oldest, so
// tapping anywhere as fast as possible hits them all. One SE (107) per tap; each note adds a combo and
// shows it ("12 COMBO").
// Tension (PointModel) and skill buffs are applied here; skills in PasvSkills, Tricks in DanceTricks.
// Not yet ported: the exact ring animation (TapNote.UpdateRingView). Hold/slide notes exist in
// Note.Type but no chart uses them (all 7096 notes are TAP).
using System.Collections.Generic;
using Dress;
using Dress.Scenes.Dance;
using Dress.PasvSkill;
using UnityEngine;
using UnityEngine.UI;
using NoteModelType = Dress.Scenes.Dance.Model.Note.Type;

namespace Rebuild.Dance
{
    public class NotePlayer : MonoBehaviour
    {
        public Sprite ringSprite;   // vfx_notes_01 (TapNote "Frame")
        public Sprite orbSprite;    // vfx_notes_02 (TapNote "Best")
        public Material ringMaterial, orbMaterial; // TapNoteFrame_0 / TapNoteBest_0
        // noteOut/InSpriteTension, noteOut/InSpritePerfect: notes created while a Tension / Perfect skill runs
        public Sprite ringSpriteTension, orbSpriteTension, ringSpritePerfect, orbSpritePerfect, ringSpriteSkill, orbSpriteSkill;
        public NoteEffects effects;

        public int combo, maxCombo, score, perfects;
        /// Frames per beat of the song (DressHelper.BeatToFrame(1, bpm)).
        public int BeatFrames { get; private set; } = 30;
        // test hook: when set, every note is tapped automatically this many frames after its frame
        public int? autoTapOffset;
        int missLogged;
        public Camera uiCamera;
        public readonly int[] counts = new int[4];
        public DanceHud hud;

        // PointModel: tension caps at Level × 10000 (AddTension returns true there); a level-up then
        // continues from (Level − 1) × 10000 (TensionLevelUp + ResetTension).
        public int tension, level = 1;
        public PasvSkills skills;
        public DanceTricks tricks;
        /// Called with the new level after each Unison level-up (the original's TensionUp scene,
        /// after which DancePhasePlay.PlayLoop activates the main dress skill).
        public System.Action<int> OnLevelUp;
        public int CurrentFrame { get; private set; }
        /// Set during the level-up cut-in: notes are judged PERFECT on their frame with no effects
        /// (DancePhasePlayNormal.PlayLoopPerfectNotes).
        public bool forcePerfect;
        /// Set during the Master Skill: the song's own notes are judged PERFECT quietly and hidden;
        /// the skill's notes play normally.
        public bool forcePerfectMain;
        /// After the Master Skill: song notes due before this frame are hit for the player (one more
        /// second of notes past the ones carried over; a rebuild choice, by request).
        public int autoHitUntil = -1;
        /// PointModel.BackTension: during the Master Skill the song's notes store their tension here;
        /// StoreDressSkillParam adds it in one go when the skill ends (a level-up then follows).
        public bool deferTension;
        public int backTension;
        public void ApplyBackTension()
        {
            int add = backTension; backTension = 0; deferTension = false;
            if (AddTension(add)) { level++; tension = (level - 1) * 10000; OnLevelUp?.Invoke(level); }
        }

        /// The Master Skill's notes (frames on the song clock), beside the song's chart.
        public void InsertNotes(List<ChartNote> extra)
        {
            extra.Sort((a, b) => a.frame.CompareTo(b.frame));
            skillNotes = extra;
            nextSkill = 0;
        }

        // What a kind of note goes by: its NoteSetting with the song's NoteAdjust
        class Timing
        {
            public NoteSetting setting;
            public int[] viewFrames;
            public Dictionary<NoteJudge, int> judgeFrames;
            public float hitRadius;

            public Timing(DanceSetting song, DanceGlobalSetting global, Difficulty difficulty, bool highTouch, int beatFrames)
            {
                setting = song.GetNoteSetting(difficulty, highTouch) ?? global.GetNoteSetting(difficulty, highTouch);
                var adjust = song.GetNoteAdjust(difficulty, highTouch);
                adjust.SetNoteSetting(setting);
                viewFrames = adjust.GetViewFrames(beatFrames);
                judgeFrames = adjust.GetJudgeFrames(beatFrames);
                // collision: the orb (viewSizeMiddle across) scaled by the setting's collision scale
                float collision = setting.collisionScales != null && setting.collisionScales.Length > 0 ? setting.collisionScales[0].scale : 1f;
                hitRadius = setting.ViewSizeMiddle * 0.5f * collision;
                Debug.Log($"[NotePlayer] {(highTouch ? "skill notes" : "notes")}: beatFrames {beatFrames} view [{string.Join(",", viewFrames)}] judge P{judgeFrames[NoteJudge.PERFECT]} G{judgeFrames[NoteJudge.GREAT]} g{judgeFrames[NoteJudge.GOOD]} M{judgeFrames[NoteJudge.MISS]} hitRadius {hitRadius}");
            }
        }
        Timing normalTiming, skillTiming;

        class Live
        {
            public ChartNote note;
            public int startFrame;
            public Timing timing;
            public RectTransform root;
            public Image ring, orb;
            public float buffTension = 1f, buffPerfect = 1f; // NoteBase.BuffTension/BuffPerfect
            public List<PasvSkillSetting.PasvSkillType> activeSkills; // NoteBase.ActiveSkillTypes
            public int noteType;                              // NoteBase.NoteType: 0 NOMAL, 1 TENSION_UP, 2 PERFECT_UP
            public bool carried;                              // a song note that was on screen during the Master Skill
        }

        List<ChartNote> notes;
        int next;
        List<ChartNote> skillNotes;
        int nextSkill;
        readonly List<Live> live = new List<Live>();
        RectTransform canvasRect;
        public RectTransform CanvasRect => canvasRect;
        Text judgeText, scoreText;

        /// Hide the old plain-text score/judge readout (the DanceHud replaces them).
        public void HideOldText() { if (judgeText) judgeText.gameObject.SetActive(false); if (scoreText) scoreText.gameObject.SetActive(false); }
        /// Hide the entire HUD (the RESULT dialog takes over).
        public void HideHud() { if (judgeText) judgeText.enabled = false; if (scoreText) scoreText.enabled = false; if (hud) hud.Hide(); }
        float judgeTextUntil;

        DanceSetting.PointTable points;

        public void Setup(List<ChartNote> chart, DanceSetting song, DanceGlobalSetting global, Difficulty difficulty)
        {
            notes = chart;
            next = 0;
            int beatFrames = BeatFrames = DressHelper.BeatToFrame(1f, song.bpm);
            normalTiming = new Timing(song, global, difficulty, false, beatFrames);
            skillTiming = new Timing(song, global, difficulty, true, beatFrames);
            points = song.GetPointTable(difficulty);

            var canvasGo = new GameObject("NoteCanvas");
            canvasGo.transform.SetParent(transform, false);
            canvasGo.layer = 5; // UI
            // drawn by its own camera after the 3D cameras, like the original's "UI Camera"
            uiCamera = new GameObject("UI Camera").AddComponent<Camera>();
            uiCamera.transform.SetParent(transform, false);
            uiCamera.clearFlags = CameraClearFlags.Depth;
            uiCamera.cullingMask = 1 << 5;
            uiCamera.depth = 10;
            uiCamera.orthographic = true;
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = uiCamera;
            canvas.planeDistance = 1;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920); // the original's dance canvas
            scaler.matchWidthOrHeight = Screen.width > Screen.height ? 1f : 0f;
            canvasRect = (RectTransform)canvasGo.transform;
            judgeText = MakeText("Judge", new Vector2(0, -350), 90);
            scoreText = MakeText("Score", new Vector2(0, 880), 60);
        }

        Text MakeText(string name, Vector2 pos, int size)
        {
            var t = new GameObject(name).AddComponent<Text>();
            t.gameObject.layer = 5;
            t.transform.SetParent(canvasRect, false);
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontSize = size;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = Color.white;
            t.rectTransform.sizeDelta = new Vector2(1000, 150);
            t.rectTransform.anchoredPosition = pos;
            t.gameObject.AddComponent<Outline>().effectColor = new Color(0, 0, 0, 0.6f);
            return t;
        }

        Live Spawn(ChartNote n)
        {
            var root = new GameObject("Note" + n.frame, typeof(RectTransform)).GetComponent<RectTransform>();
            root.gameObject.layer = 5;
            root.SetParent(canvasRect, false);
            root.anchoredPosition = n.position;
            // CreateNote: the note's type (and art) follows the last active passive skill
            var st = skills?.ActiveType(CurrentFrame) ?? PasvSkillSetting.PasvSkillType.NONE;
            int type = st == PasvSkillSetting.PasvSkillType.TENSION ? 1 : st == PasvSkillSetting.PasvSkillType.PERFECT ? 2 : 0;
            var orbS = type == 1 && orbSpriteTension ? orbSpriteTension : type == 2 && orbSpritePerfect ? orbSpritePerfect : orbSprite;
            var ringS = type == 1 && ringSpriteTension ? ringSpriteTension : type == 2 && ringSpritePerfect ? ringSpritePerfect : ringSprite;
            if (n.skill && orbSpriteSkill) { orbS = orbSpriteSkill; ringS = ringSpriteSkill; }
            var tm = n.skill ? skillTiming : normalTiming;
            var orb = MakeImage(root, "Orb", orbS, tm.setting.ViewSizeMiddle, orbMaterial);
            var ring = MakeImage(root, "Ring", ringS, tm.setting.ViewSizeStart, ringMaterial);
            return new Live
            {
                note = n, timing = tm, startFrame = n.frame - tm.viewFrames[0], root = root, ring = ring, orb = orb,
                buffTension = skills?.TensionPercent ?? 1f, buffPerfect = skills?.PerfectPercent ?? 1f, noteType = type,
                activeSkills = skills?.ActiveTypes(CurrentFrame),
            };
        }

        static Image MakeImage(RectTransform parent, string name, Sprite s, float size, Material m)
        {
            var img = new GameObject(name, typeof(RectTransform)).AddComponent<Image>();
            img.gameObject.layer = 5;
            img.transform.SetParent(parent, false);
            img.sprite = s;
            if (m) img.material = m;
            img.raycastTarget = false;
            img.rectTransform.sizeDelta = new Vector2(size, size);
            return img;
        }

        // Model.Note.NoProcessBeforeJudgeFrom + JudgeFrom: null while the tap would be ignored.
        static NoteJudge? JudgeAt(Live l, int frame)
        {
            int lived = frame - l.startFrame;
            var judgeFrames = l.timing.judgeFrames;
            NoteJudge? j = null;
            for (var k = NoteJudge.PERFECT; k <= NoteJudge.MISS; k++)
                if (judgeFrames[k] <= lived) j = k;
            return j;
        }

        // Called every frame with the song clock in frames (60 fps).
        public void Tick(float songFrame)
        {
            if (notes == null) return;
            int frame = Mathf.FloorToInt(songFrame);
            CurrentFrame = frame;
            skills?.Update(frame);
            while (next < notes.Count && notes[next].frame - normalTiming.viewFrames[0] <= frame)
                live.Add(Spawn(notes[next++]));
            while (skillNotes != null && nextSkill < skillNotes.Count && skillNotes[nextSkill].frame - skillTiming.viewFrames[0] <= frame)
                live.Add(Spawn(skillNotes[nextSkill++]));

            // Hidden notes are judged PERFECT quietly on their frame. A song note that was already on
            // screen during the Master Skill stays so after it (rebuild choice: shown again on the way
            // out it left no time to tap it); one left over from a cut-in is to be tapped again.
            for (int i = live.Count - 1; i >= 0; i--)
            {
                var l = live[i];
                if (forcePerfectMain && !l.note.skill) l.carried = true;
                if (!forcePerfect && !l.carried)
                {
                    if (!l.root.gameObject.activeSelf) l.root.gameObject.SetActive(true);
                    continue;
                }
                if (l.root.gameObject.activeSelf) l.root.gameObject.SetActive(false);
                if (frame >= l.note.frame) { Register(NoteJudge.PERFECT, l, quiet: true); Remove(l); }
            }
            // the grace second after the Master Skill and the level-up scenes: these stay on screen and are hit on their frame
            if (autoHitUntil >= 0 && !forcePerfect)
            {
                if (frame >= autoHitUntil + 120) autoHitUntil = -1;
                else
                    for (int i = live.Count - 1; i >= 0; i--)
                    {
                        var l = live[i];
                        if (!l.note.skill && !l.carried && l.note.frame < autoHitUntil && frame >= l.note.frame)
                        { Register(NoteJudge.PERFECT, l); Remove(l); }
                    }
            }
            taps.Clear();
            if (!forcePerfect) ReadTaps(taps);
            if (autoTapOffset.HasValue)
                foreach (var l in live)
                    if (!l.carried && frame - l.note.frame >= autoTapOffset.Value) { taps.Add(autoScreenTap ? OffNotes : l.note.position); break; }
            foreach (var l in live) UpdateView(l, frame - l.startFrame);
            foreach (var tap in taps) Tapped(tap, frame);
            for (int i = live.Count - 1; i >= 0; i--)
                if (frame - live[i].startFrame >= live[i].timing.judgeFrames[NoteJudge.MISS])
                {
                    if (missLogged++ < 5) Debug.Log($"[NotePlayer] miss: note frame {live[i].note.frame} skill {live[i].note.skill} at frame {frame}, live {live.Count}, taps {taps.Count}, forcePerfect {forcePerfect}/{forcePerfectMain}");
                    Register(NoteJudge.MISS, live[i]);
                    Remove(live[i]);
                }
            if (!hud)
            {
                if (Time.time > judgeTextUntil && judgeText) judgeText.text = "";
                if (scoreText) scoreText.text = $"{score:N0}   combo {combo}";
            }
        }

        static readonly Vector2 OffNotes = new Vector2(9999, 9999); // a tap off every note: a screen tap

        /// DancePhasePlayNormal.flickCheckHitNote: set by a tap that hit a note, cleared by a screen tap and
        /// by the flick that uses it. OnFlicked counts a Trick flick only with it: once per note, never
        /// from a swipe started off the notes.
        public bool flickNote;
        readonly List<Vector2> taps = new List<Vector2>();
        readonly List<Live> hits = new List<Live>();

        /// NoteRaycast.GetHitNotes + OnTapped: the judgeable notes under the tap (the oldest one; in the
        /// Master Skill all of them), else the oldest note as a screen tap.
        void Tapped(Vector2 tap, int frame)
        {
            hits.Clear();
            Live oldest = null;
            foreach (var l in live)
            {
                if ((forcePerfectMain && !l.note.skill) || l.carried) continue;
                if (oldest == null || l.startFrame < oldest.startFrame) oldest = l;
                if ((tap - l.note.position).magnitude <= l.timing.hitRadius && JudgeAt(l, frame).HasValue) hits.Add(l);
            }
            bool isScreen = false;
            flickNote = hits.Count > 0; // OnTapped: flickCheckHitNote = the note under the tap (none for a screen tap)
            if (hits.Count == 0)
            {
                if (oldest == null || !JudgeAt(oldest, frame).HasValue) return; // too early: ignored
                hits.Add(oldest);
                isScreen = true;
            }
            else if (!forcePerfectMain && hits.Count > 1)
            {
                var first = hits[0];
                foreach (var l in hits) if (l.startFrame < first.startFrame) first = l;
                hits.Clear();
                hits.Add(first);
            }
            for (int i = 0; i < hits.Count; i++)
            {
                var j = JudgeAt(hits[i], frame).Value;
                Register(j, hits[i], isScreen: isScreen, firstOfTap: i == 0);
                Remove(hits[i]);
                if (isScreen && !screenLogged) { screenLogged = true; Debug.Log($"[NotePlayer] first screen tap: {j} at frame {frame}"); }
            }
        }

        // Ring: viewSizeStart -> viewSizeMiddle over viewFrames[0] (viewSizeCurveStart), then on to
        // viewSizeEnd over viewFrames[2] (viewSizeCurveEnd). Approximates TapNote.UpdateRingView.
        static void UpdateView(Live l, int lived)
        {
            var setting = l.timing.setting;
            var viewFrames = l.timing.viewFrames;
            float size;
            if (lived <= viewFrames[0])
            {
                float r = viewFrames[0] > 0 ? (float)lived / viewFrames[0] : 1f;
                size = Mathf.LerpUnclamped(setting.ViewSizeStart, setting.ViewSizeMiddle, Eval(setting.ViewSizeCurveStart, r));
            }
            else
            {
                float r = viewFrames[2] > 0 ? Mathf.Clamp01((float)(lived - viewFrames[0]) / viewFrames[2]) : 1f;
                size = Mathf.LerpUnclamped(setting.ViewSizeMiddle, setting.ViewSizeEnd, Eval(setting.ViewSizeCurveEnd, r));
                // past the beat the ring and the orb shrink away together (Android)
                if (l.orb) l.orb.rectTransform.sizeDelta = new Vector2(size, size);
            }
            l.ring.rectTransform.sizeDelta = new Vector2(size, size);
        }

        static float Eval(AnimationCurve c, float t) => c != null && c.length > 0 ? c.Evaluate(t) : t;

        void Remove(Live l)
        {
            if (Application.isPlaying) Destroy(l.root.gameObject); else DestroyImmediate(l.root.gameObject);
            live.Remove(l);
        }

        // DancePhasePlayNormal.AddTension: tension += RoundToInt(points × BuffTension); a Perfect
        // judgement adds RoundToInt(BuffPerfect) perfects; combo-keeping judgements add to the combo,
        // others reset it.
        bool screenLogged;
        void OnDestroy() { if (notes != null) Debug.Log($"[NotePlayer] end: score {score}, screen taps {screenTaps}, P/G/g/M {counts[0]}/{counts[1]}/{counts[2]}/{counts[3]}"); }
        public int screenTaps;
        /// Test hook (AUTOSCREEN=1): autoplay taps off the notes, so every hit is a screen tap.
        public bool autoScreenTap;

        // A note hidden by a level-up scene or the Master Skill (DancePhasePlayNormal.PerfectQueueCheck): it
        // never adds to the combo (Android: 117 Perfects, 102 combo). In a level-up scene it gives its
        // Perfects only; in the Master Skill (PNote.BackTension) its tension, stored, and one Perfect.
        void RegisterHidden(Live l)
        {
            counts[(int)NoteJudge.PERFECT]++;
            if (forcePerfect) { perfects += Mathf.RoundToInt(l.buffPerfect); return; }
            perfects++;
            var p = points?.GetData(NoteJudge.PERFECT, NoteModelType.TAP);
            if (p == null) return;
            int add = Mathf.RoundToInt(p.normal * l.buffTension);
            score += add;
            if (deferTension) backTension += add;
            else if (AddTension(add)) { level++; tension = (level - 1) * 10000; OnLevelUp?.Invoke(level); }
        }

        void Register(NoteJudge j, Live l, bool quiet = false, bool isScreen = false, bool firstOfTap = true)
        {
            // DancePhasePlayDressSkill.TappedNote: a Master Skill note only adds a combo
            // (DancePhasePlay.AddCombo) with its burst and the new count over it, and one SE per tap; no
            // score, tension or Perfect. A missed one just goes (assumed: the combo is kept).
            if (l.note.skill)
            {
                if (j == NoteJudge.MISS) return;
                combo++;
                maxCombo = Mathf.Max(maxCombo, combo);
                tricks?.AddCombo();
                if (firstOfTap) Rebuild.Audio.Sound.Se(Dress.Core.Sound.SeConstants.INGAME_NOTES_TAP_DRESS_SKILL);
                effects?.PlaySkill(l.note.position, isScreen, combo);
                return;
            }
            if (quiet) { RegisterHidden(l); return; }
            counts[(int)j]++;
            bool leveled = false;
            var p = j == NoteJudge.MISS ? null : points?.GetData(j, NoteModelType.TAP);
            bool keepCombo = p != null && p.combo;
            combo = keepCombo ? combo + 1 : 0;
            maxCombo = Mathf.Max(maxCombo, combo);
            if (p != null)
            {
                if (isScreen) screenTaps++;
                int add = Mathf.RoundToInt((isScreen ? p.screen : p.normal) * l.buffTension);
                score += add;
                if (p.perfect) perfects += Mathf.RoundToInt(l.buffPerfect);
                if (keepCombo) tricks?.AddCombo();
                if (deferTension) backTension += add;
                else if (AddTension(add))
                {
                    leveled = true;
                    level++;
                    tension = (level - 1) * 10000;
                    OnLevelUp?.Invoke(level);
                }
            }
            // NoteEffect: SE 101/102/103 by judgement, +3 (the _BUFF cues) when a skill boosted the note
            if (j != NoteJudge.MISS && effects)
            {
                // AddTension → TextEffectTensionRatio (PointModel.GetTensionRatio; 100 at the level cap,
                // before the tension-up scene starts the next level), then NoteEffect with the same zoom
                int ratio = leveled ? 100 : TensionRatio;
                float zoom = NoteEffects.AssessmentZoom(j, ratio > 90);
                if (p != null) effects.PlayRatio(j, l.noteType, l.note.position, ratio, zoom, l.activeSkills);
                effects.Play(j, l.noteType, l.note.position, isScreen, zoom);
            }
            if (j != NoteJudge.MISS)
                Rebuild.Audio.Sound.Se(101 + (int)j + (l.buffTension > 1f || l.buffPerfect > 1f ? 3 : 0));
            if (hud)
                hud.ShowJudge(j, combo);
            else
            {
                judgeText.text = j.ToString() + (combo > 1 ? $"\n{combo}" : "");
                judgeText.color = j == NoteJudge.PERFECT ? new Color(1f, 0.85f, 0.3f) : j == NoteJudge.MISS ? new Color(0.6f, 0.6f, 0.7f) : Color.white;
                judgeTextUntil = Time.time + 0.6f;
            }
            if (!Application.isPlaying && judgeText) judgeText.text = "";
        }

        // PointModel.GetTensionRatio: (int)((tension − (level − 1) × 10000) × 100 / 10000f)
        public int TensionRatio => (int)((tension - (level - 1) * 10000) * 100 / 10000f);

        // PointModel.AddTension: true when the level's cap is reached (the tension stays at the cap).
        bool AddTension(int add)
        {
            if (add == 0) return false;
            int cap = level * 10000;
            tension += add;
            if (tension < cap) return false;
            tension = cap;
            return true;
        }

        static readonly KeyCode[] TapKeys = { KeyCode.Space, KeyCode.Z, KeyCode.X, KeyCode.J, KeyCode.K };

        // The taps of this frame, in canvas units relative to the centre: every touch that began, or the mouse.
        void ReadTaps(List<Vector2> result)
        {
            foreach (var k in TapKeys)
                if (Input.GetKeyDown(k)) result.Add(OffNotes);
            for (int i = 0; i < Input.touchCount; i++)
                if (Input.GetTouch(i).phase == TouchPhase.Began) AddTap(Input.GetTouch(i).position, result);
            if (Input.touchCount == 0 && Input.GetMouseButtonDown(0)) AddTap(Input.mousePosition, result);
        }

        void AddTap(Vector2 screen, List<Vector2> result)
        {
            if (OverButton(screen)) return;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screen, uiCamera, out var local);
            result.Add(local);
        }

        static readonly List<UnityEngine.EventSystems.RaycastResult> uiHits = new List<UnityEngine.EventSystems.RaycastResult>();

        /// A press on a uGUI button (pause, Master Skill) is the button's, not a screen tap.
        static bool OverButton(Vector2 screenPos)
        {
            var es = UnityEngine.EventSystems.EventSystem.current;
            if (!es) return false;
            uiHits.Clear();
            es.RaycastAll(new UnityEngine.EventSystems.PointerEventData(es) { position = screenPos }, uiHits);
            foreach (var h in uiHits)
                if (h.gameObject && h.gameObject.GetComponentInParent<Selectable>()) return true;
            return false;
        }
    }
}

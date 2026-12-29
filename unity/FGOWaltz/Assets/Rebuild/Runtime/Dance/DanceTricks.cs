// Tricks: flick to switch the dancer to a sub dress and start its skill. Recovered from the ISIL:
//  DancePhasePlayNormal.CheckTrickSkill(direction): the direction's arrow must be ready
//    (DanceTrickSkillInfoUI.IsActive = state DEFAULT), then PasvSkillManager.CheckTrickActive counts
//    flicks in the same direction (DOWN never counts); the 3rd one fires: PasvSkillActivation(
//    GetTrickSkillId) with id = main actor's tensionUpSkillId + slot, the arrow goes ACTIVE for the
//    skill's frames, then ChangeChara -> DanceDressCharaChanger.ChangeActor(GetActorIndex, frames).
//  GetActorIndex (rodata table): UP -> slot 2, LEFT -> slot 3, RIGHT -> slot 1, DOWN -> none.
//  Arrow (DanceTrickSkillInfoUIParts): starts DEFAULT (ready) when its slot has a dress; ACTIVE until
//    its end frame, then RECHARGE with the combo count at 0; combo-keeping taps add to it
//    (DancePhasePlayNormal.AddTension -> AddCombo) until rechargeCombo, then DEFAULT again.
//  DanceDressCharaChanger.CheckUpdate: each change is an ActiveStack (slot, start, frames); when one
//    expires (start + frames < frame) the dancer becomes the last still-active stack's slot, or the
//    main dress. ChangeActor: start (or end) effect at the chest, the old dress's toon materials go
//    white (_EmissionColor up to 1; assumed: over dressChangeWhiteInSpeed frames, 40 = 0.67 s, as
//    deltaTime × 40 per second made it a one-frame snap; the arithmetic is in a misfiled body), the actors swap
//    (SetActive, SetSkipSwing), the new one fades from white (WhiteOutSpeed), back to black.
// The TensionUp scene waits for a change under way, and a change waits for the scene (and the
// Master Skill) to end. Not rebuilt: the trick voice (PlayVoiceWith), the change sound.
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Dress.PasvSkill;
using UnityEngine;
using UnityEngine.UI;

namespace Rebuild.Dance
{
    public class DanceTricks : MonoBehaviour
    {
        public enum Dir { None = -1, Up = 0, Left = 1, Down = 2, Right = 3 } // Dress.Core.Input.InputDirection

        public class Dancer
        {
            public string id;
            public GameObject go;
            public Transform chest;
            public UnityEngine.Playables.PlayableDirector director; // its own timeline graph (character track)
            public readonly List<Material> toonMaterials = new List<Material>();
            public readonly List<Color> baseEmission = new List<Color>();
        }

        public enum State { None, Ready, Active, Recharge } // DanceTrickSkillInfoUIParts.State
        public class Arrow
        {
            public State state;
            public int endFrame, startFrame, combo, recharge;
            public ArrowView view;
            public PasvSkillSetting skill;
            public Image fill; public Text label;
        }

        class ActiveStack { public int slot, start, frames; public bool active; }

        public readonly Dancer[] dancers = new Dancer[4];
        readonly Arrow[] arrows = new Arrow[4];
        readonly List<ActiveStack> stacks = new List<ActiveStack>();
        int current, lastSlot, lastTrickVoice;
        Dir lastDir = Dir.None; int flickCount;
        bool changing;
        NotePlayer notePlayer;
        PasvSkills skills;
        float whiteIn = 40f, whiteOut = 40f;
        const float FlashPace = 1.5f; // faster than 40 frames by request (the Android timing was not measured)
        ParticleSystem startFx, endFx;
        Text countText;
        public bool autoTrick; // test hook: fire every ready Trick
        /// True while flicks don't count: CheckTrickSkill runs in DancePhasePlayNormal only, not in the
        /// Master Skill's or the TensionUp scene's phase.
        public System.Func<bool> blocked;
        DanceHud hud;

        static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

        public static int SlotOf(Dir d) => d == Dir.Up ? 2 : d == Dir.Left ? 3 : d == Dir.Right ? 1 : -1;
        static Dir DirOf(int slot) => slot == 1 ? Dir.Right : slot == 2 ? Dir.Up : slot == 3 ? Dir.Left : Dir.None;
        static readonly string[] ArrowGlyph = { "", "→", "↑", "←" };

        public static Dancer Prepare(GameObject go, string id)
        {
            var d = new Dancer { id = id, go = go, chest = FindBone(go.transform, "J_Bip_C_Chest") ?? go.transform };
            // CharaEmissionSet.PickUpMaterials: the toon materials (instanced before the cloth copy is made)
            foreach (var r in go.GetComponentsInChildren<Renderer>(true))
                foreach (var m in r.materials)
                    if (m && m.shader && m.shader.name.StartsWith("Toon/SH_NanoToon_F") && m.HasProperty(EmissionId))
                    {
                        d.toonMaterials.Add(m);
                        d.baseEmission.Add(m.GetColor(EmissionId));
                    }
            return d;
        }

        static Transform FindBone(Transform root, string name)
        {
            if (root.name == name) return root;
            foreach (Transform c in root) { var r = FindBone(c, name); if (r) return r; }
            return null;
        }

        public void Setup(NotePlayer np, PasvSkills skills, int mainTensionUpSkillId, Dress.Scenes.Dance.DanceGlobalSetting global, DanceHud hud)
        {
            notePlayer = np;
            this.skills = skills;
            if (global)
            {
                whiteIn = Rebuild.Data.GameData.Field<float>(global, "dressChangeWhiteInSpeed");
                whiteOut = Rebuild.Data.GameData.Field<float>(global, "dressChangeWhiteOutSpeed");
            }
            for (int s = 1; s <= 3; s++)
            {
                var a = arrows[s] = new Arrow();
                a.state = dancers[s] != null ? State.Ready : State.None;
                a.skill = dancers[s] != null ? Rebuild.Data.GameData.PasvSkill(mainTensionUpSkillId + s) : null;
                a.recharge = a.skill ? Rebuild.Data.GameData.Field<int>(a.skill, "rechargeCombo") : 0;
            }
            for (int s = 1; s < 4; s++) if (dancers[s] != null) dancers[s].go.SetActive(false);
            var cat = Rebuild.Data.ContentCatalog.I;
            startFx = MakeFx(cat ? cat.dressChangeStartFx : null);
            endFx = MakeFx(cat ? cat.dressChangeEndFx : null);
            var infoPrefab = cat ? cat.DanceUi("DanceTrickSkillInfoUI") : null;
            this.hud = hud;
            if (hud && infoPrefab) BuildOriginalUI(hud, infoPrefab);
            else if (hud) BuildUI(hud);
            // the initial state before the first Tick (Tap to Start, the start scene): otherwise the arrows
            // show the prefab's defaults (the recharge counter's "99")
            for (int s = 1; s <= 3; s++) arrows[s].view?.Show(arrows[s], 0, 1);
            Debug.Log($"[Tricks] slots: {string.Join(", ", System.Array.ConvertAll(new[] { 1, 2, 3 }, s => dancers[s] != null ? $"{ArrowGlyph[s]} {dancers[s].id} ({(arrows[s].skill ? Rebuild.Data.GameData.Field<string>(arrows[s].skill, "pasvName") : "?")})" : $"{ArrowGlyph[s]} empty"))}");
        }

        ParticleSystem MakeFx(GameObject prefab)
        {
            if (!prefab) return null;
            var go = Instantiate(prefab);
            DancePostProcess.MarkDancer(go);
            var ps = go.GetComponentInChildren<ParticleSystem>();
            if (ps) ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            return ps;
        }

        void BuildUI(DanceHud hud)
        {
            // stand-in for DanceTrickSkillInfoUI: one box per sub slot along the bottom, RIGHT/UP/LEFT
            var group = hud.MakePanel("TrickArrows", new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(-240, 60), new Vector2(480, 150));
            int col = 0;
            foreach (int s in new[] { 3, 2, 1 }) // left to right: ← ↑ →
            {
                var a = arrows[s];
                float x = col++ * 170;
                hud.MakeImage(group, "Bg" + s, Vector2.zero, Vector2.zero, new Vector2(x, 30), new Vector2(140, 110), new Color(0.1f, 0.1f, 0.15f, 0.6f));
                a.fill = hud.MakeImage(group, "Fill" + s, Vector2.zero, Vector2.zero, new Vector2(x, 30), new Vector2(140, 110), new Color(1f, 0.55f, 0.85f, 0.8f));
                a.fill.type = Image.Type.Filled;
                a.fill.fillMethod = Image.FillMethod.Vertical;
                var g = hud.MakeLabel(group, "Arrow" + s, ArrowGlyph[s], 56, TextAnchor.MiddleCenter, Vector2.zero, Vector2.zero, new Vector2(x + 70, 100), new Vector2(140, 70));
                g.gameObject.AddComponent<Outline>().effectColor = new Color(0, 0, 0, 0.6f);
                a.label = hud.MakeLabel(group, "State" + s, "", 26, TextAnchor.MiddleCenter, Vector2.zero, Vector2.zero, new Vector2(x + 70, 48), new Vector2(160, 40));
                a.label.gameObject.AddComponent<Outline>().effectColor = new Color(0, 0, 0, 0.6f);
            }
            countText = hud.MakeLabel(group, "FlickCount", "", 40, TextAnchor.MiddleCenter, Vector2.zero, Vector2.zero, new Vector2(240, 185), new Vector2(400, 60));
            countText.gameObject.AddComponent<Outline>().effectColor = new Color(0, 0, 0, 0.6f);
        }

        // DanceTrickSkillInfoUI (Dance.unity, extracted by ContentCatalogBuilder) driven like its
        // DanceTrickSkillInfoUIParts (ISIL: Initialize, Active, ActiveUpdate, AddCombo, Update):
        //   DEFULT (ready): the dress icon, the arrow; active/recharge images and the counter at alpha 0.
        //   ACTIVE: activeObj on, activeImage/activeImage2 at alpha 1, their fill = elapsed / length counted
        //     in steps of 2 beats (oneBeatFrame = BeatToFrame(2, bpm)).
        //   RECHARGE: rechargeImage and the counter (rechargeCombo − combo, 0..99) shown.
        //   Back to DEFULT: the TrickSkillChargeEffect particle plays. An empty slot is hidden.
        // Assumed: the dark arrow shows while the arrow can't be used; the timer images' exact
        // fill directions (the ISIL's second fill wasn't decoded); the icon is the dress portrait
        // (the IngameDressIcons diamond icons, standing in for the original's SpriteHolder lookup).
        public class ArrowView
        {
            public GameObject root, activeObj;
            public Image icon, active, active2, recharge, arrow, arrowDark;
            public Text count;
            public ParticleSystem particle;
            public State shown = (State)(-1);

            static void Alpha(Graphic g, float a) { if (g) g.canvasRenderer.SetAlpha(a); }
            // activeImage/activeImage2 are the Masks MaskActiveTimer / MaskBlurActiveTimer: at alpha 0
            // the mask still writes its stencil, and a disabled mask graphic unmasks its child, so
            // RightActiveBlur (light blue, 47%) stayed over the dress icon (Android: dark navy icon).
            // Outside ACTIVE the whole group goes.
            static void Group(Graphic g, bool on) { if (g) { g.canvasRenderer.SetAlpha(on ? 1 : 0); g.gameObject.SetActive(on); } }

            public void Show(Arrow a, int frame, int twoBeats)
            {
                if (!root) return;
                if (a.state != shown)
                {
                    if (a.state == State.Ready && shown == State.Recharge && particle) particle.Play(true);
                    shown = a.state;
                    root.SetActive(a.state != State.None);
                    if (activeObj) activeObj.SetActive(a.state == State.Active);
                    Group(active, a.state == State.Active); Group(active2, a.state == State.Active);
                    Alpha(recharge, a.state == State.Recharge ? 1 : 0); Alpha(count, a.state == State.Recharge ? 1 : 0);
                    Alpha(arrow, 1); Alpha(arrowDark, a.state == State.Ready ? 0 : 1);
                }
                if (a.state == State.Active)
                {
                    int total = Mathf.Max(1, (a.endFrame - a.startFrame) / twoBeats);
                    float f = Mathf.Clamp01((float)((frame - a.startFrame) / twoBeats) / total);
                    if (active) active.fillAmount = f;
                    if (active2) active2.fillAmount = 1 - f;
                }
                else if (a.state == State.Recharge)
                {
                    if (recharge) recharge.fillAmount = 1; // no draining bar (Android shows the dark icon and the count)
                    if (count) count.text = Mathf.Clamp(a.recharge - a.combo, 0, 99).ToString();
                }
            }
        }

        void BuildOriginalUI(DanceHud hud, GameObject prefab)
        {
            var go = Instantiate(prefab, hud.Root, false);
            go.name = "DanceTrickSkillInfoUI";
            var ui = go.GetComponent<Dress.Scenes.Dance.UI.DanceTrickSkillInfoUI>();
            var cat = Rebuild.Data.ContentCatalog.I;
            foreach (var ps in go.GetComponentsInChildren<ParticleSystem>(true)) { ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); var m = ps.main; m.playOnAwake = false; }
            string[] field = { null, "rightArrow", "upArrow", "leftArrow" };
            for (int s = 1; s <= 3; s++)
            {
                var p = Rebuild.Data.GameData.Field<object>(ui, field[s]);
                if (p == null) continue;
                T F<T>(string n) => Rebuild.Data.GameData.Field<T>(p, n);
                var v = arrows[s].view = new ArrowView
                {
                    icon = F<Image>("charaIconImage"), active = F<Image>("activeImage"), active2 = F<Image>("activeImage2"),
                    recharge = F<Image>("rechargeImage"), count = F<Text>("countText"), activeObj = F<GameObject>("activeObj"),
                    particle = F<ParticleSystem>("particle"), arrow = F<Image>("arrow"), arrowDark = F<Image>("arrowDark"),
                };
                // the part's root: the child of the UI that holds the arrow
                var t = v.arrow ? v.arrow.transform : null;
                while (t && t.parent && t.parent != go.transform) t = t.parent;
                v.root = t ? t.gameObject : null;
                if (v.icon && dancers[s] != null && cat)
                {
                    var sp = cat.GetIngameDressIcon(dancers[s].id) ?? cat.GetDressIcon(dancers[s].id);
                    if (sp) v.icon.sprite = sp;
                }
            }
            if (!BuildCommandUI(hud))
            {
                countText = hud.MakeLabel(hud.Root, "FlickCount", "", 40, TextAnchor.MiddleCenter, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 330), new Vector2(400, 60));
                countText.gameObject.AddComponent<Outline>().effectColor = new Color(0, 0, 0, 0.6f);
            }
        }

        // DanceTrickSkillCommondUI (Dance.unity, top centre), from the ISIL: hidden (CanvasGroup 0) until
        // a flick; ShowArrow(count, direction) shows it, cancels a pending reset and lights the icons
        // 1..count with the direction's sprite (iconUp/Right/LeftSprite), the rest off, over the three dim
        // diamonds (Bg/IconBg1..3). CheckTrickSkill calls ResetIconTimerSet only when a Trick fires: 88
        // frames later ResetIcon hides the icons and the UI again (a count in progress stays up).
        CanvasGroup cmdGroup; Image[] cmdIcons; Sprite[] cmdSprites; int cmdResetFrame = -1;
        const int CmdResetFrames = 88;
        bool BuildCommandUI(DanceHud hud)
        {
            var prefab = Rebuild.Data.ContentCatalog.I ? Rebuild.Data.ContentCatalog.I.DanceUi("DanceTrickSkillCommondUI") : null;
            if (!prefab) return false;
            var go = Instantiate(prefab, hud.Root, false);
            go.name = "DanceTrickSkillCommondUI";
            var ui = go.GetComponent<Dress.Scenes.Dance.UI.DanceTrickSkillCommondUI>();
            if (!ui) { Destroy(go); return false; }
            ui.enabled = false;
            T F<T>(string n) => Rebuild.Data.GameData.Field<T>(ui, n);
            cmdIcons = new[] { F<GameObject>("icon1"), F<GameObject>("icon2"), F<GameObject>("icon3") }
                .Select(g => g ? g.GetComponent<Image>() : null).ToArray();
            cmdSprites = new Sprite[4];
            cmdSprites[1] = F<Sprite>("iconRightSprite"); cmdSprites[2] = F<Sprite>("iconUpSprite"); cmdSprites[3] = F<Sprite>("iconLeftSprite");
            cmdGroup = go.GetComponent<CanvasGroup>() ?? go.AddComponent<CanvasGroup>();
            ResetCommand();
            return true;
        }

        // shown and hidden by its parts, not the root's CanvasGroup: DanceHud.ApplyAlpha owns the
        // alpha of every "DanceTrickSkill*" root (the cut-in and Master Skill fades) and reset it to 1,
        // so the dim squares showed before any flick
        void SetCmdVisible(bool on)
        {
            if (!cmdGroup) return;
            foreach (Transform c in cmdGroup.transform) if (c.gameObject.activeSelf != on) c.gameObject.SetActive(on);
        }

        void ResetCommand()
        {
            if (!cmdGroup) return;
            foreach (var i in cmdIcons) if (i) i.canvasRenderer.SetAlpha(0);
            SetCmdVisible(false);
            cmdResetFrame = -1;
        }

        /// A combo-keeping judgement (DanceTrickSkillInfoUI.AddCombo): charges the recharging arrows.
        public void AddCombo()
        {
            for (int s = 1; s <= 3; s++) if (arrows[s] != null && arrows[s].state == State.Recharge) arrows[s].combo++;
        }

        public bool IsChanging => changing;
        public Dancer Current => dancers[current];
        /// The Trick skill on slot s (1 →, 2 ↑, 3 ←), for the Info Panel.
        public PasvSkillSetting SlotSkill(int s) => s > 0 && s < 4 ? arrows[s]?.skill : null;

        // PasvSkillManager.CheckTrickActive
        bool CountFlick(Dir d, out int count, out bool fire)
        {
            fire = false; count = 0;
            if (d == Dir.Down || d == Dir.None) return false;
            if (lastDir == d)
            {
                count = ++flickCount;
                if (flickCount >= 3) { fire = true; flickCount = 0; }
            }
            else { lastDir = d; count = flickCount = 1; }
            return true;
        }

        /// DancePhasePlayNormal.CheckTrickSkill
        public bool Flick(Dir d)
        {
            int slot = SlotOf(d);
            if (slot < 1 || arrows[slot] == null || arrows[slot].state != State.Ready || changing || (blocked != null && blocked()))
            {
                lastDir = Dir.None; flickCount = 0; // assumed: a flick that can't count starts over
                if (!cmdGroup) ShowCount(0, d); // the original doesn't call ShowArrow: the icons stay
                return false;
            }
            if (!CountFlick(d, out int count, out bool fire)) return false;
            Rebuild.Audio.Sound.Se(108); // DancePhasePlayNormal.flickSE
            ShowCount(fire && !cmdGroup ? 0 : fire ? 3 : count, d);
            if (!fire) return true;
            if (cmdGroup) cmdResetFrame = notePlayer.CurrentFrame + CmdResetFrames; // ResetIconTimerSet
            var a = arrows[slot];
            int frame = notePlayer.CurrentFrame;
            int frames = skills.Activate(a.skill, frame);
            a.state = State.Active;
            a.startFrame = frame;
            a.endFrame = frame + frames + 1;
            Debug.Log($"[Tricks] {ArrowGlyph[slot]} trick: {dancers[slot].id} for {frames} frames");
            if (hud) hud.ShowTelop("PasvSkillTelop", 0); // CheckTrickSkill: TENTION
            StartCoroutine(ChangeActor(slot, frames, true));
            return true;
        }

        void ShowCount(int count, Dir d)
        {
            if (cmdGroup)
            {
                int s = SlotOf(d);
                if (count <= 0 || s < 1) return;
                SetCmdVisible(true);
                cmdResetFrame = -1;
                for (int i = 0; i < cmdIcons.Length; i++)
                {
                    var icon = cmdIcons[i];
                    if (!icon) continue;
                    if (cmdSprites[s]) icon.sprite = cmdSprites[s];
                    icon.canvasRenderer.SetAlpha(i < count ? 1 : 0);
                }
                return;
            }
            if (!countText) return;
            int slot = SlotOf(d);
            countText.text = count > 0 && slot > 0 ? new string(ArrowGlyph[slot][0], count) + new string('·', 3 - count) : "";
        }

        IEnumerator ChangeActor(int slot, int frames, bool isStart)
        {
            changing = true;
            if (isStart) stacks.Add(new ActiveStack { slot = slot, start = notePlayer.CurrentFrame, frames = frames, active = true });
            var from = dancers[current];
            var to = dancers[slot];
            var fx = isStart ? startFx : endFx;
            Rebuild.Audio.Sound.Se(isStart ? Dress.Core.Sound.SeConstants.INGAME_DANCE_TRICK_START : Dress.Core.Sound.SeConstants.INGAME_DANCE_TRICK_END);
            if (fx && from != null)
            {
                fx.transform.position = from.chest.position;
                fx.Play(true);
            }
            float cl = 0;
            while (cl < 1f)
            {
                cl = Mathf.Min(1f, cl + Time.deltaTime * 60f * FlashPace / Mathf.Max(1f, whiteIn));
                SetWhite(from, cl);
                yield return null;
            }
            SetWhite(from, 0);
            if (from != null && from != to) from.go.SetActive(false);
            if (to != null)
            {
                to.go.SetActive(true);
                if (to.director) to.director.Evaluate(); // pose it before this frame renders
            }
            current = lastSlot = slot;
            if (to != null) foreach (var e in trickFx) if (e) e.Retarget(to.go.transform);
            // the new dancer's Trick line (INGAME_DANCE_TRICK_1..3; assumed: a random one, no repeats,
            // on a Trick start only; the choice is in ChangeChara's async body, not decoded)
            if (isStart && to != null)
            {
                int v;
                do v = 1013 + Random.Range(0, 3); while (v == lastTrickVoice);
                lastTrickVoice = v;
                Rebuild.Audio.Sound.Voice(to.id, v);
            }
            while (cl > 0f)
            {
                SetWhite(to, cl);
                cl = Mathf.Max(0f, cl - Time.deltaTime * 60f * FlashPace / Mathf.Max(1f, whiteOut));
                yield return null;
            }
            SetWhite(to, 0);
            changing = false;
        }

        static void SetWhite(Dancer d, float cl)
        {
            if (d == null) return;
            // The toon shaders add _EmissionColor to the output, alpha included: keep each material's
            // own alpha (EyeLight's is 0; a 1 turns the eye highlight into an opaque white layer over
            // the iris) and fade its RGB from its own value (EyeLight 0.104) up to white and back.
            for (int i = 0; i < d.toonMaterials.Count; i++)
            {
                var m = d.toonMaterials[i];
                if (!m) continue;
                var b = d.baseEmission[i];
                var c = Color.Lerp(b, Color.white, cl);
                c.a = b.a;
                m.SetColor(EmissionId, c);
            }
        }

        // PasvSkillTrickEffectManager: while Tricks run, the current dancer's fingers carry the level's
        // effects (PasvSkillTrickEffectSetting by chara: Ef1011 index fingers, Ef1012 + the middle
        // finger, Ef1013 + the ring fingers). Assumed: the level is the number of Tricks running (the
        // per-frame choice is in a lambda Cpp2IL misfiled).
        List<SkillEffect> trickFx = new List<SkillEffect>();
        int trickFxLevel;
        void UpdateTrickEffects()
        {
            int level = 0;
            foreach (var st in stacks) if (st.active) level++;
            level = Mathf.Min(level, 3);
            if (level == trickFxLevel) return;
            foreach (var e in trickFx) if (e) e.Hide();
            trickFx.Clear();
            trickFxLevel = level;
            var set = Rebuild.Data.ContentCatalog.I ? Rebuild.Data.ContentCatalog.I.trickEffectSetting : null;
            var d = Current;
            if (level == 0 || !set || d == null || string.IsNullOrEmpty(d.id) || d.id.Length < 5) return;
            string chara = d.id.Substring(2, 3);
            var charas = Rebuild.Data.GameData.Field<PasvSkillTrickEffectSetting.PasvEffectLevelCharaSet[]>(set, "levelEffectSettings");
            var cs = charas == null ? null : System.Array.Find(charas, c => c != null && c.CharaNo == chara);
            var ls = cs?.levelSet == null ? null : System.Array.Find(cs.levelSet, l => l != null && l.Level == level);
            if (ls == null) return;
            trickFx = SkillEffect.SpawnAll(ls.EffectSettings, d.go.transform);
            foreach (var e in trickFx) e.Show();
            Debug.Log($"[Tricks] finger effects level {level}: {trickFx.Count}");
        }

        public void Tick(int frame)
        {
            if (cmdResetFrame >= 0 && frame >= cmdResetFrame) ResetCommand();
            // arrows: ActiveUpdate / RechargeUpdate
            for (int s = 1; s <= 3; s++)
            {
                var a = arrows[s];
                if (a == null) continue;
                if (a.state == State.Active && frame >= a.endFrame) { a.state = State.Recharge; a.combo = 0; }
                if (a.state == State.Recharge && a.combo >= a.recharge)
                {
                    a.state = State.Ready;
                    Rebuild.Audio.Sound.Se(Dress.Core.Sound.SeConstants.INGAME_DANCE_TRICK_RECHARGE);
                }
                a.view?.Show(a, frame, Mathf.Max(1, notePlayer.BeatFrames * 2));
                if (a.fill)
                {
                    a.fill.fillAmount = a.state == State.Ready ? 1f : a.state == State.Recharge && a.recharge > 0 ? Mathf.Clamp01((float)a.combo / a.recharge) : 0f;
                    a.fill.color = a.state == State.Ready ? new Color(1f, 0.55f, 0.85f, 0.85f) : new Color(0.55f, 0.55f, 0.7f, 0.7f);
                }
                if (a.label)
                    a.label.text = a.state == State.None ? "-" : a.state == State.Ready ? "READY"
                        : a.state == State.Active ? $"{Mathf.Max(0, a.endFrame - frame) / 60f:0.0}s" : $"{a.combo}/{a.recharge}";
            }

            UpdateTrickEffects();
            // DanceDressCharaChanger.CheckUpdate; held during the TensionUp scene and the Master Skill
            // (their timelines drive the dancer they started with: a swap mid-scene let go of the
            // Master's hands), the change back follows once they end
            if (!changing && (blocked == null || !blocked()))
            {
                int count = 0, idx = -1; bool expired = false;
                foreach (var st in stacks)
                {
                    if (!st.active) continue;
                    count++;
                    if (st.start + st.frames < frame) { st.active = false; expired = true; }
                    else idx = st.slot;
                }
                if (count > 0 && expired)
                {
                    int target = idx < 0 ? 0 : idx;
                    if (target != lastSlot || idx < 0) StartCoroutine(ChangeActor(target, 0, false));
                }
            }

            ReadInput();
            if (autoTrick && !changing && (blocked == null || !blocked()))
                for (int s = 1; s <= 3; s++)
                    if (arrows[s] != null && arrows[s].state == State.Ready)
                    {
                        for (int k = 0; k < 3; k++) Flick(DirOf(s));
                        break;
                    }
        }

        // Flick input: a drag of 6% of the screen height in one direction (mouse or touch) from a press that
        // hit a note (NotePlayer.flickNote, once per note), or the arrow keys (keyboard testing).
        Vector2? pressAt; bool flicked;
        void ReadInput()
        {
            if (Input.GetKeyDown(KeyCode.RightArrow)) Flick(Dir.Right);
            if (Input.GetKeyDown(KeyCode.UpArrow)) Flick(Dir.Up);
            if (Input.GetKeyDown(KeyCode.LeftArrow)) Flick(Dir.Left);
            if (Input.GetKeyDown(KeyCode.DownArrow)) Flick(Dir.Down);

            Vector2? pos = null; bool down = false, up = false;
            if (Input.touchCount > 0)
            {
                var t = Input.GetTouch(0);
                pos = t.position; down = t.phase == TouchPhase.Began; up = t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled;
            }
            else if (Input.GetMouseButton(0) || Input.GetMouseButtonUp(0))
            {
                pos = Input.mousePosition; down = Input.GetMouseButtonDown(0); up = Input.GetMouseButtonUp(0);
            }
            if (down) { pressAt = pos; flicked = false; }
            if (pressAt.HasValue && pos.HasValue && !flicked)
            {
                var dv = pos.Value - pressAt.Value;
                if (dv.magnitude >= Screen.height * 0.06f)
                {
                    flicked = true;
                    bool onNote = notePlayer && notePlayer.flickNote;
                    if (notePlayer) notePlayer.flickNote = false;
                    if (onNote) Flick(Mathf.Abs(dv.x) > Mathf.Abs(dv.y) ? (dv.x > 0 ? Dir.Right : Dir.Left) : (dv.y > 0 ? Dir.Up : Dir.Down));
                }
            }
            if (up) pressAt = null;
        }
    }
}

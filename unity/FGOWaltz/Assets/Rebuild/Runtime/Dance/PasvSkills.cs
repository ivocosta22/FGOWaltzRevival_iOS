// Passive dress skills during a dance, ported from Dress.Scenes.Dance.PasvSkillManager (ISIL):
//   PasvSkillActivation adds a PasvStack starting at the current frame, lasting
//   BeatToFrame(beat, bpm) frames (PasvSkillOverrideSetting would replace value/beat/charge; no
//   song defines one).
//   PasvSkillUpdate, every frame: a stack is active while start <= frame <= start + frames.
//   GetPercent(TENSION) = 1 + Σ value of active TENSION stacks;
//   GetPercent(PERFECT) = 1 + Σ (value − 1) of active PERFECT stacks with value >= 1.
// Notes take the multipliers when they spawn (NoteBase.BuffTension/BuffPerfect, set in CreateNote).
// Effects: a running skill shows its PasvSkillSetting.effectSettings on the dancer (Ef1010, the step
// sparks of the main dresses' Unison skills), through SkillEffect; they fade when it ends, follow the
// dancer through a Trick and hold while the Master Skill pauses the skills.
using System.Collections.Generic;
using Dress;
using Dress.PasvSkill;
using UnityEngine;

namespace Rebuild.Dance
{
    public class PasvSkills
    {
        class Stack
        {
            public PasvSkillSetting setting;
            public PasvSkillSetting.PasvSkillType type;
            public float value;
            public int start, frames;
            public List<SkillEffect> fx;
        }

        /// The dancer showing now (DanceTricks.Current), for the effects.
        public System.Func<Transform> dancer;
        Transform fxDancer;

        readonly List<Stack> stacks = new List<Stack>();
        readonly int bpm;

        public float TensionPercent { get; private set; } = 1f;
        public float PerfectPercent { get; private set; } = 1f;

        public PasvSkills(int bpm) { this.bpm = bpm; }

        public static PasvSkillSetting.PasvSkillType TypeOf(PasvSkillSetting s) =>
            Rebuild.Data.GameData.Field<PasvSkillSetting.PasvSkillType>(s, "skillType");

        /// Starts a skill; returns its length in frames.
        public int Activate(PasvSkillSetting s, int frame)
        {
            if (!s) return 0;
            var beat = Rebuild.Data.GameData.Field<Dress.Scenes.Dance.Model.Beat>(s, "beat");
            var st = new Stack
            {
                setting = s,
                type = TypeOf(s),
                value = Rebuild.Data.GameData.Field<float>(s, "value"),
                start = frame,
                frames = DressHelper.BeatToFrame(beat != null ? beat.Value : 0f, bpm),
            };
            stacks.Add(st);
            Debug.Log($"[PasvSkills] {Rebuild.Data.GameData.Field<string>(s, "pasvName")} ({st.type} {st.value}) frames {st.start}..{st.start + st.frames}");
            return st.frames;
        }

        // DancePhasePlay.PasvPause/PasvResume (the Master Skill): running skills stop their clock.
        int pausedAt = -1;
        public void Pause(int frame) { if (pausedAt < 0) { pausedAt = frame; PauseEffects(true); } }
        public void Resume(int frame)
        {
            if (pausedAt < 0) return;
            PauseEffects(false);
            int d = frame - pausedAt;
            foreach (var s in stacks) if (s.start + s.frames >= pausedAt) s.start += d;
            pausedAt = -1;
        }

        void PauseEffects(bool on)
        {
            foreach (var s in stacks) if (s.fx != null) foreach (var e in s.fx) if (e) e.Pause(on);
        }

        void UpdateEffects(int frame)
        {
            var d = dancer?.Invoke();
            bool moved = d && d != fxDancer;
            if (d) fxDancer = d;
            foreach (var s in stacks)
            {
                bool on = frame >= s.start && frame <= s.start + s.frames;
                if (on && s.fx == null && fxDancer)
                {
                    s.fx = SkillEffect.SpawnAll(Rebuild.Data.GameData.Field<PasvSkillSetting.PasvEffectSetting[]>(s.setting, "effectSettings"), fxDancer);
                    foreach (var e in s.fx) e.Show();
                    if (s.fx.Count > 0) Debug.Log($"[Skills] {s.setting.name} effects: {string.Join(", ", s.fx.ConvertAll(e => e.name))}");
                }
                else if (s.fx != null && moved) foreach (var e in s.fx) if (e) e.Retarget(fxDancer);
                if (!on && s.fx != null && frame > s.start) { foreach (var e in s.fx) if (e) e.Hide(); s.fx.Clear(); }
            }
        }

        public void Update(int frame)
        {
            if (pausedAt < 0) UpdateEffects(frame);
            if (pausedAt >= 0) { TensionPercent = PerfectPercent = 1f; return; }
            float t = 0, p = 0;
            foreach (var s in stacks)
            {
                if (frame < s.start || frame > s.start + s.frames) continue;
                if (s.type == PasvSkillSetting.PasvSkillType.TENSION) t += s.value;
                else if (s.type == PasvSkillSetting.PasvSkillType.PERFECT && s.value >= 1f) p += s.value - 1f;
            }
            TensionPercent = 1f + t;
            PerfectPercent = 1f + p;
        }

        /// Type of the last active skill (PasvSkillManager.GetLastActivePasvSkill): picks the note art.
        public PasvSkillSetting.PasvSkillType ActiveType(int frame)
        {
            Stack last = null;
            foreach (var s in stacks)
                if (frame >= s.start && frame <= s.start + s.frames && (last == null || s.start >= last.start)) last = s;
            return last?.type ?? PasvSkillSetting.PasvSkillType.NONE;
        }

        /// The types of all active skills, in the order they started (NoteBase.ActiveSkillTypes).
        public List<PasvSkillSetting.PasvSkillType> ActiveTypes(int frame)
        {
            var types = new List<PasvSkillSetting.PasvSkillType>();
            foreach (var s in stacks)
                if (frame >= s.start && frame <= s.start + s.frames) types.Add(s.type);
            return types;
        }

        /// The active skill with the latest start, for the HUD (null when none).
        public PasvSkillSetting Active(int frame)
        {
            Stack last = null;
            foreach (var s in stacks)
                if (frame >= s.start && frame <= s.start + s.frames && (last == null || s.start >= last.start)) last = s;
            return last?.setting;
        }
    }
}

// The Master Skill (DancePhasePlayDressSkill + DressSkillSetting 1..3, from the ISIL and the assets):
//   - Charge: PointUI counts Perfects; the button is ready once triggerPerfectCount have been made
//     since the start or the last use (DancePhasePlayBase.Play: the song's
//     GetDressSkillOverrideTriggerPerfectCount for the character, else DressSkillSetting level 1's
//     count (40), else 30; no song in the data overrides it).
//   - Level: GetDressSkillLevel(Unison level) = the setting whose [minTensionLevel, maxTensionLevel]
//     holds it: Open (Lv 1–2), Turn (Lv 3), Lift (Lv 4+).
//   - Only characters with an AnimationSetting run it (001 Mash, 002 Altria; "001_1010" for that dress).
//   - The skill: a screen cross-fade (dressSkillInCrossFadeFrame, 28) into the skill's timeline
//     (DressSkill<lv>_<chara>: character, camera and master tracks, ~6.8 s) on the song clock; the
//     Master appears as first-person hands (male Ch003_0001, female Ch004_0001 by the profile; the
//     slot order of GetMasterPrefabPath's two literals gives male = Ch003). Its chart
//     (DressSkillNote_*) plays yellow notes, each worth a combo (18/22/28 = the "Max" in the
//     descriptions); the song's own notes meanwhile count as PERFECT and are hidden. Passive skills
//     pause (PasvPause/PasvResume), the HUD hides but for the notes, the Combo row and the pause button
//     (DanceUICanvasController.AlphaChange), the camera follows the skill's camera track with the
//     skill's head-position list, read at the timeline's clip-in (the clips start 4.25-5.25 s into their
//     animation and the lists cover all of it), the Master's hands move by the same correction, the
//     dress skill effects (Ef1007..Ef1009) ride
//     the attach bones from effectDelayFrame for effectPlayFrame frames. Voices: DRESS_SKILL_<lv>_START
//     at the start, _END endVoicePreTime before the end. SE: DRESS_SKILL_BOOT_<lv> on the button.
//     Once the timeline has run in full, a cross-fade (dressSkillOutCrossFadeFrame) returns to the
//     dance, the HUD fading back with it; the cloth skips one frame of swing
//     at each cut (SetSkipSwing).
//   The voices' facial/lip clips play through FaceAnimator (Sound.OnVoice). The skill clip animates the face itself (the phase's facialClip is never set). Not rebuilt: the post-process settings, hard-difficulty charts (hardNoteList is empty in all three).
using System;
using System.Collections;
using System.Collections.Generic;
using Dress.DressSkill;
using Dress.Scenes.Dance;
using Rebuild.Data;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.UI;

namespace Rebuild.Dance
{
    public class DanceMasterSkill : MonoBehaviour
    {
        DressSkillSetting[] settings;
        GameObject[] effectPrefabs;
        NotePlayer np;
        DanceCameraDirector cam;
        DanceTricks tricks;
        DanceTensionUp tensionUp;
        Func<GameObject, (GameObject go, Animator anim)> spawn;
        GameObject masterPrefab;
        public Action<float> setHudAlpha; // DanceHud.SetSkillHudAlpha
        public int songEndFrame;

        int trigger = 30, chargeFrom;
        public bool Running { get; private set; }
        public bool autoUse;   // test hook: use the skill as soon as it is ready

        // running state
        int start, total, clipIn, inFade, outFade, effectDelay, effectPlay, endVoiceFrame, level;
        PlayableDirector director;
        Transform skillLocator;
        DanceHeadPositionList heads;
        GameObject master;
        Vector3 masterBase;
        List<SkillEffect> effects = new List<SkillEffect>();
        bool effectsOn, endVoiceDone, capturing;
        (Vector3, Quaternion)? lastPose;
        string dressId;

        // UI
        Image buttonFill; Text buttonLabel; GameObject button;

        public void Setup(NotePlayer notePlayer, DanceCameraDirector camera, DanceTricks dt, DanceTensionUp tu,
            DressSkillSetting[] table, GameObject[] fx, Func<GameObject, (GameObject, Animator)> spawner, GameObject masterModel, DanceHud hud)
        {
            np = notePlayer; cam = camera; tricks = dt; tensionUp = tu; settings = table; effectPrefabs = fx;
            spawn = spawner; masterPrefab = masterModel;
            var lv1 = Array.Find(settings, s => s && GameData.Field<int>(s, "level") == 1);
            if (lv1) trigger = GameData.Field<int>(lv1, "triggerPerfectCount");
            if (trigger <= 0) trigger = 30;
            // its level's art from the start: the prefab's own is Lv.3's, larger, until the song ran
            if (hud) { MakeButton(hud); UpdateButton(); }
            Debug.Log($"[MasterSkill] trigger {trigger} Perfects, master {(masterPrefab ? masterPrefab.name : "none")}");
        }

        // The original DressSkillButton (Dance.unity, extracted by ContentCatalogBuilder): its Button's image
        // is imageSet[level − 1].EnableSprite / DisabledSprite (ChangeImage, set_Interactable).
        // Assumed: it stays on screen with the disabled art while charging (PointUI counts the Perfects),
        // and its charge particle plays when it becomes usable.
        DanceHud hudRef;
        Button origButton; System.Collections.IList imageSet; ParticleSystem readyFx; bool wasUsable;

        bool MakeOriginalButton(DanceHud hud)
        {
            var prefab = Rebuild.Data.ContentCatalog.I ? Rebuild.Data.ContentCatalog.I.DanceUi("DressSkillButton") : null;
            if (!prefab) return false;
            var go = Instantiate(prefab, hud.Root, false);
            go.name = "DressSkillButton";
            var c = go.GetComponent<Dress.Scenes.Dance.UI.DressSkillButton>();
            origButton = GameData.Field<Button>(c, "button");
            imageSet = GameData.Field<System.Collections.IList>(c, "imageSet");
            if (!origButton) { Destroy(go); return false; }
            foreach (var ps in go.GetComponentsInChildren<ParticleSystem>(true)) { ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); var m = ps.main; m.playOnAwake = false; }
            readyFx = go.GetComponentInChildren<ParticleSystem>(true);
            origButton.onClick.AddListener(TryUse);
            button = go;
            return true;
        }

        void MakeButton(DanceHud hud)
        {
            hudRef = hud;
            if (MakeOriginalButton(hud)) return;
            var group = hud.MakePanel("MasterSkill", new Vector2(1, 0), new Vector2(1, 0), new Vector2(-30, 30), new Vector2(230, 110));
            button = group.gameObject;
            var bg = hud.MakeImage(group, "Bg", Vector2.zero, Vector2.zero, Vector2.zero, new Vector2(230, 110), new Color(0.1f, 0.1f, 0.15f, 0.7f));
            buttonFill = hud.MakeImage(group, "Fill", Vector2.zero, Vector2.zero, Vector2.zero, new Vector2(230, 110), new Color(1f, 0.82f, 0.25f, 0.85f));
            buttonFill.type = Image.Type.Filled; buttonFill.fillMethod = Image.FillMethod.Horizontal;
            buttonFill.raycastTarget = false;
            buttonLabel = hud.MakeLabel(group, "Label", "", 28, TextAnchor.MiddleCenter, Vector2.zero, Vector2.zero, new Vector2(115, 55), new Vector2(230, 110));
            buttonLabel.raycastTarget = false;
            bg.raycastTarget = true;
            var b = group.gameObject.AddComponent<Button>();
            b.targetGraphic = bg;
            b.onClick.AddListener(TryUse);
        }

        static void Stretch(RectTransform r) { r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero; r.pivot = new Vector2(0.5f, 0.5f); }

        int Charge => np.perfects - chargeFrom;
        bool Ready => Charge >= trigger;
        /// PointUI's PerfectCount: Perfects toward the skill, and the target.
        public int ChargeShown => Mathf.Min(Mathf.Max(Charge, 0), trigger);
        public int Trigger => trigger;
        public DressSkillSetting[] Settings => settings;

        DressSkillSetting SettingFor(int unisonLevel)
        {
            foreach (var s in settings)
                if (s && GameData.Field<int>(s, "minTensionLevel") <= unisonLevel && unisonLevel <= GameData.Field<int>(s, "maxTensionLevel")) return s;
            return null;
        }

        // DressSkillSetting.GetTimeline etc.: the dress's own entry ("001_1010") first, then the character's.
        static DressSkillSetting.AnimationSetting AnimFor(DressSkillSetting s, string id)
        {
            var list = GameData.Field<DressSkillSetting.AnimationSetting[]>(s, "animationSettings");
            if (list == null || string.IsNullOrEmpty(id) || id.Length < 5) return null;
            string chara = id.Substring(2, 3), dress = chara + "_" + id.Substring(id.IndexOf('_') + 1);
            return Array.Find(list, a => a.charaNo == dress) ?? Array.Find(list, a => a.charaNo == chara);
        }

        static TextAsset NotesFor(DressSkillSetting s, string id)
        {
            var list = GameData.Field<DressSkillSetting.NoteData[]>(s, "noteList");
            if (list == null || string.IsNullOrEmpty(id) || id.Length < 5) return null;
            string chara = id.Substring(2, 3);
            var n = Array.Find(list, d => GameData.Field<string>(d, "charaNo") == chara);
            return n != null ? GameData.Field<TextAsset>(n, "targetNote") : null;
        }

        bool CanStart(out DressSkillSetting s, out DressSkillSetting.AnimationSetting anim)
        {
            s = null; anim = null;
            if (Running || !Ready || (tensionUp && tensionUp.Running) || (tricks && tricks.IsChanging)) return false;
            s = SettingFor(np.level);
            if (!s) return false;
            anim = AnimFor(s, tricks?.Current?.id);
            if (anim == null || !anim.timeline) return false;
            int frames = Mathf.CeilToInt((float)anim.timeline.duration * 60f);
            return np.CurrentFrame + frames + GameData.Field<int>(anim, "dressSkillOutCrossFadeFrame") < songEndFrame - 30;
        }

        public void TryUse()
        {
            if (hudRef && hudRef.IsPaused) return; // on screen under the pause menu too
            if (!CanStart(out var s, out var anim)) return;
            StartSkill(s, anim);
        }

        void StartSkill(DressSkillSetting s, DressSkillSetting.AnimationSetting anim)
        {
            Running = true;
            start = np.CurrentFrame;
            dressId = tricks?.Current?.id;
            level = GameData.Field<int>(s, "level");
            total = Mathf.CeilToInt((float)anim.timeline.duration * 60f);
            inFade = GameData.Field<int>(anim, "dressSkillInCrossFadeFrame");
            outFade = GameData.Field<int>(anim, "dressSkillOutCrossFadeFrame");
            effectDelay = GameData.Field<int>(anim, "effectDelayFrame");
            effectPlay = GameData.Field<int>(anim, "effectPlayFrame");
            endVoiceFrame = total - Mathf.RoundToInt(GameData.Field<float>(anim, "endVoicePreTime") * 60f);
            heads = anim.headPositionList;
            np.deferTension = true;
            endVoiceDone = false;
            Debug.Log($"[MasterSkill] {GameData.Field<string>(s, "dressSkillName")} (Lv{level}) for {dressId} at frame {start}, {total} frames");

            Rebuild.Audio.Sound.Se(119 + level);                 // INGAME_DRESS_SKILL_BOOT_1..3
            Rebuild.Audio.Sound.Voice(dressId, 1015 + level);    // INGAME_DRESS_SKILL_<lv>_START

            // the skill's notes, on the song clock
            var chart = NotesFor(s, dressId);
            if (chart)
            {
                var notes = DanceChart.Parse(chart.text);
                for (int i = 0; i < notes.Count; i++) { var n = notes[i]; n.frame += start; n.skill = true; notes[i] = n; }
                np.InsertNotes(notes);
                Debug.Log($"[MasterSkill] {notes.Count} notes");
            }
            np.forcePerfectMain = true;
            np.skills?.Pause(start);

            // the timeline: the current dancer, a camera locator, the Master's hands
            if (!director)
            {
                var holder = new GameObject("MasterSkillDirector");
                holder.transform.SetParent(transform, false);
                director = holder.AddComponent<PlayableDirector>();
                director.playOnAwake = false;
                director.timeUpdateMode = DirectorUpdateMode.Manual;
                director.extrapolationMode = DirectorWrapMode.Hold;
                DanceCameraRig.CreateLocatorController("CameraCtrl_MasterSkill", transform, out skillLocator);
            }
            if (!master && masterPrefab) { master = spawn(masterPrefab).go; masterBase = master.transform.position; }
            director.playableAsset = anim.timeline;
            var dancer = tricks.Current.go.GetComponent<Animator>();
            clipIn = 0;
            foreach (var track in anim.timeline.GetOutputTracks())
            {
                switch (track.name)
                {
                    case "character":
                        director.SetGenericBinding(track, dancer);
                        foreach (var clip in track.GetClips()) { clipIn = Mathf.RoundToInt((float)clip.clipIn * 60f); break; }
                        break;
                    case "camera": director.SetGenericBinding(track, skillLocator.parent.GetComponent<Animator>()); break;
                    case "master": director.SetGenericBinding(track, master ? master.GetComponent<Animator>() : null); break;
                }
            }
            director.RebuildGraph();
            // the skill's graph takes the dancer's Animator from the dance timeline, so the face shapes the
            // skill clip doesn't animate kept the dance's last values for the whole skill (a frozen
            // majime/hohoemi_big under the skill's mouth and the voice's lip: the "stuck O" mouth).
            // From zero, the face is the skill clip's and the voice's only; the dance writes it again after.
            foreach (var r in tricks.Current.go.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                if (r.name == "Mesh_Face" && r.sharedMesh)
                    for (int i = 0; i < r.sharedMesh.blendShapeCount; i++) r.SetBlendShapeWeight(i, 0);
            StartCoroutine(CrossFadeThen(inFade / 60f, () =>
            {
                if (master) master.SetActive(true);
                SkipSwing(tricks.Current.go);
                setHudAlpha?.Invoke(0);
            }));
            cam.overridePose = Pose;
            AttachEffects(level, s, anim);
        }

        // The animation setting's effects (Ef1007 Hand_L/R, Ef1008 the index fingers, Ef1009 Bust1End_L/R),
        // through SkillEffect: their StarDust particles were never started before (the prefab's root
        // has no ParticleSystem of its own).
        void AttachEffects(int lv, DressSkillSetting s, DressSkillSetting.AnimationSetting anim)
        {
            foreach (var e in effects) if (e) Destroy(e.gameObject);
            var list = GameData.Field<Dress.PasvSkill.PasvSkillSetting.PasvEffectSetting[]>(anim, "effectSettings");
            effects = SkillEffect.SpawnAll(list, tricks.Current.go.transform);
            Debug.Log($"[MasterSkill] {effects.Count} effects ({(list != null && list.Length > 0 ? list[0].AddressableName : "none")})");
            effectsOn = false;
        }

        static void SkipSwing(GameObject go)
        {
            if (!go) return;
            foreach (var c in go.GetComponentsInChildren<Rebuild.Physics.MeshClothSolver>(true)) c.SetSkipSwing();
            foreach (var c in go.GetComponentsInChildren<Rebuild.Physics.BoneClothSolver>(true)) c.SetSkipSwing();
        }

        /// After the main director: drives the skill timeline over the dancer.
        public void Tick(int frame)
        {
            UpdateButton();
            if (!Running)
            {
                if (autoUse && Ready) TryUse();
                if (Input.GetKeyDown(KeyCode.M)) TryUse();
                return;
            }
            if (finishCut) { Finish(frame); return; }
            int e = frame - start;
            director.time = Mathf.Clamp(e, 0, total) / 60.0;
            director.Evaluate();

            bool fxOn = e >= effectDelay && e < effectDelay + effectPlay;
            if (fxOn != effectsOn)
            {
                effectsOn = fxOn;
                foreach (var fx in effects) { if (!fx) continue; if (fxOn) fx.Show(); else fx.Hide(); }
            }
            if (!endVoiceDone && e >= endVoiceFrame) { endVoiceDone = true; Rebuild.Audio.Sound.Voice(dressId, 1018 + level); } // _END
            if (e >= total && !outStarted)
            {
                outStarted = true;
                StartCoroutine(CrossFadeThen(outFade / 60f, () => { finishCut = true; }));
                StartCoroutine(Fade(0, 1, outFade / 60f));
            }
        }

        bool outStarted, finishCut;

        void Finish(int frame)
        {
            Running = false; outStarted = false; finishCut = false;
            cam.overridePose = null;
            np.forcePerfectMain = false;
            np.autoHitUntil = frame + 60;   // one more second of notes hit for the player
            chargeFrom = np.perfects;        // PointModel.ResetPerfect
            np.ApplyBackTension();          // StoreDressSkillParam: AddTension(BackTension)
            np.skills?.Resume(frame);
            if (master) master.SetActive(false);
            foreach (var fx in effects) if (fx) { if (fx.Shown) fx.Hide(); else Destroy(fx.gameObject); } // a shown one fades out, then goes
            effects.Clear();
            SkipSwing(tricks.Current.go);
            Debug.Log($"[MasterSkill] end at frame {frame}, combo {np.combo}");
        }

        (Vector3, Quaternion)? Pose()
        {
            if (capturing) return lastPose;
            if (!Running || finishCut) return null;
            var pos = skillLocator.position;
            // CalcAdjustHeadPostion with the skill's own head list, on the animation's frame; the
            // Master's hands move by as much (UpdateCameraPosition)
            var adj = HeadAdjust(cam.Frame - start + clipIn);
            pos += adj;
            if (master) master.transform.position = masterBase + adj;
            return lastPose = (pos, skillLocator.rotation);
        }

        Vector3 HeadAdjust(int frame)
        {
            if (!heads || heads.positions == null || heads.positions.Length < 5) return Vector3.zero;
            var a = tricks.Current.go.GetComponent<Animator>();
            var head = a && a.isHuman ? a.GetBoneTransform(HumanBodyBones.Head) : null;
            var root = a && a.isHuman ? a.GetBoneTransform(HumanBodyBones.Hips) : null;
            if (!head || !root) return Vector3.zero;
            int n = heads.positions.Length / 5;
            int hit = Mathf.Clamp(frame, heads.startFrame, heads.startFrame + n - 1);
            int i = (hit - heads.startFrame) * 5;
            var p = heads.positions;
            return new Vector3(root.position.x - p[i + 3], head.position.y - p[i + 1], root.position.z - p[i + 4]);
        }

        void UpdateButton()
        {
            if (!button) return;
            bool can = CanStart(out _, out var anim);
            bool supported = anim != null || AnimFor(SettingFor(np.level) ?? settings[0], tricks?.Current?.id) != null;
            button.SetActive(supported && !Running);
            if (origButton)
            {
                bool usable = Ready && can;
                var set = SettingFor(np.level);
                int idx = set ? Mathf.Clamp(GameData.Field<int>(set, "level") - 1, 0, (imageSet?.Count ?? 1) - 1) : 0;
                if (imageSet != null && imageSet.Count > 0)
                {
                    // the Button's SpriteSwap disabled state would show its default (Lv.3) art: keep it on this level
                    var dis = GameData.Field<Sprite>(imageSet[idx], "DisabledSprite");
                    var st = origButton.spriteState;
                    if (dis && st.disabledSprite != dis) { st.disabledSprite = dis; origButton.spriteState = st; }
                    var sp = GameData.Field<Sprite>(imageSet[idx], usable ? "EnableSprite" : "DisabledSprite");
                    var img = origButton.GetComponent<Image>(); if (sp && img && img.sprite != sp) { img.sprite = sp; FitArt(img); Debug.Log($"[MasterSkill] button {sp.name} (level {np.level}, set {idx}, usable {usable})"); }
                }
                origButton.interactable = usable;
                if (usable && !wasUsable && readyFx) readyFx.Play(true);
                // ready: the sound Android plays (heard as the mission-clear one, SE 123); no telop there
                if (usable && !wasUsable) Rebuild.Audio.Sound.Se(Dress.Core.Sound.SeConstants.INGAME_MISSION_CLEAR_1);
                wasUsable = usable;
                return;
            }
            buttonFill.fillAmount = Mathf.Clamp01(Charge / (float)trigger);
            buttonLabel.text = Ready ? (can ? "MASTER SKILL\n[M]" : "MASTER SKILL") : $"MASTER SKILL\n{Mathf.Min(Charge, trigger)}/{trigger}";
        }

        // The arts are 256x256 filling the button's rect; the export trimmed Lv.1's (210x218) to its visible
        // pixels, which stretched over the rect came out too large: keep its scale and centre.
        Vector2? buttonSize;
        void FitArt(Image img)
        {
            const float Full = 256f, ArtScale = 1.04f; // ArtScale: measured against Android
            var rt = img.rectTransform;
            buttonSize ??= rt.sizeDelta;
            var size = img.sprite.rect.size;
            rt.pivot = new Vector2(img.sprite.pivot.x / size.x, img.sprite.pivot.y / size.y);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = Vector2.Scale(buttonSize.Value, size / Full) * ArtScale;
        }

        // ScreenEffectCrossFade, as in DanceTensionUp: hold the camera until the frame is captured.
        RawImage fadeImage;
        IEnumerator CrossFadeThen(float seconds, Action afterCapture)
        {
            capturing = true;
            yield return new WaitForEndOfFrame();
            var shot = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
            shot.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0, false);
            shot.Apply(false);
            capturing = false;
            afterCapture?.Invoke();
            if (!fadeImage)
            {
                var c = new GameObject("MasterSkillFade").AddComponent<Canvas>();
                c.renderMode = RenderMode.ScreenSpaceOverlay;
                c.sortingOrder = 400;
                c.transform.SetParent(transform, false);
                fadeImage = new GameObject("Shot").AddComponent<RawImage>();
                fadeImage.transform.SetParent(c.transform, false);
                Stretch(fadeImage.rectTransform);
                fadeImage.raycastTarget = false;
            }
            if (fadeImage.texture) Destroy(fadeImage.texture);
            fadeImage.texture = shot;
            fadeImage.enabled = true;
            for (float t = 0; t < seconds; t += Time.deltaTime)
            {
                fadeImage.color = new Color(1, 1, 1, 1 - t / seconds);
                yield return null;
            }
            fadeImage.enabled = false;
        }

        IEnumerator Fade(float from, float to, float seconds)
        {
            for (float t = 0; t < seconds; t += Time.deltaTime) { setHudAlpha?.Invoke(Mathf.Lerp(from, to, t / seconds)); yield return null; }
            setHudAlpha?.Invoke(to);
        }
    }
}

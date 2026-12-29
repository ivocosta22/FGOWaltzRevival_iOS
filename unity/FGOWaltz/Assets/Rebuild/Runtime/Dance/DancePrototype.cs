using System.Linq;
// Milestone-2 prototype: one song in the editor. Loads a stage scene, applies its MapSetting,
// spawns one dancer, plays the song's dance timeline (dance + camera tracks) locked to the song
// audio, and runs the note chart. The song clock is the audio playback time; the original does
// the same (SongPlayer drives a FrameProvider and the timeline is evaluated from that frame).
using System.Collections;
using Dress.Map;
using Dress.Scenes.Dance;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Rebuild.Dance
{
    /// What the menus ask the dance scene to play.
    public static class DanceRequest
    {
        public static int QuestId;
        public static string DressId;
        /// Set for an Exhibition quest: the stage, chart, Watch mode and song version chosen.
        public static Rebuild.Data.Exhibition.Resolved? Exhibition;
        /// Started from the menus: the quest's tutorial pages open once the start scene is up.
        public static bool TutorialPages;
    }

    public class DancePrototype : MonoBehaviour
    {
        [Header("Song")]
        public DanceSetting danceSetting;
        public DanceGlobalSetting globalSetting;   // Assets/GameData/Dress/Dance/Common/DanceGlobalSetting.asset
        public Difficulty difficulty = Difficulty.NORMAL;
        public DanceAnimSetting animSetting;
        public AudioClip song;
        public TextAsset chart;
        [Tooltip("Song time (seconds) to start from; 0 = from the top")]
        public float startTime;

        [Header("Stage and dancer")]
        public string mapScene = "Bnd011";
        public MapSetting mapSetting;
        public GameObject dressPrefab;
        public Vector3 dancerPosition;

        [Header("Notes")]
        public Sprite ringSprite;
        public Sprite orbSprite;
        public Material ringMaterial, orbMaterial;

        PlayableDirector director;
        AudioSource audioSource;
        NotePlayer notePlayer;
        DanceHud danceHud;
        DanceCameraRig rig;
        DanceCameraDirector cameraDirector;
        DanceTensionUp tensionUp;
        DanceMasterSkill masterSkill;

        /// The Unison cut-in hides the notes (their canvas) and the meter's Lv./Unison and Combo rows;
        /// the Perfect row and the pause button stay on screen (Android).
        void SetNotesAlpha(float a)
        {
            if (danceHud) danceHud.SetCutInMeterAlpha(a);
            if (!notePlayer || !notePlayer.CanvasRect) return;
            var c = notePlayer.CanvasRect.GetComponentInParent<Canvas>();
            if (!c) return;
            c = c.rootCanvas;
            var g = c.GetComponent<CanvasGroup>();
            if (!g) g = c.gameObject.AddComponent<CanvasGroup>();
            g.alpha = a;
        }
        Animator dancer;
        bool playing;

        /// Fill the song, stage and dancer from a quest (master data + ContentCatalog).
        public bool ConfigureForQuest(int questId, string dressId = null)
        {
            var q = Rebuild.Data.GameData.Quest(questId);
            var cat = Rebuild.Data.ContentCatalog.I;
            if (q == null || cat == null) { Debug.LogError($"[DancePrototype] quest {questId} not found"); return false; }
            var ex = DanceRequest.Exhibition;
            var song = cat.GetSong((int)q.songId);
            var map = cat.GetMap(ex.HasValue ? ex.Value.mapId : q.mapId) ?? cat.GetMap(q.mapId);
            dressId ??= System.Array.Find(q.actorIds, a => !string.IsNullOrEmpty(a));
            danceSetting = Rebuild.Data.GameData.DanceSettingFor((int)q.songId);
            difficulty = ex.HasValue ? ex.Value.difficulty : q.difficulty;
            if ((int)difficulty >= song.charts.Length || !song.charts[(int)difficulty]) difficulty = q.difficulty;
            watch = ex.HasValue && ex.Value.watch;
            animSetting = dressId.StartsWith("Ch002") && song.animAltria ? song.animAltria : song.anim;
            this.song = ex.HasValue && ex.Value.musicVersion > 1 && song.versions != null && ex.Value.musicVersion - 2 < song.versions.Length && song.versions[ex.Value.musicVersion - 2]
                ? song.versions[ex.Value.musicVersion - 2] : song.clip;
            Debug.Log($"[Dance] audio {(this.song ? this.song.name : "none")} ({(this.song ? this.song.length : 0):F1}s)");
            chart = song.charts[(int)difficulty];
            mapScene = map.scene;
            mapSetting = map.setting;
            dressPrefab = cat.GetDress(dressId);
            globalSetting = cat.globalSetting;
            ringSprite = cat.ringSprite; orbSprite = cat.orbSprite;
            ringMaterial = cat.ringMaterial; orbMaterial = cat.orbMaterial;
            QuestId = questId;
            mainDressId = dressId;
            songEntry = song;
            // the four dress slots: main + Trick subs (QuestData.ActorIdsList or the quest's defaults)
            slotIds = ex.HasValue && ex.Value.actorIds != null ? (string[])ex.Value.actorIds.Clone() : Rebuild.UI.QuestSettingWindow.ActorIds(questId, q);
            slotIds[0] = dressId;
            Debug.Log($"[DancePrototype] quest {questId} '{q.songTitle}': song {(int)q.songId} {q.difficulty}, map {map.scene}, dress {dressId}");
            return true;
        }

        public int QuestId { get; private set; }
        string mainDressId;
        string[] slotIds;
        Rebuild.Data.ContentCatalog.Song songEntry;
        DanceTricks tricks;
        readonly System.Collections.Generic.List<(PlayableDirector dir, GameObject go)> subDirectors = new System.Collections.Generic.List<(PlayableDirector, GameObject)>();
        bool watch; // Exhibition Watch mode: the dance plays itself, nothing is scored

        static int RequestedQuest()
        {
            if (DanceRequest.QuestId > 0) return DanceRequest.QuestId;
            var a = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < a.Length - 1; i++) if (a[i] == "-quest" && int.TryParse(a[i + 1], out var q)) return q;
            return int.TryParse(System.Environment.GetEnvironmentVariable("QUEST"), out var e) ? e : 0;
        }

        IEnumerator Start()
        {
            WallCapture.AttachIfRequested(gameObject);
            int requested = RequestedQuest();
            if (requested > 0) ConfigureForQuest(requested, DanceRequest.DressId);
            // GraphicSetting.SetGraphicQualitySetting: 60 fps with fullFrameRateEnabled (High), else 30
            Rebuild.UI.GraphicsQuality.Apply();
            Rebuild.Audio.Sound.StopBgm(0.3f); // the song takes over
            if (!string.IsNullOrEmpty(mapScene)) yield return Stage.Load(mapScene);
            Stage.Apply(mapSetting, transform);

            var root = transform;
            rig = DanceCameraRig.Create(root);
            var normal = DanceCameraRig.CreateLocatorController("CameraCtrl_Normal", root, out var normalLocator);
            var chain = DanceCameraRig.CreateLocatorController("CameraCtrl_Chain", root, out var chainLocator);
            rig.locator = normalLocator;
            cameraDirector = new DanceCameraDirector(danceSetting, animSetting, watch) { normalLocator = normalLocator, chainLocator = chainLocator };
            rig.pose = cameraDirector.Pose;

            var dancerGo = SpawnDancer(dressPrefab, out dancer);
            if (mapSetting) DropShadow.Create(transform, dancerGo.transform, mapSetting.shadowColor, DropShadowCasters);
            tricks = gameObject.AddComponent<DanceTricks>();
            tricks.dancers[0] = DanceTricks.Prepare(dancerGo, mainDressId);
            cameraDirector.currentDancer = () => tricks.Current?.go;
            // the stage stays sharp through the entrance but the depth of field already runs, at zero
            // strength: its first use built the GPU pipeline there, a ~0.25 s hitch. It shows from the
            // cut to the dance's opening frame (Android: blurred stage at Tap to Start)
            DancePostProcess.DofSuspended = false;
            DancePostProcess.DofWeight = 0f;
            DancePostProcess.Attach(rig.cameras[0], mapSetting, () => tricks.Current?.go ? tricks.Current.go.transform : null);

            director = gameObject.AddComponent<PlayableDirector>();
            director.playOnAwake = false;
            director.timeUpdateMode = DirectorUpdateMode.Manual;
            director.extrapolationMode = DirectorWrapMode.Hold;
            var timeline = animSetting.timeline;
            director.playableAsset = timeline;
            foreach (var track in timeline.GetOutputTracks())
            {
                switch (track.name)
                {
                    case "character": director.SetGenericBinding(track, dancer); break;
                    case "camera": director.SetGenericBinding(track, normal); break;
                    case "camera_chain": director.SetGenericBinding(track, chain); break;
                    default: Debug.Log($"[DancePrototype] timeline track '{track.name}' ({track.GetType().Name}) not bound yet"); break;
                }
            }
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-muteFacial") >= 0)
                foreach (var track in timeline.GetOutputTracks())
                    if (track.name == "facial") { track.muted = true; Debug.Log("[DancePrototype] facial track muted"); }
            director.RebuildGraph();
            tricks.dancers[0].director = director;

            // Trick sub dresses: each dances on its own graph of its timeline (character track only),
            // hidden until a Trick brings it in (the original's actors each have a FrameSubscriber).
            var cat = Rebuild.Data.ContentCatalog.I;
            for (int s = 1; slotIds != null && s < 4 && !watch; s++)
            {
                var id = slotIds[s];
                var prefab = string.IsNullOrEmpty(id) || !cat ? null : cat.GetDress(id);
                if (!prefab) continue;
                var go = SpawnDancer(prefab, out var anim);
                var d = tricks.dancers[s] = DanceTricks.Prepare(go, id);
                var tl = (id.StartsWith("Ch002") && songEntry.animAltria ? songEntry.animAltria : songEntry.anim).timeline;
                var holder = new GameObject("Director_" + id);
                holder.transform.SetParent(transform, false);
                var dir = holder.AddComponent<PlayableDirector>();
                dir.playOnAwake = false;
                dir.timeUpdateMode = DirectorUpdateMode.Manual;
                dir.extrapolationMode = DirectorWrapMode.Hold;
                dir.playableAsset = tl;
                foreach (var track in tl.GetOutputTracks())
                    if (track.name == "character") dir.SetGenericBinding(track, anim);
                dir.RebuildGraph();
                d.director = dir;
                subDirectors.Add((dir, go));
            }

            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.clip = song;
            audioSource.playOnAwake = false;
            audioSource.volume = Rebuild.Data.SaveStore.BgmVolume;

            notePlayer = gameObject.AddComponent<NotePlayer>();
            notePlayer.ringSprite = ringSprite;
            notePlayer.orbSprite = orbSprite;
            notePlayer.ringMaterial = ringMaterial;
            notePlayer.orbMaterial = orbMaterial;
            notePlayer.Setup(DanceChart.Parse(chart.text), danceSetting, globalSetting, difficulty);
            notePlayer.skills = new PasvSkills(danceSetting.bpm);
            var ncat = Rebuild.Data.ContentCatalog.I;
            if (ncat && ncat.hitEffects != null && ncat.hitEffects.Length > 0)
            {
                notePlayer.ringSpriteTension = ncat.ringSpriteTension; notePlayer.orbSpriteTension = ncat.orbSpriteTension;
                notePlayer.ringSpritePerfect = ncat.ringSpritePerfect; notePlayer.orbSpritePerfect = ncat.orbSpritePerfect;
                notePlayer.effects = NoteEffects.Create(notePlayer.CanvasRect, ncat.hitEffects, ncat.scoreEffectPerfect, ncat.scoreEffectGreat);
                notePlayer.effects.ratioPrefab = ncat.DanceUi("ScoreEffect_TensionRatio");
            }
            // The main dress's skill (PasvSkill tensionUpSkillId + 0) starts after every Unison
            // level-up (DancePhasePlay.PlayLoop -> TentionUpSkillActive once the TensionUp scene ends).
            var mainChar = string.IsNullOrEmpty(mainDressId) ? null : Rebuild.Data.GameData.Character(mainDressId);
            var mainSkill = mainChar ? Rebuild.Data.GameData.PasvSkill(Rebuild.Data.GameData.Field<int>(mainChar, "tensionUpSkillId")) : null;
            // Level-up: the TensionUp cut-in, then (DancePhasePlay.PlayLoop -> TentionUpSkillActive) the main skill
            tensionUp = gameObject.AddComponent<DanceTensionUp>();
            tensionUp.Setup(danceSetting, cameraDirector, ncat ? ncat.tensionUpEffects : null, transform);
            tensionUp.currentDressId = () => tricks.Current?.id;
            tensionUp.globalSetting = globalSetting;
            tensionUp.setUiAlpha = SetNotesAlpha;
            tensionUp.onBegin = () => tricks.Current?.go?.GetComponent<FaceAnimator>()?.PlayScene(animSetting.tensionUpSceneFacial, notePlayer.CurrentFrame / 60f); // FrameToTime
            tensionUp.onEnd = () =>
            {
                foreach (var d in tricks.dancers) d?.go?.GetComponent<FaceAnimator>()?.PlayScene(null);
                if (mainSkill) Rebuild.Audio.Sound.Se(Dress.Core.Sound.SeConstants.INGAME_PASV_SKILL_BOOT);
                notePlayer.skills.Activate(mainSkill, notePlayer.CurrentFrame);
                if (mainSkill && danceHud) danceHud.ShowTelop("PasvSkillTelop", 1); // TentionUpSkillActive: PERFECT
                // not in the original: as after the Master Skill, one more second of notes is hit for
                // the player while the notes come back
                notePlayer.autoHitUntil = notePlayer.CurrentFrame + 60;
            };
            notePlayer.OnLevelUp = lv =>
            {
                Debug.Log($"[Dance] Unison Lv {lv} at frame {notePlayer.CurrentFrame}");
                if (System.Environment.GetEnvironmentVariable("NO_CUTIN") == "1")
                {
                    Rebuild.Audio.Sound.Se(Dress.Core.Sound.SeConstants.INGAME_LEVELUP);
                    if (danceHud) danceHud.ShowTelop("TensionLevelUpTelop"); // assumed: the telop stands in for the skipped scene
                    tensionUp.onEnd();
                }
                else tensionUp.Begin(lv, notePlayer.CurrentFrame);
            };

            // Dance HUD: tension bar, mission gauges, pause
            if (QuestId > 0)
            {
                danceHud = gameObject.AddComponent<DanceHud>();
                danceHud.Setup(notePlayer, Rebuild.Data.GameData.Quest(QuestId), notePlayer.uiCamera);
                danceHud.SetAudio(audioSource);
                notePlayer.hud = danceHud;
                // the dance scene has no EventSystem of its own: without one no button gets a click
                // (pause, Settings, the "i"s) and Tap to Start takes every tap
                Rebuild.UI.UIUtil.EnsureEventSystem();
                // Hide the old plain text HUD
                notePlayer.HideOldText();
            }

            var mainTensionUpId = mainChar ? Rebuild.Data.GameData.Field<int>(mainChar, "tensionUpSkillId") : 0;
            tricks.Setup(notePlayer, notePlayer.skills, mainTensionUpId, globalSetting, watch ? null : danceHud);
            notePlayer.skills.dancer = () => tricks.Current?.go ? tricks.Current.go.transform : null;
            // one scene at a time: the level-up waits for a dress change or the Master Skill; flicks and
            // the change back wait for the level-up and the Master Skill
            tensionUp.blocked = () => (masterSkill && masterSkill.Running) || tricks.IsChanging;
            tricks.blocked = () => (masterSkill && masterSkill.Running) || tensionUp.Running;
            tricks.autoTrick = System.Environment.GetEnvironmentVariable("AUTOTRICK") == "1";
            notePlayer.tricks = tricks;

            if (danceHud && QuestId == Rebuild.Data.GameData.TutorialQuestId) danceHud.TutorialMode();
            // Master Skill (not in Watch mode): DancePhasePlayDressSkill.Initialize switches on
            // GetTutorialDanceStep and sets DressSkillPause for classes 0 (How to Play) and 1
            // (clear conditions), so the tutorial dance and Personal Training, replays included,
            // have no button and no charge counter until the Master Skill stage (class 2)
            bool skillUnlocked = Rebuild.UI.MenuFlow.TutorialDanceClass(QuestId) >= 2;
            if (!watch && skillUnlocked && QuestId != Rebuild.Data.GameData.TutorialQuestId && ncat && ncat.dressSkills != null)
            {
                notePlayer.ringSpriteSkill = ncat.ringSpriteSkill; notePlayer.orbSpriteSkill = ncat.orbSpriteSkill;
                if (notePlayer.effects) { notePlayer.effects.skillHit = ncat.skillHitEffect; notePlayer.effects.skillHitScreen = ncat.skillHitScreenEffect; notePlayer.effects.comboText = ncat.skillComboText; }
                bool female = Rebuild.Data.SaveStore.Profile.Gender == 1;
                masterSkill = gameObject.AddComponent<DanceMasterSkill>();
                masterSkill.songEndFrame = Mathf.FloorToInt(song.length * 60f);
                masterSkill.setHudAlpha = a => { if (danceHud) danceHud.SetSkillHudAlpha(a); };
                masterSkill.Setup(notePlayer, cameraDirector, tricks, tensionUp, ncat.dressSkills, ncat.dressSkillEffects,
                    p => { var g = SpawnDancer(p, out var an); g.SetActive(false); return (g, an); },
                    ncat.GetDress(female ? "Ch004_0001" : "Ch003_0001"), danceHud);

                masterSkill.autoUse = System.Environment.GetEnvironmentVariable("AUTOSKILL") == "1";
                var ms = masterSkill;
                danceHud.skillCharge = () => (ms.ChargeShown, ms.Trigger);
            }
            if (danceHud)
            {
                var np = notePlayer; var tr = tricks; var msk = masterSkill;
                danceHud.SetInfoContext(new InfoPanelView.Context
                {
                    mainDressId = mainDressId,
                    mainSkill = mainSkill,
                    trickSlot = s => (tr.dancers[s]?.id, tr.SlotSkill(s)),
                    masterLevels = msk ? msk.Settings : null,
                    masterTrigger = msk ? msk.Trigger : 0,
                    liveValue = t => t == Dress.Core.Data.MissionType.Tension ? danceHud.Level
                        : t == Dress.Core.Data.MissionType.Perfect ? np.perfects : np.maxCombo,
                    tutorialClass = Rebuild.UI.MenuFlow.TutorialDanceClass(QuestId),
                    liveTension = () => np.tension,
                });
            }

            Rebuild.Extensions.RaiseDanceReady(this, rig, dancerGo.transform);
            Rebuild.UI.SettingsScreen.VoiceDress = mainDressId;   // the VOICE preview line is the lead's

            // The dance and the song both start at the song's danceStartFrame, past the drum count-in
            // (PlayStartWait: FrameProvider.SetFrame; InitializeSongPreload: CriAtomExPlayer.SetStartTime)
            bool fromTop = startTime <= 0.01f;
            if (fromTop) startTime = danceSetting.danceStartFrame / DanceChart.FramesPerSecond;
            if (float.TryParse(System.Environment.GetEnvironmentVariable("START_AT"), out var startAt)) { startTime = startAt; fromTop = startAt <= 0.01f; }
            if (System.Environment.GetEnvironmentVariable("AUTOPLAY") == "1" || watch) notePlayer.autoTapOffset = 0;
            notePlayer.autoScreenTap = System.Environment.GetEnvironmentVariable("AUTOSCREEN") == "1";
            if (watch) notePlayer.HideHud();
            yield return null;
            // the stage and dancer are ready; with a start scene the cover lifts on its close-up
            bool coverByScene = false;
            // Tap to Start (DancePhaseStart); AUTOPLAY, Watch and NO_START=1 skip it
            string sceneEnv = System.Environment.GetEnvironmentVariable("START_SCENE");
            bool forceScene = sceneEnv == "1";
            if (danceHud && !watch && (forceScene || notePlayer.autoTapOffset == null) && System.Environment.GetEnvironmentVariable("NO_START") != "1")
            {
                // seek the song now, under the loading cover: seeking a compressed song decodes up to
                // there, a ~0.3 s hitch if done as the dance begins
                yield return PrimeSong();
                void PoseDance()
                {
                    director.time = startTime; director.Evaluate();
                    Stage.UpdateTime(startTime);
                    cameraDirector.Tick(Mathf.FloorToInt(startTime * DanceChart.FramesPerSecond), notePlayer.level, notePlayer.tension);
                    DancePostProcess.DofWeight = 1f;
                    holdOpening = true;
                    StartCoroutine(HoldOpeningFrame());
                }
                // the start scene (entry, camera, the Master's hands) when the song starts from the top
                DanceStartScene scene = null;
                danceHud.BeforeSong = true;
                danceHud.SetHudVisible(false);   // DancePhaseStart.Initialize: the UI canvas is at alpha 0
                danceHud.SetPauseButtonVisible(false);   // Android: no pause button before the song
                if (sceneEnv != "0" && fromTop)
                {
                    // test env: START_MASTER=0|1 shows the male or female hands
                    bool female = (System.Environment.GetEnvironmentVariable("START_MASTER") ?? $"{Rebuild.Data.SaveStore.Profile.Gender}") == "1";
                    scene = DanceStartScene.Create(this, mainDressId, dancerGo, cameraDirector,
                        p => SpawnDancer(p, out _), ncat ? ncat.GetDress(female ? "Ch004_0001" : "Ch003_0001") : null);
                }
                // the start line plays over the entry (its subtitles show from the first frames)
                var (startVoice, goVoice) = StartVoices();
                Rebuild.Audio.Sound.Voice(mainDressId, startVoice);
                // PlayStartEnter -> PlayStartWait, the same in every quest: once the entrance reaches its
                // button frame the screen cross-fades to the dance's opening frame, where she idles
                // through the How to Play pages (if any) and Tap to Start
                if (scene)
                {
                    coverByScene = true;
                    Stage.UpdateTime(0);
                    StartCoroutine(RevealEntrance(scene));
                    yield return scene.Enter();
                    yield return scene.CutToDance(PoseDance);
                }
                else { Rebuild.UI.LoadingScreen.Hide(); PoseDance(); }
                if (DanceRequest.TutorialPages)
                {
                    DanceRequest.TutorialPages = false;
                    yield return Rebuild.UI.MenuFlow.TutorialPagesFor(QuestId, null);
                }
                StartCoroutine(danceHud.FadeInHud());
                yield return danceHud.WaitForStart(forceScene ? 1f : -1f);
                // PlayBridge: her line is heard out over the same idle pose, the idle sway fades, and only
                // then do the dance and the song start, from the very frame she holds
                if (scene) scene.StopBlinking();
                Rebuild.Audio.Sound.Voice(mainDressId, goVoice);
                yield return null;
                for (float vt = 0; Rebuild.Audio.Sound.VoicePlaying && vt < 15f; vt += Time.deltaTime) yield return null;
                if (scene) { yield return scene.FadeIdle(); scene.EndHold(); }
                holdOpening = false;
            }
            if (!coverByScene) Rebuild.UI.LoadingScreen.Hide();
            DancePostProcess.DofSuspended = false;
            DancePostProcess.DofWeight = 1f;
            if (primed) audioSource.UnPause();   // already at startTime: no seek now
            // not primed, or an audio route change (headphones) stopped the paused song meanwhile
            if (!audioSource.isPlaying) { audioSource.time = startTime; audioSource.Play(); }
            primed = false;
            if (danceHud) { danceHud.BeforeSong = false; danceHud.SetPauseButtonVisible(true); }
            playing = true;
            RuntimeCapture.AttachIfRequested(this);
        }

        // DancePhaseStartStep(.Tutorial1).PlayStartVoice: a line while the start scene waits for the
        // tap (INGAME_START_n) and one on the tap (INGAME_START_TO_PLAY_n). The ISIL picks the
        // special pairs by string/int comparisons that were not fully traced; the cases below follow
        // what the lines say: the tutorial (4), the Epilogue (5), the birthday quest (6),
        // Altria (7); otherwise one of 1029-1031, then one of 1032-1034.
        // after the cut to the dance's opening frame: the paused timeline is evaluated every frame so its
        // face (her smile) holds once the start line's facial clip has ended
        bool holdOpening;
        System.Collections.IEnumerator HoldOpeningFrame()
        {
            while (holdOpening && !playing)
            {
                director.time = startTime; director.Evaluate();
                yield return null;
            }
        }

        System.Collections.IEnumerator RevealEntrance(DanceStartScene scene)
        {
            for (float t = 0; scene && scene.Frame < DanceStartScene.RevealFrame && t < 6f; t += Time.deltaTime) yield return null;
            Rebuild.UI.LoadingScreen.Hide(0.25f, 0f);
        }

        bool primed;
        /// Plays the song muted up to startTime and pauses it there (the decode is done ahead).
        System.Collections.IEnumerator PrimeSong()
        {
            if (startTime < 0.3f) yield break;
            float vol = audioSource.volume;
            audioSource.volume = 0;
            audioSource.time = startTime - 0.2f;
            audioSource.Play();
            // never paused early: the count-in's last drum rings out just before the start frame
            for (float t = 0; audioSource.time < startTime && t < 2f; t += Time.unscaledDeltaTime) yield return null;
            audioSource.Pause();
            audioSource.volume = vol;
            primed = audioSource.time >= startTime;
            if (primed) startTime = audioSource.time;   // at most a few frames on: pose her exactly there
            Debug.Log($"[Dance] song primed at {startTime:F3} s (start frame {danceSetting.danceStartFrame}, {(primed ? "ok" : "failed")})");
        }

        (int start, int go) StartVoices()
        {
            if (QuestId == Rebuild.Data.GameData.TutorialQuestId) return (1035, 1036);
            if (!string.IsNullOrEmpty(mainDressId) && mainDressId.StartsWith("Ch002")) return (1042, 1043);
            if (QuestId == Rebuild.Data.GameData.BirthdayQuestId) return (1040, 1041);
            if (QuestId == Rebuild.Data.GameData.EpilogueQuestId) return (1038, 1039);
            return (1029 + Random.Range(0, 3), 1032 + Random.Range(0, 3));
        }

        Transform shadowHead;
        // CameraWorker.LateUpdate -> UpdateShadowDistance(the camera's distance to the dancer)
        void UpdateShadowDistance()
        {
            var c = rig != null && rig.cameras != null && rig.cameras.Length > 0 ? rig.cameras[0] : null;
            if (!c || !dancer) return;
            if (!shadowHead) shadowHead = dancer.isHuman ? dancer.GetBoneTransform(HumanBodyBones.Head) : dancer.transform;
            if (shadowHead) Rebuild.UI.GraphicsQuality.UpdateShadowDistance(Vector3.Distance(c.transform.position, shadowHead.position));
        }

        // MobileFastShadow.LayerCaster (layers 9, 15-20) plus our dancer layer
        public const int DropShadowCasters = 2064896 | DancePostProcess.DancerMask;

        GameObject SpawnDancer(GameObject prefab, out Animator anim)
        {
            // DanceSetting.ReadSettingsInitialization: the actor goes under a new holder whose localPosition is
            // (0, CharacterSetting.ShoeOffset, 0): the dress's shoes lift it (Lost Moonlight 0.03 m). Without it
            // the feet sank into the floor and Ef1010's toe emitters started below their collision planes.
            var cs = Rebuild.Data.GameData.Character(prefab.name);
            float shoe = cs ? Rebuild.Data.GameData.Field<float>(cs, "shoeOffset") : 0f;
            SkillEffect.FloorY = dancerPosition.y;
            var go = Instantiate(prefab, dancerPosition + Vector3.up * shoe, Quaternion.identity);
            anim = go.GetComponent<Animator>();
            anim.applyRootMotion = false;
            anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            // The dress prefab's own controller ("Chara", idle poses) would update after the
            // manually evaluated timeline every frame and overwrite the dance; the timeline drives
            // the dancer alone while the song plays.
            anim.runtimeAnimatorController = null;
            if (Stage.ClothEnabled)
            {
                Rebuild.Physics.MeshClothSolver.AttachAll(go); // skirt (MagicaMeshCloth replacement)
                Rebuild.Physics.BoneClothSolver.AttachAll(go); // hair, ribbons, stole, bust
            }
            DancePostProcess.MarkDancer(go);
            FaceAnimator.Attach(go, prefab.name);
            return go;
        }

        public float SongTime => playing && audioSource.isPlaying
            ? clock
            : (playing ? song.length : startTime);

        // The audio position advances in DSP-buffer steps (2048 samples on iOS, ~43 ms), so several
        // frames can read the same value. Extrapolate from the moment it last changed.
        float clock, lastRaw = -1f;
        double rawChangedAt;

        void UpdateClock()
        {
            float raw = audioSource.timeSamples / (float)song.frequency;
            double now = Time.realtimeSinceStartupAsDouble;
            if (raw != lastRaw) { lastRaw = raw; rawChangedAt = now; }
            float t = raw + (float)System.Math.Min(now - rawChangedAt, 0.1);
            // advance by the frame time and ease toward the audio position: holding the clock whenever the
            // audio read lands behind the extrapolation (the old monotonic max) froze the body for a frame
            // now and then, and the cloth amplified it (stutter on device)
            if (!audioSource.isPlaying) { clock = t; return; }
            float predicted = clock + Time.unscaledDeltaTime;
            float err = t - predicted;
            clock = Mathf.Abs(err) > 0.2f ? t : predicted + err * 0.1f;
        }

        bool finished;
        public bool IsFinished => finished;

        // Song over: rank the play against the quest's missions, save it, show the RESULT dialog.
        // The tutorial quest (DancePhaseResult.PlayResultTutorial in the original) skips the result
        // screen entirely — it just records the clear and returns to the menus.
        void Finish()
        {
            finished = true;
            Debug.Log($"[Dance] song over (quest {QuestId})");
            if (QuestId <= 0) return;
            notePlayer.HideHud();
            bool exhibition = DanceRequest.Exhibition.HasValue;
            if (watch)
            {
                // Watch: no rank or missions, but the first-play rewards of the chosen options are paid
                var paid = Rebuild.Data.Exhibition.FirstPlay(QuestId, pay: true);
                Debug.Log($"[Result] quest {QuestId}: Watch mode, first play DP: {string.Join(", ", paid.ConvertAll(p => $"{p.what} +{p.dp}"))}");
                var resultWatch = Rebuild.Data.ContentCatalog.I.resultWatchPrefab;
                if (resultWatch) Rebuild.UI.ResultScreen.ShowWatch(resultWatch, paid, Rebuild.Data.SaveStore.User.DP, () => OnResultNext?.Invoke());
                else StartCoroutine(TutorialEnd());
                return;
            }
            var quest = Rebuild.Data.GameData.Quest(QuestId);
            var stats = new Rebuild.Data.PlayStats { tension = notePlayer.tension, perfects = notePlayer.perfects, maxCombo = notePlayer.maxCombo };
            var state = Rebuild.Data.SaveStore.QuestState(QuestId);
            bool clearedBefore = state.Status == Dress.Core.Data.QuestStatus.Cleared;
            var before = state.MissionAchievement != null ? (int[])state.MissionAchievement.Clone() : null;
            // test env: RESULT_FRESH=1 shows the result as a first play (every best new)
            if (System.Environment.GetEnvironmentVariable("RESULT_FRESH") == "1") before = null;
            var outcome = Rebuild.Data.QuestRules.Evaluate(quest, stats);
            // the tutorial dance can't be failed (it has no result screen): as on Android, a
            // run with no notes hit still goes on to the story and Home instead of starting over
            if (QuestId == Rebuild.Data.GameData.TutorialQuestId && !outcome.Cleared) outcome.rank = 2;
            if (exhibition)
            {
                outcome.dp.AddRange(Rebuild.Data.Exhibition.FirstPlay(QuestId, pay: false));
                Debug.Log($"[Result] quest {QuestId}: DP {string.Join(", ", outcome.dp.ConvertAll(p => $"{p.what} +{p.dp}"))}");
            }
            // test env: NO_RECORD=1 leaves the save as it was (device result checks)
            bool record = System.Environment.GetEnvironmentVariable("NO_RECORD") != "1";
            if (record) Rebuild.Data.QuestRules.Record(QuestId, outcome, stats);
            if (outcome.Cleared && !clearedBefore && quest.clearScenarioId > 0) Rebuild.UI.MenuFlow.PendingScenario = quest.clearScenarioId;
            // QuestSettingScene.GetDanceSceneParameter: after the Epilogue quest the next scene is EndRoll
            if (QuestId == Rebuild.Data.GameData.EpilogueQuestId) Rebuild.UI.MenuFlow.PendingEndRoll = true;
            // Step4_2 / Step5_2 are in-dance hints of the Master Skill and Trick buttons (milestone 5);
            // until those exist, the dance that showed their pages records them when it ends.
            var user = Rebuild.Data.SaveStore.User;
            if (user.tutorialStep == Dress.Scenes.Tutorial.TutorialConstants.Step4_1_4) user.tutorialStep = Dress.Scenes.Tutorial.TutorialConstants.Step4_2;
            else if (user.tutorialStep == Dress.Scenes.Tutorial.TutorialConstants.Step5_1_4) user.tutorialStep = Dress.Scenes.Tutorial.TutorialConstants.Step5_2;
            if (record) Rebuild.Data.SaveStore.SaveAll();
            if (QuestId == Rebuild.Data.GameData.TutorialQuestId)
            {
                Debug.Log($"[Result] tutorial quest {QuestId}: skip result screen");
                // test runs that wait for the result ("end" capture) have nothing left to see: quit
                if ((System.Environment.GetEnvironmentVariable("CAPTURE_TIMES") ?? "").Split(',').Contains("end")) { Application.Quit(); return; }
                StartCoroutine(TutorialEnd());
                return;
            }
            Rebuild.UI.ResultScreen.VoiceDress = tricks.Current?.id ?? mainDressId;
            Rebuild.UI.ResultScreen.Show(Rebuild.Data.ContentCatalog.I.resultPrefab, quest, stats, outcome, before,
                Rebuild.Data.SaveStore.User.DP + (record ? 0 : outcome.TotalDP), () => OnResultNext?.Invoke());
        }

        IEnumerator TutorialEnd()
        {
            if (QuestId == Rebuild.Data.GameData.TutorialQuestId && !watch && Rebuild.Data.ContentCatalog.I.tutorialResult)
            {
                yield return new WaitForSeconds(0.5f);
                playing = false; // the close-up's timeline drives the dancer now
                yield return TutorialResultScene.Play(this, mainDressId, dancer.gameObject, cameraDirector);
                // as on the original: a fade to black, then the story text fades in (ScenarioScreen)
                yield return Rebuild.UI.ScreenFader.ToBlack(0.5f);
            }
            else yield return new WaitForSeconds(1f);
            OnResultNext?.Invoke();
        }

        // A source that says it plays while its position stands still would hold the dancer on one pose
        // and the result would never come (suspected once on the phone, at the song's end). Near the
        // end it is stopped, which finishes the dance; earlier it is restarted where it stood.
        int stallSamples = -1;
        float stalledFor;
        void WatchAudioStall()
        {
            int s = audioSource.timeSamples;
            if (s != stallSamples) { stallSamples = s; stalledFor = 0; return; }
            stalledFor += Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            if (stalledFor < 1f) return;
            float at = audioSource.time;
            Debug.LogWarning($"[Dance] audio stalled at {at:F2}s of {song.length:F2}s");
            stalledFor = 0;
            if (at >= song.length - 1f) audioSource.Stop();
            else { audioSource.Stop(); audioSource.time = at; audioSource.Play(); }
        }

        /// The song is running: not the start scene, the pause menu or the results.
        public bool SongPlaying => playing && audioSource && audioSource.isPlaying;

        /// Set by the menu flow: where to go after the RESULT dialog.
        public static System.Action OnResultNext;

        void Update()
        {
            Rebuild.UI.GestureEffect.Suppressed = playing && !(danceHud && danceHud.IsPaused);
            if (!playing) return;
            if (danceHud && danceHud.IsPaused) return;
            if (!finished && audioSource.isPlaying) WatchAudioStall();
            if (!finished && !audioSource.isPlaying && SongTime >= song.length - 0.1f) Finish();
            if (audioSource.isPlaying) UpdateClock();
            float t = SongTime;
            director.time = t;
            director.Evaluate();
            foreach (var (dir, go) in subDirectors)
            {
                dir.time = t;
                if (go.activeSelf) dir.Evaluate(); // hidden sub dresses are posed when a Trick shows them
            }
            Stage.UpdateTime(t);
            UpdateShadowDistance();
            notePlayer.Tick(t * DanceChart.FramesPerSecond);
            tricks.Tick(notePlayer.CurrentFrame);
            if (tensionUp) { tensionUp.Tick(notePlayer.CurrentFrame); notePlayer.forcePerfect = tensionUp.Running; }
            if (masterSkill) masterSkill.Tick(notePlayer.CurrentFrame);
            cameraDirector.Tick(notePlayer.CurrentFrame, notePlayer.level, notePlayer.tension);
            if (!danceHud && Input.GetKeyDown(KeyCode.P)) { if (audioSource.isPlaying) audioSource.Pause(); else audioSource.UnPause(); }
        }
    }
}

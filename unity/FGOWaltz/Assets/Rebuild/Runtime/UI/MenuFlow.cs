// The game's front end, in Rebuild/Scenes/Menu (build index 0):
//   Title (the original Title scene, "Touch Screen") -> Home -> Promenade -> start dialog ->
//   the dance scene (DancePrototype) -> RESULT -> Next -> back here, on the quest's setlist.
// First run: Title -> Master profile (ProfileSetup) -> the tutorial quest (scenario 1, How to
// Play pages, dance) -> scenario 2 -> Home. UserSaveData.tutorialStep records the pages seen.
// Testing without input (simulator):
//   QUEST=<id>          go straight to the dance, as before
//   MENU_SCRIPT=<steps> run steps separated by ';': tap (leave the title), wait:<s>, cap:<name>
//                       (writes menu_<name>.png to Documents), menu, settings, profile, promenade, home / dance / camera (the bar's buttons),
//                       howto (the information button), news, setprofile (in Settings), skill:<n> (in the profile),
//                       setlist:<id>, quest:<id> (opens its dialog), info:<id> (quest info), ex (Exhibition), exquest:<id>,
//                       exsel:<factor> (tap an option), change:<slot>, dress:<id>, ok (dialog's right button), start, back (closes quest info first), scenario:<id>,
//                       favorite (Settings > Change Favorite Dress), random (its random toggle)
//   SCENARIO_AUTO=1     story text advances by itself (PROFILE_AUTO, TUTORIAL_AUTO likewise)
//   TUTORIAL_STEP=<n>   set UserSaveData.tutorialStep at launch (an existing save only)
//   MENU_RETURN_CAP=1   capture menu_return.png after coming back from a dance
//   MENU_RETURN_SCRIPT=<steps> MENU_SCRIPT steps to run when a dance comes back to the Promenade
//   CLEAR_PROMENADE=1   test: mark every Promenade quest cleared (opens the Exhibition)
//   UNCLEAR_QUEST=<id>  test: undo a quest's first clear, missions and rank (and the setlists it unlocked)
//   QUEST_RETURN=1      with QUEST: come back as from a first clear (its closing story, the next setlist opening)
//   RELOCK_SETLIST=<id> test: close a setlist with nothing cleared, so the next Promenade visit opens it again
//   ADD_DP=<n>          test: add DP at launch
//   ENDROLL=1           test: play the credits before Home (ENDROLL_FAST=<x> speeds them up); ENDROLL=story: after
//                       the Epilogue's closing story, as the quest does
//   EX_ATTENTION=1      test: show the "cleared all of Promenade" window again (no DP, nothing saved)
//   BIRTHDAY=1          test: today is the master's birthday
//   EX_UNLOCK_ALL=<ids> test: every option of these Exhibition quests unlocked (no DP spent)
//   ("ok" also closes the unlock dialogs and the completion reward window)
//   (with the dance's CAPTURE_TIMES=end, AUTO_NEXT=1 presses Next after the result capture)
using System;
using System.Collections;
using System.IO;
using Dress.Core.Data;
using Dress.Scenes.Tutorial;
using Rebuild.Dance;
using Rebuild.Data;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Rebuild.UI
{
    public class MenuFlow : MonoBehaviour
    {
        public const string MenuScene = "Menu", DanceScene = "DancePrototype";

        static bool questEnvUsed, scriptUsed, titleShown, endRollEnvUsed;
        static SetListId? returnTo;      // reopen this setlist after a dance
        /// A scenario to play when the menus come back (a quest's clearScenarioId after its first clear).
        public static int PendingScenario;
        /// The credits (EndRoll scene) play when the menus come back: after the Epilogue quest.
        public static bool PendingEndRoll;

        HomeScreen home;
        PromenadeScreen promenade;
        ExhibitionScreen exhibition;

        // Every Promenade quest cleared, first time at Home: the all-clear reward
        // (ReleaseMasterData.danceProgramAllClearReward) and homeSceneStrings[2]; the Ex button
        // gets its badge (UserSaveData.attentionExihibitonOpened / newExButton). The original shows
        // this from the async HomeSceneController.OnCreateScene (no ISIL), so the order is assumed.
        IEnumerator ExhibitionAttention()
        {
            var user = SaveStore.User;
            bool test = Environment.GetEnvironmentVariable("EX_ATTENTION") == "1" && !attentionTested;
            if (!Progress.ExhibitionActive || (user.attentionExihibitonOpened && !test)) yield break;
            if (test) { attentionTested = true; user.effExButton = true; yield return ExhibitionWindow(); yield break; }
            user.attentionExihibitonOpened = true;
            user.newExButton = true;
            user.effExButton = true;
            user.DP += GameData.DanceProgramAllClearReward;
            Progress.InitializeExhibitionQuests();
            SaveStore.SaveAll();
            Debug.Log($"[Menu] Promenade all clear: +{GameData.DanceProgramAllClearReward} DP, Exhibition open");
            yield return ExhibitionWindow();
        }

        static bool attentionTested;

        IEnumerator ExhibitionWindow()
        {
            // Android: Home fades in first, then the window opens over the blurred, paused world
            while (LoadingScreen.Visible || ScreenFader.Black) yield return null;
            var strings = GameData.HomeSceneStrings;
            bool shown = false;
            ConfirmWindow.Show(transform, strings.Length > 2 ? strings[2] : "Exhibition unlocked", "Close", null, _ => shown = true);
            if (Environment.GetEnvironmentVariable("MENU_RETURN_CAP") == "1") StartCoroutine(RunScript("wait:1;cap:allclear"));
            while (!shown) yield return null;
            home.SendMessage("RefreshMenuBar");
        }
        bool titleDone;
        int pendingQuest;

        /// Rebuilds Home (HomeSceneController after a favourite-dress change: ChangeSceneAndForget).
        public static void ReloadHome() { LoadingScreen.Show(0); SceneManager.LoadScene(MenuScene); }

        /// Settings > Return to Title.
        public static void ReturnToTitle() { titleShown = false; SceneManager.LoadScene(MenuScene); }

        IEnumerator Start()
        {
            GraphicsQuality.Apply(); // the frame rate, resolution and shadows of the Graphics setting
            DancePrototype.OnResultNext = () => { LoadingScreen.Show(0); SceneManager.LoadScene(MenuScene); };

            if (!questEnvUsed)
            {
                questEnvUsed = true;
                if (int.TryParse(Environment.GetEnvironmentVariable("QUEST"), out var q) && q > 0)
                {
                    DanceRequest.QuestId = q; DanceRequest.DressId = null;
                    var tq = GameData.Quest(q);
                    if (Environment.GetEnvironmentVariable("QUEST_RETURN") == "1" && tq != null && SaveStore.HasProfile)
                    {
                        titleShown = true;
                        returnTo = tq.setlist;
                        PendingScenario = tq.clearScenarioId;
                        if ((int)tq.setlist + 1 <= 5) CloseSetList((int)tq.setlist + 1);
                    }
                    SceneManager.LoadScene(DanceScene);
                    yield break;
                }
            }

            string script = scriptUsed ? null : Environment.GetEnvironmentVariable("MENU_SCRIPT");
            scriptUsed = true;
            if (script != null) StartCoroutine(RunScript(script));

            bool launching = !titleShown;
            if (!titleShown)
            {
                titleShown = true;
                if (int.TryParse(Environment.GetEnvironmentVariable("TUTORIAL_STEP"), out var ts) && SaveStore.HasProfile)
                { SaveStore.User.tutorialStep = (TutorialConstants)ts; SaveStore.SaveAll(); Debug.Log($"[Menu] tutorialStep set to {(TutorialConstants)ts}"); }
                // test hook: every Promenade quest (setlists 1-5) and setlist marked Cleared
                if (Environment.GetEnvironmentVariable("CLEAR_PROMENADE") == "1" && SaveStore.HasProfile)
                {
                    for (int sl = 1; sl <= 5; sl++)
                    {
                        Progress.SetList((SetListId)sl).Status = QuestStatus.Cleared;
                        foreach (var qid in GameData.QuestsOf((SetListId)sl)) SaveStore.QuestState(qid).Status = QuestStatus.Cleared;
                    }
                    SaveStore.SaveAll();
                    Debug.Log("[Menu] test: Promenade marked cleared");
                }
                // test hook: undo a quest's clear (played, not cleared), its setlist's clear, and the
                // setlists it unlocked that have nothing cleared yet
                if (int.TryParse(Environment.GetEnvironmentVariable("UNCLEAR_QUEST"), out var uq) && SaveStore.HasProfile && GameData.Quest(uq) != null)
                {
                    var uqs = SaveStore.QuestState(uq);
                    uqs.Status = QuestStatus.Marked;
                    uqs.MissionAchievement = new int[3]; // as never cleared: missions and rank count as new again (their DP cards)
                    uqs.Assessment = default;
                    var own = GameData.Quest(uq).setlist;
                    if (Progress.SetList(own).Status == QuestStatus.Cleared) Progress.SetList(own).Status = QuestStatus.Marked;
                    for (int sl = (int)own + 1; sl <= 5; sl++)
                    {
                        var qs = GameData.QuestsOf((SetListId)sl);
                        if (Array.Exists(qs, q => SaveStore.QuestState(q).Status == QuestStatus.Cleared)) break;
                        Progress.SetList((SetListId)sl).Status = QuestStatus.Closed;
                        foreach (var q in qs) SaveStore.QuestState(q).Status = QuestStatus.Closed;
                    }
                    SaveStore.SaveAll();
                    Debug.Log($"[Menu] test: quest {uq} uncleared");
                }
                if (int.TryParse(Environment.GetEnvironmentVariable("RELOCK_SETLIST"), out var rl) && SaveStore.HasProfile && rl >= 1 && rl <= 5) CloseSetList(rl);
                if (int.TryParse(Environment.GetEnvironmentVariable("ADD_DP"), out var addDp) && SaveStore.HasProfile)
                { SaveStore.User.DP += addDp; SaveStore.SaveAll(); Debug.Log($"[Menu] test: +{addDp} DP"); }
                // test: unlock every option of the given Exhibition quests (comma separated), no DP spent
                var unlockAll = Environment.GetEnvironmentVariable("EX_UNLOCK_ALL");
                if (!string.IsNullOrEmpty(unlockAll) && SaveStore.HasProfile)
                {
                    foreach (var s in unlockAll.Split(','))
                    {
                        int qid = int.Parse(s);
                        Rebuild.Data.Exhibition.Ensure(qid);
                        var u = SaveStore.QuestState(qid).CustomizeFactorUnlock;
                        for (int i = 0; i < u.Length; i++) u[i] = true;
                    }
                    SaveStore.SaveAll();
                    Debug.Log($"[Menu] test: all options of quests {unlockAll} unlocked");
                }
                yield return Title();
                // Android: a brief "Connecting" loading screen (Fou in the corner) after the title
                LoadingScreen.Show(0.2f, "Connecting");
                yield return new WaitForSecondsRealtime(1.2f);
                LoadingScreen.Hide(0.3f, 0f);
            }
            if (!SaveStore.HasProfile) yield return ProfileSetup.Run();
            if (SaveStore.QuestState(GameData.TutorialQuestId).Status != QuestStatus.Cleared)
            {
                // a new save: the tutorial dance comes before Home
                yield return StartQuestRoutine(GameData.TutorialQuestId, null);
                yield break;
            }
            // test: the credits as the Epilogue quest leads to them, out of its closing story
            if (!endRollEnvUsed && Environment.GetEnvironmentVariable("ENDROLL") == "story") { PendingScenario = 402; PendingEndRoll = true; }
            if (PendingScenario > 0)
            {
                int id = PendingScenario; PendingScenario = 0;
                LoadingScreen.Hide();
                var tq = GameData.Quest(GameData.TutorialQuestId);
                yield return ScenarioScreen.Play(id, transform);
                if (tq != null && id == tq.clearScenarioId) yield return Opening();
                LoadingScreen.Show(); // Home is built under the loading screen
            }
            if (PendingEndRoll || (!endRollEnvUsed && Environment.GetEnvironmentVariable("ENDROLL") == "1"))
            {
                PendingEndRoll = false; endRollEnvUsed = true;
                LoadingScreen.Hide(0.2f, 0f);
                yield return EndRollScreen.Play();
                LoadingScreen.Show();
            }

            if (Progress.ExhibitionActive && SaveStore.User.attentionExihibitonOpened) { Progress.InitializeExhibitionQuests(); SaveStore.SaveAll(); }
            var step0 = SaveStore.User.tutorialStep;
            // opening the app onto the Prologue list (below): Home builds under black, which fades out
            // once the list is up; otherwise Home builds under the loading cover
            bool fadeInList = launching && step0 >= TutorialConstants.Step3_2 && (int)step0 < 25 && returnTo == null;
            if (fadeInList) StartCoroutine(ScreenFader.ToBlack(0f)); else ScreenFader.Clear();
            // TutorialManager.IsRestrictBackHome (step < 25, up to the Master Skill's quest): Home itself
            // starts paused (no greeting or reaction). Afterwards only while a menu screen is open.
            HomeScreen.TutorialStill = step0 >= TutorialConstants.Step1_2_5 && (int)step0 < 25;
            HomeScreen.OpensCovered = returnTo != null;
            home = new GameObject("Home").AddComponent<HomeScreen>();
            home.transform.SetParent(transform, false);
            yield return home.Build();
            LoadingScreen.Hide();
            promenade = PromenadeScreen.Create(transform);
            home.onPromenade = () => promenade.Open();
            home.screenOpen = () => (promenade && promenade.IsOpen) || (exhibition && exhibition.IsOpen);
            home.exhibitionOpen = () => exhibition && exhibition.IsOpen;
            home.closeScreens = () =>
            {
                if (promenade.IsOpen) promenade.Close();
                if (exhibition && exhibition.IsOpen) exhibition.Close();
            };
            promenade.onStart = (id, setlist) => StartQuest(id, setlist);
            exhibition = ExhibitionScreen.Create(transform);
            home.onExhibition = () => exhibition.Open();
            exhibition.onStart = id => StartQuest(id, SetListId.Exhibition);
            yield return home.Over(ExhibitionAttention());
            var step = SaveStore.User.tutorialStep;
            if (step >= TutorialConstants.Step1_2_5 && step < TutorialConstants.Step3_1_1) StartCoroutine(HomeGuide());
            else if (step >= TutorialConstants.Step3_1_1 && step < TutorialConstants.Step3_2)
            {
                // Personal Training cleared: the quest table's mask (Step3_2) and the dance tutorials
                // move on (TutorialManager.SetScreenMask(Step3_2) lifts a step at or below Step3_1_6)
                if (SaveStore.QuestState(PersonalTrainingQuestId).Status == QuestStatus.Cleared)
                { SaveStore.User.tutorialStep = TutorialConstants.Step3_2; SaveStore.SaveAll(); }
                else { returnTo = null; StartCoroutine(QuestTableGuide(TutorialConstants.Step2_4)); }
            }
            // DanceProgramController.OpenQuestBannerTable: while IsRestrictBackHome (step < 25) the quest
            // table opens under SetScreenMask(step < Step3_2 ? Step2_4 : Step3_2); Step3_2 has no text
            // (Android, back from Personal Training and on opening the app: Home opens on the Prologue
            // quest list, all dim but the list, Back masked)
            step = SaveStore.User.tutorialStep;
            if (returnTo != SetListId.Exhibition && returnTo != SetListId.Others
                && step >= TutorialConstants.Step3_2 && (int)step < 25)
            {
                var to = returnTo ?? SetListId.Prologue;
                returnTo = null;
                // on opening the app Android fades in from black onto the list (back from a dance the
                // loading cover's own fade does it)
                if (fadeInList) StartCoroutine(FadeInFromBlack());
                StartCoroutine(QuestTableGuide(TutorialConstants.Step3_2, to));
            }
            if (returnTo == SetListId.Exhibition)
            {
                exhibition.Open(direct: false);
                returnTo = null;
                if (Environment.GetEnvironmentVariable("MENU_RETURN_CAP") == "1") StartCoroutine(RunScript("wait:3;cap:return"));
            }
            else if (returnTo != null)
            {
                promenade.Open(returnTo == SetListId.Others ? null : returnTo); // a special quest's banner sits on the setlist page
                returnTo = null;
                if (Environment.GetEnvironmentVariable("MENU_RETURN_CAP") == "1") StartCoroutine(RunScript("wait:3;cap:return"));
                var back = Environment.GetEnvironmentVariable("MENU_RETURN_SCRIPT");
                if (!string.IsNullOrEmpty(back)) StartCoroutine(RunScript(back));
            }
        }

        // After the opening story (the tutorial's clear scenario): the Title2 scene's "Opening" card
        // (Title2SceneController: its legacy Animation opening_01_0, 13 s: the blurred ballroom, light
        // spheres, the title logo, a white fade) with the title call (OUTGAME_TITLE_CALL 2045), then
        // Home. The voice delay is assumed.
        IEnumerator Opening()
        {
            const string scene = "Title2";
            yield return SceneManager.LoadSceneAsync(scene, LoadSceneMode.Additive);
            var sc = SceneManager.GetSceneByName(scene);
            Animation anim = null;
            foreach (var r in sc.GetRootGameObjects())
            {
                if (r.name == "GlobalController") r.SetActive(false); // its EventSystem would double ours
                foreach (var l in r.GetComponentsInChildren<AudioListener>(true)) l.enabled = false; // Sound owns the one
                if (!anim) anim = r.GetComponentInChildren<Animation>(true);
            }
            float length = 13f;
            if (anim && anim.clip) { anim.Play(anim.clip.name); length = anim.clip.length; }
            ScreenFader.FromBlack(0.4f); // out of the story's closing fade
            Rebuild.Audio.Sound.Se(Dress.Core.Sound.SeConstants.DRAMA_OPENING);   // Title2 plays SE 703 with the card
            Debug.Log($"[Menu] opening card ({length:F1}s)");
            for (float t = 0, voiced = 0; t < length; t += Time.deltaTime)
            {
                if (voiced == 0 && t >= 1f) { voiced = 1; Rebuild.Audio.Sound.Voice("Ch001", 2045); }
                yield return null;
            }
            LoadingScreen.Show(0);
            yield return SceneManager.UnloadSceneAsync(scene);
        }

        // test hooks: a setlist with nothing cleared goes back to Closed, so the Promenade opens it again
        static void CloseSetList(int id)
        {
            var qs = GameData.QuestsOf((SetListId)id);
            if (Array.Exists(qs, q => SaveStore.QuestState(q).Status == QuestStatus.Cleared)) return;
            Progress.SetList((SetListId)id).Status = QuestStatus.Closed;
            foreach (var q in qs) SaveStore.QuestState(q).Status = QuestStatus.Closed;
            SaveStore.SaveAll();
            Debug.Log($"[Menu] test: setlist {id} closed again");
        }

        static bool splashShown;

        // The launch screen (Scenes/Splash: white, the emblem, "This is a work of fiction..."), once per
        // launch before the title. Its controller is a stub with a dummy Animator: a 0.4 s fade in, ~2 s
        // hold and fade out stand in for SplashSceneController's timing (assumed).
        IEnumerator Splash()
        {
            const string scene = "Splash";
            yield return SceneManager.LoadSceneAsync(scene, LoadSceneMode.Additive);
            var sc = SceneManager.GetSceneByName(scene);
            CanvasGroup cg = null;
            foreach (var r in sc.GetRootGameObjects())
            {
                if (r.name == "GlobalController") r.transform.Find("EventSystem")?.gameObject.SetActive(false);
                // CautionText (TextFont-B + TextFont-B-Simple): the material's shader was lost in the
                // export (magenta) and the font's glyph table does not match its atlas (garbled):
                // its real face (FOT-Skip Std B) as a dynamic font, same navy colour
                FontFallback.UseSkip(r.transform);
                var c = r.GetComponentInChildren<Canvas>(true);
                if (c && !cg) { cg = c.gameObject.GetComponent<CanvasGroup>(); if (!cg) cg = c.gameObject.AddComponent<CanvasGroup>(); }
            }
            bool skip = Environment.GetEnvironmentVariable("MENU_SCRIPT") != null;
            if (cg)
            {
                for (float t = 0; t < 0.4f; t += Time.deltaTime) { cg.alpha = t / 0.4f; yield return null; }
                cg.alpha = 1;
                yield return new WaitForSeconds(skip ? 0.3f : 2.2f);
                for (float t = 0; t < 0.4f; t += Time.deltaTime) { cg.alpha = 1 - t / 0.4f; yield return null; }
            }
            yield return SceneManager.UnloadSceneAsync(scene);
        }

        IEnumerator Title()
        {
            if (!splashShown) { splashShown = true; yield return Splash(); }
            float t0 = Time.realtimeSinceStartup;
            Rebuild.Audio.Sound.Bgm(Dress.Core.Sound.BgmConstants.BGM_TITLE);
            yield return SceneManager.LoadSceneAsync(ContentCatalog.I.titleScene, LoadSceneMode.Additive);
            foreach (var r in SceneManager.GetSceneByName(ContentCatalog.I.titleScene).GetRootGameObjects())
                if (r.name == "GlobalController") r.transform.Find("EventSystem")?.gameObject.SetActive(false); // ours handles the input
            yield return null;
            Debug.Log($"[Menu] title loaded in {Time.realtimeSinceStartup - t0:F1}s");
            while (true)
            {
                while (!titleDone)
                {
                    // "Touch Screen": SYSTEM_TOUCH (the title button's ButtonSePlayer.clickSe)
                    if (Input.GetMouseButtonDown(0) || Input.anyKeyDown) { titleDone = true; Rebuild.Audio.Sound.Se(Dress.Core.Sound.SeConstants.SYSTEM_TOUCH); }
                    yield return null;
                }
                if (TermsScreen.Agreed) break;
                bool ok = false;
                yield return TermsScreen.Run(r => ok = r);
                if (ok) break;
                titleDone = false; // Disagree: back to the title
                yield return null;
            }
            yield return SceneManager.UnloadSceneAsync(ContentCatalog.I.titleScene);
        }

        // The first Home visit after the tutorial dance (TutorialScreenMask, Step2_1–Step2_4), as on
        // Android: the mask opens over the MENU button (Step2_1), then Promenade in the open
        // menu (Step2_2), the setlist table (Step2_3) and the quest table (Step2_4). Cancelling
        // the quest dialog and coming back to Home later starts again from Step2_1.
        IEnumerator HomeGuide()
        {
            var user = SaveStore.User;
            void Advance(TutorialConstants s) { user.tutorialStep = s; SaveStore.SaveAll(); }
            if (user.tutorialStep != TutorialConstants.Step2_1) Advance(TutorialConstants.Step2_1);
            TutorialOverlay Next(TutorialOverlay prev, TutorialConstants s, RectTransform t)
            {
                Advance(s);
                var n = TutorialOverlay.Open(s, t);
                prev.Close();
                return n;
            }

            // each step's mask opens before the last one closes: the dim never drops for a frame
            var o = TutorialOverlay.Open(TutorialConstants.Step2_1, home.MenuButton);
            yield return Until(() => home.MenuOpen);
            o = Next(o, TutorialConstants.Step2_2, home.PromenadeButton);
            yield return Until(() => promenade.IsOpen);
            // the mask blocks everything outside its hole (Back included), so each wait ends
            // only with the guided action; the hole follows its target as it is laid out
            o = Next(o, TutorialConstants.Step2_3, null); // all dim until the banners are built and fitted
            yield return null; yield return null;
            o.Retarget(promenade.SetListTable);
            yield return Until(() => promenade.ShowingQuests);
            bool picked = false;
            promenade.onQuestSelected = _ => picked = true;
            o = Next(o, TutorialConstants.Step2_4, null);
            yield return null; yield return null;
            o.Retarget(promenade.QuestTable);
            yield return Until(() => picked);
            // as on the original: the mask (its text, the blur) and the paused world stay behind
            // the start dialog (drawn above it, PromenadeScreen.OnQuest); Cancel leaves the guide as
            // it was, Start closes it (StartQuestRoutine) and leaves Home
            while (o && !o.Closed) yield return null;
        }

        const int PersonalTrainingQuestId = 2;

        // Personal Training's pages were seen but the quest is not cleared (the app was closed in
        // the dance): as on Android, Home opens on the Prologue quest list, and
        // DanceProgramController.OpenQuestBannerTable puts the Step2_4 mask ("Please select the
        // Personal Training quest") over it while tutorialStep < Step3_2.
        IEnumerator FadeInFromBlack()
        {
            yield return null; yield return null; yield return null; // the list and its mask laid out
            ScreenFader.FromBlack(0.5f);
        }

        IEnumerator QuestTableGuide(TutorialConstants mask, SetListId setlist = SetListId.Prologue)
        {
            yield return null;
            promenade.Open(setlist);
            var o = TutorialOverlay.Open(mask, null, noText: mask == TutorialConstants.Step3_2); // all dim until the banners are fitted
            yield return null; yield return null;
            o.Retarget(promenade.QuestTable);
            while (o && !o.Closed) yield return null;
        }

        // The pages before a dance, as DancePhaseStart.InitializeStep picks them (while tutorialStep
        // < Step6_2) through TutorialCommon.GetTutorialDanceStep: by step range, one class back for
        // a cleared quest. Each class shows its pages (Close at once if seen before) and, first
        // time only, records the last page. Steps 6-9 (dresses, Exhibition, AR) belong to other
        // screens.
        static readonly (string pages, int seenAbove, TutorialConstants seen)[] DanceTutorials =
        {
            ("Step1_2", 5, TutorialConstants.Step1_2_5),  // DancePhaseStartStepTutorial1: How to Play
            ("Step3_1", 17, TutorialConstants.Step3_1_6), // Tutorial3: clear conditions, rank, DP, Game Options (Display(13, 19)); records Step3_1_6
            ("Step4_1", 23, TutorialConstants.Step4_1_4), // Tutorial4: Master Skill
            ("Step5_1", 29, TutorialConstants.Step5_1_4), // Tutorial5: Tricks
        };

        public static int DanceTutorial(int step, bool cleared)
        {
            if (step >= (int)TutorialConstants.Step6_2) return -1;
            int w = step < 7 ? 0 : step < 19 ? 1 : step < 25 ? 2 : step <= 30 ? 3 : 4;
            if (w > 1 && cleared) w--;
            return w < DanceTutorials.Length ? w : -1;
        }

        /// TutorialCommon.GetTutorialDanceStep for a quest as the dance starts: 0 How to Play,
        /// 1 Clear conditions, 2 Master Skill, 3 Tricks, 4 past the dance tutorials.
        public static int TutorialDanceClass(int questId)
        {
            int step = (int)SaveStore.User.tutorialStep;
            if (step > 36) return 4;
            int w = DanceTutorial(step, SaveStore.QuestState(questId).Status == QuestStatus.Cleared);
            return w < 0 ? 4 : w;
        }

        /// Shown by the dance once its start scene is up (DancePhaseStart.InitializeStep), as on
        /// Android: the start scene and its voice first, then the pages over the stage.
        public static IEnumerator TutorialPagesFor(int questId, Transform parent)
        {
            var user = SaveStore.User;
            int step = (int)user.tutorialStep;
            int w = DanceTutorial(step, SaveStore.QuestState(questId).Status == QuestStatus.Cleared);
            if (w < 0) yield break;
            var (pages, seenAbove, seen) = DanceTutorials[w];
            bool already = step > seenAbove;
            // Tutorial3's view runs Step3_1_1 to Step3_2: the seventh page is Game Options
            yield return TutorialPages.Show(pages, parent, closeFirst: already, extra: w == 1 ? TutorialConstants.Step3_2 : (TutorialConstants?)null);
            if (!already) { user.tutorialStep = seen; SaveStore.SaveAll(); }
        }

        void StartQuest(int questId, SetListId? from) => StartCoroutine(StartQuestRoutine(questId, from));

        IEnumerator StartQuestRoutine(int questId, SetListId? from)
        {
            TutorialOverlay.CloseAll(); // the guide's mask ends with the quest's start
            // the quest's opening story (LoadingWithScenario before the dance). From the plain start
            // dialog only until the quest is cleared (checked on Android); from the dress settings
            // window always: QuestSettingScene's Start (<Initialize>b__4) loads the scenario whenever
            // scenarioId != 0, passing "cleared" along (Android: replays of Personal Lesson open with it)
            var quest = GameData.Quest(questId);
            bool cleared = SaveStore.QuestState(questId).Status == QuestStatus.Cleared;
            if (quest != null && quest.scenarioId > 0 && (!cleared || (from != SetListId.Exhibition && QuestSettingWindow.ShouldShow)))
            {
                // the menu fades to black and the story fades in from it (ScenarioScreen.Play), rather
                // than cutting
                yield return ScreenFader.ToBlack(0.4f);
                if (promenade) promenade.gameObject.SetActive(false);
                yield return ScenarioScreen.Play(quest.scenarioId, transform);
            }
            DanceRequest.QuestId = questId;
            DanceRequest.TutorialPages = true;
            DanceRequest.DressId = null;
            DanceRequest.Exhibition = null;
            if (from == SetListId.Exhibition)
            {
                var r = Rebuild.Data.Exhibition.Resolve(questId);
                DanceRequest.Exhibition = r;
                DanceRequest.DressId = r.dressId;
                Debug.Log($"[Menu] Exhibition: dress {r.dressId}, stage {r.mapId}, {r.difficulty}{(r.watch ? ", watch" : "")}, song version {r.musicVersion}");
            }
            returnTo = from;
            Debug.Log($"[Menu] start quest {questId}");
            LoadingScreen.Show(0);
            ScreenFader.Clear(); // the story's closing fade: the loading screen covers from here
            SceneManager.LoadScene(DanceScene);
        }

        IEnumerator RunScript(string script)
        {
            foreach (var raw in script.Split(';'))
            {
                var step = raw.Trim();
                if (step.Length == 0) continue;
                var parts = step.Split(':');
                string arg = parts.Length > 1 ? parts[1] : "";
                Debug.Log($"[Menu] script: {step}");
                switch (parts[0])
                {
                    case "tap": titleDone = true; break;
                    case "wait": yield return new WaitForSecondsRealtime(float.Parse(arg, System.Globalization.CultureInfo.InvariantCulture)); break;
                    case "cap":
                        yield return new WaitForEndOfFrame();
                        var path = Path.Combine(Application.persistentDataPath, $"menu_{arg}.png");
                        var tex = ScreenCapture.CaptureScreenshotAsTexture();
                        File.WriteAllBytes(path, tex.EncodeToPNG());
                        Destroy(tex);
                        Debug.Log($"[Menu] captured {path}");
                        break;
                    case "menu": yield return Until(() => home != null); home.SetMenu(true); break;
                    case "settings":
                        yield return Until(() => home != null);
                        home.SettingsButton.GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
                        break;
                    case "profile":
                        yield return Until(() => home != null);
                        home.OpenProfile();
                        break;
                    case "howto": yield return Until(() => home != null); home.OpenInformation(); break;
                    case "camera": home.TestCamera(); break;
                    case "face": home.TestFace(); break;
                    case "gender": MasterProfileScreen.TestChange("Gender"); break;
                    case "name": MasterProfileScreen.TestChange("Name"); break;
                    case "press":
                        var pressed = GameObject.Find(arg);
                        if (pressed && pressed.TryGetComponent<UnityEngine.UI.Button>(out var pb)) pb.onClick.Invoke(); else Debug.LogWarning($"[Menu] no button {arg}");
                        break;
                    case "home": home.HomeButton.GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); break;
                    case "dance": home.PromenadeButton.GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); break;
                    case "news": yield return Until(() => SettingIndexScreen.PressNews != null); SettingIndexScreen.PressNews(); break;
                    case "setprofile": yield return Until(() => SettingIndexScreen.PressProfile != null); SettingIndexScreen.PressProfile(); break;
                    case "skill": MasterProfileScreen.TestSkill(int.Parse(arg)); break;
                    case "promenade": yield return Until(() => promenade != null); promenade.Open(); break;
                    case "setlist": yield return Until(() => promenade != null); promenade.Open((SetListId)int.Parse(arg)); break;
                    case "quest": pendingQuest = int.Parse(arg); promenade.SendMessage("OnQuest", pendingQuest); break;
                    case "start":
                        yield return Until(() => CostumeChangeWindow.Confirm != null || ExQuestSettingWindow.PressStart != null || QuestSettingWindow.PressStart != null || GameObject.Find("CommonWindow(Clone)") != null);
                        if (CostumeChangeWindow.Confirm != null) { CostumeChangeWindow.Confirm(); break; }
                        if (ExQuestSettingWindow.PressStart != null) { ExQuestSettingWindow.PressStart(); break; }
                        if (QuestSettingWindow.PressStart != null) { QuestSettingWindow.PressStart(); break; }
                        var window = GameObject.Find("CommonWindow(Clone)");
                        var b = window ? window.transform.Find("SafeArea/Layout/Window/WindowMBackground/ButtonArea /ButtonM (1)") : null;
                        if (b) b.GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); else Debug.LogWarning("[Menu] script: no dialog to start");
                        break;
                    case "ex": home.onExhibition?.Invoke(); break;
                    case "exquest": exhibition.OnQuest(int.Parse(arg)); break;
                    case "exsel": yield return Until(() => ExQuestSettingWindow.Tap != null); ExQuestSettingWindow.Tap(int.Parse(arg)); break;
                    case "change":
                        yield return Until(() => ExQuestSettingWindow.Tap != null || QuestSettingWindow.ChangeSlot != null);
                        if (QuestSettingWindow.ChangeSlot != null) QuestSettingWindow.ChangeSlot(int.Parse(arg)); else ExQuestSettingWindow.Tap(-100 - int.Parse(arg));
                        break;
                    case "dress":
                        yield return Until(() => CostumeChangeWindow.Pick != null || FavoriteDressScreen.Pick != null);
                        if (FavoriteDressScreen.Pick != null) FavoriteDressScreen.Pick(arg); else CostumeChangeWindow.Pick(arg);
                        break;
                    case "options": StartCoroutine(SettingsScreen.Show()); break;   // testing: Game Options on top of anything
                    case "gameoption": yield return Until(() => SettingIndexScreen.PressGameOption != null); SettingIndexScreen.PressGameOption(); break;
                    case "terms": yield return Until(() => SettingIndexScreen.PressTerms != null); SettingIndexScreen.PressTerms(); break;
                    case "licenses": yield return Until(() => SettingIndexScreen.PressLicenses != null); SettingIndexScreen.PressLicenses(); break;
                    case "touch": yield return Until(() => HomeScreen.TestTouch != null); HomeScreen.TestTouch(); break;
                    case "zoom":yield return Until(() => home != null); home.TestZoom(float.Parse(arg, System.Globalization.CultureInfo.InvariantCulture)); break;
                    case "favorite": yield return Until(() => SettingIndexScreen.PressFavorite != null); SettingIndexScreen.PressFavorite(); break;
                    case "random": yield return Until(() => FavoriteDressScreen.PressRandom != null); FavoriteDressScreen.PressRandom(); break;
                    case "ok":
                        yield return Until(() => UnlockWindow.PressRight != null || AchievementRewardView.Close != null || GameObject.Find("CommonWindow(Clone)") != null);
                        if (UnlockWindow.PressRight != null) { UnlockWindow.PressRight(); break; }
                        if (AchievementRewardView.Close != null) { AchievementRewardView.Close(); break; }
                        var cw = GameObject.Find("CommonWindow(Clone)").transform.Find("SafeArea/Layout/Window/WindowMBackground/ButtonArea /ButtonM (1)");
                        if (cw && cw.gameObject.activeInHierarchy) cw.GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
                        else GameObject.Find("CommonWindow(Clone)").transform.Find("SafeArea/Layout/Window/WindowMBackground/ButtonArea /ButtonM").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
                        break;
                    case "info": StartCoroutine(QuestInfoWindow.Show(int.Parse(arg))); break;
                    case "back":
                        if (QuestInfoWindow.Close != null) QuestInfoWindow.Close();
                        else promenade.SendMessage("Back");
                        break;
                    case "scenario": StartCoroutine(ScenarioScreen.Play(int.Parse(arg), transform)); break;
                    default: Debug.LogWarning($"[Menu] script: unknown step '{step}'"); break;
                }
            }
        }

        static IEnumerator Until(Func<bool> f) { while (!f()) yield return null; }
    }
}

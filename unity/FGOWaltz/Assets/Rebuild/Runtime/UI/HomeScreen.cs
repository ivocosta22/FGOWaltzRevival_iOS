// Home: the lounge map for the time of day, the favourite dress idling, an orbit camera, and the
// original menu bar (HomeMenuBar.prefab). Mirrors HomeSceneController's layout.
// Greeting (HomeSceneController.prepareMeet / startMeetPlayVoice): the condition from
// Rebuild.Data.Greeting picks Dress/Meet/NNN/MeetSetting; its characterAnimator (an override of
// the dress's Chara controller: MEET = the greeting, IDLE = the pose's idle) plays PREPARE then
// MEET, its cameraAnimator (StartCameraTemplate: START = the greeting's camera clip) drives the
// scene's Cam_Locator (camera under it turned 180°, as in Home.unity's CameraRig), and the voice
// Vo001_<voiceId> starts at voicePlayFrame (60 fps). Mash and the camera rig move to a spot of the
// greeting's style from charPosTable (a seat, the chair, the handrail). The camera holds the clip's last pose until
// the first drag or zoom, which hands over to the orbit camera from there.
using System;
using System.Collections;
using Dress.Map;
using Rebuild.Dance;
using Rebuild.Data;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Rebuild.UI
{
    public class HomeScreen : MonoBehaviour
    {
        // Home.unity HomeSceneController.cameraSetting
        const float NearLimit = 0.6f, FarLimit = 2.1f, UpLimit = 33f, DownLimit = 45f, HorizontalLimit = 45f;
        const float DefaultDistance = 1.1f, OffsetY = -0.2f, Sensitivity = 30f;

        public Action onPromenade, onExhibition;

        Camera cam;
        Transform head, dancer;
        Transform menuBar;
        Animator menuAnimator;
        bool menuOpen;
        float yaw, pitch, distance = DefaultDistance;
        Vector2 lastPointer;
        bool dragging;

        /// MapTimeSpan by the local clock (DayTime 1, Evening 2, Night 3); env HOME_TIME overrides.
        public static int TimeSpanNow()
        {
            if (int.TryParse(Environment.GetEnvironmentVariable("HOME_TIME"), out var t) && t >= 1 && t <= 3) return t;
            int h = DateTime.Now.Hour;
            return h >= 6 && h < 16 ? 1 : h >= 16 && h < 19 ? 2 : 3;
        }

        /// The Home tutorial (Step1_2_5 until the Master Skill's quest): as on the original, the
        /// lounge at the clock's time of day with the world paused (pauseWorld): no greeting, the dress still in her idle
        /// pose facing the camera, the stage's animated lights held.
        public static bool TutorialStill;
        bool still;
        Animator dancerAnim;

        /// HomeSceneController.pauseWorld: in the tutorial, and whenever a menu screen is over Home
        /// (DisplayChildLayer, DisplayTopLayer), the dress, her voice, the camera and the stage stop and
        /// the world is blurred; closing the screen lets them go on.
        bool frozen => still || switching || overlays > 0 || (screenOpen != null && screenOpen());
        public static bool OpensCovered; // a menu screen opens with Home (back from a dance): the greeting waits
        public Func<bool> screenOpen; // the Promenade or the Exhibition
        int overlays;                 // the screens run through Over
        bool settled;                 // the greeting's first pose is in place: it can be held
        bool held;
        float worldTime;              // the stage's clock, stopped with the world
        float tutorialFraming;        // 1 while the greeting waits to start: see FrameHeadAsAndroid

        /// Runs a screen over the paused world.
        public IEnumerator Over(IEnumerator screen)
        {
            overlays++;
            yield return screen;
            overlays--;
        }

        // InitializeMenuBar: the bar (order 10) stays over the menu screens, the opened menu with it. A
        // button closes what is open (requestCloseAll) and opens its own screen; the one whose
        // screen is showing is dark and does nothing (SetButtonMode: Enable off, DisableImage on).
        enum Mode { Terminal, Dance, Ex, Setting, Other }
        bool settingOpen;
        Mode ModeNow => MasterProfileScreen.IsOpen ? Mode.Other : settingOpen ? Mode.Setting
            : exhibitionOpen != null && exhibitionOpen() ? Mode.Ex : screenOpen != null && screenOpen() ? Mode.Dance : Mode.Terminal;
        public Func<bool> exhibitionOpen;
        public Action closeScreens;                          // the Promenade and the Exhibition
        public static bool ClosingAll { get; private set; } // the screens run through Over end on this
        bool switching;

        IEnumerator Switch(Mode mode, Action open)
        {
            if (switching || ModeNow == mode && mode != Mode.Other) yield break;
            if (mode == Mode.Other && MasterProfileScreen.IsOpen) yield break;
            switching = open != null; // the world stays paused from one screen to the next
            ClosingAll = true;
            closeScreens?.Invoke();
            yield return null;
            while (overlays > 0) yield return null;
            yield return null; // a screen opened from another (Settings > Game Options) ends with it
            ClosingAll = false;
            open?.Invoke();
            switching = false;
        }

        IEnumerator Settings()
        {
            settingOpen = true;
            yield return Over(SettingIndexScreen.Show(transform, RefreshMenuBar));
            settingOpen = false;
        }

        UnityEngine.UI.Button cameraButton;
        readonly GameObject[] darkImages = new GameObject[4];
        readonly Dress.UI.HomeMenuBar.MenuBarButton[] barButtons = new Dress.UI.HomeMenuBar.MenuBarButton[4];
        void UpdateMenuBar()
        {
            if (!menuBar) return;
            var mode = switching ? Mode.Other : ModeNow;
            for (int i = 0; i < darkImages.Length; i++)
            {
                if (darkImages[i] && darkImages[i].activeSelf != ((int)mode == i)) darkImages[i].SetActive((int)mode == i);
                if (barButtons[i]) barButtons[i].Enable = (int)mode != i && !(i == (int)Mode.Ex && lockedNotice);
            }
            // pauseWorld turns it off; update() keeps it on only while the camera is away from its start
            if (cameraButton) cameraButton.interactable = !frozen && cameraMoved;
        }

        static HomeScreen current;
        /// HomeMenuBarLayerController.Hide / Show.
        public static void ShowMenuBar(bool on) { if (current && current.menuBar && current.menuBar.TryGetComponent<Canvas>(out var c)) c.enabled = on; }

        static IEnumerator WhileOpen(GameObject window) { while (window) yield return null; }

        GameObject lockedNotice;   // the Exhibition button's "unlocked after clearing all of Promenade"
        IEnumerator NoticeOpen()
        {
            while (lockedNotice) yield return null;
            lockedNotice = null;
            UpdateMenuBar();
        }

        void ApplyPause()
        {
            WorldBlur.Set(this, frozen);
            if (!settled || held == frozen) return;
            held = frozen;
            if (dancerAnim) dancerAnim.speed = held ? 0 : 1;
            if (gaze) gaze.paused = held;
            if (expression) expression.paused = held;
            if (meetCamAnim) meetCamAnim.speed = held ? 0 : 1;
            if (!voice) return;
            if (held) voice.Pause(); else voice.UnPause();
            Rebuild.Audio.Subtitles.Pause(voice, held);
        }

        public IEnumerator Build()
        {
            still = TutorialStill;
            int span = TimeSpanNow(); // the clock's time of day (and its BGM), tutorial or not
            Rebuild.Audio.Sound.Bgm(span == 1 ? Dress.Core.Sound.BgmConstants.BGM_HOME_DAYTIME : span == 2 ? Dress.Core.Sound.BgmConstants.BGM_HOME_EVENING : Dress.Core.Sound.BgmConstants.BGM_HOME_NIGHT);
            string scene = $"Bnd01{span}";
            yield return Stage.Load(scene);
            var cat = ContentCatalog.I;
            var map = cat.GetMap($"Bnd01_{span}");
            var stand = map != null && map.standSetting ? map.standSetting : map?.setting;
            Stage.Apply(stand, transform);

            string dressId = FavoriteDressScreen.HomeDress(); // UserDataManager.GetDressId: random with FavoriteDressRandom
            var prefab = cat.GetDress(dressId);
            SettingsScreen.VoiceDress = dressId;
            var go = Instantiate(prefab, Vector3.zero, Quaternion.identity);
            dancer = go.transform;
            var anim = go.GetComponent<Animator>();
            anim.cullingMode = AnimatorCullingMode.AlwaysAnimate; // the prefab's "Chara" controller idles
            if (Stage.ClothEnabled)
            {
                Rebuild.Physics.MeshClothSolver.AttachAll(go);
                Rebuild.Physics.BoneClothSolver.AttachAll(go);
            }
            head = FindDeep(dancer, "Head");
            actorDress = dressId;
            expression = Rebuild.Dance.FaceAnimator.Attach(go, dressId);
            go.AddComponent<HomeActorEvents>().reactionVoice = ReactionVoice;
            facialLayer = anim.GetLayerIndex("Facial Layer");
            // Home.unity has the same ShadowReceiver / MobileFastShadow as the dance
            if (stand) Rebuild.Dance.DropShadow.Create(transform, dancer, stand.shadowColor, Rebuild.Dance.DancePrototype.DropShadowCasters);

            cam = new GameObject("HomeCamera").AddComponent<Camera>();
            cam.transform.SetParent(transform, false);
            Stage.SetLens(cam);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            gaze = HomeGaze.Attach(go, cam.transform); // before the first pose: the spawn pose gives her forward
            yield return null; // let the idle pose settle before framing
            UpdateCamera();

            BuildMenuBar(cat.menuBarPrefab);
            Debug.Log($"[Home] map {scene} ({(stand ? stand.name : "no setting")}), dress {dressId}{(still ? ", tutorial: paused" : "")}");
            dancerAnim = anim;
            Rebuild.Dance.Stage.UpdateTime(0f);
            StartCoroutine(Greet(anim, dressId)); // paused on its first frame while frozen
        }

        void BuildMenuBar(GameObject prefab)
        {
            var go = Instantiate(prefab, transform);
            menuBar = go.transform;
            UIUtil.EnsureEventSystem();
            menuAnimator = UIUtil.Find(menuBar, "SafeArea/Container")?.GetComponent<Animator>();
            var p = SaveStore.Profile;
            UIUtil.SetText(menuBar, "SafeArea/Container/Menue/MasterArea/MasterName/NameText (TMP)", string.IsNullOrEmpty(p.Name) ? "Master" : p.Name);
            UIUtil.SetText(menuBar, "SafeArea/Container/Menue/MasterArea/Dp/DpText (TMP)", SaveStore.User.DP.ToString("N0"));
            bool female = p.Gender == 1; // the reference save has 1 and shows the female icon
            UIUtil.SetActive(menuBar, "SafeArea/Container/Menue/MasterArea/MsterIcon/Mask/ImageM", !female);
            UIUtil.SetActive(menuBar, "SafeArea/Container/Menue/MasterArea/MsterIcon/Mask/ImageF", female);
            bar = go.GetComponentInChildren<Dress.UI.HomeMenuBar.HomeMenuBarLayerController>(true);
            // HomeMenuBarLayerController.SetExButtonEnable(IsActiveExhibition): before that it explains how to open it
            UIUtil.OnClick(menuBar, "SafeArea/Container/Menue/Buttons/ExButton", () =>
            {
                if (Progress.ExhibitionActive)
                {
                    SaveStore.User.newExButton = false; SaveStore.SaveAll();
                    RefreshMenuBar();
                    StartCoroutine(Switch(Mode.Ex, () => onExhibition?.Invoke()));
                }
                else if (!lockedNotice)
                {
                    // one notice at a time: the bar stays clickable over it, and the button is silent
                    // while it is up (Enable off: ButtonSePlayer plays nothing)
                    lockedNotice = ConfirmWindow.Show(transform, GameData.HomeSceneStrings.Length > 0 ? GameData.HomeSceneStrings[0] : "Locked", "Close", null, null,
                        noSe: Dress.Core.Sound.SeConstants.SYSTEM_CANCEL); // closing it: the cancel sound, not the big OK
                    UpdateMenuBar();
                    StartCoroutine(Over(NoticeOpen()));
                }
            });
            RefreshMenuBar();
            MenuBarChanged = RefreshMenuBar;
            UIUtil.OnClick(menuBar, "SafeArea/Container/MenuButton", () => SetMenu(!menuOpen));
            UIUtil.OnClick(menuBar, "SafeArea/Container/Menue/Buttons/DanceButton", () => StartCoroutine(Switch(Mode.Dance, () => onPromenade?.Invoke())));
            UIUtil.OnClick(menuBar, "SafeArea/Container/Menue/Buttons/SettingButton", () => StartCoroutine(Switch(Mode.Setting, () => StartCoroutine(Settings()))));
            UIUtil.OnClick(menuBar, "SafeArea/Container/Menue/Buttons/TerminalButton", () => StartCoroutine(Switch(Mode.Terminal, null))); // "Home"
            UIUtil.OnClick(menuBar, "SafeArea/Container/Menue/MasterArea/MsterIcon", () => OpenProfile());
            UIUtil.OnClick(menuBar, "SafeArea/Container/ImformationButton", () => OpenInformation());
            UIUtil.OnClick(menuBar, "SafeArea/Container/CameraButton", ResetCamera);
            cameraButton = UIUtil.Find(menuBar, "SafeArea/Container/CameraButton")?.GetComponent<UnityEngine.UI.Button>();
            string[] names = { "TerminalButton", "DanceButton", "ExButton", "SettingButton" };
            for (int i = 0; i < names.Length; i++)
            {
                darkImages[i] = UIUtil.Find(menuBar, $"SafeArea/Container/Menue/Buttons/{names[i]}/DisableImage")?.gameObject;
                barButtons[i] = UIUtil.Find(menuBar, $"SafeArea/Container/Menue/Buttons/{names[i]}")?.GetComponent<Dress.UI.HomeMenuBar.MenuBarButton>();
            }
            current = this;
            ClosingAll = false;
            SetMenu(false, instant: true);
            FitBottomButtons();
        }

        public void OpenProfile() => StartCoroutine(Switch(Mode.Other, () => StartCoroutine(Over(ScreenFader.Through(MasterProfileScreen.Show(transform, RefreshMenuBar))))));
        public void OpenInformation() { if (!switching) StartCoroutine(Over(InformationScreen.ShowPage(InformationScreen.HowToUrl, "howto"))); }
        public RectTransform HomeButton => (RectTransform)UIUtil.Find(menuBar, "SafeArea/Container/Menue/Buttons/TerminalButton");

        // The original lays the bar out for Android (no insets): on iOS the corner buttons and the
        // menu arrow sat on the rounded corners and the home indicator. The whole bar (the opened
        // menu with it) is lifted above the safe area's bottom inset; the corner buttons pulled in.
        const float CornerInset = 30f;
        public const float LiftMargin = 12f;
        // the subtitles sit right above the opened menu's name plate, open or not (MasterArea 445, MasterName -79)
        const float NameTop = 445f - 79f, SubtitleGap = 14f;
        void FitBottomButtons()
        {
            var canvas = menuBar.GetComponentInParent<Canvas>();
            float scale = canvas ? canvas.rootCanvas.scaleFactor : 1f;
            float lift = Screen.safeArea.yMin / Mathf.Max(0.01f, scale);
            lift = lift <= 0.5f ? 0 : lift + LiftMargin;
            Rebuild.Audio.Subtitles.Bottom = (NameTop + SubtitleGap + lift) * scale;
            if (lift == 0) return; // no inset (Android, older iPhones): as the original
            if (UIUtil.Find(menuBar, "SafeArea") is RectTransform area) area.offsetMin = new Vector2(area.offsetMin.x, lift);
            foreach (var path in new[] { "SafeArea/Container/CameraButton", "SafeArea/Container/ImformationButton" })
            {
                if (!(UIUtil.Find(menuBar, path) is RectTransform b)) continue;
                var p = b.anchoredPosition;
                p.x -= Mathf.Sign(p.x) * CornerInset;
                b.anchoredPosition = p;
            }
        }

        public void SetMenu(bool open, bool instant = false)
        {
            // HomeMenuBarLayerController.Open plays SE 311 (SYSTEM_MENU_OPEN), Close SE 312 (ISIL)
            if (!instant && open != menuOpen)
                Rebuild.Audio.Sound.Se(open ? Dress.Core.Sound.SeConstants.SYSTEM_MENU_OPEN : Dress.Core.Sound.SeConstants.SYSTEM_MENU_CLOSE);
            menuOpen = open;
            UIUtil.SetActive(menuBar, "SafeArea/Container/MenuButton/MenuTextImage", !open);
            UIUtil.SetActive(menuBar, "SafeArea/Container/MenuButton/CloseTextImage", open);
            if (menuAnimator != null && menuAnimator.runtimeAnimatorController != null)
            {
                foreach (var t in new[] { "Open", "Close", "Opened", "Closed" }) menuAnimator.ResetTrigger(t);
                menuAnimator.SetTrigger(open ? (instant ? "Opened" : "Open") : (instant ? "Closed" : "Close"));
            }
            else UIUtil.SetActive(menuBar, "SafeArea/Container/Menue", open);
            if (open && !instant && SaveStore.User.effExButton) StartCoroutine(ExButtonShine());
        }

        // The UI camera the effect was made for is 10 units high over the 1920 canvas, and its particles
        // ignored the canvas scale (scalingMode Local)
        const float EffectUnit = 1920f / 10f;
        (Camera cam, UnityEngine.UI.RawImage image, RenderTexture rt) shineView;

        // HomeMenuBarLayerController.Open: effExButton is cleared and saved, Ef_Buttons plays on the
        // Exhibition button with SE 318, and is destroyed when its particles are gone
        IEnumerator ExButtonShine()
        {
            SaveStore.User.effExButton = false; SaveStore.SaveAll();
            var fx = Instantiate(ContentCatalog.I.exButtonEffect, UIUtil.Find(menuBar, "SafeArea/Container/Menue/Buttons/ExButton"), false);
            fx.transform.localScale = Vector3.one * EffectUnit;
            PromenadeScreen.PrepareOpenEffect(fx);
            bool slow = float.TryParse(Environment.GetEnvironmentVariable("OPEN_EFFECT_SPEED"), out var speed); // test: slow motion for captures
            foreach (var one in fx.GetComponentsInChildren<ParticleSystem>(true))
            {
                var m = one.main;
                m.scalingMode = ParticleSystemScalingMode.Hierarchy;
                if (slow) m.simulationSpeed = speed;
            }
            shineView = PromenadeScreen.OpenEffectView(menuBar);
            Rebuild.Audio.Sound.Se(Dress.Core.Sound.SeConstants.SYSTEM_EXHIBITION_OPEN1);
            Debug.Log("[Home] Exhibition button shine");
            var ps = fx.transform.GetChild(0).GetComponent<ParticleSystem>();
            while (ps && ps.IsAlive(true)) yield return null;
            Destroy(fx);
            PromenadeScreen.ReleaseView(ref shineView);
            Debug.Log("[Home] Exhibition button shine done");
        }

        /// Something on the menu bar changed elsewhere (DP spent, completion rate); null without Home.
        public static Action MenuBarChanged;
        Dress.UI.HomeMenuBar.HomeMenuBarLayerController bar;

        void OnDestroy() { PromenadeScreen.ReleaseView(ref shineView); Rebuild.Audio.Subtitles.Bottom = 0; WorldBlur.Set(this, false); if (MenuBarChanged == (Action)RefreshMenuBar) MenuBarChanged = null; TestTouch = null; }

        // HomeMenuBarLayerController.Open, as recovered: with the Exhibition active, the Ex badge
        // shows CountTotalExhibitionUnlock's total - unlocked (SetExBadge: font size 30, 25 from three
        // digits) and the completion gauge SetAchivement(ratio, GetNextGoal((int)ratio)?.Goal ?? 100):
        // fill = ratio / goal, numerator ratio, denominator goal. exCompIcon shows at 100%. Android
        // shows "0/10%": the formats are the literals {0:0.#} and {0}%.
        void RefreshMenuBar()
        {
            var p = SaveStore.Profile;
            UIUtil.SetText(menuBar, "SafeArea/Container/Menue/MasterArea/MasterName/NameText (TMP)", string.IsNullOrEmpty(p.Name) ? "Master" : p.Name);
            UIUtil.SetText(menuBar, "SafeArea/Container/Menue/MasterArea/Dp/DpText (TMP)", SaveStore.User.DP.ToString("N0"));
            bool female = p.Gender == 1;
            UIUtil.SetActive(menuBar, "SafeArea/Container/Menue/MasterArea/MsterIcon/Mask/ImageM", !female);
            UIUtil.SetActive(menuBar, "SafeArea/Container/Menue/MasterArea/MsterIcon/Mask/ImageF", female);
            if (!bar) return;
            T F<T>(string n) => GameData.Field<T>(bar, n);
            bool active = Progress.ExhibitionActive;
            Completion.CountTotal(out int unlocked, out int total);
            int badge = total - unlocked;
            var exBadge = F<GameObject>("exBadge");
            if (exBadge)
            {
                exBadge.SetActive(active && badge > 0);
                var t = exBadge.GetComponentInChildren<TMPro.TMP_Text>(true);
                if (t) { t.text = badge.ToString(); t.fontSize = badge.ToString().Length < 3 ? 30 : 25; }
            }
            // SetExButtonEnable: MenuBarButton.SetSprite(btn_menu_B01, btn_menu_B02), the dress in place of the
            // locked "?" (the button's image and its dark one, child 0)
            var ex = ContentCatalog.I.exButtonSprites;
            var exButton = UIUtil.Find(menuBar, "SafeArea/Container/Menue/Buttons/ExButton");
            if (active && ex != null && ex.Length == 2 && ex[0] && ex[1])
            {
                exButton.GetComponent<UnityEngine.UI.Image>().sprite = ex[0];
                exButton.Find("DisableImage").GetComponent<UnityEngine.UI.Image>().sprite = ex[1];
            }
            F<GameObject>("exButtonNewImage")?.SetActive(active && SaveStore.User.newExButton);
            F<GameObject>("settingButtonNewImage")?.SetActive(SaveStore.User.newFavoriteDressSetting && Completion.Has(Dress.Core.Data.AchievementId.Setting_Favorite));
            F<GameObject>("achievement")?.SetActive(active);
            float ratio = Completion.Ratio;
            float now = total > 0 ? ratio : 0;
            int next = Completion.NextGoal((int)ratio)?.Goal ?? 100;
            var fill = F<UnityEngine.UI.Image>("achievementBar");
            if (fill) fill.fillAmount = now / (next == 0 ? 100 : next);
            var num = F<TMPro.TextMeshProUGUI>("achievementNumeratorText");
            if (num) num.text = now.ToString("0.#");
            var den = F<TMPro.TextMeshProUGUI>("achievementDenominatorText");
            if (den) den.text = $"{(next == 0 ? 100 : next)}%";
            F<GameObject>("exCompIcon")?.SetActive(active && ratio >= 100f);
            Debug.Log($"[Home] C.R. {ratio:0.0}% (next {next}%), Ex badge {badge}");
        }

        public bool MenuOpen => menuOpen;
        public RectTransform MenuButton => (RectTransform)UIUtil.Find(menuBar, "SafeArea/Container/MenuButton");
        public RectTransform PromenadeButton => (RectTransform)UIUtil.Find(menuBar, "SafeArea/Container/Menue/Buttons/DanceButton");
        public RectTransform SettingsButton => (RectTransform)UIUtil.Find(menuBar, "SafeArea/Container/Menue/Buttons/SettingButton");

        Vector2 orbitCenter;     // x/z the camera looks at when no greeting camera ran
        Transform meetLocator;   // the greeting's Cam_Locator while it drives the camera
        Animator meetCamAnim;
        AudioSource voice;

        // HomeSceneController.charPosTable (built in its constructor, read from the binary): where in the
        // lounge Mash greets, per MeetConditionStyle (Stand, Sitting, Chair, Handrail): position, a
        // height correction (off_y) and a turn about Y. The greeting clips and cameras are authored
        // around the origin, so both the actor and the camera rig move to the spot.
        struct Spot { public Vector3 pos; public float offY; public Quaternion rot; public Spot(float x, float y, float z, float oy, float qy, float qw) { pos = new Vector3(x, y, z); offY = oy; rot = new Quaternion(0, qy, 0, qw); } }
        static readonly Spot[][] Spots =
        {
            new[] { new Spot(7.9757f, -0.385f, -14.5957f, 0, -0.8616f, -0.5075f), new Spot(0.3f, 0, -0.3125f, 0, -0.3571f, -0.9341f), new Spot(-2.7477f, 0, -13.9342f, 0, -0.4695f, 0.8829f) },
            new[] { new Spot(-0.787f, -0.37f, -7.0129f, -0.03f, 0.5093f, 0.8606f), new Spot(-3.382f, 0.03f, -12.66f, -0.03f, 0.1293f, 0.9916f), new Spot(1.773f, -0.37f, -9.69f, -0.03f, 0.5093f, 0.8606f) },
            new[] { new Spot(-5.5737f, 0.055f, -7.1681f, -0.055f, -0.2069f, 0.9784f), new Spot(-3.579f, 0.055f, -7.4654f, -0.055f, 0.8311f, 0.5562f) },
            new[] { new Spot(14.975f, -0.401f, -10.852f, 0, 0.5881f, 0.8088f) },
        };

        /// A spot for the style, at random (env HOME_SPOT picks the index for tests).
        static Spot PickSpot(Dress.Scenes.Home.MeetConditionStyle style)
        {
            var row = Spots[(int)style < Spots.Length ? (int)style : 0];
            int i = int.TryParse(Environment.GetEnvironmentVariable("HOME_SPOT"), out var s) ? Mathf.Clamp(s, 0, row.Length - 1) : UnityEngine.Random.Range(0, row.Length);
            return row[i];
        }

        HomeGaze gaze;
        Rebuild.Dance.FaceAnimator expression;
        string actorDress;
        int facialLayer = -1;

        // ActorController.PlayAnimation: the body goes by trigger; the face layer has no transitions and
        // is played by state (the greeting's expressions and lips, the reactions' smiles)
        void PlayActor(Animator anim, string state)
        {
            anim.SetTrigger(state);
            if (facialLayer >= 0) anim.Play(state, facialLayer, 0f);
        }

        IEnumerator Greet(Animator anim, string dressId)
        {
            yield return Meet(anim, dressId);
            // startReaction: the greeting and its camera are over; from here she answers a touch and the
            // camera can be moved
            for (float t = 0; t < 5 && !anim.GetCurrentAnimatorStateInfo(0).IsName("IDLE"); t += frozen ? 0 : Time.deltaTime) yield return null;
            AdoptCameraPose();
            AddTouchColliders();
            if (gaze) { gaze.Look(false); gaze.Idle(true); }
            actorAnim = anim;
        }

        IEnumerator Meet(Animator anim, string dressId)
        {
            var cat = ContentCatalog.I;
            var cond = Greeting.Pick(DateTime.Now, dressId);
            // the tutorial's two greetings (42, 44) share their pose; 44's camera starts straight in
            // front of her (42's 9 degrees to the side), as Android always shows it
            if (still && ContentCatalog.I.meetConditions)
                cond = Array.Find(ContentCatalog.I.meetConditions.conditions, c => c.no == 44) ?? cond;
            var meet = cond != null && cat.meetSettings != null && cond.no - 1 < cat.meetSettings.Length ? cat.meetSettings[cond.no - 1] : null;
            if (!meet || !meet.characterAnimator) { Debug.LogWarning("[Home] no greeting"); yield break; }
            var spot = PickSpot(cond.style);
            dancer.SetPositionAndRotation(spot.pos + Vector3.up * spot.offY, spot.rot);
            orbitCenter = new Vector2(spot.pos.x, spot.pos.z);
            var rig = new GameObject("MeetRig").transform;
            rig.SetParent(transform, false);
            rig.SetPositionAndRotation(spot.pos, spot.rot);
            // MeetSetting.parts (greeting 31's tablet): a prop placed by the greeting's spot
            if (!string.IsNullOrEmpty(meet.parts.name))
            {
                var part = cat.GetMeetPart(meet.parts.name);
                if (part)
                {
                    var p = Instantiate(part, rig, false);
                    p.transform.localPosition = meet.parts.pos;
                    p.transform.localRotation = Quaternion.Euler(meet.parts.rot);
                }
                else Debug.LogWarning($"[Home] greeting part {meet.parts.name} missing");
            }
            anim.runtimeAnimatorController = meet.characterAnimator;
            anim.Play("PREPARE", 0, 0);
            if (meet.cameraAnimator)
            {
                meetCamAnim = DanceCameraRig.CreateLocatorController("MeetCamera", rig, out meetLocator);
                meetCamAnim.runtimeAnimatorController = meet.cameraAnimator;
                meetCamAnim.Play("START", 0, 0);
            }
            if (OpensCovered) tutorialFraming = 1;
            yield return null;
            for (float t = 0; OpensCovered && !frozen && t < 1; t += Time.unscaledDeltaTime) yield return null;
            if (frozen)
            {
                // pauseWorld: the greeting's spot, pose and camera on their first frame, held
                tutorialFraming = 1;
                for (int i = 0; i < 3; i++) yield return null;
                settled = true;
                while (frozen || held) yield return null;
            }
            settled = true;
            PlayActor(anim, "MEET");
            Debug.Log($"[Home] greeting {cond.no} ({cond.label}, style {cond.style}) at {spot.pos}: voice {(int)meet.voiceId} at frame {meet.voicePlayFrame}");
            float t0 = worldTime;
            var clip = Resources.Load<AudioClip>($"Voice/Vo001_{(int)meet.voiceId}");
            bool played = false;
            while (true)
            {
                if (!played && worldTime - t0 >= meet.voicePlayFrame / 60f)
                {
                    played = true;
                    Say((int)meet.voiceId, clip);
                }
                // the camera clip is over (START ends in LOOP): keep its last pose
                if (meetCamAnim && meetCamAnim.enabled)
                {
                    var st = meetCamAnim.GetCurrentAnimatorStateInfo(0);
                    if (!st.IsName("START") || st.normalizedTime >= 1f) meetCamAnim.enabled = false;
                }
                if (played && (!meetCamAnim || !meetCamAnim.enabled)) break;
                yield return null;
            }
            if (Environment.GetEnvironmentVariable("MENU_RETURN_CAP") == "1") Debug.Log("[Home] greeting done");
        }

        // Reactions (HomeSceneController.startReaction / actorTouchReaction): once the greeting is over, a
        // finger put down on her (a tap, or the start of a drag: TouchInput.OnTapped fires on the touch's
        // first frame) while she idles plays REACTION{n:00}, n at random from 1 to 3 minus the reaction
        // slots the greeting's override leaves on the base controller's DummyReaction placeholders. She
        // looks at the camera until it ends.
        Animator actorAnim;
        public static Action TestTouch; // MENU_SCRIPT "touch"
        bool reacting;

        void AddTouchColliders()
        {
            void Add(HumanBodyBones bone, float radius, float height, int direction, Vector3 center)
            {
                var t = dancerAnim.GetBoneTransform(bone);
                if (!t) return;
                var c = t.gameObject.AddComponent<CapsuleCollider>(); // addCollider's shapes
                c.radius = radius; c.height = height; c.direction = direction; c.center = center;
                c.isTrigger = true;
            }
            Add(HumanBodyBones.Head, 0.1f, 0.3f, 0, new Vector3(-0.06f, 0, 0));
            Add(HumanBodyBones.Spine, 0.07f, 0.24f, 2, new Vector3(-0.24f, -0.02f, 0));
            TestTouch = () => TryReaction(cam.WorldToScreenPoint(head.position)); // through the raycast, aimed at her head
        }

        void TryReaction(Vector2 screen)
        {
            if (!actorAnim || reacting) return;
            var st = actorAnim.GetCurrentAnimatorStateInfo(0);
            if (!st.IsName("IDLE") || actorAnim.IsInTransition(0)) return;
            if (!UnityEngine.Physics.Raycast(cam.ScreenPointToRay(screen), out var hit, 50f, ~0, QueryTriggerInteraction.Collide)) return;
            if (!hit.collider.transform.IsChildOf(dancer)) return;
            int n = 3;
            foreach (var clip in actorAnim.runtimeAnimatorController.animationClips)
                if (clip && clip.name.StartsWith("DummyReaction")) n--;
            if (n < 1) return;
            int pick = UnityEngine.Random.Range(1, n + 1);
            PlayActor(actorAnim, $"REACTION{pick:00}");
            if (gaze) { gaze.Look(true); gaze.Idle(false); }
            StartCoroutine(Reaction($"REACTION{pick:00}"));
            Debug.Log($"[Home] reaction {pick} of {n} (hit {hit.collider.transform.parent.name})");
        }

        // ActorController.PlayVoice: the line, its subtitle, and the voice's own expression (VoiceSetting)
        void Say(int id, AudioClip clip)
        {
            if (!clip) { Debug.LogWarning($"[Home] voice Vo001_{id} missing"); return; }
            if (!voice) voice = gameObject.AddComponent<AudioSource>();
            voice.Stop();
            voice.clip = clip; voice.volume = SaveStore.VoiceVolume; voice.Play();
            Rebuild.Audio.Subtitles.Show(id, voice, clip);
            if (expression) expression.PlayVoice(actorDress, id);
        }

        // ActorController.PlayReactionVoice, an event in the reaction clips: one of ten short lines, each
        // with its expression (a laugh, a smile, a blush...)
        void ReactionVoice()
        {
            int id = UnityEngine.Random.Range(2046, 2056);
            Debug.Log($"[Home] reaction voice {id}");
            Say(id, Resources.Load<AudioClip>($"Voice/Vo001_{id}"));
        }

        /// Test (MENU_SCRIPT "face"): the face's shapes and what its layer plays.
        public void TestFace()
        {
            foreach (var r in dancer.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (r.name != "Mesh_Face" || !r.sharedMesh) continue;
                var s = "";
                for (int i = 0; i < r.sharedMesh.blendShapeCount; i++)
                    if (r.GetBlendShapeWeight(i) > 1) s += $" {r.sharedMesh.GetBlendShapeName(i).Replace("blendShape1.", "")}:{r.GetBlendShapeWeight(i):0}";
                var st = dancerAnim.GetCurrentAnimatorStateInfo(Mathf.Max(0, facialLayer));
                string state = "?";
                foreach (var n in new[] { "IDLE", "MEET", "REACTION01", "REACTION02", "REACTION03" }) if (st.IsName(n)) state = n;
                Debug.Log($"[Home] face: {state} {st.normalizedTime * st.length:0.00}s of {st.length:0.0}{s}");
                return;
            }
        }

        IEnumerator Reaction(string state)
        {
            reacting = true;
            bool In(string s) => actorAnim.GetCurrentAnimatorStateInfo(0).IsName(s);
            for (float t = 0; t < 2 && !In(state); t += Time.deltaTime) yield return null;
            while (In(state)) yield return null;
            if (gaze) { gaze.Look(false); gaze.Idle(true); }
            reacting = false;
        }

        /// Test (MENU_SCRIPT "zoom:<distance>"): hand over to the orbit and pull back, limits ignored.
        public void TestZoom(float d) { AdoptCameraPose(); distance = d; pitch = -10; cameraMoved = true; }
        /// Test ("camera"): presses the camera button, if it is lit.
        public void TestCamera() { if (cameraButton && cameraButton.interactable) cameraButton.onClick.Invoke(); else Debug.Log("[Home] camera button is off"); }

        // AroundCameraController: the player takes over exactly where the greeting camera stopped
        // (SetStartTransform). A drag turns the camera in place, as someone looking around the room; a
        // pinch moves it along the line it first looked down, to and from the point as far away as her head
        void AdoptCameraPose()
        {
            if (!meetLocator) return;
            if (meetCamAnim) meetCamAnim.enabled = false;
            meetLocator = null;
            Stage.SetLens(cam);
            startRot = cam.transform.rotation;
            startDistance = distance = Vector3.Distance(cam.transform.position, head.position);
            viewPoint = cam.transform.position + startRot * Vector3.forward * distance;
            yaw = pitch = 0;
            adopted = true;
        }

        bool adopted;            // false: no greeting camera, it starts straight in front of her
        Vector3 viewPoint;
        Quaternion startRot;
        float startDistance = DefaultDistance;
        // AroundCameraController: IsStartPos until a drag or a zoom; the camera button (Reset) jumps back
        bool cameraMoved;
        void ResetCamera()
        {
            yaw = pitch = 0; distance = startDistance;
            cameraMoved = false;
        }

        // The held first frame of the greeting (the tutorial, the list after a dance): on Android (9:16) her head bone sits
        // 44% down the screen; the iPhone's taller screen left it 31% down, crowding the top. Tilt
        // the camera about its own right axis so the head lands at the same height.
        const float TutorialHeadViewportY = 0.56f;
        void FrameHeadAsAndroid(float weight)
        {
            if (!head) return;
            var v = cam.WorldToViewportPoint(head.position);
            if (v.z <= 0) return;
            float t = Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
            float now = Mathf.Atan((v.y - 0.5f) * 2f * t) * Mathf.Rad2Deg;
            float want = Mathf.Atan((TutorialHeadViewportY - 0.5f) * 2f * t) * Mathf.Rad2Deg;
            cam.transform.Rotate((want - now) * weight, 0f, 0f, Space.Self); // negative x looks up: the head moves down the screen
        }

        void Update()
        {
            if (cam == null) return;
            ApplyPause();
            UpdateMenuBar();
            if (!frozen)
            {
                worldTime += Time.deltaTime;
                tutorialFraming = Mathf.MoveTowards(tutorialFraming, 0, Time.deltaTime); // eased out as she moves on
                Rebuild.Dance.Stage.UpdateTime(worldTime);
            }
            if (head) GraphicsQuality.UpdateShadowDistance(Vector3.Distance(cam.transform.position, head.position));
            HandleInput();
            if (meetLocator)
            {
                cam.transform.SetPositionAndRotation(meetLocator.position, meetLocator.rotation * Quaternion.Euler(0, 180, 0));
                float fov = meetLocator.localScale.z;
                if (fov > 1 && fov < 120) cam.fieldOfView = fov;
                if (tutorialFraming > 0) FrameHeadAsAndroid(Mathf.SmoothStep(0, 1, tutorialFraming));
            }
            else UpdateCamera();
        }

        void HandleInput()
        {
            if (frozen) return; // pauseWorld: no camera drag or zoom (a tap on the menu arrow handed over to the orbit camera)
            bool overUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
            if (!actorAnim) return; // the greeting plays: no camera or touch until startReaction
            float unit = 1080f / Screen.width; // the original's pixels, at Android's width
            if (Input.touchCount == 2)
            {
                var a = Input.GetTouch(0); var b = Input.GetTouch(1);
                float now = Vector2.Distance(a.position, b.position);
                float before = Vector2.Distance(a.position - a.deltaPosition, b.position - b.deltaPosition);
                Zoom((now - before) * unit * -0.002f);
                dragging = false;
                return;
            }
            if (Input.GetMouseButtonDown(0))
            {
                dragging = !overUI;
                lastPointer = Input.mousePosition;
                if (dragging) TryReaction(Input.mousePosition);
            }
            if (Input.GetMouseButtonUp(0)) dragging = false;
            if (dragging && Input.GetMouseButton(0))
            {
                Vector2 pos = Input.mousePosition;
                var d = (pos - lastPointer) * unit / Sensitivity;
                lastPointer = pos;
                if (d != Vector2.zero) cameraMoved = true;
                // the room follows the finger
                yaw = Mathf.Clamp(yaw - d.x, -HorizontalLimit, HorizontalLimit);
                pitch = Mathf.Clamp(pitch - d.y, -DownLimit, UpLimit);
            }
            float wheel = Input.mouseScrollDelta.y;
            if (wheel != 0 && !overUI) Zoom(wheel * -0.1f);
        }

        void Zoom(float by)
        {
            if (by == 0) return;
            cameraMoved = true;
            distance = Mathf.Clamp(distance + by, NearLimit, FarLimit);
        }

        void UpdateCamera()
        {
            if (head == null || dancer == null) return;
            if (!adopted)
            {
                viewPoint = new Vector3(orbitCenter.x, head.position.y + OffsetY, orbitCenter.y);
                startRot = Quaternion.LookRotation(-dancer.forward);
            }
            var rot = Quaternion.AngleAxis(yaw, Vector3.up) * startRot * Quaternion.AngleAxis(-pitch, Vector3.right);
            cam.transform.SetPositionAndRotation(viewPoint - startRot * Vector3.forward * distance, rot);
        }

        static Transform FindDeep(Transform t, string name)
        {
            if (t.name == name) return t;
            foreach (Transform c in t) { var r = FindDeep(c, name); if (r) return r; }
            return null;
        }
    }

    /// Receives the events in her clips (they go to the animator's object, by name).
    public class HomeActorEvents : MonoBehaviour
    {
        public Action reactionVoice;
        [UnityEngine.Scripting.Preserve] void PlayReactionVoice() => reactionVoice?.Invoke();
    }
}

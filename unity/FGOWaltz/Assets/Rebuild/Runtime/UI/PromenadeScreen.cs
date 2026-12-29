// Promenade (Scenes/DanceProgram/DanceProgram.prefab): the setlist banners, then a setlist's quest
// banners, then the start dialog. The rules follow DanceProgramController / SetListTable /
// QuestBannerTable / QuestBanner (see Rebuild.Data.Progress); the layout, sprites and effects are
// the original prefabs'. MenuTop slides by the menu width (1080): x = -1080 shows the setlists,
// x = -2160 the quest list, as DanceProgramController does.
using System;
using System.Collections;
using System.Collections.Generic;
using Dress.Core.Data;
using Rebuild.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rebuild.UI
{
    public class PromenadeScreen : MonoBehaviour
    {
        const float MenuWidth = 1080f, MenuAnimationTime = 0.15f;

        public Action onClose;
        public Action<int, SetListId> onStart;

        Transform root;
        RectTransform menuTop;
        Transform setlistContents, questContents;
        SetListId current;
        int page; // 0 closed, 1 setlists, 2 quests
        Coroutine slide;
        readonly List<GameObject> spawned = new List<GameObject>();

        public static PromenadeScreen Create(Transform parent)
        {
            var go = Instantiate(ContentCatalog.I.danceProgramPrefab, parent);
            var p = go.AddComponent<PromenadeScreen>();
            p.root = go.transform;
            p.menuTop = (RectTransform)UIUtil.Find(p.root, "SafeArea/Container/MenuTop");
            p.setlistContents = UIUtil.Find(p.root, "SafeArea/Container/MenuTop/SetListTable/ScrollView/Contents");
            p.questContents = UIUtil.Find(p.root, "SafeArea/Container/MenuTop/QuestBannerTable/ScrollArea/ScrollView/Contents");
            // the quest list scrolls below the setlist title image
            var area = (RectTransform)UIUtil.Find(p.root, "SafeArea/Container/MenuTop/QuestBannerTable/ScrollArea");
            area.offsetMax = new Vector2(area.offsetMax.x, -232f);
            UIUtil.OnClick(p.root, "SafeArea/Container/BackButton", p.Back);
            UIUtil.FitMenuArea(UIUtil.Find(p.root, "SafeArea") as RectTransform);
            go.SetActive(false);
            return p;
        }

        public Action<int> onQuestSelected;
        public bool IsOpen => page > 0;
        public bool ShowingQuests => page == 2;

        // the tutorial mask's holes (Step2_3, Step2_4) cover the whole tables, as on Android
        public RectTransform SetListTable => (RectTransform)UIUtil.Find(root, "SafeArea/Container/MenuTop/SetListTable");
        public RectTransform QuestTable => (RectTransform)UIUtil.Find(root, "SafeArea/Container/MenuTop/QuestBannerTable/ScrollArea");

        public void Open(SetListId? setlist = null)
        {
            root.gameObject.SetActive(true);
            if (Progress.CheckSetLists()) SaveStore.SaveAll();
            BuildSetLists();
            if (setlist.HasValue && Progress.SetList(setlist.Value).Status != QuestStatus.Closed
                && Progress.SetList(setlist.Value).Status != QuestStatus.Cleared)
            {
                ShowQuests(setlist.Value);
                Slide(2, instant: true);
            }
            else Slide(1, instant: false);
        }

        // DanceProgramController.RecalcSize: the tables keep their bottom edge (440 above the
        // screen bottom) and shrink to their content, up to the prefab's 1300.
        const float TableMax = 1300f, ScrollPad = 20f, SetListTitle = 232f;

        IEnumerator FitTables()
        {
            yield return null; // banners laid out
            Fit("SafeArea/Container/MenuTop/SetListTable", setlistContents, 0);
            Fit("SafeArea/Container/MenuTop/QuestBannerTable", questContents, SetListTitle);
        }

        void Fit(string tablePath, Transform contents, float header)
        {
            var rt = (RectTransform)contents;
            UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(rt);
            float h = LayoutUtility.GetPreferredHeight(rt);
            var table = (RectTransform)UIUtil.Find(root, tablePath);
            table.sizeDelta = new Vector2(table.sizeDelta.x, Mathf.Min(TableMax, h + ScrollPad + header));
        }

        void Back()
        {
            if (page == 2) { BuildSetLists(); Slide(1, false); }
            else Close();
        }

        public void Close()
        {
            page = 0;
            root.gameObject.SetActive(false);
            onClose?.Invoke();
        }

        void Slide(int toPage, bool instant)
        {
            page = toPage;
            float x = -MenuWidth * toPage;
            if (slide != null) StopCoroutine(slide);
            if (instant || !isActiveAndEnabled) menuTop.anchoredPosition = new Vector2(x, menuTop.anchoredPosition.y);
            else slide = StartCoroutine(SlideTo(x));
        }

        IEnumerator SlideTo(float x)
        {
            // opening a setlist builds its banners and saves in the same frame: that frame's long delta
            // would end the slide at once (a snap), so the slide starts on the next frame, steps capped
            yield return null;
            float from = menuTop.anchoredPosition.x;
            for (float t = 0; t < MenuAnimationTime; t += Mathf.Min(Time.unscaledDeltaTime, 1f / 30f))
            {
                menuTop.anchoredPosition = new Vector2(Mathf.Lerp(from, x, Mathf.SmoothStep(0, 1, t / MenuAnimationTime)), menuTop.anchoredPosition.y);
                yield return null;
            }
            menuTop.anchoredPosition = new Vector2(x, menuTop.anchoredPosition.y);
        }

        static void Clear(Transform contents)
        {
            for (int i = contents.childCount - 1; i >= 0; i--) Destroy(contents.GetChild(i).gameObject);
        }

        void BuildSetLists()
        {
            var cat = ContentCatalog.I;
            Clear(setlistContents);
            bool nextShown = false; // NEXT marks the first setlist not yet cleared
            for (int id = 1; id <= 5; id++)
            {
                var data = Progress.SetList((SetListId)id);
                if (data.Status == QuestStatus.Closed) continue;
                var go = Instantiate(cat.setListBannerPrefab, setlistContents, false);
                var img = go.GetComponent<Image>();
                img.sprite = cat.setlistBanners[id];
                img.preserveAspect = true; // 890x180 art in the 890x232 slot (it was stretched)
                if (!nextShown && data.Status != QuestStatus.Cleared) { nextShown = true; AddEffect(cat.nextEffect, go.transform, "NextEffectPosition"); }
                var sid = (SetListId)id;
                go.GetComponent<Button>().onClick.AddListener(() => { ShowQuests(sid); Slide(2, false); });
                if (data.Status == QuestStatus.NowOpen) QueueOpenEffect(cat.setlistOpenEffect, go.transform);
                bool isNew = data.Status == QuestStatus.NowOpen || data.Status == QuestStatus.NewOne;
                if (isNew) AddEffect(cat.newEffect, go.transform, "NewEffectPosition");
                if (data.Status == QuestStatus.Cleared) AddEffect(cat.clearEffect, go.transform, "ClearEffectPosition");
                if (data.Status == QuestStatus.NowOpen) data.Status = QuestStatus.NewOne;
            }
            // SetListTable.Initialize adds single quest banners after the setlists: first the birthday
            // quest (22) once the Prologue quest is cleared and today is the master's birthday
            // (MasterProfileData.IsFirstBirthday), then the Special quest (23, THIS ILLUSION) once the
            // SpecialEx2 completion reward is earned, each opened on first display.
            if (Birthday.Today) AddQuestBanner(GameData.BirthdayQuestId);
            if (Completion.Has(AchievementId.Exihibition_Special2)) AddQuestBanner(GameData.SpecialQuestId);
            SaveStore.SaveAll();
            if (isActiveAndEnabled) StartCoroutine(FitTables());
            if (openEffects.Count > 0 && isActiveAndEnabled) StartCoroutine(PlayOpenEffects());
        }

        void AddQuestBanner(int id)
        {
            var cat = ContentCatalog.I;
            var q = GameData.Quest(id);
            var state = SaveStore.QuestState(id);
            if (q == null) return;
            if (state.Status == QuestStatus.Closed) state.Status = QuestStatus.NowOpen;
            var go = Instantiate(cat.questBannerPrefab, setlistContents, false);
            FillQuestBanner(go.transform, q, state);
            if (state.Status == QuestStatus.NowOpen) QueueOpenEffect(cat.questOpenEffect, go.transform);
            if (state.Status == QuestStatus.NowOpen || state.Status == QuestStatus.NewOne)
            {
                AddEffect(cat.newEffect, go.transform, "NewEffectPosition");
                state.Status = QuestStatus.NewOne;
            }
            if (state.Status == QuestStatus.Cleared) AddEffect(cat.clearEffect, go.transform, "ClearEffectPosition");
            go.GetComponent<Button>().onClick.AddListener(() => { current = SetListId.Others; OnQuest(id); });
            UIUtil.OnClick(go.transform, "Info", () => StartCoroutine(QuestInfoWindow.Show(id)));
        }

        void ShowQuests(SetListId setlist)
        {
            current = setlist;
            var cat = ContentCatalog.I;
            var header = UIUtil.Find(root, "SafeArea/Container/MenuTop/QuestBannerTable/SetList").GetComponent<Image>();
            header.sprite = cat.setlistBanners[(int)setlist];
            header.preserveAspect = true; // 890x180 art (it was stretched)
            Clear(questContents);
            int next = Progress.OpenQuests(setlist);
            var ids = GameData.QuestsOf(setlist);
            for (int i = 0; i < ids.Length; i++)
            {
                int id = ids[i];
                var q = GameData.Quest(id);
                var state = SaveStore.QuestState(id);
                var go = Instantiate(cat.questBannerPrefab, questContents, false);
                FillQuestBanner(go.transform, q, state);
                if (state.Status == QuestStatus.NowOpen || state.Status == QuestStatus.NewOne)
                {
                    AddEffect(cat.newEffect, go.transform, "NewEffectPosition");
                    state.Status = QuestStatus.NewOne;
                }
                if (state.Status == QuestStatus.Cleared) AddEffect(cat.clearEffect, go.transform, "ClearEffectPosition");
                if (i == next) AddEffect(cat.nextEffect, go.transform, "NextEffectPosition");
                go.GetComponent<Button>().onClick.AddListener(() => OnQuest(id));
                UIUtil.OnClick(go.transform, "Info", () => StartCoroutine(QuestInfoWindow.Show(id)));
            }
            var layout = questContents.GetComponent<VerticalLayoutGroup>();
            if (layout) layout.padding.top = next == 0 ? 60 : layout.padding.top; // room for the NEXT arrow
            SaveStore.SaveAll();
            if (isActiveAndEnabled) StartCoroutine(FitTables());
        }

        public static void FillQuestBanner(Transform b, QuestMasterData q, QuestData state)
        {
            var cat = ContentCatalog.I;
            bool closed = state.Status == QuestStatus.Closed;
            var bg = b.GetComponent<Image>();
            int bt = (int)q.bannerType;
            if (bt >= 0 && bt < cat.questBanners.Length && cat.questBanners[bt]) bg.sprite = cat.questBanners[bt];
            UIUtil.SetText(b, "SongTitle", q.songTitle);
            var a = state.MissionAchievement;
            int tension = a != null && a.Length > 0 ? a[0] : 0;
            UIUtil.SetText(b, "Status_Tension", tension > 0 ? (tension / 10000 + 1).ToString() : "-"); // Android: "4", no "Lv."
            UIUtil.SetText(b, "Status_Perfect", a != null && a.Length > 1 && a[1] > 0 ? a[1].ToString() : "-");
            UIUtil.SetText(b, "Status_Combo", a != null && a.Length > 2 && a[2] > 0 ? a[2].ToString() : "-");
            int rank = (int)state.Assessment;
            bool hasRank = rank > 0 && rank < cat.assessmentImages.Length && cat.assessmentImages[rank];
            UIUtil.SetActive(b, "Assessment", hasRank);
            if (hasRank)
            {
                var ai = UIUtil.Find(b, "Assessment").GetComponent<Image>();
                ai.sprite = cat.assessmentImages[rank];
                ResultScreen.FitTrimmed(ai); // icon_clear_rank*: trimmed in the export, stretched over 130x72
            }
            UIUtil.SetActive(b, "Info", QuestInfoWindow.Allowed); // on locked quests too, as on Android
            string actor = Array.Find(q.actorIds, x => !string.IsNullOrEmpty(x));
            var icon = actor != null ? cat.GetDressIcon(actor) : null;
            UIUtil.SetActive(b, "Constume", icon != null);
            if (icon != null)
            {
                var ci = UIUtil.Find(b, "Constume").GetComponent<Image>();
                ci.sprite = icon;
                ResultScreen.FitTrimmed(ci); // trimmed in the export: stretched, it covered the banner's frame
            }
            if (closed)
                foreach (var img in b.GetComponentsInChildren<Image>(true)) img.material = cat.grayScaleMaterial;
        }

        // A banner opened since the last visit (NowOpen): SetListTable.Initialize spawns
        // DanceProgramSetting.setlistOpenEffect (questOpenEffect for single quests) at its
        // OpenEffectPosition, and DanceProgramController plays them once the setlist page is up
        // (SetListTable.PlayEffect -> ParticleEffectPlayer.PlayWithScreenMask: input blocked by a
        // screen mask, the particle and its SE, the mask lifted when the effect is gone).
        readonly List<GameObject> openEffects = new List<GameObject>();

        void QueueOpenEffect(GameObject prefab, Transform banner)
        {
            var fx = SpawnEffect(prefab, banner, "OpenEffectPosition");
            if (fx) { spawned.Add(fx); openEffects.Add(fx); }
        }

        IEnumerator PlayOpenEffects()
        {
            Debug.Log($"[Promenade] {openEffects.Count} open effects queued (loading {LoadingScreen.Visible}, black {ScreenFader.Black})");
            while (LoadingScreen.Visible || ScreenFader.Black) yield return null;
            yield return new WaitForSeconds(MenuAnimationTime);
            var mask = new GameObject("ScreenMask", typeof(RectTransform), typeof(Image));
            mask.transform.SetParent(root, false);
            var mrt = (RectTransform)mask.transform;
            mrt.anchorMin = Vector2.zero; mrt.anchorMax = Vector2.one; mrt.offsetMin = mrt.offsetMax = Vector2.zero;
            mask.GetComponent<Image>().color = Color.clear;
            view = OpenEffectView(root);
            var playing = new List<ParticleSystem>();
            foreach (var fx in openEffects)
            {
                if (!fx) continue;
                PrepareOpenEffect(fx);
                var player = fx.GetComponent<Dress.Scenes.DanceProgram.ParticleEffectPlayer>();
                var ps = player ? GameData.Field<ParticleSystem>(player, "particle") : fx.GetComponentInChildren<ParticleSystem>(true);
                if (ps && float.TryParse(Environment.GetEnvironmentVariable("OPEN_EFFECT_SPEED"), out var speed)) // test: slow motion for captures
                    foreach (var one in ps.GetComponentsInChildren<ParticleSystem>(true)) { var m = one.main; m.simulationSpeed = speed; }
                if (ps) { ps.Play(true); playing.Add(ps); }
                if (player) Rebuild.Audio.Sound.Se((int)GameData.Field<Dress.Core.Sound.SeConstants>(player, "sound"));
            }
            Debug.Log($"[Promenade] open effects playing: {playing.Count}, page {page}, at {(playing.Count > 0 ? playing[0].transform.position : Vector3.zero)}, screen {Screen.width}x{Screen.height}, timeScale {Time.timeScale}");
            openEffects.Clear();
            while (playing.Exists(p => p && p.IsAlive(true))) yield return null;
            Debug.Log("[Promenade] open effects done");
            Destroy(mask);
            ReleaseView(ref view);
        }

        (Camera cam, RawImage image, RenderTexture rt) view;

        void OnDisable() => ReleaseView(ref view); // closed mid-effect: the coroutine is gone

        internal static void ReleaseView(ref (Camera cam, RawImage image, RenderTexture rt) view)
        {
            if (view.cam) Destroy(view.cam.gameObject);
            if (view.image) Destroy(view.image.gameObject);
            if (view.rt) { view.rt.Release(); Destroy(view.rt); }
            view = default;
        }

        // The prefab's canvas is a screen-space overlay (the original's was a camera canvas), and an
        // overlay canvas draws no particle systems: the sparkle played unseen. An overlay canvas puts
        // its contents at screen pixels in world space, so an orthographic camera over the screen sees
        // the effect where its banner is. It draws into a texture shown on top of the Promenade; the
        // effect's materials are all additive (ParticleShader_Plus_Additive), so an additive RawImage
        // over a transparent black clear gives the same pixels as drawing them directly.
        const int OpenEffectLayer = 29;

        internal static void PrepareOpenEffect(GameObject fx)
        {
            foreach (var t in fx.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = OpenEffectLayer;
            // the original ParticleShader_Plus_Additive declares _Color as a plain (not HDR) Color, which
            // Unity converts from gamma in this linear project: 8 is drawn as ~97. The rebuilt shader
            // declares a Vector, never converted: the flash came out ~12x too dark to notice
            foreach (var r in fx.GetComponentsInChildren<ParticleSystemRenderer>(true))
                if (r.sharedMaterial && r.sharedMaterial.HasProperty("_Color"))
                    r.material.SetVector("_Color", r.sharedMaterial.GetColor("_Color").linear);
        }

        internal static (Camera cam, RawImage image, RenderTexture rt) OpenEffectView(Transform root)
        {
            var rt = new RenderTexture(Screen.width, Screen.height, 16, RenderTextureFormat.ARGB32) { name = "OpenEffectRT" };
            var cam = new GameObject("OpenEffectCamera").AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = Screen.height / 2f;
            cam.transform.position = new Vector3(Screen.width / 2f, Screen.height / 2f, -1000f);
            cam.nearClipPlane = 1f; cam.farClipPlane = 2000f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0, 0, 0, 0);
            cam.cullingMask = 1 << OpenEffectLayer;
            cam.allowHDR = false; cam.allowMSAA = false;
            cam.targetTexture = rt;
            foreach (var c in Camera.allCameras) if (c != cam) c.cullingMask &= ~(1 << OpenEffectLayer);
            var image = new GameObject("OpenEffectImage", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
            image.transform.SetParent(root, false);
            image.transform.SetAsLastSibling();
            var r = image.rectTransform;
            r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero;
            image.raycastTarget = false;
            image.texture = rt;
            var sh = Resources.Load<Shader>("Shaders/UIAdditive");
            if (sh) image.material = new Material(sh);
            return (cam, image, rt);
        }

        void AddEffect(GameObject prefab, Transform banner, string anchorName) => spawned.Add(SpawnEffect(prefab, banner, anchorName));

        public static GameObject SpawnEffect(GameObject prefab, Transform banner, string anchorName)
        {
            if (prefab == null) return null;
            var anchor = banner.Find(anchorName) ?? banner;
            return Instantiate(prefab, anchor, false);
        }

        void OnQuest(int id)
        {
            var state = SaveStore.QuestState(id);
            if (state.Status == QuestStatus.Closed)
            {
                // a locked quest: the game's literals 6111 + the quest that opens it (the one before:
                // Progress.OpenQuests) + 6112, one Close button (literal 6109), as on Android
                var before = GameData.Quest(id - 1);
                if (before == null) return;
                var lw = ConfirmWindow.Show(root.parent, $"Unlocked by clearing\nthe following quest\n「{before.songTitle}」", "Close", null, null,
                    noSe: Dress.Core.Sound.SeConstants.SYSTEM_CANCEL); // the plain close sound, not the big OK
                if (lw) lw.GetComponent<Canvas>().sortingOrder = 100; // above the tutorial mask (90)
                return;
            }
            var q = GameData.Quest(id);
            onQuestSelected?.Invoke(id);
            if (QuestSettingWindow.ShouldShow)
                StartCoroutine(QuestSettingWindow.Show(root.parent, id, ok => { if (ok) onStart?.Invoke(id, current); }));
            else
            {
                // the game's literals 6111 + title + 6162. In Japanese 6111 is "クエスト\n「" ("Quest"), shared
                // with the locked-quest note (+ 6112 "」\nクリアで開放"); the fan translation rendered it
                // "Unlocked by clearing\nthe following quest\n「", wrong here, so corrected on purpose.
                string ask = $"Quest\n「{q.songTitle}」\nDo you want to begin?";
                var w = ConfirmWindow.Show(root.parent, ask, "Cancel", "Start",
                    ok => { if (ok) onStart?.Invoke(id, current); });
                // above the tutorial mask (sorting 90), which stays up behind it during the guide
                if (w)
                {
                    var c = w.GetComponent<Canvas>() ?? w.AddComponent<Canvas>();
                    c.overrideSorting = true; c.sortingOrder = 100;
                    if (!w.GetComponent<GraphicRaycaster>()) w.AddComponent<GraphicRaycaster>();
                }
            }
        }
    }
}

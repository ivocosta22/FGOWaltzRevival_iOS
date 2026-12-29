// The Settings menu (Scenes/Home/SettingIndex.prefab, SettingIndexLayerController), opened by the
// menu bar's Settings button. SettingIndexLayerController.Awake, as recovered:
//   Master Profile -> MasterProfileLayerController, Game Options -> GameOptionLayerController,
//   Change Favorite Dress -> FavoriteDressSceneController (the button only shows once the
//   Setting_Favorite reward is earned; its NEW mark is UserSaveData.newFavoriteDressSetting),
//   News / Terms of Use / Licenses -> InformationWindow (a web view: the news URL,
//   terms.html, copyright_notation.html), Return to Title -> "Return to the Title Screen?".
// The screens opened here stay under the menu bar (order 10), except the web pages, which cover it.
using System;
using System.Collections;
using Dress.Core.Data;
using Rebuild.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rebuild.UI
{
    public static class SettingIndexScreen
    {
        /// MENU_SCRIPT "favorite" / "terms" / "licenses" press those buttons while this screen is open.
        public static System.Action PressGameOption;
        public static Action PressFavorite, PressTerms, PressLicenses, PressProfile, PressNews;

        public static IEnumerator Show(Transform parent, Action changed)
        {
            var canvas = UIUtil.Mount(ContentCatalog.I.settingIndexPrefab, "SettingIndex", 5, out var go);
            FontFallback.Restore(go.transform);
            UIUtil.FitMenuArea(go.transform.Find("SafeArea") as RectTransform);
            // the list waits off-screen (x +1080) for the controller's slide-in
            var list = go.transform.Find("SafeArea/Scroll View") as RectTransform;
            if (list) list.anchoredPosition = new Vector2(0, list.anchoredPosition.y);
            var c = go.GetComponent<Dress.Scenes.Home.SettingIndexLayerController>();
            Button B(string n) => GameData.Field<Button>(c, n);
            var user = SaveStore.User;

            bool favOpen = Completion.Has(AchievementId.Setting_Favorite);
            B("favoriteDressButton")?.gameObject.SetActive(favOpen);
            void RefreshNew() => GameData.Field<GameObject>(c, "favoriteDressButtonNew")?.SetActive(favOpen && user.newFavoriteDressSetting);
            RefreshNew();

            bool closed = false, busy = false;
            void Run(IEnumerator sub, bool fade = false)
            {
                if (busy) return;
                busy = true;
                if (!fade) canvas.gameObject.SetActive(false);
                parent.GetComponent<MonoBehaviour>().StartCoroutine(Wrap());
                IEnumerator Wrap()
                {
                    if (fade) yield return ScreenFader.Through(sub, () => { if (canvas) canvas.gameObject.SetActive(false); },
                        () => { if (canvas) canvas.gameObject.SetActive(true); }); // back under the closing black
                    else yield return sub;
                    if (canvas) canvas.gameObject.SetActive(true);
                    busy = false;
                    RefreshNew();
                    changed?.Invoke();
                }
            }
            B("closeButton")?.onClick.AddListener(() => closed = true);
            PressProfile = () => Run(MasterProfileScreen.Show(parent, changed), fade: true);
            B("masterProfileButton")?.onClick.AddListener(() => PressProfile());
            PressGameOption = () => Run(SettingsScreen.Show(parent, 6), fade: true);
            B("gameOptionButton")?.onClick.AddListener(() => PressGameOption());
            PressFavorite = () => Run(FavoriteDressScreen.Show(parent));
            B("favoriteDressButton")?.onClick.AddListener(() => PressFavorite());
            PressNews = () => Run(InformationScreen.ShowPage(InformationScreen.NewsUrl, "news"));
            B("informationButton")?.onClick.AddListener(() => PressNews());
            PressTerms = () => Run(InformationScreen.Show("terms", "terms"));
            PressLicenses = () => Run(InformationScreen.Show("copyright_notation", "licenses"));
            B("termsButton")?.onClick.AddListener(() => PressTerms());
            B("rightNotationButton")?.onClick.AddListener(() => PressLicenses());
            B("goToTitleButton")?.onClick.AddListener(() =>
                ConfirmWindow.Show(parent, "Return to the Title Screen?", "No", "Yes", // literals 6246/6247 (Japanese in V1.1, English since V1.2)
                ok => { if (ok) MenuFlow.ReturnToTitle(); }));
            Debug.Log($"[SettingIndex] opened (favorite dress {(favOpen ? "open" : "locked")}{(user.newFavoriteDressSetting ? ", NEW" : "")})");
            yield return UIUtil.Capture("settingindex");

            while (!closed && !HomeScreen.ClosingAll && canvas) yield return null;
            PressProfile = PressNews = PressFavorite = PressTerms = PressLicenses = null; PressGameOption = null;
            if (canvas) UnityEngine.Object.Destroy(canvas.gameObject);
        }
    }
}

// Change Favorite Dress (Scenes/FavoriteDress/FavoriteDressWindow.prefab, FavoriteDressSceneController),
// the Setting_Favorite reward (10% completion). FavoriteDressSceneController.Initialize, as recovered:
//   - a CostumeIcon (iconTemplatePrefab) per Mash dress (CharacterSetting.GetAllDress), Fluffy-Comfyism
//     only once the AdditionalDress reward is earned; a NEW effect where !DressFlag.IsFavoriteUsed;
//   - the current favourite (UserDataManager.GetDressId) moves to the front and carries the
//     FavoriteIcon overlay ("Favorite", or "Random Selection" with UserSaveData.FavoriteDressRandom),
//     whose RandomButton turns random selection on after "Your favorite dress has been set to random
//     selection. Is this okay?";
//   - tapping the favourite says "This dress is already set as your favorite."; any other dress opens
//     ChangeConfirmWindow (Current / After: name and flavour text) and Confirm stores it, turns random
//     off and reloads Home.
// Assumed: the NEW marks clear once the list has been shown (favoriteUsed), and the RandomButton
// turns random selection back off without asking when it is already on.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Dress.Core.Data;
using Dress.Scenes.DanceProgram;
using Rebuild.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rebuild.UI
{
    public static class FavoriteDressScreen
    {
        /// MENU_SCRIPT "dress:<id>" taps a dress and "random" the random button while this is open.
        public static Action<string> Pick;
        public static Action PressRandom;

        static string L(string s) => s.Replace("\r\n", "\n");

        public static IEnumerator Show(Transform parent)
        {
            var cat = ContentCatalog.I;
            var user = SaveStore.User;
            var canvas = UIUtil.Mount(cat.favoriteDressPrefab, "FavoriteDress", 70, out var go);
            foreach (var tmp in go.GetComponentsInChildren<TMP_Text>(true))
                if (tmp.GetComponentInParent<Button>(true)) FontFallback.Use(tmp);
            var c = go.GetComponent<Dress.Scenes.FavoriteDress.FavoriteDressSceneController>();
            T F<T>(string n) => GameData.Field<T>(c, n);
            var grid = F<GameObject>("gridView").transform;
            foreach (Transform t in grid) UnityEngine.Object.Destroy(t.gameObject);

            string current = CurrentFavorite();
            var dresses = Exhibition.Dresses(0).ToList();
            if (dresses.Remove(current)) dresses.Insert(0, current);
            var flags = new List<DressFlag>(SaveStore.UserEx.DressFlags ?? new DressFlag[0]);
            DressFlag Flag(string id)
            {
                var f = flags.Find(x => x != null && x.id == id);
                if (f == null) { f = new DressFlag { id = id, questUsed = new int[0] }; flags.Add(f); }
                return f;
            }

            bool closed = false, busy = false;
            var icons = new Dictionary<string, GameObject>();
            foreach (var id in dresses)
            {
                var ig = UnityEngine.Object.Instantiate(F<GameObject>("iconTemplatePrefab"), grid, false);
                var icon = ig.GetComponent<CostumeIcon>();
                var img = GameData.Field<Image>(icon, "icon");
                var sprite = cat.GetDressIcon(id);
                if (img && sprite) img.sprite = sprite;
                foreach (var n in new[] { "mask", "lockedText", "equipedText" }) GameData.Field<GameObject>(icon, n)?.SetActive(false);
                if (!Flag(id).favoriteUsed && F<GameObject>("newEffect"))
                {
                    var pos = GameData.Field<Transform>(icon, "slotNumberPositon") ?? ig.transform;
                    UnityEngine.Object.Instantiate(F<GameObject>("newEffect"), pos, false);
                }
                var b = ig.GetComponent<Button>() ?? GameData.Field<Button>(icon, "button");
                if (!b) { if (!ig.GetComponent<Graphic>()) ig.AddComponent<Image>().color = new Color(0, 0, 0, 0); b = ig.AddComponent<Button>(); }
                string dressId = id;
                b.onClick.AddListener(() => { if (!busy) parent.GetComponent<MonoBehaviour>().StartCoroutine(Tap(dressId)); });
                icons[id] = ig;
            }

            // the favourite's overlay and its random toggle
            Dress.Scenes.FavoriteDress.RandomButton random = null;
            if (icons.TryGetValue(current, out var favIcon))
            {
                // over the whole icon: the label centred, the random toggle in the top-right corner
                var fav = UnityEngine.Object.Instantiate(F<GameObject>("favoriteIconPrefab"), favIcon.transform, false);
                var frt = (RectTransform)fav.transform;
                frt.anchorMin = Vector2.zero; frt.anchorMax = Vector2.one;
                frt.offsetMin = frt.offsetMax = Vector2.zero;
                foreach (var tmp in fav.GetComponentsInChildren<TMP_Text>(true)) FontFallback.Use(tmp);
                random = fav.GetComponent<Dress.Scenes.FavoriteDress.RandomButton>();
                SetRandom(random, user.FavoriteDressRandom);
                PressRandom = () => { if (!busy) parent.GetComponent<MonoBehaviour>().StartCoroutine(ToggleRandom()); };
                GameData.Field<Button>(random, "button")?.onClick.AddListener(() => PressRandom());
            }

            // shown: the NEW marks are spent, and so is the Settings NEW mark
            foreach (var id in dresses) Flag(id).favoriteUsed = true;
            SaveStore.UserEx.DressFlags = flags.ToArray();
            user.newFavoriteDressSetting = false;
            SaveStore.SaveAll();
            HomeScreen.MenuBarChanged?.Invoke();

            F<Button>("backButton")?.onClick.AddListener(() => closed = true);
            F<Button>("cancelButton")?.onClick.AddListener(() => closed = true);
            Pick = id => { if (!busy) parent.GetComponent<MonoBehaviour>().StartCoroutine(Tap(id)); };
            Debug.Log($"[FavoriteDress] {dresses.Count} dresses, favorite {current}{(user.FavoriteDressRandom ? " (random)" : "")}");
            yield return UIUtil.Capture("favoritedress");

            IEnumerator Tap(string id)
            {
                busy = true;
                if (id == current)
                {
                    bool ok = false;
                    var name = GameData.Field<string>(GameData.Character(id), "costumeName");
                    ConfirmWindow.Show(parent, $"This dress is already set as your favorite.\n\n「{name}」", "Close", null, _ => ok = true);
                    yield return UIUtil.Capture("favorite_already");
                    while (!ok) yield return null;
                    busy = false;
                    yield break;
                }
                int answer = -1;
                yield return ChangeConfirm(current, id, a => answer = a);
                busy = false;
                if (answer != 1) yield break;
                user.FavoriteDress = id;
                user.FavoriteDressRandom = false;
                if (id == Completion.AdditionalDressId) user.newAdditionalDressFav = false;
                Greeting.ChangeDress = true; // Home greets with the dress's own line (UserDataManager.ChangeDressFlag)
                SaveStore.SaveAll();
                Debug.Log($"[FavoriteDress] favorite -> {id}");
                closed = true;
                MenuFlow.ReloadHome();
            }

            IEnumerator ToggleRandom()
            {
                busy = true;
                if (user.FavoriteDressRandom)
                {
                    user.FavoriteDressRandom = false;
                    SaveStore.SaveAll();
                    SetRandom(random, false);
                    Debug.Log("[FavoriteDress] random selection off");
                    busy = false;
                    yield break;
                }
                int answer = -1;
                ConfirmWindow.Show(parent, "Your favorite dress has been\nset to random selection\n\nIs this okay?", "Cancel", "OK", ok => answer = ok ? 1 : 0);
                yield return UIUtil.Capture("favorite_random");
                while (answer < 0) yield return null;
                busy = false;
                if (answer != 1) yield break;
                user.FavoriteDressRandom = true;
                SaveStore.SaveAll();
                SetRandom(random, true);
                Debug.Log("[FavoriteDress] random selection on");
                closed = true;
                MenuFlow.ReloadHome();
            }

            while (!closed && canvas) yield return null;
            Pick = null; PressRandom = null;
            if (canvas) UnityEngine.Object.Destroy(canvas.gameObject);
        }

        /// The dress Home shows (UserDataManager.GetDressId without the random pick): the saved
        /// favourite, else Mash's default.
        public static string CurrentFavorite()
        {
            var id = SaveStore.User.FavoriteDress;
            return !string.IsNullOrEmpty(id) && ContentCatalog.I.GetDress(id) != null ? id : "Ch001_0001";
        }

        /// The dress to show at Home: a random Mash dress with FavoriteDressRandom.
        public static string HomeDress()
        {
            if (!SaveStore.User.FavoriteDressRandom) return CurrentFavorite();
            var pool = Exhibition.Dresses(0);
            return pool.Length > 0 ? pool[UnityEngine.Random.Range(0, pool.Length)] : CurrentFavorite();
        }

        static void SetRandom(Dress.Scenes.FavoriteDress.RandomButton r, bool on)
        {
            if (!r) return;
            // RandomButton.SetActive: onImage shows with random on, offImage without
            GameData.Field<GameObject>(r, "onImage")?.SetActive(on);
            GameData.Field<GameObject>(r, "offImage")?.SetActive(!on);
        }

        // ChangeConfirmWindow.Display(before, after): dress1 = the current favourite, dress2 = the pick.
        static IEnumerator ChangeConfirm(string before, string after, Action<int> done)
        {
            var canvas = UIUtil.Mount(ContentCatalog.I.changeConfirmPrefab, "ChangeConfirm", 80, out var go);
            var backdrop = new GameObject("Dim", typeof(RectTransform), typeof(Image));
            backdrop.transform.SetParent(canvas.transform, false);
            backdrop.transform.SetAsFirstSibling();
            var brt = (RectTransform)backdrop.transform;
            brt.anchorMin = Vector2.zero; brt.anchorMax = Vector2.one; brt.offsetMin = brt.offsetMax = Vector2.zero;
            backdrop.GetComponent<Image>().color = new Color(0, 0, 0, 0.6f);
            foreach (var tmp in go.GetComponentsInChildren<TMP_Text>(true))
                if (tmp.GetComponentInParent<Button>(true)) FontFallback.Use(tmp);
            var w = go.GetComponent<Dress.Scenes.FavoriteDress.ChangeConfirmWindow>();
            void Set(string field, string text) { var t = GameData.Field<TextMeshProUGUI>(w, field); if (t) t.text = text; }
            var a = GameData.Character(before); var b = GameData.Character(after);
            Set("dress1Name", a ? GameData.Field<string>(a, "costumeName") : "");
            Set("dress1Flavour", a ? L(GameData.Field<string>(a, "flavorText") ?? "") : "");
            Set("dress2Name", b ? GameData.Field<string>(b, "costumeName") : "");
            Set("dress2Flavour", b ? L(GameData.Field<string>(b, "flavorText") ?? "") : "");
            int answer = -1;
            GameData.Field<Button>(w, "button1")?.onClick.AddListener(() => answer = 0);
            GameData.Field<Button>(w, "button2")?.onClick.AddListener(() => answer = 1);
            UnlockWindow.PressRight = () => answer = 1; // MENU_SCRIPT "ok"
            yield return UIUtil.Capture("favorite_confirm");
            while (answer < 0) yield return null;
            UnlockWindow.PressRight = null;
            UnityEngine.Object.Destroy(canvas.gameObject);
            done(answer);
        }
    }
}

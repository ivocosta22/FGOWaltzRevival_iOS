// Master Profile (Scenes/MasterProfile/MasterProfile.prefab, MasterProfileLayerController), from the
// menu bar's portrait or the Settings menu. It stays under the menu bar, which is hidden while the
// name, gender or skill window is up (Awake's handlers: HomeMenuBar.Hide / Show).
using System;
using System.Collections;
using Dress.Core.Data;
using Rebuild.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rebuild.UI
{
    public static class MasterProfileScreen
    {
        static Canvas open;
        public static bool IsOpen => open;

        public static IEnumerator Show(Transform parent, Action onNameChanged = null)
        {
            var prefab = ContentCatalog.I.masterProfilePrefab;
            if (prefab == null) { Debug.LogWarning("[Profile] prefab missing"); yield break; }
            var canvas = UIUtil.MakeCanvas("MasterProfile", 7);
            open = canvas;
            var go = UnityEngine.Object.Instantiate(prefab, canvas.transform, false);
            foreach (var gr in go.GetComponentsInChildren<GraphicRaycaster>(true)) UnityEngine.Object.Destroy(gr);
            foreach (var cs in go.GetComponentsInChildren<CanvasScaler>(true)) UnityEngine.Object.Destroy(cs);
            foreach (var nc in go.GetComponentsInChildren<Canvas>(true)) UnityEngine.Object.Destroy(nc);
            var rt = (RectTransform)go.transform;
            rt.localScale = Vector3.one;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            foreach (var a in go.GetComponentsInChildren<Animator>(true)) a.enabled = false;
            foreach (var cg in go.GetComponentsInChildren<CanvasGroup>(true)) cg.alpha = 1;
            var t = go.transform;
            FontFallback.Restore(t);
            UIUtil.FitSafeArea(UIUtil.Find(t, "container/Contents") as RectTransform);
            var host = canvas.gameObject.AddComponent<MonoBehaviourHost>();
            var p = SaveStore.Profile;
            var user = SaveStore.User;
            // the portraits keep their own proportions (the male one looked stretched in the 528x1500 box), as in SelectGender
            foreach (var n in new[] { "MasterM", "MasterF" })
                if (UIUtil.Find(t, "container/Contents/MasterImage/" + n)?.GetComponent<Image>() is Image im) im.preserveAspect = true;

            void Refresh()
            {
                UIUtil.SetText(t, "container/Contents/Panel/MasterNameText", string.IsNullOrEmpty(p.Name) ? "Master" : p.Name);
                bool female = p.Gender == 1;
                UIUtil.SetActive(t, "container/Contents/MasterImage/MasterM", !female);
                UIUtil.SetActive(t, "container/Contents/MasterImage/MasterF", female);
                UIUtil.SetText(t, "container/Contents/Panel/Gender/GenderText", female ? "FEMALE" : "MALE");
                UIUtil.SetText(t, "container/Contents/Panel/BirtyDay/BirthDayText",
                    p.BirthMonth > 0 ? $"{p.BirthMonth}/{p.BirthDay}" : "-");
                UIUtil.SetText(t, "container/Contents/Panel/DP/DPText", user.DP.ToString("N0"));
            }
            Refresh();

            // setProfile: the completion rate once the Exhibition is open, the crown at 100%
            bool ex = Progress.ExhibitionActive;
            float ratio = ex ? Completion.Ratio : 0;
            UIUtil.SetActive(t, "container/Contents/Panel/Achivement", ex);
            if (ex) UIUtil.SetText(t, "container/Contents/Panel/Achivement/ExRatioText", $"{ratio:0.0}%");
            UIUtil.SetActive(t, "container/Contents/Panel/MasterNameText/CompImage", ex && ratio >= 100f);
            Skills(t);

            bool closed = false;
            UIUtil.OnClick(t, "container/Contents/BackButton", () => closed = true);

            void Change(string what) { SaveStore.SaveAll(); Refresh(); onNameChanged?.Invoke(); Debug.Log($"[Profile] {what}"); }
            UIUtil.OnClick(t, "container/Contents/Panel/changeButtons/ChangeNameButtonHexS/ButtonNormal", () =>
                host.StartCoroutine(InsteadOfContents(t, ProfileSetup.Name(n => { p.Name = n; Change("name changed"); }, first: false, current: p.Name))));
            UIUtil.OnClick(t, "container/Contents/Panel/changeButtons/ChangeGenderButtonHexS/ButtonNormal", () =>
                host.StartCoroutine(InsteadOfContents(t, ProfileSetup.Gender(g => { p.Gender = g; Change($"gender changed to {(g == 1 ? "Female" : "Male")}"); }, first: false, current: p.Gender))));

            Debug.Log($"[Profile] opened: name={p.Name} gender={p.Gender}");
            yield return UIUtil.Capture("profile");
            while (!closed && !HomeScreen.ClosingAll) yield return null;
            yield return ScreenFader.CloseCover(); // opened through black: it leaves through black too
            HomeScreen.ShowMenuBar(true);
            Debug.Log("[Profile] closed");
            open = null;
            UnityEngine.Object.Destroy(canvas.gameObject);
        }

        /// The name and gender windows take the place of the profile's contents, over its background.
        static IEnumerator InsteadOfContents(Transform t, IEnumerator window)
        {
            UIUtil.SetActive(t, "container/Contents", false);
            HomeScreen.ShowMenuBar(false);
            yield return window;
            HomeScreen.ShowMenuBar(true);
            UIUtil.SetActive(t, "container/Contents", true);
        }

        /// The three Master Skills (DressSkillSetting 1..3): icon and name; a tap shows the SkillDialog.
        static void Skills(Transform t)
        {
            var cat = ContentCatalog.I;
            var dialog = UIUtil.Find(t, "container/SkillDialog");
            var d = dialog ? dialog.GetComponent<Dress.Scenes.MasterProfile.SkillDialog>() : null;
            T D<T>(string n) where T : class => d ? GameData.Field<T>(d, n) : null;
            void ShowDialog(bool on)
            {
                if (!dialog) return;
                dialog.gameObject.SetActive(on);
                HomeScreen.ShowMenuBar(!on);
            }
            if (dialog) dialog.gameObject.SetActive(false);
            D<Button>("closeButton")?.onClick.AddListener(() => ShowDialog(false));
            D<Button>("bgButton")?.onClick.AddListener(() => ShowDialog(false));

            var row = UIUtil.Find(t, "container/Contents/Panel/SkillButtons");
            for (int i = 0; row && i < row.childCount && cat.dressSkills != null && i < cat.dressSkills.Length; i++)
            {
                var s = cat.dressSkills[i];
                var b = row.GetChild(i).Find("Button")?.GetComponent<Button>();
                if (!s || !b) continue;
                var icon = cat.GetSkillIcon(GameData.Field<string>(s, "iconName"));
                string name = GameData.Field<string>(s, "dressSkillName");
                if (icon) b.GetComponent<Image>().sprite = icon;
                var label = b.GetComponentInChildren<TMP_Text>(true);
                if (label) label.text = name;
                b.onClick.AddListener(() =>
                {
                    var img = D<Image>("icon"); if (img && icon) img.sprite = icon;
                    void Set(string field, string text) { var x = D<TextMeshProUGUI>(field); if (x) x.text = text; }
                    Set("lvText", $"<color=#FFFF00>Lv.</color>{GameData.Field<int>(s, "level")}");
                    Set("nameText", name);
                    Set("tensionLvText", Rebuild.Dance.InfoPanelView.AvailableAt(GameData.Field<int>(s, "minTensionLevel"), GameData.Field<int>(s, "maxTensionLevel")));
                    Set("descriptionText", GameData.Field<string>(s, "description"));
                    ShowDialog(true);
                });
            }
        }

        /// MENU_SCRIPT "skill:<n>": taps a skill of the open profile.
        public static void TestSkill(int n)
        {
            var row = GameObject.Find("MasterProfile/MasterProfile(Clone)/container/Contents/Panel/SkillButtons");
            if (row) row.transform.GetChild(n - 1).Find("Button").GetComponent<Button>().onClick.Invoke();
        }

        /// MENU_SCRIPT "gender" / "name": presses the profile's button; "press:<object>": any button by name.
        public static void TestChange(string which)
        {
            var b = GameObject.Find($"MasterProfile/MasterProfile(Clone)/container/Contents/Panel/changeButtons/Change{which}ButtonHexS/ButtonNormal");
            if (b) b.GetComponent<Button>().onClick.Invoke(); else Debug.LogWarning($"[Profile] no {which} button");
        }
    }

    public class MonoBehaviourHost : MonoBehaviour { }
}

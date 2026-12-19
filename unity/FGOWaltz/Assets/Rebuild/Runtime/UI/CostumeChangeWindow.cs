// Dress change for one slot of an Exhibition quest (Scenes/DanceProgram/CostumeChangeWindow.prefab,
// CostumeChangeScene). CostumeChangeScene.Initialize, as recovered: a CostumeIcon
// (GameObject/CostumeIcon.prefab) per dress of the servant (CharacterSetting.GetAllDress); the dress
// in this slot gets the EquipIcon; dresses worn in other slots are marked "Equipped" with their
// SlotNumber; the selected dress shows as a CostumeBanner in SelectedArea; sub slots get an
// UnequipButton. Picking a dress worn elsewhere swaps the two (the original asks first with
// CostumeSwapConfirmWindow; not rebuilt). Confirm stores the choice in QuestData.ActorIdsList.
// Not rebuilt: the NEW effect (DressFlag.IsQuestUsed), additional-dress gating (Achievement).
using System;
using System.Collections;
using Dress.Scenes.DanceProgram;
using Rebuild.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rebuild.UI
{
    public static class CostumeChangeWindow
    {
        static readonly string[] SlotLabels = { "Main", "Sub 1", "Sub 2", "Sub 3" }; // SlotNumber.numbers

        /// MENU_SCRIPT "dress:<id>" picks a dress and "start" confirms, while this window is open.
        public static Action<string> Pick;
        public static Action Confirm;

        public static IEnumerator Show(Transform parent, int questId, int slot, Action closed)
        {
            var cat = ContentCatalog.I;
            var canvas = UIUtil.MakeCanvas("CostumeChange", 70);
            var go = UnityEngine.Object.Instantiate(cat.costumeChangePrefab, canvas.transform, false);
            foreach (var gr in go.GetComponentsInChildren<GraphicRaycaster>(true)) UnityEngine.Object.Destroy(gr);
            foreach (var cs in go.GetComponentsInChildren<CanvasScaler>(true)) UnityEngine.Object.Destroy(cs);
            foreach (var nc in go.GetComponentsInChildren<Canvas>(true)) UnityEngine.Object.Destroy(nc);
            var rt = (RectTransform)go.transform;
            rt.localScale = Vector3.one;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            foreach (var a in go.GetComponentsInChildren<Animator>(true)) a.enabled = false;
            foreach (var cg in go.GetComponentsInChildren<CanvasGroup>(true)) cg.alpha = 1;
            foreach (var tmp in go.GetComponentsInChildren<TMP_Text>(true))
                if (tmp.GetComponentInParent<Button>(true)) FontFallback.Use(tmp);

            var scene = go.GetComponent<CostumeChangeScene>();
            T F<T>(string n) => GameData.Field<T>(scene, n);
            var title = F<TextMeshProUGUI>("title");
            if (title) title.text = slot == 0 ? "Main Dress Settings" : "Sub Dress Settings";
            var grid = F<GameObject>("gridView").transform;
            var selectedArea = F<Transform>("selectedArea");
            var servant = SaveStore.QuestState(questId).Setting.servantId == 1 ? 1 : 0;
            var ids = Exhibition.ActorIds(questId);
            string pending = ids[slot];
            var icons = new System.Collections.Generic.List<(string id, CostumeIcon icon)>();
            foreach (Transform c in grid) UnityEngine.Object.Destroy(c.gameObject);

            void Refresh()
            {
                for (int c = selectedArea.childCount - 1; c >= 0; c--) UnityEngine.Object.Destroy(selectedArea.GetChild(c).gameObject);
                var banner = UnityEngine.Object.Instantiate(F<GameObject>("costumeBannerPrefab"), selectedArea, false);
                QuestSettingWindow.Fill(banner, slot, pending);
                foreach (var (id, icon) in icons)
                {
                    var t = icon.transform;
                    foreach (var pos in new[] { "equipIconPositon", "slotNumberPositon", "unequipButtonPosition" })
                    {
                        var p = GameData.Field<Transform>(icon, pos);
                        if (p) for (int c = p.childCount - 1; c >= 0; c--) UnityEngine.Object.Destroy(p.GetChild(c).gameObject);
                    }
                    int other = Array.IndexOf(ids, id);
                    bool elsewhere = other >= 0 && other != slot && id != pending;
                    GameData.Field<GameObject>(icon, "equipedText")?.SetActive(elsewhere);
                    GameData.Field<GameObject>(icon, "lockedText")?.SetActive(false);
                    GameData.Field<GameObject>(icon, "mask")?.SetActive(elsewhere);
                    if (elsewhere) Place(F<GameObject>("slotNumberPrefab"), icon, "slotNumberPositon", g =>
                    {
                        var label = g.GetComponentInChildren<TMP_Text>(true);
                        if (label) label.text = SlotLabels[other];
                    });
                    if (id == pending)
                    {
                        Place(F<GameObject>("equipIconPrefab"), icon, "equipIconPositon", null);
                        if (slot > 0) Place(F<GameObject>("unequipButtonPrefab"), icon, "unequipButtonPosition", g =>
                        {
                            var b = g.GetComponentInChildren<Button>(true);
                            foreach (var tmp in g.GetComponentsInChildren<TMP_Text>(true)) FontFallback.Use(tmp);
                            if (b) b.onClick.AddListener(() => { pending = ""; Refresh(); });
                        });
                    }
                }
            }

            foreach (var id in Exhibition.Dresses(servant))
            {
                var ig = UnityEngine.Object.Instantiate(F<GameObject>("iconTemplatePrefab"), grid, false);
                var icon = ig.GetComponent<CostumeIcon>();
                var img = GameData.Field<Image>(icon, "icon");
                var sprite = cat.GetDressIcon(id);
                if (img && sprite) img.sprite = sprite;
                var b = ig.GetComponent<Button>();
                if (!b) { if (!ig.GetComponent<Graphic>()) ig.AddComponent<Image>().color = new Color(0, 0, 0, 0); b = ig.AddComponent<Button>(); }
                string dressId = id;
                b.onClick.AddListener(() => { pending = dressId; Refresh(); });
                icons.Add((id, icon));
            }
            Refresh();
            UIUtil.EnsureEventSystem();

            int result = -1;
            F<Button>("backButton")?.onClick.AddListener(() => result = 0);
            F<Button>("backdropButton")?.onClick.AddListener(() => result = 0);
            F<Button>("decideButton")?.onClick.AddListener(() => result = 1);
            Pick = id => { pending = id; Refresh(); };
            Confirm = () => result = 1;
            Debug.Log($"[CostumeChange] quest {questId} slot {slot}: {icons.Count} dresses, current '{pending}'");
            if (Environment.GetEnvironmentVariable("MENU_RETURN_CAP") == "1")
            {
                yield return new WaitForSeconds(0.5f);
                yield return new WaitForEndOfFrame();
                var tex = ScreenCapture.CaptureScreenshotAsTexture();
                System.IO.File.WriteAllBytes(System.IO.Path.Combine(Application.persistentDataPath, "menu_costumechange.png"), tex.EncodeToPNG());
                UnityEngine.Object.Destroy(tex);
            }
            while (result < 0) yield return null;
            Pick = null; Confirm = null;
            if (result == 1 && pending != ids[slot] && (slot > 0 || !string.IsNullOrEmpty(pending)))
            {
                Exhibition.SetActor(questId, slot, pending);
                Debug.Log($"[CostumeChange] slot {slot} -> '{pending}': {string.Join(", ", Exhibition.ActorIds(questId))}");
            }
            UnityEngine.Object.Destroy(canvas.gameObject);
            closed();
        }

        static void Place(GameObject prefab, CostumeIcon icon, string field, Action<GameObject> setup)
        {
            var p = GameData.Field<Transform>(icon, field);
            if (prefab == null || p == null) return;
            var g = UnityEngine.Object.Instantiate(prefab, p, false);
            setup?.Invoke(g);
        }
    }
}

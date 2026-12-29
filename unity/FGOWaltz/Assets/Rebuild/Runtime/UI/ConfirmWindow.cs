// Two-button dialog on the original CommonWindow.prefab (CommonWindowController is a stub).
using System;
using Dress.Core.Sound;
using Rebuild.Data;
using UnityEngine;

namespace Rebuild.UI
{
    public static class ConfirmWindow
    {
        // Button sounds: CommonWindowController sets them per window (its ButtonSePlayers are 0 in
        // the prefab). Its defaults: CreateDouble button1 SYSTEM_CANCEL / button2 SYSTEM_OK2,
        // CreateSingle button1 SYSTEM_OK2; the quest start dialog (DanceProgramSetting) passes the
        // same 303 / 302.
        public static GameObject Show(Transform parent, string text, string no, string yes, Action<bool> done,
            SeConstants? noSe = null, SeConstants? yesSe = null,   // null: those defaults; NONE: silent
            string title = null, bool backdrop = true)   // backdrop: off where something else dims (the pause menu)
        {
            var noSound = noSe ?? (yes != null ? SeConstants.SYSTEM_CANCEL : SeConstants.SYSTEM_OK2);
            var yesSound = yesSe ?? SeConstants.SYSTEM_OK2;
            var go = UnityEngine.Object.Instantiate(ContentCatalog.I.commonWindowPrefab, parent);
            var t = go.transform;
            go.GetComponent<Canvas>().sortingOrder = 100;
            foreach (var a in go.GetComponentsInChildren<Animator>(true)) a.enabled = false; // its open animation starts hidden
            foreach (var cg in go.GetComponentsInChildren<CanvasGroup>(true)) cg.alpha = 1;
            const string w = "SafeArea/Layout/Window/WindowMBackground";
            UIUtil.SetActive(t, $"{w}/ContentArea/TitleArea", title != null);
            if (title != null) UIUtil.SetText(t, $"{w}/ContentArea/TitleArea", title);
            UIUtil.SetText(t, $"{w}/ContentArea/TextArea", text);
            UIUtil.SetText(t, $"{w}/ButtonArea /ButtonM/Text (TMP)", no);
            UIUtil.SetActive(t, $"{w}/ButtonArea /ButtonM (1)", yes != null);
            if (yes != null) UIUtil.SetText(t, $"{w}/ButtonArea /ButtonM (1)/Text (TMP)", yes);
            // TextFont-B-Fallback's exported atlas doesn't match its glyph table ("Cancel" drew as "a! e")
            foreach (var b in new[] { $"{w}/ButtonArea /ButtonM/Text (TMP)", $"{w}/ButtonArea /ButtonM (1)/Text (TMP)" })
                FontFallback.Use(t.Find(b)?.GetComponent<TMPro.TMP_Text>());
            if (backdrop) WindowMotion.AddBackdrop(t);
            var motion = WindowMotion.Add(go);
            motion.Open();
            void Finish(bool ok, SeConstants se)
            {
                if (motion.Closing) return;
                Rebuild.Audio.Sound.Se(se);
                motion.Close(() => { UnityEngine.Object.Destroy(go); done?.Invoke(ok); });
            }
            UIUtil.OnClick(t, $"{w}/ButtonArea /ButtonM", () => Finish(false, noSound));
            if (yes != null) UIUtil.OnClick(t, $"{w}/ButtonArea /ButtonM (1)", () => Finish(true, yesSound));
            UIUtil.EnsureEventSystem();
            return go;
        }
    }
}

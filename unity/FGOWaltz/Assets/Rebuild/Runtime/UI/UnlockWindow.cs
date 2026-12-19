// The Exhibition unlock dialogs on the original UnlockConfirmWindow.prefab (Scenes/DanceProgram/Modal).
// The three UnlockConfirmWindow initializers, rebuilt from their string literals and fields
// (textArea, dpText1/dp1, dpText2/dp2 in dp2Group, button1/button2):
//   InitializeLackDP:        "You do not have enough DP to unlock.", Current DP / DP Req. (red)
//   InitializeUnlockConfirm: "N DP will be consumed to unlock「song」's「option」Is this okay?",
//                            Current DP / Remaining DP, Cancel + Confirm
//   InitializeUnlocked:      "「song」's「option」has been unlocked.", Current C.R. "{0:0.0}％" /
//                            Next C.R. Reward "N％"
// The colour of the short DP ("<color={0}>") isn't recovered; red is assumed.
using System;
using Dress.Scenes.DanceProgram;
using Rebuild.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rebuild.UI
{
    public static class UnlockWindow
    {
        const string Space = "<space=-0.6em>";

        /// The open window's right button (or its only one); MENU_SCRIPT "ok".
        public static Action PressRight;

        public static void LackDP(int myDp, int unlockDp, Action done) =>
            Show("You do not have enough DP to unlock.", "Current DP", myDp.ToString("#,0"),
                "DP Req.", $"<color=#FF5A5A>{unlockDp:#,0}</color>", "Close", null, _ => done?.Invoke());

        public static void Confirm(string song, string option, int myDp, int unlockDp, Action<bool> done) =>
            Show($"{unlockDp:#,0} DP will be consumed to unlock\n{Space}「{song}」{Space}'s\n「{option}」\nIs this okay?",
                "Current DP", myDp.ToString("#,0"), "Remaining DP", (myDp - unlockDp).ToString("#,0"), "Cancel", "Confirm", done);

        public static void Unlocked(string song, string option, float ratio, int next, Action done) =>
            Show($"{Space}「{song}」{Space}'s\n「{option}」\nhas been unlocked.",
                "Current C.R.", ratio.ToString("0.0") + "％", "Next C.R. Reward", next >= 100 && ratio >= 100 ? null : $"{next}％",
                "Close", null, _ => done?.Invoke());

        static void Show(string text, string label1, string value1, string label2, string value2, string left, string right, Action<bool> done)
        {
            var canvas = UIUtil.MakeCanvas("UnlockConfirmWindow", 80);
            var go = UnityEngine.Object.Instantiate(ContentCatalog.I.unlockConfirmPrefab, canvas.transform, false);
            foreach (var gr in go.GetComponentsInChildren<GraphicRaycaster>(true)) UnityEngine.Object.Destroy(gr);
            foreach (var cs in go.GetComponentsInChildren<CanvasScaler>(true)) UnityEngine.Object.Destroy(cs);
            foreach (var nc in go.GetComponentsInChildren<Canvas>(true)) UnityEngine.Object.Destroy(nc);
            var rt = (RectTransform)go.transform;
            rt.localScale = Vector3.one;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            foreach (var a in go.GetComponentsInChildren<Animator>(true)) a.enabled = false;
            foreach (var cg in go.GetComponentsInChildren<CanvasGroup>(true)) cg.alpha = 1;
            // a dim behind the window, as the modal layer gives it
            var dim = new GameObject("Dim", typeof(RectTransform), typeof(Image));
            dim.transform.SetParent(canvas.transform, false);
            dim.transform.SetAsFirstSibling();
            var drt = (RectTransform)dim.transform;
            drt.anchorMin = Vector2.zero; drt.anchorMax = Vector2.one; drt.offsetMin = drt.offsetMax = Vector2.zero;
            dim.GetComponent<Image>().color = new Color(0, 0, 0, 0.6f);

            var w = go.GetComponent<UnlockConfirmWindow>();
            T F<T>(string n) => GameData.Field<T>(w, n);
            void Set(string field, string s) { var t = F<TextMeshProUGUI>(field); if (t) t.text = s ?? ""; }
            Set("textArea", text);
            Set("dpText1", label1); Set("dp1", value1);
            Set("dpText2", label2); Set("dp2", value2);
            F<GameObject>("dp2Group")?.SetActive(value2 != null);
            Set("button1Text", left);
            var b1 = F<Button>("button1"); var b2 = F<Button>("button2");
            b2?.gameObject.SetActive(right != null);
            if (right != null) Set("button2Text", right);
            foreach (var f in new[] { "button1Text", "button2Text" }) FontFallback.Use(F<TextMeshProUGUI>(f));

            void Finish(bool ok)
            {
                PressRight = null;
                UnityEngine.Object.Destroy(canvas.gameObject);
                done?.Invoke(ok);
            }
            b1?.onClick.AddListener(() => Finish(false));
            b2?.onClick.AddListener(() => Finish(true));
            PressRight = () => Finish(right != null);
            Debug.Log($"[Unlock] {text.Replace("\n", " ")} | {label1} {value1} | {label2} {value2}");
        }
    }
}

// A DOTween Pro DOTweenAnimation, rebuilt. The original component (DOTweenPro.Scripts.dll) isn't in the
// project, so its serialized settings are lost at load; ContentCatalogBuilder.ConvertTweens reads them
// from the prefab YAML into this component (same field names and enum values as DOTweenAnimation).
// Play() builds the same tween with DOTween (free): Move/LocalMove/Rotate/LocalRotate/Scale/Color/Fade/
// UIWidthHeight and the punch/shake types; delay, ease (or easeCurve), loops, isFrom, isRelative.
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Rebuild.UI
{
    public class TweenSpec : MonoBehaviour
    {
        // DOTweenAnimation.AnimationType / TargetType
        public int animationType, targetType;
        public string targetPath;   // child-index path from this object to the tween target ("" = self)
        public float delay, duration;
        public int easeType;        // DG.Tweening.Ease
        public AnimationCurve easeCurve;
        public int loopType, loops = 1;
        public string id;
        public bool isRelative, isFrom, autoPlay, autoKill = true;
        public float endValueFloat;
        public Vector3 endValueV3;
        public Vector2 endValueV2;
        public Color endValueColor = Color.white;
        public float optionalFloat0;
        public int optionalInt0;
        public bool optionalBool0;

        Tween tween;

        Transform Target()
        {
            var t = transform;
            if (!string.IsNullOrEmpty(targetPath))
                foreach (var s in targetPath.Split('/'))
                {
                    int i = int.Parse(s);
                    if (i < 0 || i >= t.childCount) return transform;
                    t = t.GetChild(i);
                }
            return t;
        }

        /// Builds and starts the tween (restarting it if it already ran).
        public Tween Play()
        {
            if (tween != null && tween.IsActive()) tween.Kill(true);
            var t = Target();
            var rt = t as RectTransform;
            Tween tw = null;
            switch (animationType)
            {
                case 1: tw = rt && targetType == 5 ? DOTween.To(() => rt.anchoredPosition3D, v => rt.anchoredPosition3D = v, endValueV3, duration) : t.DOMove(endValueV3, duration); break;
                case 2: tw = t.DOLocalMove(endValueV3, duration); break;
                case 3: tw = t.DORotate(endValueV3, duration, (RotateMode)optionalInt0); break;
                case 4: tw = t.DOLocalRotate(endValueV3, duration, (RotateMode)optionalInt0); break;
                case 5: tw = t.DOScale(optionalBool0 ? Vector3.one * endValueFloat : endValueV3, duration); break;
                case 6:
                    if (t.GetComponent<Graphic>() is Graphic g6) tw = DOTween.To(() => g6.color, c => g6.color = c, endValueColor, duration);
                    break;
                case 7:
                    if (targetType == 2 && t.GetComponent<CanvasGroup>() is CanvasGroup cg) tw = Fade(cg, endValueFloat, duration);
                    else if (t.GetComponent<Graphic>() is Graphic g7) tw = Fade(g7, endValueFloat, duration);
                    else if (t.GetComponent<CanvasGroup>() is CanvasGroup cg2) tw = Fade(cg2, endValueFloat, duration);
                    break;
                case 9: tw = t.DOPunchPosition(endValueV3, duration, optionalInt0, optionalFloat0, optionalBool0); break;
                case 10: tw = t.DOPunchRotation(endValueV3, duration, optionalInt0, optionalFloat0); break;
                case 11: tw = t.DOPunchScale(endValueV3, duration, optionalInt0, optionalFloat0); break;
                case 12: tw = t.DOShakePosition(duration, endValueV3, optionalInt0, optionalFloat0, optionalBool0); break;
                case 13: tw = t.DOShakeRotation(duration, endValueV3, optionalInt0, optionalFloat0); break;
                case 14: tw = t.DOShakeScale(duration, endValueV3, optionalInt0, optionalFloat0); break;
                case 21: if (rt) tw = DOTween.To(() => rt.sizeDelta, v => rt.sizeDelta = v, endValueV2, duration); break;
            }
            if (tw == null) return null;
            tw.SetDelay(delay).SetLoops(loops, (LoopType)loopType).SetAutoKill(autoKill);
            if (easeType == (int)Ease.INTERNAL_Custom && easeCurve != null && easeCurve.length > 0) tw.SetEase(easeCurve);
            else tw.SetEase((Ease)easeType);
            if (isRelative) tw.SetRelative(true);
            if (isFrom && tw is Tweener tr) tr.From(isRelative);
            tween = tw;
            return tw;
        }

        // Assets/Plugins/DOTween.Modules.dll is a decompiler stub (its DOFade/DOColor/DOAnchorPos/
        // DOSizeDelta return null), so the UI tweens are built on DOTween's core To() here.
        static Tween Fade(CanvasGroup cg, float to, float d) => DOTween.To(() => cg.alpha, a => cg.alpha = a, to, d).SetTarget(cg);
        static Tween Fade(Graphic g, float to, float d) =>
            DOTween.To(() => g.color.a, a => { var c = g.color; c.a = a; g.color = c; }, to, d).SetTarget(g);

        public void Kill(bool complete = false) { if (tween != null && tween.IsActive()) tween.Kill(complete); tween = null; }

        /// Plays every TweenSpec under root (optionally only those with the given DOTween id).
        /// Returns the longest delay + duration × loops, in seconds.
        public static float PlayAll(GameObject root, string onlyId = null)
        {
            float longest = 0;
            if (!root) return 0;
            foreach (var s in root.GetComponentsInChildren<TweenSpec>(true))
            {
                if (onlyId != null && s.id != onlyId) continue;
                if (s.Play() != null) longest = Mathf.Max(longest, s.delay + s.duration * Mathf.Max(1, s.loops));
            }
            return longest;
        }

        public static void KillAll(GameObject root, bool complete = false)
        {
            if (!root) return;
            foreach (var s in root.GetComponentsInChildren<TweenSpec>(true)) s.Kill(complete);
        }
    }
}

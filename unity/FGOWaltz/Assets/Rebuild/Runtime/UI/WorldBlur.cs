// HomeSceneController.pauseWorld's ScreenEffectBlur: the 3D world (not the UI) slightly blurred while a
// menu screen or the tutorial mask is over it. A canvas under every other one (all overlay canvases sit
// at 0 or above) blurs only what the cameras drew. It comes and goes over screenEffectBlurFrame frames.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Rebuild.UI
{
    public class WorldBlur : MonoBehaviour
    {
        const float Seconds = 3 / 60f; // Home.unity: screenEffectBlurFrame 3

        static readonly HashSet<object> owners = new HashSet<object>();
        static WorldBlur instance;

        Material material;
        float radius, weight;

        /// On while anyone asks for it.
        public static void Set(object owner, bool on)
        {
            if (on) owners.Add(owner); else owners.Remove(owner);
            if (owners.Count > 0 && !instance) instance = Create();
        }

        static WorldBlur Create()
        {
            var sh = Resources.Load<Shader>("Shaders/UIBlurDim");
            if (!sh || !sh.isSupported) return null;
            var c = UIUtil.MakeCanvas("WorldBlur", -500);
            Destroy(c.GetComponent<GraphicRaycaster>());
            var img = new GameObject("Blur", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            img.transform.SetParent(c.transform, false);
            var rt = (RectTransform)img.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            var b = c.gameObject.AddComponent<WorldBlur>();
            b.material = new Material(sh);
            b.radius = b.material.GetFloat("_Radius");
            b.material.SetFloat("_Radius", 0);
            var i = img.GetComponent<Image>();
            i.color = new Color(0, 0, 0, 0); // blur only
            i.material = b.material;
            i.raycastTarget = false;
            // its colour is fully transparent (blur only): the CanvasRenderer would skip it
            img.GetComponent<CanvasRenderer>().cullTransparentMesh = false;
            return b;
        }

        void Update()
        {
            bool on = owners.Count > 0;
            weight = Mathf.MoveTowards(weight, on ? 1 : 0, Time.unscaledDeltaTime / Seconds);
            material.SetFloat("_Radius", radius * weight);
            if (!on && weight <= 0) { instance = null; Destroy(gameObject); }
        }

        void OnDestroy() { if (instance == this) instance = null; if (material) Destroy(material); }
    }
}

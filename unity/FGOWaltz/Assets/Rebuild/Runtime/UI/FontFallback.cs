// The original TMP font assets are dynamic: the game added glyphs to their atlases at runtime from
// the source fonts. The export keeps only the glyphs present when the bundles were built, and their
// source-font references are broken (missing, or a GUID shared by two files), so other characters
// render as gaps ("a! e" for "Cancel"). A dynamic font asset made from FOT-NewRodinPro-DB (the
// game's text font) is added to TMP's global fallback list, so missing glyphs come from it.
using TMPro;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace Rebuild.UI
{
    public static class FontFallback
    {
        static TMP_FontAsset fallback;
        public static TMP_FontAsset Asset { get { Ensure(); return fallback; } }

        /// For texts whose original font asset maps characters to the wrong atlas regions (its glyph
        /// table and atlas texture come from different snapshots): draw them with the fallback.
        public static void Use(TMP_Text t)
        {
            if (t == null) return;
            // the menus' texts are TextFont-B (FOT-Skip Std B) in the original: its face when available
            if (Skip != null) { var c = t.color; t.font = Skip; t.fontSharedMaterial = Skip.material; t.color = c; return; }
            if (Asset == null) return;
            var color = t.color;
            t.font = Asset;
            t.fontSharedMaterial = Asset.material;
            t.color = color;
        }

        static readonly System.Collections.Generic.Dictionary<Material, Material> outlined = new System.Collections.Generic.Dictionary<Material, Material>();

        /// Use, keeping the look of the text's original material (TextFont-B-BlackBorder's thick outline):
        /// a copy of it on Skip's atlas, its dilate and outline rescaled, as a distance-field unit is a
        /// different share of the letter there (gradient 5 at point size 33, Skip's 10 at 90).
        public static void UseOutlined(TMP_Text t)
        {
            if (t == null || Skip == null || t.font == Skip) return;
            var src = t.fontSharedMaterial;
            float size = t.font ? t.font.faceInfo.pointSize : 0;
            if (!src || size <= 0 || !src.HasProperty(ShaderUtilities.ID_OutlineWidth) || !src.HasProperty(ShaderUtilities.ID_GradientScale)) { Use(t); return; }
            if (!outlined.TryGetValue(src, out var m) || !m)
            {
                var own = Skip.material;
                m = new Material(src) { name = src.name + " (Skip B)" };
                float gs = own.GetFloat(ShaderUtilities.ID_GradientScale);
                m.SetTexture(ShaderUtilities.ID_MainTex, Skip.atlasTexture);
                m.SetFloat(ShaderUtilities.ID_GradientScale, gs);
                m.SetFloat(ShaderUtilities.ID_TextureWidth, own.GetFloat(ShaderUtilities.ID_TextureWidth));
                m.SetFloat(ShaderUtilities.ID_TextureHeight, own.GetFloat(ShaderUtilities.ID_TextureHeight));
                // the share of the field the shader gives to dilate + outline (TMP's ScaleRatioA)
                float from = src.GetFloat(ShaderUtilities.ID_GradientScale), ratio = (from - 1) / from, skipRatio = (gs - 1) / gs;
                float k = from / size / (gs / Skip.faceInfo.pointSize) * ratio / skipRatio;
                m.SetFloat(ShaderUtilities.ID_FaceDilate, src.GetFloat(ShaderUtilities.ID_FaceDilate) * k);
                m.SetFloat(ShaderUtilities.ID_OutlineWidth, src.GetFloat(ShaderUtilities.ID_OutlineWidth) * k);
                m.SetFloat(ShaderUtilities.ID_WeightNormal, 0);
                m.SetFloat(ShaderUtilities.ID_WeightBold, 0);   // it would shrink the ratio (no bold here)
                outlined[src] = m;
                Debug.Log($"[FontFallback] {m.name}: dilate {m.GetFloat(ShaderUtilities.ID_FaceDilate):F2}, outline {m.GetFloat(ShaderUtilities.ID_OutlineWidth):F2}");
            }
            var color = t.color;
            t.font = Skip;
            t.fontSharedMaterial = m;
            t.color = color;
        }

        static TMP_FontAsset skip;
        /// TextFont-B's face (FOT-Skip Std B) as a dynamic font asset: the exported TextFont-B assets'
        /// glyph tables do not match their atlases (garbled or replaced by LiberationSans).
        public static TMP_FontAsset Skip
        {
            get
            {
                if (skip) return skip;
                // loaded from the file: B and M share the family name "FOT-Skip Std", and the player
                // resolved the imported B Font to the lighter M (seen on device)
                string path = System.IO.Path.Combine(Application.streamingAssetsPath, "Fonts/SkipStd-B.otf");
                skip = TMP_FontAsset.CreateFontAsset(path, 0, 90, 9, GlyphRenderMode.SDFAA, 2048, 2048);
                if (!skip)
                {
                    var f = Rebuild.Data.ContentCatalog.I ? Rebuild.Data.ContentCatalog.I.skipFont : null;
                    if (!f) return null;
                    skip = TMP_FontAsset.CreateFontAsset(f, 90, 9, GlyphRenderMode.SDFAA, 2048, 2048, AtlasPopulationMode.Dynamic, true);
                }
                skip.name = "Rebuild Skip B";
                // the original TextFont-B face metrics (point size 33: line 39.6, ascent 29.04, descent
                // -3.96); the OTF's own were shorter and the prefabs' line spacing made lines overlap
                var fi = skip.faceInfo;
                float k = fi.pointSize / 33f;
                fi.lineHeight = 39.6f * k; fi.ascentLine = 29.04f * k; fi.descentLine = -3.96f * k;
                fi.capLine = 27f * k; fi.meanLine = 18f * k;
                skip.faceInfo = fi;
                Debug.Log($"[FontFallback] Skip B from {path}: point {fi.pointSize}");
                if (Asset) skip.fallbackFontAssetTable = new System.Collections.Generic.List<TMP_FontAsset> { Asset };
                return skip;
            }
        }

        /// Every text under root drawn with a TextFont-B asset (FOT-Skip Std): the dynamic Skip face,
        /// same colour and size.
        public static void UseSkip(Transform root, bool all = false)
        {
            if (!root || Skip == null) return;
            foreach (var t in root.GetComponentsInChildren<TMP_Text>(true))
            {
                string fn = t.font ? t.font.name : "";
                // all: every text but the titles (DialogTitle*, TsukuMin), button labels and number fonts, as on Android
                bool take = fn.StartsWith("TextFont-B") && !fn.Contains("Tsukumin")
                    || all && !fn.StartsWith("DialogTitle") && !fn.StartsWith("ButtonFont") && !fn.Contains("Tsukumin") && !fn.Contains("TSUKUMIN") && !fn.StartsWith("number") && !fn.StartsWith("Rebuild Skip");
                if (!take) continue;
                var color = t.color;
                t.font = Skip;
                t.fontSharedMaterial = Skip.material;
                t.color = color;
            }
        }

        /// Every text under root as the prefab has it: the TextFont-B ones on the Skip face with their own
        /// material's outline and face texture, the others (ButtonFont, TextFont-D: intact) as they are.
        public static void Restore(Transform root)
        {
            foreach (var t in root.GetComponentsInChildren<TMP_Text>(true))
            {
                string fn = t.font ? t.font.name : "", mn = t.fontSharedMaterial ? t.fontSharedMaterial.name : "";
                if (!fn.StartsWith("TextFont-B")) FixShader(t);
                else if (mn.Contains("Border") || mn.Contains("Shadow") || mn.Contains("Index")) UseOutlined(t);
                else Use(t);
            }
        }

        /// A text whose material has a missing or unsupported shader (drawn magenta): a copy of the
        /// material on the fallback font's TMP shader.
        public static void FixShader(TMP_Text t)
        {
            if (t == null || Asset == null) return;
            var m = t.fontSharedMaterial;
            if (m != null && m.shader != null && m.shader.isSupported && m.shader.name != "Hidden/InternalErrorShader") return;
            var color = t.color;
            var copy = m != null ? new Material(m) : new Material(Asset.material);
            copy.shader = Asset.material.shader;
            t.fontSharedMaterial = copy;
            t.color = color;
            Debug.Log($"[FontFallback] {t.name}: shader replaced ({(m ? m.name : "none")})");
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void Ensure()
        {
            if (fallback != null) return;
            var font = Rebuild.Data.ContentCatalog.I ? Rebuild.Data.ContentCatalog.I.fallbackFont : null;
            if (font == null) { Debug.LogWarning("[FontFallback] no fallback font in the catalog"); return; }
            fallback = TMP_FontAsset.CreateFontAsset(font, 90, 9, GlyphRenderMode.SDFAA, 2048, 2048, AtlasPopulationMode.Dynamic, true);
            fallback.name = "Rebuild Fallback (" + font.name + ")";
            var list = TMP_Settings.fallbackFontAssets;
            if (list == null) { Debug.LogWarning("[FontFallback] TMP Settings has no fallback list"); return; }
            list.Insert(0, fallback);
            Debug.Log($"[FontFallback] {fallback.name} added to the TMP fallback list");
        }
    }
}

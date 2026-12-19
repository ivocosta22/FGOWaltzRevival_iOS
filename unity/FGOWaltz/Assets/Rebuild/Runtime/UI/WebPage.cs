// The web view of InformationWindow (Plugins/iOS/RebuildWebView.mm); not available in the editor.
#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif
using UnityEngine;

namespace Rebuild.UI
{
    public static class WebPage
    {
#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void RebuildWeb_Open(string url, string html, float x, float y, float w, float h);
        [DllImport("__Internal")] static extern void RebuildWeb_Close();
        [DllImport("__Internal")] static extern void RebuildWeb_Snapshot(string path);
        public const bool Available = true;
#else
        static void RebuildWeb_Open(string url, string html, float x, float y, float w, float h) { }
        static void RebuildWeb_Close() { }
        static void RebuildWeb_Snapshot(string path) { }
        public const bool Available = false;
#endif

        /// A page (url) or a document (html) over a rect of an overlay canvas.
        public static void Open(RectTransform area, string url, string html)
        {
            var c = new Vector3[4];
            area.GetWorldCorners(c); // an overlay canvas: pixels, from the bottom left
            float sw = Screen.width, sh = Screen.height;
            RebuildWeb_Open(url, html, c[0].x / sw, 1 - c[1].y / sh, (c[2].x - c[0].x) / sw, (c[1].y - c[0].y) / sh);
        }

        public static void Close() => RebuildWeb_Close();
        public static void Snapshot(string path) => RebuildWeb_Snapshot(path);
    }
}

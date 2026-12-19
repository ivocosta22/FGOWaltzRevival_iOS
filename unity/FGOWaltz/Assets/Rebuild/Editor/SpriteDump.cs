// -executeMethod Rebuild.SpriteDump.Run -glob <name prefix> -out <dir>
// Writes each matching Sprite asset in Assets/GameData/Sprite to <dir>/<asset>.png (via a blit, so unreadable textures work).
using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Rebuild
{
    public static class SpriteDump
    {
        static string Arg(string n, string d) { var a = Environment.GetCommandLineArgs(); for (int i = 0; i < a.Length - 1; i++) if (a[i] == n) return a[i + 1]; return d; }

        public static void Run()
        {
            string prefix = Arg("-glob", ""), outDir = Arg("-out", "sprites");
            Directory.CreateDirectory(outDir);
            foreach (var f in Directory.GetFiles("Assets/GameData/Sprite", prefix + "*.asset"))
            {
                var sp = AssetDatabase.LoadAssetAtPath<Sprite>(f);
                if (sp == null || sp.texture == null) { Debug.Log($"[SpriteDump] {f}: no sprite"); continue; }
                var r = sp.textureRect;
                var rt = RenderTexture.GetTemporary(sp.texture.width, sp.texture.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
                Graphics.Blit(sp.texture, rt);
                RenderTexture.active = rt;
                var tex = new Texture2D((int)r.width, (int)r.height, TextureFormat.RGBA32, false);
                tex.ReadPixels(new Rect(r.x, r.y, r.width, r.height), 0, 0); tex.Apply();
                RenderTexture.active = null; RenderTexture.ReleaseTemporary(rt);
                File.WriteAllBytes(Path.Combine(outDir, Path.GetFileNameWithoutExtension(f) + ".png"), tex.EncodeToPNG());
                Debug.Log($"[SpriteDump] {Path.GetFileNameWithoutExtension(f)} {r.width}x{r.height} tex {sp.texture.name} packed {sp.packed}");
            }
        }
    }
}

"""Bring the AssetRipper export into the Unity 6 project.

- clones (APFS copy-on-write) everything under ../reference/export_full/ExportedProject/Assets into
  unity/FGOWaltz/Assets/GameData, except Scripts (already there); the plugins go to Assets/Plugins,
  except the stubs the project
  replaced with real packages/sources (TextMeshPro, Addressables, Burst, Collections,
  Mathematics, ResourceManager, UniRx, UniRx.Async, DOTween)
- rewrites references to the stub Unity.TextMeshPro.dll so they point at the ugui package's
  TMP scripts (matched by Unity's DLL fileID hash)

usage: python3 -I tools/import_export.py   (from the repo root)
"""
import glob, os, re, shutil, subprocess, sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
from dll_fileids import classes, file_id  # noqa: E402

ROOT = os.path.dirname(HERE)
SRC = os.path.join(ROOT, "../reference/export_full/ExportedProject/Assets")
ASSETS = os.path.join(ROOT, "unity/FGOWaltz/Assets")
DST = os.path.join(ASSETS, "GameData")
SKIP_TOP = {"Scripts", "Scripts.meta", "Plugins", "Plugins.meta"}
SKIP_PLUGINS = {"Unity.TextMeshPro", "Unity.Addressables", "Unity.Burst", "Unity.Collections",
                "Unity.Mathematics", "Unity.ResourceManager", "UniRx", "UniRx.Async", "DOTween",
                "System.Runtime.CompilerServices.Unsafe"}
TMP_STUB_GUID = "67dfb1fdfb2b407222eda8e23ac8b724"
TEXT_EXT = (".prefab", ".unity", ".asset", ".mat", ".controller", ".overrideController",
            ".playable", ".anim", ".mask", ".signal")


def copy():
    for name in sorted(os.listdir(SRC)):
        if name in SKIP_TOP or os.path.exists(os.path.join(DST, name)):
            continue
        os.makedirs(DST, exist_ok=True)
        subprocess.run(["cp", "-cR", os.path.join(SRC, name), DST], check=True)
    for path in glob.glob(os.path.join(SRC, "Plugins/*")):
        base = os.path.basename(path)
        stem = base[:-9] if base.endswith(".dll.meta") else base[:-4] if base.endswith(".dll") else base
        dst = os.path.join(ASSETS, "Plugins", base)
        if stem in SKIP_PLUGINS or os.path.exists(dst):
            continue
        subprocess.run(["cp", "-cR", path, dst], check=True)


def tmp_table():
    pkg = glob.glob(os.path.join(ROOT, "unity/FGOWaltz/Library/PackageCache/com.unity.ugui@*/Runtime/TMP"))[0]
    return {str(file_id(ns, n)): g for ns, n, g in classes(pkg) if g}


def remap(table):
    pat = re.compile(r"\{fileID: (-?\d+), guid: " + TMP_STUB_GUID + r", type: 3\}")
    changed = missing = 0
    for d, dirs, fs in os.walk(DST):
        if "/AnimationClip" in d:
            continue
        for f in fs:
            if not f.endswith(TEXT_EXT):
                continue
            p = os.path.join(d, f)
            with open(p, "rb") as fh:
                data = fh.read()
            if TMP_STUB_GUID.encode() not in data:
                continue
            text = data.decode("utf-8")

            def sub(m):
                nonlocal missing
                g = table.get(m.group(1))
                if not g:
                    missing += 1
                    return m.group(0)
                return "{fileID: 11500000, guid: %s, type: 3}" % g

            new = pat.sub(sub, text)
            if new != text:
                with open(p, "w", encoding="utf-8") as fh:
                    fh.write(new)  # breaks the clone for this file only
                changed += 1
    print(f"TMP references remapped in {changed} files ({missing} unmatched)")


if __name__ == "__main__":
    copy()
    remap(tmp_table())

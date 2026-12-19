"""Swap AssetRipper's placeholder shaders for the ported ones in Assets/Rebuild/Shaders.

For every ported shader (matched by its `Shader "Name"` line), each placeholder shader in the
project with the same name is replaced: references to it in materials and other YAML assets
are rewritten to the ported shader's GUID, then the placeholder (and .meta) is deleted.
Run with the Unity editor closed. Creates .meta files for new ported shaders if missing.

usage: python3 -I tools/remap_shaders.py [--dry-run]
"""
import os, re, sys, uuid

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ASSETS = os.path.join(ROOT, "unity/FGOWaltz/Assets")
PORTED = os.path.join(ASSETS, "Rebuild/Shaders")
YAML_EXT = (".mat", ".prefab", ".unity", ".asset", ".playable", ".controller")
NAME_RE = re.compile(r'^\s*Shader\s+"([^"]+)"', re.M)


def guid_of(path):
    meta = path + ".meta"
    if not os.path.exists(meta):
        with open(meta, "w") as f:
            f.write(f"fileFormatVersion: 2\nguid: {uuid.uuid4().hex}\n")
    return re.search(r"^guid: (\w+)", open(meta).read(), re.M).group(1)


def shader_name(path):
    m = NAME_RE.search(open(path, encoding="utf-8", errors="replace").read(4000))
    return m and m.group(1)


def main():
    dry = "--dry-run" in sys.argv
    ported = {}
    for d, _, fs in os.walk(PORTED):
        for f in fs:
            if f.endswith(".shader"):
                p = os.path.join(d, f)
                ported[shader_name(p)] = guid_of(p)
    remap, doomed = {}, []
    for d, _, fs in os.walk(ASSETS):
        if d.startswith(PORTED):
            continue
        for f in fs:
            if f.endswith(".shader"):
                p = os.path.join(d, f)
                n = shader_name(p)
                if n in ported and os.path.exists(p + ".meta"):
                    remap[guid_of(p)] = ported[n]
                    doomed.append(p)
    print(f"{len(ported)} ported shaders, {len(doomed)} placeholders to replace")
    if not remap:
        return
    pat = re.compile(r"guid: (" + "|".join(remap) + r")\b")
    changed = 0
    for d, _, fs in os.walk(ASSETS):
        if "/AnimationClip" in d:
            continue
        for f in fs:
            if not f.endswith(YAML_EXT):
                continue
            p = os.path.join(d, f)
            data = open(p, "rb").read()
            if not any(g.encode() in data for g in remap):
                continue
            text = data.decode("utf-8")
            new = pat.sub(lambda m: "guid: " + remap[m.group(1)], text)
            if new != text:
                changed += 1
                if not dry:
                    open(p, "w", encoding="utf-8").write(new)
    print(f"{changed} assets {'would be ' if dry else ''}updated")
    for p in doomed:
        print(("would delete " if dry else "deleted ") + os.path.relpath(p, ASSETS))
        if not dry:
            os.remove(p)
            os.remove(p + ".meta")


if __name__ == "__main__":
    main()

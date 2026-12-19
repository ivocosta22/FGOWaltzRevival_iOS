"""Restore blend-shape curve names in AssetRipper-exported AnimationClips.

AssetRipper writes unresolved blend-shape bindings as `blendShape.path_0x<HASH>_<junk>`; HASH is
the mesh channel's nameHash (CRC32 of the channel name). Collect channel names from every Mesh
asset and rewrite the attribute to Unity's `blendShape.<channel name>`. Run with the editor closed.

usage: python3 -I tools/fix_blendshape_bindings.py [--dry-run]
"""
import os, re, sys, zlib

ASSETS = os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), "unity/FGOWaltz/Assets")
CHAN = re.compile(r"name: (.*)\n\s+nameHash: (\d+)")
BAD = re.compile(r"blendShape\.path_0x([0-9A-F]{8})_\w*")


def main():
    dry = "--dry-run" in sys.argv
    names = {}
    for d, _, fs in os.walk(ASSETS):
        for f in fs:
            if f.endswith(".asset"):
                p = os.path.join(d, f)
                with open(p, "rb") as fh:
                    head = fh.read(400)
                if b"!u!43 " not in head:  # Mesh
                    continue
                for n, h in CHAN.findall(open(p, encoding="utf-8", errors="ignore").read()):
                    if zlib.crc32(n.encode()) == int(h):
                        names[int(h)] = n
    print(f"{len(names)} blend-shape channel names")
    fixed = files = 0
    missing = set()
    for d, _, fs in os.walk(ASSETS):
        for f in fs:
            if not f.endswith(".anim"):
                continue
            p = os.path.join(d, f)
            s = open(p, encoding="utf-8").read()
            if "blendShape.path_0x" not in s:
                continue

            def rep(m):
                h = int(m.group(1), 16)
                if h in names:
                    return "blendShape." + names[h]
                missing.add(m.group(1))
                return m.group(0)

            t, n = BAD.subn(rep, s)
            if t != s:
                files += 1
                fixed += n
                if not dry:
                    open(p, "w", encoding="utf-8").write(t)
    print(f"{fixed} bindings in {files} clips; unresolved hashes: {sorted(missing)[:20]} ({len(missing)})")


if __name__ == "__main__":
    main()

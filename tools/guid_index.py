"""GUID -> asset path index for the Unity project (cached in unity/guid_index.json).

usage: python3 -I tools/guid_index.py [--rebuild] [guid ...]     (prints paths for guids)
As a module: load() -> dict guid -> path relative to the project root.
"""
import json, os, re, sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
PROJ = os.path.join(ROOT, "unity/FGOWaltz")
CACHE = os.path.join(ROOT, "unity/guid_index.json")


def build():
    idx = {}
    for d, _, fs in os.walk(os.path.join(PROJ, "Assets")):
        for f in fs:
            if f.endswith(".meta"):
                p = os.path.join(d, f)
                with open(p, encoding="utf-8", errors="replace") as fh:
                    m = re.search(r"^guid: (\w+)", fh.read(400), re.M)
                if m:
                    idx[m.group(1)] = os.path.relpath(p[:-5], PROJ)
    with open(CACHE, "w") as fh:
        json.dump(idx, fh)
    return idx


def load(rebuild=False):
    if rebuild or not os.path.exists(CACHE):
        return build()
    with open(CACHE) as fh:
        return json.load(fh)


if __name__ == "__main__":
    args = sys.argv[1:]
    idx = load("--rebuild" in args)
    for g in [a for a in args if a != "--rebuild"]:
        print(g, idx.get(g, "?"))
    print(len(idx), "assets indexed", file=sys.stderr)

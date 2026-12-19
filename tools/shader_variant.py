"""Find compiled variants of a dumped shader (all copies in ../reference/shaders_src/).

usage:
  python3 -I tools/shader_variant.py <file prefix> --list            keyword sets per pass
  python3 -I tools/shader_variant.py <file prefix> <pass#> KW1 KW2 ...  print the variant of that
      pass whose feature keywords (starting with '_') equal the given set, preferring variants
      without unity keywords besides the ones given (e.g. LIGHTMAP_ON FOG_LINEAR)
e.g. python3 -I tools/shader_variant.py BG__NDSK_BS_Basic_shader 0 _SUB_ON _SBM_ADDITIVE LIGHTMAP_ON
"""
import glob, os, re, sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))


def variants(prefix):
    out = []
    for path in sorted(glob.glob(os.path.join(ROOT, "../reference/shaders_src", prefix + "*.shader.txt"))):
        text = open(path, encoding="utf-8").read()
        passes = text.split("\n Pass {")[1:]
        for pi, p in enumerate(passes):
            for s in re.split(r'SubProgram "gles3 hw_tier00 " \{\n', p)[1:]:
                m = re.match(r"Keywords \{ (.*?) \}", s)
                kws = frozenset(re.findall(r'"(\w+)"', m.group(1))) if m else frozenset()
                body = s.split('\n}\nSubProgram')[0].split('\n}\n}\n')[0]
                out.append((os.path.basename(path), pi, kws, body))
    return out


def main():
    prefix = sys.argv[1]
    vs = variants(prefix)
    if sys.argv[2] == "--list":
        seen = set()
        for f, pi, kws, _ in vs:
            k = (pi, tuple(sorted(kws)))
            if k not in seen:
                seen.add(k)
                print(pi, " ".join(sorted(kws)), "  <-", f)
        return
    pi, want = int(sys.argv[2]), set(sys.argv[3:])
    cands = [v for v in vs if v[1] == pi and want <= v[2] and {k for k in v[2] if k.startswith("_")} == {k for k in want if k.startswith("_")}]
    cands.sort(key=lambda v: len(v[2]))
    if not cands:
        print("no such variant"); sys.exit(1)
    f, _, kws, body = cands[0]
    print("//", f, "pass", pi, sorted(kws))
    print(body)


if __name__ == "__main__":
    main()

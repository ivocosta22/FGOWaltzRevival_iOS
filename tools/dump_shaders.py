"""Dump every Shader in the game's data as readable text (properties, passes, the GLSL
programs for OpenGL ES), one file per shader, as the reference for porting.

usage: ../external-tools/venv/bin/python tools/dump_shaders.py <folder or file> [...] <output dir>
Copies of the same shader from different bundles are compiled with different variants; the
first is written as <name>.shader.txt and every further distinct copy as <name>.copyN.shader.txt.
"""
import os, sys, traceback
import UnityPy

def main():
    *srcs, out = sys.argv[1:]
    os.makedirs(out, exist_ok=True)
    seen = set()
    for src in srcs:
        env = UnityPy.load(src)
        for obj in env.objects:
            if obj.type.name != "Shader":
                continue
            try:
                sh = obj.read()
                name = sh.m_ParsedForm.m_Name if getattr(sh, "m_ParsedForm", None) else sh.m_Name
                text = sh.export()
                key = (name, hash(text))
                if key in seen:
                    continue
                n = sum(1 for k in seen if k[0] == name)
                seen.add(key)
                fn = name.replace("/", "__").replace(" ", "_") + (f".copy{n}" if n else "") + ".shader.txt"
                with open(os.path.join(out, fn), "w", encoding="utf-8") as f:
                    f.write(text)
            except Exception as e:
                print("failed:", obj.path_id, e)
                traceback.print_exc(limit=1)
    print(f"{len(set(k[0] for k in seen))} shaders, {len(seen)} distinct copies -> {out}")

if __name__ == "__main__":
    main()

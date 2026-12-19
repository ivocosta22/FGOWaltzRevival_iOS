"""Unity's fileID for a MonoBehaviour class inside a DLL: first 4 bytes (LE int32) of
MD4("s\\0\\0\\0" + namespace + class). Prints fileID -> class for scripts in a folder.
usage: python3 -I dll_fileids.py <folder of .cs files>"""
import hashlib, os, re, struct, sys

def file_id(ns, name):
    h = hashlib.new("md4", b"s\0\0\0" + (ns + name).encode()).digest()
    return struct.unpack("<i", h[:4])[0]

def classes(root):
    for d, _, fs in os.walk(root):
        for f in fs:
            if not f.endswith(".cs"):
                continue
            p = os.path.join(d, f)
            src = open(p, encoding="utf-8", errors="replace").read()
            m = re.search(r"namespace\s+([\w.]+)", src)
            guid = None
            if os.path.exists(p + ".meta"):
                g = re.search(r"guid: (\w+)", open(p + ".meta").read())
                guid = g and g.group(1)
            yield (m.group(1) if m else ""), f[:-3], guid

if __name__ == "__main__":
    for ns, name, guid in classes(sys.argv[1]):
        print(file_id(ns, name), guid, f"{ns}.{name}")

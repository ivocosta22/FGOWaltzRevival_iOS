"""Print the GameObject hierarchy of a Unity YAML scene/prefab with component types.

usage: python3 -I tools/scene_tree.py <file.unity|.prefab> [root name filter] [--fields]
"""
import os, re, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import guid_index

CLASS = {1: "GameObject", 4: "Transform", 224: "RectTransform", 20: "Camera", 95: "Animator",
         108: "Light", 114: "MonoBehaviour", 23: "MeshRenderer", 33: "MeshFilter",
         137: "SkinnedMeshRenderer", 82: "AudioSource", 81: "AudioListener", 320: "PlayableDirector",
         222: "CanvasRenderer", 223: "Canvas", 198: "ParticleSystem", 199: "ParticleSystemRenderer",
         65: "BoxCollider", 135: "SphereCollider", 136: "CapsuleCollider", 54: "Rigidbody",
         1001: "PrefabInstance", 120: "LineRenderer", 96: "TrailRenderer", 212: "SpriteRenderer"}


def parse(path):
    docs = re.split(r"^--- !u!(\d+) &(-?\d+)[^\n]*\n", open(path, encoding="utf-8").read(), flags=re.M)
    objs = {}
    for i in range(1, len(docs) - 2, 3):
        objs[docs[i + 1]] = (int(docs[i]), docs[i + 2])
    return objs


def main():
    path = sys.argv[1]
    filt = next((a for a in sys.argv[2:] if not a.startswith("--")), None)
    fields = "--fields" in sys.argv
    idx = guid_index.load()
    objs = parse(path)
    go_comps, go_name, tr_go, tr_children, tr_parent = {}, {}, {}, {}, {}
    for fid, (cid, body) in objs.items():
        if cid == 1:
            go_name[fid] = re.search(r"m_Name: (.*)", body).group(1)
            go_comps[fid] = re.findall(r"component: \{fileID: (-?\d+)\}", body)
        if cid in (4, 224):
            g = re.search(r"m_GameObject: \{fileID: (-?\d+)\}", body).group(1)
            tr_go[fid] = g
            tr_children[fid] = re.findall(r"- \{fileID: (-?\d+)\}", body.split("m_Children:")[1].split("m_Father")[0]) if "m_Children:" in body else []
            tr_parent[fid] = re.search(r"m_Father: \{fileID: (-?\d+)\}", body).group(1)
    go_tr = {g: t for t, g in tr_go.items()}

    def comp_desc(cfid):
        cid, body = objs.get(cfid, (0, ""))
        if cid == 114:
            m = re.search(r"m_Script: \{fileID: (-?\d+), guid: (\w+)", body)
            name = os.path.basename(idx.get(m.group(2), m.group(2))) if m else "?"
            if fields:
                fl = [l.strip() for l in body.split("m_EditorClassIdentifier:")[-1].split("\n")[1:] if re.match(r"  \w", l)]
                return name + " {" + "; ".join(fl[:12]) + "}"
            return name
        return CLASS.get(cid, str(cid))

    def show(t, depth):
        g = tr_go[t]
        comps = [comp_desc(c) for c in go_comps.get(g, []) if objs.get(c, (0,))[0] not in (4, 224)]
        print("  " * depth + go_name.get(g, "?") + ("  [" + ", ".join(comps) + "]" if comps else ""))
        for c in tr_children.get(t, []):
            if c in tr_go:
                show(c, depth + 1)

    roots = [t for t, p in tr_parent.items() if p == "0"]
    if filt:
        roots = [t for t in tr_go if go_name.get(tr_go[t]) == filt]
    for r in roots:
        show(r, 0)


if __name__ == "__main__":
    main()

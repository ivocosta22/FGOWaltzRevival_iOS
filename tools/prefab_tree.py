#!/usr/bin/env python3
"""Dump a Unity prefab's GameObject tree: name, anchors, anchored position, size, component kinds.
  prefab_tree.py <file.prefab> [name-filter]"""
import re, sys
src = open(sys.argv[1], encoding='utf-8', errors='ignore').read()
docs = re.split(r'^--- !u!(\d+) &(-?\d+).*$', src, flags=re.M)
objs = {}
for i in range(1, len(docs) - 1, 3): objs[docs[i + 1]] = (docs[i], docs[i + 2])
def f(body, key):
    m = re.search(r'^  ' + key + r': (.*)$', body, re.M); return m.group(1) if m else ''
go_name, go_comps, rt_of, children = {}, {}, {}, {}
for fid, (cls, body) in objs.items():
    if cls == '1':
        go_name[fid] = f(body, 'm_Name') + ('' if f(body, 'm_IsActive') != '0' else ' [off]')
        go_comps[fid] = re.findall(r'component: \{fileID: (-?\d+)\}', body)
    if cls in ('224', '4'):
        g = re.search(r'm_GameObject: \{fileID: (-?\d+)', body).group(1); rt_of[g] = fid
        children[fid] = re.findall(r'- \{fileID: (-?\d+)\}', body.split('m_Children:')[1].split('m_Father')[0]) if 'm_Children:' in body else []
go_of = {v: k for k, v in rt_of.items()}
def vec(s):
    return '(' + ', '.join(re.findall(r'[xy]: (-?[\d.e+-]+)', s)) + ')'
def show(rt, depth):
    g = go_of.get(rt); cls, body = objs[rt]
    name = go_name.get(g, '?')
    if len(sys.argv) < 3 or sys.argv[2].lower() in name.lower() or depth > 0:
        extra = ''
        if cls == '224':
            extra = f" a{vec(f(body,'m_AnchorMin'))}-{vec(f(body,'m_AnchorMax'))} p{vec(f(body,'m_AnchoredPosition'))} s{vec(f(body,'m_SizeDelta'))} pv{vec(f(body,'m_Pivot'))}"
        kinds = []
        for c in go_comps.get(g, []):
            if c in objs:
                ccls, cb = objs[c]
                if ccls == '114':
                    txt = re.search(r'm_text: (.*)', cb) or re.search(r'm_Text: (.*)', cb)
                    fs = re.search(r'm_fontSize: ([\d.]+)', cb) or re.search(r'm_FontSize: ([\d.]+)', cb)
                    kinds.append('mb' + (f' fs{fs.group(1)}' if fs else '') + (f' "{txt.group(1)[:30]}"' if txt else ''))
                elif ccls not in ('224', '4', '222'): kinds.append('c' + ccls)
        print('  ' * depth + name + extra + ' ' + str(kinds))
        for c in children.get(rt, []):
            if c in objs: show(c, depth + 1)
    else:
        for c in children.get(rt, []):
            if c in objs: show(c, depth)
roots = [rt for rt, (cls, body) in objs.items() if cls in ('224', '4') and re.search(r'm_Father: \{fileID: 0\}', body)]
for r in roots: show(r, 0)

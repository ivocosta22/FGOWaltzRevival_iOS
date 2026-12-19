#!/usr/bin/env python3
"""String literals of an IL2CPP global-metadata.dat (v24 header layout).
  metadata_strings.py <metadata>                 -> all literals: index<TAB>repr
  metadata_strings.py <old> <new>                -> the literals that differ (by index, then unmatched)
Read-only."""
import struct, sys

def literals(path):
    d = open(path, 'rb').read()
    magic, ver = struct.unpack_from('<Ii', d, 0)
    assert magic == 0xFAB11BAF, 'not IL2CPP metadata'
    lit_off, lit_size, data_off, data_size = struct.unpack_from('<iiii', d, 8)
    out = []
    for i in range(lit_size // 8):
        ln, idx = struct.unpack_from('<Ii', d, lit_off + i * 8)
        out.append(d[data_off + idx: data_off + idx + ln].decode('utf-8', 'replace'))
    return ver, out

if __name__ == '__main__':
    if len(sys.argv) == 2:
        ver, ls = literals(sys.argv[1])
        for i, s in enumerate(ls): print(f'{i}\t{s!r}')
    else:
        v1, a = literals(sys.argv[1]); v2, b = literals(sys.argv[2])
        print(f'# v{v1} {len(a)} literals -> v{v2} {len(b)} literals')
        sa, sb = set(a), set(b)
        removed = [s for s in a if s not in sb]; added = [s for s in b if s not in sa]
        print(f'# removed {len(removed)}, added {len(added)}')
        for s in removed: print(f'- {a.index(s)}\t{s!r}')
        for s in added: print(f'+ {b.index(s)}\t{s!r}')

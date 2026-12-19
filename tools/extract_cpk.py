"""Extract files from CRI CPK archives (the game's cache/Download/*.cpk.bytes).

Parses the CPK header and TOC (@UTF tables, possibly XOR-obfuscated) and writes each
entry out. CRILAYLA-compressed entries are reported (not expected for audio banks).

usage: python3 -I extract_cpk.py <archive or folder of archives> <output dir>
"""
import os
import struct
import sys


def deobfuscate(buf: bytes) -> bytes:
    if buf[:4] == b"@UTF":
        return buf
    out = bytearray(buf)
    m = 0x655F
    for i in range(len(out)):
        out[i] ^= m & 0xFF
        m = (m * 0x4115) & 0xFFFFFFFF
    if out[:4] != b"@UTF":
        raise ValueError("not a @UTF table")
    return bytes(out)


def read_utf(buf: bytes):
    """Return a list of row dicts from a @UTF table."""
    buf = deobfuscate(buf)
    size = struct.unpack_from(">I", buf, 4)[0]
    t = buf[8 : 8 + size]
    rows_off, str_off, data_off, _name, ncols, row_len, nrows = struct.unpack_from(">2xHIIIHHI", t, 0)

    def string(off):
        s = t[str_off + off :]
        return s[: s.index(b"\0")].decode("utf-8", "replace")

    fmt = {0: ">B", 1: ">b", 2: ">H", 3: ">h", 4: ">I", 5: ">i", 6: ">Q", 7: ">q", 8: ">f", 9: ">d"}

    def value(typ, pos):
        if typ in fmt:
            return struct.unpack_from(fmt[typ], t, pos)[0], struct.calcsize(fmt[typ])
        if typ == 0xA:
            return string(struct.unpack_from(">I", t, pos)[0]), 4
        if typ == 0xB:
            o, n = struct.unpack_from(">II", t, pos)
            return t[data_off + o : data_off + o + n], 8
        raise ValueError(f"unknown @UTF column type {typ:#x}")

    cols, pos = [], 0x18
    for _ in range(ncols):
        flags = t[pos]
        name = string(struct.unpack_from(">I", t, pos + 1)[0])
        pos += 5
        storage, typ = flags & 0xF0, flags & 0x0F
        const = None
        if storage in (0x30, 0x70):
            const, n = value(typ, pos)
            pos += n
        cols.append((name, storage, typ, const))

    rows = []
    for r in range(nrows):
        p = rows_off + r * row_len
        row = {}
        for name, storage, typ, const in cols:
            if storage == 0x50:
                row[name], n = value(typ, p)
                p += n
            elif storage in (0x30, 0x70):
                row[name] = const
            else:
                row[name] = None
        rows.append(row)
    return rows


def extract(path: str, out_dir: str) -> int:
    with open(path, "rb") as f:
        data = f.read()
    if data[:4] != b"CPK ":
        raise ValueError(f"{path}: not a CPK")
    header = read_utf(data[16 : 16 + struct.unpack_from("<I", data, 8)[0]])[0]
    toc_off, content_off = header["TocOffset"], header["ContentOffset"]
    toc_size = struct.unpack_from("<I", data, toc_off + 8)[0]
    toc = read_utf(data[toc_off + 16 : toc_off + 16 + toc_size])
    base = min(toc_off, content_off)
    n = 0
    for e in toc:
        name = os.path.join(e.get("DirName") or "", e["FileName"])
        start = base + e["FileOffset"]
        blob = data[start : start + e["FileSize"]]
        if blob[:8] == b"CRILAYLA":
            print(f"  skip {name}: CRILAYLA-compressed (not implemented)")
            continue
        dst = os.path.join(out_dir, name)
        os.makedirs(os.path.dirname(dst) or out_dir, exist_ok=True)
        with open(dst, "wb") as f:
            f.write(blob)
        n += 1
    return n


def main():
    src, out = sys.argv[1], sys.argv[2]
    paths = [src] if os.path.isfile(src) else [
        os.path.join(src, p) for p in sorted(os.listdir(src)) if p.endswith(".cpk.bytes") or p.endswith(".cpk")
    ]
    total = 0
    for p in paths:
        name = os.path.basename(p).split(".cpk")[0]
        n = extract(p, os.path.join(out, name))
        print(f"{name}: {n} files")
        total += n
    print(f"total {total} files from {len(paths)} archives -> {out}")


if __name__ == "__main__":
    main()

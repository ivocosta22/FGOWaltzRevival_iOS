import sys, struct
fix = sys.argv[1] == "--fix"
for p in sys.argv[2:]:
    b = bytearray(open(p, "rb").read())
    pe = struct.unpack_from("<I", b, 0x3c)[0]
    ch_off = pe + 4 + 18
    ch = struct.unpack_from("<H", b, ch_off)[0]
    isdll = bool(ch & 0x2000)
    print(f"{'DLL' if isdll else 'EXE'} 0x{ch:04x} {p}")
    if fix and not isdll:
        struct.pack_into("<H", b, ch_off, ch | 0x2000)
        open(p, "wb").write(b)
        print("   fixed")

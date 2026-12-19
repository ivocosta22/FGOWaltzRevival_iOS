"""Decode / encode the game's encrypted PlayerPrefs save (drs_* keys).

Format (Dress.Core.ResourceManagement.SaveData): JSON -> AES-256-CBC (zero padding) -> base64
-> fully URL-encoded, stored as a <string> in <package>.v2.playerprefs.xml.

usage:
  python3 -I tools/savedata.py decode <playerprefs.xml> [outdir]   # prints / writes drs_*.json
  python3 -I tools/savedata.py encode <playerprefs.xml> <key> <json file>   # replaces one key in place
"""
import base64
import json
import os
import re
import sys
from urllib.parse import quote, unquote
from xml.sax.saxutils import escape, unescape

import subprocess

KEY = b"&s=OO8!V0omV4]QR%Pn*dqcNhNl_At@s"
IV = b"PV,R4H0==)/)sUED"


def decrypt(value: str) -> str:
    raw = base64.b64decode(unquote(value))
    return _openssl(raw, "-d").rstrip(b"\0").decode("utf-8")


def encrypt(text: str) -> str:
    data = text.encode("utf-8")
    data += b"\0" * (-len(data) % 16)
    return quote(base64.b64encode(_openssl(data, "-e")).decode(), safe="")


def _openssl(data: bytes, mode: str) -> bytes:  # AES-256-CBC without padding (the game zero-pads)
    return subprocess.run(["openssl", "enc", mode, "-aes-256-cbc", "-nopad", "-K", KEY.hex(), "-iv", IV.hex()],
                          input=data, capture_output=True, check=True).stdout


def entries(xml: str):
    for m in re.finditer(r'<string name="(drs_[^"]+)">([^<]*)</string>', xml):
        yield m.group(1), unescape(m.group(2))


def main():
    cmd, path = sys.argv[1], sys.argv[2]
    xml = open(path, encoding="utf-8").read()
    if cmd == "decode":
        out = sys.argv[3] if len(sys.argv) > 3 else None
        for k, v in entries(xml):
            j = json.loads(decrypt(v))
            if out:
                os.makedirs(out, exist_ok=True)
                json.dump(j, open(os.path.join(out, k + ".json"), "w"), indent=1, ensure_ascii=False)
            else:
                print(k, json.dumps(j, ensure_ascii=False)[:2000])
    elif cmd == "encode":
        key, jpath = sys.argv[3], sys.argv[4]
        text = json.dumps(json.load(open(jpath, encoding="utf-8")), ensure_ascii=False, separators=(",", ":"))
        new = f'<string name="{key}">{escape(encrypt(text))}</string>'
        xml2, n = re.subn(rf'<string name="{re.escape(key)}">[^<]*</string>', lambda _: new, xml)
        if n != 1:
            raise SystemExit(f"{key}: found {n} times")
        open(path, "w", encoding="utf-8").write(xml2)
        print("replaced", key)


if __name__ == "__main__":
    main()

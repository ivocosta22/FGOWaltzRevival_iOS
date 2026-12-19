"""Decrypt the game's encrypted asset bundles (files/AssetCache/*_d).

The game's Athena.Utility.SeekableAesStream is AES-128 in a counter mode:
  key        = PasswordDeriveBytes(password, salt).GetBytes(16)   (PBKDF1, SHA-1, 100 iterations)
  keystream  = AES-ECB(key, LE64(block_number) || 8 zero bytes), block_number = pos // 16 + 1
  plaintext  = ciphertext XOR keystream
Password and salt come from DressEnv.GetEncryptKey/GetEncryptSalt (dumped at runtime from the
Android app), stored in ../reference/keys.json (outside the repository).

usage: python3 -I decrypt_bundles.py <AssetCache dir> <output dir>
"""
import hashlib
import json
import os
import struct
import subprocess
import sys

HERE = os.path.dirname(os.path.abspath(__file__))


def derive_key(password: bytes, salt: bytes, iterations: int = 100, size: int = 16) -> bytes:
    h = hashlib.sha1(password + salt).digest()
    for _ in range(iterations - 1):
        h = hashlib.sha1(h).digest()
    return h[:size]


def keystream(key: bytes, length: int) -> bytes:
    blocks = (length + 15) // 16
    counters = b"".join(struct.pack("<Q", n) + b"\0" * 8 for n in range(1, blocks + 1))
    out = subprocess.run(
        ["openssl", "enc", "-aes-128-ecb", "-nopad", "-nosalt", "-K", key.hex()],
        input=counters, capture_output=True, check=True,
    ).stdout
    return out[:length]


def decrypt(data: bytes, key: bytes) -> bytes:
    ks = keystream(key, len(data))
    return (int.from_bytes(data, "little") ^ int.from_bytes(ks, "little")).to_bytes(len(data), "little")


def main():
    src, dst = sys.argv[1], sys.argv[2]
    with open(os.path.join(HERE, "../../reference/keys.json"), encoding="utf-8") as f:
        k = json.load(f)
    key = derive_key(k["password"].encode("utf-8"), k["salt"].encode("utf-8"))
    os.makedirs(dst, exist_ok=True)
    ok = bad = 0
    for name in sorted(os.listdir(src)):
        if not name.endswith("_d"):
            continue
        with open(os.path.join(src, name), "rb") as f:
            data = f.read()
        if data[:7] == b"UnityFS":  # not encrypted
            plain = data
        else:
            head = decrypt(data[:64], key)
            if head[:7] != b"UnityFS":
                print(f"FAILED {name}: decrypted header {head[:16]!r}")
                bad += 1
                continue
            plain = decrypt(data, key)
        out = os.path.join(dst, name[:-2].replace("=", "") + ".bundle")
        with open(out, "wb") as f:
            f.write(plain)
        ok += 1
    print(f"decrypted {ok} bundles, {bad} failed -> {dst}")
    sys.exit(1 if bad else 0)


if __name__ == "__main__":
    main()

# Side-by-side Android original vs iOS rebuild shots (milestone 3).
#   ../external-tools/venv/bin/python tools/m3_compare.py <shots/m3 dir> <out subdir>
# Expects <dir>/android/android_<t>s.png and <dir>/ios/capture_<t>s.png.
import glob, os, sys
from PIL import Image, ImageDraw

def crop_black_top(im):
    px = im.load()
    for y in range(im.height // 4):
        if any(sum(px[x, y]) > 30 for x in range(0, im.width, 16)):
            return im.crop((0, y, im.width, im.height))
    return im

root, sub = sys.argv[1], sys.argv[2]
os.makedirs(f"{root}/{sub}", exist_ok=True)
tiles = []
for a in sorted(glob.glob(f"{root}/android/android_*s.png")):
    t = os.path.basename(a)[len("android_"):-len("s.png")]
    i = f"{root}/ios/capture_{t}s.png"
    if not os.path.exists(i): continue
    A = crop_black_top(Image.open(a).convert("RGB")); I = Image.open(i).convert("RGB")
    h = 1000
    A = A.resize((round(A.width * h / A.height), h)); I = I.resize((round(I.width * h / I.height), h))
    out = Image.new("RGB", (A.width + I.width + 10, h + 30), "white")
    out.paste(A, (0, 30)); out.paste(I, (A.width + 10, 30))
    d = ImageDraw.Draw(out)
    d.text((10, 8), f"Android original {t}s", fill="black"); d.text((A.width + 20, 8), "iOS Simulator rebuild", fill="black")
    out.save(f"{root}/{sub}/side_{t}s.jpg", quality=88); tiles.append(out)
if tiles:
    w, h = tiles[0].width // 2, tiles[0].height // 2
    cols = 4; rows = (len(tiles) + cols - 1) // cols
    g = Image.new("RGB", (w * cols, h * rows), "white")
    for k, im in enumerate(tiles): g.paste(im.resize((w, h)), ((k % cols) * w, (k // cols) * h))
    g.save(f"{root}/{sub}/grid.jpg", quality=85)
print(len(tiles), "pairs")

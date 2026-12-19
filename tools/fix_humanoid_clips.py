"""Make AssetRipper-exported humanoid AnimationClips play in the editor.

The export writes humanoid muscle curves (RootT.x, "Spine Front-Back", …; classID 95) only to
m_FloatCurves and leaves m_EditorCurves empty. The Unity editor builds a clip's humanoid motion
from its editor curves, so such clips play as nothing. Copy m_FloatCurves into m_EditorCurves.
Run with the editor closed.

usage: python3 -I tools/fix_humanoid_clips.py [--dry-run]
"""
import os, sys

ASSETS = os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), "unity/FGOWaltz/Assets")


def main():
    dry = "--dry-run" in sys.argv
    fixed = 0
    for d, _, fs in os.walk(ASSETS):
        for f in fs:
            if not f.endswith(".anim"):
                continue
            p = os.path.join(d, f)
            s = open(p, encoding="utf-8").read()
            if "attribute: RootT.x" not in s or "\n  m_EditorCurves: []\n" not in s:
                continue
            a = s.index("\n  m_FloatCurves:\n") + len("\n  m_FloatCurves:\n")
            b = s.index("\n  m_PPtrCurves:", a)
            curves = s[a:b]
            s = s.replace("\n  m_EditorCurves: []\n", "\n  m_EditorCurves:\n" + curves + "\n", 1)
            fixed += 1
            if not dry:
                open(p, "w", encoding="utf-8").write(s)
    print(f"{fixed} humanoid clips given editor curves")


if __name__ == "__main__":
    main()

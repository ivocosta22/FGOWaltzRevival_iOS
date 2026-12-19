# FGOWaltz_iOSRevival

A native iOS rebuild of *Fate/Grand Order Waltz in the MOONLIGHT/LOSTROOM* (the English preservation
APK `FGOWaltzRevival_en_v1.3.apk`, Unity 2018, Android only). The original's C# was recovered from the
IL2CPP binary (Cpp2IL) and reimplemented in a Unity 6 project on top of the original assets, aiming
to match Android in every detail.

**Personal use only.** The game's assets belong to Aniplex / TYPE-MOON. This repository holds only
the rebuild's own code and tools; the game data is never committed.

## Layout

| Path | What |
|---|---|
| `unity/FGOWaltz/Assets/Rebuild/Runtime/` | The game: dance (`Dance/`), menus and screens (`UI/`), save data and rules (`Data/`), cloth physics (`Physics/`). |
| `unity/FGOWaltz/Assets/Rebuild/Editor/` | Batch-mode tools: the iOS builder, catalog and prefab generators, self-tests. |
| `unity/FGOWaltz/Assets/Rebuild/Shaders/` | Ports of the original shaders. |
| `unity/FGOWaltz/Assets/Scripts/` | The game's decompiled classes as stubs, so its serialized data loads. |
| `unity/FGOWaltz/Assets/Plugins/` | UniRx, DOTween, and stubs for the game's other libraries. |
| `unity/FGOWaltz/Assets/GameData/` | The game data (not in git). |
| `tools/` | Build scripts, the asset pipeline and inspection helpers. |

## Requirements

- macOS with Xcode and an Apple ID under Xcode > Settings > Accounts. A free personal team works;
  apps it signs expire after 7 days and need a reinstall.
- Unity **6000.6.12f1** with **iOS Build Support**.
- Python 3.9+ for the tools: `python3 -m venv ../external-tools/venv && ../external-tools/venv/bin/pip install -r tools/requirements.txt`.
- The game data: copy `unity/FGOWaltz/Assets/GameData/` (about 14 GB) from a machine that has it.
  Rebuilding it from the APK goes through `tools/decrypt_bundles.py`, an AssetRipper export,
  `tools/import_export.py` and the `tools/fix_*.py` scripts, with intermediate files in `../reference/`.

## Build and install on an iPhone

Connect the iPhone by cable, unlock it, trust the computer and turn on Developer Mode if iOS asks.
`xcrun devicectl list devices` gives the device id; `security find-identity -v -p codesigning`
shows the team id in the certificate name. Then, from the repo root:

```
TEAM=<team id> DEVICE=<udid> zsh tools/build_watchdog.sh unity/logs/unity_ios_device_build.log zsh tools/ios_device_build.sh
```

This runs the Unity batch build and `xcodebuild`, then installs over the app (the save is kept),
in about 5–10 minutes. The watchdog kills Unity if the build hangs. The script exits 0 even on
failure: check `unity/logs/unity_ios_device_build.log` for `error CS` / `build failed`.

- First install: on the phone, Settings > General > VPN & Device Management, trust the developer.
- Without `TEAM` the script makes an unsigned IPA for a sideloading tool.
- Reset the save: `xcrun devicectl device uninstall app --device <udid> com.rebuild.fgowaltz`, then build again.

## Testing on the device

The app reads environment variables at launch (the phone must be unlocked):

```
xcrun devicectl device process launch --device <udid> --terminate-existing --console \
  -e '{"QUEST":"2","AUTOPLAY":"1","CAPTURE_TIMES":"20,60,end"}' com.rebuild.fgowaltz
```

The main ones are `QUEST=<id>` (straight into a dance), `AUTOPLAY=1` / `AUTOSKILL=1` / `AUTOTRICK=1`,
`CAPTURE_TIMES` (screenshots at song times, saved to the app's Documents), `NO_RECORD=1`,
`TUTORIAL_STEP=<n>` and `MENU_SCRIPT`. The full list is at the top of `UI/MenuFlow.cs`.

## Modules

Optional features that are not part of the original live outside this repository: a folder copied
into `unity/FGOWaltz/Assets/Modules/` (ignored by git) that registers itself with
`Rebuild.Extensions` (`Assets/Rebuild/Runtime/Extensions.cs`).

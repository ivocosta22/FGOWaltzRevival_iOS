#!/bin/zsh
# Milestone 3: Unity iOS Simulator build -> xcodebuild -> install on a booted simulator.
#   tools/ios_sim_build.sh [device-udid]        (default: iPhone 16 Pro, iOS 18.3)
set -e
ROOT=${0:A:h:h}; PROJ=$ROOT/unity/FGOWaltz; DEV=${1:-72BC927E-7280-47DB-B00F-52D6264135E2}
LOGS=${LOGS:-$ROOT/unity/logs}; mkdir -p $LOGS
UNITY=/Applications/Unity/Hub/Editor/6000.6.12f1/Unity.app/Contents/MacOS/Unity
# iCloud (Desktop sync) leaves "name 2.ext" … "name 9.ext" conflict copies in the caches; a stale
# "TypeDb-All 3.json" once made the player read resources.assets with an old layout ("corrupted").
for d in $PROJ/Build $PROJ/Library/Bee $PROJ/Library/BurstCache $PROJ/Library/BuildPlayerData $PROJ/Library/ShaderCache $PROJ/Library/PlayerDataCache; do
  [[ -d $d ]] && find "$d/" -depth \( -name "* [0-9].*" -o -name "* [0-9]" \) -exec rm -rf {} + 2>/dev/null || true
done
echo "== Unity build"
$UNITY -batchmode -quit -buildTarget iOS -projectPath $PROJ -executeMethod Rebuild.iOSBuilder.BuildForSimulator -logFile $LOGS/unity_ios_build.log \
  || { grep -n "error CS\|error IL\|Fatal error\|IL2CPP error\|\[iOSBuilder\]" $LOGS/unity_ios_build.log | head -20; exit 1; }
grep "\[iOSBuilder\] build succeeded" $LOGS/unity_ios_build.log
echo "== xcodebuild"
xcodebuild -project $PROJ/Build/iOS_Sim/Unity-iPhone.xcodeproj -scheme Unity-iPhone -configuration Release \
  -destination 'generic/platform=iOS Simulator' -derivedDataPath $PROJ/Build/DerivedData CODE_SIGNING_ALLOWED=NO build \
  > $LOGS/xcodebuild.log 2>&1 || { grep -n "error:" $LOGS/xcodebuild.log | head -20; exit 1; }
echo "== install on $DEV"
xcrun simctl boot $DEV 2>/dev/null || true
xcrun simctl bootstatus $DEV -b >/dev/null
xcrun simctl install $DEV $PROJ/Build/DerivedData/Build/Products/Release-iphonesimulator/FGOWaltz.app
echo "installed. launch: xcrun simctl launch --console-pty $DEV com.rebuild.fgowaltz [-captureTimes 10,20]"

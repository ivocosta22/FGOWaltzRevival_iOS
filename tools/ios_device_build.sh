#!/bin/zsh
# Milestone 6: real-iPhone build.
#   tools/ios_device_build.sh                 -> unsigned Build/FGOWaltz.ipa (sign + install with a sideloading
#                                                tool such as Sideloadly or AltStore, using your Apple ID)
#   TEAM=<team id> tools/ios_device_build.sh  -> signed with Xcode automatic signing (the Apple ID must be added
#                                                in Xcode > Settings > Accounts); with DEVICE=<udid> it also
#                                                installs on the connected iPhone (xcrun devicectl).
set -e
ROOT=${0:A:h:h}; PROJ=$ROOT/unity/FGOWaltz
LOGS=${LOGS:-$ROOT/unity/logs}; mkdir -p $LOGS
UNITY=/Applications/Unity/Hub/Editor/6000.6.12f1/Unity.app/Contents/MacOS/Unity
# iCloud conflict copies in the caches (see ios_sim_build.sh)
for d in $PROJ/Build $PROJ/Library/Bee $PROJ/Library/BurstCache $PROJ/Library/BuildPlayerData $PROJ/Library/ShaderCache $PROJ/Library/PlayerDataCache; do
  [[ -d $d ]] && find "$d/" -depth \( -name "* [0-9].*" -o -name "* [0-9]" \) -exec rm -rf {} + 2>/dev/null || true
done
echo "== Unity build (device)"
$UNITY -batchmode -quit -buildTarget iOS -projectPath $PROJ -executeMethod Rebuild.iOSBuilder.BuildForDevice ${TEAM:+-teamId $TEAM} \
  -logFile $LOGS/unity_ios_device_build.log \
  || { grep -n "error CS\|error IL\|Fatal error\|IL2CPP error\|\[iOSBuilder\]" $LOGS/unity_ios_device_build.log | head -20; exit 1; }
grep "\[iOSBuilder\] build succeeded" $LOGS/unity_ios_device_build.log
echo "== xcodebuild"
OUT=$PROJ/Build/DerivedDataDevice
# a free (personal) team can only sign for registered devices: building for the connected iPhone
# (-destination id=<udid> with -allowProvisioningUpdates) registers it and creates the profile
DEST='generic/platform=iOS'; [[ -n $TEAM && -n $DEVICE ]] && DEST="id=$DEVICE"
if [[ -n $TEAM ]]; then
  SIGN=(DEVELOPMENT_TEAM=$TEAM CODE_SIGN_STYLE=Automatic -allowProvisioningUpdates)
else
  SIGN=(CODE_SIGNING_ALLOWED=NO CODE_SIGNING_REQUIRED=NO CODE_SIGN_IDENTITY=)
fi
xcodebuild -project $PROJ/Build/iOS_Device/Unity-iPhone.xcodeproj -scheme Unity-iPhone -configuration Release \
  -destination "$DEST" -derivedDataPath $OUT $SIGN build \
  > $LOGS/xcodebuild_device.log 2>&1 || { grep -n "error:" $LOGS/xcodebuild_device.log | head -20; exit 1; }
APP=$OUT/Build/Products/Release-iphoneos/FGOWaltz.app
[[ -d $APP ]] || { echo "no app at $APP"; exit 1; }
echo "== IPA"
STAGE=$(mktemp -d); mkdir -p $STAGE/Payload; cp -R $APP $STAGE/Payload/
IPA=$PROJ/Build/FGOWaltz.ipa; rm -f $IPA
(cd $STAGE && zip -qry $IPA Payload); rm -rf $STAGE
ls -lh $IPA
if [[ -n $TEAM && -n $DEVICE ]]; then
  echo "== install on $DEVICE"
  xcrun devicectl device install app --device $DEVICE $APP
fi
echo "done: $IPA ${TEAM:+(signed for team $TEAM)}${TEAM:-(unsigned: sign it with a sideloading tool)}"

#!/bin/zsh
# Runs a build script; if Unity's log stops moving for IDLE seconds (a stalled import or bee/ILPP
# compile), kills the batch Unity and its helpers and retries once.
# Usage: zsh tools/build_watchdog.sh <log-to-watch> <command...>
LOGW=$1; shift
IDLE=${IDLE:-240}
for attempt in 1 2; do
  "$@" &
  P=$!
  hung=0
  while kill -0 $P 2>/dev/null; do
    sleep 20
    if [ -f $LOGW ] && pgrep -f "Unity.app/Contents/MacOS/Unity -batchmode" >/dev/null; then
      age=$(( $(date +%s) - $(stat -f %m $LOGW) ))
      if [ $age -gt $IDLE ]; then
        echo "[watchdog] $LOGW idle ${age}s: killing Unity (attempt $attempt)"
        grep -n "Error loading the file" $LOGW | tail -2 | while read -r l; do
          f=$(echo "$l" | sed -n "s/.*Error loading the file '\(.*\)'.*/\1/p"); [ -n "$f" ] && touch "unity/FGOWaltz/$f" && echo "[watchdog] touched $f"; done
        pkill -f "Unity.app/Contents/MacOS/Unity -batchmode"; pkill -f bee_backend; pkill -f Unity.ILPP; pkill -f AssetImportWorker
        hung=1; sleep 5
      fi
    fi
  done
  wait $P; rc=$?
  [ $hung = 0 ] && exit $rc
done
exit 1

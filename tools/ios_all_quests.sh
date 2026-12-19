#!/bin/zsh
# Plays every quest (or the ids given) on the simulator with autoplay, Tricks and the Master Skill,
# and writes one log per quest plus a summary to $OUT (default: the scratch folder given as $1).
# Usage: zsh tools/ios_all_quests.sh <out dir> [quest ids...]
D=72BC927E-7280-47DB-B00F-52D6264135E2
OUT=${1:?out dir}; shift
mkdir -p "$OUT"
ids=("$@"); [ ${#ids} -eq 0 ] && ids=({1..45})
SUM="$OUT/summary.txt"; : > "$SUM"
for q in $ids; do
  xcrun simctl terminate $D com.rebuild.fgowaltz 2>/dev/null
  start=$(date +%s)
  SIMCTL_CHILD_QUEST=$q SIMCTL_CHILD_AUTOPLAY=1 SIMCTL_CHILD_AUTOTRICK=1 SIMCTL_CHILD_AUTOSKILL=1 \
  SIMCTL_CHILD_CAPTURE_TIMES=end timeout 420 xcrun simctl launch --console-pty $D com.rebuild.fgowaltz > "$OUT/q$q.log" 2>&1
  t=$(( $(date +%s) - start ))
  res=$(grep -m1 -E "\[Result\] (tutorial )?quest" "$OUT/q$q.log" | sed 's/.*\[Result\] //')
  np=$(grep -m1 -E "\[NotePlayer\] end" "$OUT/q$q.log" | sed 's/.*end: //')
  ms=$(grep -cE "\[MasterSkill\] (Open|Turn|Lift)" "$OUT/q$q.log")
  tu=$(grep -cE "\[TensionUp\] Lv" "$OUT/q$q.log")
  ex=$(grep -cE "Exception" "$OUT/q$q.log")
  er=$(grep -cE "\[(Catalog|Sound)\].*(missing|not found)|Error" "$OUT/q$q.log")
  echo "q$q ${t}s | ${res:-NO RESULT} | $np | skills $ms cutins $tu | exc $ex err $er" | tee -a "$SUM"
done

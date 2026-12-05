#!/bin/bash
# 見本の HTML（?t= で止められるもの）を、コマごとに撮って mp4 にする。
# 使い方: bash render.sh <html の名前> <秒数> <出力 mp4> [fps]
NAME=$1; SECS=$2; OUT=$3; FPS=${4:-12}
EDGE="/c/Program Files (x86)/Microsoft/Edge/Application/msedge.exe"
WORK=${WORK:-C:/Users/trish/AppData/Local/Temp/claude/s/385836106063/scratchpad/frames_$NAME}; rm -rf "$WORK"; mkdir -p "$WORK"
N=$(node -e "console.log(Math.round($SECS*$FPS))")
for ((i=0;i<=N;i++)); do
  t=$(node -e "console.log(($i/$FPS).toFixed(3))")
  "$EDGE" --headless=new --disable-gpu --user-data-dir="$WORK/u$i" --allow-file-access-from-files --hide-scrollbars \
    --virtual-time-budget=1500 --window-size=1920,1080 --screenshot="$WORK/f$(printf %04d $i).png" \
    "file:///C:/claude/JeanKenChan/DevTools/Mockups/anim/$NAME.html?t=$t" 2>/dev/null
done
sleep 3
ffmpeg -v error -y -framerate $FPS -i "$WORK/f%04d.png" -vf "scale=1280:-2,format=yuv420p" -c:v libx264 -crf 20 "$OUT"
echo "frames=$(ls $WORK/f*.png | wc -l) out=$OUT"

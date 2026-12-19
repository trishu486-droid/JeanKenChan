# 河川敷でりぼんを見つける。PNG 5枚と同じフォルダで実行。FFmpeg と ffprobe を使用。
# pwsh -File ./render_ribbon_found_v3.ps1 -OutputName ribbon_found_copy.mp4
param([string]$OutputName = 'ribbon_found_v3.mp4')
$ErrorActionPreference = 'Stop'
$target = Join-Path $PSScriptRoot $OutputName
if(Test-Path -LiteralPath $target){throw '同名ファイルがあります。-OutputName で別名を指定してください。'}
# 絵、フレーム数、開始倍率、終了倍率、中心の横と縦、静止フレーム数、白フラッシュ
$shots = @(
 'k1 72 1.00 1.13 0.63 0.23 0 -',
 'k2 108 1.00 1.15 0.24 0.68 0 -',
 'k3 90 1.00 1.07 0.49 0.33 0 -',
 'k4a 90 1.00 1.04 0.64 0.20 0 -',
 'k4b 102 1.04 1.00 0.64 0.20 30 -'
)
$inputs = @()
$filters = @()
for ($i=0; $i -lt $shots.Count; $i++) {
    $id,$count,$from,$to,$cx,$cy,$hold,$flash = $shots[$i] -split '\s+'
    $file = Join-Path $PSScriptRoot "$id.png"
    if (!(Test-Path -LiteralPath $file)) { throw "画像がありません $file" }
    $inputs += @('-i',$file)
    $last = [int]$count - [int]$hold - 1
    $z = "$from+($to-$from)*(1-cos(PI*min(on/$last,1)))/2"
    $fx = ''
    if ($flash -eq 'out') { $fx = ",fade=t=out:s=$([int]$count-4):n=4:c=white" }
    if ($flash -eq 'in') { $fx = ',fade=t=in:s=0:n=4:c=white' }
    # 4倍に拡大してからカメラを動かす。最後の絵は全体表示で1秒静止。
    $filters += "[${i}:v]scale=iw*4:ih*4:flags=lanczos:out_color_matrix=bt709,format=yuv444p,zoompan=z='$z':x='(iw-iw/zoom)*$cx':y='(ih-ih/zoom)*$cy':d=${count}:s=1920x1080:fps=30,setsar=1$fx[v$i]"
}

# 振り向きだけ短く重ねて顔が二重に見える時間を抑える。
$filters += '[v0][v1]xfade=transition=fade:duration=0.6:offset=1.8[a]'
$filters += '[a][v2]xfade=transition=fade:duration=0.8:offset=4.6[b]'
$filters += '[b][v3]xfade=transition=fade:duration=0.8:offset=6.8[c]'
$filters += '[c][v4]xfade=transition=fade:duration=0.2:offset=9.6,format=yuv420p[film]'
& ffmpeg -hide_banner -loglevel error -n @inputs -filter_complex_threads 3 -filter_complex ($filters -join ';') -map '[film]' -an -r 30 -c:v libx264 -threads 5 -preset medium -crf 15 -colorspace bt709 -color_trc bt709 -color_primaries bt709 -movflags +faststart $target
if ($LASTEXITCODE) { throw '映像の書き出しに失敗しました' }
& ffprobe -v error -show_entries stream=codec_name,width,height,r_frame_rate,nb_frames,duration -of csv $target





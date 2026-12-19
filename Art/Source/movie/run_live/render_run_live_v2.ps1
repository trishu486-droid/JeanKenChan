# るんの引退ライブ。PNG 10枚の隣で実行。FFmpeg と ffprobe が必要。
# pwsh -File ./render_run_live_v2.ps1 -OutputName run_live_copy.mp4
param([string]$OutputName = 'run_live_v2.mp4')
$ErrorActionPreference = 'Stop'
$target = Join-Path $PSScriptRoot $OutputName
if (Test-Path -LiteralPath $target) { throw "保存先に同名のファイルがあります。-OutputName で別名を指定してください。" }
# 絵、長さ（30コマ/秒）、開始と終了の倍率、寄る中心の横と縦、静止コマ、白の出入り
$shots = @(
 'k1  72 1.00 1.12 0.49 0.43 0 -',
 'k2a 66 1.00 1.06 0.51 0.40 0 out',
 'k2b 54 1.06 1.11 0.51 0.40 0 in',
 'k2e 30 1.02 1.10 0.43 0.37 0 -',
 'k2c 30 1.08 1.00 0.50 0.03 0 -',
 'k2d 30 1.00 1.07 0.37 0.18 0 -',
 'k2f 30 1.09 1.00 0.53 0.35 0 -',
 'k2g 30 1.00 1.07 0.61 0.26 0 out',
 'k3  69 1.00 1.05 0.61 0.15 0 in',
 'k4_raised 90 1.05 1.00 0.61 0.15 24 -'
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
    # 4倍に拡大してからカメラを動かす。最後の絵は全体表示で0.8秒静止。
    $filters += "[${i}:v]scale=iw*4:ih*4:flags=lanczos:out_color_matrix=bt709,format=yuv444p,zoompan=z='$z':x='(iw-iw/zoom)*$cx':y='(ih-ih/zoom)*$cy':d=${count}:s=1920x1080:fps=30,setsar=1$fx[v$i]"
}
# 入口は18コマ、最後は15コマ重ねる。ダンスは1秒ずつ切り替える。
$filters += '[v0][v1]xfade=transition=fade:duration=0.6:offset=1.8[opening]'
$filters += '[v8][v9]xfade=transition=fade:duration=0.5:offset=1.8[ending]'
$filters += '[opening][v2][v3][v4][v5][v6][v7][ending]concat=n=8:v=1:a=0,format=yuv420p[film]'
& ffmpeg -hide_banner -loglevel error -n @inputs -filter_complex_threads 3 -filter_complex ($filters -join ';') -map '[film]' -an -r 30 -c:v libx264 -threads 5 -preset medium -crf 15 -colorspace bt709 -color_trc bt709 -color_primaries bt709 -movflags +faststart $target
if ($LASTEXITCODE) { throw '映像の書き出しに失敗しました' }
& ffprobe -v error -show_entries stream=codec_name,width,height,r_frame_rate,nb_frames,duration -of csv $target



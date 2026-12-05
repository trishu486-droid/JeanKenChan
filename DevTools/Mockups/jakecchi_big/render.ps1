param([string[]]$Names)
# Render mockup HTML to 1920x1080 PNG with headless Edge (ASCII only: PowerShell 5.1 reads this as ANSI)
$edge = "C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe"
if (-not (Test-Path $edge)) { $edge = "C:\Program Files\Microsoft\Edge\Application\msedge.exe" }
$d = $PSScriptRoot
$url = "file:///" + $d.Replace([char]92, [char]47)
$out = "C:\Users\trish\AppData\Local\Temp\claude\s\385836106063\scratchpad\styles"
New-Item -ItemType Directory -Force $out | Out-Null
foreach ($n in $Names) {
  Start-Process -FilePath $edge -ArgumentList "--headless=new","--disable-gpu","--hide-scrollbars","--user-data-dir=$env:TEMP\jkcedge","--window-size=1920,1080","--virtual-time-budget=8000","--screenshot=$out\$n.png","$url/$n.html" -Wait
}

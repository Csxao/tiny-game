# 安装 Google 官方 cmdline-tools（Unity 2022.3.62 打包时需要）
# 双击 fix-cmdline-tools.cmd 运行

$ErrorActionPreference = "Stop"
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
$ProgressPreference = "SilentlyContinue"

$SDK = "D:\Unity\Editor\Data\PlaybackEngines\AndroidPlayer\SDK"
$Log = "D:\UnityModuleCache\cmdline-tools.log"
New-Item -ItemType Directory -Force -Path "D:\UnityModuleCache" | Out-Null
try { Start-Transcript -Path $Log -Force | Out-Null } catch {}

try {
  if (-not (Test-Path $SDK)) { throw "SDK dir not found: $SDK" }

  $zip = Join-Path $env:TEMP "cmdline_tools.zip"
  if (Test-Path $zip) { Remove-Item $zip -Force }

  $candidates = @(
    "https://dl.google.com/android/repository/commandlinetools-win-9477386_latest.zip",
    "https://dl.google.com/android/repository/commandlinetools-win-11076708_latest.zip"
  )

  $ok = $false
  foreach ($url in $candidates) {
    try {
      Write-Host "[down] $url" -ForegroundColor Cyan
      Invoke-WebRequest -Uri $url -OutFile $zip -UseBasicParsing
      Write-Host ("       ok {0:N0} MB" -f ((Get-Item $zip).Length / 1MB)) -ForegroundColor Green
      $ok = $true
      break
    } catch {
      Write-Host ("       failed: {0}" -f $_.Exception.Message) -ForegroundColor DarkYellow
    }
  }
  if (-not $ok) { throw "all download urls failed" }

  $tmp = Join-Path $env:TEMP "cmdline_tools_extract"
  if (Test-Path $tmp) { Remove-Item $tmp -Recurse -Force }
  New-Item -ItemType Directory -Force -Path $tmp | Out-Null
  Expand-Archive -Path $zip -DestinationPath $tmp -Force
  $src = Join-Path $tmp "cmdline-tools"
  if (-not (Test-Path (Join-Path $src "bin\sdkmanager.bat"))) { throw "unexpected zip layout: no cmdline-tools/bin/sdkmanager.bat" }

  $dst = Join-Path $SDK "cmdline-tools\latest"
  if (Test-Path $dst) { Remove-Item $dst -Recurse -Force }
  New-Item -ItemType Directory -Force -Path (Split-Path $dst) | Out-Null
  Move-Item $src $dst

  # 预先写入已接受的许可，避免打包时卡在 license
  $lic = Join-Path $SDK "licenses"
  New-Item -ItemType Directory -Force -Path $lic | Out-Null
  @(
    "24333f8a63b6825ea9c5514f83c2829b004d1fee",
    "84831b9409646a918e30573bab4c9c91346d8abd",
    "d975f751698a77b662f1254ddbeed3901e976f5a"
  ) | Set-Content -Path (Join-Path $lic "android-sdk-license") -Encoding ASCII

  Write-Host "`n[ok] installed to: $dst" -ForegroundColor Green
  Get-Content (Join-Path $dst "source.properties") | Select-Object -First 6 | ForEach-Object { Write-Host "     $_" }
  Write-Host "`nnext: restart Unity completely, then Build again" -ForegroundColor Yellow
}
catch {
  Write-Host "`n[FAILED] $($_.Exception.Message)" -ForegroundColor Red
  Write-Host $_.ScriptStackTrace -ForegroundColor DarkGray
}
finally {
  Write-Host "`nlog: $Log" -ForegroundColor DarkGray
  Read-Host "`npress Enter to close"
  try { Stop-Transcript | Out-Null } catch {}
}

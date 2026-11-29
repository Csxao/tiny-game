# Unity 2022.3.62f2c1 的 Android 模块手动安装（Hub 不认 c1 中国版）
# 请双击同目录的 install-android-module.cmd 运行，不要直接双击本文件

$ErrorActionPreference = "Stop"
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
$ProgressPreference = "SilentlyContinue"

$Cache = "D:\UnityModuleCache"
$UnityRoot = "D:\Unity"
$AP = Join-Path $UnityRoot "Editor\Data\PlaybackEngines\AndroidPlayer"
$Log = Join-Path $Cache "install.log"

New-Item -ItemType Directory -Force -Path $Cache | Out-Null
try { Start-Transcript -Path $Log -Force | Out-Null } catch {}

try {
  Write-Host "===== 0. check =====" -ForegroundColor Yellow
  if (-not (Test-Path "$UnityRoot\Editor\Unity.exe")) {
    throw "not found: $UnityRoot\Editor\Unity.exe"
  }
  Write-Host "unity ok: $UnityRoot"

  $files = @(
    @{ Name = "UnitySetup-Android-Support-for-Editor-2022.3.62f2c1.exe"
       Url  = "https://download.unitychina.cn/download_unity/92e6e6be66dc/TargetSupportInstaller/UnitySetup-Android-Support-for-Editor-2022.3.62f2c1.exe" },
    @{ Name = "jdk11.zip"
       Url  = "https://download.unitychina.cn/download_unity/open-jdk/open-jdk-win-x64/jdk11.0.14.1-1_85218201fea144521d643808d167605d6d46cd4fe44ee4001991a3a4b76fdd64.zip" },
    @{ Name = "sdk-tools.zip"
       Url  = "https://dl.google.com/android/repository/sdk-tools-windows-4333796.zip" },
    @{ Name = "build-tools-34.zip"
       Url  = "https://dl.google.com/android/repository/build-tools_r34-windows.zip" },
    @{ Name = "platform-tools.zip"
       Url  = "https://dl.google.com/android/repository/platform-tools_r32.0.0-windows.zip" },
    @{ Name = "platform-35.zip"
       Url  = "https://dl.google.com/android/repository/platform-35_r01.zip" },
    @{ Name = "ndk-r23b.zip"
       Url  = "https://dl.google.com/android/repository/android-ndk-r23b-windows.zip" }
  )

  Write-Host "`n===== 1. download (~1.7 GB) =====" -ForegroundColor Yellow
  foreach ($f in $files) {
    $dst = Join-Path $Cache $f.Name
    if ((Test-Path $dst) -and ((Get-Item $dst).Length -gt 1MB)) {
      Write-Host ("[skip] {0} ({1:N0} MB)" -f $f.Name, ((Get-Item $dst).Length / 1MB))
      continue
    }
    Write-Host ("[down] {0}" -f $f.Name) -ForegroundColor Cyan
    $tmp = "$dst.part"
    if (Test-Path $tmp) { Remove-Item $tmp -Force }
    Invoke-WebRequest -Uri $f.Url -OutFile $tmp -UseBasicParsing
    Move-Item $tmp $dst -Force
    Write-Host ("       ok {0:N0} MB" -f ((Get-Item $dst).Length / 1MB)) -ForegroundColor Green
  }

  Write-Host "`n===== 2. Android Player =====" -ForegroundColor Yellow
  if (Test-Path $AP) {
    Write-Host "[skip] exists: $AP"
  } else {
    Write-Host "install window will open; choose path: $UnityRoot  (the folder that contains Editor)" -ForegroundColor Yellow
    Start-Process (Join-Path $Cache "UnitySetup-Android-Support-for-Editor-2022.3.62f2c1.exe") -Wait
    if (-not (Test-Path $AP)) { throw "AndroidPlayer not found after install: $AP" }
    Write-Host "[ok] Android Player" -ForegroundColor Green
  }

  Write-Host "`n===== 3. unzip JDK / SDK / NDK =====" -ForegroundColor Yellow
  $tmpDir = Join-Path $Cache "_extract"
  if (Test-Path $tmpDir) { Remove-Item $tmpDir -Recurse -Force }
  New-Item -ItemType Directory -Force -Path $tmpDir | Out-Null

  $hasTar = $null -ne (Get-Command tar.exe -ErrorAction SilentlyContinue)
  function Unzip($zip, $dest) {
    if (Test-Path $dest) { Remove-Item $dest -Recurse -Force }
    New-Item -ItemType Directory -Force -Path $dest | Out-Null
    if ($hasTar) { & tar.exe -xf $zip -C $dest } else { Expand-Archive -Path $zip -DestinationPath $dest -Force }
  }

  Write-Host "[unzip] OpenJDK" -ForegroundColor Cyan
  $jdkDst = Join-Path $AP "OpenJDK"
  if (Test-Path $jdkDst) { Remove-Item $jdkDst -Recurse -Force }
  New-Item -ItemType Directory -Force -Path $jdkDst | Out-Null
  $jdkZip = Join-Path $Cache "jdk11.zip"
  if ($hasTar) { & tar.exe -xf $jdkZip -C $jdkDst } else { Expand-Archive -Path $jdkZip -DestinationPath $jdkDst -Force }

  Write-Host "[unzip] NDK r23b (788 MB)" -ForegroundColor Cyan
  Unzip (Join-Path $Cache "ndk-r23b.zip") (Join-Path $tmpDir "ndk")
  $ndkSrc = Get-ChildItem (Join-Path $tmpDir "ndk") -Directory | Where-Object { $_.Name -like "android-ndk*" } | Select-Object -First 1
  $ndkDst = Join-Path $AP "NDK"
  if (Test-Path $ndkDst) { Remove-Item $ndkDst -Recurse -Force }
  Move-Item $ndkSrc.FullName $ndkDst

  Write-Host "[unzip] SDK components" -ForegroundColor Cyan
  $sdk = Join-Path $AP "SDK"
  New-Item -ItemType Directory -Force -Path $sdk | Out-Null

  Unzip (Join-Path $Cache "sdk-tools.zip") (Join-Path $tmpDir "sdktools")
  if (Test-Path (Join-Path $sdk "tools")) { Remove-Item (Join-Path $sdk "tools") -Recurse -Force }
  Move-Item (Join-Path $tmpDir "sdktools\tools") (Join-Path $sdk "tools")

  Unzip (Join-Path $Cache "build-tools-34.zip") (Join-Path $tmpDir "bt")
  $btSrc = Get-ChildItem (Join-Path $tmpDir "bt") -Directory | Select-Object -First 1
  New-Item -ItemType Directory -Force -Path (Join-Path $sdk "build-tools") | Out-Null
  $btDst = Join-Path $sdk "build-tools\34.0.0"
  if (Test-Path $btDst) { Remove-Item $btDst -Recurse -Force }
  Move-Item $btSrc.FullName $btDst

  Unzip (Join-Path $Cache "platform-tools.zip") (Join-Path $tmpDir "pt")
  if (Test-Path (Join-Path $sdk "platform-tools")) { Remove-Item (Join-Path $sdk "platform-tools") -Recurse -Force }
  Move-Item (Join-Path $tmpDir "pt\platform-tools") (Join-Path $sdk "platform-tools")

  Unzip (Join-Path $Cache "platform-35.zip") (Join-Path $tmpDir "p35")
  $p35Src = Get-ChildItem (Join-Path $tmpDir "p35") -Directory | Select-Object -First 1
  New-Item -ItemType Directory -Force -Path (Join-Path $sdk "platforms") | Out-Null
  $p35Dst = Join-Path $sdk "platforms\android-35"
  if (Test-Path $p35Dst) { Remove-Item $p35Dst -Recurse -Force }
  Move-Item $p35Src.FullName $p35Dst

  Remove-Item $tmpDir -Recurse -Force

  Write-Host "`n===== 4. self check =====" -ForegroundColor Yellow
  $checks = @(
    @{ Path = "$AP\OpenJDK\bin\java.exe";                  Label = "OpenJDK" },
    @{ Path = "$AP\NDK\ndk-build.cmd";                     Label = "NDK" },
    @{ Path = "$AP\SDK\platform-tools\adb.exe";            Label = "adb" },
    @{ Path = "$AP\SDK\platforms\android-35\android.jar";  Label = "platform-35" },
    @{ Path = "$AP\SDK\build-tools\34.0.0\aapt2.exe";      Label = "build-tools 34" }
  )
  $ok = $true
  foreach ($c in $checks) {
    if (Test-Path $c.Path) { Write-Host ("  [OK]   {0}" -f $c.Label) -ForegroundColor Green }
    else { Write-Host ("  [MISS] {0} -> {1}" -f $c.Label, $c.Path) -ForegroundColor Red; $ok = $false }
  }
  if ($ok) {
    Write-Host "`nALL OK. back to Unity: File > Build Settings > Android > Switch Platform" -ForegroundColor Green
  } else {
    Write-Host "`nsomething missing, see above" -ForegroundColor Red
  }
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

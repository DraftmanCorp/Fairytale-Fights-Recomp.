param([string]$Preset = "win-amd64-release", [string]$Target = "", [string]$GameRoot = "")

# Portable build script for Fairytale Fights Recomp.
# Finds Visual Studio Build Tools (MSVC + Windows SDK), Clang, CMake and Ninja,
# sets up the environment directly (no vswhere, no VsDevCmd.bat), then builds.

[Console]::OutputEncoding = [System.Text.Encoding]::UTF8
$ErrorActionPreference = "Stop"
if (-not $env:PATHEXT) { $env:PATHEXT = ".COM;.EXE;.BAT;.CMD;.VBS;.VBE;.JS;.JSE;.WSF;.WSH;.MSC" }
if (-not $env:SystemRoot) { $env:SystemRoot = [Environment]::GetFolderPath("Windows") }
if (-not $env:SystemRoot) { $env:SystemRoot = "C:\Windows" }
$sys32 = Join-Path $env:SystemRoot "System32"
if (($env:PATH -split ';') -notcontains $sys32) { $env:PATH = "$sys32;$env:PATH" }

$root = Split-Path -Parent $PSScriptRoot
$rexDir = Join-Path $root "recomp-tools\rexglue-dist\win-amd64"

# --- Cartella di gioco per il codegen ---
# Il manifest usa percorsi relativi al progetto. Se il gioco e stato spostato,
# aggiorniamo game_root/file_path con la cartella configurata nel launcher.
$manifest = Join-Path $root "FairytaleFightsRecomp\FairytaleFights_manifest.toml"
if (-not $GameRoot) {
  $ini = Join-Path $root "FairyTaleFightRecompLauncher.ini"
  if (Test-Path $ini) {
    $inGioco = $false
    foreach ($line in Get-Content -LiteralPath $ini -ErrorAction SilentlyContinue) {
      $t = $line.Trim()
      if ($t -match '^\[(.+)\]$') { $inGioco = ($Matches[1] -ieq 'Gioco'); continue }
      if ($inGioco -and $t -match '^GameFolder=(.*)$') { $GameRoot = $Matches[1].Trim(); break }
    }
  }
}
if ($GameRoot) { $GameRoot = $GameRoot.TrimEnd([char[]]@('\', '/')) }
# Se GameRoot e un file (immagine disco .iso), estrae solo default.xex per il codegen.
# Il gioco a runtime monta direttamente l'ISO tramite title.game_root.
function Extract-GdfxDefaultXex([string]$isoPath, [string]$outFile) {
  $magic = [System.Text.Encoding]::ASCII.GetBytes("MICROSOFT*XBOX*MEDIA")
  $xexMagic = [System.Text.Encoding]::ASCII.GetBytes("XEX2")
  $gameOffsets = @(0x00000000, 0x0000FB20, 0x00020600, 0x02080000, 0x0FD90000)
  $sector = 2048
  $volSector = 32
  $fs = [System.IO.File]::Open($isoPath, [System.IO.FileMode]::Open, [System.IO.FileAccess]::Read, [System.IO.FileShare]::Read)
  try {
    $gameOffset = -1
    foreach ($off in $gameOffsets) {
      $pos = [int64]$off + [int64]$volSector * $sector
      if ($pos + $magic.Length -gt $fs.Length) { continue }
      $null = $fs.Seek($pos, [System.IO.SeekOrigin]::Begin)
      $buf = New-Object byte[] $magic.Length
      if ($fs.Read($buf, 0, $buf.Length) -ne $buf.Length) { continue }
      $same = $true
      for ($i = 0; $i -lt $magic.Length; $i++) { if ($buf[$i] -ne $magic[$i]) { $same = $false; break } }
      if ($same) { $gameOffset = [int64]$off; break }
    }
    if ($gameOffset -lt 0) { return $false }
    $volume = $gameOffset + [int64]$volSector * $sector
    $null = $fs.Seek($volume + 20, [System.IO.SeekOrigin]::Begin)
    $hdr = New-Object byte[] 8
    if ($fs.Read($hdr, 0, 8) -ne 8) { return $false }
    $rootSector = [BitConverter]::ToUInt32($hdr, 0)
    $rootSize = [BitConverter]::ToUInt32($hdr, 4)
    if ($rootSize -lt 13 -or $rootSize -gt 33554432) { return $false }
    $rootOffset = $gameOffset + [int64]$rootSector * $sector
    if ($rootOffset + $rootSize -gt $fs.Length) { return $false }
    $null = $fs.Seek($rootOffset, [System.IO.SeekOrigin]::Begin)
    $table = New-Object byte[] ([int]$rootSize)
    $readTotal = 0
    while ($readTotal -lt $table.Length) {
      $n = $fs.Read($table, $readTotal, $table.Length - $readTotal)
      if ($n -le 0) { return $false }
      $readTotal += $n
    }
    $xexSector = [uint32]0
    $xexLength = [uint32]0
    $found = $false
    $stack = New-Object System.Collections.Generic.Stack[int]
    $seen = New-Object 'System.Collections.Generic.HashSet[int]'
    $stack.Push(0)
    while ($stack.Count -gt 0 -and -not $found) {
      $idx = $stack.Pop()
      if ($idx -lt 0 -or -not $seen.Add($idx)) { continue }
      $ti = [int]($idx * 4)
      if ($ti + 14 -gt $table.Length) { continue }
      $left = [BitConverter]::ToUInt16($table, $ti)
      $right = [BitConverter]::ToUInt16($table, $ti + 2)
      $sec = [BitConverter]::ToUInt32($table, $ti + 4)
      $len = [BitConverter]::ToUInt32($table, $ti + 8)
      $attr = $table[$ti + 12]
      $nameLen = [int]$table[$ti + 13]
      if ($ti + 14 + $nameLen -gt $table.Length) { continue }
      $name = [System.Text.Encoding]::ASCII.GetString($table, $ti + 14, $nameLen)
      if (($attr -band 0x10) -eq 0 -and $name -ieq "default.xex") {
        $xexSector = $sec
        $xexLength = $len
        $found = $true
        break
      }
      if ($right -ne 0) { $stack.Push([int]$right) }
      if ($left -ne 0) { $stack.Push([int]$left) }
    }
    if (-not $found -or $xexLength -eq 0) { return $false }
    $xexOffset = $gameOffset + [int64]$xexSector * $sector
    if ($xexOffset + $xexLength -gt $fs.Length) { return $false }
    $null = $fs.Seek($xexOffset, [System.IO.SeekOrigin]::Begin)
    $sig = New-Object byte[] 4
    $null = $fs.Read($sig, 0, 4)
    if ($sig[0] -ne $xexMagic[0] -or $sig[1] -ne $xexMagic[1] -or $sig[2] -ne $xexMagic[2] -or $sig[3] -ne $xexMagic[3]) { return $false }
    $null = $fs.Seek($xexOffset, [System.IO.SeekOrigin]::Begin)
    $dir = Split-Path -Parent $outFile
    if (-not (Test-Path $dir)) { $null = New-Item -ItemType Directory -Path $dir -Force }
    $out = [System.IO.File]::Create($outFile)
    try {
      $buf = New-Object byte[] (8 * 1024 * 1024)
      $remain = [int64]$xexLength
      while ($remain -gt 0) {
        $want = [int][Math]::Min([int64]$buf.Length, $remain)
        $n = $fs.Read($buf, 0, $want)
        if ($n -le 0) { return $false }
        $out.Write($buf, 0, $n)
        $remain -= $n
      }
    } finally { $out.Close() }
    return $true
  } finally { $fs.Close() }
}

if ($GameRoot -and (Test-Path -LiteralPath $GameRoot -PathType Leaf)) {
  $isoSource = $GameRoot
  $cacheDir = Join-Path $root "FairytaleFightsRecomp\.cache"
  $cacheXex = Join-Path $cacheDir "default.xex"
  $stampFile = Join-Path $cacheDir "iso.stamp"
  $item = Get-Item -LiteralPath $isoSource
  $stampVal = $item.FullName + "|" + $item.Length + "|" + $item.LastWriteTimeUtc.Ticks
  $needExtract = $true
  if ((Test-Path -LiteralPath $cacheXex) -and (Test-Path -LiteralPath $stampFile)) {
    try {
      if (([System.IO.File]::ReadAllText($stampFile)).Trim() -eq $stampVal) { $needExtract = $false }
    } catch { }
  }
  if ($needExtract) {
    Write-Host "== Estrazione di default.xex dall'immagine disco =="
    $ok = $false
    try { $ok = Extract-GdfxDefaultXex $isoSource $cacheXex } catch { $ok = $false }
    if (-not $ok) {
      Write-Host "[ERRORE] Immagine disco non valida o default.xex non trovato: $isoSource"
      exit 1
    }
    [System.IO.File]::WriteAllText($stampFile, $stampVal, (New-Object System.Text.UTF8Encoding($false)))
  }
  $GameRoot = $cacheDir
  Write-Host "== Immagine disco: $isoSource =="
}

if ($GameRoot -and (Test-Path (Join-Path $GameRoot "default.xex"))) {
  $gr = $GameRoot.Replace('\', '/').Replace('"', '')
  if (Test-Path $manifest) {
    $text = [System.IO.File]::ReadAllText($manifest)
    $grEsc = $gr.Replace('$', '$$')
    $new = [regex]::Replace($text, '(?m)^game_root\s*=\s*".*?"', 'game_root = "' + $grEsc + '"')
    $new = [regex]::Replace($new, '(?m)^file_path\s*=\s*".*?"', 'file_path = "' + $grEsc + '/default.xex"')
    if ($new -ne $text) {
      [System.IO.File]::WriteAllText($manifest, $new, (New-Object System.Text.UTF8Encoding($false)))
    }
  }
}

function Fail([string]$message) {
  Write-Host "[ERRORE] $message"
  exit 1
}

if (-not (Test-Path (Join-Path $root "FairytaleFightsRecomp\CMakeLists.txt"))) {
  Fail "progetto non trovato: manca FairytaleFightsRecomp\CMakeLists.txt accanto a recomp-tools."
}
if (-not (Test-Path (Join-Path $rexDir "bin\rexglue.exe"))) {
  Fail "SDK ReXGlue non trovato in recomp-tools\rexglue-dist\win-amd64."
}
if (-not (Test-Path (Join-Path $rexDir "bin\rexhid.dll"))) {
  Fail "SDK ReXGlue incompleto: manca recomp-tools\rexglue-dist\win-amd64\bin\rexhid.dll. Avvia il launcher aggiornato, che ripristina il file, oppure copialo dal PC dove la build funziona."
}

# Cartelle utente: non dipendono solo dalle variabili d'ambiente, che alcuni launcher non passano.
$pf86 = [Environment]::GetFolderPath("ProgramFilesX86")
if (-not $pf86) { $pf86 = "C:\Program Files (x86)" }
$localApp = $env:LOCALAPPDATA
if (-not $localApp -or -not (Test-Path $localApp)) { $localApp = [Environment]::GetFolderPath("LocalApplicationData") }
$appData = $env:APPDATA
if (-not $appData -or -not (Test-Path $appData)) { $appData = [Environment]::GetFolderPath("ApplicationData") }

# --- Visual Studio Build Tools (MSVC + Windows SDK) ---
$vsPath = $null
$vswhere = Join-Path $pf86 "Microsoft Visual Studio\Installer\vswhere.exe"
if (Test-Path $vswhere) {
  try {
    $vw = & $vswhere -products * -version "[17.0,18.0)" -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath 2>$null | Select-Object -First 1
    if ($vw) {
      $vw = $vw.Trim()
      if ((Test-Path (Join-Path $vw "VC\Tools\MSVC"))) { $vsPath = $vw }
    }
  } catch { }
}
$vsRoots = @()
foreach ($pf in @($pf86, [Environment]::GetFolderPath("ProgramFiles"), $env:ProgramFiles, "C:\Program Files")) {
  if (-not $pf) { continue }
  $vs2022 = Join-Path $pf "Microsoft Visual Studio\2022"
  if (Test-Path $vs2022) {
    foreach ($edition in @("BuildTools", "Community", "Professional", "Enterprise")) {
      $candidate = Join-Path $vs2022 $edition
      if (Test-Path $candidate) { $vsRoots += $candidate }
    }
    $vsRoots += (Get-ChildItem $vs2022 -Directory -ErrorAction SilentlyContinue | ForEach-Object { $_.FullName })
  }
}
if (-not $vsPath) {
  foreach ($candidate in ($vsRoots | Select-Object -Unique)) {
    if (Test-Path (Join-Path $candidate "VC\Tools\MSVC")) { $vsPath = $candidate; break }
  }
}
if (-not $vsPath -and (Test-Path $vswhere)) {
  try {
    $vw = & $vswhere -products * -version "[17.0,18.0)" -property installationPath 2>$null | Select-Object -First 1
    if ($vw) {
      $vw = $vw.Trim()
      if ((Test-Path (Join-Path $vw "VC\Tools\MSVC"))) { $vsPath = $vw }
    }
  } catch { }
}
if (-not $vsPath) {
  Fail 'Visual Studio 2022 Build Tools non trovati. Scarica https://aka.ms/vs/17/release/vs_BuildTools.exe , avvialo e seleziona il carico di lavoro "Sviluppo di applicazioni desktop con C++". In alternativa, da PowerShell amministratore: winget install Microsoft.VisualStudio.2022.BuildTools --override "--wait --passive --add Microsoft.VisualStudio.Workload.VCTools --includeRecommended"'
}

$msvc = $null
$msvcDirs = Get-ChildItem (Join-Path $vsPath "VC\Tools\MSVC") -Directory -ErrorAction SilentlyContinue | Sort-Object Name -Descending
foreach ($d in $msvcDirs) {
  if ((Test-Path (Join-Path $d.FullName "include")) -and (Test-Path (Join-Path $d.FullName "lib\x64"))) { $msvc = $d.FullName; break }
}
if (-not $msvc) {
  Fail "librerie C++ MSVC non trovate in $vsPath\VC\Tools\MSVC. Ripara l'installazione di Visual Studio Build Tools."
}

$sdkRoot = $null
foreach ($regPath in @("HKLM:\SOFTWARE\Microsoft\Windows Kits\Installed Roots", "HKLM:\SOFTWARE\WOW6432Node\Microsoft\Windows Kits\Installed Roots")) {
  try {
    $props = Get-ItemProperty -Path $regPath -ErrorAction Stop
    if ($props.KitsRoot10) { $sdkRoot = $props.KitsRoot10; break }
  } catch { }
}
if (-not $sdkRoot) { $sdkRoot = Join-Path $pf86 "Windows Kits\10" }
if (-not (Test-Path $sdkRoot)) {
  Fail "Windows SDK non trovato. Installa il componente 'Windows 11 SDK' o 'Windows 10 SDK' in Visual Studio Build Tools."
}
$sdkVer = $null
$sdkIncRoot = Join-Path $sdkRoot "Include"
if (Test-Path $sdkIncRoot) {
  $sdkDirs = Get-ChildItem $sdkIncRoot -Directory -ErrorAction SilentlyContinue | Where-Object { Test-Path (Join-Path $_.FullName "um\Windows.h") }
  $best = $null
  foreach ($d in $sdkDirs) {
    $v = $null
    try { $v = [version]$d.Name } catch { }
    if ($v -and (-not $best -or $v -gt $best.ver)) { $best = @{ ver = $v; name = $d.Name } }
  }
  if ($best) { $sdkVer = $best.name }
}
if (-not $sdkVer -or -not (Test-Path (Join-Path $sdkRoot "Lib\$sdkVer\um\x64"))) {
  Fail "librerie del Windows SDK non trovate in $sdkRoot. Ripara l'installazione del Windows SDK in Visual Studio Build Tools."
}

Write-Host "== Ambiente Visual Studio ($vsPath) =="
Write-Host "== MSVC $(Split-Path $msvc -Leaf) - Windows SDK $sdkVer =="
[Environment]::SetEnvironmentVariable("INCLUDE", "$msvc\include;$sdkRoot\Include\$sdkVer\ucrt;$sdkRoot\Include\$sdkVer\um;$sdkRoot\Include\$sdkVer\shared", "Process")
[Environment]::SetEnvironmentVariable("LIB", "$msvc\lib\x64;$sdkRoot\Lib\$sdkVer\ucrt\x64;$sdkRoot\Lib\$sdkVer\um\x64", "Process")
[Environment]::SetEnvironmentVariable("VCToolsInstallDir", "$msvc\", "Process")
[Environment]::SetEnvironmentVariable("WindowsSdkDir", $sdkRoot, "Process")
[Environment]::SetEnvironmentVariable("WindowsSdkVersion", $sdkVer, "Process")
[Environment]::SetEnvironmentVariable("UniversalCRTSdkDir", $sdkRoot, "Process")
[Environment]::SetEnvironmentVariable("UCRTVersion", $sdkVer, "Process")

# --- Cartelle degli strumenti ---
function Add-ToPath([string]$dir) {
  if ($dir -and (Test-Path $dir)) { $env:PATH = "$dir;$env:PATH" }
}

function Expand-Dirs([string[]]$patterns) {
  $result = @()
  foreach ($pat in $patterns) {
    if (-not $pat) { continue }
    try {
      $items = Resolve-Path -Path $pat -ErrorAction SilentlyContinue
      foreach ($it in $items) {
        $p = $it.Path
        if (Test-Path -Path $p -PathType Container) { $result += $p }
      }
    } catch { }
  }
  return $result
}

$searchDirs = @()
$searchDirs += (Join-Path $msvc "bin\Hostx64\x64")
$searchDirs += (Join-Path $sdkRoot "bin\$sdkVer\x64")
$searchDirs += (Join-Path $rexDir "bin")
# Strumenti inclusi nel pacchetto (CMake e Ninja portatili, licenze incluse).
$searchDirs += (Join-Path $root "recomp-tools\win-tools\cmake\bin")
$searchDirs += (Join-Path $root "recomp-tools\win-tools\ninja")
# Clang portatile incluso nel pacchetto (licenza Apache 2.0 con LLVM Exceptions).
$searchDirs += (Join-Path $root "recomp-tools\win-tools\clang\bin")
# Clang (LLVM)
$searchDirs += "C:\Program Files\LLVM\bin"
$searchDirs += "C:\Program Files (x86)\LLVM\bin"
if ($localApp) { $searchDirs += (Join-Path $localApp "Programs\LLVM\bin") }
$searchDirs += (Expand-Dirs @("C:\Users\*\AppData\Local\Programs\LLVM\bin"))
# CMake e Ninja (installer, pip, Visual Studio)
$searchDirs += "C:\Program Files\CMake\bin"
$searchDirs += "C:\Program Files\Ninja"
if ($appData) { $searchDirs += (Join-Path $appData "Python\Scripts") }
if ($localApp) { $searchDirs += (Expand-Dirs @(Join-Path $localApp "Programs\Python\*\Scripts")) }
$searchDirs += (Expand-Dirs @("C:\Users\*\AppData\Roaming\Python\Scripts", "C:\Users\*\AppData\Local\Programs\Python\Python*\Scripts"))
if ($vsPath) {
  $searchDirs += (Join-Path $vsPath "Common7\IDE\CommonExtensions\Microsoft\CMake\CMake\bin")
  $searchDirs += (Join-Path $vsPath "Common7\IDE\CommonExtensions\Microsoft\CMake\Ninja")
}
# Cartelle già nel PATH.
foreach ($p in ($env:PATH -split ';')) {
  if ($p -and (Test-Path $p)) { $searchDirs += $p }
}

function Find-Tool([string]$exeName) {
  $list = @()
  foreach ($d in $searchDirs) {
    $cand = Join-Path $d $exeName
    if (Test-Path $cand) { $list += $cand }
  }
  return $list
}

$clangList = Find-Tool "clang.exe"
$cmakeList = Find-Tool "cmake.exe"
$ninjaList = Find-Tool "ninja.exe"

# Add-ToPath antepone ogni cartella: iterare al contrario mantiene la priorita di $searchDirs.
for ($i = $searchDirs.Count - 1; $i -ge 0; $i--) { Add-ToPath $searchDirs[$i] }

if ($cmakeList.Count -eq 0) {
  Fail "CMake non trovato. Installa CMake (>= 3.25) da https://cmake.org/download/ oppure con 'pip install cmake'."
}
if ($ninjaList.Count -eq 0) {
  Fail "Ninja non trovato. Esegui 'pip install ninja' oppure scaricalo da https://ninja-build.org/."
}
if ($clangList.Count -eq 0) {
  Fail "Clang non trovato. Installa LLVM (versione 22 o successiva) da https://github.com/llvm/llvm-project/releases e aggiungi la cartella bin al PATH."
}
$cmakeExe = $cmakeList[0]
$clangDir = Split-Path $clangList[0] -Parent
Add-ToPath $clangDir
$env:CMAKE_PREFIX_PATH = $rexDir

# Il pacchetto SDK ridotto non contiene le DLL Debug/RelWithDebInfo. CMake controlla
# che esistano tutti i file elencati nelle config, anche quelle non usate dalla build
# Release. Disattiviamo quel controllo nei file *Targets.cmake del pacchetto.
foreach ($f in (Get-ChildItem -Path $rexDir -Recurse -Filter "*Targets.cmake" -File -ErrorAction SilentlyContinue)) {
  try {
    $txt = [System.IO.File]::ReadAllText($f.FullName)
    $patched = $txt.Replace('if(NOT EXISTS "${_cmake_file}")', 'if(FALSE)')
    if ($patched -ne $txt) {
      [System.IO.File]::WriteAllText($f.FullName, $patched, (New-Object System.Text.UTF8Encoding($false)))
    }
  } catch { }
}

Set-Location (Join-Path $root "FairytaleFightsRecomp")
Write-Host "== Configurazione CMake (preset win-amd64) =="
& $cmakeExe --preset win-amd64
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

Write-Host "== Compilazione ($Preset) - PREPARAZIONE IN CORSO, ATTENDERE UN ISTANTE =="
Write-Host "== Preparazione dei file di build e generazione codice... =="
if ($Target -ne "") {
  & $cmakeExe --build --preset $Preset --target $Target
} else {
  & $cmakeExe --build --preset $Preset
}
exit $LASTEXITCODE

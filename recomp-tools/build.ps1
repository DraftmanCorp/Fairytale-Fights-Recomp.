param([string]$Preset = "win-amd64-release", [string]$Target = "", [string]$GameRoot = "")

# Portable build script for Fairytale Fights Recomp (versione 0.2.3).
# Compila con la toolchain MinGW-w64 inclusa (Clang + libc++ + LLD, MinGW-w64 sysroot,
# DirectX-Headers) e il ReXGlue SDK per MinGW incluso: non servono Visual Studio ne il Windows SDK.

[Console]::OutputEncoding = [System.Text.Encoding]::UTF8
$ErrorActionPreference = "Stop"
if (-not $env:PATHEXT) { $env:PATHEXT = ".COM;.EXE;.BAT;.CMD;.VBS;.VBE;.JS;.JSE;.WSF;.WSH;.MSC" }
if (-not $env:SystemRoot) { $env:SystemRoot = [Environment]::GetFolderPath("Windows") }
if (-not $env:SystemRoot) { $env:SystemRoot = "C:\Windows" }
$sys32 = Join-Path $env:SystemRoot "System32"
if (($env:PATH -split ';') -notcontains $sys32) { $env:PATH = "$sys32;$env:PATH" }

$root = Split-Path -Parent $PSScriptRoot
$wt = Join-Path $root "recomp-tools\win-tools"
$rexDir = Join-Path $root "recomp-tools\rexglue-dist\mingw"
$toolchain = Join-Path $wt "mingw-toolchain.cmake"
$clangDir = Join-Path $wt "clang\bin"
$cmakeDir = Join-Path $wt "cmake\bin"
$ninjaDir = Join-Path $wt "ninja"
$mingwDir = Join-Path $wt "mingw"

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
if (-not (Test-Path (Join-Path $clangDir "clang.exe")) -or -not (Test-Path (Join-Path $clangDir "clang++.exe"))) {
  Fail "Clang incluso nel pacchetto non trovato in recomp-tools\win-tools\clang\bin."
}
if (-not (Test-Path (Join-Path $cmakeDir "cmake.exe"))) {
  Fail "CMake incluso nel pacchetto non trovato in recomp-tools\win-tools\cmake\bin."
}
if (-not (Test-Path (Join-Path $ninjaDir "ninja.exe"))) {
  Fail "Ninja incluso nel pacchetto non trovato in recomp-tools\win-tools\ninja."
}
if (-not (Test-Path $toolchain)) {
  Fail "File toolchain MinGW-w64 non trovato: recomp-tools\win-tools\mingw-toolchain.cmake."
}
if (-not (Test-Path (Join-Path $mingwDir "x86_64-w64-mingw32"))) {
  Fail "Sysroot MinGW-w64 non trovato in recomp-tools\win-tools\mingw."
}
if (-not (Test-Path (Join-Path $rexDir "bin\rexglue.exe"))) {
  Fail "SDK ReXGlue per MinGW non trovato in recomp-tools\rexglue-dist\mingw."
}
if (-not (Test-Path (Join-Path $rexDir "bin\rexhid.dll"))) {
  Fail "SDK ReXGlue incompleto: manca recomp-tools\rexglue-dist\mingw\bin\rexhid.dll. Avvia il launcher aggiornato, che ripristina il file, oppure copialo dal PC dove la build funziona."
}

# PATH per questa build: clang, cmake, ninja, DLL del SDK.
$env:PATH = "$clangDir;$cmakeDir;$ninjaDir;$rexDir\bin;$env:PATH"
$cmakeExe = Join-Path $cmakeDir "cmake.exe"
$ninjaExe = Join-Path $ninjaDir "ninja.exe"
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

$srcDir = Join-Path $root "FairytaleFightsRecomp"
$buildDir = Join-Path $srcDir "out\build\win-amd64"
$cache = Join-Path $buildDir "CMakeCache.txt"
if (Test-Path $cache) {
  $compatible = $false
  try {
    $txt = [System.IO.File]::ReadAllText($cache)
    $wantSrc = "CMAKE_HOME_DIRECTORY:INTERNAL=" + $srcDir.Replace('\', '/')
    $wantTc = "CMAKE_TOOLCHAIN_FILE:FILEPATH=" + $toolchain.Replace('\', '/')
    $srcOk = $txt.IndexOf($wantSrc, [System.StringComparison]::OrdinalIgnoreCase) -ge 0
    $tcOk = $txt.IndexOf($wantTc, [System.StringComparison]::OrdinalIgnoreCase) -ge 0
    $genOk = $txt.IndexOf("CMAKE_GENERATOR:INTERNAL=Ninja Multi-Config", [System.StringComparison]::OrdinalIgnoreCase) -ge 0
    $compatible = $srcOk -and $tcOk -and $genOk
  } catch { }
  if (-not $compatible) {
    Write-Host "== Cartella di build precedente non compatibile: la ricreo con MinGW-w64 =="
    Remove-Item -LiteralPath $buildDir -Recurse -Force
  }
}

Set-Location $srcDir
Write-Host "== Configurazione CMake (MinGW-w64 + ReXGlue SDK) =="
& $cmakeExe -S $srcDir -B $buildDir -G "Ninja Multi-Config" `
  "-DCMAKE_TOOLCHAIN_FILE=$toolchain" `
  "-DCMAKE_PREFIX_PATH=$rexDir" `
  "-DCMAKE_CONFIGURATION_TYPES=Release" `
  "-DCMAKE_DEFAULT_BUILD_TYPE=Release" `
  "-DCMAKE_DEFAULT_CONFIGS=Release" `
  "-DCMAKE_MAKE_PROGRAM=$ninjaExe"
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

Write-Host "== Compilazione (Release, MinGW-w64) - PREPARAZIONE IN CORSO, ATTENDERE UN ISTANTE =="
if ($Target -ne "") {
  & $cmakeExe --build $buildDir --config Release --target $Target --parallel
} else {
  & $cmakeExe --build $buildDir --config Release --parallel
}
exit $LASTEXITCODE

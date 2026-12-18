# Compila il launcher FairyTale Fight Recomp in un singolo eseguibile Windows.
# Le immagini dell'interfaccia (cartella assets) vengono incluse come risorse.
$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$csc = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path $csc)) { $csc = Join-Path $env:WINDIR "Microsoft.NET\Framework\v4.0.30319\csc.exe" }
if (-not (Test-Path $csc)) { Write-Host "[ERRORE] csc.exe (.NET Framework 4) non trovato."; exit 1 }

$out = Join-Path $root "FairyTale Fight Recomp Launcher.exe"
$files = @(Get-ChildItem (Join-Path $root "Launcher\*.cs") | ForEach-Object { $_.FullName })
if ($files.Count -eq 0) { Write-Host "[ERRORE] Nessun sorgente in Launcher\*.cs"; exit 1 }

$assets = @("bg.png", "pulsante_1.png", "pulsante_1_pressed.png", "pulsante_2.png", "pulsante_2_pressed.png", "pulsante_3.png", "pulsante_3_pressed.png", "pulsante_4.png", "pulsante_4_pressed.png", "pulsante_chiudi.png", "pulsante_chiudi_hover.png", "toggle_active.png", "toggle_inactive.png", "cursor.png", "norwester.ttf", "norwester.otf", "icon.ico")
$res = @()
foreach ($a in $assets) {
    $p = Join-Path $root ("assets\" + $a)
    if (-not (Test-Path $p)) { Write-Host "[ERRORE] Immagine mancante: $p"; exit 1 }
    $res += ("/resource:" + $p + "," + $a)
}

$rexhid = Join-Path $root "recomp-tools\rexglue-dist\win-amd64\bin\rexhid.dll"
if (-not (Test-Path $rexhid)) { Write-Host "[ERRORE] File mancante: $rexhid"; exit 1 }
$res += ("/resource:" + $rexhid + ",rexhid.dll")

$iconPath = Join-Path $root "assets\icon.ico"
& $csc /nologo /target:winexe /optimize+ "/out:$out" "/win32icon:$iconPath" /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Core.dll /r:System.dll @res $files
exit $LASTEXITCODE

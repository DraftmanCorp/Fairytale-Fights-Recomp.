@echo off
rem Launch the recompiled Fairytale Fights with the extracted game files in the parent folder.
cd /d "%~dp0.."
"%~dp0out\build\win-amd64\Release\FairytaleFights.exe" --title.game_root=. %*

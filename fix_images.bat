@echo off
set "SRC=C:\Users\Riyad\.gemini\antigravity\brain\9b4a78b3-a672-471e-bf8b-141ab77f8521\generic_car_placeholder_1765447061369.png"
set "DEST=src\VoitureSaada.Web\wwwroot\images"

mkdir "%DEST%" 2>nul

copy /Y "%SRC%" "%DEST%\dacia_logan.jpg"
copy /Y "%SRC%" "%DEST%\dacia_sandero.jpg"
copy /Y "%SRC%" "%DEST%\nissan_micra.jpg"
copy /Y "%SRC%" "%DEST%\renault_clio.jpg"
copy /Y "%SRC%" "%DEST%\nissan_qashqai.jpg"
copy /Y "%SRC%" "%DEST%\dacia_duster.jpg"
copy /Y "%SRC%" "%DEST%\peugeot_208.jpg"
copy /Y "%SRC%" "%DEST%\citroen_c3.jpg"

echo Images updated.

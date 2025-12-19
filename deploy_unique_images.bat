@echo off
set "DEST=src\VoitureSaada.Web\wwwroot\images"
mkdir "%DEST%" 2>nul

echo Copying dacia_logan...
copy /Y "C:\Users\Riyad\.gemini\antigravity\brain\9b4a78b3-a672-471e-bf8b-141ab77f8521\dacia_logan_gen_1765447239476.png" "%DEST%\dacia_logan.jpg"

echo Copying dacia_sandero...
copy /Y "C:\Users\Riyad\.gemini\antigravity\brain\9b4a78b3-a672-471e-bf8b-141ab77f8521\dacia_sandero_gen_1765447254442.png" "%DEST%\dacia_sandero.jpg"

echo Copying nissan_micra...
copy /Y "C:\Users\Riyad\.gemini\antigravity\brain\9b4a78b3-a672-471e-bf8b-141ab77f8521\nissan_micra_gen_1765447268747.png" "%DEST%\nissan_micra.jpg"

echo Copying renault_clio...
copy /Y "C:\Users\Riyad\.gemini\antigravity\brain\9b4a78b3-a672-471e-bf8b-141ab77f8521\renault_clio_gen_1765447282279.png" "%DEST%\renault_clio.jpg"

echo Copying nissan_qashqai...
copy /Y "C:\Users\Riyad\.gemini\antigravity\brain\9b4a78b3-a672-471e-bf8b-141ab77f8521\nissan_qashqai_gen_1765447308989.png" "%DEST%\nissan_qashqai.jpg"

echo Copying dacia_duster...
copy /Y "C:\Users\Riyad\.gemini\antigravity\brain\9b4a78b3-a672-471e-bf8b-141ab77f8521\dacia_duster_gen_1765447328537.png" "%DEST%\dacia_duster.jpg"

echo Copying peugeot_208...
copy /Y "C:\Users\Riyad\.gemini\antigravity\brain\9b4a78b3-a672-471e-bf8b-141ab77f8521\peugeot_208_gen_1765447345602.png" "%DEST%\peugeot_208.jpg"

echo Copying citroen_c3...
copy /Y "C:\Users\Riyad\.gemini\antigravity\brain\9b4a78b3-a672-471e-bf8b-141ab77f8521\citroen_c3_gen_1765447366810.png" "%DEST%\citroen_c3.jpg"

echo Images updated successfully.

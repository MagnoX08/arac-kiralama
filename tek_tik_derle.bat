@echo off
setlocal enabledelayedexpansion
title AKIRA FLEET Release Derleyici

set "VSWHERE=%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe"
set "MSBUILD="

if exist "%VSWHERE%" (
    for /f "usebackq tokens=*" %%i in (`"%VSWHERE%" -latest -requires Microsoft.Component.MSBuild -find MSBuild\**\Bin\MSBuild.exe`) do (
        set "MSBUILD=%%i"
    )
)

if not defined MSBUILD (
    echo [HATA] MSBuild bulunamadi. Visual Studio Installer ile .NET desktop development is yukunu kontrol edin.
    pause
    exit /b 1
)

echo [BILGI] MSBuild: "%MSBUILD%"
"%MSBUILD%" "arackira_calisan\arackira_calisan.csproj" /t:Rebuild /p:Configuration=Release /v:minimal
if errorlevel 1 (
    echo [HATA] Derleme basarisiz.
    pause
    exit /b 1
)

if not exist "release_paket" mkdir "release_paket"
copy /Y "arackira_calisan\bin\Release\*.exe" "release_paket\" >nul
copy /Y "arackira_calisan\bin\Release\*.config" "release_paket\" >nul
copy /Y "arackira_calisan\bin\Release\*.dll" "release_paket\" >nul
copy /Y "veritabani_sqlserver.sql" "release_paket\" >nul
copy /Y "lan_izin_ac.bat" "release_paket\" >nul
copy /Y "lan_izin_kapat.bat" "release_paket\" >nul
copy /Y "KURULUM.md" "release_paket\" >nul
copy /Y "README.md" "release_paket\" >nul

powershell -NoProfile -Command "Compress-Archive -Path 'release_paket\*' -DestinationPath 'AKIRA_FLEET_Release_v1.0.2_Yeni.zip' -Force"
echo [TAMAM] AKIRA_FLEET_Release_v1.0.2_Yeni.zip olusturuldu.
pause

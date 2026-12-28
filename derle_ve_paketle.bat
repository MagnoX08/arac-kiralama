@echo off
title AKIRA // FLEET - Release Derleme & Paketleme
echo [1/2] MSBuild araniyor...
set "MSBUILD="
for %%P in (
    "%ProgramFiles%\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe"
    "%ProgramFiles%\Microsoft Visual Studio\2022\Professional\MSBuild\Current\Bin\MSBuild.exe"
    "%ProgramFiles%\Microsoft Visual Studio\2022\Enterprise\MSBuild\Current\Bin\MSBuild.exe"
    "%ProgramFiles(x86)%\Microsoft Visual Studio\2019\Community\MSBuild\Current\Bin\MSBuild.exe"
    "%ProgramFiles(x86)%\Microsoft Visual Studio\2019\BuildTools\MSBuild\Current\Bin\MSBuild.exe"
) do (
    if exist %%P set "MSBUILD=%%~P"
)
if "%MSBUILD%"=="" (
    where msbuild >nul 2>&1 && set "MSBUILD=msbuild"
)
if "%MSBUILD%"=="" (
    echo [HATA] MSBuild bulunamadi. Visual Studio'da arackira_calisan.sln dosyasini acip Release olarak derleyin.
    pause
    exit /b 1
)

echo [2/2] Release derleniyor: "%MSBUILD%"
"%MSBUILD%" "%~dp0arackira_calisan\arackira_calisan.sln" /p:Configuration=Release /t:Rebuild /v:minimal
if %errorlevel% neq 0 (
    echo [HATA] Derleme basarisiz oldu.
    pause
    exit /b 1
)

mkdir "%~dp0release_paket" >nul 2>&1
copy /Y "%~dp0arackira_calisan\bin\Release\*.exe" "%~dp0release_paket\" >nul
copy /Y "%~dp0arackira_calisan\bin\Release\*.dll" "%~dp0release_paket\" >nul
copy /Y "%~dp0arackira_calisan\bin\Release\*.config" "%~dp0release_paket\" >nul
copy /Y "%~dp0lan_izin_ac.bat" "%~dp0release_paket\" >nul
copy /Y "%~dp0lan_izin_kapat.bat" "%~dp0release_paket\" >nul
copy /Y "%~dp0KURULUM.md" "%~dp0release_paket\" >nul
copy /Y "%~dp0veritabani_sqlserver.sql" "%~dp0release_paket\" >nul
echo.
echo [BASARILI] Yeni EXE ve DLL dosyalari release_paket klasorune kopyalandi.
echo Okuldaki PC'ye bu release_paket klasorunu kopyalayip kullanabilirsiniz.
pause

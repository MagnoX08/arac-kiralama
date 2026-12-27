@echo off
title AKIRA // FLEET - LAN Erisim Izni Ac
net session >nul 2>&1
if %errorlevel% neq 0 (
    echo [HATA] Bu betik Yonetici olarak calistirilmalidir.
    echo Sag tiklayip "Yonetici olarak calistir" secin.
    pause
    exit /b 1
)

echo [1/3] Cakisan URLACL kayitlari temizleniyor...
netsh http delete urlacl url=http://+:5080/ >nul 2>&1
netsh http delete urlacl url=http://*:5080/ >nul 2>&1
netsh http delete urlacl url=http://localhost:5080/ >nul 2>&1

echo [2/3] http://+:5080/ URLACL izni ekleniyor...
netsh http add urlacl url=http://+:5080/ user=Everyone

echo [3/3] Windows Guvenlik Duvari TCP 5080 portu aciliyor...
netsh advfirewall firewall delete rule name="AkiraFleetLAN" >nul 2>&1
netsh advfirewall firewall add rule name="AkiraFleetLAN" dir=in action=allow protocol=TCP localport=5080

echo.
echo [DOGRULAMA] Kayitli URLACL:
netsh http show urlacl url=http://+:5080/
echo.
echo [BASARILI] LAN erisim izinleri (Port 5080) tanimlandi. Uygulamayi yeniden baslatin.
pause

@echo off
title AKIRA // FLEET - LAN Erisim Izni Kapat
net session >nul 2>&1
if %errorlevel% neq 0 (
    echo [HATA] Bu betik Yonetici olarak calistirilmalidir.
    echo Sag tiklayip "Yonetici olarak calistir" secin.
    pause
    exit /b 1
)

echo [1/2] HttpListener URLACL izni kaldiriliyor...
netsh http delete urlacl url=http://+:5080/

echo [2/2] Windows Guvenlik Duvari AkiraFleetLAN kurali kaldiriliyor...
netsh advfirewall firewall delete rule name="AkiraFleetLAN"

echo.
echo [BASARILI] LAN erisim izinleri temizlendi.
pause

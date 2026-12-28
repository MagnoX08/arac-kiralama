# AKIRA // FLEET — Kurulum ve İşletim Kılavuzu

Bu kılavuz; **arackira_calisan** (.NET Framework 4.8 WinForms) uygulamasının, **PostgreSQL (`arackira_v2`)** veritabanının ve **yerel ağ (LAN) mobil plaka okuma** servisinin %100 ücretsiz bileşenlerle kurulumunu açıklar.

---

## 1. Ön Gereksinimler
- Windows 10 / 11
- .NET Framework 4.8 Developer Pack / Runtime
- Visual Studio 2022+ veya MSBuild 17+ (NuGet paketleri: `Npgsql 4.1.11` korunur)
- PostgreSQL 14+ (yerel kurulum)

---

## 2. Veritabanı Kurulumu (`arackira_v2`)

1. PostgreSQL üzerinde `arackira_v2` veritabanını oluşturun:
   ```powershell
   psql -U postgres -c "CREATE DATABASE arackira_v2 WITH ENCODING 'UTF8';"
   ```
2. Şema ve seed verisini (`6 müşteri`, `12 araç`: Otomobil/Minibüs/Kamyonet) SQL Server'a yükleyin:
   ```powershell
   sqlcmd -S "(localdb)\MSSQLLocalDB" -E -i veritabani_sqlserver.sql
   ```

---

## 3. Yapılandırma (`arackira_calisan/App.config`)

Uygulama tüm bağlantı ve güvenlik ayarlarını `App.config` üzerinden okur; kaynak kodda düz metin parola tutulmaz.

### 3.1. Bağlantı Dizesi
`App.config` içindeki `<connectionStrings>` bölümünde `AracKiraDb` değerini kendi PostgreSQL kullanıcı adı/parolanıza göre güncelleyin:
```xml
<add name="AracKiraDb"
     connectionString="Host=127.0.0.1;Port=5432;Database=arackira_v2;Username=postgres;Password=SIFRENIZ"
     providerName="Npgsql" />
```

### 3.2. LAN Servisi, Yakınlık Eşiği ve Demo Parolalar
`<appSettings>` anahtarları:
- `LanPort`: Gömülü `HttpListener` portu (varsayılan `5080`).
- `MerkezEnlem`, `MerkezBoylam`, `MaksMesafeMetre`: İkincil Haversine konum eşiği (varsayılan `500` metre).
- `KonumKontrolZorunlu`: `false` ise birincil LAN/subnet kontrolü yeterlidir (koordinat gönderilirse yine mesafe kontrolü yapılır); `true` ise tarayıcı konum izni zorunludur.
- `OturumSuresiDakika`: Ortak oturum token ve 6 haneli eşleşme kodu geçerlilik süresi (varsayılan `30`).
- `YoneticiSifreHash` / `MusteriSifreHash`: Tuzlu SHA-256 hash değerleri (`Base64Salt:Base64Hash`).
  - Varsayılan demo parolaları:
    - **Yönetici**: `Admin123!`
    - **Seed Müşteriler (`EH100201` .. `EH100206`)**: İlk giriş parolası `Musteri123!` (Müşteri girişi yalnızca `Ehliyet No + Kişisel Parola` ile yapılır; müşteri panelinden değiştirilebilir).
  - Kendi parolanız için `GuvenlikYardimcisi.HashOlustur("YeniParola")` çıktısını `App.config` içine yazabilirsiniz.

---

## 4. Windows Güvenlik Duvarı ve LAN / Mobil Erişim

Telefon ve PC **aynı Wi-Fi / yerel ağ (LAN)** üzerinde olmalıdır.

1. **Windows Güvenlik Duvarı Port İzni** (Yönetici PowerShell):
   ```powershell
   netsh advfirewall firewall add rule name="AkiraFleetLAN" dir=in action=allow protocol=TCP localport=5080
   ```
2. **HttpListener URL Rezervasyonu** (uygulama Yönetici olarak çalıştırılmıyorsa):
   ```powershell
   netsh http add urlacl url=http://+:5080/ user=Everyone
   ```
3. **Mobil Tarayıcıdan Bağlanma**:
   - PC uygulamasında giriş yaptıktan sonra sol menüden **"LAN / Mobil Erişim"** ekranını açın.
   - Ekranda gösterilen `http://<PC-YEREL-IP>:5080/` adresini telefon tarayıcısına yazın.
   - Giriş için **Rol + Parola** kullanabilir veya PC ekranındaki **6 haneli Ortak Oturum Kodu** ile tek adımda eşleşebilirsiniz.
4. **Telefon Kamerasıyla Plaka Okuma (Ücretsiz / Tarayıcı İçi)**:
   - Yönetici ekranında **"Canlı Kamera Aç"** (HTTPS/tarayıcı desteğine bağlı) veya her telefonda HTTP üzerinden sorunsuz çalışan **"Fotoğraf Çek / Seç"** (`capture="environment"`) düğmesini kullanın.
   - Tarayıcı içi `Tesseract.js` plakayı okur (çevrimdışıysa yerel manuel düzeltme kutusu kullanılır).
   - `0/O`, `1/I`, `8/B` karışıklık uyarılarını kontrol edip onayladıktan sonra **Müsait Yap**, **Kiraya Ver**, **Teslim Al** veya **Bakıma Al** seçeneklerinden birini uygulayın.

---

## 5. Derleme ve Birim Testleri

```powershell
msbuild arackira_calisan\arackira_calisan.sln /t:Build /p:Configuration=Debug
.\arackira_calisan\bin\Debug\arackira_calisan.exe --test
```

---

## 6. Veritabanı Yedekleme ve Geri Yükleme (SQL Server LocalDB `.bak`)

- **`.bak` Yedeği Alma**:
  ```powershell
  sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "BACKUP DATABASE [arackira_v2] TO DISK = N'C:\Yedek\arackira_v2.bak' WITH INIT, COMPRESSION;"
  ```
  *(Not: `C:\Yedek` klasörünü önceden oluşturun.)*
- **`.bak` Yedeğinden Geri Yükleme**:
  ```powershell
  sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "ALTER DATABASE [arackira_v2] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; RESTORE DATABASE [arackira_v2] FROM DISK = N'C:\Yedek\arackira_v2.bak' WITH REPLACE; ALTER DATABASE [arackira_v2] SET MULTI_USER;"
  ```

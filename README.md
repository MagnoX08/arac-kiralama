# AKIRA // FLEET — Araç Kiralama Yönetim Sistemi (`arackira_calisan`)

C# Windows Forms (.NET Framework 4.8) ve SQL Server (`arackira_v2`, `Npgsql 4.1.11`) tabanlı, **koyu Slate + Amber** temalı nesne yönelimli araç kiralama yönetim sistemi. Ek olarak aynı yerel ağdaki (LAN) telefon tarayıcılarıyla ortak oturum paylaşan, konum/subnet yakınlık kontrollü ve tarayıcı içi ücretsiz kamera OCR plaka okuma modülü içerir.

Kurulum adımları için [KURULUM.md](KURULUM.md) dosyasına bakınız.

---

## 1. Mimari Özet
- **Models**: `Arac` (soyut), `Otomobil`, `Minibus`, `Kamyonet`, `Musteri`, `Sure`, `Para`, `Kiralama`, `KiralamaKayitOturumu` (`IDisposable` + `~`), `OturumBilgisi`, `PlakaNormalizer`.
- **Data**: `VeriTabani` (parametreli sorgular + loglama), `AracDeposu`, `MusteriDeposu`, `KiralamaDeposu`, `RaporDeposu` (kritik işlemlerde `BeginTransaction` / `Commit` / `Rollback`).
- **Services**: `AyarlarServisi` (`App.config`), `GuvenlikYardimcisi` (tuzlu SHA-256), `YakinlikKontrolu` (LAN/subnet + Haversine), `OturumYoneticisi` (ortak token + 6 haneli kod + rol yetki kontrolü), `PlakaAksiyonServisi`, `YerelWebSunucusu` (gömülü `HttpListener`), `MobilWebSayfasi` (Tesseract.js + yerel fallback).
- **Forms**: `GirisForm`, `AnaForm`, `AracYonetimForm`, `MusteriForm`, `KiralamaForm`, `TeslimAlmaForm`, `RaporlarForm`, `LanErisimForm`, `TemaYardimcisi`.

---

## 2. Sınıf Diyagramı (OOP Taslağı)

```mermaid
classDiagram
    class Arac {
        <<abstract>>
        +int AracId
        +string Plaka
        +int TurKodu
        +decimal GunlukFiyat
        +int DurumKodu
        +virtual decimal GunlukTemelUcret()
        +virtual decimal UcretHesapla(int gun)
        +abstract string TurAdi()
        +bool BakimZamaniGeldiMi(DateTime)
    }
    class Otomobil {
        +override decimal GunlukTemelUcret()
        +override decimal UcretHesapla(int gun)
        +override string TurAdi()
    }
    class Minibus {
        +override decimal GunlukTemelUcret()
        +override decimal UcretHesapla(int gun)
        +override string TurAdi()
    }
    class Kamyonet {
        +override decimal GunlukTemelUcret()
        +override decimal UcretHesapla(int gun)
        +override string TurAdi()
    }
    Arac <|-- Otomobil
    Arac <|-- Minibus
    Arac <|-- Kamyonet

    class Musteri {
        +int MusteriId
        +string AdSoyad
        +string EhliyetNo
        +Musteri(ad, ehliyetNo)
        +Musteri(ad, ehliyetNo, telefon, adres)
        +Musteri(ad, ehliyetNo, gecerlilik, telefon, adres)
        +bool EhliyetGecerliMi(DateTime)
    }
    class Kiralama {
        +Musteri Musteri
        +Arac Arac
        +Sure PlanlananSure
        +Para HesaplananTemelTutar
    }
    class KiralamaKayitOturumu {
        +Dispose()
        ~KiralamaKayitOturumu()
    }
    Kiralama --> Musteri
    Kiralama --> Arac
```

---

## 3. Veritabanı ER Diyagramı (`arackira_v2`)

```mermaid
erDiagram
    MUSTERILER ||--o{ KIRALAMALAR : "yapar"
    ARACLAR ||--o{ KIRALAMALAR : "kiralanir"
    KIRALAMALAR ||--o{ ODEMELER : "icerir"
    ARACLAR ||--o{ BAKIMLAR : "girer"

    MUSTERILER {
        serial musteri_id PK
        varchar ad_soyad
        varchar ehliyet_no UK
        date ehliyet_gecerlilik
        varchar telefon
        text adres
    }
    ARACLAR {
        serial arac_id PK
        varchar plaka UK
        int tur_kodu
        varchar marka_model
        int yil
        numeric kapasite_degeri
        numeric gunluk_fiyat
        int durum_kodu
        date son_bakim_tarihi
        int bakim_araligi_gun
    }
    KIRALAMALAR {
        serial kiralama_id PK
        int musteri_id FK
        int arac_id FK
        date alis_tarihi
        date planlanan_iade_tarihi
        date gercek_iade_tarihi
        text hasar_yakit_notu
        varchar durum
    }
    ODEMELER {
        serial odeme_id PK
        int kiralama_id FK
        numeric temel_tutar
        numeric ek_ceza_tutar
        numeric toplam_tutar
        varchar odeme_yontemi
        timestamp odeme_tarihi
    }
    BAKIMLAR {
        serial bakim_id PK
        int arac_id FK
        date bakim_tarihi
        text aciklama
        numeric maliyet
    }
    ISLEM_LOGLARI {
        serial log_id PK
        varchar kaynak_adi
        varchar islem_tipi
        text detay
        timestamp olusturma_zamani
    }
```

---

## 4. OOP Konu - Sınıf Eşleştirme Tablosu

| OOP Konusu | Uygulanan Sınıf / Yapı | Açıklama |
|---|---|---|
| Soyutlama & Kalıtım | `Arac` → `Otomobil`, `Minibus`, `Kamyonet` | Ortak filo özellikleri soyut `Arac` taban sınıfında toplanır. |
| Çok Biçimlilik (`virtual`/`override`) | `GunlukTemelUcret()`, `UcretHesapla(int)`, `TurAdi()` | Araç türüne göre segment, koltuk, tonaj ve 7+ gün %10 indirim hesabı değişir. |
| Kurucu Aşırı Yükleme | `Musteri` (2, 4 ve 5 parametreli), `Kiralama` (4 ve 5 parametreli) | Hızlı kayıt ve tam profil kayıt senaryolarını destekler. |
| Kapsülleme & Doğrulama | `Arac`, `Musteri`, `Kiralama` kurucuları | Geçersiz veri, geçmiş tarih, ehliyet süresi ve çakışma durumunda istisna fırlatır. |
| Operatör Aşırı Yükleme | `Sure` ve `Para` (`+`, `-`, `*`, `==`, `!=`, `<`, `>`) | Gün süreleri ve parasal tutarlar güvenli değer tipleriyle toplanır/karşılaştırılır. |
| Kaynak Yönetimi (`IDisposable`) | `KiralamaKayitOturumu`, `YerelWebSunucusu` | `Dispose()` ve yıkıcı (`~`) ile dosya/veritabanı logu ve soket temizliği sağlar. |
| Katmanlı Mimari & İşlem Bütünlüğü | `*Deposu` sınıfları + `BeginTransaction/Commit/Rollback` | Kiralama, teslim alma ve bakım geçişlerini atomik olarak yürütür. |

---

## 5. 20 Maddelik Test Senaryosu Tablosu

| # | Senaryo | Beklenen Sonuç |
|---|---|---|
| 1 | `Otomobil.UcretHesapla(7)` çağrısı | Segment katsayısı × fiyat × 7 gün üzerinden %10 indirim uygulanır. |
| 2 | `Minibus.GunlukTemelUcret()` (16 koltuk) | 10 koltuk üstü her koltuk için +35 TL fark eklenir. |
| 3 | `Kamyonet.GunlukTemelUcret()` (3500 kg) | 1.5 ton üstü her ton için +180 TL fark eklenir. |
| 4 | `Sure` operatörleri (`+`, `-`, `*`, `<`, `>`, `==`, `!=`) | Tüm aritmetik ve karşılaştırma işlemleri doğru sonuç döner. |
| 5 | `Para` operatörleri (`+`, `-`, `*`, `<`, `>`, `==`, `!=`) | 2 ondalık basamak yuvarlamalı doğru tutar hesaplanır. |
| 6 | `Musteri` kısa/tam kurucu ve geçersiz veri | Kısa ad veya geçersiz ehliyette `ArgumentException` fırlatılır. |
| 7 | Geçmiş tarihli `Kiralama` oluşturma | `ArgumentException` ile engellenir. |
| 8 | Ehliyet süresi kiralama bitişinden önce biten müşteri | `ArgumentException` ile kiralama reddedilir. |
| 9 | Kiradaki veya tarih çakışması olan araca `Kiralama` | `InvalidOperationException` ile engellenir. |
| 10 | `AracYonetimForm` arama, tür ve tarih filtresi | `DataGridView` seçilen kriterlere göre filtrelenir, bakım gecikenler turuncu boyanır. |
| 11 | `KiralamaDeposu.KiralamaOlustur` transaction | `kiralamalar`, `odemeler`, `araclar (durum=2)` ve `islem_loglari` atomik yazılır. |
| 12 | `TeslimAlmaForm` gecikmeli iade | Gecikme cezası (`Sure` × `Para`) + hasar/yakıt eki hesaplanır, araç `durum=1` olur. |
| 13 | `KiralamaKayitOturumu.Dispose()` | Hem `kiralama_log.txt` hem `islem_loglari` tablosuna kayıt düşer. |
| 14 | `GuvenlikYardimcisi` tuzlu SHA-256 doğrulama | Doğru parolada `true`, yanlış parolada `false` döner. |
| 15 | Rol bazlı erişim (`Musteri` vs `Yonetici`) | `Musteri` rolü UI'da, depoda ve `/api/plaka/aksiyon` uç noktasında engellenir (403). |
| 16 | Ortak oturum senkronizasyonu (6 haneli kod) | PC'de açılan oturumun 6 haneli koduyla telefon tarayıcısı aynı rolü devralır. |
| 17 | Yakınlık kontrolü: Harici IP / farklı subnet | `YakinlikKontrolu` "Ağ uyuşmazlığı" hatasıyla 403 döndürür. |
| 18 | Yakınlık kontrolü: Haversine mesafe eşiği aşımı | Merkezden `MaksMesafeMetre` (500m) dışındaki koordinat 403 ile reddedilir. |
| 19 | Plaka normalizasyonu & OCR belirsizlik uyarısı | `34-akr 01` → `34AKR01` normalize edilir, `0/O`, `1/I`, `8/B` uyarısı ve önerisi gösterilir. |
| 20 | Kiradaki araca mobil ekrandan "Müsait Yap" denemesi | Açık kiralama kapatılmadan boşa çıkarma engellenir; "Teslim Al" sonrası `islem_loglari` yazılır. |

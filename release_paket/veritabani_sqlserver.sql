-- ============================================================================
-- AKIRA // FLEET - Arac Kiralama Sistemi SQL Server (T-SQL) Semasi ve Seed Verisi
-- Hedef Veritabani: Microsoft SQL Server (arackira_v2) - Idempotent Kurulum
-- ============================================================================

IF DB_ID(N'arackira_v2') IS NULL
BEGIN
    CREATE DATABASE [arackira_v2];
END
GO

USE [arackira_v2];
GO

-- 1. Musteriler
IF OBJECT_ID(N'dbo.musteriler', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.musteriler (
        musteri_id                INT IDENTITY(1,1) PRIMARY KEY,
        ad_soyad                  NVARCHAR(120) NOT NULL,
        ehliyet_no                NVARCHAR(30)  NOT NULL UNIQUE,
        ehliyet_gecerlilik        DATE          NOT NULL,
        telefon                   NVARCHAR(25)  NOT NULL,
        adres                     NVARCHAR(MAX) NOT NULL CONSTRAINT DF_musteriler_adres DEFAULT N'Belirtilmedi',
        sifre_hash                NVARCHAR(200) NULL,
        sifre_tuzu                NVARCHAR(100) NULL,
        ehliyet_durum_notu        NVARCHAR(250) NULL,
        ilk_giris_sifre_degistir  BIT           NOT NULL CONSTRAINT DF_musteriler_ilk_sifre DEFAULT 0
    );
END
GO

-- Mevcut veritabanlari icin idempotent migration kolonlari
IF COL_LENGTH(N'dbo.musteriler', N'sifre_hash') IS NULL
    ALTER TABLE dbo.musteriler ADD sifre_hash NVARCHAR(200) NULL;
IF COL_LENGTH(N'dbo.musteriler', N'sifre_tuzu') IS NULL
    ALTER TABLE dbo.musteriler ADD sifre_tuzu NVARCHAR(100) NULL;
IF COL_LENGTH(N'dbo.musteriler', N'ehliyet_durum_notu') IS NULL
    ALTER TABLE dbo.musteriler ADD ehliyet_durum_notu NVARCHAR(250) NULL;
IF COL_LENGTH(N'dbo.musteriler', N'ilk_giris_sifre_degistir') IS NULL
    ALTER TABLE dbo.musteriler ADD ilk_giris_sifre_degistir BIT NOT NULL CONSTRAINT DF_musteriler_ilk_sifre_mig DEFAULT 0;
GO

-- 2. Araclar (tur_kodu: 1=Otomobil, 2=Minibus, 3=Kamyonet | durum_kodu: 1=Musait, 2=Kirada, 3=Bakimda)
IF OBJECT_ID(N'dbo.araclar', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.araclar (
        arac_id             INT IDENTITY(1,1) PRIMARY KEY,
        plaka               NVARCHAR(20)   NOT NULL UNIQUE,
        tur_kodu            INT            NOT NULL CHECK (tur_kodu IN (1, 2, 3)),
        marka_model         NVARCHAR(120)  NOT NULL,
        yil                 INT            NOT NULL CHECK (yil >= 1995),
        kapasite_degeri     DECIMAL(10,2)  NOT NULL,
        gunluk_fiyat        DECIMAL(10,2)  NOT NULL CHECK (gunluk_fiyat > 0),
        durum_kodu          INT            NOT NULL CONSTRAINT DF_araclar_durum DEFAULT 1 CHECK (durum_kodu IN (1, 2, 3)),
        son_bakim_tarihi    DATE           NOT NULL,
        bakim_araligi_gun   INT            NOT NULL CONSTRAINT DF_araclar_bakim_araligi DEFAULT 180 CHECK (bakim_araligi_gun > 0)
    );
END
GO

-- 3. Kiralamalar
IF OBJECT_ID(N'dbo.kiralamalar', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.kiralamalar (
        kiralama_id             INT IDENTITY(1,1) PRIMARY KEY,
        musteri_id              INT           NOT NULL REFERENCES dbo.musteriler(musteri_id) ON DELETE NO ACTION,
        arac_id                 INT           NOT NULL REFERENCES dbo.araclar(arac_id) ON DELETE NO ACTION,
        alis_tarihi             DATE          NOT NULL,
        planlanan_iade_tarihi   DATE          NOT NULL,
        gercek_iade_tarihi      DATE          NULL,
        hasar_yakit_notu        NVARCHAR(MAX) NULL,
        durum                   NVARCHAR(20)  NOT NULL CONSTRAINT DF_kiralamalar_durum DEFAULT N'Aktif' CHECK (durum IN (N'Aktif', N'Tamamlandi', N'Iptal'))
    );
END
GO

-- 4. Odemeler
IF OBJECT_ID(N'dbo.odemeler', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.odemeler (
        odeme_id        INT IDENTITY(1,1) PRIMARY KEY,
        kiralama_id     INT           NOT NULL REFERENCES dbo.kiralamalar(kiralama_id) ON DELETE CASCADE,
        temel_tutar     DECIMAL(12,2) NOT NULL CONSTRAINT DF_odemeler_temel DEFAULT 0,
        ek_ceza_tutar   DECIMAL(12,2) NOT NULL CONSTRAINT DF_odemeler_ek DEFAULT 0,
        toplam_tutar    DECIMAL(12,2) NOT NULL CONSTRAINT DF_odemeler_toplam DEFAULT 0,
        odeme_yontemi   NVARCHAR(40)  NOT NULL,
        odeme_tarihi    DATETIME2     NOT NULL CONSTRAINT DF_odemeler_tarih DEFAULT SYSDATETIME()
    );
END
GO

-- 5. Bakimlar
IF OBJECT_ID(N'dbo.bakimlar', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.bakimlar (
        bakim_id        INT IDENTITY(1,1) PRIMARY KEY,
        arac_id         INT           NOT NULL REFERENCES dbo.araclar(arac_id) ON DELETE CASCADE,
        bakim_tarihi    DATE          NOT NULL CONSTRAINT DF_bakimlar_tarih DEFAULT CAST(GETDATE() AS date),
        aciklama        NVARCHAR(MAX) NOT NULL,
        maliyet         DECIMAL(12,2) NOT NULL CONSTRAINT DF_bakimlar_maliyet DEFAULT 0
    );
END
GO

-- 6. Islem Loglari
IF OBJECT_ID(N'dbo.islem_loglari', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.islem_loglari (
        log_id              INT IDENTITY(1,1) PRIMARY KEY,
        kaynak_adi          NVARCHAR(80)  NOT NULL,
        islem_tipi          NVARCHAR(50)  NOT NULL,
        detay               NVARCHAR(MAX) NOT NULL,
        tarih               DATETIME2     NOT NULL CONSTRAINT DF_islem_loglari_tarih DEFAULT SYSDATETIME()
    );
END
GO

-- Indeksler (Idempotent)
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'idx_araclar_plaka' AND object_id = OBJECT_ID(N'dbo.araclar'))
    CREATE INDEX idx_araclar_plaka ON dbo.araclar(plaka);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'idx_araclar_durum' AND object_id = OBJECT_ID(N'dbo.araclar'))
    CREATE INDEX idx_araclar_durum ON dbo.araclar(durum_kodu);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'idx_kiralamalar_arac_durum' AND object_id = OBJECT_ID(N'dbo.kiralamalar'))
    CREATE INDEX idx_kiralamalar_arac_durum ON dbo.kiralamalar(arac_id, durum);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'idx_islem_loglari_zaman' AND object_id = OBJECT_ID(N'dbo.islem_loglari'))
    CREATE INDEX idx_islem_loglari_zaman ON dbo.islem_loglari(tarih DESC);
GO

-- ============================================================================
-- SEED VERISI (Idempotent): 6 Musteri + 12 Arac (3 Turden) + Ornek Kayitlar
-- ============================================================================

IF NOT EXISTS (SELECT 1 FROM dbo.musteriler)
BEGIN
    INSERT INTO dbo.musteriler (ad_soyad, ehliyet_no, ehliyet_gecerlilik, telefon, adres, ehliyet_durum_notu) VALUES
    (N'Ahmet Yilmaz',  N'EH100201', '2028-06-15', N'05321112233', N'Kadikoy, Istanbul', N'Yerel kayit dogrulamasi'),
    (N'Zeynep Kaya',   N'EH100202', '2029-03-20', N'05332223344', N'Cankaya, Ankara',   N'Yerel kayit dogrulamasi'),
    (N'Mehmet Demir',  N'EH100203', '2027-11-10', N'05353334455', N'Bornova, Izmir',    N'Yerel kayit dogrulamasi'),
    (N'Elif Celik',    N'EH100204', '2030-01-05', N'05364445566', N'Nilufer, Bursa',    N'Yerel kayit dogrulamasi'),
    (N'Caner Sahin',   N'EH100205', '2027-08-22', N'05375556677', N'Muratpasa, Antalya',N'Yerel kayit dogrulamasi'),
    (N'Selin Arslan',  N'EH100206', '2029-09-30', N'05386667788', N'Besiktas, Istanbul',N'Yerel kayit dogrulamasi');
END
GO

-- Seed musteriler icin baslangic tuzlu SHA-256 hash atamasi (acik metin parola KURULUM.md icindedir)
UPDATE dbo.musteriler
SET sifre_tuzu = N'WF2klQd240HFm13cyX8x1w==',
    sifre_hash = N'WF2klQd240HFm13cyX8x1w==:WBB2g2mXqxZnWGy6S6G4LZjpupdkc7wgwjzcHqDo2SE=',
    ehliyet_durum_notu = COALESCE(ehliyet_durum_notu, N'Yerel kayit dogrulamasi'),
    ilk_giris_sifre_degistir = 1
WHERE sifre_hash IS NULL;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.araclar)
BEGIN
    INSERT INTO dbo.araclar (plaka, tur_kodu, marka_model, yil, kapasite_degeri, gunluk_fiyat, durum_kodu, son_bakim_tarihi, bakim_araligi_gun) VALUES
    -- Otomobiller
    (N'34AKR101', 1, N'Toyota Corolla 1.5',        2023, 1.10, 1400.00, 1, DATEADD(day, -45,  CAST(GETDATE() AS date)), 180),
    (N'34AKR102', 1, N'Renault Megane Sedan',      2022, 1.05, 1300.00, 1, DATEADD(day, -195, CAST(GETDATE() AS date)), 180),
    (N'06AKR103', 1, N'Volkswagen Passat 1.5 TSI', 2024, 1.35, 1850.00, 2, DATEADD(day, -30,  CAST(GETDATE() AS date)), 180),
    (N'35AKR104', 1, N'Fiat Egea Cross',           2023, 1.00, 1200.00, 1, DATEADD(day, -60,  CAST(GETDATE() AS date)), 180),
    (N'16AKR105', 1, N'BMW 320i M Sport',          2024, 1.80, 2600.00, 1, DATEADD(day, -20,  CAST(GETDATE() AS date)), 180),
    -- Minibusler
    (N'34MNB201', 2, N'Mercedes Sprinter 16+1',    2022, 17,   3200.00, 1, DATEADD(day, -40,  CAST(GETDATE() AS date)), 150),
    (N'34MNB202', 2, N'Ford Transit Minibus',      2023, 15,   2800.00, 2, DATEADD(day, -25,  CAST(GETDATE() AS date)), 150),
    (N'06MNB203', 2, N'Volkswagen Crafter 19+1',   2021, 20,   3500.00, 3, DATEADD(day, -160, CAST(GETDATE() AS date)), 150),
    (N'35MNB204', 2, N'Fiat Ducato VIP 12+1',      2023, 13,   2600.00, 1, DATEADD(day, -70,  CAST(GETDATE() AS date)), 150),
    -- Kamyonetler
    (N'34KMY301', 3, N'Iveco Daily 35C16',         2022, 3500.00, 2400.00, 1, DATEADD(day, -50,  CAST(GETDATE() AS date)), 120),
    (N'06KMY302', 3, N'Ford Transit Kamyonet',     2023, 2200.00, 2100.00, 1, DATEADD(day, -135, CAST(GETDATE() AS date)), 120),
    (N'35KMY303', 3, N'Mitsubishi Canter',         2021, 4500.00, 2750.00, 1, DATEADD(day, -15,  CAST(GETDATE() AS date)), 120);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.kiralamalar)
BEGIN
    DECLARE @m1 INT = (SELECT TOP 1 musteri_id FROM dbo.musteriler WHERE ehliyet_no = N'EH100201');
    DECLARE @m2 INT = (SELECT TOP 1 musteri_id FROM dbo.musteriler WHERE ehliyet_no = N'EH100202');
    DECLARE @m3 INT = (SELECT TOP 1 musteri_id FROM dbo.musteriler WHERE ehliyet_no = N'EH100203');

    DECLARE @a1 INT = (SELECT TOP 1 arac_id FROM dbo.araclar WHERE plaka = N'06AKR103');
    DECLARE @a2 INT = (SELECT TOP 1 arac_id FROM dbo.araclar WHERE plaka = N'34MNB202');
    DECLARE @a3 INT = (SELECT TOP 1 arac_id FROM dbo.araclar WHERE plaka = N'34AKR101');
    DECLARE @b1 INT = (SELECT TOP 1 arac_id FROM dbo.araclar WHERE plaka = N'06MNB203');

    DECLARE @today DATE = CAST(GETDATE() AS date);

    INSERT INTO dbo.kiralamalar (musteri_id, arac_id, alis_tarihi, planlanan_iade_tarihi, gercek_iade_tarihi, hasar_yakit_notu, durum) VALUES
    (@m1, @a1, DATEADD(day, -2, @today),  DATEADD(day, 3, @today),   NULL, NULL, N'Aktif'),
    (@m2, @a2, DATEADD(day, -1, @today),  DATEADD(day, 4, @today),   NULL, NULL, N'Aktif'),
    (@m3, @a3, DATEADD(day, -15, @today), DATEADD(day, -10, @today), DATEADD(day, -10, @today), N'Sorunsuz teslim', N'Tamamlandi');

    DECLARE @k1 INT = (SELECT TOP 1 kiralama_id FROM dbo.kiralamalar WHERE arac_id = @a1 ORDER BY kiralama_id);
    DECLARE @k2 INT = (SELECT TOP 1 kiralama_id FROM dbo.kiralamalar WHERE arac_id = @a2 ORDER BY kiralama_id);
    DECLARE @k3 INT = (SELECT TOP 1 kiralama_id FROM dbo.kiralamalar WHERE arac_id = @a3 ORDER BY kiralama_id);

    INSERT INTO dbo.odemeler (kiralama_id, temel_tutar, ek_ceza_tutar, toplam_tutar, odeme_yontemi) VALUES
    (@k1, 12487.50, 0.00, 12487.50, N'Kredi Karti'),
    (@k2, 14875.00, 0.00, 14875.00, N'Havale/EFT'),
    (@k3,  7700.00, 0.00,  7700.00, N'Nakit');

    IF NOT EXISTS (SELECT 1 FROM dbo.bakimlar) AND @b1 IS NOT NULL
    BEGIN
        INSERT INTO dbo.bakimlar (arac_id, bakim_tarihi, aciklama, maliyet) VALUES
        (@b1, DATEADD(day, -2, @today), N'Periyodik agir bakim ve fren disk degisimi', 6400.00);
    END
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.islem_loglari WHERE kaynak_adi = N'VeritabaniSeed')
BEGIN
    INSERT INTO dbo.islem_loglari (kaynak_adi, islem_tipi, detay) VALUES
    (N'VeritabaniSeed', N'KURULUM', N'arackira_v2 SQL Server seed verisi yuklendi: 6 musteri, 12 arac, 3 kiralama.');
END
GO

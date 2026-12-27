-- ============================================================================
-- AKIRA // FLEET - Arac Kiralama Sistemi Veritabani Semasi ve Seed Verisi
-- Hedef Veritabani: PostgreSQL (arackira_v2)
-- ============================================================================

-- Veritabani olusturma (gerekirse psql uzerinden ayri calistirin):
-- CREATE DATABASE arackira_v2 WITH ENCODING 'UTF8';
-- \c arackira_v2;

DROP TABLE IF EXISTS islem_loglari CASCADE;
DROP TABLE IF EXISTS bakimlar CASCADE;
DROP TABLE IF EXISTS odemeler CASCADE;
DROP TABLE IF EXISTS kiralamalar CASCADE;
DROP TABLE IF EXISTS araclar CASCADE;
DROP TABLE IF EXISTS musteriler CASCADE;

-- 1. Musteriler
CREATE TABLE musteriler (
    musteri_id          SERIAL PRIMARY KEY,
    ad_soyad            VARCHAR(120) NOT NULL,
    ehliyet_no          VARCHAR(30)  NOT NULL UNIQUE,
    ehliyet_gecerlilik  DATE         NOT NULL,
    telefon             VARCHAR(25)  NOT NULL,
    adres               TEXT         NOT NULL DEFAULT 'Belirtilmedi'
);

-- 2. Araclar (tur_kodu: 1=Otomobil, 2=Minibus, 3=Kamyonet | durum_kodu: 1=Musait, 2=Kirada, 3=Bakimda)
CREATE TABLE araclar (
    arac_id             SERIAL PRIMARY KEY,
    plaka               VARCHAR(20)    NOT NULL UNIQUE,
    tur_kodu            INT            NOT NULL CHECK (tur_kodu IN (1, 2, 3)),
    marka_model         VARCHAR(120)   NOT NULL,
    yil                 INT            NOT NULL CHECK (yil >= 1995),
    kapasite_degeri     NUMERIC(10,2)  NOT NULL,
    gunluk_fiyat        NUMERIC(10,2)  NOT NULL CHECK (gunluk_fiyat > 0),
    durum_kodu          INT            NOT NULL DEFAULT 1 CHECK (durum_kodu IN (1, 2, 3)),
    son_bakim_tarihi    DATE           NOT NULL,
    bakim_araligi_gun   INT            NOT NULL DEFAULT 180 CHECK (bakim_araligi_gun > 0)
);

-- 3. Kiralamalar
CREATE TABLE kiralamalar (
    kiralama_id             SERIAL PRIMARY KEY,
    musteri_id              INT         NOT NULL REFERENCES musteriler(musteri_id) ON DELETE RESTRICT,
    arac_id                 INT         NOT NULL REFERENCES araclar(arac_id) ON DELETE RESTRICT,
    alis_tarihi             DATE        NOT NULL,
    planlanan_iade_tarihi   DATE        NOT NULL,
    gercek_iade_tarihi      DATE        NULL,
    hasar_yakit_notu        TEXT        NULL,
    durum                   VARCHAR(20) NOT NULL DEFAULT 'Aktif' CHECK (durum IN ('Aktif', 'Tamamlandi', 'Iptal'))
);

-- 4. Odemeler
CREATE TABLE odemeler (
    odeme_id        SERIAL PRIMARY KEY,
    kiralama_id     INT           NOT NULL REFERENCES kiralamalar(kiralama_id) ON DELETE CASCADE,
    temel_tutar     NUMERIC(12,2) NOT NULL DEFAULT 0,
    ek_ceza_tutar   NUMERIC(12,2) NOT NULL DEFAULT 0,
    toplam_tutar    NUMERIC(12,2) NOT NULL DEFAULT 0,
    odeme_yontemi   VARCHAR(40)   NOT NULL,
    odeme_tarihi    TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- 5. Bakimlar
CREATE TABLE bakimlar (
    bakim_id        SERIAL PRIMARY KEY,
    arac_id         INT           NOT NULL REFERENCES araclar(arac_id) ON DELETE CASCADE,
    bakim_tarihi    DATE          NOT NULL DEFAULT CURRENT_DATE,
    aciklama        TEXT          NOT NULL,
    maliyet         NUMERIC(12,2) NOT NULL DEFAULT 0
);

-- 6. Islem Loglari
CREATE TABLE islem_loglari (
    log_id              SERIAL PRIMARY KEY,
    kaynak_adi          VARCHAR(80)  NOT NULL,
    islem_tipi          VARCHAR(50)  NOT NULL,
    detay               TEXT         NOT NULL,
    tarih               TIMESTAMP    NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- Indeksler
CREATE INDEX idx_araclar_plaka ON araclar(plaka);
CREATE INDEX idx_araclar_durum ON araclar(durum_kodu);
CREATE INDEX idx_kiralamalar_arac_durum ON kiralamalar(arac_id, durum);
CREATE INDEX idx_islem_loglari_zaman ON islem_loglari(tarih DESC);

-- ============================================================================
-- SEED VERISI: 6 Musteri + 12 Arac (3 Turden) + Ornek Kiralama / Bakim / Log
-- ============================================================================

INSERT INTO musteriler (ad_soyad, ehliyet_no, ehliyet_gecerlilik, telefon, adres) VALUES
('Ahmet Yilmaz',     'EH100201', '2028-06-15', '05321112233', 'Kadikoy, Istanbul'),
('Zeynep Kaya',      'EH100202', '2029-03-20', '05332223344', 'Cankaya, Ankara'),
('Mehmet Demir',     'EH100203', '2027-11-10', '05353334455', 'Bornova, Izmir'),
('Elif Celik',       'EH100204', '2030-01-05', '05364445566', 'Nilufer, Bursa'),
('Caner Sahin',      'EH100205', '2027-08-22', '05375556677', 'Muratpasa, Antalya'),
('Selin Arslan',     'EH100206', '2029-09-30', '05386667788', 'Besiktas, Istanbul');

-- 12 Arac: 5 Otomobil (tur=1), 4 Minibus (tur=2), 3 Kamyonet (tur=3)
INSERT INTO araclar (plaka, tur_kodu, marka_model, yil, kapasite_degeri, gunluk_fiyat, durum_kodu, son_bakim_tarihi, bakim_araligi_gun) VALUES
-- Otomobiller (kapasite_degeri = segment katsayisi 0.8 - 2.5)
('34AKR101', 1, 'Toyota Corolla 1.5',        2023, 1.10, 1400.00, 1, CURRENT_DATE - INTERVAL '45 days',  180),
('34AKR102', 1, 'Renault Megane Sedan',      2022, 1.05, 1300.00, 1, CURRENT_DATE - INTERVAL '195 days', 180), -- Bakim zamani gelmis
('06AKR103', 1, 'Volkswagen Passat 1.5 TSI', 2024, 1.35, 1850.00, 2, CURRENT_DATE - INTERVAL '30 days',  180), -- Kirada
('35AKR104', 1, 'Fiat Egea Cross',           2023, 1.00, 1200.00, 1, CURRENT_DATE - INTERVAL '60 days',  180),
('16AKR105', 1, 'BMW 320i M Sport',          2024, 1.80, 2600.00, 1, CURRENT_DATE - INTERVAL '20 days',  180),

-- Minibusler (kapasite_degeri = yolcu kapasitesi 5 - 25)
('34MNB201', 2, 'Mercedes Sprinter 16+1',    2022, 17,   3200.00, 1, CURRENT_DATE - INTERVAL '40 days',  150),
('34MNB202', 2, 'Ford Transit Minibus',      2023, 15,   2800.00, 2, CURRENT_DATE - INTERVAL '25 days',  150), -- Kirada
('06MNB203', 2, 'Volkswagen Crafter 19+1',   2021, 20,   3500.00, 3, CURRENT_DATE - INTERVAL '160 days', 150), -- Bakimda
('35MNB204', 2, 'Fiat Ducato VIP 12+1',      2023, 13,   2600.00, 1, CURRENT_DATE - INTERVAL '70 days',  150),

-- Kamyonetler (kapasite_degeri = yuk kapasitesi kg 500 - 7500)
('34KMY301', 3, 'Iveco Daily 35C16',         2022, 3500.00, 2400.00, 1, CURRENT_DATE - INTERVAL '50 days',  120),
('06KMY302', 3, 'Ford Transit Kamyonet',     2023, 2200.00, 2100.00, 1, CURRENT_DATE - INTERVAL '135 days', 120), -- Bakim zamani gelmis
('35KMY303', 3, 'Mitsubishi Canter',         2021, 4500.00, 2750.00, 1, CURRENT_DATE - INTERVAL '15 days',  120);

-- Ornek aktif ve tamamlanmis kiralamalar (durum_kodu = 2 olan araclar ile tutarli)
INSERT INTO kiralamalar (musteri_id, arac_id, alis_tarihi, planlanan_iade_tarihi, gercek_iade_tarihi, hasar_yakit_notu, durum) VALUES
(1, 3, CURRENT_DATE - INTERVAL '2 days',  CURRENT_DATE + INTERVAL '3 days', NULL, NULL, 'Aktif'),
(2, 7, CURRENT_DATE - INTERVAL '1 day',   CURRENT_DATE + INTERVAL '4 days', NULL, NULL, 'Aktif'),
(3, 1, CURRENT_DATE - INTERVAL '15 days', CURRENT_DATE - INTERVAL '10 days', CURRENT_DATE - INTERVAL '10 days', 'Sorunsuz teslim', 'Tamamlandi');

INSERT INTO odemeler (kiralama_id, temel_tutar, ek_ceza_tutar, toplam_tutar, odeme_yontemi) VALUES
(1, 12487.50, 0.00, 12487.50, 'Kredi Karti'),
(2, 14875.00, 0.00, 14875.00, 'Havale/EFT'),
(3,  7700.00, 0.00,  7700.00, 'Nakit');

INSERT INTO bakimlar (arac_id, bakim_tarihi, aciklama, maliyet) VALUES
(8, CURRENT_DATE - INTERVAL '2 days', 'Periyodik agir bakim ve fren disk degisimi', 6400.00);

INSERT INTO islem_loglari (kaynak_adi, islem_tipi, detay) VALUES
('VeritabaniSeed', 'KURULUM', 'arackira_v2 seed verisi yuklendi: 6 musteri, 12 arac, 3 kiralama.');

CREATE TABLE musteriler (
    musteri_id INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    ad_soyad VARCHAR(100) NOT NULL,
    ehliyet_no VARCHAR(20) NOT NULL UNIQUE,
    telefon VARCHAR(20) NULL,
    adres VARCHAR(250) NULL
);

-- tur: 1=Otomobil, 2=Minibus, 3=Kamyonet | durum_kodu: 1=Musait, 2=Kirada, 3=Bakimda
CREATE TABLE araclar (
    arac_id INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    plaka VARCHAR(15) NOT NULL UNIQUE,
    marka VARCHAR(50) NOT NULL,
    model VARCHAR(50) NOT NULL,
    gunluk_ucret NUMERIC(10,2) NOT NULL CHECK (gunluk_ucret > 0),
    tur SMALLINT NOT NULL CHECK (tur IN (1, 2, 3)),
    durum_kodu SMALLINT NOT NULL DEFAULT 1 CHECK (durum_kodu IN (1, 2, 3)),
    ek_ozellik INT NOT NULL
);

-- durum_kodu: 1=Aktif, 2=TeslimEdildi, 3=Iptal
CREATE TABLE kiralamalar (
    kiralama_id INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    musteri_id INT NOT NULL REFERENCES musteriler(musteri_id),
    arac_id INT NOT NULL REFERENCES araclar(arac_id),
    baslangic_tarihi DATE NOT NULL,
    bitis_tarihi DATE NOT NULL,
    gercek_teslim_tarihi DATE NULL,
    toplam_tutar NUMERIC(10,2) NOT NULL CHECK (toplam_tutar >= 0),
    durum_kodu SMALLINT NOT NULL DEFAULT 1 CHECK (durum_kodu IN (1, 2, 3)),
    CONSTRAINT chk_tarih_sirasi CHECK (bitis_tarihi > baslangic_tarihi)
);

-- odeme_turu: 1=Nakit, 2=Kart
CREATE TABLE odemeler (
    odeme_id INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    kiralama_id INT NOT NULL REFERENCES kiralamalar(kiralama_id),
    tutar NUMERIC(10,2) NOT NULL CHECK (tutar >= 0),
    odeme_tarihi TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    odeme_turu SMALLINT NOT NULL CHECK (odeme_turu IN (1, 2))
);

CREATE TABLE bakimlar (
    bakim_id INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    arac_id INT NOT NULL REFERENCES araclar(arac_id),
    bakim_tarihi DATE NOT NULL,
    aciklama VARCHAR(200) NOT NULL,
    maliyet NUMERIC(10,2) NOT NULL CHECK (maliyet >= 0)
);

INSERT INTO musteriler (ad_soyad, ehliyet_no, telefon, adres) VALUES
('Ahmet Yılmaz', 'EHL1001', '05321112233', 'İstanbul / Kadıköy'),
('Ayşe Demir', 'EHL1002', '05332223344', 'İstanbul / Beşiktaş'),
('Mehmet Kaya', 'EHL1003', '05343334455', 'Ankara / Çankaya'),
('Zeynep Çelik', 'EHL1004', '05354445566', 'İzmir / Bornova'),
('Can Öztürk', 'EHL1005', '05365556677', 'Bursa / Nilüfer'),
('Elif Arslan', 'EHL1006', '05376667788', 'İstanbul / Bakırköy');

INSERT INTO araclar (plaka, marka, model, gunluk_ucret, tur, durum_kodu, ek_ozellik) VALUES
('34ABC101', 'Renault', 'Megane', 1500.00, 1, 1, 1),
('34ABC102', 'Toyota', 'Corolla', 1650.00, 1, 1, 1),
('34ABC103', 'Fiat', 'Egea', 1300.00, 1, 1, 2),
('34ABC104', 'Volkswagen', 'Passat', 2200.00, 1, 1, 1),
('34MIN201', 'Mercedes', 'Vito', 3200.00, 2, 1, 9),
('34MIN202', 'Volkswagen', 'Caravelle', 3000.00, 2, 1, 9),
('34MIN203', 'Ford', 'Tourneo Custom', 2800.00, 2, 1, 8),
('34MIN204', 'Hyundai', 'Staria', 2900.00, 2, 1, 9),
('34KAM301', 'Ford', 'Transit', 2600.00, 3, 1, 1500),
('34KAM302', 'Fiat', 'Ducato', 2500.00, 3, 1, 1400),
('34KAM303', 'Mercedes', 'Sprinter', 3100.00, 3, 1, 1800),
('34KAM304', 'Iveco', 'Daily', 2950.00, 3, 1, 2000);

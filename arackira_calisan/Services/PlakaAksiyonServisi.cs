using System;
using System.Data;
using arackira.Data;
using arackira.Models;

namespace arackira.Services
{
    public sealed class PlakaEslesmeSonucu
    {
        public PlakaAnalizSonucu Analiz { get; set; }
        public Arac Arac { get; set; }
        public DataRow AktifKiralama { get; set; }
    }

    public sealed class PlakaAksiyonServisi
    {
        private readonly VeriTabani _db;
        private readonly AracDeposu _aracDeposu;
        private readonly MusteriDeposu _musteriDeposu;
        private readonly KiralamaDeposu _kiralamaDeposu;

        public PlakaAksiyonServisi(
            VeriTabani db,
            AracDeposu aracDeposu,
            MusteriDeposu musteriDeposu,
            KiralamaDeposu kiralamaDeposu)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
            _aracDeposu = aracDeposu ?? throw new ArgumentNullException(nameof(aracDeposu));
            _musteriDeposu = musteriDeposu ?? throw new ArgumentNullException(nameof(musteriDeposu));
            _kiralamaDeposu = kiralamaDeposu ?? throw new ArgumentNullException(nameof(kiralamaDeposu));
        }

        public PlakaEslesmeSonucu PlakaAra(string hamPlaka)
        {
            PlakaAnalizSonucu analiz = PlakaNormalizer.AnalizEt(hamPlaka);
            Arac arac = string.IsNullOrEmpty(analiz.NormalizePlaka)
                ? null
                : _aracDeposu.PlakayaGoreGetir(analiz.NormalizePlaka);

            DataRow aktifKiralama = (arac != null && arac.DurumKodu == 2)
                ? _kiralamaDeposu.AktifKiralamaBilgisiGetir(arac.AracId)
                : null;

            return new PlakaEslesmeSonucu
            {
                Analiz = analiz,
                Arac = arac,
                AktifKiralama = aktifKiralama
            };
        }

        public string AksiyonUygula(
            OturumBilgisi oturum,
            string kaynak,
            string plaka,
            string aksiyon,
            int? musteriId = null,
            DateTime? alisTarihi = null,
            DateTime? planlananIade = null,
            string odemeYontemi = null,
            DateTime? gercekIade = null,
            decimal ekUcret = 0m,
            string notlar = null,
            decimal bakimMaliyeti = 0m)
        {
            YetkiKontrolu.YoneticiZorunlu(oturum, "Plaka aksiyonu");

            string normPlaka = PlakaNormalizer.Normalize(plaka);
            if (string.IsNullOrEmpty(normPlaka))
                throw new ArgumentException("Gecerli bir plaka giriniz.", nameof(plaka));

            Arac arac = _aracDeposu.PlakayaGoreGetir(normPlaka);
            if (arac == null)
                throw new InvalidOperationException($"'{normPlaka}' plakali arac sistemde bulunamadi.");

            string temizKaynak = string.IsNullOrWhiteSpace(kaynak) ? "MobilWeb" : kaynak;
            string islem = (aksiyon ?? string.Empty).Trim().ToUpperInvariant();

            switch (islem)
            {
                case "MUSAIT":
                case "MUSAIT_YAP":
                {
                    if (arac.DurumKodu == 2)
                    {
                        DataRow aktif = _kiralamaDeposu.AktifKiralamaBilgisiGetir(arac.AracId);
                        if (aktif != null)
                            throw new InvalidOperationException("Kirada olan arac acik kiralama kaydi kapatilmadan musait yapilamaz. Once 'Teslim Al' secenegini kullanin.");
                    }

                    if (arac.DurumKodu == 1)
                        return $"{arac.Plaka} zaten Musait durumda.";

                    _aracDeposu.BakimdanCikar(arac.AracId, oturum, temizKaynak);
                    return $"{arac.Plaka} Musait (durum_kodu = 1) durumuna alindi.";
                }

                case "KIRALA":
                case "KIRAYA_VER":
                {
                    if (arac.DurumKodu != 1)
                        throw new InvalidOperationException($"{arac.Plaka} musait durumda degil (Mevcut durum kodu: {arac.DurumKodu}).");
                    if (!musteriId.HasValue || musteriId.Value <= 0)
                        throw new ArgumentException("Kiralama icin musteri secilmelidir.");

                    Musteri seciliMusteri = null;
                    foreach (Musteri m in _musteriDeposu.TumMusterileriGetir())
                    {
                        if (m.MusteriId == musteriId.Value)
                        {
                            seciliMusteri = m;
                            break;
                        }
                    }
                    if (seciliMusteri == null)
                        throw new InvalidOperationException("Secilen musteri bulunamadi.");

                    DateTime alis = (alisTarihi ?? DateTime.Today).Date;
                    DateTime iade = (planlananIade ?? DateTime.Today.AddDays(3)).Date;
                    bool cakisma = _kiralamaDeposu.TarihCakismasiVarMi(arac.AracId, alis, iade);

                    var kiralama = new Kiralama(seciliMusteri, arac, alis, iade, cakisma);
                    int kiralamaId = _kiralamaDeposu.KiralamaOlustur(
                        kiralama,
                        string.IsNullOrWhiteSpace(odemeYontemi) ? "Kredi Karti" : odemeYontemi,
                        oturum,
                        temizKaynak);

                    return $"{arac.Plaka} kiraya verildi (Kiralama #{kiralamaId}, Tutar: {kiralama.HesaplananTemelTutar}).";
                }

                case "TESLIM":
                case "TESLIM_AL":
                {
                    DataRow aktif = _kiralamaDeposu.AktifKiralamaBilgisiGetir(arac.AracId);
                    if (aktif == null)
                        throw new InvalidOperationException($"{arac.Plaka} icin aktif kiralama kaydi bulunamadi.");

                    int kiralamaId = Convert.ToInt32(aktif["kiralama_id"]);
                    DateTime planlanan = Convert.ToDateTime(aktif["planlanan_iade_tarihi"]).Date;
                    decimal gunlukBaz = Convert.ToDecimal(aktif["gunluk_fiyat"]);
                    DateTime iadeTarihi = (gercekIade ?? DateTime.Today).Date;

                    int gecikmeGun = Math.Max(0, (int)(iadeTarihi - planlanan).TotalDays);
                    var gecikmeSure = new Sure(gecikmeGun);
                    Para gecikmeCezasi = new Para(gunlukBaz) * (gecikmeSure.Gun * 1.5m);
                    Para toplamEk = gecikmeCezasi + new Para(Math.Max(0m, ekUcret));

                    _kiralamaDeposu.TeslimAl(kiralamaId, arac.AracId, iadeTarihi, toplamEk, notlar, oturum, temizKaynak);
                    return $"{arac.Plaka} teslim alindi (Kiralama #{kiralamaId} kapatildi, Ek/Ceza: {toplamEk}).";
                }

                case "BAKIM":
                case "BAKIMA_AL":
                {
                    if (arac.DurumKodu == 2)
                        throw new InvalidOperationException("Kirada olan arac once teslim alinmadan bakima alinamaz.");

                    string aciklama = string.IsNullOrWhiteSpace(notlar) ? "Mobil plaka tarama ile bakima alindi" : notlar.Trim();
                    _aracDeposu.BakimaGonder(arac.AracId, aciklama, Math.Max(0m, bakimMaliyeti), oturum, temizKaynak);
                    return $"{arac.Plaka} Bakimda (durum_kodu = 3) durumuna alindi.";
                }

                default:
                    throw new ArgumentException($"Bilinmeyen aksiyon: {aksiyon}", nameof(aksiyon));
            }
        }
    }
}

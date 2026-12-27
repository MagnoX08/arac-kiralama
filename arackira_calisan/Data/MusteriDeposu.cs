using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using arackira.Models;
using arackira.Services;

namespace arackira.Data
{
    public class MusteriDeposu
    {
        private readonly VeriTabani _db;

        public MusteriDeposu(VeriTabani db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
        }

        private static OturumBilgisi YoneticiKontrolEt(OturumBilgisi oturum, string islem)
        {
            OturumBilgisi etkin = oturum ?? OturumBaglami.AktifMasaustuOturumu;
            if (etkin != null)
                YetkiKontrolu.YoneticiZorunlu(etkin, islem);
            return etkin;
        }

        public Musteri MusteriKimlikDogrula(string ehliyetNo, string parola)
        {
            if (string.IsNullOrWhiteSpace(ehliyetNo) || string.IsNullOrWhiteSpace(parola))
                throw new UnauthorizedAccessException("Ehliyet numarasi ve kisisel parola zorunludur.");

            string normEhliyet = ehliyetNo.Trim().ToUpperInvariant();
            DataTable dt = _db.ExecuteQuery(@"
                SELECT TOP (1)
                       musteri_id, ad_soyad, ehliyet_no, ehliyet_gecerlilik, telefon, adres,
                       sifre_hash, sifre_tuzu
                FROM musteriler
                WHERE UPPER(LTRIM(RTRIM(ehliyet_no))) = @ehliyet;",
                new SqlParameter("@ehliyet", normEhliyet));

            if (dt.Rows.Count == 0)
                throw new UnauthorizedAccessException("Ehliyet numarasi veya parola hatali.");

            DataRow row = dt.Rows[0];
            string sakliHash = row["sifre_hash"] == DBNull.Value ? null : row["sifre_hash"].ToString();
            string sakliTuz = row["sifre_tuzu"] == DBNull.Value ? null : row["sifre_tuzu"].ToString();

            if (string.IsNullOrWhiteSpace(sakliHash))
                throw new UnauthorizedAccessException("Bu musteri hesabi icin parola tanimlanmamis.");

            string birlesikHash = sakliHash.Contains(":") || string.IsNullOrWhiteSpace(sakliTuz)
                ? sakliHash
                : (sakliTuz + ":" + sakliHash);

            if (!GuvenlikYardimcisi.ParolaDogrula(parola, birlesikHash))
                throw new UnauthorizedAccessException("Ehliyet numarasi veya parola hatali.");

            return SatirdanMusteriOlustur(row);
        }

        public void MusteriSifreGuncelle(int musteriId, string eskiSifre, string yeniSifre, OturumBilgisi oturum = null, string kaynak = "Masaustu")
        {
            if (musteriId <= 0)
                throw new ArgumentException("Gecersiz musteri ID.", nameof(musteriId));
            if (string.IsNullOrWhiteSpace(yeniSifre) || yeniSifre.Trim().Length < 6)
                throw new ArgumentException("Yeni parola en az 6 karakter olmalidir.", nameof(yeniSifre));

            OturumBilgisi etkin = oturum ?? OturumBaglami.AktifMasaustuOturumu;
            if (etkin != null && etkin.Rol == KullaniciRolu.Musteri && etkin.BagliMusteriId != musteriId)
                throw new UnauthorizedAccessException("Yalnizca kendi parolanizi degistirebilirsiniz.");

            DataTable dt = _db.ExecuteQuery(
                "SELECT sifre_hash, sifre_tuzu FROM musteriler WHERE musteri_id = @id;",
                new SqlParameter("@id", musteriId));
            if (dt.Rows.Count == 0)
                throw new InvalidOperationException("Musteri bulunamadi.");

            string sakliHash = dt.Rows[0]["sifre_hash"] == DBNull.Value ? null : dt.Rows[0]["sifre_hash"].ToString();
            string sakliTuz = dt.Rows[0]["sifre_tuzu"] == DBNull.Value ? null : dt.Rows[0]["sifre_tuzu"].ToString();
            if (!string.IsNullOrWhiteSpace(sakliHash))
            {
                string birlesik = sakliHash.Contains(":") || string.IsNullOrWhiteSpace(sakliTuz)
                    ? sakliHash
                    : (sakliTuz + ":" + sakliHash);
                if (!GuvenlikYardimcisi.ParolaDogrula(eskiSifre, birlesik))
                    throw new UnauthorizedAccessException("Mevcut parola hatali.");
            }

            string yeniBirlesik = GuvenlikYardimcisi.HashOlustur(yeniSifre.Trim());
            string yeniTuz = yeniBirlesik.Split(':')[0];

            _db.ExecuteNonQuery(@"
                UPDATE musteriler
                SET sifre_hash = @hash,
                    sifre_tuzu = @tuz,
                    ilk_giris_sifre_degistir = 0
                WHERE musteri_id = @id;",
                new SqlParameter("@id", musteriId),
                new SqlParameter("@hash", yeniBirlesik),
                new SqlParameter("@tuz", yeniTuz));

            _db.LogYaz(kaynak, "MUSTERI_SIFRE_GUNCELLE", $"MusteriId={musteriId} parolasini guncelledi.");
        }

        public Musteri MusteriIdyeGoreGetir(int musteriId)
        {
            DataTable dt = _db.ExecuteQuery(
                "SELECT musteri_id, ad_soyad, ehliyet_no, ehliyet_gecerlilik, telefon, adres FROM musteriler WHERE musteri_id = @id;",
                new SqlParameter("@id", musteriId));
            if (dt.Rows.Count == 0)
                return null;
            return SatirdanMusteriOlustur(dt.Rows[0]);
        }

        public DataTable MusteriTablosuGetir()
        {
            return _db.ExecuteQuery(@"
                SELECT musteri_id AS ""ID"",
                       ad_soyad AS ""Ad Soyad"",
                       ehliyet_no AS ""Ehliyet No"",
                       ehliyet_gecerlilik AS ""Ehliyet Gecerlilik"",
                       telefon AS ""Telefon"",
                       adres AS ""Adres""
                FROM musteriler
                ORDER BY musteri_id;");
        }

        public List<Musteri> TumMusterileriGetir()
        {
            DataTable dt = _db.ExecuteQuery(
                "SELECT musteri_id, ad_soyad, ehliyet_no, ehliyet_gecerlilik, telefon, adres FROM musteriler ORDER BY ad_soyad;");
            var liste = new List<Musteri>();
            foreach (DataRow row in dt.Rows)
            {
                liste.Add(SatirdanMusteriOlustur(row));
            }
            return liste;
        }

        public void MusteriEkle(Musteri m, OturumBilgisi oturum = null, string kaynak = "Masaustu")
        {
            OturumBilgisi etkin = YoneticiKontrolEt(oturum, "Musteri ekleme");
            string varsayilanHash = ConfigurationManager.AppSettings["MusteriSifreHash"];
            string tuz = !string.IsNullOrWhiteSpace(varsayilanHash) && varsayilanHash.Contains(":")
                ? varsayilanHash.Split(':')[0]
                : null;

            _db.ExecuteNonQuery(
                @"INSERT INTO musteriler (ad_soyad, ehliyet_no, ehliyet_gecerlilik, telefon, adres, sifre_hash, sifre_tuzu, ehliyet_durum_notu, ilk_giris_sifre_degistir)
                  VALUES (@ad, @ehliyet, @gecerlilik, @tel, @adres, @hash, @tuz, @notu, 1);",
                new SqlParameter("@ad", m.AdSoyad),
                new SqlParameter("@ehliyet", m.EhliyetNo),
                new SqlParameter("@gecerlilik", m.EhliyetGecerlilik),
                new SqlParameter("@tel", m.Telefon),
                new SqlParameter("@adres", m.Adres),
                new SqlParameter("@hash", (object)varsayilanHash ?? DBNull.Value),
                new SqlParameter("@tuz", (object)tuz ?? DBNull.Value),
                new SqlParameter("@notu", "Yerel kayit dogrulamasi"));

            string rolAdi = etkin?.Rol.ToString() ?? "Yonetici";
            _db.LogYaz(kaynak, "MUSTERI_EKLE", $"Rol={rolAdi} | Ad={m.AdSoyad} | Ehliyet={m.EhliyetNo}");
        }

        public void MusteriGuncelle(Musteri m, OturumBilgisi oturum = null, string kaynak = "Masaustu")
        {
            OturumBilgisi etkin = YoneticiKontrolEt(oturum, "Musteri guncelleme");
            _db.ExecuteNonQuery(
                @"UPDATE musteriler
                  SET ad_soyad = @ad, ehliyet_no = @ehliyet, ehliyet_gecerlilik = @gecerlilik,
                      telefon = @tel, adres = @adres
                  WHERE musteri_id = @id;",
                new SqlParameter("@id", m.MusteriId),
                new SqlParameter("@ad", m.AdSoyad),
                new SqlParameter("@ehliyet", m.EhliyetNo),
                new SqlParameter("@gecerlilik", m.EhliyetGecerlilik),
                new SqlParameter("@tel", m.Telefon),
                new SqlParameter("@adres", m.Adres));

            string rolAdi = etkin?.Rol.ToString() ?? "Yonetici";
            _db.LogYaz(kaynak, "MUSTERI_GUNCELLE", $"Rol={rolAdi} | MusteriId={m.MusteriId} | Ad={m.AdSoyad}");
        }

        public void MusteriSil(int musteriId, OturumBilgisi oturum = null, string kaynak = "Masaustu")
        {
            OturumBilgisi etkin = YoneticiKontrolEt(oturum, "Musteri silme");
            int kiralamaSayisi = Convert.ToInt32(_db.ExecuteScalar(
                "SELECT COUNT(*) FROM kiralamalar WHERE musteri_id = @id;",
                new SqlParameter("@id", musteriId)));
            if (kiralamaSayisi > 0)
                throw new InvalidOperationException("Kiralama gecmisi bulunan musteri silinemez.");

            int silinen = _db.ExecuteNonQuery(
                "DELETE FROM musteriler WHERE musteri_id = @id;",
                new SqlParameter("@id", musteriId));
            if (silinen == 0)
                throw new InvalidOperationException("Musteri bulunamadi.");

            string rolAdi = etkin?.Rol.ToString() ?? "Yonetici";
            _db.LogYaz(kaynak, "MUSTERI_SIL", $"Rol={rolAdi} | MusteriId={musteriId}");
        }

        private static Musteri SatirdanMusteriOlustur(DataRow row)
        {
            return new Musteri(
                row["ad_soyad"].ToString(),
                row["ehliyet_no"].ToString(),
                Convert.ToDateTime(row["ehliyet_gecerlilik"]),
                row["telefon"].ToString(),
                row["adres"].ToString())
            {
                MusteriId = Convert.ToInt32(row["musteri_id"])
            };
        }
    }
}

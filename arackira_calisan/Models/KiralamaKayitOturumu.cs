using System;
using System.Data.SqlClient;
using System.IO;
using arackira.Data;

namespace arackira.Models
{
    public sealed class KiralamaKayitOturumu : IDisposable
    {
        private readonly VeriTabani _db;
        private readonly string _logDosyaYolu;
        private readonly string _kaynakAdi;
        private bool _tamamlandi;
        private bool _disposed;

        public int KiralamaId { get; }
        public string Ozet { get; private set; }

        public KiralamaKayitOturumu(VeriTabani db, int kiralamaId, string kaynakAdi, string logDosyaYolu = "kiralama_log.txt")
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
            if (kiralamaId <= 0)
                throw new ArgumentException("Gecersiz kiralama ID.", nameof(kiralamaId));

            KiralamaId = kiralamaId;
            _kaynakAdi = string.IsNullOrWhiteSpace(kaynakAdi) ? "KiralamaOturumu" : kaynakAdi;
            _logDosyaYolu = logDosyaYolu;
            Ozet = $"Kiralama #{KiralamaId} oturumu baslatildi.";
        }

        public void KapatmaBilgisiniAyarla(string ozet)
        {
            Ozet = ozet;
            _tamamlandi = true;
        }

        private void KaynakTemizleVeLogla(bool manuelCagri)
        {
            if (_disposed) return;

            string durumEtiketi = _tamamlandi ? "TAMAMLANDI" : "TEMIZLENDI";
            string satir = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{_kaynakAdi}] [{durumEtiketi}] KiralamaId={KiralamaId} | {Ozet}";

            try
            {
                File.AppendAllText(_logDosyaYolu, satir + Environment.NewLine);
            }
            catch
            {
            }

            if (manuelCagri && _db != null)
            {
                try
                {
                    _db.ExecuteNonQuery(
                        "INSERT INTO islem_loglari (kaynak_adi, islem_tipi, detay) VALUES (@k, @t, @d);",
                        new SqlParameter("@k", _kaynakAdi),
                        new SqlParameter("@t", durumEtiketi),
                        new SqlParameter("@d", satir));
                }
                catch
                {
                }
            }

            _disposed = true;
        }

        public void Dispose()
        {
            KaynakTemizleVeLogla(manuelCagri: true);
            GC.SuppressFinalize(this);
        }

        ~KiralamaKayitOturumu()
        {
            KaynakTemizleVeLogla(manuelCagri: false);
        }
    }
}

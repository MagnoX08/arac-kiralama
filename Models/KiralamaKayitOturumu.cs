using System;

namespace arackira.Models
{
    public struct KiralamaKayitOturumu
    {
        public int MusteriId { get; }
        public int AracId { get; }
        public DateTime BaslangicTarihi { get; }
        public DateTime BitisTarihi { get; }
        public Sure KiralamaSuresi { get; }
        public Para GunlukUcret { get; }
        public Para ToplamTutar { get; }
        public string OdemeYontemi { get; }

        public KiralamaKayitOturumu(
            int musteriId,
            int aracId,
            DateTime baslangicTarihi,
            DateTime bitisTarihi,
            Para gunlukUcret,
            string odemeYontemi = "Nakit")
        {
            if (musteriId <= 0)
                throw new ArgumentOutOfRangeException(nameof(musteriId), "Geçerli bir müşteri seçilmelidir.");

            if (aracId <= 0)
                throw new ArgumentOutOfRangeException(nameof(aracId), "Geçerli bir araç seçilmelidir.");

            if (string.IsNullOrWhiteSpace(odemeYontemi))
                throw new ArgumentException("Ödeme yöntemi boş olamaz.", nameof(odemeYontemi));

            MusteriId = musteriId;
            AracId = aracId;
            BaslangicTarihi = baslangicTarihi.Date;
            BitisTarihi = bitisTarihi.Date;
            KiralamaSuresi = new Sure(BaslangicTarihi, BitisTarihi);
            GunlukUcret = gunlukUcret;
            ToplamTutar = gunlukUcret.Carp(KiralamaSuresi.Gun);
            OdemeYontemi = odemeYontemi.Trim();
        }
    }
}
using System;

namespace arackira.Models
{
    public class Kiralama
    {
        public int KiralamaId { get; set; }
        public Musteri Musteri { get; }
        public Arac Arac { get; }
        public DateTime AlisTarihi { get; }
        public DateTime PlanlananIadeTarihi { get; }
        public Sure PlanlananSure { get; }
        public Para HesaplananTemelTutar { get; }

        public Kiralama(Musteri musteri, Arac arac, DateTime alisTarihi, DateTime planlananIadeTarihi)
            : this(musteri, arac, alisTarihi, planlananIadeTarihi, false)
        {
        }

        public Kiralama(Musteri musteri, Arac arac, DateTime alisTarihi, DateTime planlananIadeTarihi, bool cakismaVar)
        {
            Musteri = musteri ?? throw new ArgumentNullException(nameof(musteri));
            Arac = arac ?? throw new ArgumentNullException(nameof(arac));

            DateTime alis = alisTarihi.Date;
            DateTime iade = planlananIadeTarihi.Date;

            if (alis < DateTime.Today)
                throw new ArgumentException("Gecmis tarihe kiralama yapilamaz.", nameof(alisTarihi));
            if (iade <= alis)
                throw new ArgumentException("Iade tarihi alis tarihinden sonra olmalidir.", nameof(planlananIadeTarihi));
            if (!musteri.EhliyetGecerliMi(iade))
                throw new ArgumentException("Musterinin ehliyeti kiralama bitis tarihine kadar gecerli degildir.");
            if (arac.DurumKodu != 1)
                throw new InvalidOperationException("Secilen arac musait durumda degildir.");
            if (cakismaVar)
                throw new InvalidOperationException("Secilen tarih araligi mevcut bir kiralama ile cakisiyor.");

            AlisTarihi = alis;
            PlanlananIadeTarihi = iade;
            int gun = (int)(iade - alis).TotalDays;
            PlanlananSure = new Sure(gun);
            HesaplananTemelTutar = new Para(arac.UcretHesapla(gun));
        }
    }
}

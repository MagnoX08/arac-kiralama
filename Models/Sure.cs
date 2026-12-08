using System;

namespace arackira.Models
{
    public struct Sure
    {
        public int Gun { get; }

        public Sure(int gun)
        {
            if (gun <= 0)
                throw new ArgumentOutOfRangeException(nameof(gun), "Kiralama süresi en az 1 gün olmalıdır.");

            Gun = gun;
        }

        public Sure(DateTime baslangic, DateTime bitis)
        {
            int farkGun = (bitis.Date - baslangic.Date).Days;
            if (farkGun <= 0)
                throw new ArgumentException("Bitiş tarihi başlangıç tarihinden en az 1 gün sonra olmalıdır.");

            Gun = farkGun;
        }

        public override string ToString()
        {
            return $"{Gun} Gün";
        }
    }
}
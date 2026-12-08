using System;
using System.Globalization;

namespace arackira.Models
{
    public struct Para
    {
        public decimal Tutar { get; }
        public string ParaBirimi { get; }

        public Para(decimal tutar, string paraBirimi = "TRY")
        {
            if (tutar < 0)
                throw new ArgumentOutOfRangeException(nameof(tutar), "Tutar negatif olamaz.");

            if (string.IsNullOrWhiteSpace(paraBirimi))
                throw new ArgumentException("Para birimi boş olamaz.", nameof(paraBirimi));

            Tutar = decimal.Round(tutar, 2);
            ParaBirimi = paraBirimi.Trim().ToUpperInvariant();
        }

        public Para Carp(int carpan)
        {
            if (carpan <= 0)
                throw new ArgumentOutOfRangeException(nameof(carpan), "Çarpan pozitif olmalıdır.");

            return new Para(Tutar * carpan, ParaBirimi);
        }

        public Para Topla(Para diger)
        {
            if (!string.Equals(ParaBirimi, diger.ParaBirimi, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Farklı para birimleri toplanamaz.");

            return new Para(Tutar + diger.Tutar, ParaBirimi);
        }

        public override string ToString()
        {
            CultureInfo tr = new CultureInfo("tr-TR");
            return $"{Tutar.ToString("N2", tr)} {ParaBirimi}";
        }
    }
}
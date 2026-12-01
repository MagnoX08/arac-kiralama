using System;

namespace arackira.Models
{
    public abstract class Arac
    {
        public int Id { get; set; }
        public string Plaka { get; set; }
        public string MarkaModel { get; set; }
        public Para GunlukUcret { get; set; }
        public int TurKodu { get; protected set; }
        public int DurumKodu { get; set; }

        protected Arac(int id, string plaka, string markaModel, Para gunlukUcret, int turKodu, int durumKodu)
        {
            if (string.IsNullOrWhiteSpace(plaka))
                throw new ArgumentException("Plaka boş olamaz.", nameof(plaka));

            if (string.IsNullOrWhiteSpace(markaModel))
                throw new ArgumentException("Marka ve model boş olamaz.", nameof(markaModel));

            Id = id;
            Plaka = plaka.Trim().ToUpperInvariant();
            MarkaModel = markaModel.Trim();
            GunlukUcret = gunlukUcret;
            TurKodu = turKodu;
            DurumKodu = durumKodu;
        }

        public abstract string TurAdi { get; }

        public virtual bool KiralanabilirMi()
        {
            return DurumKodu == 1;
        }

        public virtual Para KiralamaTutariHesapla(Sure sure)
        {
            return GunlukUcret.Carp(sure.Gun);
        }

        public override string ToString()
        {
            return $"{Plaka} - {MarkaModel} ({TurAdi})";
        }
    }
}
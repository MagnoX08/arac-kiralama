using System;
using System.Collections.Generic;
using System.Data;
using arackira.Models;

namespace arackira.Data
{
    public class AracDeposu
    {
        private readonly VeriTabani _veriTabani;

        public AracDeposu(VeriTabani veriTabani)
        {
            _veriTabani = veriTabani ?? throw new ArgumentNullException(nameof(veriTabani));
        }

        public List<Arac> TumAraclariGetir()
        {
            const string sql = @"
                SELECT arac_id, plaka, marka, model, gunluk_ucret, tur, durum_kodu, ek_ozellik
                FROM araclar
                ORDER BY arac_id;";

            DataTable dt = _veriTabani.TabloGetir(sql);
            var araclar = new List<Arac>(dt.Rows.Count);

            foreach (DataRow satir in dt.Rows)
            {
                araclar.Add(SatirdanAracOlustur(satir));
            }

            return araclar;
        }

        private Arac SatirdanAracOlustur(DataRow satir)
        {
            int id = Convert.ToInt32(satir["arac_id"]);
            string plaka = Convert.ToString(satir["plaka"]);
            string marka = Convert.ToString(satir["marka"]);
            string model = Convert.ToString(satir["model"]);
            string markaModel = $"{marka} {model}".Trim();
            decimal gunlukTutar = Convert.ToDecimal(satir["gunluk_ucret"]);
            int tur = Convert.ToInt32(satir["tur"]);
            int durumKodu = Convert.ToInt32(satir["durum_kodu"]);
            int ekOzellik = satir["ek_ozellik"] == DBNull.Value ? 0 : Convert.ToInt32(satir["ek_ozellik"]);

            var ucret = new Para(gunlukTutar, "TRY");

            switch (tur)
            {
                case 1:
                    int kapiSayisi = (ekOzellik >= 2 && ekOzellik <= 5) ? ekOzellik : 4;
                    return new Otomobil(id, plaka, markaModel, ucret, durumKodu, kapiSayisi);

                case 2:
                    int koltukSayisi = (ekOzellik >= 6 && ekOzellik <= 35) ? ekOzellik : 14;
                    return new Minibus(id, plaka, markaModel, ucret, durumKodu, koltukSayisi);

                case 3:
                    double yukKg = (ekOzellik > 0 && ekOzellik <= 7500) ? ekOzellik : 1500.0;
                    return new Kamyonet(id, plaka, markaModel, ucret, durumKodu, yukKg);

                default:
                    throw new InvalidOperationException($"Tanımsız araç türü kodu: {tur}");
            }
        }
    }
}
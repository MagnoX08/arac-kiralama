using System;
using System.Drawing;
using System.Windows.Forms;
using arackira.Data;
using arackira.Models;

namespace arackira.Forms
{
    public class RaporlarForm : Form
    {
        private readonly RaporDeposu _raporDeposu;
        private readonly MusteriDeposu _musteriDeposu;
        private readonly KiralamaDeposu _kiralamaDeposu;
        private readonly DataGridView _dgv;
        private readonly ComboBox _cmbMusteri;
        private readonly Label _lblMusteriToplamGun;

        public RaporlarForm(RaporDeposu raporDeposu, MusteriDeposu musteriDeposu, KiralamaDeposu kiralamaDeposu)
        {
            _raporDeposu = raporDeposu;
            _musteriDeposu = musteriDeposu;
            _kiralamaDeposu = kiralamaDeposu;

            Text = "Raporlar ve Bakim Takibi";
            Size = new Size(980, 560);
            StartPosition = FormStartPosition.CenterParent;

            var btnDolulukGelir = new Button { Text = "Arac Doluluk & Gelir", Location = new Point(20, 15), Width = 170, Height = 35 };
            var btnBakimGelenler = new Button { Text = "Bakim Zamani Gelenler", Location = new Point(200, 15), Width = 180, Height = 35 };

            _cmbMusteri = new ComboBox { Location = new Point(400, 20), Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
            var btnMusteriGecmis = new Button { Text = "Musteri Gecmisi", Location = new Point(630, 15), Width = 140, Height = 35 };

            _lblMusteriToplamGun = new Label { Location = new Point(20, 60), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) };

            _dgv = new DataGridView
            {
                Location = new Point(20, 90),
                Size = new Size(920, 410),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            btnDolulukGelir.Click += (s, e) =>
            {
                _lblMusteriToplamGun.Text = "Arac Bazli Doluluk ve Gelir Raporu";
                _dgv.DataSource = _raporDeposu.AracDolulukVeGelirRaporu();
            };

            btnBakimGelenler.Click += (s, e) =>
            {
                _lblMusteriToplamGun.Text = "Bakim Periyodu Dolan veya Bakimda Olan Araclar";
                _dgv.DataSource = _raporDeposu.BakimZamaniGelenAraclar();
            };

            btnMusteriGecmis.Click += (s, e) =>
            {
                if (_cmbMusteri.SelectedItem is Musteri m)
                {
                    Sure toplamSure = _kiralamaDeposu.MusteriToplamKiralamaSuresi(m.MusteriId);
                    _lblMusteriToplamGun.Text = $"{m.AdSoyad} - Toplam Kiralama Suresi (Sure + Sure): {toplamSure}";
                    _dgv.DataSource = _raporDeposu.MusteriGecmisiRaporu(m.MusteriId);
                }
            };

            Controls.AddRange(new Control[] { btnDolulukGelir, btnBakimGelenler, _cmbMusteri, btnMusteriGecmis, _lblMusteriToplamGun, _dgv });

            _cmbMusteri.DataSource = _musteriDeposu.TumMusterileriGetir();
            _dgv.DataSource = _raporDeposu.AracDolulukVeGelirRaporu();
        }
    }
}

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

            Text = "Raporlar, Bakım Takibi & İşlem Logları";
            Size = new Size(1060, 620);
            MinimumSize = new Size(920, 520);
            StartPosition = FormStartPosition.CenterParent;
            Padding = new Padding(16);

            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var topBar = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = TemaYardimcisi.BgCard,
                Padding = new Padding(10, 8, 10, 6),
                Margin = new Padding(0, 0, 0, 6),
                WrapContents = false
            };

            var btnDolulukGelir = new Button { Text = "Araç Doluluk & Gelir", Width = 170, Height = 34, Tag = "primary", Margin = new Padding(0, 0, 8, 0) };
            var btnBakimGelenler = new Button { Text = "Bakım Zamanı Gelenler", Width = 185, Height = 34, Margin = new Padding(0, 0, 12, 0) };
            _cmbMusteri = new ComboBox { Width = 220, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(0, 4, 8, 0) };
            var btnMusteriGecmis = new Button { Text = "Müşteri Geçmişi", Width = 145, Height = 34, Margin = new Padding(0, 0, 8, 0) };
            var btnLoglar = new Button { Text = "İşlem Logları", Width = 140, Height = 34 };

            topBar.Controls.AddRange(new Control[] { btnDolulukGelir, btnBakimGelenler, _cmbMusteri, btnMusteriGecmis, btnLoglar });

            _lblMusteriToplamGun = new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.Accent,
                Text = "Araç Bazlı Doluluk ve Gelir Raporu",
                TextAlign = ContentAlignment.MiddleLeft
            };

            _dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            _dgv.DataBindingComplete += (s, e) =>
            {
                if (_dgv.Columns.Contains("Durum") && _dgv.Columns.Contains("Periyot (Gun)"))
                {
                    foreach (DataGridViewRow row in _dgv.Rows)
                    {
                        string d = row.Cells["Durum"].Value?.ToString();
                        row.DefaultCellStyle.BackColor = d == "Bakimda" ? TemaYardimcisi.BakimRowBg : TemaYardimcisi.WarnRowBg;
                    }
                }
            };

            btnDolulukGelir.Click += (s, e) =>
            {
                _lblMusteriToplamGun.Text = "Araç Bazlı Doluluk ve Gelir Raporu";
                _dgv.DataSource = _raporDeposu.AracDolulukVeGelirRaporu();
            };

            btnBakimGelenler.Click += (s, e) =>
            {
                _lblMusteriToplamGun.Text = "Bakım Periyodu Dolan veya Bakımda Olan Araçlar";
                _dgv.DataSource = _raporDeposu.BakimZamaniGelenAraclar();
            };

            btnMusteriGecmis.Click += (s, e) =>
            {
                if (_cmbMusteri.SelectedItem is Musteri m)
                {
                    Sure toplamSure = _kiralamaDeposu.MusteriToplamKiralamaSuresi(m.MusteriId);
                    _lblMusteriToplamGun.Text = $"{m.AdSoyad} - Toplam Kiralama Süresi (Sure + Sure): {toplamSure}";
                    _dgv.DataSource = _raporDeposu.MusteriGecmisiRaporu(m.MusteriId);
                }
            };

            btnLoglar.Click += (s, e) =>
            {
                _lblMusteriToplamGun.Text = "Son 100 İşlem Logu (Masaüstü + Mobil LAN)";
                _dgv.DataSource = _raporDeposu.IslemLoglariGetir(100);
            };

            root.Controls.Add(topBar, 0, 0);
            root.Controls.Add(_lblMusteriToplamGun, 0, 1);
            root.Controls.Add(_dgv, 0, 2);
            Controls.Add(root);

            TemaYardimcisi.FormuTemala(this);
            _lblMusteriToplamGun.ForeColor = TemaYardimcisi.Accent;
            _cmbMusteri.DataSource = _musteriDeposu.TumMusterileriGetir();
            _dgv.DataSource = _raporDeposu.AracDolulukVeGelirRaporu();
        }
    }
}

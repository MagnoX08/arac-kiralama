using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using arackira.Data;
using arackira.Models;

namespace arackira.Forms
{
    public class MusteriForm : Form
    {
        private readonly MusteriDeposu _musteriDeposu;
        private readonly DataGridView _dgv;
        private readonly TextBox _txtArama;
        private readonly Label _lblOzet;
        private readonly TextBox _txtAd;
        private readonly TextBox _txtEhliyet;
        private readonly DateTimePicker _dtEhliyetGecerlilik;
        private readonly TextBox _txtTelefon;
        private readonly TextBox _txtAdres;
        private DataTable _tumMusterilerTablo;

        public MusteriForm(MusteriDeposu musteriDeposu)
        {
            _musteriDeposu = musteriDeposu;
            Text = "Müşteri Yönetimi";
            Size = new Size(1020, 620);
            MinimumSize = new Size(880, 540);
            StartPosition = FormStartPosition.CenterParent;
            Padding = new Padding(16);

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 148F));

            // Ust Arama & Ozet Bari
            var topBar = new Panel { Dock = DockStyle.Fill, BackColor = TemaYardimcisi.BgCard, Padding = new Padding(12, 8, 12, 8), Margin = new Padding(0, 0, 0, 10) };
            var lblAra = new Label { Text = "Müşteri Ara:", Location = new Point(12, 12), AutoSize = true, ForeColor = TemaYardimcisi.TextMuted };
            _txtArama = new TextBox { Location = new Point(98, 9), Width = 240 };
            _txtArama.TextChanged += (s, e) => FiltreUygula();
            _lblOzet = new Label { Location = new Point(360, 12), AutoSize = true, ForeColor = TemaYardimcisi.OkColor, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            topBar.Controls.AddRange(new Control[] { lblAra, _txtArama, _lblOzet });

            // Orta Tablo
            _dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Margin = new Padding(0, 0, 0, 10)
            };

            // Alt Form Karti (Etiket + Kutu 1-1 hizali)
            var bottomCard = new Panel { Dock = DockStyle.Fill, BackColor = TemaYardimcisi.BgCard, Padding = new Padding(14, 10, 14, 10) };
            var formGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 62,
                ColumnCount = 5,
                RowCount = 2
            };
            formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16F));
            formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16F));
            formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 31F));
            formGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            formGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));

            formGrid.Controls.Add(EtiketOlustur("Ad Soyad"), 0, 0);
            formGrid.Controls.Add(EtiketOlustur("Ehliyet No"), 1, 0);
            formGrid.Controls.Add(EtiketOlustur("Ehliyet Geçerlilik"), 2, 0);
            formGrid.Controls.Add(EtiketOlustur("Telefon"), 3, 0);
            formGrid.Controls.Add(EtiketOlustur("Adres"), 4, 0);

            _txtAd = new TextBox { Dock = DockStyle.Fill, Margin = new Padding(0, 4, 8, 4) };
            _txtEhliyet = new TextBox { Dock = DockStyle.Fill, Margin = new Padding(0, 4, 8, 4) };
            _dtEhliyetGecerlilik = new DateTimePicker { Dock = DockStyle.Fill, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddYears(3), Margin = new Padding(0, 3, 8, 4) };
            _txtTelefon = new TextBox { Dock = DockStyle.Fill, Margin = new Padding(0, 4, 8, 4) };
            _txtAdres = new TextBox { Dock = DockStyle.Fill, Margin = new Padding(0, 4, 0, 4) };

            formGrid.Controls.Add(_txtAd, 0, 1);
            formGrid.Controls.Add(_txtEhliyet, 1, 1);
            formGrid.Controls.Add(_dtEhliyetGecerlilik, 2, 1);
            formGrid.Controls.Add(_txtTelefon, 3, 1);
            formGrid.Controls.Add(_txtAdres, 4, 1);

            var btnBar = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 44,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(0, 4, 0, 0)
            };

            var btnHizliEkle = new Button { Text = "Hızlı Kayıt (Ad + Ehliyet)", Width = 195, Height = 34, Margin = new Padding(0, 0, 8, 0) };
            var btnTamEkle = new Button { Text = "Tam Profil Kaydet", Width = 165, Height = 34, Tag = "primary", Margin = new Padding(0, 0, 8, 0) };
            var btnGuncelle = new Button { Text = "Seçili Müşteriyi Güncelle", Width = 195, Height = 34, Margin = new Padding(0, 0, 8, 0) };
            var btnSil = new Button { Text = "Seçili Müşteriyi Sil", Width = 165, Height = 34, Margin = new Padding(0, 0, 8, 0) };
            var btnTemizle = new Button { Text = "Temizle", Width = 100, Height = 34 };

            btnBar.Controls.AddRange(new Control[] { btnHizliEkle, btnTamEkle, btnGuncelle, btnSil, btnTemizle });
            bottomCard.Controls.Add(btnBar);
            bottomCard.Controls.Add(formGrid);

            _dgv.CellClick += (s, e) =>
            {
                if (_dgv.CurrentRow == null || _dgv.CurrentRow.Index < 0) return;
                _txtAd.Text = _dgv.CurrentRow.Cells["Ad Soyad"].Value?.ToString() ?? string.Empty;
                _txtEhliyet.Text = _dgv.CurrentRow.Cells["Ehliyet No"].Value?.ToString() ?? string.Empty;
                if (DateTime.TryParse(_dgv.CurrentRow.Cells["Ehliyet Gecerlilik"].Value?.ToString(), out DateTime gec))
                    _dtEhliyetGecerlilik.Value = gec;
                _txtTelefon.Text = _dgv.CurrentRow.Cells["Telefon"].Value?.ToString() ?? string.Empty;
                _txtAdres.Text = _dgv.CurrentRow.Cells["Adres"].Value?.ToString() ?? string.Empty;
            };

            btnHizliEkle.Click += (s, e) =>
            {
                try
                {
                    var m = new Musteri(_txtAd.Text, _txtEhliyet.Text);
                    _musteriDeposu.MusteriEkle(m);
                    GirisKutulariniTemizle();
                    ListeyiYenile();
                }
                catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
            };

            btnTamEkle.Click += (s, e) =>
            {
                try
                {
                    var m = new Musteri(_txtAd.Text, _txtEhliyet.Text, _dtEhliyetGecerlilik.Value, _txtTelefon.Text, _txtAdres.Text);
                    _musteriDeposu.MusteriEkle(m);
                    GirisKutulariniTemizle();
                    ListeyiYenile();
                }
                catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
            };

            btnGuncelle.Click += (s, e) =>
            {
                if (_dgv.CurrentRow == null) return;
                try
                {
                    int id = Convert.ToInt32(_dgv.CurrentRow.Cells["ID"].Value);
                    var m = new Musteri(_txtAd.Text, _txtEhliyet.Text, _dtEhliyetGecerlilik.Value, _txtTelefon.Text, _txtAdres.Text) { MusteriId = id };
                    _musteriDeposu.MusteriGuncelle(m);
                    GirisKutulariniTemizle();
                    ListeyiYenile();
                }
                catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
            };

            btnSil.Click += (s, e) =>
            {
                if (_dgv.CurrentRow == null) return;
                try
                {
                    int id = Convert.ToInt32(_dgv.CurrentRow.Cells["ID"].Value);
                    _musteriDeposu.MusteriSil(id);
                    GirisKutulariniTemizle();
                    ListeyiYenile();
                }
                catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
            };

            btnTemizle.Click += (s, e) => GirisKutulariniTemizle();

            root.Controls.Add(topBar, 0, 0);
            root.Controls.Add(_dgv, 0, 1);
            root.Controls.Add(bottomCard, 0, 2);
            Controls.Add(root);

            TemaYardimcisi.FormuTemala(this);
            ListeyiYenile();
        }

        private static Label EtiketOlustur(string metin)
        {
            return new Label
            {
                Text = metin,
                Dock = DockStyle.Fill,
                ForeColor = TemaYardimcisi.TextMuted,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.BottomLeft
            };
        }

        private void GirisKutulariniTemizle()
        {
            _txtAd.Clear();
            _txtEhliyet.Clear();
            _dtEhliyetGecerlilik.Value = DateTime.Today.AddYears(3);
            _txtTelefon.Clear();
            _txtAdres.Clear();
        }

        private void ListeyiYenile()
        {
            _tumMusterilerTablo = _musteriDeposu.MusteriTablosuGetir();
            FiltreUygula();
        }

        private void FiltreUygula()
        {
            if (_tumMusterilerTablo == null) return;
            string q = (_txtArama.Text ?? string.Empty).Trim().Replace("'", "''");
            DataView dv = _tumMusterilerTablo.DefaultView;
            dv.RowFilter = string.IsNullOrEmpty(q)
                ? string.Empty
                : $"[Ad Soyad] LIKE '%{q}%' OR [Ehliyet No] LIKE '%{q}%'";
            _dgv.DataSource = dv;

            int toplam = _tumMusterilerTablo.Rows.Count;
            int gecerli = 0;
            foreach (DataRow r in _tumMusterilerTablo.Rows)
            {
                if (DateTime.TryParse(r["Ehliyet Gecerlilik"]?.ToString(), out DateTime d) && d.Date >= DateTime.Today)
                    gecerli++;
            }
            _lblOzet.Text = $"Toplam Müşteri: {toplam}   |   Geçerli Ehliyet: {gecerli}";
        }
    }
}

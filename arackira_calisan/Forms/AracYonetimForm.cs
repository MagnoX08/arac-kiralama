using System;
using System.Drawing;
using System.Windows.Forms;
using arackira.Data;
using arackira.Models;

namespace arackira.Forms
{
    public class AracYonetimForm : Form
    {
        private readonly AracDeposu _aracDeposu;
        private readonly DataGridView _dgv;
        private readonly ComboBox _cmbFiltreTur;
        private readonly CheckBox _chkSadeceMusait;
        private readonly TextBox _txtArama;
        private readonly CheckBox _chkTarihFiltre;
        private readonly DateTimePicker _dtFiltreAlis;
        private readonly DateTimePicker _dtFiltreIade;

        private readonly TextBox _txtPlaka;
        private readonly ComboBox _cmbTur;
        private readonly TextBox _txtMarka;
        private readonly NumericUpDown _numYil;
        private readonly NumericUpDown _numKapasite;
        private readonly NumericUpDown _numFiyat;
        private readonly DateTimePicker _dtSonBakim;
        private readonly Label _lblKapasite;

        public AracYonetimForm(AracDeposu aracDeposu)
        {
            _aracDeposu = aracDeposu;
            Text = "Araç Yönetimi";
            Size = new Size(1160, 680);
            MinimumSize = new Size(980, 580);
            StartPosition = FormStartPosition.CenterParent;
            Padding = new Padding(16);

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 165F));

            // Ust Filtre Bari
            var filterBar = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = TemaYardimcisi.BgCard,
                Padding = new Padding(10, 9, 10, 6),
                Margin = new Padding(0, 0, 0, 10),
                WrapContents = false
            };

            _cmbFiltreTur = new ComboBox { Width = 135, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(0, 2, 10, 0) };
            _cmbFiltreTur.Items.AddRange(new object[] { "Tüm Türler", "Otomobil", "Minibüs", "Kamyonet" });
            _cmbFiltreTur.SelectedIndex = 0;

            _txtArama = new TextBox { Width = 165, Margin = new Padding(0, 2, 12, 0) };
            _chkSadeceMusait = new CheckBox { Text = "Sadece Müsait", AutoSize = true, Margin = new Padding(0, 5, 12, 0) };
            _chkTarihFiltre = new CheckBox { Text = "Tarih:", AutoSize = true, Margin = new Padding(0, 5, 6, 0) };
            _dtFiltreAlis = new DateTimePicker { Width = 110, Format = DateTimePickerFormat.Short, Value = DateTime.Today, Margin = new Padding(0, 2, 6, 0) };
            _dtFiltreIade = new DateTimePicker { Width = 110, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(3), Margin = new Padding(0, 2, 12, 0) };
            var btnFiltrele = new Button { Text = "Filtrele / Ara", Width = 125, Height = 30, Tag = "primary" };
            btnFiltrele.Click += (s, e) => ListeyiYenile();

            filterBar.Controls.AddRange(new Control[]
            {
                _cmbFiltreTur, _txtArama, _chkSadeceMusait, _chkTarihFiltre, _dtFiltreAlis, _dtFiltreIade, btnFiltrele
            });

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
            _dgv.CellClick += Dgv_CellClick;
            _dgv.DataBindingComplete += Dgv_DataBindingComplete;

            // Alt Duzenleme Karti
            var bottomCard = new Panel { Dock = DockStyle.Fill, BackColor = TemaYardimcisi.BgCard, Padding = new Padding(14, 10, 14, 10) };

            var formGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 62,
                ColumnCount = 7,
                RowCount = 2
            };
            formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12F));
            formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13F));
            formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23F));
            formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F));
            formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F));
            formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F));
            formGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            formGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));

            _lblKapasite = EtiketOlustur("Motor (L)");
            formGrid.Controls.Add(EtiketOlustur("Plaka"), 0, 0);
            formGrid.Controls.Add(EtiketOlustur("Araç Türü"), 1, 0);
            formGrid.Controls.Add(EtiketOlustur("Marka / Model"), 2, 0);
            formGrid.Controls.Add(EtiketOlustur("Yıl"), 3, 0);
            formGrid.Controls.Add(_lblKapasite, 4, 0);
            formGrid.Controls.Add(EtiketOlustur("Günlük Fiyat (TL)"), 5, 0);
            formGrid.Controls.Add(EtiketOlustur("Son Bakım"), 6, 0);

            _txtPlaka = new TextBox { Dock = DockStyle.Fill, Margin = new Padding(0, 4, 8, 4) };
            _cmbTur = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(0, 4, 8, 4) };
            _cmbTur.Items.AddRange(new object[] { "Otomobil", "Minibüs", "Kamyonet" });
            _cmbTur.SelectedIndex = 0;
            _cmbTur.SelectedIndexChanged += (s, e) => KapasiteEtiketiniGuncelle();

            _txtMarka = new TextBox { Dock = DockStyle.Fill, Margin = new Padding(0, 4, 8, 4) };
            _numYil = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 1995, Maximum = 2030, Value = 2023, Margin = new Padding(0, 4, 8, 4) };
            _numKapasite = new NumericUpDown { Dock = DockStyle.Fill, DecimalPlaces = 2, Increment = 0.10m, Minimum = 0.80m, Maximum = 2.50m, Value = 1.10m, Margin = new Padding(0, 4, 8, 4) };
            _numFiyat = new NumericUpDown { Dock = DockStyle.Fill, DecimalPlaces = 2, Minimum = 100m, Maximum = 50000m, Value = 1500m, Margin = new Padding(0, 4, 8, 4) };
            _dtSonBakim = new DateTimePicker { Dock = DockStyle.Fill, Format = DateTimePickerFormat.Short, Margin = new Padding(0, 3, 0, 4) };

            formGrid.Controls.Add(_txtPlaka, 0, 1);
            formGrid.Controls.Add(_cmbTur, 1, 1);
            formGrid.Controls.Add(_txtMarka, 2, 1);
            formGrid.Controls.Add(_numYil, 3, 1);
            formGrid.Controls.Add(_numKapasite, 4, 1);
            formGrid.Controls.Add(_numFiyat, 5, 1);
            formGrid.Controls.Add(_dtSonBakim, 6, 1);

            var btnBar = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 70,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(0, 4, 0, 0)
            };

            var btnEkle = new Button { Text = "Yeni Araç Ekle", Width = 145, Height = 34, Tag = "primary", Margin = new Padding(0, 0, 8, 4) };
            var btnGuncelle = new Button { Text = "Seçili Aracı Güncelle", Width = 175, Height = 34, Margin = new Padding(0, 0, 8, 4) };
            var btnSil = new Button { Text = "Müsait Aracı Sil", Width = 145, Height = 34, Margin = new Padding(0, 0, 8, 4) };
            var btnBakimaGonder = new Button { Text = "Bakıma Gönder", Width = 145, Height = 34, Margin = new Padding(0, 0, 8, 4) };
            var btnBakimdanCikar = new Button { Text = "Bakımdan Çıkar", Width = 145, Height = 34, Margin = new Padding(0, 0, 12, 4) };

            var lblRenkBilgi = new Label
            {
                Text = "Turuncu: Bakım gecikti  |  Kırmızı: Bakımda  |  Otomobil: Motor (L)  •  Minibüs: Koltuk  •  Kamyonet: kg",
                AutoSize = true,
                ForeColor = TemaYardimcisi.Accent,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
                Margin = new Padding(0, 4, 0, 0)
            };

            btnEkle.Click += BtnEkle_Click;
            btnGuncelle.Click += BtnGuncelle_Click;
            btnSil.Click += BtnSil_Click;
            btnBakimaGonder.Click += BtnBakimaGonder_Click;
            btnBakimdanCikar.Click += BtnBakimdanCikar_Click;

            btnBar.Controls.AddRange(new Control[] { btnEkle, btnGuncelle, btnSil, btnBakimaGonder, btnBakimdanCikar, lblRenkBilgi });
            bottomCard.Controls.Add(btnBar);
            bottomCard.Controls.Add(formGrid);

            root.Controls.Add(filterBar, 0, 0);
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

        private void KapasiteEtiketiniGuncelle()
        {
            switch (_cmbTur.SelectedIndex)
            {
                case 0:
                    _lblKapasite.Text = "Motor (L)";
                    _numKapasite.Minimum = 0.80m;
                    _numKapasite.Maximum = 2.50m;
                    _numKapasite.DecimalPlaces = 2;
                    _numKapasite.Increment = 0.10m;
                    if (_numKapasite.Value < 0.80m || _numKapasite.Value > 2.50m) _numKapasite.Value = 1.10m;
                    break;
                case 1:
                    _lblKapasite.Text = "Yolcu (Koltuk)";
                    _numKapasite.Minimum = 5m;
                    _numKapasite.Maximum = 25m;
                    _numKapasite.DecimalPlaces = 0;
                    _numKapasite.Increment = 1m;
                    if (_numKapasite.Value < 5m || _numKapasite.Value > 25m) _numKapasite.Value = 15m;
                    break;
                default:
                    _lblKapasite.Text = "Yük (kg)";
                    _numKapasite.Minimum = 500m;
                    _numKapasite.Maximum = 7500m;
                    _numKapasite.DecimalPlaces = 0;
                    _numKapasite.Increment = 50m;
                    if (_numKapasite.Value < 500m || _numKapasite.Value > 7500m) _numKapasite.Value = 2500m;
                    break;
            }
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (_dgv.CurrentRow == null || _dgv.CurrentRow.Index < 0) return;
            _txtPlaka.Text = _dgv.CurrentRow.Cells["Plaka"].Value?.ToString() ?? string.Empty;
            string tur = _dgv.CurrentRow.Cells["Tur"].Value?.ToString() ?? "Otomobil";
            _cmbTur.SelectedIndex = tur == "Otomobil" ? 0 : (tur == "Minibus" ? 1 : 2);
            _txtMarka.Text = _dgv.CurrentRow.Cells["Marka Model"].Value?.ToString() ?? string.Empty;
            if (int.TryParse(_dgv.CurrentRow.Cells["Yil"].Value?.ToString(), out int yil)) _numYil.Value = yil;
            if (decimal.TryParse(_dgv.CurrentRow.Cells["Kapasite"].Value?.ToString(), out decimal kap)) _numKapasite.Value = Math.Max(_numKapasite.Minimum, Math.Min(_numKapasite.Maximum, kap));
            if (decimal.TryParse(_dgv.CurrentRow.Cells["Baz Gunluk Fiyat"].Value?.ToString(), out decimal fiyat)) _numFiyat.Value = Math.Max(_numFiyat.Minimum, Math.Min(_numFiyat.Maximum, fiyat));
            if (DateTime.TryParse(_dgv.CurrentRow.Cells["Son Bakim"].Value?.ToString(), out DateTime bakim)) _dtSonBakim.Value = bakim;
        }

        private void Dgv_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (_dgv.Columns.Contains("Kapasite"))
                _dgv.Columns["Kapasite"].Visible = false;
            if (_dgv.Columns.Contains("Bakim Gecikti"))
                _dgv.Columns["Bakim Gecikti"].Visible = false;

            foreach (DataGridViewRow row in _dgv.Rows)
            {
                string durum = row.Cells["Durum"].Value?.ToString();
                bool bakimGecikti = row.Cells["Bakim Gecikti"].Value != DBNull.Value && Convert.ToBoolean(row.Cells["Bakim Gecikti"].Value);

                if (durum == "Bakimda")
                    row.DefaultCellStyle.BackColor = TemaYardimcisi.BakimRowBg;
                else if (bakimGecikti)
                    row.DefaultCellStyle.BackColor = TemaYardimcisi.WarnRowBg;
            }
        }

        private Arac FormdanAracOlustur()
        {
            int tur = _cmbTur.SelectedIndex + 1;
            switch (tur)
            {
                case 1:
                    return new Otomobil(_txtPlaka.Text, _txtMarka.Text, (int)_numYil.Value, _numKapasite.Value, _numFiyat.Value, _dtSonBakim.Value);
                case 2:
                    return new Minibus(_txtPlaka.Text, _txtMarka.Text, (int)_numYil.Value, (int)_numKapasite.Value, _numFiyat.Value, _dtSonBakim.Value);
                default:
                    return new Kamyonet(_txtPlaka.Text, _txtMarka.Text, (int)_numYil.Value, _numKapasite.Value, _numFiyat.Value, _dtSonBakim.Value);
            }
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                Arac yeni = FormdanAracOlustur();
                _aracDeposu.AracEkle(yeni);
                ListeyiYenile();
                MessageBox.Show("Araç başarıyla eklendi.");
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (_dgv.CurrentRow == null) return;
            try
            {
                int id = Convert.ToInt32(_dgv.CurrentRow.Cells["ID"].Value);
                Arac guncel = FormdanAracOlustur();
                guncel.AracId = id;
                _aracDeposu.AracGuncelle(guncel);
                ListeyiYenile();
                MessageBox.Show("Araç güncellendi.");
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (_dgv.CurrentRow == null) return;
            try
            {
                int id = Convert.ToInt32(_dgv.CurrentRow.Cells["ID"].Value);
                _aracDeposu.AracSil(id);
                ListeyiYenile();
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void BtnBakimaGonder_Click(object sender, EventArgs e)
        {
            if (_dgv.CurrentRow == null) return;
            try
            {
                int id = Convert.ToInt32(_dgv.CurrentRow.Cells["ID"].Value);
                _aracDeposu.BakimaGonder(id, "Periyodik servis ve genel kontrol", 1250m);
                ListeyiYenile();
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void BtnBakimdanCikar_Click(object sender, EventArgs e)
        {
            if (_dgv.CurrentRow == null) return;
            try
            {
                int id = Convert.ToInt32(_dgv.CurrentRow.Cells["ID"].Value);
                _aracDeposu.BakimdanCikar(id);
                ListeyiYenile();
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void ListeyiYenile()
        {
            DateTime? alis = _chkTarihFiltre.Checked ? _dtFiltreAlis.Value.Date : (DateTime?)null;
            DateTime? iade = _chkTarihFiltre.Checked ? _dtFiltreIade.Value.Date : (DateTime?)null;
            _dgv.DataSource = _aracDeposu.AracTablosuGetir(
                _cmbFiltreTur.SelectedIndex,
                _chkSadeceMusait.Checked,
                _txtArama.Text,
                alis,
                iade);
        }
    }
}

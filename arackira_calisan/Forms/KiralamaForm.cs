using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using arackira.Data;
using arackira.Models;
using arackira.Services;

namespace arackira.Forms
{
    public class KiralamaForm : Form
    {
        private readonly AracDeposu _aracDeposu;
        private readonly MusteriDeposu _musteriDeposu;
        private readonly KiralamaDeposu _kiralamaDeposu;
        private readonly OturumBilgisi _oturum;
        private readonly Musteri _bagliMusteri;

        private readonly ComboBox _cmbMusteri;
        private readonly ComboBox _cmbArac;
        private readonly DateTimePicker _dtAlis;
        private readonly DateTimePicker _dtIade;
        private readonly ComboBox _cmbOdeme;
        private readonly Label _lblCokSekilliFiyat;
        private readonly DataGridView _dgvKiralamalarim;

        public KiralamaForm(
            AracDeposu aracDeposu,
            MusteriDeposu musteriDeposu,
            KiralamaDeposu kiralamaDeposu,
            OturumBilgisi oturum = null)
        {
            _aracDeposu = aracDeposu;
            _musteriDeposu = musteriDeposu;
            _kiralamaDeposu = kiralamaDeposu;
            _oturum = oturum ?? OturumBaglami.AktifMasaustuOturumu;

            bool musteriModu = _oturum != null && _oturum.Rol == KullaniciRolu.Musteri && _oturum.BagliMusteriId.HasValue;
            if (musteriModu)
                _bagliMusteri = _musteriDeposu.MusteriIdyeGoreGetir(_oturum.BagliMusteriId.Value);

            Text = musteriModu ? "Müşteri Paneli & Kiralama" : "Yeni Kiralama Oluştur";
            Size = new Size(760, musteriModu ? 640 : 450);
            MinimumSize = new Size(680, 440);
            StartPosition = FormStartPosition.CenterParent;
            Padding = new Padding(18);

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = musteriModu ? 3 : 1
            };
            if (musteriModu)
            {
                root.RowStyles.Add(new RowStyle(SizeType.Absolute, 86F));
                root.RowStyles.Add(new RowStyle(SizeType.Absolute, 278F));
                root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            }
            else
            {
                root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            }

            if (musteriModu && _bagliMusteri != null)
            {
                bool ehliyetGecerli = _bagliMusteri.EhliyetGecerliMi(DateTime.Today);
                var banner = new Panel
                {
                    Dock = DockStyle.Fill,
                    BackColor = TemaYardimcisi.BgCard,
                    Padding = new Padding(14, 10, 14, 10),
                    Margin = new Padding(0, 0, 0, 10)
                };

                var lblHosgeldin = new Label
                {
                    Text = $"Hoş geldin, {_bagliMusteri.AdSoyad} ({_bagliMusteri.EhliyetNo})",
                    Location = new Point(14, 10),
                    AutoSize = true,
                    ForeColor = TemaYardimcisi.Accent,
                    Font = new Font("Segoe UI", 12F, FontStyle.Bold)
                };

                var lblEhliyet = new Label
                {
                    Text = ehliyetGecerli
                        ? $"Ehliyet Geçerli (Bitiş: {_bagliMusteri.EhliyetGecerlilik:yyyy-MM-dd}) • Resmi sürücü belgesi servisi bağlı değil (yerel kayıt doğrulaması)"
                        : $"UYARI: Ehliyet süresi dolmuş ({_bagliMusteri.EhliyetGecerlilik:yyyy-MM-dd})! Resmi sürücü belgesi servisi bağlı değil (yerel kayıt doğrulaması).",
                    Location = new Point(14, 40),
                    Size = new Size(560, 32),
                    ForeColor = ehliyetGecerli ? TemaYardimcisi.OkColor : TemaYardimcisi.ErrColor,
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
                };

                var btnParola = new Button
                {
                    Text = "Parola Değiştir",
                    Location = new Point(580, 18),
                    Width = 125,
                    Height = 36
                };
                btnParola.Click += (s, e) => ParolaDegistirDialogAc();

                banner.Controls.AddRange(new Control[] { lblHosgeldin, lblEhliyet, btnParola });
                root.Controls.Add(banner, 0, 0);
            }

            var card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = TemaYardimcisi.BgCard,
                Padding = new Padding(18),
                Margin = new Padding(0, 0, 0, musteriModu ? 10 : 0)
            };

            var grid = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 205,
                ColumnCount = 2,
                RowCount = 5
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            for (int i = 0; i < 5; i++) grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));

            _cmbMusteri = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(0, 5, 0, 5) };

            var dateFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, Margin = new Padding(0, 4, 0, 4) };
            _dtAlis = new DateTimePicker { Width = 175, Format = DateTimePickerFormat.Short, Value = DateTime.Today, Margin = new Padding(0, 2, 16, 0) };
            _dtIade = new DateTimePicker { Width = 175, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(3), Margin = new Padding(0, 2, 0, 0) };
            dateFlow.Controls.Add(_dtAlis);
            dateFlow.Controls.Add(_dtIade);

            _cmbArac = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(0, 5, 0, 5) };
            _cmbOdeme = new ComboBox { Width = 220, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(0, 5, 0, 5) };
            _cmbOdeme.Items.AddRange(new object[] { "Nakit", "Kredi Karti", "Havale/EFT" });
            _cmbOdeme.SelectedIndex = 0;

            _lblCokSekilliFiyat = new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = TemaYardimcisi.Accent,
                Text = "Toplam Tutar: -",
                TextAlign = ContentAlignment.MiddleLeft
            };

            grid.Controls.Add(Etiket("Müşteri:"), 0, 0);
            if (musteriModu && _bagliMusteri != null)
            {
                _cmbMusteri.Visible = false;
                _cmbMusteri.Enabled = false;
                grid.Controls.Add(new Label
                {
                    Text = $"{_bagliMusteri.AdSoyad} ({_bagliMusteri.EhliyetNo}) — Kilitli Oturum",
                    Dock = DockStyle.Fill,
                    ForeColor = TemaYardimcisi.TextMain,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleLeft
                }, 1, 0);
            }
            else
            {
                grid.Controls.Add(_cmbMusteri, 1, 0);
            }

            grid.Controls.Add(Etiket("Alış / İade Tarihi:"), 0, 1);
            grid.Controls.Add(dateFlow, 1, 1);
            grid.Controls.Add(Etiket("Müsait Araç:"), 0, 2);
            grid.Controls.Add(_cmbArac, 1, 2);
            grid.Controls.Add(Etiket("Ödeme Yöntemi:"), 0, 3);
            grid.Controls.Add(_cmbOdeme, 1, 3);
            grid.Controls.Add(Etiket("Ücret Özeti:"), 0, 4);
            grid.Controls.Add(_lblCokSekilliFiyat, 1, 4);

            var btnBar = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 44,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(0, 4, 0, 0)
            };

            var btnKirala = new Button { Text = "Kiralamayı Onayla", Width = 200, Height = 36, Tag = "primary" };
            var btnHesapla = new Button { Text = "Müsait Araçları Getir & Hesapla", Width = 240, Height = 36, Margin = new Padding(0, 0, 12, 0) };

            btnHesapla.Click += (s, e) => { MusaitAraclariYukle(); FiyatOnizle(); };
            _cmbArac.SelectedIndexChanged += (s, e) => FiyatOnizle();
            _dtAlis.ValueChanged += (s, e) => FiyatOnizle();
            _dtIade.ValueChanged += (s, e) => FiyatOnizle();
            btnKirala.Click += BtnKirala_Click;

            btnBar.Controls.Add(btnKirala);
            btnBar.Controls.Add(btnHesapla);
            card.Controls.Add(btnBar);
            card.Controls.Add(grid);
            root.Controls.Add(card, 0, musteriModu ? 1 : 0);

            if (musteriModu && _bagliMusteri != null)
            {
                var gecmisCard = new Panel { Dock = DockStyle.Fill, BackColor = TemaYardimcisi.BgCard, Padding = new Padding(12) };
                var lblGecmis = new Label
                {
                    Text = "Kiralamalarım",
                    Dock = DockStyle.Top,
                    Height = 24,
                    ForeColor = TemaYardimcisi.Accent,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold)
                };
                _dgvKiralamalarim = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                };
                gecmisCard.Controls.Add(_dgvKiralamalarim);
                gecmisCard.Controls.Add(lblGecmis);
                root.Controls.Add(gecmisCard, 0, 2);
            }

            Controls.Add(root);
            TemaYardimcisi.FormuTemala(this);
            _lblCokSekilliFiyat.ForeColor = TemaYardimcisi.Accent;

            if (!musteriModu)
                _cmbMusteri.DataSource = _musteriDeposu.TumMusterileriGetir();
            else
                KiralamalarimiYenile();

            MusaitAraclariYukle();
            FiyatOnizle();
        }

        private static Label Etiket(string text) => new Label
        {
            Text = text,
            Dock = DockStyle.Fill,
            ForeColor = TemaYardimcisi.TextMuted,
            TextAlign = ContentAlignment.MiddleLeft
        };

        private void KiralamalarimiYenile()
        {
            if (_dgvKiralamalarim != null && _bagliMusteri != null)
                _dgvKiralamalarim.DataSource = _kiralamaDeposu.MusteriKiralamalariniGetir(_bagliMusteri.MusteriId);
        }

        private void MusaitAraclariYukle()
        {
            List<Arac> musaitler = _aracDeposu.TumAraclariGetir(0, true, _dtAlis.Value, _dtIade.Value);
            _cmbArac.DataSource = musaitler;
        }

        private void FiyatOnizle()
        {
            if (_dtIade.Value.Date <= _dtAlis.Value.Date)
            {
                _lblCokSekilliFiyat.Text = "Uyarı: İade tarihi alış tarihinden en az 1 gün sonra olmalıdır.";
                return;
            }

            if (!(_cmbArac.SelectedItem is Arac seciliArac))
            {
                _lblCokSekilliFiyat.Text = "Seçili tarihlerde müsait araç bulunamadı.";
                return;
            }

            int gun = (int)(_dtIade.Value.Date - _dtAlis.Value.Date).TotalDays;
            decimal toplam = seciliArac.UcretHesapla(gun);
            _lblCokSekilliFiyat.Text = $"{seciliArac.TurAdi()} | {gun} gün | Günlük: {seciliArac.GunlukTemelUcret():N2} TL | Toplam: {toplam:N2} TL";
        }

        private void BtnKirala_Click(object sender, EventArgs e)
        {
            try
            {
                Musteri musteri = _bagliMusteri ?? (_cmbMusteri.SelectedItem as Musteri);
                var arac = _cmbArac.SelectedItem as Arac;
                if (musteri == null || arac == null)
                    throw new InvalidOperationException("Müşteri ve araç seçilmelidir.");

                bool cakisma = _kiralamaDeposu.TarihCakismasiVarMi(arac.AracId, _dtAlis.Value, _dtIade.Value);
                var kiralama = new Kiralama(musteri, arac, _dtAlis.Value, _dtIade.Value, cakisma);
                int yeniId = _kiralamaDeposu.KiralamaOlustur(kiralama, _cmbOdeme.SelectedItem.ToString(), _oturum, "Masaustu");

                MessageBox.Show($"Kiralama #{yeniId} başarıyla oluşturuldu. Tutar: {kiralama.HesaplananTemelTutar}");
                if (_bagliMusteri != null)
                {
                    KiralamalarimiYenile();
                    MusaitAraclariYukle();
                }
                else
                {
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kiralama Engellendi: " + ex.Message);
            }
        }

        private void ParolaDegistirDialogAc()
        {
            if (_bagliMusteri == null) return;
            using (var dlg = new Form
            {
                Text = "Kişisel Parola Güncelle",
                Size = new Size(380, 240),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false
            })
            {
                var lbl1 = new Label { Text = "Mevcut Parola:", Location = new Point(20, 20), AutoSize = true };
                var txt1 = new TextBox { Location = new Point(20, 44), Width = 320, UseSystemPasswordChar = true };
                var lbl2 = new Label { Text = "Yeni Parola (En az 6 karakter):", Location = new Point(20, 82), AutoSize = true };
                var txt2 = new TextBox { Location = new Point(20, 106), Width = 320, UseSystemPasswordChar = true };
                var btn = new Button { Text = "Parolayı Güncelle", Location = new Point(180, 148), Width = 160, Height = 34, Tag = "primary" };

                btn.Click += (s, e) =>
                {
                    try
                    {
                        _musteriDeposu.MusteriSifreGuncelle(_bagliMusteri.MusteriId, txt1.Text, txt2.Text, _oturum, "Masaustu");
                        MessageBox.Show("Parolanız güncellendi.");
                        dlg.Close();
                    }
                    catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
                };

                dlg.Controls.AddRange(new Control[] { lbl1, txt1, lbl2, txt2, btn });
                TemaYardimcisi.FormuTemala(dlg);
                dlg.ShowDialog(this);
            }
        }
    }
}

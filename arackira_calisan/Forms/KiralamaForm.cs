using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using arackira.Data;
using arackira.Models;

namespace arackira.Forms
{
    public class KiralamaForm : Form
    {
        private readonly AracDeposu _aracDeposu;
        private readonly MusteriDeposu _musteriDeposu;
        private readonly KiralamaDeposu _kiralamaDeposu;

        private readonly ComboBox _cmbMusteri;
        private readonly ComboBox _cmbArac;
        private readonly DateTimePicker _dtAlis;
        private readonly DateTimePicker _dtIade;
        private readonly ComboBox _cmbOdeme;
        private readonly Label _lblCokSekilliFiyat;

        public KiralamaForm(AracDeposu aracDeposu, MusteriDeposu musteriDeposu, KiralamaDeposu kiralamaDeposu)
        {
            _aracDeposu = aracDeposu;
            _musteriDeposu = musteriDeposu;
            _kiralamaDeposu = kiralamaDeposu;

            Text = "Yeni Kiralama Olustur";
            Size = new Size(640, 420);
            StartPosition = FormStartPosition.CenterParent;

            _cmbMusteri = new ComboBox { Location = new Point(180, 30), Width = 380, DropDownStyle = ComboBoxStyle.DropDownList };
            _dtAlis = new DateTimePicker { Location = new Point(180, 75), Width = 170, Format = DateTimePickerFormat.Short, Value = DateTime.Today };
            _dtIade = new DateTimePicker { Location = new Point(390, 75), Width = 170, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(3) };
            _cmbArac = new ComboBox { Location = new Point(180, 120), Width = 380, DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbOdeme = new ComboBox { Location = new Point(180, 165), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbOdeme.Items.AddRange(new object[] { "Nakit", "Kredi Karti", "Havale/EFT" });
            _cmbOdeme.SelectedIndex = 0;

            _lblCokSekilliFiyat = new Label
            {
                Location = new Point(30, 215),
                Size = new Size(550, 50),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Text = "Toplam Tutar: -"
            };

            var btnHesapla = new Button { Text = "Musait Araclari Getir & Hesapla", Location = new Point(30, 280), Width = 240, Height = 40 };
            var btnKirala = new Button { Text = "Kiralamayi Onayla", Location = new Point(290, 280), Width = 240, Height = 40 };

            btnHesapla.Click += (s, e) =>
            {
                MusaitAraclariYukle();
                FiyatOnizle();
            };

            _cmbArac.SelectedIndexChanged += (s, e) => FiyatOnizle();
            btnKirala.Click += BtnKirala_Click;

            Controls.Add(new Label { Text = "Musteri:", Location = new Point(30, 33), AutoSize = true });
            Controls.Add(new Label { Text = "Alis / Iade:", Location = new Point(30, 78), AutoSize = true });
            Controls.Add(new Label { Text = "Musait Arac:", Location = new Point(30, 123), AutoSize = true });
            Controls.Add(new Label { Text = "Odeme Yontemi:", Location = new Point(30, 168), AutoSize = true });
            Controls.AddRange(new Control[] { _cmbMusteri, _dtAlis, _dtIade, _cmbArac, _cmbOdeme, _lblCokSekilliFiyat, btnHesapla, btnKirala });

            _cmbMusteri.DataSource = _musteriDeposu.TumMusterileriGetir();
            MusaitAraclariYukle();
            FiyatOnizle();
        }

        private void MusaitAraclariYukle()
        {
            List<Arac> musaitler = _aracDeposu.TumAraclariGetir(0, true, _dtAlis.Value, _dtIade.Value);
            _cmbArac.DataSource = musaitler;
        }

        private void FiyatOnizle()
        {
            if (!(_cmbArac.SelectedItem is Arac seciliArac))
            {
                _lblCokSekilliFiyat.Text = "Secili tarihlerde musait arac bulunamadi.";
                return;
            }

            int gun = Math.Max(1, (int)(_dtIade.Value.Date - _dtAlis.Value.Date).TotalDays);
            decimal toplam = seciliArac.UcretHesapla(gun);
            _lblCokSekilliFiyat.Text = $"{seciliArac.TurAdi()} | {gun} gun | Gunluk: {seciliArac.GunlukTemelUcret():N2} TL | Toplam: {toplam:N2} TL";
        }

        private void BtnKirala_Click(object sender, EventArgs e)
        {
            try
            {
                var musteri = _cmbMusteri.SelectedItem as Musteri;
                var arac = _cmbArac.SelectedItem as Arac;
                if (musteri == null || arac == null)
                    throw new InvalidOperationException("Musteri ve arac secilmelidir.");

                bool cakisma = _kiralamaDeposu.TarihCakismasiVarMi(arac.AracId, _dtAlis.Value, _dtIade.Value);
                var kiralama = new Kiralama(musteri, arac, _dtAlis.Value, _dtIade.Value, cakisma);
                int yeniId = _kiralamaDeposu.KiralamaOlustur(kiralama, _cmbOdeme.SelectedItem.ToString());

                MessageBox.Show($"Kiralama #{yeniId} basariyla olusturuldu. Tutar: {kiralama.HesaplananTemelTutar}");
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kiralama Engellendi: " + ex.Message);
            }
        }
    }
}

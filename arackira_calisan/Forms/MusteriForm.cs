using System;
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
        private readonly TextBox _txtAd;
        private readonly TextBox _txtEhliyet;
        private readonly DateTimePicker _dtEhliyetGecerlilik;
        private readonly TextBox _txtTelefon;
        private readonly TextBox _txtAdres;

        public MusteriForm(MusteriDeposu musteriDeposu)
        {
            _musteriDeposu = musteriDeposu;
            Text = "Musteri Yonetimi";
            Size = new Size(920, 540);
            StartPosition = FormStartPosition.CenterParent;

            _dgv = new DataGridView
            {
                Location = new Point(20, 20),
                Size = new Size(860, 280),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            _txtAd = new TextBox { Location = new Point(20, 330), Width = 170 };
            _txtEhliyet = new TextBox { Location = new Point(200, 330), Width = 120 };
            _dtEhliyetGecerlilik = new DateTimePicker { Location = new Point(330, 330), Width = 130, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddYears(3) };
            _txtTelefon = new TextBox { Location = new Point(470, 330), Width = 130 };
            _txtAdres = new TextBox { Location = new Point(610, 330), Width = 270 };

            var btnHizliEkle = new Button { Text = "Hizli Kayit (Ad + Ehliyet)", Location = new Point(20, 380), Width = 190, Height = 35 };
            var btnTamEkle = new Button { Text = "Tam Profil Kaydet", Location = new Point(220, 380), Width = 170, Height = 35 };
            var btnGuncelle = new Button { Text = "Secili Musteriyi Guncelle", Location = new Point(400, 380), Width = 190, Height = 35 };

            btnHizliEkle.Click += (s, e) =>
            {
                try
                {
                    var m = new Musteri(_txtAd.Text, _txtEhliyet.Text);
                    _musteriDeposu.MusteriEkle(m);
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
                    ListeyiYenile();
                }
                catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
            };

            Controls.AddRange(new Control[]
            {
                _dgv, _txtAd, _txtEhliyet, _dtEhliyetGecerlilik, _txtTelefon, _txtAdres,
                btnHizliEkle, btnTamEkle, btnGuncelle
            });

            ListeyiYenile();
        }

        private void ListeyiYenile()
        {
            _dgv.DataSource = _musteriDeposu.MusteriTablosuGetir();
        }
    }
}

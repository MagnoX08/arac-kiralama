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
        private readonly TextBox _txtPlaka;
        private readonly ComboBox _cmbTur;
        private readonly TextBox _txtMarka;
        private readonly NumericUpDown _numYil;
        private readonly NumericUpDown _numKapasite;
        private readonly NumericUpDown _numFiyat;
        private readonly DateTimePicker _dtSonBakim;

        public AracYonetimForm(AracDeposu aracDeposu)
        {
            _aracDeposu = aracDeposu;
            Text = "Arac Yonetimi";
            Size = new Size(1050, 620);
            StartPosition = FormStartPosition.CenterParent;

            _cmbFiltreTur = new ComboBox { Location = new Point(20, 15), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbFiltreTur.Items.AddRange(new object[] { "Tum Turler", "Otomobil", "Minibus", "Kamyonet" });
            _cmbFiltreTur.SelectedIndex = 0;

            _chkSadeceMusait = new CheckBox { Text = "Sadece Musait Araclar", Location = new Point(190, 17), AutoSize = true };
            var btnFiltrele = new Button { Text = "Filtrele", Location = new Point(360, 14), Width = 90 };
            btnFiltrele.Click += (s, e) => ListeyiYenile();

            _dgv = new DataGridView
            {
                Location = new Point(20, 50),
                Size = new Size(990, 310),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            _txtPlaka = new TextBox { Location = new Point(20, 400), Width = 110 };
            _cmbTur = new ComboBox { Location = new Point(140, 400), Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbTur.Items.AddRange(new object[] { "Otomobil", "Minibus", "Kamyonet" });
            _cmbTur.SelectedIndex = 0;

            _txtMarka = new TextBox { Location = new Point(270, 400), Width = 170 };
            _numYil = new NumericUpDown { Location = new Point(450, 400), Width = 80, Minimum = 1995, Maximum = 2030, Value = 2023 };
            _numKapasite = new NumericUpDown { Location = new Point(540, 400), Width = 100, DecimalPlaces = 2, Minimum = 0.8m, Maximum = 7500m, Value = 1.0m };
            _numFiyat = new NumericUpDown { Location = new Point(650, 400), Width = 110, DecimalPlaces = 2, Minimum = 100m, Maximum = 50000m, Value = 1500m };
            _dtSonBakim = new DateTimePicker { Location = new Point(770, 400), Width = 130, Format = DateTimePickerFormat.Short };

            var btnEkle = new Button { Text = "Yeni Arac Ekle", Location = new Point(20, 445), Width = 140, Height = 35 };
            var btnGuncelle = new Button { Text = "Secili Araci Guncelle", Location = new Point(170, 445), Width = 160, Height = 35 };
            var btnSil = new Button { Text = "Musait Araci Sil", Location = new Point(340, 445), Width = 140, Height = 35 };
            var btnBakimaGonder = new Button { Text = "Bakima Gonder", Location = new Point(500, 445), Width = 140, Height = 35 };
            var btnBakimdanCikar = new Button { Text = "Bakimdan Cikar", Location = new Point(650, 445), Width = 140, Height = 35 };

            btnEkle.Click += BtnEkle_Click;
            btnGuncelle.Click += BtnGuncelle_Click;
            btnSil.Click += BtnSil_Click;
            btnBakimaGonder.Click += BtnBakimaGonder_Click;
            btnBakimdanCikar.Click += BtnBakimdanCikar_Click;

            Controls.AddRange(new Control[]
            {
                _cmbFiltreTur, _chkSadeceMusait, btnFiltrele, _dgv,
                _txtPlaka, _cmbTur, _txtMarka, _numYil, _numKapasite, _numFiyat, _dtSonBakim,
                btnEkle, btnGuncelle, btnSil, btnBakimaGonder, btnBakimdanCikar
            });

            ListeyiYenile();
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
                MessageBox.Show("Arac basariyla eklendi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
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
                MessageBox.Show("Arac guncellendi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (_dgv.CurrentRow == null) return;
            int id = Convert.ToInt32(_dgv.CurrentRow.Cells["ID"].Value);
            _aracDeposu.AracSil(id);
            ListeyiYenile();
        }

        private void BtnBakimaGonder_Click(object sender, EventArgs e)
        {
            if (_dgv.CurrentRow == null) return;
            int id = Convert.ToInt32(_dgv.CurrentRow.Cells["ID"].Value);
            _aracDeposu.BakimaGonder(id, "Periyodik bakim kaydi", 1250m);
            ListeyiYenile();
        }

        private void BtnBakimdanCikar_Click(object sender, EventArgs e)
        {
            if (_dgv.CurrentRow == null) return;
            int id = Convert.ToInt32(_dgv.CurrentRow.Cells["ID"].Value);
            _aracDeposu.BakimdanCikar(id);
            ListeyiYenile();
        }

        private void ListeyiYenile()
        {
            _dgv.DataSource = _aracDeposu.AracTablosuGetir(_cmbFiltreTur.SelectedIndex, _chkSadeceMusait.Checked);
        }
    }
}

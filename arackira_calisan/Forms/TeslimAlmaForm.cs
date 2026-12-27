using System;
using System.Drawing;
using System.Windows.Forms;
using arackira.Data;
using arackira.Models;

namespace arackira.Forms
{
    public class TeslimAlmaForm : Form
    {
        private readonly KiralamaDeposu _kiralamaDeposu;
        private readonly DataGridView _dgv;
        private readonly DateTimePicker _dtGercekIade;
        private readonly NumericUpDown _numHasarYakitEkUcret;
        private readonly TextBox _txtNot;

        public TeslimAlmaForm(KiralamaDeposu kiralamaDeposu)
        {
            _kiralamaDeposu = kiralamaDeposu;
            Text = "Arac Teslim Alma & Kiralama Kapanisi";
            Size = new Size(920, 520);
            StartPosition = FormStartPosition.CenterParent;

            _dgv = new DataGridView
            {
                Location = new Point(20, 20),
                Size = new Size(860, 270),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            _dtGercekIade = new DateTimePicker { Location = new Point(160, 315), Width = 140, Format = DateTimePickerFormat.Short, Value = DateTime.Today };
            _numHasarYakitEkUcret = new NumericUpDown { Location = new Point(450, 315), Width = 120, DecimalPlaces = 2, Minimum = 0, Maximum = 100000 };
            _txtNot = new TextBox { Location = new Point(160, 355), Width = 720 };

            var btnTeslim = new Button { Text = "Teslim Al ve Kaydı Kapat (Logla)", Location = new Point(20, 405), Width = 260, Height = 40, Tag = "primary" };
            btnTeslim.Click += BtnTeslim_Click;

            Controls.Add(new Label { Text = "Gerçek İade Tarihi:", Location = new Point(20, 318), AutoSize = true });
            Controls.Add(new Label { Text = "Yakıt/Hasar Ek (TL):", Location = new Point(320, 318), AutoSize = true });
            Controls.Add(new Label { Text = "Yakıt / Hasar Notu:", Location = new Point(20, 358), AutoSize = true });
            Controls.AddRange(new Control[] { _dgv, _dtGercekIade, _numHasarYakitEkUcret, _txtNot, btnTeslim });

            TemaYardimcisi.FormuTemala(this);
            ListeyiYenile();
        }

        private void BtnTeslim_Click(object sender, EventArgs e)
        {
            if (_dgv.CurrentRow == null) return;
            try
            {
                int kiralamaId = Convert.ToInt32(_dgv.CurrentRow.Cells["Kiralama ID"].Value);
                int aracId = Convert.ToInt32(_dgv.CurrentRow.Cells["Arac ID"].Value);
                DateTime planlanan = Convert.ToDateTime(_dgv.CurrentRow.Cells["Planlanan Iade"].Value).Date;
                decimal gunlukBaz = Convert.ToDecimal(_dgv.CurrentRow.Cells["Baz Gunluk Fiyat"].Value);

                int gecikmeGunSayisi = Math.Max(0, (int)(_dtGercekIade.Value.Date - planlanan).TotalDays);
                Sure gecikmeSuresi = new Sure(gecikmeGunSayisi);
                Para gecikmeCezasi = new Para(gunlukBaz) * (gecikmeSuresi.Gun * 1.5m);
                Para ekUcret = new Para(_numHasarYakitEkUcret.Value);
                Para toplamEk = gecikmeCezasi + ekUcret;

                _kiralamaDeposu.TeslimAl(kiralamaId, aracId, _dtGercekIade.Value, toplamEk, _txtNot.Text);
                ListeyiYenile();
                MessageBox.Show($"Teslim alindi. Gecikme: {gecikmeSuresi}, Toplam Ek/Ceza: {toplamEk}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void ListeyiYenile()
        {
            _dgv.DataSource = _kiralamaDeposu.AktifKiralamalariGetir();
        }
    }
}

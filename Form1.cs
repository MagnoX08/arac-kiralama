using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using arackira.Data;
using arackira.Models;

namespace arackira
{
    public partial class Form1 : Form
    {
        private readonly VeriTabani _veriTabani;
        private readonly AracDeposu _aracDeposu;
        private readonly MusteriDeposu _musteriDeposu;
        private readonly KiralamaDeposu _kiralamaDeposu;

        private List<Arac> _araclar = new List<Arac>();
        private List<Musteri> _musteriler = new List<Musteri>();

        public Form1()
        {
            InitializeComponent();

            const string baglantiCumlesi =
                "Host=localhost;Port=5432;Database=arac_kiralama_db;Username=postgres;Password=12345;";

            _veriTabani = new VeriTabani(baglantiCumlesi);
            _aracDeposu = new AracDeposu(_veriTabani);
            _musteriDeposu = new MusteriDeposu(_veriTabani);
            _kiralamaDeposu = new KiralamaDeposu(_veriTabani);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dtpBaslangic.Value = DateTime.Today;
            dtpBitis.Value = DateTime.Today.AddDays(1);

            cmbOdemeTuru.Items.Clear();
            cmbOdemeTuru.Items.AddRange(new object[] { "Nakit", "Kart", "Havale" });
            cmbOdemeTuru.SelectedIndex = 0;

            cmbAracTuru.Items.Clear();
            cmbAracTuru.Items.AddRange(new object[] { "Otomobil", "Minibus", "Kamyonet" });
            cmbAracTuru.SelectedIndex = 0;

            VerileriYukle();
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            VerileriYukle();
        }

        private void btnAracEkle_Click(object sender, EventArgs e)
        {
            try
            {
                if (!decimal.TryParse(
                    txtAracUcret.Text.Replace(',', '.'),
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out decimal gunlukTutar) || gunlukTutar <= 0)
                {
                    MessageBox.Show("Geçerli ve sıfırdan büyük bir günlük ücret girin.", "Geçersiz Tutar",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string seciliTur = cmbAracTuru.SelectedItem?.ToString() ?? "Otomobil";
                string markaModel = $"{txtAracMarka.Text.Trim()} {txtAracModel.Text.Trim()}".Trim();
                var ucret = new Para(gunlukTutar, "TRY");

                Arac yeniArac;
                int ekOzellik;

                switch (seciliTur)
                {
                    case "Minibus":
                        ekOzellik = 14;
                        yeniArac = new Minibus(0, txtAracPlaka.Text, markaModel, ucret, 1, ekOzellik);
                        break;
                    case "Kamyonet":
                        ekOzellik = 1500;
                        yeniArac = new Kamyonet(0, txtAracPlaka.Text, markaModel, ucret, 1, ekOzellik);
                        break;
                    default:
                        ekOzellik = 4;
                        yeniArac = new Otomobil(0, txtAracPlaka.Text, markaModel, ucret, 1, ekOzellik);
                        break;
                }

                _aracDeposu.AracEkle(yeniArac, txtAracMarka.Text, txtAracModel.Text, ekOzellik);

                txtAracPlaka.Clear();
                txtAracMarka.Clear();
                txtAracModel.Clear();
                txtAracUcret.Clear();
                cmbAracTuru.SelectedIndex = 0;

                VerileriYukle();

                MessageBox.Show("Yeni araç başarıyla eklendi.", "Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Araç eklenirken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBakimaGonder_Click(object sender, EventArgs e)
        {
            try
            {
                if (!(dgvAraclar.CurrentRow?.DataBoundItem is Arac seciliArac))
                {
                    MessageBox.Show("Lütfen araç listesinden bakıma gönderilecek bir araç seçin.", "Seçim Yapılmadı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (seciliArac.DurumKodu == 2)
                {
                    MessageBox.Show("Kiradaki bir araç doğrudan bakıma alınamaz. Önce teslim alın.", "Uygun Değil",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal maliyet = 0m;
                if (!string.IsNullOrWhiteSpace(txtBakimUcret.Text) &&
                    (!decimal.TryParse(
                        txtBakimUcret.Text.Replace(',', '.'),
                        NumberStyles.Any,
                        CultureInfo.InvariantCulture,
                        out maliyet) || maliyet < 0))
                {
                    MessageBox.Show("Geçerli bir bakım maliyeti girin.", "Geçersiz Tutar",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string aciklama = string.IsNullOrWhiteSpace(txtBakimAciklama.Text)
                    ? "Genel bakım"
                    : txtBakimAciklama.Text.Trim();

                _aracDeposu.BakimaGonder(seciliArac.Id, aciklama, maliyet);

                txtBakimAciklama.Clear();
                txtBakimUcret.Clear();

                VerileriYukle();

                MessageBox.Show($"{seciliArac.Plaka} plakalı araç bakıma alındı.", "Bakımda",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bakıma gönderilirken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBakimdanCikar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!(dgvAraclar.CurrentRow?.DataBoundItem is Arac seciliArac))
                {
                    MessageBox.Show("Lütfen araç listesinden bakımdan çıkarılacak bir araç seçin.", "Seçim Yapılmadı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _aracDeposu.BakimdanCikar(seciliArac.Id);

                VerileriYukle();

                MessageBox.Show($"{seciliArac.Plaka} plakalı araç bakımdan çıkarılıp müsait yapıldı.", "Müsait",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bakımdan çıkarılırken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMusteriEkle_Click(object sender, EventArgs e)
        {
            try
            {
                var yeniMusteri = new Musteri(
                    0,
                    txtYeniAdSoyad.Text,
                    txtYeniTelefon.Text,
                    txtYeniEhliyet.Text);

                _musteriDeposu.MusteriEkle(yeniMusteri);

                txtYeniAdSoyad.Clear();
                txtYeniTelefon.Clear();
                txtYeniEhliyet.Clear();

                VerileriYukle();

                MessageBox.Show("Yeni müşteri başarıyla eklendi.", "Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Müşteri eklenirken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void VerileriYukle()
        {
            try
            {
                _araclar = _aracDeposu.TumAraclariGetir();
                _musteriler = _musteriDeposu.TumMusterileriGetir();

                dgvAraclar.DataSource = null;
                dgvAraclar.DataSource = _araclar;

                dgvMusteriler.DataSource = null;
                dgvMusteriler.DataSource = _musteriler;

                cmbMusteri.DataSource = null;
                cmbMusteri.DataSource = _musteriler;

                List<Arac> musaitAraclar = _araclar
                    .Where(a => a.KiralanabilirMi())
                    .ToList();

                cmbArac.DataSource = null;
                cmbArac.DataSource = musaitAraclar;

                dgvKiralamalar.DataSource = null;
                dgvKiralamalar.DataSource = _kiralamaDeposu.AktifKiralamalariGetir();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Veriler yüklenirken bir hata oluştu:\n" + ex.Message,
                    "Veritabanı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnKirala_Click(object sender, EventArgs e)
        {
            try
            {
                if (!(cmbMusteri.SelectedItem is Musteri seciliMusteri))
                {
                    MessageBox.Show("Lütfen geçerli bir müşteri seçin.", "Eksik Seçim",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!(cmbArac.SelectedItem is Arac seciliArac))
                {
                    MessageBox.Show("Lütfen kiralanabilir bir araç seçin.", "Eksik Seçim",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!seciliArac.KiralanabilirMi())
                {
                    MessageBox.Show("Seçilen araç şu an kiralama için müsait değil.", "Uygun Değil",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DateTime baslangic = dtpBaslangic.Value.Date;
                DateTime bitis = dtpBitis.Value.Date;
                string seciliOdemeTuru = cmbOdemeTuru.SelectedItem?.ToString() ?? "Nakit";

                var oturum = new KiralamaKayitOturumu(
                    seciliMusteri.Id,
                    seciliArac.Id,
                    baslangic,
                    bitis,
                    seciliArac.GunlukUcret,
                    seciliOdemeTuru);

                int yeniKiralamaId = _kiralamaDeposu.KiralamaOlustur(oturum);

                MessageBox.Show(
                    $"Kiralama başarıyla oluşturuldu (Kayıt No: #{yeniKiralamaId}).\n" +
                    $"Süre: {oturum.KiralamaSuresi.Gun} gün\n" +
                    $"Toplam Tutar: {oturum.ToplamTutar}\n" +
                    $"Ödeme Türü: {seciliOdemeTuru}",
                    "İşlem Tamamlandı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                VerileriYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Kiralama işlemi sırasında hata oluştu:\n" + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnTeslimAl_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvKiralamalar.CurrentRow == null || dgvKiralamalar.CurrentRow.Cells["id"] == null)
                {
                    MessageBox.Show("Lütfen listeden teslim alınacak bir kiralama seçin.", "Seçim Yapılmadı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                object idDegeri = dgvKiralamalar.CurrentRow.Cells["id"].Value;
                if (idDegeri == null || idDegeri == DBNull.Value)
                {
                    MessageBox.Show("Geçerli bir kiralama satırı seçilmedi.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int kiralamaId = Convert.ToInt32(idDegeri);
                _kiralamaDeposu.KiralamaTeslimAl(kiralamaId, DateTime.Today);

                MessageBox.Show($"#{kiralamaId} numaralı kiralama teslim alındı ve araç tekrar müsait yapıldı.",
                    "Teslim Alındı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                VerileriYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Teslim alma sırasında hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
using System;
using System.Drawing;
using System.Windows.Forms;
using arackira.Data;
using arackira.Models;
using arackira.Services;

namespace arackira.Forms
{
    public class AnaForm : Form
    {
        private readonly VeriTabani _db;
        private readonly AyarlarServisi _ayarlar;
        private readonly OturumYoneticisi _oturumYoneticisi;
        private OturumBilgisi _oturum;
        private readonly YerelWebSunucusu _webSunucusu;

        private readonly AracDeposu _aracDeposu;
        private readonly MusteriDeposu _musteriDeposu;
        private readonly KiralamaDeposu _kiralamaDeposu;
        private readonly RaporDeposu _raporDeposu;

        private Panel _sidebar;
        private Panel _topBar;
        private Panel _contentHost;
        private Label _lblBaslik;
        private Label _lblRolDurum;

        private readonly Color _bgMain = TemaYardimcisi.BgMain;
        private readonly Color _bgCard = TemaYardimcisi.BgCard;
        private readonly Color _bgNav = TemaYardimcisi.BgNav;
        private readonly Color _accent = TemaYardimcisi.Accent;
        private readonly Color _textMain = TemaYardimcisi.TextMain;
        private readonly Color _textMuted = TemaYardimcisi.TextMuted;

        public AnaForm(
            VeriTabani db,
            AyarlarServisi ayarlar,
            OturumYoneticisi oturumYoneticisi,
            OturumBilgisi oturum,
            YerelWebSunucusu webSunucusu)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
            _ayarlar = ayarlar ?? throw new ArgumentNullException(nameof(ayarlar));
            _oturumYoneticisi = oturumYoneticisi ?? throw new ArgumentNullException(nameof(oturumYoneticisi));
            _oturum = oturum ?? throw new ArgumentNullException(nameof(oturum));
            _webSunucusu = webSunucusu;

            OturumBaglami.AktifMasaustuOturumu = _oturum;

            _aracDeposu = new AracDeposu(_db);
            _musteriDeposu = new MusteriDeposu(_db);
            _kiralamaDeposu = new KiralamaDeposu(_db);
            _raporDeposu = new RaporDeposu(_db);

            ArayuzuKur();
            PanelleriYukle();
        }

        private void ArayuzuKur()
        {
            Text = "ARAÇ KİRALAMA KOMUTA MERKEZİ";
            Size = new Size(1200, 740);
            MinimumSize = new Size(980, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = _bgMain;
            ForeColor = _textMain;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            _sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 250,
                BackColor = _bgNav,
                Padding = new Padding(14)
            };

            _topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = _bgCard,
                Padding = new Padding(24, 0, 24, 0)
            };

            _lblBaslik = new Label
            {
                Text = "Genel Bakış",
                Dock = DockStyle.Left,
                Width = 420,
                ForeColor = _textMain,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            _lblRolDurum = new Label
            {
                Dock = DockStyle.Right,
                Width = 480,
                ForeColor = _accent,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleRight
            };

            _contentHost = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = _bgMain,
                Padding = new Padding(24)
            };

            _topBar.Controls.Add(_lblRolDurum);
            _topBar.Controls.Add(_lblBaslik);

            Controls.Add(_contentHost);
            Controls.Add(_topBar);
            Controls.Add(_sidebar);

            MenuyuOlustur();
        }

        private void MenuyuOlustur()
        {
            _sidebar.Controls.Clear();
            bool yoneticiMi = _oturum.Rol == KullaniciRolu.Yonetici;

            var lblMarka = new Label
            {
                Text = "AKIRA // FLEET",
                Dock = DockStyle.Top,
                Height = 46,
                ForeColor = _accent,
                Font = new Font("Segoe UI", 13.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var lblAlt = new Label
            {
                Text = $"SQL Server • {_oturum.Rol} Modu",
                Dock = DockStyle.Top,
                Height = 24,
                ForeColor = _textMuted,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular)
            };

            var btnRolDegistir = MenuButonuOlustur("Rol Değiştir", RolDegistir);
            var btnLan = MenuButonuOlustur("LAN / Mobil Erişim", () => FormAc(new LanErisimForm(_ayarlar, _webSunucusu, _oturum), "LAN / Mobil Erişim"));
            var btnRapor = MenuButonuOlustur("Raporlar & Loglar", () => FormAc(new RaporlarForm(_raporDeposu, _musteriDeposu, _kiralamaDeposu), "Raporlar"));
            var btnTeslim = MenuButonuOlustur("Teslim Alma", () => FormAc(new TeslimAlmaForm(_kiralamaDeposu), "Teslim Alma"));
            var btnKiralama = MenuButonuOlustur(yoneticiMi ? "Kiralama İşlemi" : "Müşteri Paneli", () => FormAc(new KiralamaForm(_aracDeposu, _musteriDeposu, _kiralamaDeposu, _oturum), "Kiralama İşlemi"));
            var btnMusteri = MenuButonuOlustur("Müşteriler", () => FormAc(new MusteriForm(_musteriDeposu), "Müşteriler"));
            var btnArac = MenuButonuOlustur("Araç Yönetimi", () => FormAc(new AracYonetimForm(_aracDeposu), "Araç Yönetimi"));
            var btnAna = MenuButonuOlustur("Genel Bakış", PanelleriYukle);

            btnArac.Enabled = yoneticiMi;
            btnMusteri.Enabled = yoneticiMi;
            btnTeslim.Enabled = yoneticiMi;
            btnRapor.Enabled = yoneticiMi;

            _sidebar.Controls.Add(btnRolDegistir);
            _sidebar.Controls.Add(btnLan);
            _sidebar.Controls.Add(btnRapor);
            _sidebar.Controls.Add(btnTeslim);
            _sidebar.Controls.Add(btnKiralama);
            _sidebar.Controls.Add(btnMusteri);
            _sidebar.Controls.Add(btnArac);
            _sidebar.Controls.Add(btnAna);
            _sidebar.Controls.Add(lblAlt);
            _sidebar.Controls.Add(lblMarka);

            string lanDurum = (_webSunucusu != null && _webSunucusu.Calisiyor)
                ? (_webSunucusu.FallbackModu ? $"Localhost:{_ayarlar.LanPort} (LAN İzni Yok)" : $"LAN:{_ayarlar.LanPort} Açık")
                : "LAN Kapalı";
            string kimlikEtiket = _oturum.Rol == KullaniciRolu.Musteri && !string.IsNullOrEmpty(_oturum.BagliMusteriAd)
                ? $"{_oturum.BagliMusteriAd} ({_oturum.BagliEhliyetNo})"
                : _oturum.Rol.ToString();
            _lblRolDurum.Text = $"{kimlikEtiket} | Kod: {_oturum.KisaKod} | {lanDurum}";
        }

        private void RolDegistir()
        {
            using (var giris = new GirisForm(_oturumYoneticisi, _ayarlar, _webSunucusu, _musteriDeposu))
            {
                if (giris.ShowDialog(this) == DialogResult.OK && giris.AcilanOturum != null)
                {
                    _oturum = giris.AcilanOturum;
                    OturumBaglami.AktifMasaustuOturumu = _oturum;
                    MenuyuOlustur();
                    PanelleriYukle();
                }
            }
        }

        private Button MenuButonuOlustur(string metin, Action onClick)
        {
            var btn = new Button
            {
                Text = "   " + metin,
                Dock = DockStyle.Top,
                Height = 42,
                FlatStyle = FlatStyle.Flat,
                ForeColor = _textMain,
                BackColor = _bgNav,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            btn.FlatAppearance.MouseDownBackColor = _accent;
            btn.Click += (s, e) => onClick();
            return btn;
        }

        private void PanelleriYukle()
        {
            _lblBaslik.Text = "Genel Bakış";
            _contentHost.Controls.Clear();

            bool yoneticiMi = _oturum.Rol == KullaniciRolu.Yonetici;

            (int toplam, int musait, int kirada, int bakimda) ozet = (0, 0, 0, 0);
            try { ozet = _aracDeposu.FiloOzetiGetir(); } catch { }

            var kpiPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 96,
                ColumnCount = 4,
                RowCount = 1,
                Margin = new Padding(0, 0, 0, 12)
            };
            for (int i = 0; i < 4; i++)
                kpiPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

            kpiPanel.Controls.Add(KpiKartiOlustur("TOPLAM ARAÇ", ozet.toplam.ToString(), _textMain), 0, 0);
            kpiPanel.Controls.Add(KpiKartiOlustur("MÜSAİT", ozet.musait.ToString(), TemaYardimcisi.OkColor), 1, 0);
            kpiPanel.Controls.Add(KpiKartiOlustur("KİRADA", ozet.kirada.ToString(), _accent), 2, 0);
            kpiPanel.Controls.Add(KpiKartiOlustur("BAKIMDA", ozet.bakimda.ToString(), TemaYardimcisi.ErrColor), 3, 0);

            var grid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 2
            };

            for (int c = 0; c < 3; c++)
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            for (int r = 0; r < 2; r++)
                grid.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            if (yoneticiMi)
            {
                grid.Controls.Add(KartOlustur("ARAÇ YÖNETİMİ", "Filo kayıtları, sınıf fiyatları ve bakım durumu", () => FormAc(new AracYonetimForm(_aracDeposu), "Araç Yönetimi")), 0, 0);
                grid.Controls.Add(KartOlustur("MÜŞTERİLER", "Müşteri profilleri, ehliyet ve iletişim bilgileri", () => FormAc(new MusteriForm(_musteriDeposu), "Müşteriler")), 1, 0);
                grid.Controls.Add(KartOlustur("KİRALAMA İŞLEMİ", "Yeni sözleşme oluşturma ve araç tahsisi", () => FormAc(new KiralamaForm(_aracDeposu, _musteriDeposu, _kiralamaDeposu), "Kiralama İşlemi")), 2, 0);
                grid.Controls.Add(KartOlustur("TESLİM ALMA", "Araç iadesi, kilometre ve gecikme kontrolü", () => FormAc(new TeslimAlmaForm(_kiralamaDeposu), "Teslim Alma")), 0, 1);
                grid.Controls.Add(KartOlustur("RAPORLAR & LOGLAR", "Ciro, doluluk, bakım ve işlem logları", () => FormAc(new RaporlarForm(_raporDeposu, _musteriDeposu, _kiralamaDeposu), "Raporlar")), 1, 1);
                grid.Controls.Add(KartOlustur("MOBİL LAN & QR", $"Mobil Kod: {_oturum.KisaKod}\nTelefon kamerasıyla plaka okuma & LAN URL", () => FormAc(new LanErisimForm(_ayarlar, _webSunucusu, _oturum), "LAN / Mobil Erişim")), 2, 1);
            }
            else
            {
                grid.Controls.Add(KartOlustur("MÜŞTERİ PANELİ & KİRALAMA", $"Hoş geldin, {_oturum.BagliMusteriAd} ({_oturum.BagliEhliyetNo})\nMüsait araçları kirala, kiralamalarını gör, parola değiştir", () => FormAc(new KiralamaForm(_aracDeposu, _musteriDeposu, _kiralamaDeposu, _oturum), "Müşteri Paneli")), 0, 0);
                grid.Controls.Add(KartOlustur("MOBİL LAN ERİŞİMİ", $"Mobil Kod: {_oturum.KisaKod}\nTelefon tarayıcısından hesabına bağlan", () => FormAc(new LanErisimForm(_ayarlar, _webSunucusu, _oturum), "LAN / Mobil Erişim")), 1, 0);
                grid.Controls.Add(BilgiKartiOlustur("VERİ İZOLASYONU AKTİF", "Müşteri modunda yalnızca kendi adınıza kiralama yapabilir ve kendi kayıtlarınızı görebilirsiniz.\nResmi sürücü belgesi servisi bağlı değil (yerel kayıt doğrulaması)."), 2, 0);
            }

            _contentHost.Controls.Add(grid);
            _contentHost.Controls.Add(kpiPanel);
        }

        private Panel KpiKartiOlustur(string baslik, string deger, Color degerRenk)
        {
            var kart = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(10, 0, 10, 10),
                Padding = new Padding(16, 10, 16, 10),
                BackColor = _bgCard
            };
            kart.Controls.Add(new Label
            {
                Text = deger,
                Dock = DockStyle.Fill,
                ForeColor = degerRenk,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            });
            kart.Controls.Add(new Label
            {
                Text = baslik,
                Dock = DockStyle.Top,
                Height = 20,
                ForeColor = _textMuted,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
            });
            return kart;
        }

        private Panel KartOlustur(string baslik, string aciklama, Action tikla)
        {
            var kart = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(10),
                Padding = new Padding(20),
                BackColor = _bgCard,
                Cursor = Cursors.Hand
            };

            var lblBaslik = new Label
            {
                Text = baslik,
                Dock = DockStyle.Top,
                Height = 32,
                ForeColor = _accent,
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            var lblAcik = new Label
            {
                Text = aciklama,
                Dock = DockStyle.Fill,
                ForeColor = _textMuted,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                Cursor = Cursors.Hand
            };

            kart.Controls.Add(lblAcik);
            kart.Controls.Add(lblBaslik);

            EventHandler handler = (s, e) => tikla();
            kart.Click += handler;
            lblBaslik.Click += handler;
            lblAcik.Click += handler;

            return kart;
        }

        private Panel BilgiKartiOlustur(string baslik, string icerik)
        {
            var kart = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(10),
                Padding = new Padding(20),
                BackColor = _bgCard
            };

            kart.Controls.Add(new Label
            {
                Text = icerik,
                Dock = DockStyle.Fill,
                ForeColor = _textMuted,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular)
            });

            kart.Controls.Add(new Label
            {
                Text = baslik,
                Dock = DockStyle.Top,
                Height = 32,
                ForeColor = TemaYardimcisi.OkColor,
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold)
            });

            return kart;
        }

        private void FormAc(Form altForm, string baslik)
        {
            _lblBaslik.Text = baslik;
            try
            {
                using (altForm)
                {
                    altForm.StartPosition = FormStartPosition.CenterParent;
                    altForm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem sırasında hata: " + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            PanelleriYukle();
        }
    }
}

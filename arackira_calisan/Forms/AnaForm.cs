using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using arackira.Data;

namespace arackira.Forms
{
    public class AnaForm : Form
    {
        private readonly VeriTabani _db;
        private readonly AracDeposu _aracDeposu;
        private readonly MusteriDeposu _musteriDeposu;
        private readonly KiralamaDeposu _kiralamaDeposu;
        private readonly RaporDeposu _raporDeposu;

        private Panel _sidebar;
        private Panel _topBar;
        private Panel _contentHost;
        private Label _lblBaslik;

        private readonly Color _bgMain = Color.FromArgb(15, 23, 42);
        private readonly Color _bgCard = Color.FromArgb(30, 41, 59);
        private readonly Color _bgNav = Color.FromArgb(11, 17, 32);
        private readonly Color _accent = Color.FromArgb(245, 158, 11);
        private readonly Color _textMain = Color.FromArgb(248, 250, 252);
        private readonly Color _textMuted = Color.FromArgb(148, 163, 184);

        public AnaForm(VeriTabani db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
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
            Size = new Size(1180, 720);
            MinimumSize = new Size(980, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = _bgMain;
            ForeColor = _textMain;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            _sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 240,
                BackColor = _bgNav,
                Padding = new Padding(14)
            };

            var lblMarka = new Label
            {
                Text = "AKIRA // FLEET",
                Dock = DockStyle.Top,
                Height = 52,
                ForeColor = _accent,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var lblAlt = new Label
            {
                Text = "PostgreSQL • arackira_v2",
                Dock = DockStyle.Top,
                Height = 24,
                ForeColor = _textMuted,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular)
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
                Dock = DockStyle.Fill,
                ForeColor = _textMain,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            _contentHost = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = _bgMain,
                Padding = new Padding(24)
            };

            var btnRapor = MenuButonuOlustur("Raporlar", () => FormAc(new RaporlarForm(_raporDeposu, _musteriDeposu, _kiralamaDeposu), "Raporlar"));
            var btnTeslim = MenuButonuOlustur("Teslim Alma", () => FormAc(new TeslimAlmaForm(_kiralamaDeposu), "Teslim Alma"));
            var btnKiralama = MenuButonuOlustur("Kiralama İşlemi", () => FormAc(new KiralamaForm(_aracDeposu, _musteriDeposu, _kiralamaDeposu), "Kiralama İşlemi"));
            var btnMusteri = MenuButonuOlustur("Müşteriler", () => FormAc(new MusteriForm(_musteriDeposu), "Müşteriler"));
            var btnArac = MenuButonuOlustur("Araç Yönetimi", () => FormAc(new AracYonetimForm(_aracDeposu), "Araç Yönetimi"));
            var btnAna = MenuButonuOlustur("Genel Bakış", PanelleriYukle);

            _sidebar.Controls.Add(btnRapor);
            _sidebar.Controls.Add(btnTeslim);
            _sidebar.Controls.Add(btnKiralama);
            _sidebar.Controls.Add(btnMusteri);
            _sidebar.Controls.Add(btnArac);
            _sidebar.Controls.Add(btnAna);
            _sidebar.Controls.Add(lblAlt);
            _sidebar.Controls.Add(lblMarka);

            _topBar.Controls.Add(_lblBaslik);

            Controls.Add(_contentHost);
            Controls.Add(_topBar);
            Controls.Add(_sidebar);
        }

        private Button MenuButonuOlustur(string metin, Action onClick)
        {
            var btn = new Button
            {
                Text = "   " + metin,
                Dock = DockStyle.Top,
                Height = 44,
                FlatStyle = FlatStyle.Flat,
                ForeColor = _textMain,
                BackColor = _bgNav,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(245, 158, 11);
            btn.Click += (s, e) => onClick();
            return btn;
        }

        private void PanelleriYukle()
        {
            _lblBaslik.Text = "Genel Bakış";
            _contentHost.Controls.Clear();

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

            grid.Controls.Add(KartOlustur("ARAÇ YÖNETİMİ", "Filo kayıtları, sınıf fiyatları ve bakım durumu", () => FormAc(new AracYonetimForm(_aracDeposu), "Araç Yönetimi")), 0, 0);
            grid.Controls.Add(KartOlustur("MÜŞTERİLER", "Müşteri profilleri, ehliyet ve iletişim bilgileri", () => FormAc(new MusteriForm(_musteriDeposu), "Müşteriler")), 1, 0);
            grid.Controls.Add(KartOlustur("KİRALAMA İŞLEMİ", "Yeni sözleşme oluşturma ve araç tahsisi", () => FormAc(new KiralamaForm(_aracDeposu, _musteriDeposu, _kiralamaDeposu), "Kiralama İşlemi")), 2, 0);
            grid.Controls.Add(KartOlustur("TESLİM ALMA", "Araç iadesi, kilometre ve gecikme kontrolü", () => FormAc(new TeslimAlmaForm(_kiralamaDeposu), "Teslim Alma")), 0, 1);
            grid.Controls.Add(KartOlustur("RAPORLAR", "Ciro, doluluk ve işlem logları", () => FormAc(new RaporlarForm(_raporDeposu, _musteriDeposu, _kiralamaDeposu), "Raporlar")), 1, 1);
            grid.Controls.Add(BilgiKartiOlustur("SİSTEM DURUMU", "OOP katmanı ve Npgsql bağlantısı aktif.\nSol menüden veya kartlardan modüllere geçebilirsin."), 2, 1);

            _contentHost.Controls.Add(grid);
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
                ForeColor = Color.FromArgb(52, 211, 153),
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold)
            });

            return kart;
        }

        private void FormAc(Form altForm, string baslik)
        {
            _lblBaslik.Text = baslik;
            using (altForm)
            {
                altForm.StartPosition = FormStartPosition.CenterParent;
                altForm.ShowDialog(this);
            }
            _lblBaslik.Text = "Genel Bakış";
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            using (var brush = new LinearGradientBrush(ClientRectangle, _bgMain, Color.FromArgb(24, 34, 56), 45F))
            {
                e.Graphics.FillRectangle(brush, ClientRectangle);
            }
        }
    }
}

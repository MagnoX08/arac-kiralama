using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http;
using System.Text.Json;
using System.Windows.Forms;
using arackira.Data;
using arackira.Models;
using arackira.Services;

namespace arackira.Forms
{
    public sealed class GirisForm : Form
    {
        private readonly OturumYoneticisi _oturumYoneticisi;
        private readonly AyarlarServisi _ayarlar;
        private readonly YerelWebSunucusu _webSunucusu;
        private readonly MusteriDeposu _musteriDeposu;

        private readonly TabControl _tabs;
        private readonly TextBox _txtKullanici;
        private readonly TextBox _txtParola;
        private readonly Button _btnGosterGizle;

        private readonly TextBox _txtEhliyet;
        private readonly TextBox _txtMusteriParola;
        private readonly Button _btnMusteriGosterGizle;

        private readonly Label _lblHata;
        private readonly PictureBox _picQr;
        private readonly Label _lblKod;
        private readonly TextBox _txtQrUrl;
        private readonly Timer _pollTimer;
        private readonly HttpClient _httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
        private BekleyenMasaustuTalebi _talep;

        public OturumBilgisi AcilanOturum { get; private set; }

        public GirisForm(
            OturumYoneticisi oturumYoneticisi,
            AyarlarServisi ayarlar = null,
            YerelWebSunucusu webSunucusu = null,
            MusteriDeposu musteriDeposu = null)
        {
            _oturumYoneticisi = oturumYoneticisi ?? throw new ArgumentNullException(nameof(oturumYoneticisi));
            _ayarlar = ayarlar;
            _webSunucusu = webSunucusu;
            _musteriDeposu = musteriDeposu;
            _talep = _oturumYoneticisi.MasaustuGirisTalebiOlustur();

            Text = "AKIRA // FLEET — Güvenli Giriş & Mobil Eşleşme";
            Size = new Size(840, 480);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            var pnlSol = new Panel
            {
                Location = new Point(22, 22),
                Size = new Size(415, 405),
                BackColor = TemaYardimcisi.BgCard,
                Padding = new Padding(20)
            };

            var lblBaslik = new Label
            {
                Text = "AKIRA // FLEET",
                Location = new Point(20, 16),
                AutoSize = true,
                ForeColor = TemaYardimcisi.Accent,
                Font = new Font("Segoe UI", 17F, FontStyle.Bold)
            };

            var lblAlt = new Label
            {
                Text = "Yönetici ve Müşteri Kimlik Doğrulama",
                Location = new Point(22, 48),
                AutoSize = true,
                ForeColor = TemaYardimcisi.TextMuted
            };

            _tabs = new TabControl
            {
                Location = new Point(20, 82),
                Size = new Size(375, 200)
            };

            // Sekme 1: Yonetici
            var tabYonetici = new TabPage("Yönetici") { BackColor = TemaYardimcisi.BgCard, ForeColor = TemaYardimcisi.TextMain };
            var lblAd = new Label { Text = "Ad Soyad / Operatör", Location = new Point(12, 16), AutoSize = true, ForeColor = TemaYardimcisi.TextMuted };
            _txtKullanici = new TextBox { Location = new Point(12, 38), Width = 342, Text = "Merkez Operatör" };
            var lblParola = new Label { Text = "Yönetici Parolası", Location = new Point(12, 78), AutoSize = true, ForeColor = TemaYardimcisi.TextMuted };
            _txtParola = new TextBox { Location = new Point(12, 100), Width = 260, UseSystemPasswordChar = true };
            _btnGosterGizle = new Button { Text = "Göster", Location = new Point(278, 99), Width = 76, Height = 26 };
            _btnGosterGizle.Click += (s, e) =>
            {
                _txtParola.UseSystemPasswordChar = !_txtParola.UseSystemPasswordChar;
                _btnGosterGizle.Text = _txtParola.UseSystemPasswordChar ? "Göster" : "Gizle";
            };
            tabYonetici.Controls.AddRange(new Control[] { lblAd, _txtKullanici, lblParola, _txtParola, _btnGosterGizle });

            // Sekme 2: Musteri (Ehliyet No + Kisisel Parola)
            var tabMusteri = new TabPage("Müşteri") { BackColor = TemaYardimcisi.BgCard, ForeColor = TemaYardimcisi.TextMain };
            var lblEhliyet = new Label { Text = "Ehliyet No", Location = new Point(12, 16), AutoSize = true, ForeColor = TemaYardimcisi.TextMuted };
            _txtEhliyet = new TextBox { Location = new Point(12, 38), Width = 342, CharacterCasing = CharacterCasing.Upper };
            var lblMParola = new Label { Text = "Kişisel Parola", Location = new Point(12, 78), AutoSize = true, ForeColor = TemaYardimcisi.TextMuted };
            _txtMusteriParola = new TextBox { Location = new Point(12, 100), Width = 260, UseSystemPasswordChar = true };
            _btnMusteriGosterGizle = new Button { Text = "Göster", Location = new Point(278, 99), Width = 76, Height = 26 };
            _btnMusteriGosterGizle.Click += (s, e) =>
            {
                _txtMusteriParola.UseSystemPasswordChar = !_txtMusteriParola.UseSystemPasswordChar;
                _btnMusteriGosterGizle.Text = _txtMusteriParola.UseSystemPasswordChar ? "Göster" : "Gizle";
            };
            var lblResmiNot = new Label
            {
                Text = "Resmi sürücü belgesi servisi bağlı değil (yerel kayıt doğrulaması).",
                Location = new Point(12, 138),
                Size = new Size(345, 28),
                ForeColor = TemaYardimcisi.TextMuted,
                Font = new Font("Segoe UI", 8F, FontStyle.Italic)
            };
            tabMusteri.Controls.AddRange(new Control[] { lblEhliyet, _txtEhliyet, lblMParola, _txtMusteriParola, _btnMusteriGosterGizle, lblResmiNot });

            _tabs.TabPages.Add(tabYonetici);
            _tabs.TabPages.Add(tabMusteri);

            _lblHata = new Label
            {
                Location = new Point(20, 290),
                Size = new Size(375, 42),
                ForeColor = TemaYardimcisi.ErrColor
            };

            var btnGiris = new Button
            {
                Text = "Giriş Yap",
                Location = new Point(20, 342),
                Width = 235,
                Height = 40,
                Tag = "primary"
            };
            var btnIptal = new Button
            {
                Text = "Kapat",
                Location = new Point(265, 342),
                Width = 130,
                Height = 40
            };

            btnGiris.Click += BtnGiris_Click;
            btnIptal.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            AcceptButton = btnGiris;

            pnlSol.Controls.AddRange(new Control[] { lblBaslik, lblAlt, _tabs, _lblHata, btnGiris, btnIptal });

            // Sag Panel: Telefon ile Giris / QR
            var pnlSag = new Panel
            {
                Location = new Point(455, 22),
                Size = new Size(347, 405),
                BackColor = TemaYardimcisi.BgCard,
                Padding = new Padding(18)
            };

            var lblQrBaslik = new Label
            {
                Text = "Telefon ile Giriş / QR",
                Location = new Point(18, 16),
                AutoSize = true,
                ForeColor = TemaYardimcisi.Accent,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold)
            };

            _picQr = new PictureBox
            {
                Location = new Point(88, 50),
                Size = new Size(165, 165),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.White
            };

            _lblKod = new Label
            {
                Location = new Point(18, 224),
                Size = new Size(310, 24),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = TemaYardimcisi.OkColor,
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold)
            };

            _txtQrUrl = new TextBox
            {
                Location = new Point(18, 254),
                Width = 310,
                ReadOnly = true
            };

            var btnYenile = new Button
            {
                Text = "QR / Kodu Yenile",
                Location = new Point(18, 286),
                Width = 310,
                Height = 30
            };
            btnYenile.Click += (s, e) =>
            {
                _talep = _oturumYoneticisi.MasaustuGirisTalebiOlustur();
                QrGuncelle();
            };

            string lanNot;
            Color lanRenk;
            if (_webSunucusu == null || !_webSunucusu.Calisiyor)
            {
                lanNot = "LAN sunucusu kapalı. Parola ile giriş yapabilirsiniz.";
                lanRenk = TemaYardimcisi.ErrColor;
            }
            else if (_webSunucusu.FallbackModu)
            {
                lanNot = "Sadece localhost açık! Telefondan QR için lan_izin_ac.bat dosyasını Yönetici çalıştırın.";
                lanRenk = TemaYardimcisi.Accent;
            }
            else
            {
                lanNot = "LAN aktif. Kamerayla QR okutup telefondan onaylayın.";
                lanRenk = TemaYardimcisi.TextMuted;
            }

            var lblLanBilgi = new Label
            {
                Text = lanNot,
                Location = new Point(18, 326),
                Size = new Size(310, 58),
                ForeColor = lanRenk,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular)
            };

            pnlSag.Controls.AddRange(new Control[] { lblQrBaslik, _picQr, _lblKod, _txtQrUrl, btnYenile, lblLanBilgi });

            Controls.Add(pnlSol);
            Controls.Add(pnlSag);

            TemaYardimcisi.FormuTemala(this);
            QrGuncelle();

            _pollTimer = new Timer { Interval = 1200 };
            _pollTimer.Tick += PollTimer_Tick;
            if (_webSunucusu != null && _webSunucusu.Calisiyor)
                _pollTimer.Start();

            FormClosed += (s, e) =>
            {
                _pollTimer.Stop();
                _pollTimer.Dispose();
                _httpClient.Dispose();
                _picQr.Image?.Dispose();
            };
        }

        private void QrGuncelle()
        {
            List<string> ipler = YakinlikKontrolu.YerelIpv4AdresleriniGetir();
            int port = _ayarlar?.LanPort ?? 5080;
            string hostIp = ipler.Count > 0 ? ipler[0] : "localhost";
            string qrUrl = $"http://{hostIp}:{port}/?loginCode={_talep.Kod}";

            _lblKod.Text = $"Eşleşme Kodu: {_talep.Kod}";
            _txtQrUrl.Text = qrUrl;
            try
            {
                _picQr.Image?.Dispose();
                _picQr.Image = QrKodUretici.Olustur(qrUrl, 5, 2);
            }
            catch
            {
            }
        }

        private async void PollTimer_Tick(object sender, EventArgs e)
        {
            if (IsDisposed || AcilanOturum != null) return;

            try
            {
                int port = _ayarlar?.LanPort ?? 5080;
                string host = (_webSunucusu != null && _webSunucusu.FallbackModu) ? "localhost" : "127.0.0.1";
                string json = await _httpClient.GetStringAsync($"http://{host}:{port}/api/auth/desktop-status?code={_talep.Kod}");
                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    if (doc.RootElement.TryGetProperty("onaylandi", out JsonElement onayEl) && onayEl.GetBoolean())
                    {
                        BekleyenMasaustuTalebi t = _oturumYoneticisi.MasaustuTalepDurumu(_talep.Kod);
                        if (t?.OnaylananOturum != null)
                        {
                            _pollTimer.Stop();
                            AcilanOturum = t.OnaylananOturum;
                            DialogResult = DialogResult.OK;
                            Close();
                        }
                    }
                }
            }
            catch
            {
                BekleyenMasaustuTalebi t = _oturumYoneticisi.MasaustuTalepDurumu(_talep.Kod);
                if (t?.OnaylananOturum != null)
                {
                    _pollTimer.Stop();
                    AcilanOturum = t.OnaylananOturum;
                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
        }

        private void BtnGiris_Click(object sender, EventArgs e)
        {
            try
            {
                if (_tabs.SelectedIndex == 0)
                {
                    AcilanOturum = _oturumYoneticisi.GirisYap(KullaniciRolu.Yonetici, _txtParola.Text, _txtKullanici.Text, "Masaustu");
                }
                else
                {
                    if (_musteriDeposu == null)
                        throw new InvalidOperationException("Müşteri kimlik doğrulama deposu hazır değil.");

                    Musteri m = _musteriDeposu.MusteriKimlikDogrula(_txtEhliyet.Text, _txtMusteriParola.Text);
                    AcilanOturum = _oturumYoneticisi.GirisYapMusteri(m, "Masaustu");
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                _lblHata.Text = ex.Message;
            }
        }
    }
}

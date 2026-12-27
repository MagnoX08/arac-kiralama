using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using arackira.Models;
using arackira.Services;

namespace arackira.Forms
{
    public sealed class LanErisimForm : Form
    {
        public LanErisimForm(AyarlarServisi ayarlar, YerelWebSunucusu sunucu, OturumBilgisi oturum)
        {
            Text = "Mobil LAN Erişimi & QR Eşleşme";
            Size = new Size(760, 480);
            StartPosition = FormStartPosition.CenterParent;

            List<string> ipler = YakinlikKontrolu.YerelIpv4AdresleriniGetir();
            string anaUrl = ipler.Count > 0 ? $"http://{ipler[0]}:{ayarlar.LanPort}/" : $"http://localhost:{ayarlar.LanPort}/";

            string durumMetni;
            Color durumRenk;
            if (sunucu == null || !sunucu.Calisiyor)
            {
                durumMetni = $"LAN Sunucusu BAŞLATILAMADI: {sunucu?.SonHata}";
                durumRenk = TemaYardimcisi.ErrColor;
            }
            else if (sunucu.FallbackModu)
            {
                durumMetni = $"FALLBACK (Sadece Localhost): {sunucu.DinlenenPrefix} — Telefonda HTTP 400 Invalid Hostname almamak için lan_izin_ac.bat dosyasını Yönetici çalıştırın!";
                durumRenk = TemaYardimcisi.ErrColor;
            }
            else
            {
                durumMetni = $"LAN Sunucusu AKTİF ({sunucu.DinlenenPrefix})";
                durumRenk = TemaYardimcisi.OkColor;
            }

            var lblDurum = new Label
            {
                Text = durumMetni,
                Location = new Point(24, 18),
                Size = new Size(695, 28),
                ForeColor = durumRenk,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            var lblKod = new Label
            {
                Text = $"Ortak Mobil Oturum Kodu (6 Hane): {oturum.KisaKod}   |   Rol: {oturum.Rol}",
                Location = new Point(24, 52),
                Size = new Size(500, 26),
                ForeColor = TemaYardimcisi.Accent,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold)
            };

            var lblUrlBaslik = new Label
            {
                Text = "Telefon tarayıcısından açılacak adres (aynı Wi-Fi):",
                Location = new Point(24, 90),
                AutoSize = true,
                ForeColor = TemaYardimcisi.TextMuted
            };

            var txtUrl = new TextBox
            {
                Text = anaUrl,
                Location = new Point(24, 114),
                Width = 365,
                ReadOnly = true
            };

            var btnKopyala = new Button
            {
                Text = "URL Kopyala",
                Location = new Point(398, 111),
                Width = 115,
                Height = 30,
                Tag = "primary"
            };
            btnKopyala.Click += (s, e) =>
            {
                try
                {
                    Clipboard.SetText(txtUrl.Text);
                    MessageBox.Show("LAN adresi panoya kopyalandı: " + txtUrl.Text);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Panoya kopyalanamadı: " + ex.Message);
                }
            };

            var picQr = new PictureBox
            {
                Location = new Point(535, 60),
                Size = new Size(180, 180),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.White
            };
            try
            {
                picQr.Image = QrKodUretici.Olustur(anaUrl, 5, 2);
            }
            catch
            {
            }

            string tumAdresler = ipler.Count > 0
                ? string.Join(Environment.NewLine, ipler.ConvertAll(ip => $"• http://{ip}:{ayarlar.LanPort}/"))
                : $"• http://localhost:{ayarlar.LanPort}/";

            var txtDetay = new TextBox
            {
                Location = new Point(24, 160),
                Size = new Size(490, 225),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Text =
                    "Öncelikli Gerçek Wi-Fi/Ethernet IPv4 Adresleri:" + Environment.NewLine +
                    tumAdresler + Environment.NewLine + Environment.NewLine +
                    $"Yakınlık Kuralları: Aynı LAN/Subnet zorunlu | Merkez: ({ayarlar.MerkezEnlem}, {ayarlar.MerkezBoylam}) | Eşik: {ayarlar.MaksMesafeMetre} m" + Environment.NewLine +
                    "Erişim Sorunu Varsa: Proje kökündeki lan_izin_ac.bat dosyasını Yönetici olarak çalıştırın."
            };

            var btnKapat = new Button
            {
                Text = "Kapat",
                Location = new Point(595, 395),
                Width = 120,
                Height = 34
            };
            btnKapat.Click += (s, e) => Close();

            Controls.AddRange(new Control[] { lblDurum, lblKod, lblUrlBaslik, txtUrl, btnKopyala, picQr, txtDetay, btnKapat });
            TemaYardimcisi.FormuTemala(this);
            FormClosed += (s, e) => picQr.Image?.Dispose();
        }
    }
}

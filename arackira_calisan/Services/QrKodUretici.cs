using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace arackira.Services
{
    /// <summary>
    /// Harici paket veya internet gerektirmeyen saf C# QR kod ureticisi (Byte modu, ECC-L, Versiyon 1-6).
    /// </summary>
    public static class QrKodUretici
    {
        private static readonly int[] DataCodewords = { 0, 19, 34, 55, 80, 108, 136 };
        private static readonly int[] EcCodewords = { 0, 7, 10, 15, 20, 26, 18 };
        private static readonly int[] BlockCount = { 0, 1, 1, 1, 1, 1, 2 };

        public static Bitmap Olustur(string metin, int modulPiksel = 6, int kenarBosluk = 4)
        {
            if (string.IsNullOrEmpty(metin))
                throw new ArgumentException("QR metni bos olamaz.", nameof(metin));

            byte[] veri = Encoding.UTF8.GetBytes(metin);
            int versiyon = VersiyonSec(veri.Length);
            int boyut = 17 + versiyon * 4;

            byte[] kodSozcukleri = VeriKodla(veri, versiyon);
            byte[] sonAkis = HataDuzeltmeVeBirlestir(kodSozcukleri, versiyon);

            bool[,] modul = new bool[boyut, boyut];
            bool[,] sabit = new bool[boyut, boyut];

            SabitDesenleriYerlestir(modul, sabit, versiyon, boyut);
            VeriyiYerlestir(modul, sabit, sonAkis, boyut);

            int enIyiMaske = EnIyiMaskeyiUygula(modul, sabit, boyut);
            FormatBilgisiYaz(modul, enIyiMaske, boyut);

            if (kenarBosluk < 4) kenarBosluk = 4;
            int imgBoyut = (boyut + kenarBosluk * 2) * modulPiksel;
            var bmp = new Bitmap(imgBoyut, imgBoyut);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                using (var firca = new SolidBrush(Color.Black))
                {
                    for (int r = 0; r < boyut; r++)
                    {
                        for (int c = 0; c < boyut; c++)
                        {
                            if (modul[r, c])
                                g.FillRectangle(firca, (c + kenarBosluk) * modulPiksel, (r + kenarBosluk) * modulPiksel, modulPiksel, modulPiksel);
                        }
                    }
                }
            }
            return bmp;
        }

        private static int VersiyonSec(int byteSayisi)
        {
            for (int v = 1; v <= 6; v++)
            {
                int kapasite = DataCodewords[v] - 2; // 4 bit mod + 8 bit uzunluk + 4 bit terminator payi
                if (byteSayisi <= kapasite)
                    return v;
            }
            throw new ArgumentException("QR kod metni cok uzun (maks ~134 byte).");
        }

        private static byte[] VeriKodla(byte[] veri, int versiyon)
        {
            var bitler = new List<int>();
            BitEkle(bitler, 0b0100, 4); // Byte modu
            BitEkle(bitler, veri.Length, 8);
            foreach (byte b in veri)
                BitEkle(bitler, b, 8);

            int toplamBit = DataCodewords[versiyon] * 8;
            int terminator = Math.Min(4, toplamBit - bitler.Count);
            for (int i = 0; i < terminator; i++) bitler.Add(0);
            while (bitler.Count % 8 != 0) bitler.Add(0);

            var cikti = new List<byte>();
            for (int i = 0; i < bitler.Count; i += 8)
            {
                byte b = 0;
                for (int j = 0; j < 8; j++) b = (byte)((b << 1) | bitler[i + j]);
                cikti.Add(b);
            }

            byte[] dolgu = { 0xEC, 0x11 };
            int idx = 0;
            while (cikti.Count < DataCodewords[versiyon])
            {
                cikti.Add(dolgu[idx % 2]);
                idx++;
            }
            return cikti.ToArray();
        }

        private static byte[] HataDuzeltmeVeBirlestir(byte[] veri, int versiyon)
        {
            int blokSayisi = BlockCount[versiyon];
            int ecLen = EcCodewords[versiyon];
            int blokVeriLen = veri.Length / blokSayisi;

            var veriBloklari = new List<byte[]>();
            var ecBloklari = new List<byte[]>();
            for (int b = 0; b < blokSayisi; b++)
            {
                var blok = new byte[blokVeriLen];
                Array.Copy(veri, b * blokVeriLen, blok, 0, blokVeriLen);
                veriBloklari.Add(blok);
                ecBloklari.Add(ReedSolomonHesapla(blok, ecLen));
            }

            var sonuc = new List<byte>();
            for (int i = 0; i < blokVeriLen; i++)
                for (int b = 0; b < blokSayisi; b++)
                    sonuc.Add(veriBloklari[b][i]);

            for (int i = 0; i < ecLen; i++)
                for (int b = 0; b < blokSayisi; b++)
                    sonuc.Add(ecBloklari[b][i]);

            return sonuc.ToArray();
        }

        private static byte[] ReedSolomonHesapla(byte[] veri, int ecLen)
        {
            byte[] gen = UreteciPolinom(ecLen);
            byte[] res = new byte[ecLen];
            foreach (byte b in veri)
            {
                byte factor = (byte)(b ^ res[0]);
                Array.Copy(res, 1, res, 0, ecLen - 1);
                res[ecLen - 1] = 0;
                for (int i = 0; i < ecLen; i++)
                    res[i] ^= GfCarp(gen[i], factor);
            }
            return res;
        }

        private static byte[] UreteciPolinom(int derece)
        {
            byte[] res = new byte[derece];
            res[derece - 1] = 1;
            int root = 1;
            for (int i = 0; i < derece; i++)
            {
                for (int j = 0; j < derece; j++)
                {
                    res[j] = GfCarp(res[j], (byte)root);
                    if (j + 1 < derece) res[j] ^= res[j + 1];
                }
                root = GfCarp((byte)root, 2);
            }
            return res;
        }

        private static byte GfCarp(byte x, byte y)
        {
            int z = 0;
            for (int i = 7; i >= 0; i--)
            {
                z = (z << 1) ^ ((z >> 7) * 0x11D);
                z ^= ((y >> i) & 1) * x;
            }
            return (byte)z;
        }

        private static void SabitDesenleriYerlestir(bool[,] m, bool[,] s, int versiyon, int boyut)
        {
            BulucuDesen(m, s, 0, 0);
            BulucuDesen(m, s, boyut - 7, 0);
            BulucuDesen(m, s, 0, boyut - 7);

            for (int i = 0; i < 8; i++)
            {
                Isaretle(m, s, 7, i, false); Isaretle(m, s, i, 7, false);
                Isaretle(m, s, boyut - 8, i, false); Isaretle(m, s, boyut - 1 - i, 7, false);
                Isaretle(m, s, 7, boyut - 1 - i, false); Isaretle(m, s, i, boyut - 8, false);
            }

            for (int i = 8; i < boyut - 8; i++)
            {
                bool siyah = (i % 2 == 0);
                Isaretle(m, s, 6, i, siyah);
                Isaretle(m, s, i, 6, siyah);
            }

            Isaretle(m, s, boyut - 8, 8, true);

            if (versiyon >= 2)
            {
                int pos = boyut - 7;
                for (int dr = -2; dr <= 2; dr++)
                    for (int dc = -2; dc <= 2; dc++)
                        Isaretle(m, s, pos + dr, pos + dc, Math.Max(Math.Abs(dr), Math.Abs(dc)) != 1);
            }

            for (int i = 0; i < 9; i++)
            {
                if (i != 6) { s[8, i] = true; s[i, 8] = true; }
            }
            for (int i = 0; i < 8; i++)
            {
                s[8, boyut - 1 - i] = true;
                s[boyut - 1 - i, 8] = true;
            }
        }

        private static void BulucuDesen(bool[,] m, bool[,] s, int r0, int c0)
        {
            for (int dr = 0; dr < 7; dr++)
                for (int dc = 0; dc < 7; dc++)
                {
                    int dist = Math.Max(Math.Abs(dr - 3), Math.Abs(dc - 3));
                    Isaretle(m, s, r0 + dr, c0 + dc, dist != 2);
                }
        }

        private static void Isaretle(bool[,] m, bool[,] s, int r, int c, bool val)
        {
            m[r, c] = val;
            s[r, c] = true;
        }

        private static void VeriyiYerlestir(bool[,] m, bool[,] s, byte[] veri, int boyut)
        {
            int i = 0;
            int toplamBit = veri.Length * 8;
            for (int right = boyut - 1; right >= 1; right -= 2)
            {
                if (right == 6) right = 5;
                for (int vert = 0; vert < boyut; vert++)
                {
                    for (int j = 0; j < 2; j++)
                    {
                        int x = right - j;
                        bool upward = ((right + 1) & 2) == 0;
                        int y = upward ? boyut - 1 - vert : vert;
                        if (!s[y, x] && i < toplamBit)
                        {
                            m[y, x] = ((veri[i >> 3] >> (7 - (i & 7))) & 1) != 0;
                            i++;
                        }
                    }
                }
            }
        }

        private static int EnIyiMaskeyiUygula(bool[,] m, bool[,] s, int boyut)
        {
            int enIyi = 0;
            int minCeza = int.MaxValue;
            for (int mask = 0; mask < 8; mask++)
            {
                MaskeUygula(m, s, mask, boyut);
                int ceza = CezaHesapla(m, boyut);
                if (ceza < minCeza) { minCeza = ceza; enIyi = mask; }
                MaskeUygula(m, s, mask, boyut);
            }
            MaskeUygula(m, s, enIyi, boyut);
            return enIyi;
        }

        private static void MaskeUygula(bool[,] m, bool[,] s, int mask, int boyut)
        {
            for (int r = 0; r < boyut; r++)
                for (int c = 0; c < boyut; c++)
                {
                    if (s[r, c]) continue;
                    bool inv;
                    switch (mask)
                    {
                        case 0: inv = (r + c) % 2 == 0; break;
                        case 1: inv = r % 2 == 0; break;
                        case 2: inv = c % 3 == 0; break;
                        case 3: inv = (r + c) % 3 == 0; break;
                        case 4: inv = (r / 2 + c / 3) % 2 == 0; break;
                        case 5: inv = (r * c) % 2 + (r * c) % 3 == 0; break;
                        case 6: inv = ((r * c) % 2 + (r * c) % 3) % 2 == 0; break;
                        default: inv = ((r + c) % 2 + (r * c) % 3) % 2 == 0; break;
                    }
                    if (inv) m[r, c] = !m[r, c];
                }
        }

        private static int CezaHesapla(bool[,] m, int boyut)
        {
            int ceza = 0;
            for (int r = 0; r < boyut; r++)
            {
                int run = 1;
                for (int c = 1; c < boyut; c++)
                {
                    if (m[r, c] == m[r, c - 1]) { run++; if (run == 5) ceza += 3; else if (run > 5) ceza++; }
                    else run = 1;
                }
            }
            for (int c = 0; c < boyut; c++)
            {
                int run = 1;
                for (int r = 1; r < boyut; r++)
                {
                    if (m[r, c] == m[r - 1, c]) { run++; if (run == 5) ceza += 3; else if (run > 5) ceza++; }
                    else run = 1;
                }
            }
            return ceza;
        }

        private static void FormatBilgisiYaz(bool[,] m, int mask, int boyut)
        {
            int data = (1 << 3) | mask; // ECC-L = 01
            int rem = data;
            for (int i = 0; i < 10; i++) rem = (rem << 1) ^ ((rem >> 9) * 0x537);
            int bits = ((data << 10) | rem) ^ 0x5412;

            // ISO/IEC 18004: 15-bit format bilgisi MSB (bit 14) -> LSB (bit 0) sirasiyla yazilir.
            // Kopya 1 (sol-ust bulucu etrafi)
            for (int i = 0; i <= 5; i++) m[8, i] = ((bits >> (14 - i)) & 1) != 0;
            m[8, 7] = ((bits >> (14 - 6)) & 1) != 0;
            m[8, 8] = ((bits >> (14 - 7)) & 1) != 0;
            m[7, 8] = ((bits >> (14 - 8)) & 1) != 0;
            for (int i = 9; i < 15; i++) m[14 - i, 8] = ((bits >> (14 - i)) & 1) != 0;

            // Kopya 2 (sol-alt sutun 8: i=0..6 -> (boyut-1..boyut-7, 8); sag-ust satir 8: i=7..14 -> (8, boyut-8..boyut-1))
            for (int i = 0; i < 7; i++) m[boyut - 1 - i, 8] = ((bits >> (14 - i)) & 1) != 0;
            for (int i = 7; i < 15; i++) m[8, boyut - 15 + i] = ((bits >> (14 - i)) & 1) != 0;
            m[boyut - 8, 8] = true; // Zorunlu dark module
        }

        private static void BitEkle(List<int> bitler, int val, int len)
        {
            for (int i = len - 1; i >= 0; i--)
                bitler.Add((val >> i) & 1);
        }
    }
}

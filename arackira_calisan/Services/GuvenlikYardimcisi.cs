using System;
using System.Security.Cryptography;
using System.Text;

namespace arackira.Services
{
    /// <summary>
    /// Tuzlu SHA-256 parola hashleme ve sabit zamanli dogrulama yardimcisi.
    /// </summary>
    public static class GuvenlikYardimcisi
    {
        public static string HashOlustur(string parola)
        {
            if (string.IsNullOrEmpty(parola))
                throw new ArgumentException("Parola bos olamaz.", nameof(parola));

            byte[] tuz = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(tuz);
            }

            byte[] hash = Hesapla(parola, tuz);
            return Convert.ToBase64String(tuz) + ":" + Convert.ToBase64String(hash);
        }

        public static bool ParolaDogrula(string parola, string sakliHash)
        {
            if (string.IsNullOrEmpty(parola) || string.IsNullOrWhiteSpace(sakliHash))
                return false;

            string[] parcalar = sakliHash.Split(':');
            if (parcalar.Length != 2)
                return false;

            byte[] tuz;
            byte[] beklenenHash;
            try
            {
                tuz = Convert.FromBase64String(parcalar[0]);
                beklenenHash = Convert.FromBase64String(parcalar[1]);
            }
            catch (FormatException)
            {
                return false;
            }

            byte[] gercekHash = Hesapla(parola, tuz);
            if (gercekHash.Length != beklenenHash.Length)
                return false;

            int fark = 0;
            for (int i = 0; i < gercekHash.Length; i++)
                fark |= gercekHash[i] ^ beklenenHash[i];

            return fark == 0;
        }

        private static byte[] Hesapla(string parola, byte[] tuz)
        {
            byte[] parolaBytes = Encoding.UTF8.GetBytes(parola);
            byte[] birlesik = new byte[tuz.Length + parolaBytes.Length];
            Buffer.BlockCopy(tuz, 0, birlesik, 0, tuz.Length);
            Buffer.BlockCopy(parolaBytes, 0, birlesik, tuz.Length, parolaBytes.Length);

            using (var sha = SHA256.Create())
            {
                return sha.ComputeHash(birlesik);
            }
        }
    }
}

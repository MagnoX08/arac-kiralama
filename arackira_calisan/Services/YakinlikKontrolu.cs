using System;
using System.Collections.Generic;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace arackira.Services
{
    /// <summary>
    /// Birincil olarak ayni yerel ag (LAN/subnet) kontrolu, ikincil olarak Haversine mesafe esigi kontrolu yapar.
    /// </summary>
    public sealed class YakinlikKontrolu
    {
        private readonly AyarlarServisi _ayarlar;

        private static readonly string[] SanalAdaptorAnahtarlari =
        {
            "wsl", "hyper-v", "vethernet", "virtualbox", "vbox", "docker", "vmware",
            "loopback", "tap-", "tun", "tunnel", "teredo", "isatap", "bluetooth", "npcap", "nordlynx", "wireguard"
        };

        public YakinlikKontrolu(AyarlarServisi ayarlar)
        {
            _ayarlar = ayarlar ?? throw new ArgumentNullException(nameof(ayarlar));
        }

        public bool ErisimDogrula(IPAddress istemciIp, double? enlem, double? boylam, out string hataMesaji)
        {
            hataMesaji = null;

            if (!AyniYerelAgdaMi(istemciIp))
            {
                hataMesaji = $"Ag uyusmazligi: Istemci ({istemciIp}) yerel ag (LAN/subnet) disinda veya VPN/mobil veri uzerinden baglaniyor.";
                return false;
            }

            if (enlem.HasValue && boylam.HasValue)
            {
                double mesafe = HaversineMetre(_ayarlar.MerkezEnlem, _ayarlar.MerkezBoylam, enlem.Value, boylam.Value);
                if (mesafe > _ayarlar.MaksMesafeMetre)
                {
                    hataMesaji = $"Konum esigi asildi: Merkeze uzaklik {mesafe:F0} m, izin verilen sinir {_ayarlar.MaksMesafeMetre:F0} m.";
                    return false;
                }
            }
            else if (_ayarlar.KonumKontrolZorunlu)
            {
                hataMesaji = "Konum dogrulamasi zorunludur. Lutfen tarayicida konum izni verin.";
                return false;
            }

            return true;
        }

        public static IPAddress NormalizeIp(IPAddress ip)
        {
            if (ip == null) return null;
            if (ip.IsIPv4MappedToIPv6)
                return ip.MapToIPv4();
            if (ip.AddressFamily == AddressFamily.InterNetworkV6)
            {
                byte[] bytes = ip.GetAddressBytes();
                if (bytes.Length == 16 && bytes[10] == 0xFF && bytes[11] == 0xFF)
                    return new IPAddress(new[] { bytes[12], bytes[13], bytes[14], bytes[15] });
            }
            return ip;
        }

        public static bool AyniYerelAgdaMi(IPAddress istemciIp)
        {
            istemciIp = NormalizeIp(istemciIp);
            if (istemciIp == null)
                return false;

            if (IPAddress.IsLoopback(istemciIp))
                return true;

            if (istemciIp.AddressFamily != AddressFamily.InterNetwork)
                return false;

            byte[] istemciBytes = istemciIp.GetAddressBytes();

            foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (ni.OperationalStatus != OperationalStatus.Up)
                    continue;
                if (SanalAdaptorMu(ni))
                    continue;

                IPInterfaceProperties props = ni.GetIPProperties();
                foreach (UnicastIPAddressInformation uni in props.UnicastAddresses)
                {
                    if (uni.Address.AddressFamily != AddressFamily.InterNetwork || uni.IPv4Mask == null)
                        continue;

                    byte[] yerelBytes = uni.Address.GetAddressBytes();
                    byte[] maskBytes = uni.IPv4Mask.GetAddressBytes();

                    if (AyniAltAgdaMi(istemciBytes, yerelBytes, maskBytes))
                        return true;
                }
            }

            return false;
        }

        public static bool AyniAltAgdaMi(byte[] ip1, byte[] ip2, byte[] mask)
        {
            if (ip1 == null || ip2 == null || mask == null || ip1.Length != 4 || ip2.Length != 4 || mask.Length != 4)
                return false;

            for (int i = 0; i < 4; i++)
            {
                if ((ip1[i] & mask[i]) != (ip2[i] & mask[i]))
                    return false;
            }
            return true;
        }

        public static double HaversineMetre(double lat1, double lon1, double lat2, double lon2)
        {
            const double DunyaYaricapMetre = 6371000.0;
            double dLat = DerecedenRadyana(lat2 - lat1);
            double dLon = DerecedenRadyana(lon2 - lon1);

            double a = Math.Sin(dLat / 2.0) * Math.Sin(dLat / 2.0) +
                       Math.Cos(DerecedenRadyana(lat1)) * Math.Cos(DerecedenRadyana(lat2)) *
                       Math.Sin(dLon / 2.0) * Math.Sin(dLon / 2.0);

            double c = 2.0 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1.0 - a));
            return DunyaYaricapMetre * c;
        }

        /// <summary>
        /// Sanal adaptorleri (WSL, Hyper-V, VirtualBox, Docker, VMware, Loopback) filtreler ve
        /// varsayilan ag gecidine sahip gercek Wi-Fi / Ethernet IPv4 adreslerini onceliklendirir.
        /// </summary>
        public static List<string> YerelIpv4AdresleriniGetir()
        {
            var adaylar = new List<Tuple<int, string>>();

            foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (ni.OperationalStatus != OperationalStatus.Up)
                    continue;
                if (SanalAdaptorMu(ni))
                    continue;

                IPInterfaceProperties props = ni.GetIPProperties();
                bool agGecidiVar = props.GatewayAddresses != null && props.GatewayAddresses.Count > 0;

                int oncelik = 100;
                if (ni.NetworkInterfaceType == NetworkInterfaceType.Wireless80211) oncelik = 10;
                else if (ni.NetworkInterfaceType == NetworkInterfaceType.Ethernet) oncelik = 20;
                if (agGecidiVar) oncelik -= 5;

                foreach (UnicastIPAddressInformation uni in props.UnicastAddresses)
                {
                    if (uni.Address.AddressFamily != AddressFamily.InterNetwork)
                        continue;
                    string ipStr = uni.Address.ToString();
                    if (ipStr.StartsWith("169.254.", StringComparison.Ordinal))
                        continue; // APIPA

                    adaylar.Add(Tuple.Create(oncelik, ipStr));
                }
            }

            adaylar.Sort((a, b) => a.Item1.CompareTo(b.Item1));
            var sonuc = new List<string>();
            foreach (var a in adaylar)
            {
                if (!sonuc.Contains(a.Item2))
                    sonuc.Add(a.Item2);
            }
            return sonuc;
        }

        private static bool SanalAdaptorMu(NetworkInterface ni)
        {
            if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback ||
                ni.NetworkInterfaceType == NetworkInterfaceType.Tunnel)
                return true;

            string birlesik = ((ni.Name ?? string.Empty) + " " + (ni.Description ?? string.Empty)).ToLowerInvariant();
            foreach (string anahtar in SanalAdaptorAnahtarlari)
            {
                if (birlesik.Contains(anahtar))
                    return true;
            }
            return false;
        }

        private static double DerecedenRadyana(double derece) => derece * (Math.PI / 180.0);
    }
}

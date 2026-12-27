using System;

namespace arackira.Models
{
    public readonly struct Sure : IEquatable<Sure>, IComparable<Sure>
    {
        public int Gun { get; }

        public Sure(int gun)
        {
            if (gun < 0)
                throw new ArgumentException("Sure negatif olamaz.", nameof(gun));
            Gun = gun;
        }

        public static Sure operator +(Sure a, Sure b) => new Sure(a.Gun + b.Gun);
        public static Sure operator -(Sure a, Sure b) => new Sure(Math.Max(0, a.Gun - b.Gun));
        public static Sure operator *(Sure a, int carpan) => new Sure(Math.Max(0, a.Gun * carpan));
        public static Sure operator *(int carpan, Sure a) => new Sure(Math.Max(0, a.Gun * carpan));
        public static bool operator ==(Sure a, Sure b) => a.Gun == b.Gun;
        public static bool operator !=(Sure a, Sure b) => a.Gun != b.Gun;
        public static bool operator <(Sure a, Sure b) => a.Gun < b.Gun;
        public static bool operator >(Sure a, Sure b) => a.Gun > b.Gun;

        public bool Equals(Sure other) => Gun == other.Gun;
        public override bool Equals(object obj) => obj is Sure other && Equals(other);
        public override int GetHashCode() => Gun.GetHashCode();
        public int CompareTo(Sure other) => Gun.CompareTo(other.Gun);
        public override string ToString() => $"{Gun} gun";
    }

    public readonly struct Para : IEquatable<Para>, IComparable<Para>
    {
        public decimal Tutar { get; }

        public Para(decimal tutar)
        {
            Tutar = Math.Round(tutar, 2);
        }

        public static Para operator +(Para a, Para b) => new Para(a.Tutar + b.Tutar);
        public static Para operator -(Para a, Para b) => new Para(a.Tutar - b.Tutar);
        public static Para operator *(Para p, decimal carpan) => new Para(p.Tutar * carpan);
        public static Para operator *(decimal carpan, Para p) => new Para(p.Tutar * carpan);
        public static bool operator ==(Para a, Para b) => a.Tutar == b.Tutar;
        public static bool operator !=(Para a, Para b) => a.Tutar != b.Tutar;
        public static bool operator <(Para a, Para b) => a.Tutar < b.Tutar;
        public static bool operator >(Para a, Para b) => a.Tutar > b.Tutar;

        public bool Equals(Para other) => Tutar == other.Tutar;
        public override bool Equals(object obj) => obj is Para other && Equals(other);
        public override int GetHashCode() => Tutar.GetHashCode();
        public int CompareTo(Para other) => Tutar.CompareTo(other.Tutar);
        public override string ToString() => $"{Tutar:N2} TL";
    }
}

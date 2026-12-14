using System;

namespace BilgislemEnvanter.Models
{
    public class Maliyet
    {
        public decimal Tutar { get; private set; }
        public string ParaBirimi { get; private set; } = "TL";

        public Maliyet()
        {
            Tutar = 0;
        }

        public Maliyet(decimal tutar, string paraBirimi = "TL")
        {
            if (tutar < 0)
                throw new ArgumentException("Maliyet tutarı negatif olamaz.");

            Tutar = tutar;
            ParaBirimi = string.IsNullOrWhiteSpace(paraBirimi) ? "TL" : paraBirimi.Trim().ToUpper();
        }

        public static Maliyet operator +(Maliyet a, Maliyet b)
            => new Maliyet(a.Tutar + b.Tutar, a.ParaBirimi);

        public static Maliyet operator -(Maliyet a, Maliyet b)
        {
            if (a.Tutar < b.Tutar)
                throw new ArgumentException("Çıkarma sonucu maliyet negatif olamaz.");
            return new Maliyet(a.Tutar - b.Tutar, a.ParaBirimi);
        }

        public static bool operator ==(Maliyet? a, Maliyet? b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return a.Tutar == b.Tutar && a.ParaBirimi == b.ParaBirimi;
        }

        public static bool operator !=(Maliyet? a, Maliyet? b) => !(a == b);

        public static bool operator >(Maliyet a, Maliyet b) => a.Tutar > b.Tutar;

        public static bool operator <(Maliyet a, Maliyet b) => a.Tutar < b.Tutar;

        public override bool Equals(object? obj) => obj is Maliyet diger && this == diger;

        public override int GetHashCode() => HashCode.Combine(Tutar, ParaBirimi);

        public override string ToString() => $"{Tutar:N2} {ParaBirimi}";
    }
}
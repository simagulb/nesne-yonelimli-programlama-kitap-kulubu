using System;

namespace Kitap_Kulubu_final_proje.Models
{
    public struct Sayfa : IComparable<Sayfa>, IEquatable<Sayfa>
    {
        public int Deger { get; }

        public Sayfa(int deger)
        {
            if (deger < 0)
                throw new ArgumentException("Sayfa sayısı negatif olamaz.");

            Deger = deger;
        }

        public static Sayfa operator +(Sayfa a, Sayfa b)
        {
            return new Sayfa(a.Deger + b.Deger);
        }

        public static Sayfa operator -(Sayfa a, Sayfa b)
        {
            int fark = a.Deger - b.Deger;
            if (fark < 0)
                throw new ArgumentException("Çıkarma sonucu negatif olamaz.");

            return new Sayfa(fark);
        }

        public static bool operator ==(Sayfa a, Sayfa b)
        {
            return a.Deger == b.Deger;
        }

        public static bool operator !=(Sayfa a, Sayfa b)
        {
            return !(a == b);
        }

        public static bool operator <(Sayfa a, Sayfa b)
        {
            return a.Deger < b.Deger;
        }

        public static bool operator >(Sayfa a, Sayfa b)
        {
            return a.Deger > b.Deger;
        }

        public int CompareTo(Sayfa other)
        {
            return Deger.CompareTo(other.Deger);
        }

        public bool Equals(Sayfa other)
        {
            return Deger == other.Deger;
        }

        public override bool Equals(object obj)
        {
            return obj is Sayfa other && Equals(other);
        }

        public override int GetHashCode()
        {
            return Deger.GetHashCode();
        }

        public override string ToString()
        {
            return $"{Deger} sf";
        }
    }
}   
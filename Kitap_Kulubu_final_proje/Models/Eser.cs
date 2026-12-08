using System;

namespace Kitap_Kulubu_final_proje.Models
{
    public abstract class Eser
    {
        public int EserId { get; set; }
        public string Baslik { get; set; }
        public int YazarId { get; set; }
        public string YazarAdi { get; set; }
        public int SayfaSayisi { get; set; }
        public int? YayinYili { get; set; }

        protected Eser(string baslik, int sayfaSayisi)
        {
            if (string.IsNullOrWhiteSpace(baslik))
                throw new ArgumentException("Eser başlığı boş olamaz.");
            if (sayfaSayisi <= 0)
                throw new ArgumentException("Sayfa sayısı 0'dan büyük olmalıdır.");

            Baslik = baslik.Trim();
            SayfaSayisi = sayfaSayisi;
        }

        // Çok şekillilik (Polymorphism) için virtual metotlar
        public virtual TimeSpan OkumaSuresiHesapla()
        {
            return TimeSpan.FromMinutes(SayfaSayisi * 2.0);
        }

        public virtual string TurGetir()
        {
            return "Eser";
        }

        public virtual string OzetBilgiGetir()
        {
            return $"{Baslik} ({SayfaSayisi} sf) - {TurGetir()}";
        }
    }
}
using System;

namespace Kitap_Kulubu_final_proje.Models
{
    public abstract class Eser
    {
        public int Id { get; set; }
        public string Baslik { get; set; }
        public int SayfaSayisi { get; set; }

        protected Eser(string baslik, int sayfaSayisi)
        {
            Baslik = baslik;
            SayfaSayisi = sayfaSayisi;
        }

        public abstract string TurGetir();

        public virtual TimeSpan OkumaSuresiHesapla()
        {
            return TimeSpan.FromMinutes(SayfaSayisi * 2);
        }

        public virtual string OzetBilgiGetir()
        {
            TimeSpan sure = OkumaSuresiHesapla();
            return $"{Baslik} ({SayfaSayisi} sf, ~{Math.Round(sure.TotalHours, 1)} sa)";
        }
    }
}
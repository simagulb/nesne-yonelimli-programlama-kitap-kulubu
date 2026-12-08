using System;

namespace Kitap_Kulubu_final_proje.Models
{
    public class Hikaye : Eser
    {
        public int HikayeSayisi { get; set; }

        public Hikaye(string baslik, int sayfaSayisi, int hikayeSayisi = 1)
            : base(baslik, sayfaSayisi)
        {
            if (hikayeSayisi <= 0)
                throw new ArgumentException("Hikâye sayısı 0'dan büyük olmalıdır.");

            HikayeSayisi = hikayeSayisi;
        }

        public override TimeSpan OkumaSuresiHesapla()
        {
            return TimeSpan.FromMinutes(SayfaSayisi * 2.0);
        }

        public override string TurGetir()
        {
            return "Hikaye";
        }

        public override string OzetBilgiGetir()
        {
            return $"{Baslik} ({SayfaSayisi} sf, {HikayeSayisi} hikâye) - {TurGetir()}";
        }
    }
}
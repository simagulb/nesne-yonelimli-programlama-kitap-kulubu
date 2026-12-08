using System;

namespace Kitap_Kulubu_final_proje.Models
{
    public class Roman : Eser
    {
        public int BolumSayisi { get; set; }

        public Roman(string baslik, int sayfaSayisi, int bolumSayisi = 1)
            : base(baslik, sayfaSayisi)
        {
            if (bolumSayisi <= 0)
                throw new ArgumentException("Bölüm sayısı 0'dan büyük olmalıdır.");

            BolumSayisi = bolumSayisi;
        }

        public override TimeSpan OkumaSuresiHesapla()
        {
            return TimeSpan.FromMinutes(SayfaSayisi * 1.5);
        }

        public override string TurGetir()
        {
            return "Roman";
        }

        public override string OzetBilgiGetir()
        {
            return $"{Baslik} ({SayfaSayisi} sf, {BolumSayisi} bölüm) - {TurGetir()}";
        }
    }
}
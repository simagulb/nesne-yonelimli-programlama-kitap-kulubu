using System;

namespace Kitap_Kulubu_final_proje.Models
{
    public class SiirKitabi : Eser
    {
        public int SiirSayisi { get; set; }

        public SiirKitabi(string baslik, int sayfaSayisi, int siirSayisi = 1)
            : base(baslik, sayfaSayisi)
        {
            if (siirSayisi <= 0)
                throw new ArgumentException("Şiir sayısı 0'dan büyük olmalıdır.");

            SiirSayisi = siirSayisi;
        }

        public override TimeSpan OkumaSuresiHesapla()
        {
            return TimeSpan.FromMinutes(SayfaSayisi * 3.0);
        }

        public override string TurGetir()
        {
            return "Siir";
        }

        public override string OzetBilgiGetir()
        {
            return $"{Baslik} ({SayfaSayisi} sf, {SiirSayisi} şiir) - {TurGetir()}";
        }
    }
}
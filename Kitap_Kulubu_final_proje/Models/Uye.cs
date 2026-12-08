using System;

namespace Kitap_Kulubu_final_proje.Models
{
    public class Uye
    {
        public int UyeId { get; set; }
        public string Ad { get; set; }
        public string Eposta { get; set; }
        public DateTime KatilimTarihi { get; set; }
        public string Rol { get; set; }

        // 1. Kurucu (sadece ad)
        public Uye(string ad)
        {
            if (string.IsNullOrWhiteSpace(ad))
                throw new ArgumentException("Üye adı boş olamaz.");

            Ad = ad.Trim();
            KatilimTarihi = DateTime.Today;
            Rol = "Uye";
        }

        // 2. Aşırı yüklenmiş (overload) kurucu
        public Uye(string ad, string eposta, DateTime katilimTarihi) : this(ad)
        {
            if (!string.IsNullOrWhiteSpace(eposta) && !eposta.Contains("@"))
                throw new ArgumentException("Geçerli bir e-posta adresi giriniz.");

            Eposta = string.IsNullOrWhiteSpace(eposta) ? null : eposta.Trim();
            KatilimTarihi = katilimTarihi;
        }
    }
}
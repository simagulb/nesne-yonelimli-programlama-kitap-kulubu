using System;
using System.IO;

namespace Kitap_Kulubu_final_proje.Models
{
    public class OkumaKaydi : IDisposable
    {
        private bool _disposed;

        public int KayitId { get; set; }
        public int UyeId { get; set; }
        public int EserId { get; set; }
        public Sayfa OkunanSayfa { get; private set; }
        public Sayfa ToplamSayfa { get; private set; }
        public DateTime BaslangicTarihi { get; set; }
        public DateTime? BitisTarihi { get; set; }

        public OkumaKaydi(int uyeId, int eserId, Sayfa toplamSayfa)
            : this(uyeId, eserId, new Sayfa(0), toplamSayfa, DateTime.Today)
        {
        }

        public OkumaKaydi(int uyeId, int eserId, Sayfa okunanSayfa, Sayfa toplamSayfa, DateTime baslangicTarihi)
        {
            if (uyeId <= 0)
                throw new ArgumentException("Geçerli bir üye seçilmelidir.");
            if (eserId <= 0)
                throw new ArgumentException("Geçerli bir eser seçilmelidir.");
            if (toplamSayfa.Deger <= 0)
                throw new ArgumentException("Toplam sayfa sayısı 0'dan büyük olmalıdır.");
            if (okunanSayfa > toplamSayfa)
                throw new ArgumentException("Okunan sayfa toplam sayfadan fazla olamaz.");

            UyeId = uyeId;
            EserId = eserId;
            OkunanSayfa = okunanSayfa;
            ToplamSayfa = toplamSayfa;
            BaslangicTarihi = baslangicTarihi;
        }

        public void IlerlemeEkle(Sayfa eklenecekSayfa)
        {
            Sayfa yeniToplam = OkunanSayfa + eklenecekSayfa;
            if (yeniToplam > ToplamSayfa)
                throw new ArgumentException("Toplam sayfa sayısını aşan ilerleme girilemez.");

            OkunanSayfa = yeniToplam;
            if (OkunanSayfa == ToplamSayfa && !BitisTarihi.HasValue)
                BitisTarihi = DateTime.Today;
        }

        private void LogYaz(string mesaj)
        {
            try
            {
                string logYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "okuma_log.txt");
                string satir = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | KayitId={KayitId}, UyeId={UyeId}, EserId={EserId}, Okunan={OkunanSayfa.Deger}/{ToplamSayfa.Deger} | {mesaj}";
                File.AppendAllText(logYolu, satir + Environment.NewLine);
            }
            catch
            {
                // Log yazma hatası uygulamayı çökertmesin
            }
        }

        public void Dispose()
        {
            Temizle(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Temizle(bool disposing)
        {
            if (_disposed)
                return;

            LogYaz(disposing ? "OkumaKaydi kapatıldı (Dispose)." : "OkumaKaydi sonlandırıldı (Finalizer).");
            _disposed = true;
        }

        ~OkumaKaydi()
        {
            Temizle(false);
        }
    }
}
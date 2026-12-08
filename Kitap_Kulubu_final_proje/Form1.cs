using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Kitap_Kulubu_final_proje.Forms;
using Kitap_Kulubu_final_proje.Models;

namespace Kitap_Kulubu_final_proje
{
    public partial class Form1 : Form
    {
        private List<Eser> _eserler;

        public Form1()
        {
            InitializeComponent();
            EserleriHazirla();
            txtAra.TextChanged += (s, e) => TabloyuDoldur(txtAra.Text);
            TabloyuDoldur("");

            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Button btn && btn.Name == "button1")
                {
                    btn.Text = "Toplantı Ekranı";
                    btn.Width = 120;
                }
            }
        }

        private void EserleriHazirla()
        {
            _eserler = new List<Eser>
            {
                new Roman("Suç ve Ceza", 160, 12),
                new Hikaye("Semaver", 120, 8),
                new SiirKitabi("Kaldırımlar", 160, 25)
            };
        }

        private void TabloyuDoldur(string filtre)
        {
            string aranan = (filtre ?? "").Trim().ToLowerInvariant();

            var satirlar = _eserler
                .Where(x => string.IsNullOrEmpty(aranan)
                    || x.Baslik.ToLowerInvariant().Contains(aranan)
                    || x.TurGetir().ToLowerInvariant().Contains(aranan))
                .Select(x =>
                {
                    TimeSpan sure = x.OkumaSuresiHesapla();
                    return new
                    {
                        Baslik = x.Baslik,
                        Tur = x.TurGetir(),
                        Sayfa = x.SayfaSayisi,
                        TahminiDakika = Math.Round(sure.TotalMinutes, 1),
                        TahminiSaat = Math.Round(sure.TotalHours, 2),
                        Ozet = x.OzetBilgiGetir()
                    };
                })
                .ToList();

            dgvEserler.DataSource = satirlar;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            TabloyuDoldur(txtAra.Text);

            Sayfa uye1Sayfa = new Sayfa(45);
            Sayfa uye2Sayfa = new Sayfa(30);
            Sayfa toplamSayfa = uye1Sayfa + uye2Sayfa;

            using (var kayit = new OkumaKaydi(1, 1, new Sayfa(160)))
            {
                kayit.KayitId = 1;
                kayit.IlerlemeEkle(new Sayfa(40));
            }

            string karsilastirma = uye1Sayfa > uye2Sayfa ? "Üye 1 önde" : "Üye 2 önde";
            lblBilgi.Text = $"Toplam okunan: {toplamSayfa} | {karsilastirma} | Log yazıldı.";

            try
            {
                using (var testKayit = new OkumaKaydi(1, 1, new Sayfa(100)))
                {
                    testKayit.IlerlemeEkle(new Sayfa(120));
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "İlerleme Sınırı Uyarısı");
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            using (var toplantiForm = new ToplantiForm(_eserler))
            {
                toplantiForm.ShowDialog(this);
            }
        }
    }
}
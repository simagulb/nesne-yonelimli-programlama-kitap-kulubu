using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Kitap_Kulubu_final_proje.Data;
using Kitap_Kulubu_final_proje.Forms;
using Kitap_Kulubu_final_proje.Models;

namespace Kitap_Kulubu_final_proje
{
    public partial class Form1 : Form
    {
        private readonly VeriTabani _db = new VeriTabani();
        private List<Eser> _eserler;
        private int _seciliEserId = 0;

        public Form1()
        {
            InitializeComponent();

            // Tür ComboBox seçeneklerini doldur
            cmbTur.Items.Clear();
            cmbTur.Items.AddRange(new object[] { "Roman", "Hikaye", "Siir" });
            cmbTur.SelectedIndex = 0;

            // Buton genişliklerini düzenle
            btnKitapEkle.Width = 105;
            btnKitapGuncelle.Width = 105;
            btnKitapSil.Width = 105;

            // Üye Yönetimi formunu açan buton
            Button btnUyeYonetimi = new Button
            {
                Text = "Üye Yönetimi",
                Location = new Point(540, 415),
                Size = new Size(145, 32)
            };
            btnUyeYonetimi.Click += (s, e) =>
            {
                using (var uyeForm = new UyeForm())
                {
                    uyeForm.ShowDialog(this);
                }
            };
            this.Controls.Add(btnUyeYonetimi);

            // Okuma Kaydı & Lider Tablosu formunu açan buton
            Button btnOkumaKaydi = new Button
            {
                Text = "Okuma & Lider Tablosu",
                Location = new Point(540, 455),
                Size = new Size(145, 32)
            };
            btnOkumaKaydi.Click += (s, e) =>
            {
                using (var okumaForm = new OkumaKaydiForm(_eserler))
                {
                    okumaForm.ShowDialog(this);
                }
            };
            this.Controls.Add(btnOkumaKaydi);

            // Olayları (Event) bağla
            txtAra.TextChanged += (s, e) => TabloyuDoldur(txtAra.Text);
            btnKitapEkle.Click += BtnKitapEkle_Click;
            btnKitapGuncelle.Click += BtnKitapGuncelle_Click;
            btnKitapSil.Click += BtnKitapSil_Click;
            dgvEserler.CellClick += DgvEserler_CellClick;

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

        private void EserleriHazirla(string arama = "")
        {
            try
            {
                _eserler = _db.EserleriGetir(arama);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanına bağlanırken hata oluştu:\n" + ex.Message, "Veritabanı Hatası");
                _eserler = new List<Eser>();
            }
        }

        private void TabloyuDoldur(string filtre)
        {
            EserleriHazirla(filtre ?? "");

            var satirlar = _eserler
                .Select(x =>
                {
                    TimeSpan sure = x.OkumaSuresiHesapla();
                    return new
                    {
                        Id = x.Id,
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

        private void KutulariTemizle()
        {
            _seciliEserId = 0;
            txtBaslik.Clear();
            txtSayfa.Clear();
            txtEkBilgi.Clear();
            if (cmbTur.Items.Count > 0) cmbTur.SelectedIndex = 0;
        }

        // Tablodan satır seçilince bilgileri kutulara doldur
        private void DgvEserler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvEserler.Rows[e.RowIndex];
            if (row.Cells["Id"].Value != null)
            {
                _seciliEserId = Convert.ToInt32(row.Cells["Id"].Value);
                txtBaslik.Text = row.Cells["Baslik"].Value?.ToString() ?? "";
                txtSayfa.Text = row.Cells["Sayfa"].Value?.ToString() ?? "";

                string tur = row.Cells["Tur"].Value?.ToString() ?? "Roman";
                if (tur.Contains("Şiir") || tur.Contains("Siir"))
                    cmbTur.SelectedItem = "Siir";
                else if (tur.Contains("Hikâye") || tur.Contains("Hikaye"))
                    cmbTur.SelectedItem = "Hikaye";
                else
                    cmbTur.SelectedItem = "Roman";
            }
        }

        // 1. Yeni Kitap Ekleme
        private void BtnKitapEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBaslik.Text) ||
                !int.TryParse(txtSayfa.Text, out int sayfa) || sayfa <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir kitap adı ve pozitif sayfa sayısı girin.", "Eksik Bilgi");
                return;
            }

            int.TryParse(txtEkBilgi.Text, out int ekBilgi);
            if (ekBilgi <= 0) ekBilgi = 1;

            string tur = cmbTur.SelectedItem?.ToString() ?? "Roman";

            try
            {
                _db.EserEkle(txtBaslik.Text.Trim(), tur, sayfa, ekBilgi);
                TabloyuDoldur(txtAra.Text);
                KutulariTemizle();
                MessageBox.Show("Kitap veritabanına eklendi!", "Başarılı");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme hatası: " + ex.Message, "Hata");
            }
        }

        // 2. Seçili Kitabı Güncelleme
        private void BtnKitapGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliEserId == 0)
            {
                MessageBox.Show("Lütfen tablodan güncellemek istediğiniz kitabı seçin.", "Uyarı");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtBaslik.Text) ||
                !int.TryParse(txtSayfa.Text, out int sayfa) || sayfa <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir kitap adı ve sayfa sayısı girin.", "Eksik Bilgi");
                return;
            }

            int.TryParse(txtEkBilgi.Text, out int ekBilgi);
            if (ekBilgi <= 0) ekBilgi = 1;

            string tur = cmbTur.SelectedItem?.ToString() ?? "Roman";

            try
            {
                _db.EserGuncelle(_seciliEserId, txtBaslik.Text.Trim(), tur, sayfa, ekBilgi);
                TabloyuDoldur(txtAra.Text);
                KutulariTemizle();
                MessageBox.Show("Kitap bilgileri güncellendi!", "Başarılı");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message, "Hata");
            }
        }

        // 3. Seçili Kitabı Silme
        private void BtnKitapSil_Click(object sender, EventArgs e)
        {
            if (_seciliEserId == 0)
            {
                MessageBox.Show("Lütfen tablodan silmek istediğiniz kitabı seçin.", "Uyarı");
                return;
            }

            var onay = MessageBox.Show($"'{txtBaslik.Text}' adlı kitabı silmek istediğinize emin misiniz?",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (onay == DialogResult.Yes)
            {
                try
                {
                    _db.EserSil(_seciliEserId);
                    TabloyuDoldur(txtAra.Text);
                    KutulariTemizle();
                    MessageBox.Show("Kitap silindi.", "Bilgi");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Silme hatası (bu kitaba bağlı okuma kaydı olabilir):\n" + ex.Message, "Hata");
                }
            }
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
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Kitap_Kulubu_final_proje.Data;
using Kitap_Kulubu_final_proje.Models;

namespace Kitap_Kulubu_final_proje.Forms
{
    public class OkumaKaydiForm : Form
    {
        private readonly VeriTabani _db = new VeriTabani();
        private readonly List<Eser> _eserler;
        private DataTable _uyelerDt;
        private DataTable _kayitlarDt;

        private ComboBox cmbUye;
        private ComboBox cmbKitap;
        private TextBox txtEklenecekSayfa;
        private Label lblMevcutDurum;
        private Button btnIlerlemeKaydet;
        private DataGridView dgvKayitlar;
        private DataGridView dgvLiderTablosu;

        public OkumaKaydiForm(List<Eser> eserler)
        {
            _eserler = eserler ?? _db.EserleriGetir();
            BilesenleriOlustur();
            VerileriYukle();
        }

        private void BilesenleriOlustur()
        {
            this.Text = "Okuma İlerlemesi & Aylık Lider Tablosu";
            this.Size = new Size(920, 520);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Label lblUye = new Label { Text = "Üye Seç:", Location = new Point(20, 22), AutoSize = true };
            cmbUye = new ComboBox
            {
                Location = new Point(110, 19),
                Width = 180,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbUye.SelectedIndexChanged += (s, e) => MevcutDurumuGoster();

            Label lblKitap = new Label { Text = "Kitap Seç:", Location = new Point(310, 22), AutoSize = true };
            cmbKitap = new ComboBox
            {
                Location = new Point(385, 19),
                Width = 220,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbKitap.SelectedIndexChanged += (s, e) => MevcutDurumuGoster();

            Label lblSayfa = new Label { Text = "Okunan (+Sf):", Location = new Point(625, 22), AutoSize = true };
            txtEklenecekSayfa = new TextBox { Location = new Point(715, 19), Width = 60 };

            btnIlerlemeKaydet = new Button
            {
                Text = "İlerleme Ekle",
                Location = new Point(785, 17),
                Size = new Size(105, 28)
            };
            btnIlerlemeKaydet.Click += BtnIlerlemeKaydet_Click;

            lblMevcutDurum = new Label
            {
                Text = "Seçili üye ve kitap için ilerleme bilgisi burada görünür.",
                Location = new Point(20, 55),
                AutoSize = true,
                ForeColor = Color.DarkSlateBlue
            };

            Label lblKayitBaslik = new Label
            {
                Text = "Tüm Okuma Kayıtları",
                Location = new Point(20, 88),
                Font = new Font(this.Font, FontStyle.Bold),
                AutoSize = true
            };

            dgvKayitlar = new DataGridView
            {
                Location = new Point(20, 110),
                Size = new Size(540, 350),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            Label lblLiderBaslik = new Label
            {
                Text = "Aylık Lider Tablosu (Sayfa Operatörü ile)",
                Location = new Point(580, 88),
                Font = new Font(this.Font, FontStyle.Bold),
                AutoSize = true
            };

            dgvLiderTablosu = new DataGridView
            {
                Location = new Point(580, 110),
                Size = new Size(310, 350),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            this.Controls.AddRange(new Control[]
            {
                lblUye, cmbUye, lblKitap, cmbKitap, lblSayfa, txtEklenecekSayfa, btnIlerlemeKaydet,
                lblMevcutDurum, lblKayitBaslik, dgvKayitlar, lblLiderBaslik, dgvLiderTablosu
            });
        }

        private void VerileriYukle()
        {
            try
            {
                _uyelerDt = _db.UyeleriGetir();
                cmbUye.DataSource = _uyelerDt;
                cmbUye.DisplayMember = "Ad";
                cmbUye.ValueMember = "UyeId";

                cmbKitap.DataSource = _eserler;
                cmbKitap.DisplayMember = "Baslik";
                cmbKitap.ValueMember = "Id";

                TablolariYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler yüklenirken hata oluştu:\n" + ex.Message, "Hata");
            }
        }

        private void TablolariYenile()
        {
            _kayitlarDt = _db.OkumaKayitlariniGetir();
            dgvKayitlar.DataSource = _kayitlarDt;
            LiderTablosunuHesapla();
            MevcutDurumuGoster();
        }

        // Sayfa sınıfının + ve > operatörlerini kullanarak aylık lider tablosu üretir
        private void LiderTablosunuHesapla()
        {
            if (_uyelerDt == null || _kayitlarDt == null) return;

            var liderListesi = new List<(string UyeAdi, Sayfa ToplamSayfa)>();

            foreach (DataRow uyeRow in _uyelerDt.Rows)
            {
                int uyeId = Convert.ToInt32(uyeRow["UyeId"]);
                string uyeAdi = uyeRow["Ad"].ToString();

                Sayfa toplam = new Sayfa(0);

                foreach (DataRow kayitRow in _kayitlarDt.Rows)
                {
                    if (Convert.ToInt32(kayitRow["UyeId"]) == uyeId)
                    {
                        int okunan = Convert.ToInt32(kayitRow["OkunanSayfa"]);
                        // Sayfa + Sayfa operatörü kullanımı
                        toplam = toplam + new Sayfa(okunan);
                    }
                }

                liderListesi.Add((uyeAdi, toplam));
            }

            // Sayfa > Sayfa karşılaştırma operatörü ile sıralama (Bubble Sort)
            for (int i = 0; i < liderListesi.Count - 1; i++)
            {
                for (int j = 0; j < liderListesi.Count - i - 1; j++)
                {
                    if (liderListesi[j + 1].ToplamSayfa > liderListesi[j].ToplamSayfa)
                    {
                        var gecici = liderListesi[j];
                        liderListesi[j] = liderListesi[j + 1];
                        liderListesi[j + 1] = gecici;
                    }
                }
            }

            dgvLiderTablosu.DataSource = liderListesi
                .Select((x, index) => new
                {
                    Sira = index + 1,
                    Uye = x.UyeAdi,
                    ToplamSayfa = x.ToplamSayfa.ToString()
                })
                .ToList();
        }

        private int MevcutOkunanSayfayiBul(int uyeId, int eserId)
        {
            if (_kayitlarDt == null) return 0;

            foreach (DataRow row in _kayitlarDt.Rows)
            {
                if (Convert.ToInt32(row["UyeId"]) == uyeId && Convert.ToInt32(row["EserId"]) == eserId)
                {
                    return Convert.ToInt32(row["OkunanSayfa"]);
                }
            }
            return 0;
        }

        private void MevcutDurumuGoster()
        {
            if (cmbUye.SelectedValue == null || !(cmbKitap.SelectedItem is Eser seciliKitap))
                return;

            if (!int.TryParse(cmbUye.SelectedValue.ToString(), out int uyeId))
                return;

            int mevcut = MevcutOkunanSayfayiBul(uyeId, seciliKitap.Id);
            lblMevcutDurum.Text = $"Mevcut İlerleme: {mevcut} / {seciliKitap.SayfaSayisi} sayfa";
        }

        private void BtnIlerlemeKaydet_Click(object sender, EventArgs e)
        {
            if (cmbUye.SelectedValue == null || !(cmbKitap.SelectedItem is Eser seciliKitap))
                return;

            if (!int.TryParse(txtEklenecekSayfa.Text, out int eklenecek) || eklenecek <= 0)
            {
                MessageBox.Show("Lütfen pozitif bir sayfa sayısı girin.", "Geçersiz Değer");
                return;
            }

            int uyeId = Convert.ToInt32(cmbUye.SelectedValue);
            int mevcutSayfa = MevcutOkunanSayfayiBul(uyeId, seciliKitap.Id);

            try
            {
                // IDisposable kullanarak kayıt kapanırken log yazımını tetikle
                using (var kayit = new OkumaKaydi(uyeId, seciliKitap.Id, new Sayfa(seciliKitap.SayfaSayisi)))
                {
                    if (mevcutSayfa > 0)
                        kayit.IlerlemeEkle(new Sayfa(mevcutSayfa));

                    // Yeni girilen sayfayı ekle (toplam sayfayı aşarsa ArgumentException fırlatır)
                    kayit.IlerlemeEkle(new Sayfa(eklenecek));

                    Sayfa yeniToplam = new Sayfa(mevcutSayfa) + new Sayfa(eklenecek);
                    bool tamamlandi = yeniToplam == new Sayfa(seciliKitap.SayfaSayisi);

                    _db.OkumaIlerlemesiKaydet(uyeId, seciliKitap.Id, mevcutSayfa + eklenecek, tamamlandi);
                }

                txtEklenecekSayfa.Clear();
                TablolariYenile();
                MessageBox.Show("Okuma ilerlemesi kaydedildi ve log dosyasına işlendi!", "Başarılı");
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Sayfa Sınırı Uyarısı");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt sırasında hata oluştu: " + ex.Message, "Hata");
            }
        }
    }
}
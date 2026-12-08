using System;
using System.Drawing;
using System.Windows.Forms;
using Kitap_Kulubu_final_proje.Data;
using Kitap_Kulubu_final_proje.Models;

namespace Kitap_Kulubu_final_proje.Forms
{
    public class UyeForm : Form
    {
        private readonly VeriTabani _db = new VeriTabani();
        private DataGridView dgvUyeler;
        private TextBox txtAd;
        private TextBox txtEposta;
        private DateTimePicker dtpKatilim;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private int _seciliUyeId = 0;

        public UyeForm()
        {
            BilesenleriOlustur();
            UyeleriListele();
        }

        private void BilesenleriOlustur()
        {
            this.Text = "Üye Yönetim Ekranı";
            this.Size = new Size(720, 460);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            dgvUyeler = new DataGridView
            {
                Location = new Point(20, 20),
                Size = new Size(660, 240),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvUyeler.CellClick += DgvUyeler_CellClick;

            Label lblAd = new Label { Text = "Üye Adı:", Location = new Point(20, 280), AutoSize = true };
            txtAd = new TextBox { Location = new Point(120, 277), Width = 200 };

            Label lblEposta = new Label { Text = "E-posta:", Location = new Point(20, 315), AutoSize = true };
            txtEposta = new TextBox { Location = new Point(120, 312), Width = 200 };

            Label lblTarih = new Label { Text = "Katılım Tarihi:", Location = new Point(20, 350), AutoSize = true };
            dtpKatilim = new DateTimePicker
            {
                Location = new Point(120, 347),
                Width = 200,
                Format = DateTimePickerFormat.Short
            };

            btnEkle = new Button { Text = "Üye Ekle", Location = new Point(360, 276), Size = new Size(110, 30) };
            btnEkle.Click += BtnEkle_Click;

            btnGuncelle = new Button { Text = "Güncelle", Location = new Point(360, 312), Size = new Size(110, 30) };
            btnGuncelle.Click += BtnGuncelle_Click;

            btnSil = new Button { Text = "Üye Sil", Location = new Point(360, 348), Size = new Size(110, 30) };
            btnSil.Click += BtnSil_Click;

            this.Controls.AddRange(new Control[]
            {
                dgvUyeler, lblAd, txtAd, lblEposta, txtEposta, lblTarih, dtpKatilim,
                btnEkle, btnGuncelle, btnSil
            });
        }

        private void UyeleriListele()
        {
            try
            {
                dgvUyeler.DataSource = _db.UyeleriGetir();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Üyeler yüklenirken hata oluştu:\n" + ex.Message, "Hata");
            }
        }

        private void AlanlariTemizle()
        {
            _seciliUyeId = 0;
            txtAd.Clear();
            txtEposta.Clear();
            dtpKatilim.Value = DateTime.Today;
        }

        private void DgvUyeler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvUyeler.Rows[e.RowIndex];
            if (row.Cells["UyeId"].Value != null)
            {
                _seciliUyeId = Convert.ToInt32(row.Cells["UyeId"].Value);
                txtAd.Text = row.Cells["Ad"].Value?.ToString() ?? "";
                txtEposta.Text = row.Cells["Eposta"].Value?.ToString() ?? "";
                if (row.Cells["KatilimTarihi"].Value != null && row.Cells["KatilimTarihi"].Value != DBNull.Value)
                {
                    dtpKatilim.Value = Convert.ToDateTime(row.Cells["KatilimTarihi"].Value);
                }
            }
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                // Aşırı yüklenmiş kurucu (overload) kullanımı
                Uye yeniUye = string.IsNullOrWhiteSpace(txtEposta.Text)
                    ? new Uye(txtAd.Text.Trim())
                    : new Uye(txtAd.Text.Trim(), txtEposta.Text.Trim(), dtpKatilim.Value);

                _db.UyeEkle(yeniUye);
                UyeleriListele();
                AlanlariTemizle();
                MessageBox.Show("Üye başarıyla eklendi!", "Başarılı");
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Geçersiz Bilgi");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme hatası: " + ex.Message, "Hata");
            }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliUyeId == 0)
            {
                MessageBox.Show("Lütfen tablodan güncellemek istediğiniz üyeyi seçin.", "Uyarı");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAd.Text))
            {
                MessageBox.Show("Üye adı boş bırakılamaz.", "Uyarı");
                return;
            }

            try
            {
                _db.UyeGuncelle(_seciliUyeId, txtAd.Text.Trim(), txtEposta.Text.Trim(), dtpKatilim.Value);
                UyeleriListele();
                AlanlariTemizle();
                MessageBox.Show("Üye bilgileri güncellendi!", "Başarılı");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message, "Hata");
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (_seciliUyeId == 0)
            {
                MessageBox.Show("Lütfen tablodan silmek istediğiniz üyeyi seçin.", "Uyarı");
                return;
            }

            var onay = MessageBox.Show($"'{txtAd.Text}' adlı üyeyi silmek istediğinize emin misiniz?",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (onay == DialogResult.Yes)
            {
                try
                {
                    _db.UyeSil(_seciliUyeId);
                    UyeleriListele();
                    AlanlariTemizle();
                    MessageBox.Show("Üye silindi.", "Bilgi");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Silme hatası (bu üyeye ait okuma kaydı olabilir):\n" + ex.Message, "Hata");
                }
            }
        }
    }
}
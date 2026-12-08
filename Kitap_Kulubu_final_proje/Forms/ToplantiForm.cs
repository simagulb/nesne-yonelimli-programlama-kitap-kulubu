using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Kitap_Kulubu_final_proje.Models;

namespace Kitap_Kulubu_final_proje.Forms
{
    public partial class ToplantiForm : Form
    {
        private readonly List<Eser> _eserler;
        private readonly List<ToplantiKaydi> _toplantilar = new List<ToplantiKaydi>();
        private readonly string _dosyaYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "toplantilar.txt");

        public ToplantiForm(List<Eser> eserler)
        {
            InitializeComponent();
            _eserler = eserler ?? new List<Eser>();
            KitaplariYukle();
            DosyadanYukle();
            ToplantilariListele();
        }

        private void KitaplariYukle()
        {
            cmbKitap.Items.Clear();
            foreach (var eser in _eserler)
            {
                cmbKitap.Items.Add(eser.Baslik);
            }

            if (cmbKitap.Items.Count > 0)
                cmbKitap.SelectedIndex = 0;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (cmbKitap.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir kitap seçiniz.", "Uyarı");
                return;
            }

            if (dtpToplantiTarihi.Value.Date < DateTime.Today)
            {
                MessageBox.Show("Geçmiş bir tarihe toplantı planlanamaz.", "Tarih Uyarısı");
                return;
            }

            string secilenKitap = cmbKitap.SelectedItem.ToString();
            _toplantilar.Add(new ToplantiKaydi
            {
                Tarih = dtpToplantiTarihi.Value.Date.ToShortDateString(),
                SecilenKitap = secilenKitap
            });

            DosyayaKaydet();
            ToplantilariListele();
        }

        private void DosyayaKaydet()
        {
            try
            {
                var satirlar = _toplantilar.Select(t => $"{t.Tarih}|{t.SecilenKitap}");
                File.WriteAllLines(_dosyaYolu, satirlar);
            }
            catch (IOException ex)
            {
                MessageBox.Show($"Dosyaya yazılırken hata oluştu: {ex.Message}", "Dosya Hatası");
            }
        }

        private void DosyadanYukle()
        {
            _toplantilar.Clear();
            if (!File.Exists(_dosyaYolu))
                return;

            try
            {
                foreach (string satir in File.ReadAllLines(_dosyaYolu))
                {
                    if (string.IsNullOrWhiteSpace(satir))
                        continue;

                    string[] parcalar = satir.Split('|');
                    if (parcalar.Length >= 2)
                    {
                        _toplantilar.Add(new ToplantiKaydi
                        {
                            Tarih = parcalar[0],
                            SecilenKitap = parcalar[1]
                        });
                    }
                }
            }
            catch (IOException ex)
            {
                MessageBox.Show($"Dosya okunurken hata oluştu: {ex.Message}", "Dosya Hatası");
            }
        }

        private void ToplantilariListele()
        {
            dgvToplantilar.DataSource = _toplantilar
                .Select(t => new
                {
                    Tarih = t.Tarih,
                    SecilenKitap = t.SecilenKitap
                })
                .ToList();
        }

        private class ToplantiKaydi
        {
            public string Tarih { get; set; }
            public string SecilenKitap { get; set; }
        }
    }
}
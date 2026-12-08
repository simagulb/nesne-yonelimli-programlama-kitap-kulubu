namespace Kitap_Kulubu_final_proje
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvEserler;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.Label lblBilgi;
        private System.Windows.Forms.Label lblAra;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblAra = new System.Windows.Forms.Label();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.btnListele = new System.Windows.Forms.Button();
            this.lblBilgi = new System.Windows.Forms.Label();
            this.dgvEserler = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            this.txtBaslik = new System.Windows.Forms.TextBox();
            this.cmbTur = new System.Windows.Forms.ComboBox();
            this.txtSayfa = new System.Windows.Forms.TextBox();
            this.txtEkBilgi = new System.Windows.Forms.TextBox();
            this.btnKitapEkle = new System.Windows.Forms.Button();
            this.btnKitapGuncelle = new System.Windows.Forms.Button();
            this.btnKitapSil = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEserler)).BeginInit();
            this.SuspendLayout();
            // 
            // lblAra
            // 
            this.lblAra.AutoSize = true;
            this.lblAra.Location = new System.Drawing.Point(27, 27);
            this.lblAra.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAra.Name = "lblAra";
            this.lblAra.Size = new System.Drawing.Size(89, 16);
            this.lblAra.TabIndex = 4;
            this.lblAra.Text = "Ara (Ad / Tür):";
            // 
            // txtAra
            // 
            this.txtAra.Location = new System.Drawing.Point(147, 23);
            this.txtAra.Margin = new System.Windows.Forms.Padding(4);
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new System.Drawing.Size(292, 22);
            this.txtAra.TabIndex = 3;
            // 
            // btnListele
            // 
            this.btnListele.Location = new System.Drawing.Point(460, 21);
            this.btnListele.Margin = new System.Windows.Forms.Padding(4);
            this.btnListele.Name = "btnListele";
            this.btnListele.Size = new System.Drawing.Size(220, 31);
            this.btnListele.TabIndex = 2;
            this.btnListele.Text = "Süreleri Hesapla / Yenile";
            this.btnListele.UseVisualStyleBackColor = true;
            this.btnListele.Click += new System.EventHandler(this.button1_Click);
            // 
            // lblBilgi
            // 
            this.lblBilgi.AutoSize = true;
            this.lblBilgi.ForeColor = System.Drawing.Color.DimGray;
            this.lblBilgi.Location = new System.Drawing.Point(27, 64);
            this.lblBilgi.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBilgi.Name = "lblBilgi";
            this.lblBilgi.Size = new System.Drawing.Size(276, 16);
            this.lblBilgi.TabIndex = 1;
            this.lblBilgi.Text = "Roman: 1,5 dk/sf · Hikâye: 2 dk/sf · Şiir: 3 dk/sf";
            // 
            // dgvEserler
            // 
            this.dgvEserler.AllowUserToAddRows = false;
            this.dgvEserler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEserler.ColumnHeadersHeight = 29;
            this.dgvEserler.Location = new System.Drawing.Point(27, 98);
            this.dgvEserler.Margin = new System.Windows.Forms.Padding(4);
            this.dgvEserler.Name = "dgvEserler";
            this.dgvEserler.ReadOnly = true;
            this.dgvEserler.RowHeadersWidth = 51;
            this.dgvEserler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEserler.Size = new System.Drawing.Size(960, 388);
            this.dgvEserler.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(722, 28);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 5;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // txtBaslik
            // 
            this.txtBaslik.Location = new System.Drawing.Point(30, 510);
            this.txtBaslik.Name = "txtBaslik";
            this.txtBaslik.Size = new System.Drawing.Size(100, 22);
            this.txtBaslik.TabIndex = 6;
            // 
            // cmbTur
            // 
            this.cmbTur.FormattingEnabled = true;
            this.cmbTur.Location = new System.Drawing.Point(147, 507);
            this.cmbTur.Name = "cmbTur";
            this.cmbTur.Size = new System.Drawing.Size(121, 24);
            this.cmbTur.TabIndex = 7;
            // 
            // txtSayfa
            // 
            this.txtSayfa.Location = new System.Drawing.Point(30, 539);
            this.txtSayfa.Name = "txtSayfa";
            this.txtSayfa.Size = new System.Drawing.Size(100, 22);
            this.txtSayfa.TabIndex = 8;
            // 
            // txtEkBilgi
            // 
            this.txtEkBilgi.Location = new System.Drawing.Point(30, 568);
            this.txtEkBilgi.Name = "txtEkBilgi";
            this.txtEkBilgi.Size = new System.Drawing.Size(100, 22);
            this.txtEkBilgi.TabIndex = 9;
            // 
            // btnKitapEkle
            // 
            this.btnKitapEkle.Location = new System.Drawing.Point(322, 507);
            this.btnKitapEkle.Name = "btnKitapEkle";
            this.btnKitapEkle.Size = new System.Drawing.Size(117, 23);
            this.btnKitapEkle.TabIndex = 10;
            this.btnKitapEkle.Text = "Kitap Ekle";
            this.btnKitapEkle.UseVisualStyleBackColor = true;
            // 
            // btnKitapGuncelle
            // 
            this.btnKitapGuncelle.Location = new System.Drawing.Point(322, 550);
            this.btnKitapGuncelle.Name = "btnKitapGuncelle";
            this.btnKitapGuncelle.Size = new System.Drawing.Size(117, 23);
            this.btnKitapGuncelle.TabIndex = 11;
            this.btnKitapGuncelle.Text = "Güncelle";
            this.btnKitapGuncelle.UseVisualStyleBackColor = true;
            // 
            // btnKitapSil
            // 
            this.btnKitapSil.Location = new System.Drawing.Point(322, 593);
            this.btnKitapSil.Name = "btnKitapSil";
            this.btnKitapSil.Size = new System.Drawing.Size(117, 23);
            this.btnKitapSil.TabIndex = 12;
            this.btnKitapSil.Text = "Kitap Sil";
            this.btnKitapSil.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1019, 718);
            this.Controls.Add(this.btnKitapSil);
            this.Controls.Add(this.btnKitapGuncelle);
            this.Controls.Add(this.btnKitapEkle);
            this.Controls.Add(this.txtEkBilgi);
            this.Controls.Add(this.txtSayfa);
            this.Controls.Add(this.cmbTur);
            this.Controls.Add(this.txtBaslik);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.dgvEserler);
            this.Controls.Add(this.lblBilgi);
            this.Controls.Add(this.btnListele);
            this.Controls.Add(this.txtAra);
            this.Controls.Add(this.lblAra);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kitap Kulübü ve Okuma Takibi";
            ((System.ComponentModel.ISupportInitialize)(this.dgvEserler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtBaslik;
        private System.Windows.Forms.ComboBox cmbTur;
        private System.Windows.Forms.TextBox txtSayfa;
        private System.Windows.Forms.TextBox txtEkBilgi;
        private System.Windows.Forms.Button btnKitapEkle;
        private System.Windows.Forms.Button btnKitapGuncelle;
        private System.Windows.Forms.Button btnKitapSil;
    }
}
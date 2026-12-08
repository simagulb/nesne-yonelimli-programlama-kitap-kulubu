namespace Kitap_Kulubu_final_proje.Forms
{
    partial class ToplantiForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.ComboBox cmbKitap;
        private System.Windows.Forms.Label lblTarih;
        private System.Windows.Forms.DateTimePicker dtpToplantiTarihi;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.DataGridView dgvToplantilar;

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
            this.lblBaslik = new System.Windows.Forms.Label();
            this.cmbKitap = new System.Windows.Forms.ComboBox();
            this.lblTarih = new System.Windows.Forms.Label();
            this.dtpToplantiTarihi = new System.Windows.Forms.DateTimePicker();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.dgvToplantilar = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvToplantilar)).BeginInit();
            this.SuspendLayout();

            // lblBaslik
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Location = new System.Drawing.Point(20, 22);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(73, 13);
            this.lblBaslik.Text = "Seçilen Kitap:";

            // cmbKitap
            this.cmbKitap.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKitap.FormattingEnabled = true;
            this.cmbKitap.Location = new System.Drawing.Point(105, 19);
            this.cmbKitap.Name = "cmbKitap";
            this.cmbKitap.Size = new System.Drawing.Size(210, 21);

            // lblTarih
            this.lblTarih.AutoSize = true;
            this.lblTarih.Location = new System.Drawing.Point(330, 22);
            this.lblTarih.Name = "lblTarih";
            this.lblTarih.Size = new System.Drawing.Size(79, 13);
            this.lblTarih.Text = "Toplantı Tarihi:";

            // dtpToplantiTarihi
            this.dtpToplantiTarihi.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpToplantiTarihi.Location = new System.Drawing.Point(415, 19);
            this.dtpToplantiTarihi.Name = "dtpToplantiTarihi";
            this.dtpToplantiTarihi.Size = new System.Drawing.Size(110, 20);

            // btnKaydet
            this.btnKaydet.Location = new System.Drawing.Point(540, 17);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(120, 24);
            this.btnKaydet.Text = "Toplantı Planla";
            this.btnKaydet.UseVisualStyleBackColor = true;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);

            // dgvToplantilar
            this.dgvToplantilar.AllowUserToAddRows = false;
            this.dgvToplantilar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvToplantilar.Location = new System.Drawing.Point(20, 58);
            this.dgvToplantilar.Name = "dgvToplantilar";
            this.dgvToplantilar.ReadOnly = true;
            this.dgvToplantilar.Size = new System.Drawing.Size(640, 260);

            // ToplantiForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(684, 341);
            this.Controls.Add(this.dgvToplantilar);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.dtpToplantiTarihi);
            this.Controls.Add(this.lblTarih);
            this.Controls.Add(this.cmbKitap);
            this.Controls.Add(this.lblBaslik);
            this.Name = "ToplantiForm";
            this.Text = "Kulüp Toplantısı ve Seçilen Kitap";
            ((System.ComponentModel.ISupportInitialize)(this.dgvToplantilar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
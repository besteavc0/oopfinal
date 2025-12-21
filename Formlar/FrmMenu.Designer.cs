namespace FinalOdev.Formlar
{
    partial class FrmMenu
    {
        private System.ComponentModel.IContainer components = null;

        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            btnOgrenciKayit = new Button();
            btnSinifKayit = new Button();
            btnOgrenciListe = new Button();
            lblKullaniciAdi = new Label();
            SuspendLayout();
            // 
            // btnOgrenciKayit
            // 
            btnOgrenciKayit.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            btnOgrenciKayit.Location = new Point(313, 218);
            btnOgrenciKayit.Name = "btnOgrenciKayit";
            btnOgrenciKayit.Size = new Size(170, 90);
            btnOgrenciKayit.TabIndex = 0;
            btnOgrenciKayit.Text = "ÖĞRENCİ İŞLEMLERİ";
            btnOgrenciKayit.UseVisualStyleBackColor = true;
            btnOgrenciKayit.Click += btnOgrenciKayit_Click;
            // 
            // btnSinifKayit
            // 
            btnSinifKayit.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            btnSinifKayit.Location = new Point(313, 122);
            btnSinifKayit.Name = "btnSinifKayit";
            btnSinifKayit.Size = new Size(170, 90);
            btnSinifKayit.TabIndex = 0;
            btnSinifKayit.Text = "SINIF İŞLEMLERİ";
            btnSinifKayit.UseVisualStyleBackColor = true;
            btnSinifKayit.Click += btnSinifKayit_Click;
            // 
            // btnOgrenciListe
            // 
            btnOgrenciListe.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            btnOgrenciListe.Location = new Point(313, 314);
            btnOgrenciListe.Name = "btnOgrenciListe";
            btnOgrenciListe.Size = new Size(170, 90);
            btnOgrenciListe.TabIndex = 0;
            btnOgrenciListe.Text = "LİSTE İŞLEMLERİ";
            btnOgrenciListe.UseVisualStyleBackColor = true;
            btnOgrenciListe.Click += btnOgrenciListe_Click;
            // 
            // lblKullaniciAdi
            // 
            lblKullaniciAdi.AutoSize = true;
            lblKullaniciAdi.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblKullaniciAdi.Location = new Point(333, 44);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Size = new Size(127, 30);
            lblKullaniciAdi.TabIndex = 1;
            lblKullaniciAdi.Text = "Hoş geldiniz";
            lblKullaniciAdi.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FrmMenu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblKullaniciAdi);
            Controls.Add(btnOgrenciListe);
            Controls.Add(btnSinifKayit);
            Controls.Add(btnOgrenciKayit);
            Name = "FrmMenu";
            Text = "FrmMenu";
            Load += MenuForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnOgrenciKayit;
        private Button btnSinifKayit;
        private Button btnOgrenciListe;
        private Label lblKullaniciAdi;
    }
}
namespace FinalOdev.Formlar
{
    partial class FrmSinif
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

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtSinifAdi = new TextBox();
            btnEkle = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            dgvSiniflar = new DataGridView();
            lblSinif = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvSiniflar).BeginInit();
            SuspendLayout();
            // 
            // txtSinifAdi
            // 
            txtSinifAdi.Location = new Point(220, 284);
            txtSinifAdi.MaxLength = 20;
            txtSinifAdi.Name = "txtSinifAdi";
            txtSinifAdi.Size = new Size(100, 23);
            txtSinifAdi.TabIndex = 0;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(341, 283);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(75, 23);
            btnEkle.TabIndex = 1;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(422, 283);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(75, 23);
            btnGuncelle.TabIndex = 2;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(503, 284);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(75, 23);
            btnSil.TabIndex = 3;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // dgvSiniflar
            // 
            dgvSiniflar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSiniflar.Location = new Point(324, 85);
            dgvSiniflar.Name = "dgvSiniflar";
            dgvSiniflar.Size = new Size(140, 143);
            dgvSiniflar.TabIndex = 4;
            dgvSiniflar.CellClick += dgvSiniflar_CellClick;
            // 
            // lblSinif
            // 
            lblSinif.AutoSize = true;
            lblSinif.Location = new Point(220, 266);
            lblSinif.Name = "lblSinif";
            lblSinif.Size = new Size(30, 15);
            lblSinif.TabIndex = 5;
            lblSinif.Text = "Sınıf";
            // 
            // FrmSinif
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblSinif);
            Controls.Add(dgvSiniflar);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnEkle);
            Controls.Add(txtSinifAdi);
            Name = "FrmSinif";
            Text = "FrmSinif";
            Load += FrmSinif_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSiniflar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSinifAdi;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private DataGridView dgvSiniflar;
        private Label lblSinif;
    }
}
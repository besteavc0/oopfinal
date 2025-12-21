namespace FinalOdev.Formlar
{
    partial class FrmOgrenciListe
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
            dgvListe = new DataGridView();
            txtAraAd = new TextBox();
            btnAra = new Button();
            btnTemizle = new Button();
            lblAra = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvListe).BeginInit();
            SuspendLayout();
            // 
            // dgvListe
            // 
            dgvListe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvListe.Location = new Point(184, 43);
            dgvListe.Name = "dgvListe";
            dgvListe.Size = new Size(443, 196);
            dgvListe.TabIndex = 0;
            // 
            // txtAraAd
            // 
            txtAraAd.Location = new Point(262, 302);
            txtAraAd.MaxLength = 30;
            txtAraAd.Name = "txtAraAd";
            txtAraAd.Size = new Size(100, 23);
            txtAraAd.TabIndex = 1;
            // 
            // btnAra
            // 
            btnAra.Location = new Point(377, 301);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(75, 23);
            btnAra.TabIndex = 2;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = true;
            btnAra.Click += btnAra_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(458, 301);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(75, 23);
            btnTemizle.TabIndex = 3;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // lblAra
            // 
            lblAra.AutoSize = true;
            lblAra.Location = new Point(262, 284);
            lblAra.Name = "lblAra";
            lblAra.Size = new Size(42, 15);
            lblAra.TabIndex = 4;
            lblAra.Text = "Filtrele";
            // 
            // FrmOgrenciListe
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblAra);
            Controls.Add(btnTemizle);
            Controls.Add(btnAra);
            Controls.Add(txtAraAd);
            Controls.Add(dgvListe);
            Name = "FrmOgrenciListe";
            Text = "FrmOgrenciListe";
            Load += FrmOgrenciListe_Load;
            ((System.ComponentModel.ISupportInitialize)dgvListe).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvListe;
        private TextBox txtAraAd;
        private Button btnAra;
        private Button btnTemizle;
        private Label lblAra;
    }
}
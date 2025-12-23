using FinalOdev.Modeller;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinalOdev.Formlar
{
    public partial class FrmSinif : Form
    {
        private int _seciliSinifId = 0;

        public FrmSinif()
        {
            InitializeComponent();
        }

        private void FrmSinif_Load(object sender, EventArgs e)
        {
            SiniflariGetir();
        }

        private void dgvSiniflar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            _seciliSinifId = Convert.ToInt32(dgvSiniflar.Rows[e.RowIndex].Cells["SinifId"].Value);
            txtSinifAdi.Text = dgvSiniflar.Rows[e.RowIndex].Cells["SinifAdi"].Value.ToString();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            string ad = txtSinifAdi.Text.Trim();
            if (ad == "") { MessageBox.Show("Boş olamaz"); return; }

            using (var db = new OkulDbContext())
            {
                db.Siniflar.Add(new Sinif { SinifAdi = ad });
                db.SaveChanges();
            }

            SiniflariGetir();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliSinifId == 0) { MessageBox.Show("Seç"); return; }

            string ad = txtSinifAdi.Text.Trim();
            if (ad == "") { MessageBox.Show("Boş olamaz"); return; }

            using (var db = new OkulDbContext())
            {
                var sinif = db.Siniflar.First(x => x.SinifId == _seciliSinifId);

                sinif.SinifAdi = ad;
                db.SaveChanges();
            }

            SiniflariGetir();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliSinifId == 0) { MessageBox.Show("Seç"); return; }

            using (var db = new OkulDbContext())
            {
                bool ogrenciVar = db.Ogrenciler.Any(o => o.SinifId == _seciliSinifId);
                if (ogrenciVar) { MessageBox.Show("Bu sınıfta öğrenci var."); return; }

                var sinif = db.Siniflar.First(x => x.SinifId == _seciliSinifId);
                db.Siniflar.Remove(sinif);
                db.SaveChanges();
            }

            SiniflariGetir();
        }

        private void SiniflariGetir()
        {
            using (var db = new OkulDbContext())
            {
                dgvSiniflar.DataSource = db.Siniflar
                    .OrderBy(x => x.SinifAdi)
                    .Select(x => new { x.SinifId, x.SinifAdi })
                    .ToList();
            }

            if (dgvSiniflar.Columns["SinifId"] != null)
            {
                dgvSiniflar.Columns["SinifId"].Visible = false;
            }

            _seciliSinifId = 0;
            txtSinifAdi.Clear();
        }
    }
}

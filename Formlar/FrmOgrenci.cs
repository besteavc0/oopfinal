using FinalOdev.Modeller;
using Microsoft.EntityFrameworkCore;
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
    
    public partial class FrmOgrenci : Form
    {
        private int seciliId = 0;

        public FrmOgrenci()
        {
            InitializeComponent();
            cmbSinif.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void FrmOgrenci_Load(object sender, EventArgs e)
        {
            SiniflariGetir();
            OgrencileriGetir();
        }
        
        private void dgvOgrenciler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var satir = dgvOgrenciler.Rows[e.RowIndex];

            seciliId = Convert.ToInt32(satir.Cells["OgrenciId"].Value);
            txtAd.Text = satir.Cells["Ad"].Value?.ToString() ?? "";
            txtSoyad.Text = satir.Cells["Soyad"].Value?.ToString() ?? "";
            txtNumara.Text = satir.Cells["Numara"].Value?.ToString() ?? "";

            // ComboBox sınıfı seç
            cmbSinif.SelectedValue = Convert.ToInt32(satir.Cells["SinifId"].Value);
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!FormKontrol()) return;

            using (var db = new OkulDbContext())
            {
                db.Ogrenciler.Add(new Ogrenci
                {
                    Ad = txtAd.Text.Trim(),
                    Soyad = txtSoyad.Text.Trim(),
                    Numara = txtNumara.Text.Trim(),
                    SinifId = (int)cmbSinif.SelectedValue
                });

                db.SaveChanges();
                OgrencileriGetir();
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliId == 0)
            {
                MessageBox.Show("Güncellenecek öğrenciyi seçiniz.");
                return;
            }

            if (!FormKontrol()) return;

            using (var db = new OkulDbContext())
            {
                var ogr = db.Ogrenciler.Find(seciliId);
                if (ogr == null)
                {
                    MessageBox.Show("Öğrenci bulunamadı.");
                    return;
                }

                ogr.Ad = txtAd.Text.Trim();
                ogr.Soyad = txtSoyad.Text.Trim();
                ogr.Numara = txtNumara.Text.Trim();
                ogr.SinifId = (int)cmbSinif.SelectedValue;

                db.SaveChanges();
                OgrencileriGetir();
            }                
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliId == 0)
            {
                MessageBox.Show("Silinecek öğrenciyi seçiniz.");
                return;
            }

            using (var db = new OkulDbContext())
            {
                var ogr = db.Ogrenciler.Find(seciliId);
                if (ogr == null)
                {
                    MessageBox.Show("Öğrenci bulunamadı.");
                    return;
                }

                db.Ogrenciler.Remove(ogr);
                db.SaveChanges();

                OgrencileriGetir();
            }
        }

        private bool FormKontrol()
        {
            if (cmbSinif.SelectedValue == null)
            {
                MessageBox.Show("Önce sınıf ekle veya sınıf seç.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtAd.Text) ||
                string.IsNullOrWhiteSpace(txtSoyad.Text) ||
                string.IsNullOrWhiteSpace(txtNumara.Text))
            {
                MessageBox.Show("Kutucuklar boş bırakılamaz.");
                return false;
            }

            return true;
        }

        private void SiniflariGetir()
        {
            using (var db = new OkulDbContext())
            {
                var siniflar = db.Siniflar
                    .OrderBy(x => x.SinifAdi)
                    .ToList();

                cmbSinif.DataSource = siniflar;
                cmbSinif.DisplayMember = "SinifAdi";
                cmbSinif.ValueMember = "SinifId";
            }
        }
                
        private void OgrencileriGetir() // JOIN yazmadan Include kullanarak.
        {
            using (var db = new OkulDbContext())
            {
                var liste = db.Ogrenciler
                .Include(x => x.Sinif)
                .OrderBy(x => x.Ad)
                .Select(x => new
                {
                    x.OgrenciId,
                    x.Ad,
                    x.Soyad,
                    x.Numara,
                    SinifAdi = x.Sinif.SinifAdi,
                    x.SinifId
                })
                .ToList();

                dgvOgrenciler.DataSource = liste;
            }

            // ID'leri gizle
            if (dgvOgrenciler.Columns["OgrenciId"] != null && dgvOgrenciler.Columns["SinifId"] != null)
            { 
                dgvOgrenciler.Columns["OgrenciId"].Visible = false;
                dgvOgrenciler.Columns["SinifId"].Visible = false;
            }
                
            Temizle();
        }

        private void Temizle()
        {
            seciliId = 0;
            txtAd.Clear();
            txtSoyad.Clear();
            txtNumara.Clear();

            if (cmbSinif.Items.Count > 0)
            {
                cmbSinif.SelectedIndex = 0;
            }
        }
    }
}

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
    public partial class FrmMenu : Form
    {
        private readonly string _kullaniciAdi;

        public FrmMenu(string kullaniciAdi)
        {
            InitializeComponent();
            _kullaniciAdi = kullaniciAdi;
        }
        private void MenuForm_Load(object sender, System.EventArgs e) 

        {
            lblKullaniciAdi.Text = $"Hoş geldiniz\n-{_kullaniciAdi}-";
        }

        private void btnOgrenciKayit_Click(object sender, EventArgs e)
        {
            FrmOgrenci ogrenci = new FrmOgrenci();
            ogrenci.ShowDialog();
        }

        private void btnSinifKayit_Click(object sender, EventArgs e)
        {
            FrmSinif sinif = new FrmSinif();
            sinif.ShowDialog();
        }

        private void btnOgrenciListe_Click(object sender, EventArgs e)
        {
            FrmOgrenciListe ogrenciListe = new FrmOgrenciListe();
            ogrenciListe.ShowDialog();
        }
    }
}

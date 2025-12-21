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
        private readonly string _kullaniciAdi; // FrmGiriş'ten gelen kullanıcı adını tutar.

        public FrmMenu(string kullaniciAdi)
        {
            InitializeComponent();
            _kullaniciAdi = kullaniciAdi;
        }
        private void MenuForm_Load(object sender, System.EventArgs e) // Form, ekranda görünmeden hemen önce çalışır.
                                                                      // Form açılırken yapılacak işlemler burada tanımlanır. Yalnızca 1 kez tetiklenir.
                                                                      // Verinin hazır olarak gelmesini sağlar.
                                                                      // Label, ComboBox ve GridView konfigürasyonu için en doğru yerdir.
                                                                      // Kontroller hazırken ama kullanıcıya gösterilmeden önce çalışır.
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

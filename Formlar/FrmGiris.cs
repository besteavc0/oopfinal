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
    public partial class FrmGiris : Form
    {
        public FrmGiris()
        {
            InitializeComponent();
        }

        private void btnGiris_Click(object sender, System.EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();

            if (kullaniciAdi == "" || sifre == "")
            {
                MessageBox.Show("Kullanıcı adı veya şifre boş olamaz");
                return;
            }

            using (var db = new OkulDbContext())
            {
                bool varMi = db.Kullanicilar.Any(x => x.KullaniciAdi == kullaniciAdi && x.Sifre == sifre); 

                if (varMi)
                {
                    FrmMenu menu = new FrmMenu(kullaniciAdi);
                    menu.Show();
                }
                else
                {
                    MessageBox.Show("Hatalı giriş yaptınız.");
                }
            }
        }
    }
}

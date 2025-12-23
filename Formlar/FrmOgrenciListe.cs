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
    public partial class FrmOgrenciListe : Form
    {
        public FrmOgrenciListe()
        {
            InitializeComponent();
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            Listele(txtAraAd.Text);
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtAraAd.Clear(); Listele();
        }

        private void FrmOgrenciListe_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void Listele(string adFiltre = "")
        {
            adFiltre = adFiltre.Trim();

            using (var db = new OkulDbContext())
            {
                var query = db.Ogrenciler
                    .Include(o => o.Sinif) // JOIN kullanmadan.
                    .AsQueryable();

                if (adFiltre != "")
                    query = query.Where(o => o.Ad.Contains(adFiltre));

                dgvListe.DataSource = query
                    .OrderBy(o => o.Ad)
                    .Select(o => new
                    {
                        o.Ad,
                        o.Soyad,
                        o.Numara,
                        SinifAdi = o.Sinif.SinifAdi
                    })
                    .ToList();
            }
        }
    }
}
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
            adFiltre = (adFiltre ?? "").Trim();

            using (var db = new OkulDbContext())
            {
                var query =
                    from o in db.Ogrenciler
                    join s in db.Siniflar on o.SinifId equals s.SinifId
                    select new
                    {
                        o.Ad,
                        o.Soyad,
                        o.Numara,
                        SinifAdi = s.SinifAdi
                    };

                if (adFiltre != "")
                    query = query.Where(x => x.Ad.Contains(adFiltre));

                dgvListe.DataSource = query.OrderBy(x => x.Ad).ToList();
            }
        }
    }
}

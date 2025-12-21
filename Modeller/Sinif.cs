using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalOdev.Modeller
{
    internal class Sinif
    {
        public int SinifId { get; set; }
        public string SinifAdi { get; set; }

        public List<Ogrenci> Ogrenciler { get; set; } = new List<Ogrenci>();
    }
}

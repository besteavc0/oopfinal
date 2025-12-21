using FinalOdev.Formlar;
using System;

namespace FinalOdev
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // WinForms’un bazý varsayýlan ayarlarýný yapar.
            ApplicationConfiguration.Initialize();

            // Veri tabanýna baðlanmak için DbContext sýnýfýndan bir nesne türetilir.
            // DbContext sýnýfý veritabanýna baðlanýrken bazý kaynaklar kullanýr.
            using (var db = new OkulDbContext())
            {
                                                // Veritabaný yoksa oluþturur.
                db.Database.EnsureCreated();    // Model Class'larýna bakar.
                                                // Tablolarý ve kolonlarý oluþturur.
            } 
            // using bloðu bittiðinde otomatik olarak Dispose() çaðrýlýr.
            // Kaynaklar serbest býrakýlýr ve baðlantý kapatýlýr.

            Application.Run(new FrmGiris());
        }
    }
}

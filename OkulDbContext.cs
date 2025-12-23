using FinalOdev.Modeller;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FinalOdev
{
    internal class OkulDbContext : DbContext
    {
        public DbSet<Ogrenci> Ogrenciler { get; set; } 
        public DbSet<Sinif> Siniflar { get; set; } 
        public DbSet<Kullanici> Kullanicilar { get; set; } 

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data Source = localhost; Database = OkulDb; Integrated Security = True; TrustServerCertificate = True; Integrated Security = True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder) 

        {
            modelBuilder.Entity<Sinif>(e =>
            {
                e.ToTable("Siniflar");
                e.HasKey(x => x.SinifId);
                e.Property(x => x.SinifAdi).IsRequired().HasMaxLength(50);
            });

            modelBuilder.Entity<Ogrenci>(e =>
            {
                e.ToTable("Ogrenciler");
                e.HasKey(x => x.OgrenciId);

                e.Property(x => x.Ad).IsRequired().HasMaxLength(30);
                e.Property(x => x.Soyad).IsRequired().HasMaxLength(30);
                e.Property(x => x.Numara).IsRequired().HasMaxLength(20);

                e.HasOne(x => x.Sinif)
                 .WithMany(x => x.Ogrenciler)
                 .HasForeignKey(x => x.SinifId);
            });

            modelBuilder.Entity<Kullanici>(e =>
            {
                e.ToTable("Kullanicilar");
                e.HasKey(x => x.KullaniciId);

                e.Property(x => x.KullaniciAdi).IsRequired().HasMaxLength(20);
                e.Property(x => x.Sifre).IsRequired().HasMaxLength(20);

                e.HasData(new Kullanici
                {
                    KullaniciId = 1,
                    KullaniciAdi = "admin",
                    Sifre = "123"
                });
            });
        }
    }
}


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
    internal class OkulDbContext : DbContext // EFCore’un veritabanı ile konuştuğu base class'tır. Veri tabanı ile alakalı bütün işlemler burada yapılır. CRUD işlemlerini yönetir.
    {
        public DbSet<Ogrenci> Ogrenciler { get; set; } // Veri tabanındaki Ogrenciler tablosunu temsil eder.
        public DbSet<Sinif> Siniflar { get; set; } // Veri tabanındaki Siniflar tablosunu temsil eder.
        public DbSet<Kullanici> Kullanicilar { get; set; } // Veri tabanındaki Kullanicilar tablosunu temsil eder.

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data Source = localhost; Database = OkulDb; Integrated Security = True; TrustServerCertificate = True; Integrated Security = True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder) // İsteğe göre tablo, sütun ve ilişki ayarları yapılmasını sağlar.
                                                                           // EFCore'un bu ayarlara müdahale etmesini engeller.
                                                                           // C# class'larından SQL tabloları oluşturulurken ve sorgular SQL' çevrilirken çağrılır.
                                                                           // (Class = Tablo, Property = Sütun, Object = Satır)
                                                                           // ModelBuilder Nesnesi: EF Core’un tablo üretme makinesi
        {
            modelBuilder.Entity<Sinif>(e => // Entity<x> -> x class'ından üretilecek tablo tanımlaması yapar.
                                            // Tabloya özel bütün ayarlar e parametresi üzerinden yapılandırılır.EntityTypeBuilder<x> tipindedir.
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

                e.HasData(new Kullanici // Veri tabanı oluşturulurken bu kullanıcı otomatik olarak eklenir. (Başlangıç verisi)
                {
                    KullaniciId = 1,
                    KullaniciAdi = "admin",
                    Sifre = "123"
                });
            });
        }
    }
}


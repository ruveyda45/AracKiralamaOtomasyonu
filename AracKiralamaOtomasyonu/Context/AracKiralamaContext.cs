using System.Data.Entity;
using AracKiralamaOtomasyonu.Models;

namespace AracKiralamaOtomasyonu.Context
{
    public class AracKiralamaContext : DbContext
    {
        public AracKiralamaContext()
            : base("AracKiralamaDB")
        {

        }

        public DbSet<Musteriler> Musteriler { get; set; }

        public DbSet<Araclar> Araclar { get; set; }

        public DbSet<Rezervasyonlar> Rezervasyonlar { get; set; }

        public DbSet<Odemeler> Odemeler { get; set; }

        public DbSet<Kullanicilar> Kullanicilar { get; set; }
    }
}
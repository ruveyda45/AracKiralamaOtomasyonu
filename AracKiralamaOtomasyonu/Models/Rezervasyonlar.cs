using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AracKiralamaOtomasyonu.Models
{
    public class Rezervasyonlar
    {
        [Key]
        public int RezervasyonID { get; set; }

        [ForeignKey("Musteriler")]
        public int MusteriID { get; set; }

        [ForeignKey("Araclar")]
        public int AracID { get; set; }

        public DateTime AlisTarihi { get; set; }

        public DateTime TeslimTarihi { get; set; }

        public int ToplamGun { get; set; }

        public decimal ToplamTutar { get; set; }

        public string Durum { get; set; } //müsait veya kirada seçenekleri olcak

        public virtual Musteriler Musteriler { get; set; }

        public virtual Araclar Araclar { get; set; }
    }
}
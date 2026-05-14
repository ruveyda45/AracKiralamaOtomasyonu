using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AracKiralamaOtomasyonu.Models
{
    public class Odemeler
    {
        [Key]
        public int OdemeID { get; set; }

        [ForeignKey("Rezervasyonlar")]
        public int RezervasyonID { get; set; }

        public decimal OdemeTutari { get; set; }

        public DateTime OdemeTarihi { get; set; }

        public string OdemeTipi { get; set; }

        public virtual Rezervasyonlar Rezervasyonlar { get; set; }
    }
}
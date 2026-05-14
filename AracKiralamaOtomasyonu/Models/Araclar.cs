using System.ComponentModel.DataAnnotations;

namespace AracKiralamaOtomasyonu.Models
{
    public class Araclar
    {
        [Key]
        public int AracID { get; set; }

        public string Marka { get; set; }

        public string Model { get; set; }

        public string Plaka { get; set; }

        public int Yil { get; set; }

        public string Renk { get; set; }

        public string VitesTipi { get; set; }

        public string YakitTipi { get; set; }

        public decimal GunlukUcret { get; set; }

        public string Durum { get; set; }
    }
}
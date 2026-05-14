using System;
using System.ComponentModel.DataAnnotations;

namespace AracKiralamaOtomasyonu.Models
{
    public class Musteriler
    {
        [Key]
        public int MusteriID { get; set; }

        // 🔥 ENCAPSULATION

        private string ad;
        private string soyad;
        private string tcNo;
        private string telefon;
        private string ehliyetNo;
        private string adres;

        // 🔥 PROPERTIES

        public string Ad
        {
            get { return ad; }
            set { ad = value; }
        }

        public string Soyad
        {
            get { return soyad; }
            set { soyad = value; }
        }

        public string TcNo
        {
            get { return tcNo; }
            set { tcNo = value; }
        }

        public string Telefon
        {
            get { return telefon; }
            set { telefon = value; }
        }

        public string EhliyetNo
        {
            get { return ehliyetNo; }
            set { ehliyetNo = value; }
        }

        public string Adres
        {
            get { return adres; }
            set { adres = value; }
        }

        public DateTime KayitTarihi { get; set; }

        // 🔥 CONSTRUCTOR

        public Musteriler()
        {
            Ad = "";
            Soyad = "";
            TcNo = "";
            Telefon = "";
            EhliyetNo = "";
            Adres = "";

            KayitTarihi = DateTime.Now;
        }
    }
}
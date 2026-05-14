using System.Collections.Generic;
using System.Linq;
using AracKiralamaOtomasyonu.Context;
using AracKiralamaOtomasyonu.Interfaces;
using AracKiralamaOtomasyonu.Models;

namespace AracKiralamaOtomasyonu.Managers
{
    public class RezervasyonManager : IRezervasyonService
    {
        AracKiralamaContext db = new AracKiralamaContext();

        // EKLE
        public void Ekle(Rezervasyonlar rezervasyon)
        {
            // 🔥 araç durumunu kiralık yap
            var arac = db.Araclar.Find(rezervasyon.AracID);

            arac.Durum = "Kiralık";

            db.Rezervasyonlar.Add(rezervasyon);

            db.SaveChanges();
        }

        // LİSTELE
        public List<Rezervasyonlar> Listele()
        {
            return db.Rezervasyonlar.ToList();
        }

        // ARA
        public Rezervasyonlar Ara(int id)
        {
            return db.Rezervasyonlar.Find(id);
        }

        // GÜNCELLE
        public void Guncelle(Rezervasyonlar rezervasyon)
        {
            var r = db.Rezervasyonlar.Find(rezervasyon.RezervasyonID);

            r.MusteriID = rezervasyon.MusteriID;
            r.AracID = rezervasyon.AracID;
            r.AlisTarihi = rezervasyon.AlisTarihi;
            r.TeslimTarihi = rezervasyon.TeslimTarihi;
            r.ToplamTutar = rezervasyon.ToplamTutar;

            db.SaveChanges();
        }

        // SİL
        public void Sil(int id)
        {
            var r = db.Rezervasyonlar.Find(id);

            // 🔥 araç tekrar müsait olsun
            var arac = db.Araclar.Find(r.AracID);

            arac.Durum = "Müsait";

            db.Rezervasyonlar.Remove(r);

            db.SaveChanges();
        }
    }
}
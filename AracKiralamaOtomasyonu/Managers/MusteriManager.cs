using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using AracKiralamaOtomasyonu.Context;
using AracKiralamaOtomasyonu.Interfaces;
using AracKiralamaOtomasyonu.Models;
using AracKiralamaOtomasyonu.Abstract;

namespace AracKiralamaOtomasyonu.Managers
{
    public class MusteriManager : BaseManager, IMusteriService
    {
        AracKiralamaContext db = new AracKiralamaContext();

        public static int MusteriSayisi = 0;

        public void Ekle(Musteriler m)
        {
            db.Musteriler.Add(m);
            db.SaveChanges();

            MusteriSayisi++;
        }

        public List<Musteriler> Listele()
        {
            return db.Musteriler.ToList();
        }

        // ✔ BOOL YAPTIK (ÖNEMLİ)
        public bool Sil(int id)
        {
            var m = db.Musteriler.Find(id);

            if (m != null)
            {
                db.Musteriler.Remove(m);
                db.SaveChanges();
                return true;
            }

            return false;
        }

        public void Guncelle(Musteriler m)
        {
            var eski = db.Musteriler.Find(m.MusteriID);

            if (eski != null)
            {
                eski.Ad = m.Ad;
                eski.Soyad = m.Soyad;
                eski.TcNo = m.TcNo;
                eski.Telefon = m.Telefon;
                eski.EhliyetNo = m.EhliyetNo;
                eski.Adres = m.Adres;

                db.SaveChanges();
            }
        }

        public Musteriler Ara(int id)
        {
            return db.Musteriler.Find(id);
        }

        public List<Musteriler> Ara(string ad)
        {
            return db.Musteriler
                .Where(x => x.Ad.Contains(ad))
                .ToList();
        }

        public override void Bilgi()
        {
            MessageBox.Show("Müşteri işlemleri manager sınıfı");
        }

        public static void BilgiMesaji()
        {
            MessageBox.Show("Sistem aktif");
        }
    }
}
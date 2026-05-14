using System.Collections.Generic;
using System.Linq;
using AracKiralamaOtomasyonu.Context;
using AracKiralamaOtomasyonu.Models;

public class AracManager : IAracService
{
    AracKiralamaContext db = new AracKiralamaContext();

    public void Ekle(Araclar arac)
    {
        arac.Durum = "Müsait"; //otomatik başlangıç
        db.Araclar.Add(arac);
        db.SaveChanges();
    }

    public List<Araclar> Listele()
    {
        return db.Araclar.ToList();
    }

    public Araclar Ara(int id)
    {
        return db.Araclar.Find(id);
    }

    public void Guncelle(Araclar arac)
    {
        var eski = db.Araclar.Find(arac.AracID);

        eski.Marka = arac.Marka;
        eski.Model = arac.Model;
        eski.Plaka = arac.Plaka;
        eski.Yil = arac.Yil;
        eski.Renk = arac.Renk;
        eski.VitesTipi = arac.VitesTipi;
        eski.YakitTipi = arac.YakitTipi;
        eski.GunlukUcret = arac.GunlukUcret;
        eski.Durum = arac.Durum;

        db.SaveChanges();
    }

    public void Sil(int id)
    {
        var arac = db.Araclar.Find(id);
        db.Araclar.Remove(arac);
        db.SaveChanges();
    }
}